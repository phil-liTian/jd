using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    [DataContract]
    public class APIResult<T>
    {
        [DataMember(Name = "m")]
        public int m { get; set; }
        [DataMember(Name = "e")]
        public string e { get; set; }
        [DataMember(Name = "d")]
        public T d { get; set; }
    }
    [DataContract]
    public class BizResult<T>
    {
        [DataMember(Name ="bizCode")]
        public int bizCode { get; set; }
        [DataMember(Name = "msg")]
        public string msg { get; set; }
        [DataMember(Name = "data")]
        public T data { get; set; }
    }
    [DataContract]
    public class BizResult
    {
        [DataMember]
        public int bizCode { get; set; }
        [DataMember]
        public string msg { get; set; }
    }
}
