using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models.AIGC
{
    public class GetCopywritingResponse
    {
        public int Code { get; set; }


        public CopywritingModel Data { get; set; }

        public string  Message { get; set; }
    }

    public class CopywritingModel
    {
        public string Message { get; set; }

        public bool Finish { get; set; }

        public string Id { get; set; }

        public List<CopywritingChoiceInfoModel> Choices { get; set; }
    }

    public class CopywritingChoiceInfoModel
    {
        public int Index { get; set; }
        public string FinishReason { get; set; }

        public string Text { get; set; }
    }
}