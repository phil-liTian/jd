using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business.UserRiskControlClient.Model
{
    [DataContract]
    public  class InterceptModel
    {
        /// <summary>
        /// 拦截返回code 0 表示不拦截 10 用户冻结 20 黑名单 30 号段(禁止) 31号段(需小程序组件登录)
        /// </summary>
        [DataMember(Name = "interceptCode")]
        public int InterceptCode { get; set; }
        /// <summary>
        /// 客服电话
        /// </summary>
        [DataMember(Name = "serviceMobile")]
        public string ServiceMobile { get; set; }
    }
}
