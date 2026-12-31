using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CDRH
{
    public class QueryVoucherInfoRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    public class CDRHComsumeCouponReflushConfigModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 任务运行日期
        /// </summary>
        public DateTime RunData { get; set; }
        /// <summary>
        /// 数据的开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 数据的结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }
}
