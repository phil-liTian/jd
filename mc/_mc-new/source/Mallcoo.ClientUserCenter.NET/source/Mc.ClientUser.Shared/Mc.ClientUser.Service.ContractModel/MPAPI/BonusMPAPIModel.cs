using Mc.Mall.Enum;
using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Mc.ClientUser.Entity.MemberServiceDesk;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity;
using Newtonsoft.Json;

namespace Mc.ClientUser.Service.ContractModel.MPAPI
{
    #region 调整积分

    public class DoUserBonusAddRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 调整积分值
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分时间
        /// </summary>
        [JsonConverter(typeof(SimpleDateFormatConvertor))]
        public DateTime? BonusTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 客服备注
        /// </summary>
        public string KfDesc { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }


        [JsonConverter(typeof(SimpleDateFormatConvertor))]
        public DateTime? CreateTime { get; set; }
    }

    #endregion

}
