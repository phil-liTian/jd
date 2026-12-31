using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CustomMemberRights
{
    public class CustomMemberRightsRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 内容id
        /// </summary>
        public long ArticleId { get; set; }

        /// <summary>
        /// 一级分类id
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 2级分类id
        /// </summary>
        public int SubID { get; set; }

    }

    /// <summary>
    /// 文章列表
    /// </summary>
    public class CustomMemberRightsResponse : ResponseModel<List<CustomMemberRightsModel>>
    {

    }

    /// <summary>
    /// 文章
    /// </summary>
    public class CustomMemberRightsModel
    {

        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 列表显示标题
        /// </summary>
        public string LSubTitle { get; set; }
        /// <summary>
        /// 列表显示图片
        /// </summary>
        public string LTitleImage { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string TitleImage { get; set; }

        /// <summary>
        /// 内容标题
        /// </summary>
        public string ContentTitle { get; set; }

        /// <summary>
        /// 内容图标
        /// </summary>
        public string ContentImage { get; set; }


        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 一级分类
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 二级分类ID列表
        /// </summary>
        public List<int> SubCategoryIDs { get; set; }
        /// <summary>
        /// 二级分类
        /// </summary>
        public string SubCategoryName { get; set; }
     
        /// <summary>
        /// 是否使用外部页面
        /// </summary>
        public bool IsOuterLink { get; set; }
        /// <summary>
        /// 外部页面地址
        /// </summary>
        public string OuterLinkUrl { get; set; }
        /// <summary>
        /// 页面模式
        /// </summary>
        public int ViewType { get; set; } = 2;
        /// <summary>
        /// 在文章列表中显示
        /// </summary>
        public bool IsDisplayOnList { get; set; } = true;


        /// <summary>
        /// 富文本内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否有扩展按钮
        /// </summary>
        public bool HaveExtButton { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ExtButtonTitle { get; set; }

        /// <summary>
        /// 扩展
        /// </summary>
        public string ExtButtonUrl { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;


    }


    /// <summary>
    /// 文章详情
    /// </summary>
    public class CustomMemberRightsDetailResponse : ResponseModel<CustomMemberRightsModel>
    {

    }


}
