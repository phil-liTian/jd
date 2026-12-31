using Mc.PayCenter.ProviderEntity.Account;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 支付身份的相关provider
    /// 一般用作联名会员，会员签约流程，但是注意代扣签约并不在这个方法中
    /// </summary>
    public interface IAccountProvider
    {
        /// <summary>
        /// 查询用户是否已经签约
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<CheckSignResponse> CheckSign(CheckSignRequest request);

        /// <summary>
        /// 获取签约参数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="signRequest"></param>
        /// <returns></returns>
        Task<SignResponse> GetSignParams(SignRequest signRequest);

        /// <summary>
        /// 签约回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        Task<SignCallbackResult> SignCallback(string notify);
    }

}
