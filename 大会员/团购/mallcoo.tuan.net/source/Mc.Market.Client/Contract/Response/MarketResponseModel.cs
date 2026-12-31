using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract
{
    /// <summary>
    /// 营销活动约束
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class MarketResponseModel<TData>
    {
        public MarketResponseModel()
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
    public class MarketResponseModel
    {
        public MarketResponseModel()
        {
            Code = 1;
        }
        [DataMember(Name = "m")]
        public int Code { get; set; }

        [DataMember(Name = "e")]
        public string Message { get; set; }
    }
}
