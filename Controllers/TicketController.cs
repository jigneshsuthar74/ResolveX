using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ResolveX.DTOs.Ticket;
using ResolveX.Services;
using System.Security.Claims;

namespace ResolveX.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService ticketService;

        public TicketController(ITicketService ticketService)
        {
            this.ticketService = ticketService;
        }

        // GET USER INFORMATION FROM JWT

        private bool TryGetUserContext(
            out int companyId,
            out int userId,
            out string role)
        {
            companyId = 0;
            userId = 0;
            role = string.Empty;

            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

            return int.TryParse(companyIdClaim, out companyId) &&
                   int.TryParse(userIdClaim, out userId) &&
                   !string.IsNullOrEmpty(role);
        }

        // =========================================================
        // 1. CREATE TICKET
        // Only Employee
        // =========================================================

        [HttpPost("create")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> CreateTicket(CreateTicketRequest request)
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out _))
            {
                return Unauthorized("Invalid user or company information.");
            }

            bool result = await ticketService.CreateTicketAsync(
                request,
                companyId,
                userId);

            if (!result)
                return BadRequest("Invalid Company or User.");

            return Ok("Ticket created successfully.");
        }

        // =========================================================
        // 2. GET TICKET BY ID
        // CompanyAdmin, HR, Employee, Assigned Technician
        // =========================================================

        [HttpGet("{ticketId:int}")]
        [Authorize(Roles = "CompanyAdmin,HR,Employee,Technician")]
        public async Task<IActionResult> GetTicketById(int ticketId)
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out string role))
            {
                return Unauthorized("Invalid user or company information.");
            }

            var ticket = await ticketService.GetTicketByIdAsync(
                ticketId,
                companyId,
                userId,
                role);

            if (ticket == null)
                return NotFound("Ticket not found.");

            return Ok(ticket);
        }

        // =========================================================
        // 3. GET ALL TICKETS
        // CompanyAdmin, HR, Employee, Technician
        // Service applies ticket visibility rules.
        // =========================================================

        [HttpGet]
        [Authorize(Roles = "CompanyAdmin,HR,Employee,Technician")]
        public async Task<IActionResult> GetTicketList()
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out string role))
            {
                return Unauthorized("Invalid user or company information.");
            }

            var tickets = await ticketService.GetAllTicketsAsync(
                companyId,
                userId,
                role);

            if (tickets.Count == 0)
                return NotFound("No tickets found.");

            return Ok(tickets);
        }

        // =========================================================
        // 4. UPDATE TICKET
        // CompanyAdmin: Any company ticket
        // Employee: Own ticket only
        // =========================================================

        [HttpPut("{ticketId:int}/updateTicket")]
        [Authorize(Roles = "CompanyAdmin,Employee")]
        public async Task<IActionResult> UpdateTicketAsync(
            int ticketId,
            UpdateTicketRequest request)
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out string role))
            {
                return Unauthorized("Invalid user or company information.");
            }

            bool result = await ticketService.UpdateTicketAsync(
                ticketId,
                request,
                companyId,
                userId,
                role);

            if (!result)
                return NotFound("Ticket not found or access denied.");

            return Ok("Ticket updated successfully.");
        }

        // =========================================================
        // 5. CHANGE TICKET STATUS
        // CompanyAdmin: Any company ticket
        // Technician: Assigned tickets only
        // =========================================================

        [HttpPut("{ticketId:int}/status")]
        [Authorize(Roles = "CompanyAdmin,Technician")]
        public async Task<IActionResult> ChangeTicketStatus(
            int ticketId,
            ChangeTicketStatusRequest request)
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out _))
            {
                return Unauthorized("Invalid user or company information.");
            }

            bool result = await ticketService.ChangeTicketStatusAsync(
                ticketId,
                request,
                companyId,
                userId);

            if (!result)
                return BadRequest("Invalid ticket ID, user, or ticket status.");

            return Ok("Ticket status updated successfully.");
        }

        // =========================================================
        // 6. GET TICKET STATUS HISTORY
        // CompanyAdmin, HR, Employee, Assigned Technician
        // =========================================================

        [HttpGet("{ticketId:int}/status-history")]
        [Authorize(Roles = "CompanyAdmin,HR,Employee,Technician")]
        public async Task<IActionResult> GetTicketStatusHistory(int ticketId)
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out string role))
            {
                return Unauthorized("Invalid user or company information.");
            }

            var result = await ticketService.GetTicketStatusHistoryAsync(
                ticketId,
                companyId,
                userId,
                role);

            if (result.Count == 0)
                return NotFound("No status history found for this ticket.");

            return Ok(result);
        }

        // =========================================================
        // 7. ADD TICKET COMMENT
        // CompanyAdmin, HR, Employee, Technician
        // Service checks ticket ownership and assignment.
        // =========================================================

        [HttpPost("{ticketId:int}/comment")]
        [Authorize(Roles = "CompanyAdmin,HR,Employee,Technician")]
        public async Task<IActionResult> AddTicketComment(
            int ticketId,
            AddTicketCommentRequest request)
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out _))
            {
                return Unauthorized("Invalid user or company information.");
            }

            bool result = await ticketService.AddTicketCommentAsync(
                ticketId,
                request,
                companyId,
                userId);

            if (!result)
                return BadRequest("Invalid ticket, user, or access permission.");

            return Ok("Comment added successfully.");
        }

        // =========================================================
        // 8. ASSIGN TICKET TO TECHNICIAN
        // Only CompanyAdmin
        // =========================================================

        [HttpPut("{ticketId:int}/assign")]
        [Authorize(Roles = "CompanyAdmin")]
        public async Task<IActionResult> AssignTicketToAgent(
            int ticketId,
            AssignTicketRequest request)
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out _))
            {
                return Unauthorized("Invalid user or company information.");
            }

            bool result = await ticketService.AssignTicketToAgentAsync(
                ticketId,
                request,
                companyId,
                userId);

            if (!result)
                return BadRequest("Invalid ticket, agent, or access permission.");

            return Ok("Ticket assigned successfully.");
        }

        // =========================================================
        // 9. GET SLA BREACHED TICKETS
        // Only CompanyAdmin
        // =========================================================

        [HttpGet("sla-breached")]
        [Authorize(Roles = "CompanyAdmin")]
        public async Task<IActionResult> GetSlaBreachedTickets()
        {
            if (!TryGetUserContext(
                out int companyId,
                out _,
                out _))
            {
                return Unauthorized("Invalid company information.");
            }

            var tickets = await ticketService.GetSlaBreachedTicketsAsync(
                companyId);

            return Ok(tickets);
        }

        // =========================================================
        // 10. SMART ASSIGNMENT
        // Only CompanyAdmin
        // =========================================================

        [HttpPost("{ticketId:int}/smart-assign")]
        [Authorize(Roles = "CompanyAdmin")]
        public async Task<IActionResult> SmartAssignTicket(
            int ticketId,
            SmartAssignTicketRequest request)
        {
            if (!TryGetUserContext(
                out int companyId,
                out int userId,
                out _))
            {
                return Unauthorized("Invalid user or company information.");
            }

            bool result = await ticketService.SmartAssignTicketAsync(
                ticketId,
                request,
                companyId,
                userId);

            if (!result)
            {
                return BadRequest(
                    "Ticket not found, assignment not allowed, or no active technicians are available.");
            }

            return Ok(
                "Ticket successfully assigned to the technician with the lowest workload.");
        }
        // GET ALL COMMENTS OF A TICKET
        [HttpGet("{ticketId:int}/comments")]
        [Authorize(Roles = "CompanyAdmin,HR,Employee,Technician")]
        public async Task<IActionResult> GetTicketComments(int ticketId)
        {
            int companyId = int.Parse(User.FindFirst("CompanyId")!.Value);
            int userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            string role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)!.Value;

            var comments = await ticketService.GetTicketCommentsAsync(
                ticketId, companyId, userId, role);

            if (comments == null)
                return NotFound(new { message = "Ticket not found or access denied." });

            return Ok(comments);
        }
    }
}