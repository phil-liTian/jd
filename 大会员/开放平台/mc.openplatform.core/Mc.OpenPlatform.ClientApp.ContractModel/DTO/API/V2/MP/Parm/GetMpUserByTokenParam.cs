namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.MP
{
    /// <summary>
    /// [获取用户信息接口]参数
    /// </summary>
    public class GetMpUserByTokenParam : BaseParam
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }
    }
}
