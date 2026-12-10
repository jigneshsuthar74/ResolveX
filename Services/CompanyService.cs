using Microsoft.EntityFrameworkCore;
using ResolveX.Data;
using ResolveX.DTOs.Company;
using ResolveX.Models;

namespace ResolveX.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ResolveXDbContext context;

        private readonly IPasswordService passwordService;
        
        // Constructor: Dependency Injection provides DbContext.
        public CompanyService(ResolveXDbContext context,IPasswordService passwordService)
        {
            this.context = context;

            this.passwordService = passwordService;
        }


        public async Task<bool> RegisterCompanyAsync(CompanyRegisterRequest request)
        {
            // Step 1: Check whether company email already exists.

            bool CompanyemailExist = await context.Companies.AnyAsync(e => e.CompanyEmail == request.CompanyEmail);

            if (CompanyemailExist)
            {
                return false;
            }

            // Step 2: Check whether admin email already exists.

            bool adminEmailExists = await context.Users.AnyAsync(u => u.Email == request.AdminEmail);

            if (adminEmailExists)
            {
                return false;
            }
            // Step 2: Generate a unique CompanyCode.


            string companyCode;

            do
            {
                companyCode = "RX-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

            } while (await context.Companies.AnyAsync(c => c.CompanyCode == companyCode));


            // Step 4: Start database transaction.

            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {


                // Step 3: Create a new company object.

                var newcompany = new Company
                {
                    CompanyName = request.CompanyName,
                    CompanyCode = companyCode,
                    CompanyType = request.CompanyType,
                    CompanyEmail = request.CompanyEmail,
                    Phone = request.Phone,
                    Website = request.Website,
                    Address = request.Address,
                    City = request.City,
                    State = request.State,
                    Country = request.Country,
                    PostalCode = request.PostalCode,

                    // Company must wait for Platform Admin approval.
                    IsApproved = false,

                    // New company is active but not yet approved.
                    IsActive = true,

                    ApprovalStatus = "Pending",

                    CreatedAt = DateTime.UtcNow

                };

                // Step 4: Add company to database context.

                context.Companies.Add(newcompany);

                // Step 5: Save company in SQL Server.

                await context.SaveChangesAsync();

                // Step 7: Create first Company Admin user.

                var newUser = new User
                {
                    FullName = request.AdminFullName,
                    Email = request.AdminEmail,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                // Step 8: Hash the admin password.

                newUser.PasswordHash = passwordService.HashPassword(newUser, request.AdminPassword);


                // Step 9: Insert User into database.

                context.Users.Add(newUser);

                await context.SaveChangesAsync();

                // Step 10: Create Company Membership.

                var membership = new CompanyMembership
                {
                    CompanyId = newcompany.CompanyId,
                    UserId = newUser.UserId,
                    Role = "CompanyAdmin",
                    DepartmentId = null,
                    IsActive = true,
                    JoinedAt = DateTime.UtcNow
                };

                // Step 11: Insert membership into database.

                context.CompanyMemberships.Add(membership);

                await context.SaveChangesAsync();

                // Step 12: Commit transaction.

                await transaction.CommitAsync();

                return true;

            }

            catch
            {
                // If anything fails, undo all database changes.

                await transaction.RollbackAsync();

                throw;
            }
        }
        
        public async Task<bool> UpdateCompanyApprovalAsync(int companyId, CompanyApprovalRequest request)
        {
            // Step 1: Find the company using CompanyId.

            var company = await context.Companies.FirstOrDefaultAsync(c=>c.CompanyId == companyId);


            if (company == null)
            {
                return false;
            }

            company.ApprovalStatus = request.ApprovalStatus;

            if(request.ApprovalStatus== "Approved")
            {
                company.IsApproved = true;
                company.IsActive = true;
            }
            else
            {
                company.IsApproved = false;
                company.IsActive = false;
            }


            await context.SaveChangesAsync();


            return true;
        }

        public async Task<List<PendingCompanyResponse>> GetPendingCompaniesAsync()
        {
            var pendingCompanies = await context.Companies
                .Where(c => c.ApprovalStatus == "Pending")
                .Select(c => new PendingCompanyResponse
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
                    CompanyCode = c.CompanyCode,
                    CompanyType = c.CompanyType,
                    CompanyEmail = c.CompanyEmail,
                    Phone = c.Phone,
                    Website = c.Website,
                    Address = c.Address,
                    City = c.City,
                    State = c.State,
                    Country = c.Country,
                    PostalCode = c.PostalCode,
                    CreatedAt = c.CreatedAt
                })

                  .OrderByDescending(c => c.CreatedAt)
                  .ToListAsync();


            return pendingCompanies;
        }
        public async Task<CompanyProfileResponse?> GetCompanyProfileAsync(int companyId)
        {
            // Step 1: Find the company using CompanyId.
            var company = await context.Companies
                .Where(c => c.CompanyId == companyId)

                // Step 2: Select only the required company details.
                .Select(c => new CompanyProfileResponse
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
                    CompanyCode = c.CompanyCode,
                    CompanyType = c.CompanyType,
                    CompanyEmail = c.CompanyEmail,
                    Phone = c.Phone,
                    Website = c.Website,
                    Address = c.Address,
                    City = c.City,
                    State = c.State,
                    Country = c.Country,
                    PostalCode = c.PostalCode,
                    ApprovalStatus = c.ApprovalStatus,
                    CreatedAt = c.CreatedAt
                }).FirstOrDefaultAsync();

            // Step 4: Return company details or null.
            return company;

        }    
        
        public async Task<bool> UpdateCompanyProfileAsync(int companyId,UpdateCompanyProfileRequest request)
        {
            var company = await context.Companies.FirstOrDefaultAsync(c=>c.CompanyId==companyId);

            if(company == null)
            {
                return false;
            }
                
            company.CompanyName = request.CompanyName;
            company.CompanyType = request.CompanyType;
            company.CompanyEmail = request.CompanyEmail;
            company.Phone = request.Phone;
            company.Website = request.Website;
            company.Address = request.Address;
            company.City = request.City;
            company.State = request.State;
            company.Country = request.Country;
            company.PostalCode = request.PostalCode;


            await context.SaveChangesAsync();


            return true;
               
        }

        public async Task<List<CompanyMembershipResponse>> GetCompanyMembershipsAsync(int companyId)
        {
            // Retrieve data from SQL Server VIEW.
            var memberships = await context.Database
                .SqlQuery<CompanyMembershipResponse>($"""
            SELECT
                MembershipId,
                UserId,
                FullName,
                Email,
                Role,
                DepartmentId,
                DepartmentName,
                IsActive,
                JoinedAt
            FROM dbo.CompanyMembershipDetails
            WHERE CompanyId = {companyId}
        """)
                .ToListAsync();

            return memberships;
        }
    }
    }
