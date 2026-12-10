using ResolveX.Data;
using ResolveX.DTOs.User;
using ResolveX.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ResolveX.Services
{
    public class UserService : IUserService
    {
        private readonly ResolveXDbContext context;
        private readonly IPasswordService passwordService;

        public UserService(
            ResolveXDbContext context,
            IPasswordService passwordService)
        {
            this.context = context;
            this.passwordService = passwordService;
        }

        // Generate secure temporary password.
        private string GenerateTemporaryPassword()
        {
            const string characters =
                "ABCDEFGHJKLMNPQRSTUVWXYZ" +
                "abcdefghijkmnopqrstuvwxyz" +
                "23456789@#$!";

            return new string(
                Enumerable.Range(0, 16)
                    .Select(_ => characters[
                        RandomNumberGenerator.GetInt32(characters.Length)])
                    .ToArray());
        }

        // 1. GET USER PROFILE

        public async Task<UserProfileResponse?> GetUserProfileAsync(int userId)
        {
            return await context.Users
                .Where(u => u.UserId == userId)
                .Select(u => new UserProfileResponse
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    ProfileImagePath = u.ProfileImagePath,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .FirstOrDefaultAsync();
        }

        // 2. UPDATE USER PROFILE
        public async Task<bool> UpdateUserProfileAsync(
            int userId,
            UpdateUserProfileRequest request)
        {
            // Step 1: Find the user.
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return false;

            // Step 2: Check whether another user already uses this email.
            bool emailExists = await context.Users.AnyAsync(u =>
                u.Email == request.Email &&
                u.UserId != userId);

            if (emailExists)
                return false;

            // Step 3: Update profile details.
            user.FullName = request.FullName;
            user.Email = request.Email;
            user.ProfileImagePath = request.ProfileImagePath;
            user.UpdatedAt = DateTime.UtcNow;

            // Step 4: Save changes.
            await context.SaveChangesAsync();

            return true;
        }

        // 3. CREATE HR ACCOUNT
        // Only CompanyAdmin can create HR.

        public async Task<bool> CreateHrAsync(
            CreateHrRequest request,
            int companyId,
            int createdByUserId)
        {
            bool companyExists = await context.Companies
                .AnyAsync(c =>
                    c.CompanyId == companyId &&
                    c.IsActive &&
                    c.IsApproved &&
                    c.ApprovalStatus == "Approved");

            if (!companyExists)
                return false;

            bool adminExists = await context.CompanyMemberships
                .AnyAsync(m =>
                    m.CompanyId == companyId &&
                    m.UserId == createdByUserId &&
                    m.Role == "CompanyAdmin" &&
                    m.IsActive &&
                    m.User.IsActive);

            if (!adminExists)
                return false;

            bool emailExists = await context.Users
                .AnyAsync(u => u.Email == request.Email);

            if (emailExists)
                return false;

            using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
                var user = new User
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                user.PasswordHash = passwordService.HashPassword(
                    user,
                    request.Password);

                context.Users.Add(user);

                await context.SaveChangesAsync();

                var membership = new CompanyMembership
                {
                    CompanyId = companyId,
                    UserId = user.UserId,
                    Role = "HR",
                    DepartmentId = null,
                    IsActive = true,
                    JoinedAt = DateTime.UtcNow
                };

                context.CompanyMemberships.Add(membership);

                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // 4. CREATE EMPLOYEE ACCOUNT
        // Only HR can create Employee.

        public async Task<CreateUserResponse?> CreateEmployeeAsync(
            CreateEmployeeRequest request,
            int companyId,
            int createdByUserId)
        {
            bool companyExists = await context.Companies
                .AnyAsync(c =>
                    c.CompanyId == companyId &&
                    c.IsActive &&
                    c.IsApproved &&
                    c.ApprovalStatus == "Approved");

            if (!companyExists)
                return null;

            bool hrExists = await context.CompanyMemberships
                .AnyAsync(m =>
                    m.CompanyId == companyId &&
                    m.UserId == createdByUserId &&
                    m.Role == "HR" &&
                    m.IsActive &&
                    m.User.IsActive);

            if (!hrExists)
                return null;

            bool emailExists = await context.Users
                .AnyAsync(u => u.Email == request.Email);

            if (emailExists)
                return null;

            using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
                string temporaryPassword = GenerateTemporaryPassword();

                var user = new User
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    IsActive = true,
                    MustChangePassword = true,
                    CreatedAt = DateTime.UtcNow
                };

                user.PasswordHash = passwordService.HashPassword(
                    user,
                    temporaryPassword);

                context.Users.Add(user);

                await context.SaveChangesAsync();

                var membership = new CompanyMembership
                {
                    CompanyId = companyId,
                    UserId = user.UserId,
                    Role = "Employee",
                    DepartmentId = null,
                    IsActive = true,
                    JoinedAt = DateTime.UtcNow
                };

                context.CompanyMemberships.Add(membership);

                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new CreateUserResponse
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    TemporaryPassword = temporaryPassword
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // 5. CREATE TECHNICIAN ACCOUNT
        // Only HR can create Technician.

        public async Task<CreateUserResponse?> CreateTechnicianAsync(
            CreateTechnician request,
            int companyId,
            int createdByUserId)
        {
            bool companyExists = await context.Companies
                .AnyAsync(c =>
                    c.CompanyId == companyId &&
                    c.IsActive &&
                    c.IsApproved &&
                    c.ApprovalStatus == "Approved");

            if (!companyExists)
                return null;

            bool hrExists = await context.CompanyMemberships
                .AnyAsync(m =>
                    m.CompanyId == companyId &&
                    m.UserId == createdByUserId &&
                    m.Role == "HR" &&
                    m.IsActive &&
                    m.User.IsActive);

            if (!hrExists)
                return null;

            bool emailExists = await context.Users
                .AnyAsync(u => u.Email == request.Email);

            if (emailExists)
                return null;

            using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
                string temporaryPassword = GenerateTemporaryPassword();

                var user = new User
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    IsActive = true,
                    MustChangePassword = true,
                    CreatedAt = DateTime.UtcNow
                };

                user.PasswordHash = passwordService.HashPassword(
                    user,
                    temporaryPassword);

                context.Users.Add(user);

                await context.SaveChangesAsync();

                var membership = new CompanyMembership
                {
                    CompanyId = companyId,
                    UserId = user.UserId,
                    Role = "Technician",
                    DepartmentId = null,
                    IsActive = true,
                    JoinedAt = DateTime.UtcNow
                };

                context.CompanyMemberships.Add(membership);

                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new CreateUserResponse
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    TemporaryPassword = temporaryPassword
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        // 6. GET COMPANY USERS

        public async Task<List<CompanyUserResponse>> GetCompanyUsersAsync(
            int companyId,
            string requesterRole,
            string? search)
        {
            var query = context.CompanyMemberships
                .Where(m =>
                    m.CompanyId == companyId &&
                    m.IsActive &&
                    m.User.IsActive
                );

            // HR can view only Employees and Technicians.
            if (requesterRole == "HR")
            {
                query = query.Where(m =>
                    m.Role == "Employee" ||
                    m.Role == "Technician"
                );
            }
            // CompanyAdmin can view HR, Employees and Technicians.
            else if (requesterRole == "CompanyAdmin")
            {
                query = query.Where(m =>
                    m.Role == "HR" ||
                    m.Role == "Employee" ||
                    m.Role == "Technician"
                );
            }
            else
            {
                return new List<CompanyUserResponse>();
            }

            // Search by name or email.
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m =>
                    m.User.FullName.Contains(search) ||
                    m.User.Email.Contains(search)
                );
            }

            return await query
                .OrderBy(m => m.User.FullName)
                .Select(m => new CompanyUserResponse
                {
                    UserId = m.User.UserId,
                    FullName = m.User.FullName,
                    Email = m.User.Email,
                    Role = m.Role,
                    IsActive = m.User.IsActive,
                    CreatedAt = m.User.CreatedAt
                })
                .ToListAsync();
        }
    }
}