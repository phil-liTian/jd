
namespace Mc.Mall.Service.ContractModel.Export
{
    public class AddExportExcelRequest : RequestModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 导出类型
        /// </summary>
        public int ExportExcelType { get; set; }
        /// <summary>
        /// 筛选条件
        /// </summary>
        public string FilterExp { get; set; }
    }

    public class AddExportExcelRequest2 : RequestModel
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 导出类型
        /// </summary>
        public int ExportExcelType { get; set; }
        /// <summary>
        /// 筛选条件
        /// </summary>
        public string FilterExp { get; set; }
        /// <summary>
        /// Url
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// Desc
        /// </summary>
        public string Desc { get; set; }
    }

    public class AddExportExcelResponse : ResponseModel<long>
    {

    }

}
