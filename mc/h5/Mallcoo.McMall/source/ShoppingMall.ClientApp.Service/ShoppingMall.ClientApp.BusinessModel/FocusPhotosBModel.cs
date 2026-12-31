using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 首页滚屏
    /// </summary>
    public class FocusPhotosBModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动集合
        /// </summary>
        public IList<FocusPhotosInfoBModel> PhotoInfoList { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名字
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商户名字
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>		
        public Status Status { get; set; }

        #region other
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public FocusPhotosBModel()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            PhotoInfoList = new List<FocusPhotosInfoBModel>();
        }
    }


    /// <summary>
    /// 滚动屏图片信息(图片类型统一使用“Photo”类,不要使用此类型)
    /// </summary>
    public class FocusPhotosInfoBModel
    {
        /// <summary>
        /// 跳转后的页面类型
        /// </summary>
        public TargetPageType TargetPageType { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActivityType Type { get; set; }

        /// <summary>
        /// 活动类型下属的分类ID
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 活动类型下属的分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 活动类型下属的分类ID(二级分类)
        /// </summary>
        public long SubCategoryID { get; set; }

        /// <summary>
        /// 活动类型下属的分类名称(二级分类)
        /// </summary>
        public string SubCategoryName { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 官网首页滚动屏图片
        /// </summary>
        public string PhotoForWeb { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否需要登录
        /// </summary>
        public bool NeedLogin { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public FocusPhotosInfoBModel()
        {
            TargetPageType = TargetPageType.Detail;
            Type = ActivityType.Activity;
            CategoryID = 0;
            CategoryName = string.Empty;
            ActivityID = 0;
            ActivityName = string.Empty;
            Photo = string.Empty;
            PhotoForWeb = string.Empty;
            Url = string.Empty;
            StartTime = null;
            EndTime = null;
            Content = string.Empty;
            NeedLogin = false;
        }
    }
}
