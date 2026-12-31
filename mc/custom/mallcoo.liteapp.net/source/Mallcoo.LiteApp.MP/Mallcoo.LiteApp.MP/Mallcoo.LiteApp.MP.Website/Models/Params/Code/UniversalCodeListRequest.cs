namespace Mallcoo.LiteApp.MP.Website.Models.Params.Code
{
    public class UniversalCodeListRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页吗
        /// </summary>
        public int PageIndex { get; set; }
    }
}
