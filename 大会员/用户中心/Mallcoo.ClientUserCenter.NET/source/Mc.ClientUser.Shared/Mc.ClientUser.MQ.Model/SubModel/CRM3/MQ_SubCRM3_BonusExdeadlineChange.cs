using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    public class MQ_SubCRM3_BonusExdeadlineChange
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }
      
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        ///业务池ID
        /// </summary>
        public long bonusPoolId { get; set; }
        /// <summary>
        /// 天数
        /// </summary>
        public int bonusExDeadline { get; set; }
    }
}
