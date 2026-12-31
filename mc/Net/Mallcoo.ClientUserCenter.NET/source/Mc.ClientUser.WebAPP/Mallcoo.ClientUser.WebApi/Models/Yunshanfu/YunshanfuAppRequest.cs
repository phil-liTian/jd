using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Yunshanfu
{
    public sealed class YunshanfuAppRequest : RequestModel
    {
        public bool IsInvalid() => !IsValid();

        public bool IsValid()
        {
            return MallID > 0 && AppType > -1;
        }

        /// <summary>
        /// 云闪付小程序App业务类型
        /// </summary>
        public int AppType { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}