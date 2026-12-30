using System.Collections.Concurrent;
using UserManagementApi.Models;

namespace UserManagementApi.Services
{
    public class UserService: IUserService
    {
        private readonly ConcurrentDictionary<int, User> _users = new ConcurrentDictionary<int, User>();
        private int _nextId;
        
        public IEnumerable<User> GetAll()
        {
            return _users.Values.OrderBy(u => u.Id);
        }
        public User? GetById(int id)
        {
            _users.TryGetValue(id, out var user);
            return user;
        }
        public User Create(User user)
        {
            var newUser=new User
            {
                Id=Interlocked.Increment(ref _nextId),
                Name=user.Name,
                Email=user.Email
            };
            _users[newUser.Id] = newUser;
            return newUser;
        }
        public bool Update(int id,User user)
        {
            while (_users.TryGetValue(id, out var existingUser))
            {
                var updatedUser=new User
                {
                    Id=id,
                    Name=user.Name,
                    Email=user.Email    
                };
                if (_users.TryUpdate(id, updatedUser, existingUser))
                {
                    return true;
                }
            }
            return false;
        }
        public bool Delete(int id)
        {
            return _users.TryRemove(id, out _);
        }
    }
}