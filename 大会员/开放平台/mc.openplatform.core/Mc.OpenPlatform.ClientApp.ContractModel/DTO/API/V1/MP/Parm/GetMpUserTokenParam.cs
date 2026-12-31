namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.MP
{
    /// <summary>
    /// [获取Token和用户信息接口]入参
    /// </summary>
    public class GetMpUserTokenParam : BaseParam
    {
        /// <summary>
        /// Ticket
        /// </summary>
        public string Ticket { get; set; }
    }
}
