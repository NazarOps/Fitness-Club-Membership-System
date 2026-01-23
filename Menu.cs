using FitnessClubMembershipSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace FitnessClubMembershipSystem
{
    public class Menu
    {
        private int? _loggedInUserId = null;
        private int? _loggedInAccountId = null;



        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            return HashPassword(inputPassword) == storedHash;
        }






        public void Run()
        {
            Console.CursorVisible = false;

            while (true)
            {
                bool isLoggedIn = ShowAuthMenu();

                if (isLoggedIn)
                {
                    ShowUserMenu();
                }
            }
        }

        private bool ShowAuthMenu()
        {
            string[] menu = { "Sign in", "Sign up" };
            int selectedIndex = 0;

            while (true)
            {
                Console.Clear();

                for (int i = 0; i < menu.Length; i++)
                {
                    Console.WriteLine(i == selectedIndex ? $"> {menu[i]}" : $"  {menu[i]}");
                }

                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.DownArrow:
                        selectedIndex = (selectedIndex + 1) % menu.Length;
                        break;

                    case ConsoleKey.UpArrow:
                        selectedIndex = (selectedIndex - 1 + menu.Length) % menu.Length;
                        break;

                    case ConsoleKey.Enter:
                        return selectedIndex == 0
                            ? SignIn()
                            : SignUp();
                }
            }
        }

        private bool SignIn()
        {
            Console.Clear();
            Console.Write("Enter your email: ");
            string email = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Enter your password: ");
            string password = Console.ReadLine()?.Trim() ?? "";

            using var context = new FitnessClubDatabaseContext();

            var account = context.Accounts
                .FirstOrDefault(a => a.Email == email);

            if (account == null || !VerifyPassword(password, account.PasswordHash))
            {
                Console.WriteLine("\nInvalid email or password.");
                Console.ReadKey();
                return false;
            }

            _loggedInUserId = account.UserId;
            _loggedInAccountId = account.AccountId;
            Console.WriteLine("\nSigned in successfully!");
            Console.ReadKey();
            return true;
        }


        private bool SignUp()
        {
            Console.Clear();

            Console.Write("Enter your email: ");
            string email = Console.ReadLine()?.Trim() ?? "";

            using var context = new FitnessClubDatabaseContext();

            if (context.Accounts.Any(a => a.Email == email))
            {
                Console.WriteLine("\nAccount already exists.");
                Console.ReadKey();
                return false;
            }

            Console.Write("First name: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Last name: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            // 1) Create user
            var user = new User { FirstName = firstName, LastName = lastName };
            context.Users.Add(user);
            context.SaveChanges();

            // 2) Get role
            int roleId = context.Roles
                .Where(r => r.Name == "Customer")
                .Select(r => r.RoleId)
                .FirstOrDefault();

            if (roleId == 0)
            {
                Console.WriteLine("\nRole 'Customer' does not exist. Seed Role table first.");
                Console.ReadKey();
                return false;
            }

            // 3) Create account
            context.Accounts.Add(new Account
            {
                UserId = user.UserId,
                Email = email,
                PasswordHash = HashPassword(password),
                RoleId = roleId
            });

            context.SaveChanges();

            // 4) Create default membership
            int basicTypeId = context.MembershipTypes
                .Where(mt => mt.Name == "Basic")
                .Select(mt => mt.MembershipTypeId)
                .FirstOrDefault();

            if (basicTypeId == 0)
            {
                basicTypeId = context.MembershipTypes
                    .Select(mt => mt.MembershipTypeId)
                    .FirstOrDefault();
            }

            if (basicTypeId == 0)
            {
                Console.WriteLine("\nNo MembershipTypes exist. Seed MembershipType table first.");
                Console.ReadKey();
                return true; // kontot är skapat men ingen membership
            }

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            context.Memberships.Add(new Membership
            {
                UserId = user.UserId,
                MembershipTypeId = basicTypeId,
                IsActive = true,
                StartDate = today,
                EndDate = today.AddMonths(1)
            });

            context.SaveChanges();

            Console.WriteLine("\nAccount created successfully + membership added!");
            Console.ReadKey();
            return true;
        }


        private void ShowUserMenu()
        {
            int selectedIndex = 0;

            string[] options =
            {
                "Check upcoming classes",
                "Enroll in class",
                "Check available equipment",
                "Check membership",
                "Account settings",
                "Log out"
            };

            while (true)
            {
                Console.Clear();
                Console.WriteLine("What would you like to do?\n");

                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"> {options[i]}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {options[i]}");
                    }
                }

                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex--;
                        if (selectedIndex < 0)
                            selectedIndex = options.Length - 1;
                        break;

                    case ConsoleKey.DownArrow:
                        selectedIndex++;
                        if (selectedIndex >= options.Length)
                            selectedIndex = 0;
                        break;

                    case ConsoleKey.Enter:
                        HandleMenuSelection(selectedIndex);
                        if (selectedIndex == 5) // Log out
                            return;
                        break;
                }
            }

        }

        private void HandleMenuSelection(int index)
        {
            using var context = new FitnessClubDatabaseContext();
            Console.Clear();


            switch (index)
            {
                case 0:
                    Console.WriteLine("Current classes");

                    var upcoming = context.ClassSchedules
                    .Include(cs => cs.Class)
                    .Where(cs => cs.StartTime >= DateTime.Now)
                    .OrderBy(cs => cs.StartTime)
                    .Select(cs => new
                    {
                        cs.ScheduleId,
                        ClassName = cs.Class.Name,
                        cs.StartTime,
                        cs.EndTime
                    })
                    .ToList();

                    if (upcoming.Count == 0)
                    {
                        Console.WriteLine("Showing latest classes:\n");

                        upcoming = context.ClassSchedules
                            .Include(cs => cs.Class)
                            .OrderByDescending(cs => cs.StartTime)
                            .Take(10)
                            .Select(cs => new
                            {
                                cs.ScheduleId,
                                ClassName = cs.Class.Name,
                                cs.StartTime,
                                cs.EndTime
                            })
                            .ToList();
                    }

                    foreach (var item in upcoming)
                    {
                        Console.WriteLine($"{item.ScheduleId}: {item.ClassName} | {item.StartTime:g} - {item.EndTime:t}");
                    }

                    break;

                case 1:
                    EnrollInClass();
                    break;

                case 2:
                    CheckAvailableEquipment();
                    break;

                case 3:
                    MembershipStatus();
                    break;

                case 4:
                    AccountSettings();
                    break;

                case 5:
                    Console.WriteLine("Logging out...");
                    _loggedInUserId = null;
                    _loggedInAccountId = null;

                    return;
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        private void EnrollInClass()
        {
            if (_loggedInUserId == null)
            {
                Console.WriteLine("You must be logged in.");
                Console.ReadKey();
                return;
            }

            using var context = new FitnessClubDatabaseContext();
            Console.Clear();

            // 1) Lista kommande pass + hur många som är anmälda
            var upcoming = context.ClassSchedules
     .Include(cs => cs.Class)
     .Where(cs => cs.StartTime >= DateTime.Now)
     .OrderBy(cs => cs.StartTime)
     .Select(cs => new
     {
         cs.ScheduleId,
         ClassName = cs.Class.Name,
         cs.StartTime,
         cs.EndTime,
         Capacity = cs.Class.Capacity,
         EnrolledCount = context.ClassEnrollments.Count(e => e.ScheduleId == cs.ScheduleId)
     })
     .ToList();

            if (upcoming.Count == 0)
            {
                Console.WriteLine("No upcoming classes found. Showing latest classes instead...\n");

                upcoming = context.ClassSchedules
                    .Include(cs => cs.Class)
                    .OrderByDescending(cs => cs.StartTime)
                    .Take(10)
                    .Select(cs => new
                    {
                        cs.ScheduleId,
                        ClassName = cs.Class.Name,
                        cs.StartTime,
                        cs.EndTime,
                        Capacity = cs.Class.Capacity,
                        EnrolledCount = context.ClassEnrollments.Count(e => e.ScheduleId == cs.ScheduleId)
                    })
                    .ToList();
            }

            if (upcoming.Count == 0)
            {
                Console.WriteLine("No classes exist in the database.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Classes:\n");
            foreach (var item in upcoming)
            {
                int spotsLeft = item.Capacity - item.EnrolledCount;
                Console.WriteLine($"{item.ScheduleId}) {item.ClassName} | {item.StartTime:g}-{item.EndTime:t} | Spots left: {spotsLeft}");
            }


            // 2) Välj ScheduleID
            Console.Write("\nEnter ScheduleID to enroll (or 0 to cancel): ");
            if (!int.TryParse(Console.ReadLine(), out int scheduleId) || scheduleId < 0)
            {
                Console.WriteLine("Invalid input.");
                Console.ReadKey();
                return;
            }

            if (scheduleId == 0) return;

            var chosen = upcoming.FirstOrDefault(x => x.ScheduleId == scheduleId);
            if (chosen == null)
            {
                Console.WriteLine("That ScheduleID does not exist.");
                Console.ReadKey();
                return;
            }

            // 3) Stoppa dubbelbokning
            bool alreadyEnrolled = context.ClassEnrollments.Any(e =>
                e.ScheduleId == scheduleId && e.UserId == _loggedInUserId.Value);

            if (alreadyEnrolled)
            {
                Console.WriteLine("You are already enrolled in this class.");
                Console.ReadKey();
                return;
            }

            // 4) Capacity-check
            int spotsLeftNow = chosen.Capacity - chosen.EnrolledCount;
            if (spotsLeftNow <= 0)
            {
                Console.WriteLine("Class is full.");
                Console.ReadKey();
                return;
            }

            // 5) Insert i kopplingstabellen ClassEnrollment
            var schedule = context.ClassSchedules.First(cs => cs.ScheduleId == scheduleId);

            context.ClassEnrollments.Add(new ClassEnrollment
            {
                ScheduleId = scheduleId,
                UserId = _loggedInUserId.Value,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime
            });

            try
            {
                context.SaveChanges();
                Console.WriteLine("Enrolled successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to enroll.");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);
            }

            Console.ReadKey();
        }

        private void CheckAvailableEquipment()
        {
            using var context = new FitnessClubDatabaseContext();

            var equipment = context.Equipment.ToList();

            if (equipment.Count == 0)
            {
                Console.WriteLine("No equipment found.");
                return;
            }

            Console.WriteLine("Available equipment:\n");

            foreach (var e in equipment)
            {
                Console.WriteLine(
                    $"ID: {e.EquipmentId} | Brand: {e.Brand} | Amount: {e.Amount}"
                );
            }
        }

        private void MembershipStatus()
        {
            if (_loggedInUserId == null)
            {
                Console.WriteLine("You must be logged in.");
                Console.ReadKey();
                return;
            }

            using var context = new FitnessClubDatabaseContext();
            Console.Clear();

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            var membership = context.Memberships
                .Include(m => m.MembershipType)
                .FirstOrDefault(m => m.UserId == _loggedInUserId.Value && m.IsActive);

            if (membership == null)
            {
                Console.WriteLine("You do not have an active membership.");
                Console.WriteLine("Ask staff to assign one or create one during SignUp.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Your membership status:\n");
            Console.WriteLine($"Type: {membership.MembershipType.Name}");
            Console.WriteLine($"Access: {membership.MembershipType.AccessLevel}");
            Console.WriteLine($"Valid from: {membership.StartDate:yyyy-MM-dd}");
            Console.WriteLine($"Valid until: {membership.EndDate:yyyy-MM-dd}");
            Console.WriteLine(membership.EndDate < today ? "Status: ❌ EXPIRED" : "Status: ✅ ACTIVE");

            var availableTypes = context.MembershipTypes
                .Where(mt => mt.MembershipTypeId != membership.MembershipTypeId)
                .ToList();

            Console.WriteLine("\nUpgrade membership?");
            Console.WriteLine("0) Keep current membership");
            for (int i = 0; i < availableTypes.Count; i++)
                Console.WriteLine($"{i + 1}) {availableTypes[i].Name} ({availableTypes[i].AccessLevel})");

            Console.Write("\nChoose option: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 0 || choice > availableTypes.Count)
            {
                Console.WriteLine("Invalid choice.");
                Console.ReadKey();
                return;
            }

            if (choice == 0)
            {
                Console.WriteLine("Membership unchanged.");
                Console.ReadKey();
                return;
            }

            var newType = availableTypes[choice - 1];

            // inaktivera gamla
            membership.IsActive = false;

            // skapa ny
            context.Memberships.Add(new Membership
            {
                UserId = _loggedInUserId.Value,
                MembershipTypeId = newType.MembershipTypeId,
                IsActive = true,
                StartDate = today,
                EndDate = today.AddMonths(1)
            });

            context.SaveChanges();

            Console.WriteLine($"\nMembership upgraded to {newType.Name}!");
            Console.ReadKey();
        }

        private void AccountSettings()
        {
            if (_loggedInUserId == null || _loggedInAccountId == null)
            {
                Console.WriteLine("You must be logged in.");
                Console.ReadKey();
                return;
            }

            string[] options =
            {
                "Delete my account",
                "Change role",
                "Back"
            };

            int selected = 0;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Account settings:\n");

                for (int i = 0; i < options.Length; i++)
                    Console.WriteLine(i == selected ? $"> {options[i]}" : $"  {options[i]}");

                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow) selected = (selected - 1 + options.Length) % options.Length;
                if (key == ConsoleKey.DownArrow) selected = (selected + 1) % options.Length;

                if (key == ConsoleKey.Enter)
                {
                    if (selected == 0) 
                    {
                        DeleteAccount();
                        return; 
                    }

                    if (selected == 1)
                    {
                        ChangeRole();
                    }

                    else
                    {
                        return; 
                    }
                }
            }
        }

        private void DeleteAccount()
        {
            if (_loggedInUserId == null || _loggedInAccountId == null)
                return;

            Console.Clear();
            Console.WriteLine("⚠️ This will permanently delete your account and related data.");
            Console.Write("Type DELETE to confirm: ");
            string confirm = Console.ReadLine()?.Trim() ?? "";

            if (!confirm.Equals("DELETE", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Cancelled.");
                Console.ReadKey();
                return;
            }

            using var context = new FitnessClubDatabaseContext();

            int userId = _loggedInUserId.Value;
            int accountId = _loggedInAccountId.Value;

           
            var enrollments = context.ClassEnrollments.Where(e => e.UserId == userId);
            context.ClassEnrollments.RemoveRange(enrollments);

            var checkins = context.CheckIns.Where(c => c.UserId == userId);
            context.CheckIns.RemoveRange(checkins);

            var memberships = context.Memberships.Where(m => m.UserId == userId);
            context.Memberships.RemoveRange(memberships);

            
            context.Set<Dictionary<string, object>>("UserRole")
                .Where(ur => EF.Property<int>(ur, "UserId") == userId)
                .ExecuteDelete(); 

            var account = context.Accounts.FirstOrDefault(a => a.AccountId == accountId);
            if (account != null) context.Accounts.Remove(account);

            var user = context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user != null) context.Users.Remove(user);

            try
            {
                context.SaveChanges();
                Console.WriteLine("\n✅ Account deleted.");
                _loggedInUserId = null;
                _loggedInAccountId = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n❌ Failed to delete account.");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);
            }

            Console.ReadKey();
        }

        private bool IsPrivilegedRole(string roleName)
        {
            return roleName == "Admin" || roleName == "Staff";
        }

        private void ChangeRole()
        {
            if (_loggedInUserId == null || _loggedInAccountId == null)
                return;

            using var context = new FitnessClubDatabaseContext();
            Console.Clear();

            var account = context.Accounts
                .Include(a => a.Role)
                .FirstOrDefault(a => a.AccountId == _loggedInAccountId.Value);

            if (account == null || account.Role == null)
            {
                Console.WriteLine("Account or role not found.");
                Console.ReadKey();
                return;
            }

            string currentRole = account.Role.Name;

            Console.WriteLine($"Current role: {currentRole}\n");

            // 🚫 SPÄRR: Customers får inte byta roll
            if (!IsPrivilegedRole(currentRole))
            {
                Console.WriteLine("You are not allowed to change your role.");
                Console.WriteLine("Please contact staff if you need role changes.");
                Console.ReadKey();
                return;
            }

            // ✅ Endast Admin/Staff kommer hit
            var roles = context.Roles
                .OrderBy(r => r.RoleId)
                .ToList();

            Console.WriteLine("Choose new role (0 = cancel):");
            for (int i = 0; i < roles.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {roles[i].Name}");
            }

            Console.Write("\nChoice: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 0 || choice > roles.Count)
            {
                Console.WriteLine("Invalid choice.");
                Console.ReadKey();
                return;
            }

            if (choice == 0) return;

            var selectedRole = roles[choice - 1];

            // Uppdatera Account
            account.RoleId = selectedRole.RoleId;

            // Synka UserRole (om du använder den)
            var existingLinks = context.Set<UserRole>()
                .Where(ur => ur.UserId == _loggedInUserId.Value)
                .ToList();

            if (existingLinks.Count > 0)
                context.RemoveRange(existingLinks);

            context.Add(new UserRole
            {
                UserId = _loggedInUserId.Value,
                RoleId = selectedRole.RoleId
            });

            context.SaveChanges();

            Console.WriteLine($"\nRole changed to: {selectedRole.Name}");
            Console.ReadKey();
        }



    }
}
