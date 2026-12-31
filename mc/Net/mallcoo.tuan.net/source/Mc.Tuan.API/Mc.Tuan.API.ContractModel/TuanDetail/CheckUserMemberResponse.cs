using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    public class CheckUserMemberResponse:ResponseModel<CheckUserMemberModel>
    {

    }

    public class CheckUserMemberModel
    {
        public bool IsMember { get; set; }

        public bool IsMatchMallCard { get; set; }

        public string PaidMembersName { get; set; }

        public bool IsPaidMembersOnly { get; set; }
    }
}
