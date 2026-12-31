using Raven.Rpc.IContractModel;

namespace Mc.Content.Service.ContractModel.Article.Params
{
    /// <summary>
    /// 商场二级分类查询入参
    /// </summary>
    public class SubCategoryRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否只查在文章分类中不隐藏的分类，默认 true
        /// </summary>
        public bool OnlyNotHide { get; set; } = true;

    }
}