using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 商户展示配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopShowConfig : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户合同编号
        /// </summary>
        public string ContractNo { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户别名
        /// </summary>
        public string ShopAlias { get; set; }

        /// <summary>
        /// 商户名搜索专用（转小写）
        /// </summary>
        public string SearchShopName { get; set; }

        /// <summary>
        /// 商户别名搜索专用（转小写）
        /// </summary>
        public string SearchShopAlias { get; set; }

        /// <summary>
        /// 商户Code
        /// </summary>
        public string ShopCode { get; set; }


        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }

        /// <summary>
        /// 摘要:所在楼层 取第一个
        /// </summary>        
        public string FloorName { get; set; }

        /// <summary>
        /// 商户所在楼层
        /// </summary>
        public List<string> Floors { get; set; }
        /// <summary>
        /// 商户所在楼层
        /// </summary>
        public List<Floor> FloorList { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public long BlockID { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>      
        public string BlockName { get; set; }

        /// <summary>
        /// 摘要:铺位号 取第一个
        /// </summary>        
        public string DoorNo { get; set; }


        /// <summary>
        /// 业态ID 一级
        /// </summary>        
        public int CommercialTypeId { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>        
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 业态ID 二级
        /// </summary>        
        public int SubCommercialTypeId { get; set; }

        /// <summary>
        /// 商户二级业态
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 拼音首字母
        /// </summary>
        public string Initial { get; set; }

        /// <summary>
        /// 商户地址
        /// </summary>
        public string ShopAddr { get; set; }

        /// <summary>
        /// C端商户列表中是否启用该商户（True：启用，False：禁用）
        /// </summary>
        public bool IsShowOnShopList { get; set; }

        /// <summary>
        /// C端商户列表中显示该商户的排序号
        /// </summary>
        public int ShowOnShopListSortNum { get; set; }

        /// <summary>
        /// 是否消费积分
        /// </summary>
        public bool IsConsume { get; set; }

        /// <summary>
        /// 商场审核退款
        /// </summary>
        public bool CanApproveReturn { get; set; }

        /// <summary>
        /// 是否为商场自营商户，只有开启了商场自营商户，才能售卖猫酷券等虚拟商品
        /// </summary>
        public bool IsMallShop { get; set; }


        /// <summary>
        /// 商场抽佣比例
        /// </summary>
        public double MallBrokerageScale { get; set; }

        /// <summary>
        /// 第三方来源，用来标记第三方渠道
        /// </summary>
        public ProductSource3TP Source3TP { get; set; }


        /// <summary>
        /// 是否需要商品审核上下架
        /// </summary>
        public bool IsProductChangeOnSale { get; set; }

        /// <summary>
        /// 是否开启企微客服
        /// </summary>
        public bool OpenQwKf { get; set; }

        /// <summary>
        /// 企微客服 userID
        /// </summary>
        public string QwKfID { get; set; }

        #region 微信物流助手

        /// <summary>
        /// 是否开启微信物流助手
        /// </summary>
        public bool OpenWxExpress { get; set; }

        /// <summary>
        /// 微信物流助手类型 1 商场签约  2 商户签约
        /// </summary>
        public int WxExpressType { get; set; }

        /// <summary>
        /// 微信物流对应的物流公司编码
        /// </summary>
        public List<string> DeliveryIdList { get; set; }

        #endregion

        #region other
        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatorTime { get; set; }

        /// <summary>
        /// 修改者
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long UpdaterID { get; set; }


        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdaterTime { get; set; }

        /// <summary>
        /// 自动更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AutoUpdateTime { get; set; }
        #endregion


        /// <summary>
        ///  商户 30天销量(暂仅餐饮商户)
        /// </summary>
        public long SaleCount { get; set; }

        /// <summary>
        /// 是否 展示餐饮商品列表
        /// </summary>
        public bool ShowTakeOutProduct { get; set; }


        #region 服务区信息
        /// <summary>
        /// 服务区ID
        /// </summary>
        public int? ServiceId { get; set; }

        /// <summary>
        /// 服务区编码
        /// </summary>
        public string ServiceAreaCode { get; set; }

        /// <summary>
        /// 服务区名称
        /// </summary>
        public string ServiceAreaName { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShopShowConfig()
        {
            this.IsShowOnShopList = true;
            this.IsConsume = false;
            this.IsMallShop = false;
            this.CreatorTime = DateTime.Now;
            this.FloorList = new List<Floor>();
        }
    }

    /// <summary>
    /// 楼层信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Floor
    {

        /// <summary>
        /// 楼层系统id
        /// </summary>        
        public int FloorID { get; set; }

        /// <summary>
        /// 所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 户号
        /// </summary>
        public string DoorNo { get; set; }
    }
}
