using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GymStudioOS.Models.Gym.Data;
using GymStudioOS.Constants;
using GymStudioOS.Repositories;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GymStudioOS.Data
{
    public static class DbSeeder
    {
        private static int owner_email_index = 1;
        private static int email_index = 1;
        private static int receptionist_email_index = 1;
        private static int user_personal_id_index = 1;
        private static int phone_index = 1;
        private static string NEXT_OWNER_EMAIL() => $"owner{owner_email_index++}@gmail.com";
        private static string GET_NEXT_EMAIL(string firstName, string lastName) => $"{firstName.ToLower()}.{lastName.ToLower()}{email_index++}@gmail.com";
        private static string NEXT_RECEPTIONIST_EMAIL() => $"receptionist{receptionist_email_index++}@gmail.com";
        private static string NEXT_USER_PERSONAL_ID() => $"ID{user_personal_id_index++:D3}";
        private static string NEXT_PHONE() => $"+1555123{phone_index++:D4}";
        private static string GYM_EMAIL(string gymName) => $"{gymName.Split(" ")[0].ToLower()}@gmail.com";
        private static string BRANCH_EMAIL(string gymName, string branchName) => $"{branchName.Split(" ")[0].ToLower()}@{gymName.Split(" ")[0].ToLower()}.com";
        private static readonly string[] GYM_NAMES = new[]
        {
            "FitZone Downtown", "FlexStudio North", "PowerGym Elite", "EliteGym East",
        };

        private static readonly string[] BRANCH_NAMES = new[]
        {
            "Downtown Branch", "Uptown Branch", "Suburban Branch", "City Center Branch",
            "Eastside Branch", "Westside Branch", "Northside Branch", "Southside Branch",
            "Lakeside Branch", "Riverside Branch", "Hillside Branch", "Seaside Branch",
            "Mountainview Branch", "Valleyview Branch", "Gardenview Branch", "Parkview Branch",
            "Sunset Branch", "Sunrise Branch", "Cedar Branch", "Pine Branch",
        };
        private static readonly string[] GYM_DESCRIPTIONS = new[]
        {
            "State-of-the-art fitness center with modern equipment and expert trainers.",
            "A welcoming community gym focused on holistic wellness and personalized training.",
            "Cutting-edge facility offering diverse classes, personal training, and nutrition guidance.",
            "Family-friendly gym with a variety of fitness programs for all ages and levels.",
        };

        private static readonly string[] ADDRESSES = new[]
        {
            "123 Main St", "Cityville", "456 Oak Ave", "Townsville", "789 Pine Rd", "Villagetown", "101 Maple Blvd", "Metropolis",
            "321 Pine St", "Austin", "654 Cedar Blvd", "Denver", "987 Birch Ln", "Seattle", "111 Elm St", "Boston", "222 Walnut Ave",
            "Orlando", "333 Chestnut Rd", "Phoenix", "444 Aspen Dr", "San Diego", "555 Willow St", "Columbus", "543 Poplar Ct", "Charlotte"
        };
        private static readonly string[] USER_FIRST_NAMES = new[]
        {
            "John", "Emma", "David", "Ashley", "Christopher", "Jennifer", "Matthew", "Amanda", "Daniel", "Michelle",
            "Sarah", "Mike", "Alex", "Lisa", "Jessica", "Marcus", "Rachel", "Kevin",
            "Sophia", "James", "Olivia", "Benjamin", "Emily", "Jacob", "Ava", "Ethan", "Charlotte", "Mason"
        };
        private static readonly string[] USER_LAST_NAMES = new[]
        {
            "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez",
            "Wilson", "Anderson", "Taylor", "Thomas", "Moore", "Jackson", "White", "Harris",
            "Clark", "Lewis", "Lee", "Walker", "Hall", "Allen", "Young", "King", "Wright", "Scott"
        };

        private static readonly string[] TRAINER_BIOS = new[]
        {
            "Certified personal trainer specializing in strength training",
            "Yoga and pilates instructor",
            "Cardio and HIIT specialist",
            "CrossFit and functional fitness trainer",
            "Nutrition specialist and wellness coach",
            "Sports conditioning and rehabilitation expert",
            "Group fitness instructor with expertise in bootcamp classes",
            "Martial arts and self-defense coach",
            "Aquatic fitness and swimming instructor",
            "Senior fitness and mobility specialist",
            "Pre/post-natal fitness expert",
            "Bodybuilding and physique competition coach",
            "Endurance sports and marathon training specialist",
            "Dance fitness and Zumba instructor",
            "Adaptive fitness for special populations",
            "Mindfulness and meditation facilitator",
            "Functional movement and injury prevention specialist",
            "Strength and hypertrophy expert",
            "Kettlebell and TRX instructor",
            "Athletic performance coach",
            "Weight loss and transformation specialist",
            "Cycling and spin class instructor",
            "Pilates reformer specialist",
            "Mobility and flexibility coach",
            "Kids fitness and youth sports trainer",
            "Golf fitness and conditioning expert",
            "Tennis fitness and agility coach",
            "Boxing and kickboxing instructor",
            "Parkour and movement specialist",
            "Obstacle course race trainer",
            "Triathlon and multisport coach",
            "Rowing and erg training specialist",
            "Powerlifting and Olympic lifting coach",
            "Interval training and circuit coach",
            "Outdoor adventure fitness guide",
            "Climbing and bouldering instructor",
            "Ski and snowboard conditioning coach",
            "Surf fitness and paddleboard trainer",
            "Cheer and gymnastics fitness coach",
            "Wheelchair and adaptive sports trainer",
            "Corporate wellness and fitness consultant",
            "Online fitness and remote coaching expert",
            "Fitness technology and wearable specialist",
            "Post-injury rehabilitation trainer",
            "Balance and stability coach",
            "Functional aging and senior wellness expert",
            "Prenatal and postnatal movement specialist",
            "Stress management and recovery coach",
            "Sleep and recovery optimization trainer",
            "Holistic health and lifestyle coach",
            "Vegan and plant-based nutrition advisor",
            "Strength and conditioning for runners",
            "Fitness for chronic conditions specialist",
            "Aquatic therapy and rehab instructor",
            "Military and tactical fitness coach",
            "Firefighter and first responder fitness trainer",
            "Police and law enforcement fitness specialist",
            "Fitness for busy professionals coach",
            "Travel and hotel room workout expert",
            "Minimal equipment and bodyweight training coach",
            "Fitness for beginners and new exercisers",
            "Fitness for post-surgery recovery",
            "Fitness for arthritis and joint health",
            "Fitness for diabetes and metabolic health",
            "Fitness for heart health and cardiac rehab",
            "Fitness for cancer survivors",
            "Fitness for mental health and mood",
            "Fitness for autoimmune conditions",
            "Fitness for chronic pain management",
            "Fitness for osteoporosis and bone health",
            "Fitness for neurological conditions",
            "Fitness for respiratory health",
            "Fitness for weight management",
            "Fitness for digestive health",
            "Fitness for hormonal balance",
            "Fitness for sleep disorders",
            "Fitness for stress relief",
            "Fitness for workplace wellness",
            "Fitness for remote workers",
            "Fitness for shift workers",
            "Fitness for parents and caregivers",
            "Fitness for students and young adults",
            "Fitness for retirees and seniors",
            "Fitness for athletes",
            "Fitness for weekend warriors",
            "Fitness for outdoor enthusiasts",
            "Fitness for travelers",
            "Fitness for busy lifestyles"
        };

        private static readonly string[] CLASS_NAMES = new[]
        {
            "CrossFit", "Yoga Flow", "HIIT Training", "Pilates", "Strength Training", "Cardio Blast",
            "Zumba", "Spinning", "Boxing", "Kickboxing", "TRX Suspension", "Boot Camp",
            "Aqua Aerobics", "Barre Class", "Tai Chi", "Power Yoga", "Hot Yoga", "Vinyasa Yoga",
            "Hatha Yoga", "Bikram Yoga", "Yin Yoga", "Restorative Yoga", "Ashtanga Yoga",
            "Circuit Training", "Functional Training", "Kettlebell", "Bodyweight Training",
            "Core Conditioning", "Flexibility & Mobility", "Senior Fitness", "Prenatal Fitness",
            "Dance Fitness", "Latin Dance", "Hip Hop Dance", "Ballet Fitness", "Jazz Dance",
            "Step Aerobics", "Low Impact Aerobics", "High Impact Aerobics", "Water Aerobics",
            "Aqua Zumba", "Swimming Lessons", "Water Polo", "Synchronized Swimming",
            "Martial Arts", "Karate", "Taekwondo", "Judo", "Jiu-Jitsu", "Muay Thai",
            "Mixed Martial Arts", "Self Defense", "Capoeira", "Krav Maga",
            "Rock Climbing", "Bouldering", "Parkour", "Obstacle Course", "Adventure Fitness",
            "Outdoor Bootcamp", "Beach Volleyball", "Basketball Training", "Soccer Training",
            "Tennis Lessons", "Badminton", "Squash", "Table Tennis", "Golf Fitness",
            "Cycling", "Indoor Cycling", "Mountain Biking", "Triathlon Training",
            "Running Club", "Marathon Training", "Sprint Training", "Track & Field",
            "Powerlifting", "Olympic Lifting", "Strongman Training", "Bodybuilding",
            "Physique Training", "Fitness Competition Prep", "Sports Performance",
            "Athletic Conditioning", "Rehabilitation Fitness", "Injury Prevention",
            "Post-Therapy Training", "Adaptive Fitness", "Wheelchair Sports",
            "Balance Training", "Fall Prevention", "Chronic Pain Management",
            "Diabetes Fitness", "Heart Health", "Cancer Recovery Fitness",
            "Mental Health Fitness", "Stress Relief", "Meditation", "Mindfulness",
            "Breathwork", "Wellness Coaching", "Nutrition Seminars", "Weight Management",
            "Corporate Wellness", "Workplace Fitness", "Lunch Break Workouts"
        };

        private static readonly string[] CLASS_DESCRIPTIONS = new[]
        {
            "High-intensity workout combining strength and cardio exercises",
            "Flowing yoga practice connecting breath with movement",
            "Short bursts of intense exercise alternated with recovery periods",
            "Low-impact exercise focusing on core strength and flexibility",
            "Build muscle and increase strength with resistance training",
            "Cardiovascular workout to improve heart health and endurance",
            "Fun dance fitness class with Latin-inspired music",
            "Indoor cycling class with energizing music and instruction",
            "Learn boxing techniques while getting a great workout",
            "Martial arts-inspired fitness class combining punches and kicks",
            "Suspension training using body weight and gravity",
            "Military-style group fitness class with varied exercises",
            "Water-based aerobic exercise that's easy on joints",
            "Ballet-inspired workout focusing on small isometric movements",
            "Gentle martial art emphasizing slow, flowing movements",
            "Dynamic yoga practice building strength and flexibility",
            "Yoga practiced in a heated room for increased flexibility",
            "Flow-style yoga synchronizing breath with movement",
            "Traditional yoga focusing on physical postures and breathing",
            "Hot yoga practice with a specific sequence of 26 poses",
            "Slow-paced yoga with longer-held poses for deep relaxation",
            "Gentle yoga practice focusing on relaxation and stress relief",
            "Traditional and rigorous form of yoga with set sequences",
            "Variety of exercises performed in sequence with minimal rest",
            "Exercise training that improves functional movement patterns",
            "Full-body workout using kettlebells for strength and cardio",
            "Exercise using only body weight for resistance",
            "Targeted workout focusing on abdominal and back muscles",
            "Improve range of motion and prevent injury",
            "Fitness program designed specifically for older adults",
            "Safe exercise program for expecting mothers",
            "Cardiovascular workout incorporating dance movements",
            "Latin dance styles combined with fitness exercises",
            "Urban dance moves set to hip hop music",
            "Graceful movements inspired by classical ballet",
            "Energetic dance workout with jazz music and movements",
            "Aerobic exercise using an adjustable step platform",
            "Gentle aerobic exercise suitable for all fitness levels",
            "Vigorous aerobic exercise for advanced participants",
            "Pool-based aerobic exercise with low joint impact",
            "Water-based Zumba class combining dance and aqua fitness",
            "Learn proper swimming techniques for all skill levels",
            "Team water sport combining swimming, treading water, and ball handling",
            "Artistic swimming combining dance, gymnastics, and swimming",
            "Traditional fighting arts for self-defense and fitness",
            "Japanese martial art focusing on striking techniques",
            "Korean martial art emphasizing kicks and punches",
            "Japanese martial art focusing on throws and grappling",
            "Ground fighting and submission grappling martial art",
            "Thai martial art using fists, elbows, knees, and shins"
        };

        private static readonly int[] CLASS_DURATIONS = new[] { 30, 45, 60, 75, 90 };
        private static readonly int[] CLASS_CAPACITIES = new[] { 8, 10, 12, 15, 18, 20, 25, 30 };

        private static int gym_index = 0;
        private static int gym_description_index = 0;
        private static int first_name_index = 0;
        private static int last_name_index = 0;
        private static int bio_index = 0;
        private static int address_index = 0;
        private static int class_name_index = 0;
        private static int class_description_index = 0;
        private static string NEXT_GYM_NAME() => GYM_NAMES[gym_index++ % GYM_NAMES.Length];
        private static string NEXT_GYM_DESCRIPTION() => GYM_DESCRIPTIONS[gym_description_index++ % GYM_DESCRIPTIONS.Length];
        private static string NEXT_FIRST_NAME() => USER_FIRST_NAMES[first_name_index++ % USER_FIRST_NAMES.Length];
        private static string NEXT_LAST_NAME() => USER_LAST_NAMES[last_name_index++ % USER_LAST_NAMES.Length];
        private static string NEXT_BIO() => TRAINER_BIOS[bio_index++ % TRAINER_BIOS.Length];
        private static string NEXT_ADDRESS() => ADDRESSES[address_index++ % ADDRESSES.Length];
        private static string NEXT_CLASS_NAME() => CLASS_NAMES[class_name_index++ % CLASS_NAMES.Length];
        private static string NEXT_CLASS_DESCRIPTION() => CLASS_DESCRIPTIONS[class_description_index++ % CLASS_DESCRIPTIONS.Length];
        private static int NEXT_CLASS_DURATION() => CLASS_DURATIONS[new Random().Next(CLASS_DURATIONS.Length)];
        private static int NEXT_CLASS_CAPACITY() => CLASS_CAPACITIES[new Random().Next(CLASS_CAPACITIES.Length)];

        private static int NUM_OWNERS = 1;
        private static int NUM_GYMS = 2;
        private static int NUM_BRANCHES_PER_GYM => new Random().Next(2, 5);
        private static int NUM_TRAINERS_PER_BRANCH => new Random().Next(2, 5);
        private static int NUM_MEMBERS_PER_BRANCH => new Random().Next(15, 30);
        private static int NUM_CLASSES_PER_GYM => new Random().Next(4, 8);
        private static int NUM_MANAGERS_PER_BRANCH = new Random().Next(1, 3);
        private static int NUM_RECEPTIONISTS_PER_BRANCH = new Random().Next(2, 5);
        private static int NUM_SESSIONS_PER_TRAINER_PER_CLASS = 3;
        private static UserManager<ApplicationUser> userManager = null!;
        private static IRepository<UserProfile> userProfileRepository = null!;
        private static IRepository<Gym> gymRepository = null!;
        private static IRepository<GymBranch> branchRepository = null!;
        private static IRepository<GymUserRole> gymUserRoleRepository = null!;
        private static IRepository<Class> classRepository = null!;
        private static IRepository<ClassSession> classSessionRepository = null!;
        public static async Task SeedAsync(IServiceProvider services)
        {
            using IServiceScope scope = services.CreateScope();
            userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            userProfileRepository = scope.ServiceProvider.GetRequiredService<IRepository<UserProfile>>();
            gymRepository = scope.ServiceProvider.GetRequiredService<IRepository<Gym>>();
            branchRepository = scope.ServiceProvider.GetRequiredService<IRepository<GymBranch>>();
            gymUserRoleRepository = scope.ServiceProvider.GetRequiredService<IRepository<GymUserRole>>();
            classRepository = scope.ServiceProvider.GetRequiredService<IRepository<Class>>();
            classSessionRepository = scope.ServiceProvider.GetRequiredService<IRepository<ClassSession>>();
            for(int i = 0; i < NUM_OWNERS; i++){
                await SeedOwnerAsync();
            }
        }

        private static async Task SeedOwnerAsync()
        {
            string firstName = NEXT_FIRST_NAME();
            string lastName = NEXT_LAST_NAME();
            string email = NEXT_OWNER_EMAIL();
            string phone = NEXT_PHONE();
            string personalId = NEXT_USER_PERSONAL_ID();
            string ownerId = await SeedUserAsync(email, firstName, lastName, phone, personalId, null);
            for(int i = 0; i < NUM_GYMS; i++){
                await SeedGymAsync(ownerId);
            }
        }

        private static async Task SeedGymAsync(string ownerId)
        {
            string gymName = NEXT_GYM_NAME();
            string description = NEXT_GYM_DESCRIPTION();
            string phone = NEXT_PHONE();
            string email = GYM_EMAIL(gymName);
            string address = NEXT_ADDRESS();
            Gym gym = new Gym
            {
                Name = gymName,
                Description = description,
                Phone = phone,
                Email = email,
                Address = address,
                OwnerId = ownerId
            };
            await gymRepository.AddAsync(gym);
            for (int i = 0; i < NUM_CLASSES_PER_GYM; i++)
            {
                await SeedClassAsync(gym.Id);
            }
            for (int i = 0; i < NUM_BRANCHES_PER_GYM; i++)
            {
                await SeedBranchAsync(gym.Id, gymName);
            }
            await SeedClassSessionsAsync(gym.Id);
        }


        private static async Task SeedClassSessionsAsync(int gymId)
        {
            IEnumerable<Class> classes = await classRepository.WhereAsync(c => c.GymId == gymId);
            IEnumerable<GymBranch> branches = await branchRepository.WhereAsync(b => b.GymId == gymId);
            foreach(var branch in branches)
            {
                IEnumerable<GymUserRole> trainers = await gymUserRoleRepository.WhereAsync(r => r.GymId == gymId && r.BranchId == branch.Id && r.Role == GymRoles.Trainer);
                foreach(var c in classes)
                {
                    foreach(var trainer in trainers)
                    {
                        TimeSpan startTime = new TimeSpan(new Random().Next(8, 21), 0, 0);
                        List<DayOfWeek> randomDaysOfWeek = Enum.GetValues<DayOfWeek>().OrderBy(x => Guid.NewGuid()).Take(NUM_SESSIONS_PER_TRAINER_PER_CLASS).ToList();
                        foreach(var dayOfWeek in randomDaysOfWeek)
                        {
                            ClassSession session = new ClassSession
                            {
                                ClassId = c.Id,
                                TrainerId = trainer.UserId,
                                BranchId = branch.Id,
                                DayOfWeek = dayOfWeek,
                                StartTime = startTime,
                                Duration = c.DefaultDuration,
                                Capacity = c.DefaultCapacity,
                            };
                            await classSessionRepository.AddAsync(session);
                        }
                    }
                }
            }
        }

        private static async Task SeedBranchAsync(int gymId, string gymName)
        {
            string branchName = BRANCH_NAMES[new Random().Next(BRANCH_NAMES.Length)];
            string address = NEXT_ADDRESS();
            string phone = NEXT_PHONE();
            string email = BRANCH_EMAIL(gymName, branchName);
            GymBranch branch = new GymBranch
            {
                Name = branchName,
                Address = address,
                Phone = phone,
                Email = email,
                OpeningTime = new TimeSpan(6, 0, 0),
                ClosingTime = new TimeSpan(22, 0, 0),
                GymId = gymId
            };
            await branchRepository.AddAsync(branch);

            for (int i = 0; i < NUM_MANAGERS_PER_BRANCH; i++)
            {
                string managerId = await SeedManagerAsync();
                await CreateGymUserRoleAsync(managerId, GymRoles.Manager, gymId, branch.Id);
            }

            for (int i = 0; i < NUM_RECEPTIONISTS_PER_BRANCH; i++)
            {
                string receptionistId = await SeedReceptionistAsync();
                await CreateGymUserRoleAsync(receptionistId, GymRoles.Receptionist, gymId, branch.Id);
            }

            for (int i = 0; i < NUM_TRAINERS_PER_BRANCH; i++)
            {
                string trainerId = await SeedTrainerAsync();
                await CreateGymUserRoleAsync(trainerId, GymRoles.Trainer, gymId, branch.Id);
            }
            for (int i = 0; i < NUM_MEMBERS_PER_BRANCH; i++)
            {
                string memberId = await SeedMemberAsync();
                await CreateGymUserRoleAsync(memberId, GymRoles.Member, gymId, branch.Id);
            }
        }

        private static async Task<string> SeedTrainerAsync()
        {
            string firstName = NEXT_FIRST_NAME();
            string lastName = NEXT_LAST_NAME();
            string email = GET_NEXT_EMAIL(firstName, lastName);
            string phone = NEXT_PHONE();
            string personalId = NEXT_USER_PERSONAL_ID();
            string bio = NEXT_BIO();
            return await SeedUserAsync(email, firstName, lastName, phone, personalId, bio);
        }

        private static async Task<string> SeedMemberAsync()
        {
            string firstName = NEXT_FIRST_NAME();
            string lastName = NEXT_LAST_NAME();
            string email = GET_NEXT_EMAIL(firstName, lastName);
            string phone = NEXT_PHONE();
            string personalId = NEXT_USER_PERSONAL_ID();
            return await SeedUserAsync(email, firstName, lastName, phone, personalId, null);
        }

        private static async Task<string> SeedManagerAsync()
        {
            string firstName = NEXT_FIRST_NAME();
            string lastName = NEXT_LAST_NAME();
            string email = GET_NEXT_EMAIL(firstName, lastName);
            string phone = NEXT_PHONE();
            string personalId = NEXT_USER_PERSONAL_ID();
            string bio = NEXT_BIO();
            return await SeedUserAsync(email, firstName, lastName, phone, personalId, bio);
        }

        private static async Task<string> SeedReceptionistAsync()
        {
            string firstName = NEXT_FIRST_NAME();
            string lastName = NEXT_LAST_NAME();
            string email = NEXT_RECEPTIONIST_EMAIL();
            string phone = NEXT_PHONE();
            string personalId = NEXT_USER_PERSONAL_ID();
            return await SeedUserAsync(email, firstName, lastName, phone, personalId, null);
        }

        private static async Task SeedClassAsync(int gymId)
        {
            string className = NEXT_CLASS_NAME();
            string description = NEXT_CLASS_DESCRIPTION();
            int capacity = NEXT_CLASS_CAPACITY();
            int durationMinutes = NEXT_CLASS_DURATION();

            Class classEntity = new Class
            {
                Name = className,
                Description = description,
                DefaultCapacity = capacity,
                DefaultDuration = TimeSpan.FromMinutes(durationMinutes),
                GymId = gymId
            };


            await classRepository.AddAsync(classEntity);
        }
        
        private static async Task CreateGymUserRoleAsync(string userId, string role, int gymId, int branchId){
            GymUserRole gymUserRole = new GymUserRole
            {
                UserId = userId,
                Role = role,
                GymId = gymId,
                BranchId = branchId,
                AssignedAt = DateTime.UtcNow - TimeSpan.FromDays(new Random().Next(30, 365)),
            };
            await gymUserRoleRepository.AddAsync(gymUserRole);
        }
        private static async Task<string> SeedUserAsync(string email,
                                        string firstName, string lastName, string phone, string personalId, string? bio)
        {
            var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            await userManager.CreateAsync(user, "Password123!");
            await userManager.AddToRoleAsync(user, AppRoles.User);
            UserProfile profile = new UserProfile
            {
                UserId = user.Id,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                PersonalId = personalId,
                Bio = bio
            };

            await userProfileRepository.AddAsync(profile);
            return user.Id;
        }

    }
}