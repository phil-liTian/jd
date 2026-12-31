using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.ClientUser.API.Repository
{
    public interface IMallConfigRepo
    {
        /// <summary>
        /// 是否支持CRM第三方平台
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="snsType">CRM支持的第三方平台</param>
        /// <returns></returns>
        Task<bool> IsSupportedSnsTypeAsync(long mallID, SNSType snsType);
    }
}