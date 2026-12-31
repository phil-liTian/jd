using Mc.Content.Entity.Survey;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class SurveyUrlRequest : RequestModel
    {
        public string wid { get; set; }

        public string url { get; set; }
    }

    public class IsAnsweredRequest : RequestModel
    {
        public string wid { get; set; }

        public long mallid { get; set; }

        public int ds { get; set; }
    }

    public class GetAwardRequest : RequestModel
    {
        public string wid { get; set; }

        public long mallid { get; set; }

        public int ds { get; set; }
    }

    public class GetAwardResponse
    {
        public double Bonus { get; set; }

        public Voucher Voucher { get; set; }

        public Lottery Lottery { get; set; }

        public bool IsAnswered { get; set; }
        /// <summary>
        /// 是否开通会员
        /// </summary>
        public bool IsMember { get; set; } = true;
    }

    public class GetMpShareConfigResponse
    {
        public IDictionary<string, string> Dicts { get; set; }
    }


    public class ShareConfigRequest : RequestModel
    {
        public string MallID { get; set; }

        public string Url { get; set; }
    }
    //public class Voucher
    //{
    //    public string Photo { get; set; }
    //    public string Title { get; set; }

    //    public string ShopName { get; set; }
    //    public string MallName { get; set; }
    //    public DateTime StartTime { get; set; }
    //    public DateTime EndTime { get; set; }
    //}

    //public class Lottery
    //{
    //    public string Name { get; set; }
    //    public int Chance { get; set; }
    //    public string Url { get; set; }
    //}
}
