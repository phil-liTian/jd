using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 个人资料导出请求
    /// </summary>
    public class ExportPersonalDataRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 短信验证码（EnableExportSmsCheck为true时必填）
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 导出格式：txt/html/xlsx，默认txt
        /// </summary>
        public string Format { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
}
