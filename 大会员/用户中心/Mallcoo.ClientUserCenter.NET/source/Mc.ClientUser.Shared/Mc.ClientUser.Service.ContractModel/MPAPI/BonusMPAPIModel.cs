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

    #region 会员核对

    public class CheckUserBonusAddRequest : RequestModel
    {
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡号或手机号
        /// </summary>
        public string CardNoMobile { get; set; }
    }

    public class CheckUserBonusAddData
    {
        public long CardID { get; set; }
        public double Bonus { get; set; }
        public long UserID { get; set; }
        public string CardTitle { get; set; }
        public string Mobile { get; set; }
        public long MallCardID { get; set; }
        public string CardNo { get; set; }
        public string CreateTime { get; set; }
        public string ApplyTime { get; set; }
        public long MallID { get; set; }
        public string UserName { get; set; }
    }

    public class CheckUserBonusAddResponse : ResponseModel<CheckUserBonusAddData>
    {
    }

    #endregion

}
