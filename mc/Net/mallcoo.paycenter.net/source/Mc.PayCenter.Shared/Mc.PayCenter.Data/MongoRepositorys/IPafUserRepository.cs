using System.Threading.Tasks;
using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPafUserRepository
    {
        Task<PafUser> GetById(string id);
        Task<PafUser> GetByMcOpenid(string openid);
        Task Insert(PafUser user);
        Task UpdateToken(string id, string token);
    }
}
