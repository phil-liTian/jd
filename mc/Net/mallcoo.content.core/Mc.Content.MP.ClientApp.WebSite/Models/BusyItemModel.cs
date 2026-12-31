namespace Mc.Content.MP.ClientApp.WebSite.Models
{
    /// <summary>
    /// 浮标广告配置入参
    /// </summary>
    public class BusyItemModel
    {
        /// <summary>
        /// 浮标广告ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否展示
        /// </summary>
        public bool IsShow { get; set; }
        /// <summary>
        /// 展示环境
        /// </summary>
        public List<int> ShowEnvironment { get; set; } = new List<int>();
        /// <summary>
        /// 展示位置
        /// </summary>
        public List<int> ShowLocation { get; set; }= new List<int>();
        /// <summary>
        /// 浮标图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string SysfunctionData { get; set; }
    }
}
