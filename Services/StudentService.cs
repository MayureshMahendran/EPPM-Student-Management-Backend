using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using ERPM_Backend.Common;
using ERPM_Backend.Data;
using ERPM_Backend.DTOs;
using ERPM_Backend.DTOs.Students;
using ERPM_Backend.Models;
using ERPM_Backend.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ERPM_Backend.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _db;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly UserManager<User> _userManager;

        public StudentService(ApplicationDbContext db, RoleManager<IdentityRole<Guid>> roleManager, UserManager<User> userManager)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Get students 
        public async Task<ApiResponse<PagedResponse<StudentDetailsDto>>> GetStudentsAsync(Guid? id, int pageNumber, int pageSize, string? search, string? sortBy, string? sortDirection, string? status, string? faculty, string? studentNumber, string? email)
        {
            var query = from u in _db.Users
                        join p in _db.StudentProfiles on u.Id equals p.UserId into g
                        from p in g.DefaultIfEmpty()
                        where p != null
                        select new { u, p };

            if (id.HasValue)
            {
                query = query.Where(x => x.u.Id == id.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(x => x.u.FirstName!.ToLower().Contains(s) || x.u.LastName!.ToLower().Contains(s) || x.p.StudentId.ToLower().Contains(s) || x.u.Email!.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(faculty))
            {
                var f = faculty.ToLower();
                query = query.Where(x => x.p.Faculty != null && x.p.Faculty.ToLower() == f);
            }

            if (!string.IsNullOrWhiteSpace(studentNumber))
            {
                var sn = studentNumber.ToLower();
                query = query.Where(x => x.p.StudentId.ToLower() == sn);
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                var em = email.ToLower();
                query = query.Where(x => x.u.Email != null && x.u.Email.ToLower() == em);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (Enum.TryParse<UserStatus>(status, true, out var st))
                {
                    query = query.Where(x => x.u.Status == st);
                }
            }

            // Sorting
            var isAsc = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "firstname":
                        query = isAsc ? query.OrderBy(x => x.u.FirstName) : query.OrderByDescending(x => x.u.FirstName);
                        break;
                    case "lastname":
                        query = isAsc ? query.OrderBy(x => x.u.LastName) : query.OrderByDescending(x => x.u.LastName);
                        break;
                    case "studentid":
                        query = isAsc ? query.OrderBy(x => x.p.StudentId) : query.OrderByDescending(x => x.p.StudentId);
                        break;
                    default:
                        query = query.OrderBy(x => x.u.RegisteredAt);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(x => x.u.RegisteredAt);
            }

            var total = await query.CountAsync();

            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var items = await query.Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new StudentDetailsDto
                {
                    UserId = x.u.Id,
                    Email = x.u.Email!,
                    FirstName = x.u.FirstName!,
                    LastName = x.u.LastName!,
                    PhoneNumber = x.u.PhoneNumber ?? string.Empty,
                    StudentId = x.p.StudentId,
                    MedRegNo = x.p.MedRegNo,
                    Faculty = x.p.Faculty,
                    GradYear = x.p.GradYear,
                    Status = x.u.Status.ToString()
                })
                .ToListAsync();

            var paged = new PagedResponse<StudentDetailsDto>
            {
                Items = items,
                TotalCount = total,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return ApiResponse<PagedResponse<StudentDetailsDto>>.Ok(paged);
        }

        // Student registration 
        public async Task<ApiResponse<object>> StudentRegisterAsync(RegisterRequest request)
        {
            // check email
            var existing = await _userManager.FindByEmailAsync(request.Email);
            if (existing != null)
                return ApiResponse<object>.Fail(new[] { "Email already in use" }, "Validation failed");

            // Generate StudentId (sequential numeric, zero-padded to 5 digits: 00001)
            var ids = await _db.StudentProfiles.Select(s => s.StudentId).ToListAsync();
            int max = 0;
            foreach (var id in ids)
            {
                if (string.IsNullOrWhiteSpace(id))
                    continue;
                var digits = new string(id.Where(char.IsDigit).ToArray());
                if (int.TryParse(digits, out var n))
                {
                    if (n > max) max = n;
                }
            }
            var next = max + 1;
            var studentId = next.ToString("D5"); // e.g., 00001

            var user = new User
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                RegisteredAt = DateTime.UtcNow,
                Status = UserStatus.Active
            };

            // default password: StudentId + @123
            var password = studentId + "@123";

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                return ApiResponse<object>.Fail(createResult.Errors.Select(e => e.Description), "Failed to create user");
            }

            // create profile
            var profile = new StudentProfile
            {
                UserId = user.Id,
                StudentId = studentId,
                MedRegNo = request.MedRegNo,
                GradYear = request.GradYear,
                Faculty = request.Faculty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.StudentProfiles.Add(profile);
            await _db.SaveChangesAsync();

            // ensure role and assign default Student role
            var roleName = "Student";
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
            }

            await _userManager.AddToRoleAsync(user, roleName);

            return ApiResponse<object>.Ok(new { user.Id }, "Registration successful");
        }

        // Update student 
        public async Task<ApiResponse<StudentDetailsDto>> UpdateStudentAsync(Guid id, StudentUpdateRequest request)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
                return ApiResponse<StudentDetailsDto>.Fail(new[] { "User not found" });

            var profile = await _db.StudentProfiles.FindAsync(id);

            // Check duplicate email if changed
            if (user.Email != request.Email)
            {
                var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (existingUser != null)
                {
                    return ApiResponse<StudentDetailsDto>.Fail(new[] { "Email is already in use" });
                }
            }

            // update user
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.UserName = request.Email;
            user.PhoneNumber = request.PhoneNumber;

            if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<UserStatus>(request.Status, true, out var st))
            {
                user.Status = st;
            }

            // update profile
            if (profile != null)
            {
                profile.Faculty = request.Faculty;
                profile.MedRegNo = request.MedRegNo;
                profile.GradYear = request.GradYear;
                profile.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            var dto = new StudentDetailsDto
            {
                UserId = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName!,
                LastName = user.LastName!,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                StudentId = profile?.StudentId ?? string.Empty,
                MedRegNo = profile?.MedRegNo,
                GradYear = profile?.GradYear,
                Faculty = profile?.Faculty,
                Status = user.Status.ToString()
            };

            return ApiResponse<StudentDetailsDto>.Ok(dto, "Updated successfully");
        }

        // Delete student (hard delete)
        public async Task<ApiResponse<object>> DeleteStudentAsync(Guid id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
                return ApiResponse<object>.Fail(new[] { "User not found" });

            var profile = await _db.StudentProfiles.FindAsync(id);
            if (profile != null)
            {
                _db.StudentProfiles.Remove(profile);
            }
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return ApiResponse<object>.Ok(new { id = user.Id }, "User deleted successfully");
        }

        // Soft delete student (set status to Inactive)
        public async Task<ApiResponse<object>> SoftDeleteStudentAsync(Guid id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
                return ApiResponse<object>.Fail(new[] { "User not found" });

            user.Status = UserStatus.Inactive;
            await _db.SaveChangesAsync();

            return ApiResponse<object>.Ok(new { id = user.Id }, "User deleted successfully");
        }


        // Autocomplete Search tuned for StudentId & (FirstName, LastName) indexes
        public async Task<ApiResponse<PagedResponse<StudentAutocompleteDto>>> GetStudentAutocompleteAsync(
            string? query,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 50);

            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
            {
                return ApiResponse<PagedResponse<StudentAutocompleteDto>>.Ok(new PagedResponse<StudentAutocompleteDto>
                {
                    Items = Enumerable.Empty<StudentAutocompleteDto>(),
                    TotalCount = 0,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                });
            }

            var q = query.Trim();

            // 1. AsNoTracking() avoids change tracking allocations
            // 2. StartsWith utilizes B-Tree index seeks on StudentId and (FirstName, LastName)
            var baseQuery = from u in _db.Users.AsNoTracking()
                            join p in _db.StudentProfiles.AsNoTracking() on u.Id equals p.UserId
                            where (p.StudentId.StartsWith(q) ||
                                   (u.FirstName != null && u.FirstName.StartsWith(q)) ||
                                   (u.LastName != null && u.LastName.StartsWith(q)) ||
                                   p.StudentId.Contains(q) ||
                                   (u.FirstName != null && u.FirstName.Contains(q)) ||
                                   (u.LastName != null && u.LastName.Contains(q)))
                            select new { u, p };

            // Prioritize prefix matches so index-seek matches appear at the top
            var orderedQuery = baseQuery
                .OrderByDescending(x => x.p.StudentId.StartsWith(q))
                .ThenByDescending(x => x.u.FirstName!.StartsWith(q))
                .ThenByDescending(x => x.u.LastName!.StartsWith(q))
                .ThenBy(x => x.u.FirstName)
                .ThenBy(x => x.u.LastName);

            // Fetch (pageSize + 1) to determine if another page exists without a full COUNT(*) scan
            var rawItems = await orderedQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize + 1)
                .Select(x => new StudentAutocompleteDto
                {
                    UserId = x.u.Id,
                    StudentId = x.p.StudentId,
                    MedRegNo = x.p.MedRegNo,
                    FullName = (x.u.FirstName + " " + x.u.LastName).Trim(),
                    Email = x.u.Email ?? string.Empty,
                    Faculty = x.p.Faculty
                })
                .ToListAsync(cancellationToken);

            var hasMore = rawItems.Count > pageSize;
            var items = hasMore ? rawItems.Take(pageSize).ToList() : rawItems;

            var paged = new PagedResponse<StudentAutocompleteDto>
            {
                Items = items,
                TotalCount = hasMore ? (pageNumber * pageSize) + 1 : (pageNumber - 1) * pageSize + items.Count,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return ApiResponse<PagedResponse<StudentAutocompleteDto>>.Ok(paged);
        }
    }
}
