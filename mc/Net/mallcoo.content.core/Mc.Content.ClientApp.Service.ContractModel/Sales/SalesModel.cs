using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{

    public class GetSalesCashTypeRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
    }
    public class SalesCashTypeModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否可用
        /// </summary>
        public bool IsAvailable { get; set; } = true;

        public bool IsRequire { get; set; }

    }

    public class GetSalesDataRequest : CommonExtra
    {
        /// <summary>
        /// 上报日期
        /// </summary>
        public DateTime IncomeDate { get; set; }
    }

    public class GetSalesDataModel
    {
        public long ID { get; set; }

        /// <summary>
        /// （收入）上报总金额
        /// </summary>
        public string IncomeAmount { get; set; }
        /// <summary>
        /// （收入）上报总笔数
        /// </summary>
        public int IncomeCount { get; set; }

        /// <summary>
        /// 收银类型id  
        /// </summary>
        public long CashTypeID { get; set; }

        /// <summary>
        /// 收银类型
        /// </summary>
        public string CashType { get; set; }
        /// <summary>
        /// 单据
        /// </summary>
        public List<string> Photos { get; set; }


        public int ApproveStatus { get; set; }

        public string ApproveStatusStr { get; set; }

        public string Reason { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 营业开始时间
        /// </summary>
        public TimeSpan? BusinessStartTime { get; set; }

        /// <summary>
        /// 营业结束时间
        /// </summary>
        public TimeSpan? BusinessEndTime { get; set; }
    }

    public class AddSalesDataRequest: RequestModel
    {
        /// <summary>
        /// 数据
        /// </summary>
        public List<SalesDataModel> List { get; set; }
    }

    public class SalesDataModel : CommonExtra
    {
        public long ID { get; set; }
        /// <summary>
        /// 上报日期
        /// </summary>
        public DateTime IncomeDate { get; set; }
        /// <summary>
        /// （收入）上报总金额
        /// </summary>
        public double IncomeAmount { get; set; }
        /// <summary>
        /// （收入）上报总笔数
        /// </summary>
        public int IncomeCount { get; set; }
        /// <summary>
        /// 收银类型ID
        /// </summary>
        public long CashTypeID { get; set; }
        /// <summary>
        /// 收银类型
        /// </summary>
        public string CashType { get; set; }
        /// <summary>
        /// 单据
        /// </summary>
        public List<string> Photos { get; set; }

        /// <summary>
        /// 营业开始时间
        /// </summary>
        public TimeSpan? BusinessStartTime { get; set; }

        /// <summary>
        /// 营业结束时间
        /// </summary>
        public TimeSpan? BusinessEndTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    public class CommonExtra : RequestModel
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 创建人ID（上传者）
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }
    }

    public class GetReportedStatusRequest : CommonExtra
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartDate { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndDate { get; set; }
    }

    public class ReportedStatusModel
    {
        public Dictionary<string, int[]> Status { get; set; }
    }




    public class GetSalesDetails:RequestModel
    {
        public long MallId { get; set; }
        public long ShopId { get; set; }
        public int Status { get; set; }
        public DateTime IncomeDate { get; set; }
    }

    public class SalesDetails
    {
        public int ApproveStatus { get; set; }
        public string ApproveStatusStr { get; set; }

        public DateTime IncomeDate { get; set; }

        public long ShopID { get; set; }

        public string ShopName { get; set; }

        /// <summary>
        /// 单据
        /// </summary>
        public List<string> Photos { get; set; }

        /// <summary>
        /// 备注说明
        /// </summary>
        public string Remark { get; set; }

        public List<SalesDataDetailsModel> DetailsModel { get; set; }

    }

    public class SalesDataDetailsModel
    {
        public long CashTypeID { get; set; }
        public string CashType { get; set; }

        /// <summary>
        /// （收入）上报总金额
        /// </summary>
        public double IncomeAmount { get; set; }

        /// <summary>
        /// （收入）上报总笔数
        /// </summary>
        public int IncomeCount { get; set; }

    }


    public class GetSalesDataWhere: RequestModel
    {
        public long MallId { get; set; }

        public DateTime IncomeDate { get; set; }

        public long ShopId { get; set; }


    }



    public class SalesReviewedReq : RequestModel
    {


        public long ApproverID { get; set; }
        public string Approver { get; set; }
        public string Reason { get; set; }
        public long ShopId { get; set; }
        public long MallId { get; set; }
        public DateTime Time { get; set; }
        public int State { get; set; }

    }

    public class SalesDataMonth
    {
        /// <summary>
        /// 本天金额统计
        /// </summary>
        public SalesDetails DayAmount { get; set; }

        /// <summary>
        /// 本周金额统计
        /// </summary>
        public string WeekAmount { get; set; }
        /// <summary>
        /// 本月金额统计
        /// </summary>
        public string MonthAmount { get; set; }
        /// <summary>
        /// 未上报的时间
        /// </summary>
        public List<string> NoLoadTime { get; set; }
    }


    public class ShopInfo
    {
        public long ID { get; set; }

        /// <summary>
        /// 所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户别名
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        ///地址
        /// </summary>
        public string Address { get; set; }


        /// <summary>
        /// 商户类型
        /// </summary>
        public int ShopType { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public int Status { get; set; }

    }

    public class MallSalesConfig
    {

        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 销售数据-上报数据是否需要审核
        /// </summary>
        public bool IsSaleDataNeedApprove { get; set; }

        /// <summary>
        /// 销售数据-是否必须上传单据图片
        /// </summary>
        public bool IsSaleDataNeedPhoto { get; set; }

        /// <summary>
        /// 销售数据-是否上报营业时间
        /// </summary>
        public bool IsBusinessHours { get; set; }

    }

    public class GetSearchData : RequestModel
    {
        public int? Status { get; set; }

        public DateTime ThisTime { get; set; }

        public string    ShopName { get; set; }

        public long ShopGroupID { get; set; }
        

        public long MallId { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }
    }


    public class SearchDataPageRes
    {
        /// <summary>
        /// 已上报总数
        /// </summary>
        public int Count { get; set; }
        public List<SearchDataRes> Data { get; set; }

    }

    public class SearchDataRes
    {
        public long ShopId { get; set; }
        public string ShopName { get; set; }
        public DateTime IncomeDate { get; set; }
        public int Status { get; set; }
        public string StatusStr { get; set; }

    }


    public class GetDaySalesData: RequestModel
    {

        public DateTime Time { get; set; }


        public long MallId { get; set; }
    }

    /// <summary>
    /// 查询页面通过商户组别ID获取未上报商户入参
    /// </summary>
    public class UnFinishedShopByShopGroup : RequestModel
    {
        /// <summary>
        /// 商户组别ID
        /// </summary>
        public long ShopGroupID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }


    public class GetDaySalesDataRes
    {
        public string DateYH { get; set; }
        public int Day { get; set; }

        public int Count { get; set; }

        public int UploadStart { get; set; }

    }


    public class MallIDReq: RequestModel
    {
        public long MallID { get; set; }
    }

    public class UnFinishedShop
    {
        public long ShopId { get; set; }

        public string  ShopName { get; set; }


    }

    /// <summary>
    /// 未上报商户组别
    /// </summary>
    public class UnFinishedShopGroup
    {
        /// <summary>
        /// 组别名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户名单列表
        /// </summary>
        public List<string> ShopNameLists { get; set; }


    }
    /// <summary>
    /// 商户组别
    /// </summary>
    public class SalesShopGroupResponse
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 组别名称
        /// </summary>
        public string Name { get; set; }
    }


}
