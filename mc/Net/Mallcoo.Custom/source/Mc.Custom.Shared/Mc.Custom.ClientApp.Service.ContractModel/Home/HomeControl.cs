using Mc.Custom.Enum.DYC;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Home
{

    /// <summary>
    /// tags
    /// </summary>
    public class TagModel
    {
        public string ID { get; set; }

        public string Name { get; set; }

    }
    /// <summary>
    /// 获取标签的request
    /// </summary>
    public class TagRequest : RequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UID { get; set; } = 0;

    }
    /// <summary>
    /// 保存个人兴趣标签
    /// </summary>
    public class SaveTagRequest : TagRequest
    {
        /// <summary>
        /// 用户标签
        /// </summary>
        public List<TagModel> TagList { get; set; }
    }
    /// <summary>
    /// 请求值
    /// </summary>
    public class HomeControlRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户标签
        /// </summary>
        public List<TagModel> TagList { get; set; }
        /// <summary>
        /// 内容展示模式
        /// </summary>
        public DisplayMode Mode { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; } = 0;
    }
    /// <summary>
    /// 标签返回值
    /// </summary>
    public class InterestTagResponse : ResponseModel<InterestTagModel>
    { }
    /// <summary>
    /// 标签内容
    /// </summary>
    public class InterestTagModel
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public List<TagModel> TagList { get; set; }
    }
    /// <summary>
    /// 内容
    /// </summary>
    public class ModuleContentModel
    {
        #region 通用

        /// <summary>
        /// 展示标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Url { get; set; }

        #endregion

        #region 模式二，三
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime? Time { get; set; }
        #endregion

        #region 模式三
        /// <summary>
        /// 展示标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 价格
        /// </summary>
        public Double Price { get; set; }
        #endregion 

        #region 模式四
        /// <summary>
        /// 积分值
        /// </summary>
        public int Integral { get; set; }
        #endregion

    }

    /// <summary>
    /// 模块数据
    /// </summary>
    public class ModuleModel
    {
        /// <summary>
        /// 显示方式
        /// </summary>
        public DisplayMode DisplayMode { get; set; }
        /// <summary>
        /// 标题说明
        /// </summary>
        public string TitleDesc { get; set; }
        /// <summary>
        /// 更多的链接
        /// </summary>
        public string MoreUrl { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public List<ModuleContentModel> Contents { get; set; }
    }
    /// <summary>
    /// 返回值
    /// </summary>
    public class HomeControlResponse : ResponseModel<ModuleModel>
    {
    }
}
