using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BI
{
    public class BaseBIAPIRequest : RequestModel
    {
        public string Action { get; set; }
        public long MallID { get; set; }
        public List<long> MallIDs { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string DateType { get; set; }
        public BIConditionGroupModel ConditionGroup { get; set; }
    }
    public class BIConditionGroupModel
    {
        public string Operator { get; set; } = "and";
        public List<BIConditionModel> Conditions { get; set; }
    }
    public class BIConditionModel
    {
        public string Code { get; set; }
        /// <summary>
        /// in(包含),contains(包含 模糊搜索),equals(等于)
        /// </summary>
        public string Operator { get; set; } = "in";
        public string Type { get; set; }
        public IEnumerable<string> Values { get; set; }
    }
}
