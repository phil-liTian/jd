using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 获取抽佣账户列表数据 接口回参
    /// </summary>
    public class GetSharePayAccountForDDLModel
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 账号类型 1：商户 | 2：商场 | 3：猫酷平台 | 4：个人
        /// </summary>
        public int AccountType { get; set; }

        /// <summary>
        /// 账号类型友好描述
        /// </summary>
        public string AccountTypeDesc { get; set; }
    }
}
