using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 商户基础配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopBaseConfig : Repository.IEntity.IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long GroupID { get; set; }
        public long MallID { get; set; }

        public long ShopID { get; set; }
        /// <summary>
        /// 是否开启自提备货功能
        /// </summary>
        public bool IsOpenStockUp { get; set; }

        /// <summary>
        /// 是否备货后支持用户退款
        /// </summary>
        public bool IsOpenRefund { get; set; }

        #region 开启猫管家消息推送
        /// <summary>
        ///是否开启猫管家消息推送
        /// </summary>
        public bool IsOpenMgMessage { get; set; }
        /// <summary>
        /// 通知类型
        /// </summary>
        public MgMessageType MgMessageType { get; set; }
        /// <summary>
        /// 选择账号ID 
        /// </summary>
        public IEnumerable<long> UserIds { get; set; }



        #endregion

        #region 卡券类商品解冻时效

        /// <summary>
        /// 卡券类商品解冻时效 类型
        /// </summary>
        public ThawTypeEnum ThawType { get; set; }

        /// <summary>
        /// 交易完成后多少日解冻
        /// </summary>
        public int ThawDelayDays { get; set; }

        #endregion

        #region 开票相关
        /// <summary>
        /// 自定义商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 客服电话
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 是否索要开票
        /// </summary>
        public bool SupportInvoice { get; set; }

        /// <summary>
        /// 是否支持填写增值税开票
        /// </summary>
        public bool SupportVATInvoice { get; set; }

        /// <summary>
        /// 订单确认收货或提货成功即可开票
        /// </summary>
        public bool InvoiceAfterOrder { get; set; }

        /// <summary>
        /// 是否支持卡券类商品开票
        /// </summary>
        public bool SupportCouponInvoice { get; set; }

        #endregion

        #region 仅酉无忌 

        /// <summary>
        /// 订单受理前支持自动退款 仅酉无忌 线上12317 12450  测试10365
        /// </summary>
        public bool AutoRefund { get; set; }

        #endregion

        #region 商户客服

        /// <summary>
        /// 是否开启商户客服（true：开启，false：关闭）
        /// </summary>
        public bool OpenShopService { get; set; }

        /// <summary>
        /// 商户客服电话
        /// </summary>
        public string ServiceTel { get; set; }

        /// <summary>
        /// 客服图片
        /// </summary>
        public string ServicePhoto { get; set; }

        /// <summary>
        /// 客服标题
        /// </summary>
        public string ServiceTitle { get; set; }
        #endregion

        #region 店铺打烊

        /// <summary>
        /// 是否打烊 true 是 
        /// </summary>
        public bool IsRegularOpen { get; set; }

        /// <summary>
        /// 每日营业类型 1 每日营业时段  2 暂不营业
        /// </summary>
        public RegularTypeEnum RegularType { get; set; }

        /// <summary>
        /// 每日开始时段
        /// </summary>
        public TimeSpan? RegularBegin { get; set; }

        /// <summary>
        /// 每日结束时段
        /// </summary>
        public TimeSpan? RegularEnd { get; set; }

        #endregion

        #region 餐饮相关

        /// <summary>
        /// 是否 展示餐饮商品列表
        /// </summary>
        public bool ShowTakeOutProduct { get; set; }

        /// <summary>
        /// 起送费
        /// </summary>
        public decimal StartAmount { get; set; }

        /// <summary>
        /// 每日外送开始时段
        /// </summary>
        public TimeSpan? TakeOutBegin { get; set; }

        /// <summary>
        /// 每日外送结束时段
        /// </summary>
        public TimeSpan? TakeOutEnd { get; set; }

        /// <summary>
        /// 外送时效说明
        /// </summary>
        public string TakeOutDesc { get; set; }

        /// <summary>
        /// 配送范围
        /// </summary>
        public string DeliveryArea { get; set; }




        /// <summary>
        /// 餐饮商户
        /// </summary>
        public List<ShopPickUpConfig> ShopPickUpConfigs { get; set; }   

        #endregion

        #region others
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        public DateTime UpdateTime { get; set; }

        public long UpdatorID { get; set; }

        public string Updator { get; set; }
        #endregion
        public ShopBaseConfig()
        {
            this.IsOpenStockUp = false;
            this.CreateTime = DateTime.Now;
            this.UpdateTime = DateTime.Now;
            ShopPickUpConfigs=new List<ShopPickUpConfig>();

        }
    }

    /// <summary>
    ///餐饮商户 配送方式
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopPickUpConfig {
        public ShopPickUpConfig()
        {
            PickUpConfigIDList = new List<long>();
        }


        /// <summary>
        /// 关联商户自提点配置表ID 
        /// </summary>
        public List<long> PickUpConfigIDList { get; set; }

        /// <summary>
        /// 天数或者小时 
        /// </summary>
        public int Time { get; set; }

        /// <summary>
        /// 逾期时间类型 (小时或天) 仅 4、5、6、7、8
        /// </summary>
        public PickUpTimeType TimeType { get; set; }


        /// <summary>
        /// 逾期处理类型 (自动退款或完成交易)
        /// </summary>
        public PickUpOverDueType OverDueType { get; set; }



    }
}
