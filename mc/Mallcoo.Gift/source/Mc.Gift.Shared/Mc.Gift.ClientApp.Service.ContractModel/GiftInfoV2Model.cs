using Mc.Gift.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{

    public class GiftListRequest : RequestModel
    {
        public long? GiftID { get; set; }

        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 礼品名称（模糊查询）
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 礼品分类（多个分类）
        /// </summary>
        public List<long> CategoryIDs { get; set; }
        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; } = 1;
       /// <summary>
       /// 一页显示的数量
       /// </summary>
        public int PageSize { get; set; } = 10;
    }

    public class GiftListResponse : ResponseModel<List<GiftModel>>
    {
        /// <summary>
        /// 总数量
        /// </summary>
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class GiftAndCouponModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 礼品分类id
        /// </summary>
        public long GiftCategoryID { get; set; }

        /// <summary>
        /// 礼品分类名称
        /// </summary>
        public string GiftCategoryName { get; set; }
        /// <summary>
        /// 当前 库存数量
        /// </summary>
        public int StockCount { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 礼品券名称
        /// </summary>
        public List<string> CouponNames { get; set; }

        /// <summary>
        /// 礼品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 缩略图
        /// </summary>
        public string Thumbnail { get; set; }
    }

    /// <summary>
    /// 礼品列表(包含券)
    /// </summary>
    public class GiftAndCouponListResponse : ResponseModel<List<GiftAndCouponModel>>
    {
    }

    public class GiftModel
    {

        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 礼品编号
        /// </summary>
        public string ItemNo { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 礼品分类id
        /// </summary>
        public long GiftCategoryID { get; set; }

        /// <summary>
        /// 礼品分类名称
        /// </summary>
        public string GiftCategoryName { get; set; }
        /// <summary>
        /// 当前 库存数量
        /// </summary>
        public int StockCount { get; set; }

        /// <summary>
        /// 库存来源
        /// </summary>
        public GiftType GiftType { get; set; }
        /// <summary>
        /// 库存来源名称
        /// </summary>
        public string GiftTypeName { get { return EnumDataDict.GiftTypeDict[GiftType]; } }
        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType PayType { get; set; }
        /// <summary>
        /// 支付方式名称
        /// </summary>
        public string PayTypeName { get { return EnumDataDict.GiftPayTypeDict[PayType]; } }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 物流方式
        /// </summary>
        public ExpressType ExpressType { get; set; }

        /// <summary>
        /// 物流方式名称
        /// </summary>
        public string ExpressTypeName { get { return EnumDataDict.GiftExpressTypeDict[ExpressType]; } }

        /// <summary>
        ///状态
        /// </summary>
        public GiftStatus Status { get; set; }

        /// <summary>
        /// 状态名称
        /// </summary>
        public string StatusName { get { return EnumDataDict.GiftStatusDict[Status]; } }
    }

    public class GiftDetailResponse : ResponseModel<GiftModel>
    {

    }

    public class GiftDetailRequest : RequestModel
    {
        public long GiftID { get; set; }

        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
    }
}
