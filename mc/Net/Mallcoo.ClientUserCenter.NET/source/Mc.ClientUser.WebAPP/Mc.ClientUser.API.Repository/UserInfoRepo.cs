using Mc.ClientUser.API.BaseRepository;
using Mc.ClientUser.Entity;

namespace Mc.ClientUser.API.Repository
{
    public class UserInfoRepo : ClientUserBaseRepository_Mongo<UserInfo, long>
    {
    }
}
