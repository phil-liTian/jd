using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel.LocalCRM
{
    public class MallCardUpHjProjectRequest : RequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方CRM关联ID
        /// </summary>
        public string RefID_get { get; set; }

        /// <summary>
        /// 触发时间
        /// </summary>
        public string ChangeTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}
