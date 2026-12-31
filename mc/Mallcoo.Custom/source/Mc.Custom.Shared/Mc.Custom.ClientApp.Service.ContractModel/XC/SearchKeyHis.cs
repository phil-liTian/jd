using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class SearchKeyHis
    {
        public SearchKeyHis(DateTime searchTime)
        {
            this.searchTime = searchTime;
        }
        /// <summary>
        /// 查询key
        /// </summary>
        public string SearchKey { get; set; }
        /// <summary>
        /// 查询时间Long
        /// </summary>
        public long LSearchTime
        {
            get
            {
                return (searchTime.ToLocalTime() - new DateTime(1970,1,1)).Ticks / 10000;
            }
        }
        private DateTime searchTime;
    }
}
