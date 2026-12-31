using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 回调服务接口
    /// </summary>
    public interface ICallBackService
    {
        /// <summary>
        /// 支付回调处理
        /// </summary>
        /// <param name="notify">通知内容</param>
        /// <param name="channel">通知渠道</param>
        /// <returns></returns>
        Task<string> CallBack(string notify, int channel);

        /// <summary>
        /// 招商银行签约通知回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        Task<string> CmbUserSignCallBack(string notify);

        Task<RefundCallbackResponse> RefundCallBack(string notify, int channel);

        /// <summary>
        /// 通用支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<PayCallbackResponse> CallBackCommon(string notify, int channel);
    }
}
