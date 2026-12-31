using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class PlateNoUserModel
    {
        /// <summary>       
        /// 用户ID        
        /// </summary>        
        public string PlateNo { get; set; }

    }
    public class GetPlateNoByUIDRequest : RequestModel, ISearchKey
    {

        /// <summary>        
        /// 用户ID       
        /// </summary>        
        public long UID { get; set; }

        /// <summary>        
        /// 商场ID        
        /// </summary>       
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}";
        }
    }

    public class GetPlateNoByUIDResponse : ResponseModel<List<PlateNoUserModel>>
    {

    }
}