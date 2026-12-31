using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.YDYun;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class BodyDataRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        ///// <summary>
        ///// 用户ID
        ///// </summary>
        //public long UID { get; set; }

        ///// <summary>
        ///// 手机号
        ///// </summary>
        //public string Mobile { get; set; }

        ///// <summary>
        ///// 卡ID
        ///// </summary>
        //public string CardID { get; set; }

        ///// <summary>
        ///// 卡号
        ///// </summary>
        //public string CardNo { get; set; }

        /// <summary>
        /// 魔镜id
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

        public BodyDataRequest()
        {
            CreateTime = DateTime.Now;
            Gender = 0;
        }
    }


    /// <summary>
    /// 魔镜数据与用户绑定
    /// </summary>
    public class BindDisplayDataRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 魔镜ID
        /// </summary>
        public string MirrorID { get; set; }
    }

    public class BindDisplayDataResponse : ResponseModel<DisplayDatasModel> {

    }

    public class DisplayDatasModel
    {
        /// <summary>
        /// 本次数据
        /// </summary>
        public DisplayDataModel ThisData { get; set; }

        /// <summary>
        /// 上次数据
        /// </summary>
        public DisplayDataModel LastData { get; set; }
    }

    public class DisplayDataModel
    {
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
    }


    public class FocusPhotosRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 定制模块  默认运动云
        /// </summary>
        public int Module { get; set; } = 1;

        /// <summary>
        /// 轮播图模块编码
        /// </summary>
        public string Code { get; set; }
    }

    public class FocusPhotosResponse : ResponseModel<List<FocusPhotosModel>>
    {

    }

    public class FocusPhotosModel
    {
        /// <summary>
        /// 轮播图ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 模块Code
        /// </summary>
        public string FuncCode { get; set; }

        /// <summary>
        /// 模块名称
        /// </summary>
        public string FuncName { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;
    }


    /// <summary>
    /// 发邮件 内容数据
    /// </summary>
    public class SendEmailDataRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 楼层id
        /// </summary>
        public string Floors { get; set; }

        /// <summary>
        /// 故障设备
        /// </summary>
        public string FaultDevice { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        public string FaultDes { get; set; }

        /// <summary>
        /// 故障图片
        /// </summary>
        public string FaultImageUrl { get; set; }
    }
}
