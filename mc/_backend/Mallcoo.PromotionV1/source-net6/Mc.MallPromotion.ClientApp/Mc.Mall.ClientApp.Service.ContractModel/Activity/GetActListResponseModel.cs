using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 活动列表
    /// </summary>
    public class GetActListResponseModel: ResponseModel<GetActListModel>
    {
    }

    public class GetActListModel
    {
        /// <summary>
        /// 查询分类 显示类型
        /// </summary>
        public int PromotionDisplayStyle { get; set; }
        /// <summary>
        /// 日历背景图片【小程序使用】
        /// </summary>
        public string CalendarBgImg { get; set; }

        public List<GetActItem> ActItems { get; set; }

    }

    public class GetActItem
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 列表图(大图、小图)
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 小图专用
        /// </summary>
        public string PhotoSmall { get; set; }

        /// <summary>
        /// 剩余可报名人数
        /// </summary>
        public long? RemainingCount { get; set; }

        /// <summary>
        /// 前三名报名人头像
        /// </summary>
        public string[] Avatars { get; set; }


        /// <summary>
        /// 活动、优惠状态 (1:进行中；2：即将开始；3：已结束)
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        #region 新增活动分类数据
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 一级分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long SubCategoryID { get; set; }

        /// <summary>
        /// 二级分类名称
        /// </summary>
        public string SubCategoryName { get; set; }

        #endregion

        #region 定制返回排序权重和发布时间
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime PublishTime { get; set; }

        #endregion
        /// <summary>
        /// 活动是否需要报名
        /// </summary>
        public bool IsNeedSignUp { get; set; }
        /// <summary>
        /// 活动是否需要审核
        /// </summary>
        public bool IsAudit { get; set; }
        /// <summary>
        /// 活动已报名人数
        /// </summary>
        public long SignCount { get; set; }

        /// <summary>
        /// 失效数量
        /// </summary>
        public long ExpireCount { get; set; }

        /// <summary>
        /// 是否隐藏活动名额
        /// </summary>
        public bool IsHideSignCount { get; set; }

        /// <summary>
        /// 支付积分
        /// </summary>
        public double PayBonus { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 是否有剩余名额【仅适用有传入时间段的且是一天的 -- 定制】
        /// </summary>
        public bool IsHasSurplusSession { get; set; }
        /// <summary>
        /// 是否商户活动
        /// </summary>
        public bool IsShopActivity { get; set; }

        #region 星河集团定制 返回限制的会员卡名称
        /// <summary>
        /// 是否限制会员卡
        /// </summary>
        public bool IsCardTypeLimit { get; set; }
        /// <summary>
        /// 限制的卡名称
        /// </summary>
        public string CardName { get; set; }
        #endregion
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();
        /// <summary>
        /// 头图
        /// </summary>
        public string HeadImage { get; set; }

        /// <summary>
        /// 活动地址
        /// </summary>
        public string ActAddress { get; set; }

    }

}
