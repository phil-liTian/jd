using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [应用后台分页查询接口]参数
    /// </summary>
    public class GetAppPageList_MPParam : BasePageListParam
    {
        /// <summary>
        /// 应用ID
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? State { get; set; }
        /// <summary>
        /// 所属集团ID
        /// </summary>
        public long MallGroupID { get; set; }
        /// <summary>
        /// 应用类型
        /// </summary>
        public int? OrgType { get; set; }
    }
}
