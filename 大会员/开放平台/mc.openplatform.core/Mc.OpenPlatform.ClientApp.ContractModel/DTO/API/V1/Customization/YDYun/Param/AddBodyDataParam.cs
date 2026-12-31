using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.YDYun
{
    /// <summary>
    /// 添加身体数据
    /// </summary>
    public class AddBodyDataParam : BaseParam
    {
        ///// <summary>
        ///// 猫酷卡号
        ///// </summary>
        //public string MallCardNo { get; set; }

        /// <summary>
        /// 关联ID(魔镜ID)
        /// </summary>
        public string MirrorID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        public double BodyHeight { get; set; } // 身高-BHE
        public double BodyBust { get; set; } // 胸围-BBU
        public double BodyWaist { get; set; } // 腰围-BWA
        public double BodyHipline { get; set; } // 臀围-BHI
        public double ShoulderWidth { get; set; } // 肩宽-SWI
        public double WaistHipRate { get; set; } // 腰臀比(WHR)-WHR
        public double ArmRightLength { get { return ArmLeftLength; } } // 右臂长-ARL
        public double LegRightLength { get { return LegLeftLength; } } // 右腿长-LRL
        public double ArmLeftLength { get; set; } // 左臂长-ALL
        public double LegLeftLength { get; set; } // 左腿长-LLL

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

        public AddBodyDataParam()
        {
            CreateTime = DateTime.Now;
            Gender = 0;
        }
    }
}
