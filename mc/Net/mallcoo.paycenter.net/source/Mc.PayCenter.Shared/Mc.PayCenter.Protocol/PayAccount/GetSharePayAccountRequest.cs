using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 获取分账账号
    /// </summary>
    public class GetSharePayAccountRequest : RequestModel, IRequestValidate
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 账号类型  1：商户 | 2：商场 | 3：猫酷平台 | 4：个人 | 0 ：查询所有类型的账号
        /// </summary>
        public int AccountType { get; set; }
        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (Channel <= 0 || MallId <= 0)
            {
                return false;
            }
            return true;
        }
    }
}
