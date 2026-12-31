using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class BaiDuStatisticsModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 统计Key
        /// </summary>
        public string CensusKey { get; set; }

        /// <summary>
        /// 统计js
        /// </summary>
        public string CensusJs { get; set; }
    }

    public class GetBaiDuStatisticsRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    public class GetBaiDuStatisticsResponse : ResponseModel<BaiDuStatisticsModel>
    {

    }
}
