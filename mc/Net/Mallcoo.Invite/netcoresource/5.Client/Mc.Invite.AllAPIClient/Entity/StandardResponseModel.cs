using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mc.Invite.AllAPIClient.Entity
{
    /// <summary>
    /// 标准返回参数约束
    /// </summary>
    [DataContract]
    public class StandardResponseModel<TData>
    {
        public StandardResponseModel()
        {
            //默认为成功
            Code = 1;
        }

        [DataMember(Name = "m")]
        public int Code { get; set; }

        [DataMember(Name = "d")]
        public TData Data { get; set; }

        [DataMember(Name = "e")]
        public string Message { get; set; }
    }

    /// <summary>
    /// 标准返回参数约束
    /// </summary>
    [DataContract]
    public class StandardResponseModel
    {
        public StandardResponseModel()
        {
            //默认为成功
            Code = 1;
        }
        [DataMember(Name = "m")]
        public int Code { get; set; }

        [DataMember(Name = "e")]
        public string Message { get; set; }
    }
}
