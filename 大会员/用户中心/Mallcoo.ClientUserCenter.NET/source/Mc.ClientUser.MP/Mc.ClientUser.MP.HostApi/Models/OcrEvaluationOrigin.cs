using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.ClientUser.MP.HostApi.Models
{
    public class OcrEvaluationOrigin
    {
        public object TradeNo { get; set; }
        public object TradeAmount { get; set; }
        public object TimeDate { get; set; }
        public string MMInfo { get; set; }
        //public object ExtraIdentify { get; set; }
        //public string Template { get; set; }
        //public string _cls { get; set; }
    }
    public class OcrImgOrigin
    {
        public object forward_word { get; set; }
    }
}