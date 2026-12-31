using System.Threading.Tasks;
using Mc.ClientUser.Entity.SNS;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository
{
    public interface IAutoIntegralAuthSNSRepo
    {
        Task<long> CreateAsync(AutoIntegralAuthSNS entity);
        Task<bool> ExistsAsync(long mallID, string appID, string openID, SNSType snsType, Status status = Status.Normal);
    }
}