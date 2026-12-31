using Mc.Custom.Enum;
using Mc.Custom.Enum.LD;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.LD
{
    /// <summary>
    /// 商户同步日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CrmDataSyncLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 本地化crm mallid
        /// </summary>
        public long PrivateMid { get; set; }

        /// <summary>
        /// 猫酷商户ID
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// CrmShopCode
        /// </summary>
        public string CrmShopCode { get; set; }

        /// <summary>
        /// 同步去向
        /// </summary>
        public SyncDest SyncDest { get; set; } = SyncDest.OnlineCRM;

        /// <summary>
        /// 同步去向
        /// </summary>
        public SyncType SyncType { get; set; } = SyncType.Shop;

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 同步成功/失败
        /// </summary>
        public bool SyncResult { get; set; }


        /// <summary>
        /// 同步状态
        /// </summary>
        public SyncStatus SyncStatus { get; set; } = SyncStatus.Fail;

        /// <summary>
        /// 同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }

        /// <summary>
        /// crm商户信息
        /// </summary>
        public CrmShopModel CrmShop { get; set; }

        /// <summary>
        /// 销售数据
        /// </summary>
        public SaleDataModel SaleData { get; set; }

        /// <summary>
        /// 同步失败原因
        /// </summary>
        public string ErrLog { get; set; }

        /// <summary>
        /// 是否有楼层
        /// </summary>
        public bool IsHaveFloor { get; set; } = true;

        /// <summary>
        /// 是否有业态
        /// </summary>
        public bool IsHaveCommercialType { get; set; } = true;


        /// <summary>
        /// 默认绿地
        /// </summary>
        public MallScopeName MallScope { get; set; } = MallScopeName.LD;
    }

    public class CrmShopModel
    {
        public string mallId { get; set; }

        /// <summary>
        /// 街区编号
        /// </summary>
        public string mallCode { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string storeCode { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public string storeid{ get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string address { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string telephone { get; set; }

        /// <summary>
        /// 是否生效
        /// </summary>
        public string active { get; set; }
        /// <summary>
        /// 面积
        /// </summary>
        public string storeArea { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public string floor { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public List<Floor> Floors { get; set; }

        /// <summary>
        /// 品牌编码
        /// </summary>
        public string brand { get; set; }

        /// <summary>
        /// 一级业态编码
        /// </summary>
        public string operationType1 { get; set; }

        /// <summary>
        /// 二级业态编码
        /// </summary>
        public string operationType2 { get; set; }

        /// <summary>
        /// 是否有楼层
        /// </summary>
        public bool IsHaveFloor { get; set; } = true;

        /// <summary>
        /// 是否有业态
        /// </summary>
        public bool IsHaveCommercialType { get; set; } = true;

        #region 定制
        /// <summary>
        /// 历史合同号
        /// </summary>
        public string OldStoreCode { get; set; }
        #endregion

        /// <summary>
        /// 铺位号
        /// </summary>
        public string locCodeList { get; set; }

        /// <summary>
        /// 中洲湾定制
        /// </summary>
        public string propertyNature { get; set; }

        /// <summary>
        /// 商户所属位置空间
        /// </summary>
        public List<ShopSpaceConract> shopSpaces { get; set; }

        /// <summary>
        /// 使用mp二级业态关联crm业态
        /// </summary>
        public bool useMpSecondCommercialType { get; set; } = false;
    }

    public class ShopSpaceConract
    {
        /// <summary>
        /// 所属楼栋
        /// </summary>
        public string projectName { get; set; }

        /// <summary>
        /// 所属单元
        /// </summary>
        public string buildName { get; set; }

        /// <summary>
        /// 楼层编号
        /// </summary>
        public string floorCode { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        public string floorName { get; set; }

        /// <summary>
        /// 单元名称
        /// </summary>
        public string unitName { get; set; }
    }

    public class Floor
    {
        public string FloorCode { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 单元
        /// </summary>
        public string DoorNo { get; set; }
    }
    public class SaleDataModel
    {
        public long ID { get; set; }
        //
        // 摘要:
        //     （收入）上报总金额
        public double IncomeAmount { get; set; }
        //
        // 摘要:
        //     （收入）上报总笔数
        public int IncomeCount { get; set; }
        //
        // 摘要:
        //     （收入）上报日期,唯一索引控制
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime IncomeDate { get; set; }
        //
        // 摘要:
        //     商场id
        public long MallID { get; set; }

            //
            // 摘要:
            //     第三方mallid
        public string CrmMallID { get; set; }
        //
        // 摘要:
        //     商场名称
        public string MallName { get; set; }
       
        //
        // 摘要:
        //     驳回原因
        public string Reason { get; set; }
        //
        // 摘要:
        //     商家ID
        public long ShopID { get; set; }
        //
        // 摘要:
        //     商家名称
        public string ShopName { get; set; }

        /// <summary>
        /// 1正常 其他撤销
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 货号
        /// </summary>
        public string ExtNo { get; set; }
    }
}
