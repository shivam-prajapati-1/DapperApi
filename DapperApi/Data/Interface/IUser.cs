using DapperApi.Data.Entity;

namespace DapperApi.Data.Interface
{
    public interface IUser
    {
        bool AddUser(User user);
        bool RemoveUser(int id);
        bool UpdateUser(User user);
        User GetUserById(int id);
        List<User> GetAllUser();
    }
}
