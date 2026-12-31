namespace Mc.Tuan.AllClientService.Entity
{
    /// <summary>
    /// 企微查询商场开通权限返回参数
    /// </summary>
    public class BusinessConfigGetMallAuthorizeResponse
    {
        /// <summary>
        /// 业务状态码
        /// </summary>
        public int bizCode { get; set; }
        /// <summary>
        ///  业务信息
        /// </summary>
        public string msg { get; set; }

        public BusinessConfigGetMallAuthorizeModel data { get; set; }
    }


    public class BusinessConfigGetMallAuthorizeModel
    {

        public string corpId { get; set; }

        public string agentId { get; set; }
    }
}
