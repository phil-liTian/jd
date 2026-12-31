using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel.LocalCRM
{
    public class ChangeUserMobileMQRequest : RequestModel
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///线下CRM会员关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 旧手机号
        /// </summary>
        public string OldMobile { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }
}
