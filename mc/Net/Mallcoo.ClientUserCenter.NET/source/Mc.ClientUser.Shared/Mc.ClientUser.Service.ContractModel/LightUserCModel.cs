using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class LightUserCModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource AppType { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// APP唯一码
        /// </summary>
        public string APPUUID { get; set; }
    }

    public class GetLightUIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource AppType { get; set; }
        /// <summary>
        /// APP唯一码
        /// </summary>
        public string APPUUID { get; set; }
    }
    public class GetLightUIDResponse : ResponseModel<LightUserCModel>
    {

    }

    public class GetLightUserRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource AppType { get; set; }
        /// <summary>
        /// 轻UID
        /// </summary>
        public string LightUID { get; set; }
    }
    public class GetLightUserResponse : ResponseModel<LightUserCModel>
    {

    }
}
