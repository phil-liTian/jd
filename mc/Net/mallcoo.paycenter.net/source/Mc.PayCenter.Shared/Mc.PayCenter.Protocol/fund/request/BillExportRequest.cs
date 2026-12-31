using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 账单导出请求体
    /// </summary>
    public class BillExportRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 导出时间范围类型
        /// </summary>
        public ExportTimeRangeType TimeRangeType { get; set; }
        /// <summary>
        /// 月份时间
        /// </summary>
        public string MonthTime { get; set; }
        /// <summary>
        ///导出自定义时间段-起始日期
        /// </summary>
        public string BeginTime { get; set; }

        /// <summary>
        /// 导出自定义时间段-截止日期
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplyUserId { get; set; }
        /// <summary>
        /// 申请人姓名
        /// </summary>
        public string ApplyUserName { get; set; }
        /// <summary>
        /// 申请账号
        /// </summary>
        public string ApplyAccount { get; set; }
        /// <summary>
        /// 账单导出
        /// </summary>
        public BillExportTaskType Type { get; set; }
        /// <summary>
        /// 扩展过滤器
        /// </summary>
        public string FilterExp { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ShopId.ToString();
        }
    }
}
