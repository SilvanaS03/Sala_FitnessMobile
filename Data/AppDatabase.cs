using SQLite;
using Sala_FitnessMobile.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sala_FitnessMobile.Data
{
    public class AppDatabase
    {
        private readonly SQLiteAsyncConnection database;

        public AppDatabase(string databasePath)
        {
            database = new SQLiteAsyncConnection(databasePath);

            database.CreateTableAsync<User>().Wait();
            database.CreateTableAsync<Trainer>().Wait();
            database.CreateTableAsync<ClassType>().Wait();
            database.CreateTableAsync<ClassSession>().Wait();
            database.CreateTableAsync<MembershipPlan>().Wait();
            database.CreateTableAsync<Booking>().Wait();
        }

        
        public Task<User> GetUserByEmailAsync(string email)
        {
            return database.Table<User>()
                .Where(user => user.Email == email)
                .FirstOrDefaultAsync();
        }

        public Task<List<User>> GetUsersAsync()
        {
            return database.Table<User>().ToListAsync();
        }

        public Task<User> GetUserByIdAsync(int id)
        {
            return database.Table<User>()
                .Where(u => u.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<int> SaveUserAsync(User user)
        {
            if (user.Id != 0) return database.UpdateAsync(user);
            return database.InsertAsync(user);
        }

        public Task<int> DeleteUserAsync(User user)
        {
            return database.DeleteAsync(user);
        }

        public async Task EnsureAdminAsync()
        {
            User admin = await GetUserByEmailAsync("admin@sala.ro");

            if (admin == null)
            {
                User newAdmin = new User
                {
                    Username = "admin",
                    Email = "admin@sala.ro",
                    PasswordHash = "admin",
                    Role = "Admin"
                };

                await SaveUserAsync(newAdmin);
            }
        }

        public Task<List<Trainer>> GetTrainersAsync()
        {
            return database.Table<Trainer>().ToListAsync();
        }

        public Task<Trainer> GetTrainerAsync(int id)
        {
            return database.Table<Trainer>()
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<int> SaveTrainerAsync(Trainer trainer)
        {
            if (trainer.Id != 0) return database.UpdateAsync(trainer);
            return database.InsertAsync(trainer);
        }

        public Task<int> DeleteTrainerAsync(Trainer trainer)
        {
            return database.DeleteAsync(trainer);
        }

        
        public Task<List<ClassType>> GetClassTypesAsync()
        {
            return database.Table<ClassType>().ToListAsync();
        }

        public Task<int> SaveClassTypeAsync(ClassType classType)
        {
            if (classType.Id != 0) return database.UpdateAsync(classType);
            return database.InsertAsync(classType);
        }

        public Task<int> DeleteClassTypeAsync(ClassType classType)
        {
            return database.DeleteAsync(classType);
        }

       
        public Task<List<ClassSession>> GetClassSessionsAsync()
        {
            return database.Table<ClassSession>().ToListAsync();
        }

        public Task<ClassSession> GetClassSessionByIdAsync(int id)
        {
            return database.Table<ClassSession>()
                .Where(cs => cs.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<int> SaveClassSessionAsync(ClassSession classSession)
        {
            if (classSession.Id != 0) return database.UpdateAsync(classSession);
            return database.InsertAsync(classSession);
        }

        public Task<int> DeleteClassSessionAsync(ClassSession classSession)
        {
            return database.DeleteAsync(classSession);
        }

        
        public Task<List<MembershipPlan>> GetMembershipPlansAsync()
        {
            return database.Table<MembershipPlan>().ToListAsync();
        }

        public Task<int> SaveMembershipPlanAsync(MembershipPlan plan)
        {
            if (plan.Id != 0) return database.UpdateAsync(plan);
            return database.InsertAsync(plan);
        }

        public Task<int> DeleteMembershipPlanAsync(MembershipPlan plan)
        {
            return database.DeleteAsync(plan);
        }

       
        public Task<List<Booking>> GetBookingsAsync()
        {
            return database.Table<Booking>().ToListAsync();
        }

        public Task<List<Booking>> GetBookingsForUserAsync(int userId)
        {
            return database.Table<Booking>()
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        public Task<int> SaveBookingAsync(Booking booking)
        {
            if (booking.Id != 0) return database.UpdateAsync(booking);
            return database.InsertAsync(booking);
        }

        public Task<int> DeleteBookingAsync(Booking booking)
        {
            return database.DeleteAsync(booking);
        }
    }
}
