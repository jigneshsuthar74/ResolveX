using Microsoft.EntityFrameworkCore;
using ResolveX.Data;
using ResolveX.DTOs.Ticket;
using ResolveX.Models;
using ResolveX.DTOs.Notification;

namespace ResolveX.Services
{
    public class TicketService : ITicketService
    {
        private readonly ResolveXDbContext context;
        private readonly INotificationService notificationService;

        public TicketService(ResolveXDbContext context, INotificationService notificationService)
        {
            this.context = context;
            this.notificationService = notificationService;
        }

        // =========================================================
        // 1. CREATE TICKET
        // =========================================================

        public async Task<bool> CreateTicketAsync(
     CreateTicketRequest request,
     int companyId,
     int createdByUserId)
        {
            // Step 1: Check company.
            bool companyExists = await context.Companies.AnyAsync(c =>
                c.CompanyId == companyId &&
                c.IsActive &&
                c.IsApproved &&
                c.ApprovalStatus == "Approved");

            if (!companyExists)
                return false;

            // Step 2: Check user membership.
            bool userExists = await context.CompanyMemberships.AnyAsync(m =>
                m.CompanyId == companyId &&
                m.UserId == createdByUserId &&
                m.IsActive &&
                m.User.IsActive);

            if (!userExists)
                return false;

            // Step 4: Find SLA policy.
            var slaPolicy = await context.SlaPolicies.FirstOrDefaultAsync(s =>
                s.CompanyId == companyId &&
                s.Priority == request.Priority &&
                s.IsActive);

            // Step 5: Current UTC time.
            DateTime createdAt = DateTime.UtcNow;

            // Step 6: Create ticket.
            var ticket = new Ticket
            {
                CompanyId = companyId,
                CreatedByUserId = createdByUserId,
          
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                Status = "Open",

                // Initially unassigned.
                AssignedAgentId = null,

                CreatedAt = createdAt,

                ResponseDueAt = slaPolicy != null
                    ? createdAt.AddMinutes(
                        slaPolicy.ResponseTargetMinutes)
                    : null,

                ResolutionDueAt = slaPolicy != null
                    ? createdAt.AddMinutes(
                        slaPolicy.ResolutionTargetMinutes)
                    : null
            };

            // Step 7: Save ticket first.
            context.Tickets.Add(ticket);

            await context.SaveChangesAsync();

            // Step 8: Automatically assign Technician.
            await AutoAssignTicketAsync(
             ticket.TicketId,
             companyId,
             createdByUserId);

            // Step 9: Return success.
            return true;
        }
        private async Task AutoAssignTicketAsync(
    int ticketId,
    int companyId,
    int assignedByUserId)
        {
            // Step 1: Find active Technicians of this company.
            var technicians = await context.CompanyMemberships
                .Where(m =>
                    m.CompanyId == companyId &&
                    m.Role == "Technician" &&
                    m.IsActive &&
                    m.User.IsActive)
                .Select(m => m.UserId)
                .ToListAsync();

            // Step 2: If no Technician is available,
            // leave the ticket unassigned.
            if (!technicians.Any())
                return;

            // Step 3: Find Technician with the lowest workload.
            int selectedTechnicianId = technicians
                .OrderBy(userId =>
                    context.Tickets.Count(t =>
                        t.CompanyId == companyId &&
                        t.AssignedAgentId == userId &&
                        (t.Status == "Open" ||
                         t.Status == "InProgress" ||
                         t.Status == "OnHold")))
                .First();

            // Step 4: Find the ticket.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return;

            // Step 5: Assign Technician.
            ticket.AssignedAgentId = selectedTechnicianId;
            ticket.UpdatedAt = DateTime.UtcNow;

            // Step 6: Save assignment history.
            var assignment = new TicketAssignment
            {
                TicketId = ticketId,
                AssignedToUserId = selectedTechnicianId,
                AssignedByUserId = assignedByUserId,
                AssignedAt = DateTime.UtcNow,
                Remarks = "Automatically assigned by ResolveX."
            };

            context.TicketAssignments.Add(assignment);

            // Step 7: Save assignment and ticket.
            await context.SaveChangesAsync();

            // Step 8: Notify assigned Technician.
            var notification = new CreateNotificationRequest
            {
                UserId = selectedTechnicianId,
                TicketId = ticketId,
                Message = $"A new ticket (#{ticketId}) has been assigned to you.",
                NotificationType = "TicketAssigned"
            };

            await notificationService.CreateNotificationAsync(notification);
        }


        // =========================================================
        // 2. GET TICKET BY ID
        // =========================================================

        public async Task<TicketDetailsResponse?> GetTicketByIdAsync(
            int ticketId,
            int companyId,
            int userId,
            string role)
        {
            // Step 1: Find ticket inside company.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return null;

            // Step 2: Check access permission.
            if (!CanAccessTicket(ticket, userId, role))
                return null;

            // Step 3: Return ticket details.
            return CreateTicketDetailsResponse(ticket);
        }


        // =========================================================
        // 3. GET ALL TICKETS
        // =========================================================

        public async Task<List<TicketListResponse>> GetAllTicketsAsync(
    int companyId,
    int userId,
    string role)
        {
            // Step 1: Get company tickets.
            var query = context.Tickets
                .Where(t => t.CompanyId == companyId);

            // Step 2: Employee sees only their tickets.
            if (role == "Employee")
            {
                query = query.Where(t =>
                    t.CreatedByUserId == userId);
            }

            // Step 3: Technician sees only assigned tickets.
            else if (role == "Technician")
            {
                query = query.Where(t =>
                    t.AssignedAgentId == userId);
            }

            // Step 4: Other authorized company roles.
            else if (!HasCompanyWideTicketAccess(role))
            {
                return new List<TicketListResponse>();
            }

            // Step 5: Convert to response DTO.
            var tickets = await query
                .Select(t => new TicketListResponse
                {
                    TicketId = t.TicketId,
                    Title = t.Title,
                    Priority = t.Priority,
                    Status = t.Status,
                 
                    CreatedByUserId = t.CreatedByUserId,
                    AssignedAgentId = t.AssignedAgentId,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();

            return tickets;
        }


        // =========================================================
        // 4. UPDATE TICKET DETAILS
        // =========================================================

        public async Task<bool> UpdateTicketAsync(
            int ticketId,
            UpdateTicketRequest request,
            int companyId,
            int userId,
            string role)
        {
            // Step 1: Find ticket inside company.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return false;

            // Step 2: Check permission.
            // CompanyAdmin can update any company ticket.
            // Employee can update only their own ticket.

            if (role != "CompanyAdmin" &&
                !(role == "Employee" &&
                  ticket.CreatedByUserId == userId))
            {
                return false;
            }

            // Step 4: Update ticket.
            ticket.Title = request.Title;
            ticket.Description = request.Description;
            ticket.Priority = request.Priority;
            ticket.UpdatedAt = DateTime.UtcNow;

            // Step 5: Save.
            await context.SaveChangesAsync();

            return true;
        }


        // =========================================================
        // 5. CHANGE TICKET STATUS
        // =========================================================

        public async Task<bool> ChangeTicketStatusAsync(
            int ticketId,
            ChangeTicketStatusRequest request,
            int companyId,
            int userId)
        {
            // Step 1: Find ticket inside company.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return false;

            // Step 2: Find logged-in user's membership.
            var membership = await context.CompanyMemberships
                .FirstOrDefaultAsync(m =>
                    m.CompanyId == companyId &&
                    m.UserId == userId &&
                    m.IsActive &&
                    m.User.IsActive);

            if (membership == null)
                return false;

            // Step 3: Check permission.

            // Technician can update only assigned tickets.
            if (membership.Role == "Technician")
            {
                if (ticket.AssignedAgentId != userId)
                    return false;
            }

            // CompanyAdmin can update any company ticket.
            else if (membership.Role != "CompanyAdmin")
            {
                return false;
            }

            // Step 4: Define allowed statuses.
            var allowedStatuses = new[]
            {
                "Open",
                "InProgress",
                "OnHold",
                "Resolved",
                "Closed"
            };

            // Step 5: Validate requested status.
            if (!allowedStatuses.Contains(request.NewStatus))
                return false;

            // Step 6: Get current UTC time.
            DateTime currentTime = DateTime.UtcNow;

            // Step 7: Create status history.
            var history = new TicketStatusHistory
            {
                TicketId = ticketId,
                ChangedByUserId = userId,
                OldStatus = ticket.Status,
                NewStatus = request.NewStatus,
                Remarks = request.Remarks,
                ChangedAt = currentTime
            };

            // Step 8: Update ticket status.
            ticket.Status = request.NewStatus;
            ticket.UpdatedAt = currentTime;

            // Step 9: Update ResolvedAt.
            if (request.NewStatus == "Resolved")
            {
                ticket.ResolvedAt = currentTime;
            }

            // Step 10: Update ClosedAt.
            if (request.NewStatus == "Closed")
            {
                ticket.ClosedAt = currentTime;
            }

            // Step 11: Add history.
            context.TicketStatusHistories.Add(history);

            // Step 12: Save changes.
            // Step 12: Save changes.
            await context.SaveChangesAsync();

            // Step 13: Notify Employee about ticket status change.
            var notification = new CreateNotificationRequest
            {
                UserId = ticket.CreatedByUserId,
                TicketId = ticketId,

                Message = request.NewStatus == "Resolved"
                ? $"Your ticket #{ticketId} has been resolved."
                : $"Your ticket #{ticketId} status has been changed to {request.NewStatus}.",

                NotificationType = request.NewStatus == "Resolved"
               ? "TicketResolved"
               : "TicketStatusChanged"
            };

            await notificationService.CreateNotificationAsync(notification);


            // Notify CompanyAdmins when ticket is resolved.
            if (request.NewStatus == "Resolved")
            {
                var companyAdmins = await context.CompanyMemberships
                    .Where(m =>
                        m.CompanyId == companyId &&
                        m.Role == "CompanyAdmin" &&
                        m.IsActive &&
                        m.User.IsActive)
                    .Select(m => m.UserId)
                    .ToListAsync();

                foreach (var adminId in companyAdmins)
                {
                    var adminNotification = new CreateNotificationRequest
                    {
                        UserId = adminId,
                        TicketId = ticketId,
                        Message = $"Ticket #{ticketId} has been resolved.",
                        NotificationType = "TicketResolved"
                    };

                    await notificationService.CreateNotificationAsync(
                        adminNotification);
                }
            }

            return true;
        }


        // =========================================================
        // 6. GET TICKET STATUS HISTORY
        // =========================================================

        public async Task<List<TicketStatusHistoryResponse>>
            GetTicketStatusHistoryAsync(
                int ticketId,
                int companyId,
                int userId,
                string role)
        {
            // Step 1: Find ticket.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return new List<TicketStatusHistoryResponse>();

            // Step 2: Check access.
            if (!CanAccessTicket(ticket, userId, role))
                return new List<TicketStatusHistoryResponse>();

            // Step 3: Get history.
            var history = await context.TicketStatusHistories
                .Where(h => h.TicketId == ticketId)
                .Select(h => new TicketStatusHistoryResponse
                {
                    HistoryId = h.HistoryId,
                    TicketId = h.TicketId,
                    ChangedByUserId = h.ChangedByUserId,
                    OldStatus = h.OldStatus,
                    NewStatus = h.NewStatus,
                    Remarks = h.Remarks,
                    ChangedAt = h.ChangedAt
                })
                .OrderByDescending(h => h.ChangedAt)
                .ToListAsync();

            return history;
        }


        // =========================================================
        // 7. ADD TICKET COMMENT
        // =========================================================

        public async Task<bool> AddTicketCommentAsync(
            int ticketId,
            AddTicketCommentRequest request,
            int companyId,
            int userId)
        {
            // Step 1: Find ticket.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return false;

            // Step 2: Find membership.
            var membership = await context.CompanyMemberships
                .FirstOrDefaultAsync(m =>
                    m.CompanyId == companyId &&
                    m.UserId == userId &&
                    m.IsActive &&
                    m.User.IsActive);

            if (membership == null)
                return false;

            // Step 3: Check ticket access.
            if (!CanAccessTicket(ticket, userId, membership.Role))
                return false;

            // Step 4: Current UTC time.
            DateTime currentTime = DateTime.UtcNow;

            // Step 5: Create comment.
            var comment = new TicketComment
            {
                TicketId = ticketId,
                UserId = userId,
                CommentText = request.Comment,
                IsInternal = false,
                CreatedAt = currentTime
            };

            // Step 6: Record first response.
            if (ticket.AssignedAgentId == userId &&
                ticket.FirstRespondedAt == null)
            {
                ticket.FirstRespondedAt = currentTime;
            }

            // Step 7: Save comment.
            context.TicketComments.Add(comment);

            await context.SaveChangesAsync();

            return true;
        }


        // =========================================================
        // 8. ASSIGN TICKET TO TECHNICIAN
        // =========================================================

        public async Task<bool> AssignTicketToAgentAsync(
    int ticketId,
    AssignTicketRequest request,
    int companyId,
    int assignedByUserId)
        {
            // Step 1: Find ticket inside company.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return false;

            // Step 2: Check CompanyAdmin.
            bool adminExists = await context.CompanyMemberships
                .AnyAsync(m =>
                    m.CompanyId == companyId &&
                    m.UserId == assignedByUserId &&
                    m.Role == "CompanyAdmin" &&
                    m.IsActive &&
                    m.User.IsActive);

            if (!adminExists)
                return false;

            // Step 3: Check ticket status.
            if (ticket.Status == "Resolved" ||
                ticket.Status == "Closed")
            {
                return false;
            }

            // Step 4: Prevent assigning to the same Technician.
            if (ticket.AssignedAgentId == request.AssignedToUserId)
                return false;

            // Step 5: Check new Technician.
            bool technicianExists = await context.CompanyMemberships
                .AnyAsync(m =>
                    m.CompanyId == companyId &&
                    m.UserId == request.AssignedToUserId &&
                    m.Role == "Technician" &&
                    m.IsActive &&
                    m.User.IsActive);

            if (!technicianExists)
                return false;

            // Step 6: Current UTC time.
            DateTime currentTime = DateTime.UtcNow;

            // Step 7: Find previous active assignment.
            var previousAssignment = await context.TicketAssignments
                .FirstOrDefaultAsync(a =>
                    a.TicketId == ticketId &&
                    a.UnassignedAt == null);

            // Step 8: Close previous assignment.
            if (previousAssignment != null)
            {
                previousAssignment.UnassignedAt = currentTime;
            }

            // Step 9: Create new assignment.
            var assignment = new TicketAssignment
            {
                TicketId = ticketId,
                AssignedByUserId = assignedByUserId,
                AssignedToUserId = request.AssignedToUserId,
                AssignedAt = currentTime,
                Remarks = request.Remarks
            };

            // Step 10: Update ticket.
            ticket.AssignedAgentId = request.AssignedToUserId;
            ticket.UpdatedAt = currentTime;

            // Step 11: Save assignment.
            // Step 11: Save assignment.
            context.TicketAssignments.Add(assignment);

            await context.SaveChangesAsync();

            // Step 12: Notify newly assigned Technician.
            var notification = new CreateNotificationRequest
            {
                UserId = request.AssignedToUserId,
                TicketId = ticketId,
                Message = $"Ticket #{ticketId} has been assigned to you by Company Admin.",
                NotificationType = "TicketAssigned"
            };

            await notificationService.CreateNotificationAsync(notification);

            return true;
        }

        // =========================================================
        // 9. GET SLA BREACHED TICKETS
        // =========================================================

        public async Task<List<TicketDetailsResponse>>
            GetSlaBreachedTicketsAsync(int companyId)
        {
            // Step 1: Get company tickets.
            var tickets = await context.Tickets
                .Where(t => t.CompanyId == companyId)
                .ToListAsync();

            // Step 2: Create result list.
            var breachedTickets = new List<TicketDetailsResponse>();

            // Step 3: Check SLA for every ticket.
            foreach (var ticket in tickets)
            {
                var response = CreateTicketDetailsResponse(ticket);

                if (response.ResponseSlaStatus == "Breached" ||
                    response.ResolutionSlaStatus == "Breached")
                {
                    breachedTickets.Add(response);
                }
            }

            return breachedTickets;
        }


        // =========================================================
        // 10. SMART ASSIGNMENT
        // =========================================================

        public async Task<bool> SmartAssignTicketAsync(
            int ticketId,
            SmartAssignTicketRequest request,
            int companyId,
            int assignedByUserId)
        {
            // Step 1: Find ticket inside company.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return false;

            // Step 2: Check ticket status.
            if (ticket.Status != "Open" &&
                ticket.Status != "InProgress" &&
                ticket.Status != "OnHold")
            {
                return false;
            }

            // Step 3: Check CompanyAdmin.
            bool adminExists = await context.CompanyMemberships
                .AnyAsync(m =>
                    m.CompanyId == companyId &&
                    m.UserId == assignedByUserId &&
                    m.Role == "CompanyAdmin" &&
                    m.IsActive &&
                    m.User.IsActive);

            if (!adminExists)
                return false;

            // Step 4: Get active Technicians from this company.
            var technicians = await context.CompanyMemberships
                .Where(m =>
                    m.CompanyId == companyId &&
                    m.Role == "Technician" &&
                    m.IsActive &&
                    m.User.IsActive)
                .ToListAsync();

            if (technicians.Count == 0)
                return false;

            // Step 5: Find Technician with lowest workload.
            int selectedTechnicianId = 0;
            int lowestWorkload = int.MaxValue;

            foreach (var technician in technicians)
            {
                int activeTicketCount = await context.Tickets
                    .CountAsync(t =>
                        t.CompanyId == companyId &&
                        t.AssignedAgentId == technician.UserId &&
                        t.TicketId != ticketId &&
                        (t.Status == "Open" ||
                         t.Status == "InProgress" ||
                         t.Status == "OnHold"));

                if (activeTicketCount < lowestWorkload)
                {
                    lowestWorkload = activeTicketCount;
                    selectedTechnicianId = technician.UserId;
                }
            }

            // Step 6: Current UTC time.
            DateTime currentTime = DateTime.UtcNow;

            // Step 7: Find previous assignment.
            var previousAssignment = await context.TicketAssignments
                .FirstOrDefaultAsync(a =>
                    a.TicketId == ticketId &&
                    a.UnassignedAt == null);

            // Step 8: Close previous assignment.
            if (previousAssignment != null)
            {
                previousAssignment.UnassignedAt = currentTime;
            }

            // Step 9: Update ticket.
            ticket.AssignedAgentId = selectedTechnicianId;
            ticket.UpdatedAt = currentTime;

            // Step 10: Create assignment history.
            var assignment = new TicketAssignment
            {
                TicketId = ticketId,
                AssignedByUserId = assignedByUserId,
                AssignedToUserId = selectedTechnicianId,
                AssignedAt = currentTime,
                Remarks = request.Remarks ?? "Automatically assigned"
            };

            // Step 11: Save.
            context.TicketAssignments.Add(assignment);

            await context.SaveChangesAsync();

            return true;
        }


        // =========================================================
        // PRIVATE HELPER METHODS
        // =========================================================

        // Check whether role can access all company tickets.
        private static bool HasCompanyWideTicketAccess(string role)
        {
            return role == "CompanyAdmin" ||
                   role == "Technician" ||
                   role == "HR";
        }


        // Check ticket access.
        private static bool CanAccessTicket(
     Ticket ticket,
     int userId,
     string role)
        {
            // Employee can access only their own ticket.
            if (role == "Employee")
            {
                return ticket.CreatedByUserId == userId;
            }

            // Technician can access only currently assigned tickets.
            if (role == "Technician")
            {
                return ticket.AssignedAgentId == userId;
            }

            // Other authorized company roles.
            return HasCompanyWideTicketAccess(role);
        }
        // =========================================================
        // CREATE TICKET DETAILS RESPONSE
        // =========================================================

        private static TicketDetailsResponse CreateTicketDetailsResponse(
            Ticket ticket)
        {
            DateTime currentTime = DateTime.UtcNow;

            // =====================================================
            // RESPONSE SLA STATUS
            // =====================================================

            string responseSlaStatus;

            if (ticket.ResponseDueAt == null)
            {
                responseSlaStatus = "NotConfigured";
            }
            else if (ticket.FirstRespondedAt != null)
            {
                responseSlaStatus =
                    ticket.FirstRespondedAt <= ticket.ResponseDueAt
                    ? "Met"
                    : "Breached";
            }
            else if (currentTime > ticket.ResponseDueAt)
            {
                responseSlaStatus = "Breached";
            }
            else
            {
                responseSlaStatus = "Pending";
            }


            // =====================================================
            // RESOLUTION SLA STATUS
            // =====================================================

            string resolutionSlaStatus;

            if (ticket.ResolutionDueAt == null)
            {
                resolutionSlaStatus = "NotConfigured";
            }
            else if (ticket.ResolvedAt != null)
            {
                resolutionSlaStatus =
                    ticket.ResolvedAt <= ticket.ResolutionDueAt
                    ? "Met"
                    : "Breached";
            }
            else if (currentTime > ticket.ResolutionDueAt)
            {
                resolutionSlaStatus = "Breached";
            }
            else
            {
                resolutionSlaStatus = "Pending";
            }


            // =====================================================
            // RETURN TICKET DETAILS
            // =====================================================

            return new TicketDetailsResponse
            {
                TicketId = ticket.TicketId,
                CompanyId = ticket.CompanyId,
                CreatedByUserId = ticket.CreatedByUserId,
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                Status = ticket.Status,
                AssignedAgentId = ticket.AssignedAgentId,
                CreatedAt = ticket.CreatedAt,
                UpdatedAt = ticket.UpdatedAt,
                ResolvedAt = ticket.ResolvedAt,
                ClosedAt = ticket.ClosedAt,

                ResponseDueAt = ticket.ResponseDueAt,
                FirstRespondedAt = ticket.FirstRespondedAt,
                ResolutionDueAt = ticket.ResolutionDueAt,

                ResponseSlaStatus = responseSlaStatus,
                ResolutionSlaStatus = resolutionSlaStatus
            };
        }
        // =========================================================
        // GET ALL COMMENTS OF A TICKET
        // =========================================================

        public async Task<List<TicketCommentResponse>?> GetTicketCommentsAsync(
            int ticketId,
            int companyId,
            int userId,
            string role)
        {
            // Step 1: Find ticket inside company.
            var ticket = await context.Tickets.FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.CompanyId == companyId);

            if (ticket == null)
                return null;

            // Step 2: Check ticket access.
            if (!CanAccessTicket(ticket, userId, role))
                return null;

            // Step 3: Get all comments of this ticket.
            var comments = await context.TicketComments
                .Where(c => c.TicketId == ticketId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new TicketCommentResponse
                {
                    CommentId = c.CommentId,
                    TicketId = c.TicketId,
                    UserId = c.UserId,
                    Comment = c.CommentText,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return comments;
        }
    }
}