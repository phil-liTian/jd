namespace Mallcoo.LiteApp.MP.Website.Models.Params.Code
{
    public class UniversalUrlRequest
    {
        /// <summary>
        /// 链接
        /// </summary>
        public string OrignUrl { get; set; }
        /// <summary>
        /// Id
        /// </summary>
        public long UniversalCodeId { get; set; }
        /// <summary>
        /// 原始地址
        /// </summary>
        public long MallId { get; set; }
    }
}
