using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    /// <summary>
    /// 销售数据
    /// </summary>
    public class SalesDataInfo
    {
        /// <summary>
        /// 店铺编号(店铺)
        /// </summary>
        public string _shop_code_dim { get; set; }
        /// <summary>
        /// 楼层名
        /// </summary>
        public string _floor_name_dim { get; set; }
        /// <summary>
        /// 发生的时间
        /// </summary>
        public DateTime day_dim { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string payment_method_dim { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的总次数
        /// </summary>
        public long totalcount_1001 { get; set; }
        /// <summary>
        /// 店铺销售支付明细的实付金额的总和
        /// </summary>
        public decimal payment_amount_sum_1001 { get; set; }
        /// <summary>
        /// 实付金额
        /// </summary>
        public decimal payment_amount_dim { get; set; }
        /// <summary>
        /// 店铺销售的笔数的总和
        /// </summary>
        public long sales_number_sum_1001 { get; set; }
    }
    /// <summary>
    /// 销售数据
    /// </summary>
    public class SalesDataInfoV2 {
        /// <summary>
        /// 店铺编号(店铺)
        /// </summary>
        public string _shop_code_dim { get; set; }
        /// <summary>
        /// 楼层名
        /// </summary>
        public string _floor_name_dim { get; set; }
        /// <summary>
        /// 发生的时间
        /// </summary>
        public DateTime day_dim { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string payment_method_dim { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的总次数
        /// </summary>
        public long totalcount_1001 { get; set; }
        /// <summary>
        /// 店铺销售支付明细的实付金额的总和
        /// </summary>
        public decimal payment_amount_sum_1001 { get; set; }
        /// <summary>
        /// 实付金额
        /// </summary>
        public decimal payment_amount_dim { get; set; }
        /// <summary>
        /// 店铺销售的笔数的总和
        /// </summary>
        public long sales_number_sum_1001 { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public string dealno_dim { get; set; }
    }


    /// <summary>
    /// 销售数据
    /// </summary>
    public class SalesDataInfoV3
    {
        /// <summary>
        /// 店铺编号(店铺)
        /// </summary>
        public string _shop_code_dim { get; set; }
        /// <summary>
        /// 楼层名
        /// </summary>
        public string _floor_name_dim { get; set; }
        /// <summary>
        /// 发生的时间
        /// </summary>
        public DateTime time_dim { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string payment_method_dim { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的总次数
        /// </summary>
        public long totalcount_1011 { get; set; }
        /// <summary>
        /// 店铺销售支付明细的实付金额的总和
        /// </summary>
        public decimal approve_payment_sum_1011 { get; set; }
        /// <summary>
        /// 实付金额
        /// </summary>
        public decimal approve_payment_dim { get; set; }
        /// <summary>
        /// 店铺销售的笔数的总和
        /// </summary>
        public long approve_number_sum_1011 { get; set; }
        ///// <summary>
        ///// 流水号
        ///// </summary>
        //public string dealno_dim { get; set; }
        /// <summary>
        /// 事件ID
        /// </summary>
        public string event_id_dim { get; set; }
    }
    /// <summary>
    /// 支付
    /// </summary>
    public class SalesDataDict {
        /// <summary>
        /// 支付
        /// </summary>
        public static readonly Dictionary<string, string> payCodeDic = new Dictionary<string, string>()
            {
                {"现金","01" },//现金
                {"支付宝","2" },//支付宝
                {"微信","3" },//微信
                {"微信支付","3" },//微信
                {"银行卡","0301" },//银行卡
                {"平安付","5" },//平安付
                {"点评","6" },//点评
                {"其他","7" },//其他
                {"QQ钱包","8" },//QQ钱包
                {"银联云支付","9" },//银联云支付
                {"支票","10" },//支票
                {"储值卡","11" },//储值卡
                {"优惠券","12" },//优惠券
            };

    }
    /// <summary>
    /// 配置信息
    /// </summary>
    public class ConfigDataInfo
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long   MallID { get; set; }
        /// <summary>
        /// 门店编码
        /// </summary>
        public string V_Mktid { get; set; }
        /// <summary>
        /// 商场开始全量同步的时间
        /// </summary>
        public DateTime MallTime { get; set; } = DateTime.Now.AddDays(-1);
    }
}
