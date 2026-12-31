using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量定制单导入明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BatchCustomImportDetail : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动Id 
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户编码
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 批量定制单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 批量定制单NO
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 批量定制单明细ID
        /// </summary>
        public long BCOrderDetailID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// skuid
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        public string WineBody { get; set; }

        /// <summary>
        /// 酒体配置ID
        /// </summary>
        public long WineBodyID { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string Relish { get; set; }

        /// <summary>
        /// 风味配置ID
        /// </summary>
        public long RelishID { get; set; }

        /// <summary>
        /// sku 名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 定制数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 定制酒标ID
        /// </summary>
        public long WineLabelID { get; set; }

        /// <summary>
        /// 酒标背景ID
        /// </summary>
        public long WineLabelBackID { get; set; }

        /// <summary>
        /// 酒标寄语ID
        /// </summary>
        public long WineWishID { get; set; }

        /// <summary>
        /// 私定人名称
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 私定人名称 字体
        /// </summary>
        public string WTFont { get; set; }


        /// <summary>
        /// 寄语内容
        /// </summary>
        public string WishContent { get; set; }

        /// <summary>
        /// 寄语字体
        /// </summary>
        public string WCFont { get; set; }

        /// <summary>
        /// 寄语字体大小
        /// </summary>
        public string WCFontSize { get; set; }

        /// <summary>
        /// 寄语内容水平位置
        /// </summary>
        public string WCTextAlign { get; set; }

        /// <summary>
        /// 寄语内容垂直位置
        /// </summary>
        public string WCVerticalAlign { get; set; }

        /// <summary>
        /// 私定人名称合成图
        /// </summary>
        public string WishTitleImg { get; set; }

        /// <summary>
        /// 寄语内容合成图
        /// </summary>
        public string WishContentImg { get; set; }

        /// <summary>
        /// 酒体说明
        /// </summary>
        public string Year { get; set; }

        /// <summary>
        /// 导入批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 生成定制单批次号
        /// </summary>
        public string CreateBatchNo { get; set; }

        #region 收货地址
        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        #endregion


        /// <summary>
        /// 记录唯一码
        /// </summary>
        public string UniqueCode { get; set; }

        /// <summary>
        /// 导入状态
        /// </summary>
        public BCImportStatus ImportStatus { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }


        /// <summary>
        /// 构造
        /// </summary>
        public BatchCustomImportDetail()
        {
            WTFont = "正楷体";
            WCFont = "思源黑体";
            WCFontSize = "22";
            ImportStatus = BCImportStatus.UnPreImg;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            UniqueCode = Guid.NewGuid().ToString("n");
        }
    }
}
