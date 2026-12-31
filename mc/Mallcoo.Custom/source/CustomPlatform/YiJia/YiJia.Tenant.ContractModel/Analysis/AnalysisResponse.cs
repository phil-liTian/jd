using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.Analysis
{
    public class PDAnalysisResponse : BaseResponseModel
    {
        public PDAnalysisResponse() : base()
        {
            Data = new List<BaseTableResponse>
            {
                new PDAnalysisShopInfoResponse(){ },
                new PDAnalysisDetailResponse(){ },
                new PDAnalysisDetailResponse(){ },
                new PDAnalysisDetailResponse3(){ },
            };
        }
    }
    public class AnalysisTableResponse : BaseTableResponse<ShopInfoListItemModel>
    {

    }

    public class PDAnalysisShopInfoResponse : BaseTableResponse<ShopInfoListItemModel>
    { }
    public class ShopInfoListItemModel
    {
        public long ShopID { get; set; }
        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 开业时间
        /// </summary>
        public string OpenDate { get; set; }
        /// <summary>
        /// 店铺建筑面积
        /// </summary>
        public string AtructureArea { get; set; }
        /// <summary>
        /// 一级业态
        /// </summary>
        public string Commercial_1 { get; set; }
        /// <summary>
        /// 二级业态
        /// </summary>
        public string Commercial_2 { get; set; }
        /// <summary>
        /// 三级业态
        /// </summary>
        public string Commercial_3 { get; set; }
        /// <summary>
        /// 过去12个月平均营业额
        /// </summary>
        public double AvgAmount { get; set; }
        /// <summary>
        /// 过去12个月的平均坪效
        /// </summary>
        public double Custommeasure { get; set; }
        /// <summary>
        /// 过去12个月所属三级业态的月均坪效
        /// </summary>
        public double Commercial_3_Custommeasure { get; set; }
    }

    public class PDAnalysisDetailResponse : BaseTableResponse<PDAnalysisDetailListItemModel>
    { }
    public class PDAnalysisDetailListItemModel
    {
        public long ShopID { get; set; }
        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 数据类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 各月份数据
        /// </summary>
        public List<KeyValuePair<string, double>> MonthData { get; set; }
    }

    public class PDAnalysisDetailResponse2 : BaseTableResponse<PDAnalysisDetailListItemModel2>
    { }
    public class PDAnalysisDetailListItemModel2
    {
        public long ShopID { get; set; }
        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 各月份数据
        /// </summary>
        public List<PDAnalysisDetailListItemModelMonthDataModel> MonthData { get; set; }
    }

    public class PDAnalysisDetailListItemModelMonthDataModel
    {
        public string Month { get; set; }
        public double Amount { get; set; }
        public double Custommeasure { get; set; }
        public double Commercial_3_Custommeasure { get; set; }
    }

    public class PDAnalysisDetailResponse3 : BaseTableResponse<PDAnalysisDetailListItemModel3>
    { }
    public class PDAnalysisDetailListItemModel3
    {
        public long ShopID { get; set; }
        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 开业时间
        /// </summary>
        public string OpenTime { get; set; }
        /// <summary>
        /// 结业时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 建筑面积
        /// </summary>
        public string StructureArea { get; set; }
        /// <summary>
        /// 营业额12月平均
        /// </summary>
        public double AmountAvg12 { get; set; }
        /// <summary>
        /// 营业额13-24月平均
        /// </summary>
        public double AmountAvg24 { get; set; }
        /// <summary>
        /// 月均坪效 12月
        /// </summary>
        public double Custommeasure12 { get; set; }
        /// <summary>
        /// 月均坪效与所属三级业态对比 12月
        /// </summary>
        public double Commercial_3_Custommeasure12_Rait { get; set; }
        /// <summary>
        /// 所属三级业态月均坪效 13-24月
        /// </summary>
        public double Commercial_3_Custommeasure24 { get; set; }

    }
}
