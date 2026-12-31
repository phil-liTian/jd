using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{

    /// <summary>
    /// 第三方商户信息
    /// </summary>
    public class ThirdPartyInfoModel
    {
        /// <summary>
        /// 开发者
        /// </summary>
        public List<DeveloperInfoModel> DeveloperInfoList { get; set; }

        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号 shopCode(与 shopID、devShopID 三选一)
        /// </summary>
        public List<ThirdPartySysTypeModel> ThirdPartySysTypeList { get; set; }

    }

    /// <summary>
    /// 开发者信息
    /// </summary>
    public class DeveloperInfoModel
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 第三方平台
    /// </summary>
    public class ThirdPartySysTypeModel
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 第三方商户信息
    /// </summary>
    public class GetThirdPartyInfoListModelResponse : ResponseModel<ThirdPartyInfoModel> { }

}
