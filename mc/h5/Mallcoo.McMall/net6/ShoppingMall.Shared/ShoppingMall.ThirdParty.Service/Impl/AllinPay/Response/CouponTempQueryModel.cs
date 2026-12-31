using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Response
{
    /// <summary>
    /// 券模板详情查询
    /// </summary>
    public class CouponTempQueryModel
    {
        /// <summary>
        /// 券模板Id
        /// </summary>
        public string templateId { get; set; }

        /// <summary>
        /// 券类型 0-现金卡2-计次券3-满减活动券
        /// </summary>
        public int couponType { get; set; }


        /// <summary>
        /// 券名称
        /// </summary>
        public string couponName { get; set; }



        /// <summary>
        /// 初始金额 单位: 分
        /// </summary>
        public long initAmount { get; set; }

        /// <summary>
        /// 单
        /// </summary>
        public string unit { get; set; }

        /// <summary>
        /// 有效期类型0 - 指定日期范围 1 - 领用之日起n天内
        /// </summary>
        public int validityType { get; set; }

        /// <summary>
        /// 有效期起始日期
        /// </summary>
        public string validityBeginDate { get; set; }

        /// <summary>
        /// 有效期结束日期
        /// </summary>
        public string validityEndDate { get; set; }

        /// <summary>
        /// 领用后多少天后生效
        /// </summary>
        public int validityBeginDays { get; set; }

        /// <summary>
        /// 领用之日起多少天内有效
        /// </summary>
        public int validityDays { get; set; }

        /// <summary>
        /// 可用日期
        /// </summary>
        public int rangeDate { get; set; }

        /// <summary>
        /// 每周几可用
        /// </summary>
        public int rangeDayOfWeek { get; set; }

        /// <summary>
        /// 每天哪些时段可用
        /// </summary>
        public string rangeTime { get; set; }

        /// <summary>
        /// 每满多少金额可以使用1张
        /// </summary>
        public string usableAmount { get; set; }

        /// <summary>
        /// 每笔订单最多使用多少张
        /// </summary>
        public int usableMaxNum { get; set; }

        /// <summary>
        /// 券使用须知
        /// </summary>
        //public string instruction { get; set; }

    }
}
