namespace Mc.PayCenter.ClientWrap.UserCenter.Response
{
    /// <summary>
    /// 美团点评会员卡配置
    /// </summary>

    public class MeiTuanMemberCardConfigResponse
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否启用美团点评会员卡功能
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 美团门店ID
        /// </summary>
        public string MeiTuanPoiId { get; set; }

        /// <summary>
        /// 美团店铺名称
        /// </summary>
        public string MeiTuanName { get; set; }

        /// <summary>
        /// 美团门店ID（混淆）
        /// </summary>
        public string OpMeiTuanPoiId { get; set; }

        /// <summary>
        /// 美团门店ID（混淆）获取失败原因
        /// </summary>
        public string OpMeiTuanPoiIdErrMsg { get; set; }

        /// <summary>
        /// 点评门店ID
        /// </summary>
        public string DianPingPoiId { get; set; }

        /// <summary>
        /// 点评门店ID（混淆）
        /// </summary>
        public string OpDianPingPoiId { get; set; }

        /// <summary>
        /// 点评门店ID（混淆）获取失败原因
        /// </summary>
        public string OpDianPingPoiIdErrMsg { get; set; }

        /// <summary>
        /// 是否启用美团点评支付即积分
        /// </summary>
        public bool IsEnablePointAuth { get; set; }
    }
}
