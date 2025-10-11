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
        private const string OWNER_1_EMAIL = "owner1@gmail.com";
        private const string OWNER_2_EMAIL = "owner2@gmail.com";
        private const string TRAINER_1_EMAIL = "trainer1@gmail.com";
        private const string TRAINER_2_EMAIL = "trainer2@gmail.com";
        private const string TRAINER_3_EMAIL = "trainer3@gmail.com";
        private const string TRAINER_4_EMAIL = "trainer4@gmail.com";
        private const string TRAINER_5_EMAIL = "trainer5@gmail.com";
        private const string TRAINER_6_EMAIL = "trainer6@gmail.com";
        private const string MEMBER_1_EMAIL = "member1@gmail.com";
        private const string MEMBER_2_EMAIL = "member2@gmail.com";
        private const string MEMBER_3_EMAIL = "member3@gmail.com";
        private const string MEMBER_4_EMAIL = "member4@gmail.com";
        private const string MEMBER_5_EMAIL = "member5@gmail.com";
        private const string MEMBER_6_EMAIL = "member6@gmail.com";
        private const string MEMBER_7_EMAIL = "member7@gmail.com";
        private const string MEMBER_8_EMAIL = "member8@gmail.com";
        private const string MEMBER_9_EMAIL = "member9@gmail.com";
        private const string MEMBER_10_EMAIL = "member10@gmail.com";
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            UserManager<ApplicationUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            IRepository<UserProfile> userProfileRepository = scope.ServiceProvider.GetRequiredService<IRepository<UserProfile>>();
            IRepository<Gym> gymRepository = scope.ServiceProvider.GetRequiredService<IRepository<Gym>>();
            await SeedUsersAsync(userManager, userProfileRepository);
            await SeedGymsAsync(userManager, gymRepository);
        }

        private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, IRepository<UserProfile> userProfileRepository)
        {
            await SeedUserAsync(userManager, userProfileRepository, OWNER_1_EMAIL, "Sarah", "Johnson", "+1555123001", "ID001", "Gym owner with 10+ years experience");
            await SeedUserAsync(userManager, userProfileRepository, OWNER_2_EMAIL, "Mike", "Chen", "+1555123002", "ID002", "Highly motivated gym owner and fitness enthusiast");
            await SeedUserAsync(userManager, userProfileRepository, TRAINER_1_EMAIL, "Alex", "Rodriguez", "+1555123003", "ID003", "Certified personal trainer specializing in strength training");
            await SeedUserAsync(userManager, userProfileRepository, TRAINER_2_EMAIL, "Lisa", "Thompson", "+1555123004", "ID004", "Yoga and pilates instructor");
            await SeedUserAsync(userManager, userProfileRepository, TRAINER_3_EMAIL, "Jessica", "Williams", "+1555123005", "ID005", "Cardio and HIIT specialist");
            await SeedUserAsync(userManager, userProfileRepository, TRAINER_4_EMAIL, "Marcus", "Davis", "+1555123006", "ID006", "CrossFit and functional fitness trainer");
            await SeedUserAsync(userManager, userProfileRepository, TRAINER_5_EMAIL, "Rachel", "Garcia", "+1555123010", "ID010", "Nutrition specialist and wellness coach");
            await SeedUserAsync(userManager, userProfileRepository, TRAINER_6_EMAIL, "Kevin", "Martinez", "+1555123011", "ID011", "Sports conditioning and rehabilitation expert");
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_1_EMAIL, "John", "Smith", "+1555123007", "ID007", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_2_EMAIL, "Emma", "Wilson", "+1555123008", "ID008", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_3_EMAIL, "David", "Brown", "+1555123009", "ID009", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_4_EMAIL, "Ashley", "Miller", "+1555123012", "ID012", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_5_EMAIL, "Christopher", "Anderson", "+1555123013", "ID013", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_6_EMAIL, "Jennifer", "Taylor", "+1555123014", "ID014", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_7_EMAIL, "Matthew", "Thomas", "+1555123015", "ID015", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_8_EMAIL, "Amanda", "Jackson", "+1555123016", "ID016", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_9_EMAIL, "Daniel", "White", "+1555123017", "ID017", null);
            await SeedUserAsync(userManager, userProfileRepository, MEMBER_10_EMAIL, "Michelle", "Harris", "+1555123018", "ID018", null);
        }

        private static async Task SeedUserAsync(UserManager<ApplicationUser> userManager, IRepository<UserProfile> userProfileRepository,
                                        string email, string firstName, string lastName, string phone, string personalId, string? bio)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, "Password123!");
                if (result.Succeeded)
                {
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
                }
            }
        }

        private static async Task SeedGymsAsync(UserManager<ApplicationUser> userManager, IRepository<Gym> gymRepository)
        {
            await SeedGymAsync(gymRepository, userManager,
                OWNER_1_EMAIL,
                "FitZone Downtown",
                "Premium fitness center in the heart of downtown with state-of-the-art equipment",
                "+1 (555) 123-4567",
                "downtown@fitzone.com",
                "123 Main St, Downtown");

            await SeedGymAsync(gymRepository, userManager,
                OWNER_1_EMAIL,
                "FlexStudio North",
                "Family-friendly gym with spacious workout areas and childcare services",
                "+1 (555) 234-5678",
                "northside@fitzone.com",
                "456 Oak Ave, Northside");

            await SeedGymAsync(gymRepository, userManager,
                OWNER_2_EMAIL,
                "PowerGym Elite",
                "High-intensity training facility for serious athletes and fitness enthusiasts",
                "+1 (555) 345-6789",
                "info@powergym.com",
                "789 Fitness Blvd, City Mall");
            await SeedGymAsync(gymRepository, userManager,
                OWNER_2_EMAIL,
                "EliteGym East",
                "Conveniently located gym with a wide range of equipment and classes",
                "+1 (555) 456-7890",
                "downtown@powergym.com",
                "321 Elm St, Downtown");

        }

        private static async Task SeedGymAsync(IRepository<Gym> gymRepository, UserManager<ApplicationUser> userManager,
                string ownerEmail, string name, string description, string phone, string email, string address)
        {
            ApplicationUser? owner = await userManager.FindByEmailAsync(ownerEmail);
            if (owner == null)
                return;
            bool exists = gymRepository.Any(g => g.Name == name && g.OwnerId == owner.Id);
            if (exists)
                return;
            Gym gym = new Gym
            {
                Name = name,
                Description = description,
                Phone = phone,
                Email = email,
                Address = address,
                OwnerId = owner.Id
            };
            await gymRepository.AddAsync(gym);
        }
    }
}