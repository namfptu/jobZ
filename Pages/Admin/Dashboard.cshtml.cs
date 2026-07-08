using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public DashboardModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        // View Lists
        public List<User> UsersList { get; set; } = new();
        public List<JobPost> PendingJobs { get; set; } = new();
        public List<Report> ActiveReports { get; set; } = new();

        // System Statistics
        public int TotalUsers { get; set; }
        public int TotalJobs { get; set; }
        public int TotalApplications { get; set; }
        public int ActiveStudents { get; set; }
        public int ActiveRecruiters { get; set; }

        // Chart Data - New Users over time
        public string ChartNewUsersByDayLabels { get; set; } = "[]";
        public string ChartNewUsersByDayData { get; set; } = "[]";
        public string ChartNewUsersByWeekLabels { get; set; } = "[]";
        public string ChartNewUsersByWeekData { get; set; } = "[]";
        public string ChartNewUsersByMonthLabels { get; set; } = "[]";
        public string ChartNewUsersByMonthData { get; set; } = "[]";

        // Chart Data - Jobs vs Applications comparison
        public string ChartCompareLabels { get; set; } = "[]";
        public string ChartCompareJobsData { get; set; } = "[]";
        public string ChartCompareAppsData { get; set; } = "[]";

        // Chart Data - Application Status Distribution
        public string ChartAppStatusLabels { get; set; } = "[]";
        public string ChartAppStatusData { get; set; } = "[]";

        // Chart Data - Jobs by Category
        public string ChartCategoryLabels { get; set; } = "[]";
        public string ChartCategoryData { get; set; } = "[]";

        // Chart Data - Top 5 jobs with most applicants
        public string ChartTopJobsLabels { get; set; } = "[]";
        public string ChartTopJobsData { get; set; } = "[]";

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadDashboardDataAsync();
            return Page();
        }

        private async Task LoadDashboardDataAsync()
        {
            // Calculate Stats
            TotalUsers = await _context.Users.CountAsync();
            TotalJobs = await _context.JobPosts.CountAsync();
            TotalApplications = await _context.Applications.CountAsync();
            ActiveStudents = await _context.Users.CountAsync(u => u.Role == "Student" && u.Status == "Active");
            ActiveRecruiters = await _context.Users.CountAsync(u => u.Role == "Recruiter" && u.Status == "Active");

            // ===== ADMIN CHART DATA =====
            var today = DateTime.Today;

            // --- New Users by Day (last 7 days) ---
            var usersByDay = Enumerable.Range(0, 7)
                .Select(i => today.AddDays(-6 + i))
                .Select(date => {
                    var startDate = date.Date;
                    var endDate = startDate.AddDays(1);
                    return new {
                        Label = startDate.ToString("dd/MM"),
                        Count = _context.Users.Count(u => u.CreatedAt >= startDate && u.CreatedAt < endDate)
                    };
                }).ToList();
            ChartNewUsersByDayLabels = System.Text.Json.JsonSerializer.Serialize(usersByDay.Select(x => x.Label));
            ChartNewUsersByDayData = System.Text.Json.JsonSerializer.Serialize(usersByDay.Select(x => x.Count));

            // --- New Users by Week (last 4 weeks) ---
            var usersByWeek = Enumerable.Range(0, 4)
                .Select(i => {
                    var weekEnd = today.AddDays(-(i * 7));
                    var weekStart = weekEnd.AddDays(-6);
                    var endBound = weekEnd.Date.AddDays(1);
                    return new {
                        Label = $"{weekStart:dd/MM} - {weekEnd:dd/MM}",
                        Count = _context.Users.Count(u => u.CreatedAt >= weekStart.Date && u.CreatedAt < endBound)
                    };
                }).Reverse().ToList();
            ChartNewUsersByWeekLabels = System.Text.Json.JsonSerializer.Serialize(usersByWeek.Select(x => x.Label));
            ChartNewUsersByWeekData = System.Text.Json.JsonSerializer.Serialize(usersByWeek.Select(x => x.Count));

            // --- New Users by Month (last 6 months) ---
            var usersByMonth = Enumerable.Range(0, 6)
                .Select(i => {
                    var month = today.AddMonths(-5 + i);
                    var startMonth = new DateTime(month.Year, month.Month, 1);
                    var endMonth = startMonth.AddMonths(1);
                    return new {
                        Label = month.ToString("MM/yyyy"),
                        Count = _context.Users.Count(u => u.CreatedAt >= startMonth && u.CreatedAt < endMonth)
                    };
                }).ToList();
            ChartNewUsersByMonthLabels = System.Text.Json.JsonSerializer.Serialize(usersByMonth.Select(x => x.Label));
            ChartNewUsersByMonthData = System.Text.Json.JsonSerializer.Serialize(usersByMonth.Select(x => x.Count));

            // --- Jobs vs Applications by Month (last 6 months) ---
            var compareData = Enumerable.Range(0, 6)
                .Select(i => {
                    var month = today.AddMonths(-5 + i);
                    var startMonth = new DateTime(month.Year, month.Month, 1);
                    var endMonth = startMonth.AddMonths(1);
                    return new {
                        Label = month.ToString("MM/yyyy"),
                        Jobs = _context.JobPosts.Count(j => j.PostDate >= startMonth && j.PostDate < endMonth),
                        Apps = _context.Applications.Count(a => a.ApplyDate >= startMonth && a.ApplyDate < endMonth)
                    };
                }).ToList();
            ChartCompareLabels = System.Text.Json.JsonSerializer.Serialize(compareData.Select(x => x.Label));
            ChartCompareJobsData = System.Text.Json.JsonSerializer.Serialize(compareData.Select(x => x.Jobs));
            ChartCompareAppsData = System.Text.Json.JsonSerializer.Serialize(compareData.Select(x => x.Apps));

            // --- Application Status Distribution ---
            var statusGroups = _context.Applications
                .GroupBy(a => a.Status ?? "Unknown")
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();
            ChartAppStatusLabels = System.Text.Json.JsonSerializer.Serialize(statusGroups.Select(x => x.Status));
            ChartAppStatusData = System.Text.Json.JsonSerializer.Serialize(statusGroups.Select(x => x.Count));

            // --- Jobs by Category ---
            var categoryData = _context.JobPosts
                .Where(j => j.CategoryId != null)
                .GroupBy(j => j.Category!.CategoryName ?? "Khác")
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();
            ChartCategoryLabels = System.Text.Json.JsonSerializer.Serialize(categoryData.Select(x => x.Category));
            ChartCategoryData = System.Text.Json.JsonSerializer.Serialize(categoryData.Select(x => x.Count));

            // --- Top 5 Jobs with Most Applicants ---
            var topJobs = _context.JobPosts
                .Include(j => j.Applications)
                .Where(j => j.Applications.Any())
                .ToList() // fetch first to use string operations
                .Select(j => new { Title = j.Title.Length > 25 ? j.Title.Substring(0, 25) + "..." : j.Title, Count = j.Applications.Count })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();
            ChartTopJobsLabels = System.Text.Json.JsonSerializer.Serialize(topJobs.Select(x => x.Title));
            ChartTopJobsData = System.Text.Json.JsonSerializer.Serialize(topJobs.Select(x => x.Count));

            // Load Users (Exclude Admin themselves)
            var currentUserIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(currentUserIdStr, out int currentUserId);
            UsersList = await _context.Users
                .Where(u => u.UserId != currentUserId)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            // Load Pending Jobs
            PendingJobs = await _context.JobPosts
                .Include(j => j.Category)
                .Include(j => j.Location)
                .Include(j => j.Recruiter)
                .Where(j => j.Status == "Pending")
                .OrderByDescending(j => j.PostDate)
                .ToListAsync();

            // Load Active Reports
            ActiveReports = await _context.Reports
                .Include(r => r.Reporter)
                .Include(r => r.ReportedUser)
                .Where(r => r.Status == "Pending")
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostApproveJobAsync(int id)
        {
            var job = await _context.JobPosts.Include(j => j.Recruiter).FirstOrDefaultAsync(j => j.JobId == id);
            if (job != null)
            {
                job.Status = "Active";

                // Notify Recruiter
                if (job.Recruiter != null && job.Recruiter.UserId.HasValue)
                {
                    var notif = new Notification
                    {
                        UserId = job.Recruiter.UserId.Value,
                        Title = "Tin tuyển dụng đã được duyệt",
                        Content = $"Tin tuyển dụng '{job.Title}' của bạn đã được duyệt và đăng công khai trên hệ thống.",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    _context.Notifications.Add(notif);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã phê duyệt tin tuyển dụng!";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectJobAsync(int id)
        {
            var job = await _context.JobPosts.Include(j => j.Recruiter).FirstOrDefaultAsync(j => j.JobId == id);
            if (job != null)
            {
                job.Status = "Rejected";

                // Notify Recruiter
                if (job.Recruiter != null && job.Recruiter.UserId.HasValue)
                {
                    var notif = new Notification
                    {
                        UserId = job.Recruiter.UserId.Value,
                        Title = "Tin tuyển dụng bị từ chối",
                        Content = $"Rất tiếc! Tin tuyển dụng '{job.Title}' đã bị từ chối phê duyệt do không đúng quy định.",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    _context.Notifications.Add(notif);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã từ chối tin tuyển dụng.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostBlockUserAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (user != null)
            {
                if (user.Status == "Active")
                {
                    user.Status = "Blocked";
                    TempData["SuccessMessage"] = $"Đã khóa tài khoản {user.FullName}.";
                }
                else
                {
                    user.Status = "Active";
                    TempData["SuccessMessage"] = $"Đã mở khóa tài khoản {user.FullName}.";
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteUserAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.StudentProfile)
                .Include(u => u.RecruiterProfile)
                .Include(u => u.Notifications)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user != null)
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Clean Student relations
                        if (user.StudentProfile != null)
                        {
                            var studentId = user.StudentProfile.StudentId;
                            var savedJobs = _context.SavedJobs.Where(s => s.StudentId == studentId);
                            var apps = _context.Applications.Where(a => a.StudentId == studentId);
                            _context.SavedJobs.RemoveRange(savedJobs);
                            _context.Applications.RemoveRange(apps);
                            _context.StudentProfiles.Remove(user.StudentProfile);
                        }

                        // Clean Recruiter relations
                        if (user.RecruiterProfile != null)
                        {
                            var recruiterId = user.RecruiterProfile.RecruiterId;
                            var jobs = _context.JobPosts.Where(j => j.RecruiterId == recruiterId);
                            foreach (var j in jobs)
                            {
                                var apps = _context.Applications.Where(a => a.JobId == j.JobId);
                                var saved = _context.SavedJobs.Where(s => s.JobId == j.JobId);
                                _context.Applications.RemoveRange(apps);
                                _context.SavedJobs.RemoveRange(saved);
                            }
                            _context.JobPosts.RemoveRange(jobs);
                            _context.RecruiterProfiles.Remove(user.RecruiterProfile);
                        }

                        // Clean notifications and reports
                        _context.Notifications.RemoveRange(user.Notifications);
                        var reports = _context.Reports.Where(r => r.ReporterId == id || r.ReportedUserId == id);
                        _context.Reports.RemoveRange(reports);

                        _context.Users.Remove(user);

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        TempData["SuccessMessage"] = "Đã xóa vĩnh viễn tài khoản người dùng và tất cả các thông tin liên quan.";
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        TempData["ErrorMessage"] = $"Lỗi khi xóa người dùng: {ex.Message}";
                    }
                }
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostResolveReportAsync(int id)
        {
            var report = await _context.Reports.FirstOrDefaultAsync(r => r.ReportId == id);
            if (report != null)
            {
                report.Status = "Resolved";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xử lý và lưu trữ báo cáo vi phạm.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSendGlobalNotificationAsync(string title, string content)
        {
            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(content))
            {
                TempData["ErrorMessage"] = "Tiêu đề và nội dung thông báo hệ thống không được bỏ trống.";
                return RedirectToPage();
            }

            var allUsers = await _context.Users.ToListAsync();
            foreach (var u in allUsers)
            {
                var notif = new Notification
                {
                    UserId = u.UserId,
                    Title = "[Hệ thống] " + title,
                    Content = content,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                _context.Notifications.Add(notif);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã gửi thông báo hệ thống tới {allUsers.Count} người dùng.";

            return RedirectToPage();
        }
    }
}
