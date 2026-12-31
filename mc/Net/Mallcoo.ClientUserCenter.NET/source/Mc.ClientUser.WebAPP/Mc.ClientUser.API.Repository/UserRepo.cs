using Mc.ClientUser.API.BaseRepository;
using Mc.Mall.Entity;

namespace Mc.ClientUser.API.Repository
{
    public class UserRepo : ClientUserBaseRepository_Mongo<User, long>
    {
    }
}
