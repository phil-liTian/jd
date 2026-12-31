namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    public class ShareModel
    {
        /// <summary>
        /// 图片地址
        /// </summary>
        public string Picture { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
    }

    /// <summary>
    /// 分享信息响应
    /// </summary>
    public class ShareResponse : ResponseModel<ShareModel>
    {
        
    }
}
