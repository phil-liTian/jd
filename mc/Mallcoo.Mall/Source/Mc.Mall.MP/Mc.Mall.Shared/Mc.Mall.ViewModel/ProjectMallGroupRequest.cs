using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ViewModel
{
   public class ProjectMallGroupRequest
    {
        public long GroupID { get; set; }
        public string GroupName { get; set; }
        public CRMType CRMType { get; set; }
        public int ProjectType { get; set; }
        public long PrivateCRMGroupID { get; set; }
        public GroupBonusType GroupBonusType { get; set; }
        public string Desc { get; set; }
    }
}
