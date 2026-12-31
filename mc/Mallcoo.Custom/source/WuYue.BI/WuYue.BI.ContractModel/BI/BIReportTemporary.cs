using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIReportTemporaryRequest : BIRequest
    {
        public BIReportTemporaryRequest()
        {
            APIKey = "ReportTemporary";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "park_name",
            //    Type = "string"
            //});
        }
    }

    public class BIReportTemporary2Request : BIRequest
    {
        public BIReportTemporary2Request()
        {
            APIKey = "ReportTemporary2";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "park_name",
            //    Type = "string"
            //});
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "payment_type",
                Type = "string"
            });
        }
    }

    public class BIReportTemporary3Request : BIRequest
    {
        public BIReportTemporary3Request()
        {
            APIKey = "ReportTemporary3";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "import_source",
                Type = "string"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "payment_method",
                Type = "string"
            });
        }
    }

    public class BIReportTemporary4Request : BIRequest
    {
        public BIReportTemporary4Request()
        {
            APIKey = "ReportTemporary4";
            //Action = "query/GetBookmarkEventResult";
            //FilterConditions[0].Conditions.Add(new BIConditionModel()
            //{
            //    Code = "discount_name",
            //    Operator = "equals",
            //    Values = new List<string>() { "商场积分(新城)" },
            //});
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "remark",
                Type = "string"
            });
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "payment_type",
            //    Type = "string"
            //});
        }
    }

    public class BIReportStableRequest : BIRequest
    {
        public BIReportStableRequest()
        {
            APIKey = "ReportStable";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "park_name",
            //    Type = "string"
            //});
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "payment_method",
                Type = "string"
            });
        }
    }


    public class BIReportTemporaryResponse : BIResponse<BIReportTemporaryModel> { }

    public class BIReportTemporaryModel : BITableModel
    {
        /// <summary>
        /// 订单总价总和
        /// </summary>
        public string order_total_price_sum_18001 { get; set; }
        /// <summary>
        /// 实收金额总和
        /// </summary>
        public string payment_amount_sum_18001 { get; set; }
        public string coupon_amount_sum_18001 { get; set; }
        public string bonus_amount_sum_18001 { get; set; }
        public string member_amount_sum_18001 { get; set; }
        public string mall_amount_sum_18001 { get; set; }
        /// <summary>
        /// 总计优惠总和
        /// </summary>
        public string total_free_amount_sum_18001 { get; set; }
        public long mallid_dim { get; set; }
        public string park_name_dim { get; set; }
    }

    public class BIReportTemporary2Response : BIResponse<BIReportTemporary2Model> { }

    public class BIReportTemporary2Model : BITableModel
    {
        public double payment_amount_sum_18001 { get; set; }
        public long mallid_dim { get; set; }
        public string park_name_dim { get; set; }
        /// <summary>
        /// 支付大类
        /// </summary>
        public string payment_type_dim { get; set; }
    }

    public class BIReportTemporary3Response : BIResponse<BIReportTemporary3Model> { }

    public class BIReportTemporary3Model : BITableModel
    {
        /// <summary>
        /// 收入
        /// </summary>
        public double payment_amount_sum_18001 { get; set; }
        public long mallid_dim { get; set; }
        //public string park_name_dim { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string payment_method_dim { get; set; }
        /// <summary>
        /// 订单数
        /// </summary>
        public int order_id_distinct_18001 { get; set; }
        /// <summary>
        /// 导入来源
        /// </summary>
        public string import_source_dim { get; set; }
        /// <summary>
        /// 异常金额
        /// </summary>
        public double exception_amount_sum_18001 { get; set; }
    }

    public class BIReportTemporary4Response : BIResponse<BIReportTemporary4Model>
    {

    }
    public class BIReportTemporary4Model : BITableModel
    {
        /// <summary>
        /// 停车优惠明细的总计优惠的总和-金额
        /// </summary>
        public double total_free_amount { get; set; }
        /// <summary>
        /// 停车优惠明细的总次数
        /// </summary>
        public long totalcount { get; set; }
        ///// <summary>
        ///// 停车优惠明细的总人数
        ///// </summary>
        //public long distinct_totalcount_18009 { get; set; }
        /// <summary>
        /// 使用积分 - 备注
        /// </summary>
        public string remark_dim { get; set; }
        public double Bonus { get { if (!string.IsNullOrWhiteSpace(remark_dim)) { return Convert.ToDouble(remark_dim); } return 0; } }
        public long mallid_dim { get; set; }
    }


    public class BIReportStableResponse : BIResponse<BIReportStableModel> { }

    public class BIReportStableModel : BITableModel
    {
        public string order_total_price_sum_18006 { get; set; }
        public string payment_amount_sum_18006 { get; set; }
        public long mallid_dim { get; set; }
        public string mallname_dim { get; set; }
        public string park_name_dim { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string payment_method_dim { get; set; }
    }
}
