using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XYTGH
{
    public class MemberTagModel
    {
        /// <summary>
        /// 状态
        /// </summary>
        public string status { get; set; }

        public string message { get; set; }

        public List<MemberTagItemModel> data { get; set; }
    }
    public class MemberTagItemModel
    {
        public string tagCode { get; set; }
        public string tagName { get; set; }

        public string tagSuperGroup { get; set; }
        public string tagSuperGroupName { get; set; }
        public string tagGroupCode { get; set; }
        public string tagGroupName { get; set; }
        public string tagStatus { get; set; }
    }

}
