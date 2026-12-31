using Mc.Custom.Enum.TGL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 太古里小程序定制积分规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TGLBonusConfig:LBaseMPEntity
    {

        /// <summary>
        /// 储值卡使用说明
        /// </summary>
        public string ScanBonus { get; set; }

        /// <summary>
        /// 储值卡开通协议
        /// </summary>
        public string PhotoBonus { get; set; }

    }

}
