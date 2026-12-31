using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend
{
    public class GetComputerExpectAmountRequest : BaseRequest
    {
        public string pin { get; set; }

        public QlO2OComputeRequest qlO2OComputeRequest { get; set; }
        
        /// <summary>
        /// 入参检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            return true;
        }


        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }
    }

    public class QlO2OComputeRequest
    {
        /// <summary>
        /// 系统来源,传值“QLXT”，青龙系统
        /// </summary>
        public string systemSource { get; set; }

        /// <summary>
        /// 单据类型,传值“QLYD”，青龙运单
        /// </summary>
        public string orderType { get; set; }

        /// <summary>
        /// 商家名称---青龙业主号
        /// </summary>
        public string sourceVendorName { get; set; }

        /// <summary>
        /// 交易类型编码,应收：传值“O2OYD”（O2O运单）
        /// </summary>
        public string transactionType { get; set; }

        /// <summary>
        /// 商家编号---青龙业主号
        /// </summary>
        public string sellerNo { get; set; }

        /// <summary>
        /// 计费日期,(“yyyy-MM-dd HH:mm:ss”) 
        /// 默认系统调用时间
        /// </summary>
        public string expDate { get; set; }

        /// <summary>
        /// 重量（KG）商家下单时的重量
        /// </summary>
        public decimal Weight { get; set; }

        /// <summary>
        /// 始发省名称
        /// </summary>
        public string startProvinceName { get; set; }

        /// <summary>
        /// 始发城市名称
        /// </summary>
        public string startCityName { get; set; }

        /// <summary>
        /// 始发详细地址
        /// </summary>
        public string startAddress { get; set; }

        /// <summary>
        /// 目的地省名称
        /// </summary>
        public string destProvinceName { get; set; }

        /// <summary>
        /// 目的地市名称
        /// </summary>
        public string destCityName { get; set; }

        /// <summary>
        /// 目的地详细地址
        /// </summary>
        public string destAddress { get; set; }

        /// <summary>
        /// 是否保价
        /// </summary>
        public int isSupport { get; set; }

        /// <summary>
        /// 下单时效性
        /// 1 1小时达 
        ///2 2小时达  
        ///3 3小时达  
        ///4 4小时达  
        ///5 5小时达  
        ///6 半日达  
        ///12 当日达  
        ///20045 45分钟 2开头分钟，45分钟
        public int agingType { get; set; }

    }

    public class GetComputerExpectAmountResponse
    {
        /// <summary>
        /// 总金额（各费用明细中金额相加的值）
        /// </summary>
        public double totalAmount { get; set; }

        /// <summary>
        /// 费用明细
        /// </summary>
        public List<ComputeFeeInfo> feeInfos { get; set; }

        /// <summary>
        /// 事业部编码
        /// </summary>
        public string buNo { get; set; }

        /// <summary>
        /// 订单编码
        /// </summary>
        public string business_no { get; set; }

        /// <summary>
        /// 计费日期
        /// </summary>
        public string exp_date { get; set; }

        public GetComputerExpectAmountResponse()
        {
            feeInfos = new List<ComputeFeeInfo>();
        }
    }

    public class ComputeFeeInfo
    {
        /// <summary>
        /// 金额
        /// </summary>
        public double amount { get; set; }

        /// <summary>
        /// 费用项编码
        /// </summary>
        public string costNo { get; set; }

        /// <summary>
        /// 费用项名称
        /// </summary>
        public string costName { get; set; }

        /// <summary>
        /// 高峰期
        /// </summary>
        public int peakPeriod { get; set; }

        /// <summary>
        /// 特殊天气
        /// </summary>
        public int specialWeather { get; set; }

        /// <summary>
        /// 距离
        /// </summary>
        public decimal distance { get; set; }
        
        /// <summary>
        /// 重量
        /// </summary>
        public decimal weight { get; set; }

        /// <summary>
        /// 该费用类型的计算明细
        /// </summary>
        public List<ComputeFeeDetail> feeDetails { get; set; }

        public ComputeFeeInfo()
        {
            feeDetails = new List<ComputeFeeDetail>();
        }

    }

    public class ComputeFeeDetail
    {
        /// <summary>
        /// Sku编码
        /// </summary>
        public string wrapperCode { get; set; }

        /// <summary>
        /// 金额明细
        /// </summary>
        public double detailAmount { get; set; }
    }
}
