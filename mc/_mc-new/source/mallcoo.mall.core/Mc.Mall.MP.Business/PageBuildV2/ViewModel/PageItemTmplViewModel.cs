using Mc.Mall.Enum;

namespace Mc.Mall.MP.Business.PageBuildV2.ViewModel
{
    public class PageItemTmplViewModel
    {
        public string CodeID { get; set; }
        /// <summary>
        /// 组件类型，与ExKey组成最后的Key
        /// </summary>
        public PageAsse PageAsse { get; set; }
        public string ExKey { get; set; }
        public string Url { get; set; }
    }
}
