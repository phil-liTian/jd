using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MemberQuest.ContractModel
{
    public class MemberQuestConfigChangeStatusRequest
    {
        public long ID { get; set; }
        public long MallID { get; set; }
        public Mc.Mall.Enum.Status? Status { get; set; }
        public bool? IsShow { get; set; }
    }
}
