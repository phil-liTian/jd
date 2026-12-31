using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRewardSubjectResponse : BaseResponse<RewardSubject>
    {
    }
    public class RewardSubject:BaseResponseDate
    {
        public long RecordCount { get; set; }
        public List<RewardSubjectItem> RewardSubjectList { get; set; }
    }
    public class RewardSubjectItem
    {
        public string SubjectCategoryCode { get; set; }
        public string SubjectCategoryName { get; set; }
        public string SubjectCategoryDesc { get; set; }
        public string ParentSubCategoryCode { get; set; }
    }
}
