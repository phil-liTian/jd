namespace Mc.ClientUser.API.Business.Model
{
    public class WechatDecryptedMobileRequest
    {
        /// <summary>
        /// 参数校验
        /// </summary>
        /// <returns>true：校验失败，false：校验成功</returns>
        public bool IsInvalid() => MallID < 1 
                                   || string.IsNullOrWhiteSpace(Code) 
                                   || string.IsNullOrWhiteSpace(AppID)
                                   || string.IsNullOrWhiteSpace(EncryptedData)
                                   || string.IsNullOrWhiteSpace(Iv);

        public long MallID { get; set; }
        
        public string Code { get; set; }
        public string AppID { get; set; }
        public string EncryptedData { get; set; }
        public string Iv { get; set; }
    }
}