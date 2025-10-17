using Microsoft.AspNetCore.Mvc;
using GymStudioOS.Models.Gym.View;
using GymStudioOS.Repositories;
using GymStudioOS.Models.Gym.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using GymStudioOS.Data;
using GymStudioOS.Constants;
using Microsoft.Identity.Client;
using System.Runtime.InteropServices.Marshalling;

namespace GymStudioOS.Controllers
{
    public class GymController : Controller
    {
        private readonly IRepository<Gym> _gymRepository;
        private readonly IRepository<GymBranch> _gymBranchRepository;
        private readonly IRepository<Class> _classRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<GymUserRole> _gymUserRoleRepository;
        private readonly IRepository<UserProfile> _userProfileRepository;
        private readonly IRepository<ClassSession> _classSessionRepository;

        public GymController
        (
            IRepository<Gym> gymRepository,
            IRepository<GymBranch> gymBranchRepository,
            IRepository<Class> classRepository,
            UserManager<ApplicationUser> userManager,
            IRepository<GymUserRole> gymUserRoleRepository,
            IRepository<UserProfile> userProfileRepository,
            IRepository<ClassSession> classSessionRepository
        )
        {
            _gymRepository = gymRepository;
            _gymBranchRepository = gymBranchRepository;
            _classRepository = classRepository;
            _userManager = userManager;
            _gymUserRoleRepository = gymUserRoleRepository;
            _userProfileRepository = userProfileRepository;
            _classSessionRepository = classSessionRepository;
        }

        public async Task<IActionResult> Dashboard(int gymId)
        {
            var gym = await _gymRepository.GetByIdAsync(gymId);
            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole(AppRoles.Admin);
            if (gym.OwnerId != userId && !isAdmin)
            {
                return Forbid();
            }
            ViewBag.GymId = gymId;
            return View(new GymDashboardVm
            {
                GymName = gym.Name,
                TotalMembers = 5103,
                TotalRevenue = 172800,
                ClassBookingsThisMonth = 642,
                RetentionRate = 94,
            });
        }


        public IActionResult CreateGym()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateGym(GymVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var ownerId = _userManager.GetUserId(User);
            if (ownerId == null)
            {
                ModelState.AddModelError(string.Empty, "OwnerId cannot be null. Please ensure you are logged in.");
                return View(model);
            }
            var gym = new Gym
            {
                Name = model.Name,
                Phone = model.Phone,
                Email = model.Email,
                OwnerId = ownerId,
                Address = model.Address,
                Description = model.Description
            };
            await _gymRepository.AddAsync(gym);
            return RedirectToAction("Index", "Home");
        }


        public async Task<IActionResult> ManageBranches(int gymId)
        {
            ViewBag.GymId = gymId;
            var branches = (await _gymBranchRepository.GetAllAsync())
                .Where(b => b.GymId == gymId);
            IEnumerable<BranchDetailVm> branchDetails = new List<BranchDetailVm>();
            foreach (var branch in branches)
            {
                var details = await GetBranchDetails(branch);
                branchDetails = branchDetails.Append(details);
            }
            double averageRating = branchDetails.Any() ? branchDetails.Average(b => b.CustomerRating) : 0.0;
            int TotalMembers = branchDetails.Any() ? branchDetails.Sum(b => b.MemberCount) : 0;
            int TotalRevenue = branchDetails.Any() ? (int)branchDetails.Sum(b => b.Revenue) : 0;
            ManageBranchesVm manageBranchesVm = new ManageBranchesVm
            {
                TotalLocations = branches.Count(),
                TotalMembers = TotalMembers,
                TotalRevenue = TotalRevenue,
                RevenueIncreasePercent = 8.2,
                AverageRating = averageRating,
                Branches = branchDetails
            };
            async Task<BranchDetailVm> GetBranchDetails(GymBranch branch)
            {
                GymUserRole? managerRole = await _gymUserRoleRepository.GetFirstOrDefaultAsync(r => r.GymId == gymId && r.BranchId == branch.Id && r.Role == GymRoles.Manager);
                string managerFirstName = "";
                string managerLastName = "";
                if (managerRole != null)
                {
                    UserProfile? managerProfile = await _userProfileRepository.GetFirstOrDefaultAsync(p => p.UserId == managerRole.UserId);
                    if (managerProfile != null)
                    {
                        managerFirstName = managerProfile.FirstName;
                        managerLastName = managerProfile.LastName;
                    }
                }
                int memberCount = _gymUserRoleRepository.WhereAsync(r => r.GymId == gymId && r.BranchId == branch.Id && r.Role == GymRoles.Member).Result.Count();
                int staffCount = _gymUserRoleRepository.WhereAsync(r => r.GymId == gymId && r.BranchId == branch.Id && (r.Role == GymRoles.Manager || r.Role == GymRoles.Receptionist || r.Role == GymRoles.Trainer)).Result.Count();
                return new BranchDetailVm
                {
                    BranchId = branch.Id,
                    Name = branch.Name,
                    Address = branch.Address,
                    Phone = branch.Phone,
                    Email = branch.Email,
                    Status = "Active",
                    OpeningTime = branch.OpeningTime,
                    ClosingTime = branch.ClosingTime,
                    ManagerFirstName = managerFirstName,
                    ManagerLastName = managerLastName,
                    ManagerTitle = "Location Manager",
                    MemberCount = memberCount,
                    Revenue = 75000,
                    ClassCount = 25,
                    StaffCount = staffCount,
                    UtilizationRate = 75.5,
                    CustomerRating = 4.6,
                    Amenities = new List<string> { "Free WiFi", "Sauna", "Pool" }
                };
            }
            return View(manageBranchesVm);
        }


        [HttpGet]
        public async Task<IActionResult> EditBranch(int branchId, int gymId)
        {
            ViewBag.GymId = gymId;
            if (branchId == 0)
            {
                return View(new GymBranchVm { GymId = gymId });
            }
            var branch = await _gymBranchRepository.GetByIdAsync(branchId);
            if (branch == null || branch.GymId != gymId)
            {
                return NotFound();
            }
            var model = new GymBranchVm
            {
                Id = branch.Id,
                Name = branch.Name,
                Address = branch.Address,
                Phone = branch.Phone,
                GymId = branch.GymId
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditBranch(GymBranchVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var branch = new GymBranch
            {
                Id = model.Id,
                Name = model.Name,
                Address = model.Address,
                Phone = model.Phone,
                GymId = model.GymId
            };
            await _gymBranchRepository.UpdateAsync(branch);
            return RedirectToAction("ManageBranches", "Gym", new { gymId = model.GymId });
        }

        [HttpPost]
        public async Task<IActionResult> CreateBranch(GymBranchVm model)
        {
            if (!ModelState.IsValid)
            {
                return View("EditBranch", model);
            }

            var branch = new GymBranch
            {
                Name = model.Name,
                Address = model.Address,
                Phone = model.Phone,
                GymId = model.GymId
            };
            await _gymBranchRepository.AddAsync(branch);
            return RedirectToAction("ManageBranches", "Gym", new { gymId = model.GymId });
        }



        public async Task<IActionResult> EditClass(int gymId, int classId)
        {
            ViewBag.GymId = gymId;
            if (classId == 0)
            {
                return View();
            }
            var classEntity = await _classRepository.GetByIdAsync(classId);
            if (classEntity == null || classEntity.GymId != gymId)
            {
                return NotFound();
            }
            var model = new ClassVm
            {
                Id = classEntity.Id,
                Name = classEntity.Name,
                DefaultDurationMinutes = classEntity.DefaultDuration.Minutes,
            };
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> CreateClass(ClassVm model, int gymId)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"ModelState error: {error.ErrorMessage}");
                }
                Console.WriteLine($"GymId: {gymId}");
                return View("EditClass", model);
            }
            Console.WriteLine($"Creating class: Name={model.Name}, Duration={model.DefaultDurationMinutes}, GymId={gymId}");
            Console.WriteLine($"GymId: {gymId}");
            var classEntity = new Class
            {
                Name = model.Name,
                DefaultDuration = TimeSpan.FromMinutes(model.DefaultDurationMinutes),
                GymId = gymId
            };
            await _classRepository.AddAsync(classEntity);
            Console.WriteLine("Class created successfully.");
            return RedirectToAction("Dashboard", "Gym", new { gymId });
        }


        [HttpPost]
        public async Task<IActionResult> EditClass(ClassVm model, int gymId)
        {
            Console.WriteLine($"EditClass called with: Id={model.Id}, Name={model.Name}, Duration={model.DefaultDurationMinutes}, GymId={gymId}");
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"ModelState error: {error.ErrorMessage}");
                }
                Console.WriteLine("ModelState is invalid. Returning view with model.");
                return View(model);
            }
            var classEntity = new Class
            {
                Id = model.Id,
                Name = model.Name,
                DefaultDuration = TimeSpan.FromMinutes(model.DefaultDurationMinutes),
                GymId = gymId
            };
            Console.WriteLine($"Updating class entity: Id={classEntity.Id}, Name={classEntity.Name}, Duration={classEntity.DefaultDuration}, GymId={classEntity.GymId}");
            await _classRepository.UpdateAsync(classEntity);
            Console.WriteLine("Class updated successfully.");
            return RedirectToAction("Dashboard", "Gym", new { gymId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteClass(int classId, int gymId)
        {
            await _classRepository.DeleteAsync(classId);
            return RedirectToAction("Dashboard", "Gym", new { gymId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBranch(int branchId, int gymId)
        {
            var branch = await _gymBranchRepository.GetByIdAsync(branchId);
            if (branch == null || branch.GymId != gymId)
            {
                return NotFound();
            }
            await _gymBranchRepository.DeleteAsync(branchId);
            return RedirectToAction("ManageBranches", new { gymId });
        }



        public async Task<IActionResult> ManageClasses(int gymId)
        {
            var gym = await _gymRepository.GetByIdAsync(gymId);
            if (gym == null)
            {
                return NotFound();
            }
            ViewBag.GymId = gymId;

            var classes = (await _classRepository.GetAllAsync())
                .Where(c => c.GymId == gymId)
                .Select(c => new ClassSummaryVm
                {
                    ClassId = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Capacity = c.DefaultCapacity,
                    DurationMinutes = c.DefaultDuration.Minutes,
                })
                .ToList();

            var model = new ManageClassesVm
            {
                Classes = classes
            };

            return View(model);
        }


        public async Task<IActionResult> ManageSchedule(int gymId, int? branchId)
        {
            ViewBag.GymId = gymId;
            ViewBag.BranchId = branchId;

            var classes = (await _classRepository.WhereAsync(c => c.GymId == gymId)).ToList();
            var classIds = classes.Select(c => c.Id).ToList();

            var classSessions = (await _classSessionRepository.WhereAsync(s =>
                classIds.Contains(s.ClassId) && (branchId == null || s.BranchId == branchId))).ToList();

            var trainerIds = classSessions.Select(s => s.TrainerId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
            var trainerProfiles = trainerIds.Any()
                ? (await _userProfileRepository.WhereAsync(p => trainerIds.Contains(p.UserId))).ToList()
                : new List<UserProfile>();
            var profilesByUser = trainerProfiles.ToDictionary(p => p.UserId, p => p);

            Dictionary<int, GymBranch> branchesById = new();
            if (branchId == null)
            {
                var branchIds = classSessions.Select(s => s.BranchId).Distinct().ToList();
                if (branchIds.Any())
                {
                    var branches = (await _gymBranchRepository.WhereAsync(b => branchIds.Contains(b.Id))).ToList();
                    branchesById = branches.ToDictionary(b => b.Id, b => b);
                }
            }
            else
            {
                var branch = await _gymBranchRepository.GetByIdAsync(branchId.Value);
                if (branch != null) branchesById[branch.Id] = branch;
            }

            var sessions = classSessions.Select(s =>
            {
                var cls = classes.FirstOrDefault(c => c.Id == s.ClassId);
                profilesByUser.TryGetValue(s.TrainerId ?? string.Empty, out var trainerProfile);
                branchesById.TryGetValue(s.BranchId, out var sessionBranch);

                return new ClassSessionVm
                {
                    SessionId = s.Id,
                    ClassName = cls?.Name ?? "Unknown",
                    DayOfWeek = s.DayOfWeek,
                    StartTime = s.StartTime,
                    Duration = s.Duration,
                    Capacity = s.Capacity,
                    TrainerName = trainerProfile != null ? $"{trainerProfile.FirstName} {trainerProfile.LastName}" : "Unassigned",
                    BookedCount = 0, // TODO: replace with real booking counts (group by session id)
                    BranchName = sessionBranch?.Name ?? (branchId != null ? branchesById.GetValueOrDefault(branchId.Value)?.Name ?? "Unknown" : "Unknown")
                };
            }).ToList();

            var weeklySchedule = new List<WeekScheduleVm>();
            var upcomingSchedule = new List<WeekScheduleVm>();
            var now = DateTime.Now;

            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                var daySessions = sessions.Where(s => s.DayOfWeek == day).OrderBy(s => s.StartTime).ToList();
                weeklySchedule.Add(new WeekScheduleVm { DayOfWeek = day, Sessions = daySessions });

                List<ClassSessionVm> upcomingSessions = daySessions
                    .Where(s => (s.DayOfWeek == now.DayOfWeek && s.StartTime > now.TimeOfDay) || (s.DayOfWeek == now.AddDays(1).DayOfWeek && s.StartTime <= now.TimeOfDay))
                    .OrderBy(s => s.StartTime)
                    .ToList();

                if (upcomingSessions.Count > 0)
                {
                    upcomingSchedule.Add(new WeekScheduleVm { DayOfWeek = day, Sessions = upcomingSessions });
                }
            }

            var model = new ManageScheduleVm
            {
                GymId = gymId,
                BranchId = branchId,
                WeeklySchedule = weeklySchedule,
                UpcomingSchedule = upcomingSchedule
            };

            return View(model);
        }
    }
}
