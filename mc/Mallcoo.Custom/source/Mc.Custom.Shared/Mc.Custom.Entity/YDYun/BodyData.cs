using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
长风大悦城
运动云
*/
namespace Mc.Custom.Entity
{
    /// <summary>
    /// 魔镜身体数据对象
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BodyData : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 关联数据临时ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 关联ID(魔镜ID)
        /// </summary>
        public string MirrorID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public double BodyHeight { get; set; } // 身高-BHE
        public double BodyBust { get; set; } // 胸围-BBU
        public double BodyWaist { get; set; } // 腰围-BWA
        public double BodyHipline { get; set; } // 臀围-BHI
        public double ShoulderWidth { get; set; } // 肩宽-SWI
        public double WaistHipRate { get; set; } // 腰臀比(WHR)-WHR
        public double ArmRightLength { get; set; } // 右臂长-ARL
        public double LegRightLength { get; set; } // 右腿长-LRL

        public double BodyWeight { get; set; } // 体重-BWE
        public double BodyFat { get; set; } // 脂肪-BFT
        public double BodyFatRate { get; set; } // 体脂率-BFR
        public double BodyMassIndex { get; set; } // 体质指数-BMI
        public double BodyAge { get; set; } // 身体年龄-BAG

        public double HealthGrade { get; set; } // 健康评分/身体状态指数-HGR
        public double BasalMetabolicRate { get; set; } // 基础代谢率-BMR

        public double BodyWater { get; set; } // 水分-BWT
        public double Protein { get; set; } // 蛋白质-PRO
        public double Skeleton { get; set; } // 骨质-SKE
        public double Muscle { get; set; } // 肌肉-MUS

        /// <summary>
        /// 性别 1|男，2|女，0|未知
        /// </summary>
        public int Gender { get; set; }


        //以public double bodyMassIndex { get; set; } // 体质指数-BMI 为对比字段，判定推送内容

        public BodyData()
        {
            CreateTime = DateTime.Now;
        }
    }
}
