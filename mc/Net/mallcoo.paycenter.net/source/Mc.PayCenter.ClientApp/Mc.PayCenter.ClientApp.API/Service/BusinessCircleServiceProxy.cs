using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;
using System.Threading.Tasks;

namespace Mc.PayCenter.ClientApp.API
{


    /// <summary>
    /// 商圈相关
    /// </summary>
    public interface IBusinessCircleServiceProxy
    {
        /// <summary>
        /// 商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<BusinessCircleEntranceResponse>> Entrance(BusinessCircleEntranceRequest request);

    }

    /// <summary>
    /// 商圈相关
    /// </summary>
    public class BusinessCircleServiceProxy : IBusinessCircleServiceProxy
    {
        /// <summary>
        /// 商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<BusinessCircleEntranceResponse>> Entrance(BusinessCircleEntranceRequest request)
        {
            return await PayService.Instance.BusinessCircleEntranceAsync(request);
        }
    }
}
