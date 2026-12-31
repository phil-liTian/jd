using Mc.Custom.Entity.HGY;
using Mc.Custom.Enum.SVC;
using Mc.Custom.Enum.Taikoo;
using Mc.Custom.Enum.Upgrade;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Taikoo
{
    /// <summary>
    /// 代客泊车权益
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ValetParkingRights : LBaseMPEntity
    {
        /// <summary>
        /// 权益列表
        /// </summary>
        public List<RightsPolicy> RightsPolicys { get; set; } = new List<RightsPolicy>();
    }


    /// <summary>
    /// 权益类型
    /// </summary>
    public class RightsPolicy
    {
        /// <summary>
        ///  卡级信息
        /// </summary>

        public ComItem MallcardType { get; set; }

        /// <summary>
        /// 权益类型1：现金 2：时长
        /// </summary>
        public RightsType RightsType { get; set; } = RightsType.Cash;

        /// <summary>
        /// 权益值(分/分钟)
        /// </summary>
        public int RightsVal { get; set; }
    }
}
