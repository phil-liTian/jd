using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR
{
    /// <summary>
    /// 商户信息
    /// </summary>
    public class ShopVerificationModel
    {
        public ShopVerificationModel()
        {
            MCT = new MallCommercialType();
        }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户名称(品牌名称)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户Logo(品牌Logo)
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 是否开启核销口令
        /// </summary>
        public bool HasPasswordForVerify;

        /// <summary>
        /// 开启口令核销的模块（Enum->QrCodeType）
        /// </summary>
        public List<int> FunModuleList;

        /// <summary>
        /// 业态信息
        /// </summary>
        public MallCommercialType MCT { get; set; }
    }

    /// <summary>
    /// 商场业态
    /// </summary>
    public class MallCommercialType
    {
        /// <summary>
        /// 业态ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 父级ID (顶级则为0)
        /// </summary>
        public int ParentId { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }
    }
}
