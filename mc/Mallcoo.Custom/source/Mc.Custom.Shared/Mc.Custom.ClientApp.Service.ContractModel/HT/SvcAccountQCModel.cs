namespace Mc.Custom.ClientApp.Service.ContractModel.HT
{
    public class SvcAccountQCModel : SvcQrCodeModel
    {
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 储值卡金额
        /// </summary>
        public string Amount { get; set; } = "0";
    }

    public class SvcQrCodeModel
    {
        /// <summary>
        /// 二维码
        /// </summary>
        public string QrCode { get; set; }
    }
}
