using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    public class MQ_SubCRM3_UpdateMobile
    {
        /// <summary>
        /// 老手机号
        /// </summary>
        public string oldMobile { get; set; }

        /// <summary>
        /// 新手机号
        /// </summary>
        public string newMobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long projectId { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

    }
}
