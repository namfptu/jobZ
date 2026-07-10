using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages
{
    public class IndexModel : PageModel
    {
        private readonly StudentJobZoneContext _context;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(StudentJobZoneContext context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Search & Filter Bindings
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SelectedCategoryId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedProvince { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedWard { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedWorkType { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedSalaryRange { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortOrder { get; set; } = "newest";

        // View Models
        public List<JobPost> JobList { get; set; } = new();
        public List<JobCategory> Categories { get; set; } = new();

        // System Statistics
        public int StatTotalJobs { get; set; }
        public int StatTotalStudents { get; set; }
        public int StatTotalRecruiters { get; set; }
        public int StatTotalApplications { get; set; }
        public int StatCompletedJobs { get; set; }

        // Chart Data - Jobs posted over time
        public string ChartJobsByDayLabels { get; set; } = "[]";
        public string ChartJobsByDayData { get; set; } = "[]";
        public string ChartJobsByWeekLabels { get; set; } = "[]";
        public string ChartJobsByWeekData { get; set; } = "[]";
        public string ChartJobsByMonthLabels { get; set; } = "[]";
        public string ChartJobsByMonthData { get; set; } = "[]";

        // Chart Data - Accepted applications over time
        public string ChartAcceptedByDayLabels { get; set; } = "[]";
        public string ChartAcceptedByDayData { get; set; } = "[]";
        public string ChartAcceptedByWeekLabels { get; set; } = "[]";
        public string ChartAcceptedByWeekData { get; set; } = "[]";
        public string ChartAcceptedByMonthLabels { get; set; } = "[]";
        public string ChartAcceptedByMonthData { get; set; } = "[]";

        public async Task OnGetAsync()
        {
            // Populate filter lists
            Categories = await _context.JobCategories.OrderBy(c => c.CategoryName).ToListAsync();

            // Calculate Statistics
            StatTotalJobs = await _context.JobPosts.CountAsync(j => j.Status == "Active");
            StatTotalStudents = await _context.Users.CountAsync(u => u.Role == "Student" && u.Status == "Active");
            StatTotalRecruiters = await _context.Users.CountAsync(u => u.Role == "Recruiter" && u.Status == "Active");
            StatTotalApplications = await _context.Applications.CountAsync(a => a.Status == "Accepted" || a.Status == "Completed");
            //////////
            StatCompletedJobs = await _context.Applications
            .CountAsync(a => a.Status == "Completed");

            // ===== CHART DATA COMPUTATION =====
            var today = DateTime.Today;

            // --- Jobs by Day (last 7 days) ---
            var jobsByDay = Enumerable.Range(0, 7)
                .Select(i => today.AddDays(-6 + i))
                .Select(date => {
                    var startDate = date.Date;
                    var endDate = startDate.AddDays(1);
                    return new {
                        Label = startDate.ToString("dd/MM"),
                        Count = _context.JobPosts.Count(j => j.PostDate >= startDate && j.PostDate < endDate)
                    };
                }).ToList();
            ChartJobsByDayLabels = System.Text.Json.JsonSerializer.Serialize(jobsByDay.Select(x => x.Label));
            ChartJobsByDayData = System.Text.Json.JsonSerializer.Serialize(jobsByDay.Select(x => x.Count));

            // --- Jobs by Week (last 4 weeks) ---
            var jobsByWeek = Enumerable.Range(0, 4)
                .Select(i => {
                    var weekEnd = today.AddDays(-(i * 7));
                    var weekStart = weekEnd.AddDays(-6);
                    var endBound = weekEnd.Date.AddDays(1);
                    return new {
                        Label = $"{weekStart:dd/MM} - {weekEnd:dd/MM}",
                        Count = _context.JobPosts.Count(j => j.PostDate >= weekStart.Date && j.PostDate < endBound)
                    };
                }).Reverse().ToList();
            ChartJobsByWeekLabels = System.Text.Json.JsonSerializer.Serialize(jobsByWeek.Select(x => x.Label));
            ChartJobsByWeekData = System.Text.Json.JsonSerializer.Serialize(jobsByWeek.Select(x => x.Count));

            // --- Jobs by Month (last 6 months) ---
            var jobsByMonth = Enumerable.Range(0, 6)
                .Select(i => {
                    var month = today.AddMonths(-5 + i);
                    var startMonth = new DateTime(month.Year, month.Month, 1);
                    var endMonth = startMonth.AddMonths(1);
                    return new {
                        Label = month.ToString("MM/yyyy"),
                        Count = _context.JobPosts.Count(j => j.PostDate >= startMonth && j.PostDate < endMonth)
                    };
                }).ToList();
            ChartJobsByMonthLabels = System.Text.Json.JsonSerializer.Serialize(jobsByMonth.Select(x => x.Label));
            ChartJobsByMonthData = System.Text.Json.JsonSerializer.Serialize(jobsByMonth.Select(x => x.Count));

            // --- Accepted Applications by Day (last 7 days) ---
            var acceptedByDay = Enumerable.Range(0, 7)
                .Select(i => today.AddDays(-6 + i))
                .Select(date => {
                    var startDate = date.Date;
                    var endDate = startDate.AddDays(1);
                    return new {
                        Label = startDate.ToString("dd/MM"),
                        Count = _context.Applications.Count(a => (a.Status == "Accepted" || a.Status == "Completed") && a.ApplyDate >= startDate && a.ApplyDate < endDate)
                    };
                }).ToList();
            ChartAcceptedByDayLabels = System.Text.Json.JsonSerializer.Serialize(acceptedByDay.Select(x => x.Label));
            ChartAcceptedByDayData = System.Text.Json.JsonSerializer.Serialize(acceptedByDay.Select(x => x.Count));

            // --- Accepted Applications by Week (last 4 weeks) ---
            var acceptedByWeek = Enumerable.Range(0, 4)
                .Select(i => {
                    var weekEnd = today.AddDays(-(i * 7));
                    var weekStart = weekEnd.AddDays(-6);
                    var endBound = weekEnd.Date.AddDays(1);
                    return new {
                        Label = $"{weekStart:dd/MM} - {weekEnd:dd/MM}",
                        Count = _context.Applications.Count(a => (a.Status == "Accepted" || a.Status == "Completed") && a.ApplyDate >= weekStart.Date && a.ApplyDate < endBound)
                    };
                }).Reverse().ToList();
            ChartAcceptedByWeekLabels = System.Text.Json.JsonSerializer.Serialize(acceptedByWeek.Select(x => x.Label));
            ChartAcceptedByWeekData = System.Text.Json.JsonSerializer.Serialize(acceptedByWeek.Select(x => x.Count));

            // --- Accepted Applications by Month (last 6 months) ---
            // --- Accepted Applications by Month (last 6 months) ---
            var acceptedByMonth = Enumerable.Range(0, 6)
                .Select(i => {
                    var month = today.AddMonths(-5 + i);
                    var startMonth = new DateTime(month.Year, month.Month, 1);
                    var endMonth = startMonth.AddMonths(1);
                    return new {
                        Label = month.ToString("MM/yyyy"),
                        Count = _context.Applications.Count(a => (a.Status == "Accepted" || a.Status == "Completed") && a.ApplyDate >= startMonth && a.ApplyDate < endMonth)
                    };
                }).ToList();
            ChartAcceptedByMonthLabels = System.Text.Json.JsonSerializer.Serialize(acceptedByMonth.Select(x => x.Label));
            ChartAcceptedByMonthData = System.Text.Json.JsonSerializer.Serialize(acceptedByMonth.Select(x => x.Count));

            // Build dynamic query for jobs
            var query = _context.JobPosts
                .Include(j => j.Category)
                .Include(j => j.Location)
                .Include(j => j.Recruiter)
                .Where(j => j.Status == "Active")
                .AsQueryable();

            // Apply Filters
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                var term = SearchTerm.ToLower();
                query = query.Where(j => j.Title.ToLower().Contains(term) || 
                                         (j.Description != null && j.Description.ToLower().Contains(term)) ||
                                         (j.Recruiter != null && j.Recruiter.CompanyName != null && j.Recruiter.CompanyName.ToLower().Contains(term)));
            }

            if (SelectedCategoryId.HasValue)
            {
                query = query.Where(j => j.CategoryId == SelectedCategoryId.Value);
            }

            if (!string.IsNullOrEmpty(SelectedProvince))
            {
                query = query.Where(j => j.Location != null && j.Location.City == SelectedProvince);
            }

            if (!string.IsNullOrEmpty(SelectedWard))
            {
                query = query.Where(j => j.Location != null && j.Location.Ward == SelectedWard);
            }

            if (!string.IsNullOrEmpty(SelectedWorkType) && SelectedWorkType != "All")
            {
                query = query.Where(j => j.WorkType == SelectedWorkType);
            }

            if (!string.IsNullOrEmpty(SelectedSalaryRange) && SelectedSalaryRange != "All")
            {
                switch (SelectedSalaryRange)
                {
                    case "Under3M":
                        query = query.Where(j => j.Salary < 3000000);
                        break;
                    case "3Mto7M":
                        query = query.Where(j => j.Salary >= 3000000 && j.Salary <= 7000000);
                        break;
                    case "Over7M":
                        query = query.Where(j => j.Salary > 7000000);
                        break;
                }
            }

            // Sort
            if (SortOrder == "salary_desc")
            {
                query = query.OrderByDescending(j => j.Salary);
            }
            else
            {
                // Default: newest
                query = query.OrderByDescending(j => j.PostDate ?? DateTime.MinValue);
            }

            JobList = await query.ToListAsync();
        }

        // ==========================================
        // AJAX NOTIFICATION HANDLERS
        // ==========================================

        public IActionResult OnGetUnreadNotificationsCount()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return new JsonResult(0);
            }

            var count = _context.Notifications.Count(n => n.UserId == userId && n.IsRead == false);
            return new JsonResult(count);
        }

        public IActionResult OnGetNotificationsList()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return new JsonResult(new List<object>());
            }

            var list = _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(10)
                .Select(n => new
                {
                    n.NotificationId,
                    n.Title,
                    n.Content,
                    IsRead = n.IsRead ?? false,
                    CreatedAt = n.CreatedAt ?? DateTime.Now
                })
                .ToList();

            return new JsonResult(list);
        }

        public IActionResult OnPostMarkNotificationsRead()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return new StatusCodeResult(401);
            }

            var unread = _context.Notifications.Where(n => n.UserId == userId && n.IsRead == false).ToList();
            if (unread.Any())
            {
                foreach (var n in unread)
                {
                    n.IsRead = true;
                }
                _context.SaveChanges();
            }

            return new JsonResult(new { success = true });
        }
    }
}
