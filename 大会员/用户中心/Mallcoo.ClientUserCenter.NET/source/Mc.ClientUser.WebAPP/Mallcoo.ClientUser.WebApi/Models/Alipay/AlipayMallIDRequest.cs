namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class AlipayMallIDRequest
    {
        public bool IsInvalid() => !IsValid();
        public bool IsValid() => MallID > 0;

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

    }
}