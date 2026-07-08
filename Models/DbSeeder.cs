using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using JobGenZZ.Models;

namespace JobGenZZ.Models
{
    public static class DbSeeder
    {
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public static void Seed(StudentJobZoneContext context)
        {
            context.Database.EnsureCreated();

            // Seed Categories
            if (!context.JobCategories.Any())
            {
                var categories = new List<JobCategory>
                {
                    new JobCategory { CategoryName = "Technology & IT" },
                    new JobCategory { CategoryName = "Food & Beverage" },
                    new JobCategory { CategoryName = "Tutoring & Education" },
                    new JobCategory { CategoryName = "Design & Marketing" },
                    new JobCategory { CategoryName = "Retail & Sales" },
                    new JobCategory { CategoryName = "Administrative & Office" },
                    new JobCategory { CategoryName = "Others" }
                };
                context.JobCategories.AddRange(categories);
                context.SaveChanges();
            }

            // Seed Locations
            if (!context.Locations.Any())
            {
                var locations = new List<Location>
                {
                    new Location { City = "Hà Nội", District = "Cầu aGiấy", Ward = "Dịch Vọng Hậu" },
                    new Location { City = "Hà Nội", District = "Thanh Xuân", Ward = "Nhân Chính" },
                    new Location { City = "TP. Hồ Chí Minh", District = "Quận 1", Ward = "Bến Nghé" },
                    new Location { City = "TP. Hồ Chí Minh", District = "Quận 7", Ward = "Tân Phong" },
                    new Location { City = "Đà Nẵng", District = "Hải Châu", Ward = "Hòa Thuận Tây" }
                };
                context.Locations.AddRange(locations);
                context.SaveChanges();
            }

            // Seed Users & Profiles
            if (!context.Users.Any())
            {
                // Create Admin
                var admin = new User
                {
                    FullName = "System Administrator",
                    Email = "admin@jobzone.com",
                    PasswordHash = HashPassword("Admin123!"),
                    Phone = "0987654321",
                    Avatar = "/images/avatars/admin.png",
                    Role = "Admin",
                    Status = "Active",
                    CreatedAt = DateTime.Now
                };
                context.Users.Add(admin);

                // Create Students
                var s1 = new User
                {
                    FullName = "Nguyễn Văn Anh",
                    Email = "student1@fpt.edu.vn",
                    PasswordHash = HashPassword("Student123!"),
                    Phone = "0912345678",
                    Avatar = "/images/avatars/s1.png",
                    Role = "Student",
                    Status = "Active",
                    CreatedAt = DateTime.Now
                };
                var s2 = new User
                {
                    FullName = "Trần Thị Bình",
                    Email = "student2@hust.edu.vn",
                    PasswordHash = HashPassword("Student123!"),
                    Phone = "0923456789",
                    Avatar = "/images/avatars/s2.png",
                    Role = "Student",
                    Status = "Active",
                    CreatedAt = DateTime.Now
                };
                context.Users.AddRange(s1, s2);
                context.SaveChanges();

                var sp1 = new StudentProfile
                {
                    UserId = s1.UserId,
                    University = "Đại học FPT",
                    Major = "Software Engineering",
                    Skills = "C#, ASP.NET Core, JavaScript, HTML, CSS",
                    Experience = "Lập trình viên thực tập tại FPT Software (3 tháng)",
                    Cvfile = "/cvs/cv_nguyen_van_anh.pdf"
                };
                var sp2 = new StudentProfile
                {
                    UserId = s2.UserId,
                    University = "Đại học Bách Khoa Hà Nội",
                    Major = "Marketing & Design",
                    Skills = "Photoshop, Figma, Copywriting, Social Media",
                    Experience = "Quản trị viên Fanpage CLB trường (1 năm)",
                    Cvfile = "/cvs/cv_tran_thi_binh.pdf"
                };
                context.StudentProfiles.AddRange(sp1, sp2);

                // Create Recruiters
                var r1 = new User
                {
                    FullName = "Phạm Hồng Minh",
                    Email = "recruiter1@fpt.com",
                    PasswordHash = HashPassword("Recruiter123!"),
                    Phone = "0934567890",
                    Avatar = "/images/avatars/r1.png",
                    Role = "Recruiter",
                    Status = "Active",
                    CreatedAt = DateTime.Now
                };
                var r2 = new User
                {
                    FullName = "Lê Hoàng Yến",
                    Email = "recruiter2@coffeehouse.com",
                    PasswordHash = HashPassword("Recruiter123!"),
                    Phone = "0945678901",
                    Avatar = "/images/avatars/r2.png",
                    Role = "Recruiter",
                    Status = "Active",
                    CreatedAt = DateTime.Now
                };
                context.Users.AddRange(r1, r2);
                context.SaveChanges();

                var rp1 = new RecruiterProfile
                {
                    UserId = r1.UserId,
                    CompanyName = "FPT Software",
                    CompanyDescription = "Tập đoàn công nghệ hàng đầu Việt Nam cung cấp các dịch vụ gia công và phát triển phần mềm toàn cầu.",
                    Address = "Khu Công nghệ cao Hòa Lạc, Hà Nội",
                    FacebookLink = "https://facebook.com/fptsoftware",
                    ZaloPhone = "0934567890",
                    Website = "https://fpt-software.com"
                };
                var rp2 = new RecruiterProfile
                {
                    UserId = r2.UserId,
                    CompanyName = "The Coffee House",
                    CompanyDescription = "Chuỗi cửa hàng cà phê hiện đại, không gian làm việc năng động và kết nối dành cho các bạn trẻ.",
                    Address = "223 Võ Văn Tần, Quận 3, TP. HCM",
                    FacebookLink = "https://facebook.com/thecoffeehouse",
                    ZaloPhone = "0945678901",
                    Website = "https://thecoffeehouse.com"
                };
                context.RecruiterProfiles.AddRange(rp1, rp2);
                context.SaveChanges();

                // Seed Job Posts
                var catIT = context.JobCategories.FirstOrDefault(c => c.CategoryName == "Technology & IT")?.CategoryId;
                var catFnB = context.JobCategories.FirstOrDefault(c => c.CategoryName == "Food & Beverage")?.CategoryId;
                var catTutor = context.JobCategories.FirstOrDefault(c => c.CategoryName == "Tutoring & Education")?.CategoryId;

                var locHN1 = context.Locations.FirstOrDefault(l => l.District == "Cầu Giấy")?.LocationId;
                var locHCM1 = context.Locations.FirstOrDefault(l => l.District == "Quận 1")?.LocationId;

                var job1 = new JobPost
                {
                    RecruiterId = rp1.RecruiterId,
                    CategoryId = catIT,
                    LocationId = locHN1,
                    Title = "Thực tập sinh Lập trình .NET Core",
                    Description = "Tìm kiếm các bạn sinh viên năm 3-4 chuyên ngành CNTT đam mê lập trình C# / .NET. Được đào tạo bài bản và tham gia dự án thực tế.",
                    Requirement = "Hiểu biết cơ bản về OOP, C#. Nhiệt tình, có trách nhiệm. Làm việc tối thiểu 20h/tuần.",
                    Salary = 3000000,
                    WorkType = "Part-time",
                    WorkStartTime = DateTime.Today.AddHours(8),
                    WorkEndTime = DateTime.Today.AddHours(12),
                    AddressDetail = "Tòa nhà FPT, Duy Tân",
                    Quantity = 5,
                    PostDate = DateTime.Now.AddDays(-5),
                    Deadline = DateTime.Today.AddDays(30),
                    Status = "Active"
                };

                var job2 = new JobPost
                {
                    RecruiterId = rp2.RecruiterId,
                    CategoryId = catFnB,
                    LocationId = locHCM1,
                    Title = "Nhân viên Phục vụ Part-time Quận 1",
                    Description = "Chào đón các bạn sinh viên năng động làm việc xoay ca linh hoạt tại cửa hàng The Coffee House Bến Nghé.",
                    Requirement = "Giao tiếp tốt, thân thiện, ngoại hình sáng là điểm cộng. Chăm chỉ và trung thực.",
                    Salary = 25000 * 4 * 30, // ~3M/month
                    WorkType = "Part-time",
                    WorkStartTime = DateTime.Today.AddHours(17),
                    WorkEndTime = DateTime.Today.AddHours(22),
                    AddressDetail = "141 Nguyễn Huệ, Quận 1",
                    Quantity = 3,
                    PostDate = DateTime.Now.AddDays(-2),
                    Deadline = DateTime.Today.AddDays(15),
                    Status = "Active"
                };

                var job3 = new JobPost
                {
                    RecruiterId = rp1.RecruiterId,
                    CategoryId = catTutor,
                    LocationId = locHN1,
                    Title = "Gia sư Lập trình C++ cho Học sinh Cấp 3",
                    Description = "Dạy học trực tiếp tại Cầu Giấy cho học sinh thi học sinh giỏi lớp 11. Giáo án và phương pháp cụ thể sẽ trao đổi.",
                    Requirement = "Sinh viên chuyên ngành CNTT, có điểm môn Lập trình xuất sắc. Có kinh nghiệm truyền đạt tốt.",
                    Salary = 5000000,
                    WorkType = "Part-time",
                    WorkStartTime = DateTime.Today.AddHours(19),
                    WorkEndTime = DateTime.Today.AddHours(21),
                    AddressDetail = "Ngõ 165 Cầu Giấy, Hà Nội",
                    Quantity = 1,
                    PostDate = DateTime.Now.AddDays(-1),
                    Deadline = DateTime.Today.AddDays(20),
                    Status = "Active"
                };

                context.JobPosts.AddRange(job1, job2, job3);
                context.SaveChanges();

                // Seed Applications
                var app1 = new Application
                {
                    JobId = job1.JobId,
                    StudentId = sp1.StudentId,
                    Cvfile = sp1.Cvfile,
                    Message = "Em rất mong có cơ hội thực tập tại công ty để nâng cao kiến thức C#.",
                    ApplyDate = DateTime.Now.AddDays(-1),
                    Status = "Pending"
                };
                context.Applications.Add(app1);

                // Seed Saved Jobs
                var saved1 = new SavedJob
                {
                    StudentId = sp1.StudentId,
                    JobId = job2.JobId,
                    SavedDate = DateTime.Now
                };
                context.SavedJobs.Add(saved1);

                // Seed Reviews
                var review1 = new Review
                {
                    JobId = job1.JobId,
                    ReviewerId = s1.UserId,
                    TargetUserId = r1.UserId,
                    Rating = 5,
                    Comment = "Môi trường thực tập chuyên nghiệp, các anh chị hỗ trợ nhiệt tình.",
                    ReviewType = "ToRecruiter",
                    ReviewDate = DateTime.Now.AddDays(-10)
                };
                context.Reviews.Add(review1);

                // Seed Notifications
                var notif1 = new Notification
                {
                    UserId = s1.UserId,
                    Title = "Đăng ký thành công",
                    Content = "Chào mừng bạn gia nhập StudentJobZone!",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                context.Notifications.Add(notif1);

                context.SaveChanges();
            }
        }
    }
}
