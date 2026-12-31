using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Request
{
    public class DisOrderDetailListRequest
    {
        /// <summary>
        /// 年 - 必填
        /// </summary>
        public int year { get; set; }

        /// <summary>
        /// 月 - 选填
        /// </summary>
        public int? month { get; set; }

        /// <summary>
        /// 日 - 选填
        /// </summary>
        public int? day { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 获取查询起始时间
        /// </summary>
        /// <returns></returns>
        public Tuple<DateTime, DateTime> GetStartEndDay()
        {
            //默认查询当天数据
            DateTime SDateTime = DateTime.Today;
            DateTime EDateTime = DateTime.Today.AddDays(1).AddSeconds(-1);

            try
            {
                if (month.HasValue)
                {
                    if (day.HasValue)
                    {
                        SDateTime = new DateTime(year, month.Value, day.Value);//2020-08-03 00:00:00

                        EDateTime = SDateTime.AddDays(1).AddSeconds(-1); ;//2020-08-03 23:59:59
                    }
                    else
                    {
                        SDateTime = new DateTime(year, month.Value, 1);//2020-08-01 00:00:00

                        EDateTime = SDateTime.AddMonths(1).AddSeconds(-1); ;//2020-08-30 23:59:59
                    }
                }
                else
                {
                    SDateTime = new DateTime(year, 1, 1);//2020-01-01 00:00:00

                    EDateTime = SDateTime.AddYears(1).AddSeconds(-1);//2020-12-31 23:59:59
                }

            }
            catch (Exception)
            {
            }

            return new Tuple<DateTime, DateTime>(SDateTime, EDateTime);
        }

        public DisOrderDetailListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }

    public class DisOrderDetailListResponse
    {
        /// <summary>
        /// 分销数据列表
        /// </summary>
        public List<DisOrderDetailMGModel> DisOrderDetails { get; set; }
        
        /// <summary>
        /// 当前周期内总收入
        /// </summary>
        public decimal TotalIncome { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }
    }

    /// <summary>
    /// 提供给猫管家的分销明细模型
    /// </summary>
    public class DisOrderDetailMGModel
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 分销订单明细类型
        /// </summary>
        public DOrderDetailType DOrderDetailType { get; set; }

        /// <summary>
        /// 下单 或 退款金额
        /// </summary>
        public decimal Amount { get; set; }

    }
}
