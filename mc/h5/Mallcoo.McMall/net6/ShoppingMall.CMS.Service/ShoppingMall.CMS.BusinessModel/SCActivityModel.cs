using Mc.Mall.Enum;
using ShoppingMall.Enum;
using ShoppingMall.Enum.SCActivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    #region  Request

    public class SCActivityRequest
    {
        public long MallID { get; set; }
        
        public DateTime? ActivityStartDate { get; set; }

        public DateTime? ActivityEndDate { get; set; }
        
        public bool? IsOnline { get; set; }

        public RefType RefType { get; set; }
        
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public SCActivityRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }

    public class SCActivityGetDetailRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class SCActivityOnlineRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class SCActivityOfflineRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class SCActivityDeleteRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class SCRefListRequest
    {
        public long MallID { get; set; }

        public RefType RefType { get; set; }
    }

    public class SCRefShopRequest
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public RefType RefType { get; set; }

        public long RefID { get; set; }

        public double DefaultRate { get; set; }

        public SCRateType SCRateType { get; set; }
    }

    #endregion

    public class SCRefListModel
    {
        public long RefID { get; set; }

        public string RefName { get; set; }
    }

    public class SCRefShopResponse
    {
        /// <summary>
        /// 补差商户配置列表
        /// </summary>
        public List<SCRefShopMobel> SCRefShopList { get; set; }

        /// <summary>
        /// 补差规格配置列表
        /// </summary>
        public List<SCRefSkuModel> SCRefSkuList { get; set; }
        

        public SCRefShopResponse()
        {
            SCRefSkuList = new List<SCRefSkuModel>();
            SCRefShopList = new List<SCRefShopMobel>();
        }
    }

    public class SCRefSkuModel
    {
        public long ShopID { get; set; }

        public string ShopName { get; set; }

        public string ProductName { get; set; }
        
        public long ProductID { get; set; }

        public string PropertyValueIds { get; set; }

        public string PropertyValueNames { get; set; }

        public double Rate { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 秒杀价
        /// </summary>
        public decimal SeckillPrice { get; set; }

        #region 拼团规格相关信息

        /// <summary>
        /// 拼团价格描述
        /// </summary>
        public string GroupPriceDesc { get; set; }

        ///// <summary>
        ///// 拼主价格描述
        ///// </summary>
        //public string GroupOwnerPriceDesc { get; set; }

        #endregion


        /// <summary>
        /// 是否为新增的规格
        /// </summary>
        public bool IsNew { get; set; }
    }

    public class SCRefShopMobel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 比例
        /// </summary>
        public double Rate { get; set; }

        /// <summary>
        /// 是否为新增的商户
        /// </summary>
        public bool IsNew { get; set; }
    }


    public class SCActivityModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }
        
        /// <summary>
        ///  补差优惠项目 1|优惠券 2| 秒杀 3|满减
        /// </summary>
        public RefType RefType { get; set; }

        /// <summary>
        /// 补差关联活动ID，指优惠活动ID、秒杀活动ID，满减活动ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 优惠券详情列表
        /// </summary>
        public SCDiscountCouponModel SCDiscountCouponModel { get; set; }

        /// <summary>
        /// 秒杀详情列表
        /// </summary>
        public SCSecKillModel SCSecKillModel { get; set; }

        /// <summary>
        /// 拼团详情列表
        /// </summary>
        public SCGroupModel SCGroupModel { get; set; }

        /// <summary>
        /// 满减详情列表
        /// </summary>
        public SCMoneyOffModel SCMoneyOffModel { get; set; }

        /// <summary>
        /// 勋章相关
        /// </summary>
        public SCMedalModel SCMedalModel { get; set; }

        /// <summary>
        /// 积分抵现相关
        /// </summary>
        public SCPointsCashModel SCPointsCashModel { get; set; }

        /// <summary>
        /// 补差活动开始时间
        /// </summary>
        public DateTime ActivityStartTime { get; set; }

        /// <summary>
        /// 补差活动结束时间
        /// </summary>
        public DateTime ActivityEndTime { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #region other
        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }

        /// <summary>
        /// 记录创建时间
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
    }

    /// <summary>
    /// 优惠券的返回dto
    /// </summary>
    public class SCDiscountCouponModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 券中心 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券中心 券编号
        /// </summary>
        public string CouponCode { get; set; }
        /// <summary>
        /// 券中心 券类型
        /// </summary>
        public CouponType CouponType { get; set; }
    }

    /// <summary>
    /// 秒杀的返回dto
    /// </summary>
    public class SCSecKillModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 秒杀活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }

    /// <summary>
    /// 拼团的返回dto
    /// </summary>
    public class SCGroupModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime STime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime ETime { get; set; }
    }

    /// <summary>
    /// 满减的返回dto
    /// </summary>
    public class SCMoneyOffModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }

    /// <summary>
    /// 勋章 返回 Dto
    /// </summary>
    public class SCMedalModel {

        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

    }

    /// <summary>
    /// 积分抵现 返回 Dto
    /// </summary>
    public class SCPointsCashModel
    {

        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

    }
}
