using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.HostCore
{
    public sealed class NewCheckInRequest: CheckInRequest
    {
        /// <summary>
        /// 是否来自微信
        /// </summary>
        public bool IsFromWX { get; set; }
    }
}
