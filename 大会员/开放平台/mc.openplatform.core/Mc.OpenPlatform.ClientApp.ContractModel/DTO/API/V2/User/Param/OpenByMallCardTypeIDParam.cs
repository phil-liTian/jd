using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Param
{
    public  class OpenByMallCardTypeIDParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// WXOpenID
        /// </summary>
        public string WXOpenID { get; set; }

        /// <summary>
        /// 猫酷会员类型
        /// </summary>
        public long? MallCardTypeID { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        public string UserInfo { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource? DataSource { get; set; }
    }
}
