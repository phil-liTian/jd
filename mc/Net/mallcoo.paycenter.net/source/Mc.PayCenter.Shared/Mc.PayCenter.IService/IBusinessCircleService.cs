using Mc.PayCenter.Protocol;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface IBusinessCircleService
    {
        /// <summary>
        /// 商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<BusinessCircleEntranceResponse>> Entrance(BusinessCircleEntranceRequest request);
    }
}
