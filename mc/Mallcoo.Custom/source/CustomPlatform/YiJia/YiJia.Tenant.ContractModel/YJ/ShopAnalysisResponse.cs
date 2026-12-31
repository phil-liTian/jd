using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.YJ
{
    public class ShopSalesAnalysisModel
    {
        public long ID { get; set; }

        public string ShopID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 单元号
        /// </summary>
        public string HouseNo { get; set; }

        /// <summary>
        /// 建筑面积
        /// </summary>
        public string StructureArea { get; set; }

        /// <summary>
        /// 开业时间
        /// </summary>
        public string OpenTime { get; set; }
        /// <summary>
        /// 结业时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 一级业态
        /// </summary>
        public string FirstCategory { get; set; }
        /// <summary>
        /// 二级业态
        /// </summary>
        public string SecondCategory { get; set; }
        /// <summary>
        /// 三级业态
        /// </summary>
        public string ThirdCategory { get; set; }

        /// <summary>
        /// 时间段内月均坪效
        /// </summary>
        public float Efficiency { get; set; }

        /// <summary>
        /// 时间段内月均销售额
        /// </summary>
        public float MonthlyAvg { get; set; }

        /// <summary>
        /// 销售额同比
        /// </summary>
        public float AmountLoop { get; set; }


        /// <summary>
        /// 时间段内所属三级业态月均坪效
        /// </summary>
        public float ThirdComEfficiency { get; set; }


        /// <summary>
        /// 财年至今月均销售额
        /// </summary>
        public double FiscalAmountAvg { get; set; }



        /// <summary>
        /// 上一财年月均销售额
        /// </summary>
        public double LastFiscalAmountAvg { get; set; }



        /// <summary>
        /// 财年至今月均坪效
        /// </summary>
        public double FiscalMonthlyEfficiency { get; set; }

        /// <summary>
        /// 上一财年月均坪效
        /// </summary>
        public double LastFiscalMonthlyEfficiency { get; set; }

        /// <summary>
        /// 财年至今所属三级业态月均坪效
        /// </summary>
        public double ThirdComMonthlyEfficiency { get; set; }


        /// <summary>
        /// 上一财年所属三级业态月均坪效
        /// </summary>
        public double LastFiscalThirdComMonthlyEfficiency { get; set; }

        /// <summary>
        /// 财年至今坪效/所属三级业态平均坪效
        /// </summary>
        public double FiscalEfficiency { get; set; }

        /// <summary>
        /// 财年至今坪效/所属三级业态平均坪效
        /// </summary>
        public double ThirdFiscalEfficiency { get; set; }
    }


    public class ShopContractsAnalysisModel : ShopSalesAnalysisModel {
        /// <summary>
        /// 启用日期
        /// </summary>
        public string EfftiveDate { get; set; }

        /// <summary>
        /// 到期日期
        /// </summary>
        public string ExpiredDate { get; set; }

        /// <summary>
        ///    到期剩余时间
        /// </summary>
        public int MonthDiff { get; set; }
    }
}
