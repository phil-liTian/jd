using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Manager.LiteApp2
{
    [DataContract]
    public class LiteApp2ResponseModel<TData>
    {
        public LiteApp2ResponseModel()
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


    [DataContract]
    public class LiteApp2ResponseModel
    {
        public LiteApp2ResponseModel()
        {
            Code = 1;
        }
        [DataMember(Name = "m")]
        public int Code { get; set; }

        [DataMember(Name = "e")]
        public string Message { get; set; }
    }
}
