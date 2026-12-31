using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    public class FXBIRequest : BIRequest
    {
        public FXBIRequest() : base()
        {
            base.ProjectId = 535;
            base.Action = "query/GetBookmarkEventResult";
        }
    }

    public class FXBIByMallRequest : FXBIRequest
    {
        public FXBIByMallRequest() : base()
        {
            base.SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type="string",
            });
            base.SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string",
            });
        }
    }

    public class FXBIResponse : BIResponse<object>
    {

    }
}
