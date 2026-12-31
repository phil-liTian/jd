using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Business.RpcClient.MpAuth
{
    /// <summary>
    /// 后台用户DTO
    /// </summary>
    public class CMSUserDTO
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 登录名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 身份类别，1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户
        /// </summary>
        public int IdentityType { get; set; }

        /// <summary>
        /// 关联商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 关联商户ID
        /// </summary>
        public List<long> ShopIDList { get; set; }


    }
}
