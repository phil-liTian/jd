namespace Mc.PayCenter.Protocol.CustomDeclare
{
    /// <summary>
    /// 获取报关单信息请求参数
    /// </summary>
    public class GetCustomDeclareOrderInfoRequest : PayOrderBase, IRequestValidate
    {

        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 业务报关单号
        /// </summary>
        public string CustomDeclareOrderNo { get; set; }

        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (string.IsNullOrEmpty(OrderNo) && string.IsNullOrEmpty(PayOrderId))
            {
                return false;
            }

            if (MallId <= 0)
            {
                return false;
            }
            return true;
        }
    }
}
