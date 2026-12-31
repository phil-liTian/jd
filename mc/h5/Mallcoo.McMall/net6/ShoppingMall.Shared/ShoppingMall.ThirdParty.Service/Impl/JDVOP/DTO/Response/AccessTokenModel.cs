using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// token实体
    /// </summary>
    public class AccessTokenModel
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess
        {
            get
            {
                return Code == "0";
            }
        }

        /// <summary>
        /// token值
        /// </summary>
        public string Access_token { get; set; }

        /// <summary>
        /// token有效时间（单位：秒）
        /// </summary>
        public int Expires_in { get; set; }

        /// <summary>
        /// 刷新token值
        /// </summary>
        public string Refresh_token { get; set; }

        public string Scope { get; set; }

        public string Open_id { get; set; }

        public string Uid { get; set; }

        public string Time { get; set; }

        public string Token_type { get; set; }

        public string Xid { get; set; }

        public string Code { get; set; }

        public string Msg { get; set; }

        public string RequestId { get; set; }
    }
}
