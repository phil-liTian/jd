using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    ///  停车费减免,列表
    /// </summary>
    public class GetChangeListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int pageIndex { get; set; } = 1;

        /// <summary>
        /// 
        /// </summary>
        public int pageSize { get; set; } = 10;
        public string GetSearchKey()
        {
            return $"{MallID}_{ShopID}";
        }
    }

    public class SPListModel
    {
        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 变动额度
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 余额
        /// </summary>
        public int LeftAmount { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }
    }

    public class GetChangeListResponse : ResponseModel<List<SPListModel>>
    {

    }

    public class GetOrderListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int pageIndex { get; set; } = 1;

        /// <summary>
        /// 
        /// </summary>
        public int pageSize { get; set; } = 10;

        /// <summary>
        /// 日期
        /// </summary>
        public string Date { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ShopID}";
        }
    }

    public class SPStaticListModel
    {
        /// <summary>
        /// 时间
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public int TotalAmount { get; set; }

        /// <summary>
        /// 笔数
        /// </summary>
        public int Count { get; set; }

    }

    public class SPStaticDetailListModel
    {
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 输入车牌类型
        /// </summary>
        public int CarInputType { get; set; }

        /// <summary>
        /// 减免方式（是否结清）
        /// </summary>
        public bool IsAll { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 发放账号名称
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 车费
        /// </summary>
        public double CarAmount { get; set; }

        /// <summary>
        /// 减免金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string State { get; set; }
    }

    public class GetGroupOrderListResponse : ResponseModel<List<SPStaticListModel>>
    {

    }

    public class GetOrderListByDayResponse : ResponseModel<List<SPStaticDetailListModel>>
    {

    }

    public class CommitShopReductionRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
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
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 账号ID
        /// </summary>
        public long AccountID { get; set; }

        /// <summary>
        /// 账号名称
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        ///  减免费用
        /// </summary>
        public int OrderPrice { get; set; }

        /// <summary>
        /// 是否结清
        /// </summary>
        public bool IsAll { get; set; } 

        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 输入车牌类型
        /// </summary>
        public int CarInputType { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ShopID}_{PlateNo}";
        }
    }

    public class CommitShopReductionModel
    {
        public long OrderID { get; set; }

        public string PayOrderId { get; set; }
    }

    public class CommitShopReductionResponse : ResponseModel<CommitShopReductionModel>
    {

    }
}
