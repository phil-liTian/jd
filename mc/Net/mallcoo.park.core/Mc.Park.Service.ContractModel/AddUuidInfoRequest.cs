using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// UUID新增
    /// </summary>
    public class AddUuidInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UUID,非登录用户标识
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// UID,登录用户ID
        /// </summary>
        public long UID { get; set; }


        public string GetSearchKey()
        {
            return $"{MallID}_{UUID}_{UID}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class UuidInfoResult
    {
        /// <summary>
        /// 
        /// </summary>
        public string LightUID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class AddUuidInfoResponse : ResponseModel<UuidInfoResult>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class GetUUidInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///  应用唯一码
        /// </summary>
        public string APPUUID { get; set; }


        public int AppType { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{APPUUID}";
        }
    }

    public class GetUUidInfoResponse : ResponseModel<UuidInfoResult>
    {

    }


}
