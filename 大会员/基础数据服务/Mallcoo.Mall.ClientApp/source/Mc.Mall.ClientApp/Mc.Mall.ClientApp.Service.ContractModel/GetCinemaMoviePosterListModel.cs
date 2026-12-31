using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class GetCinemaMoviePosterListModel
    {

    }

    public class GetCinemaMoviePosterListRequest : RequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 影院ID
        /// </summary>
        public string CinemaID { get; set; }
    }
}
