using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.ThirdParty
{
    /// <summary>
    /// 查询第三方商户编号
    /// </summary>
    public class GetThirdPartyShopCodeListParam : BasePageListParam
    {
        /// <summary>
        /// 第三方商户编号ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 开发者ID【DeveloperInfo._id】
        /// </summary> 
        /// 
        public long DevID { get; set; }

        /// <summary>
        /// 是否为内联(内联绑定【开发者ID】，外联绑定【第三方系统类型】)
        /// </summary>
        public string IsInline { get; set; }

        /// <summary>
        /// 第三方系统类型ID【ThirdPartySysType._id】
        /// </summary>
        public string TPSTID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 查询用商户ID（避免请求体字段名 ShopID 被登录鉴权 Filter 按店铺上下文校验冻结/删除）
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// 第三方商户代码
        /// </summary>
        public string ThirdPartyCode { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
