using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 三里屯销售请求
    /// </summary>
    public class TGLHomeConfigRequest : BaseRequest, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
    
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return "MallID:" + MallID ;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TGLHomeConfigModel
    {
        /// <summary>
        /// 首页 GIF 功能
        /// </summary>
        public List<ImageInfo> GIFIcons { get; set; }
        /// <summary>
        /// 首页 积分换礼 功能配置
        /// </summary>
        public List<ImageInfo> GiftIcons { get; set; }

        /// <summary>
        ///  首页 物质精神 功能配置
        /// </summary>
        public List<ImageInfo> GoodsListIcons { get; set; }

        /// <summary>
        /// Tips
        /// </summary>
        public TipsModel TipsModel { get; set; }

        /// <summary>
        /// 轮播图
        /// </summary>
        public List<ImageInfo> Banners { get; set; }

        /// <summary>
        /// 文章咨询
        /// </summary>
        public List<ImageInfo> Articles { get; set; }
        /// <summary>
        /// 个人中心模块配置
        /// </summary>
        public List<ImageInfo> CenterIcons { get; set; }

        /// <summary>
        /// 服务配置
        /// </summary>
        public List<ImageInfo> ServiceIcons { get; set; }
        /// <summary>
        /// 采用模板图片
        /// </summary>
        public bool IsTemplateOne { get; set; }


        /// <summary>
        /// 小程序转发分享内容
        /// </summary>
        public ShareContent UserShareContent { get; set; }

    }

    public class ShareContent
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 海报
        /// </summary>
        public string Poster { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TGLGoodsTopImage
    {
        /// <summary>
        /// 积分认购列表头图
        /// </summary>
        public string GoodsTopImage { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class TGLCenterConfig
    {
        /// <summary>
        /// 个人中心配置配置
        /// </summary>
        public List<ImageInfo> CenterConfig { get; set; }
    }

    /// <summary>
    /// 图片附加信息
    /// </summary>
    public class ImageInfo
    {
        /// <summary>
        /// 图片链接
        /// </summary>
        public string ImageUrl { get; set; }
        /// <summary>
        /// 图片链接
        /// </summary>
        public string ImageUrl2 { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string JumpUrl { get; set; }
        ///// <summary>
        ///// 系统功能组件-功能名
        ///// </summary>
        //public string JumpUrlTitle { get; set; }
        ///// <summary>
        ///// 系统功能组件-res
        ///// </summary>
        //public string JumpUrlRes { get; set; }
        ///// <summary>
        ///// 小程序ID
        ///// </summary>
        //public string WeAppAppId { get; set; }
        ///// <summary>
        ///// 小程序path
        ///// </summary>
        //public string WeAppPath { get; set; }
        ///// <summary>
        ///// 小程序extraData
        ///// </summary>
        //public string WeAppExtraData { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Title { get; set; }

    }

    /// <summary>
    /// Tips
    /// </summary>
    public class TipsModel
    {
        /// <summary>
        /// 图片链接
        /// </summary>
        public string TipsIcon { get; set; }

        /// <summary>
        /// 提示文案
        /// </summary>
        public string TipsText { get; set; }

    }



    /// <summary>
    /// 前滩太古里 获取组件内容
    /// </summary>
    public class GetComponentsConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 1:Tab组件  2:探索组件  3:任务组件
        /// </summary>
        public int Type { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},type:{Type}";
        }


    }

}
