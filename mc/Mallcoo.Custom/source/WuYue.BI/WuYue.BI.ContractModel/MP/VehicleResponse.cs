using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Dict;

namespace WuYue.BI.ContractModel.MP
{

    public class EntryAndExitResponse : ResponseModel<List<EntryAndExitModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class EntryAndExitModel
    {
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 停车类型  1：临停 2：月租 3：特殊车辆
        /// </summary>
        public int ParkingType { get; set; }

        public string ParkingTypeName
        {
            get
            {
                if (BaseDataDict.ParkingTypeDict.ContainsKey(ParkingType))
                {
                    return BaseDataDict.ParkingTypeDict[ParkingType];
                }
                else
                {
                    return ParkingType + "";
                }
            }
        }

        /// <summary>
        /// 进场时间
        /// </summary>
        public DateTime InTime { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime OutTime { get; set; }

        /// <summary>
        /// 停车时长(分钟)
        /// </summary>
        public int ParkingTimes { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string PlateColor { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 是否异常放行
        /// </summary>
        public bool IsAbnormalRelease { get; set; } = false;

        /// <summary>
        /// 进出状态 1:正常进场 2:重复进场 3:正常出场 4:重复出场
        /// </summary>
        public int InOutType { get; set; }

        public string InOutTypeName
        {
            get
            {
                //return BaseDataDict.InOutTypeDict[InOutType];
                if (BaseDataDict.InOutTypeDict.ContainsKey(InOutType))
                {
                    return BaseDataDict.InOutTypeDict[InOutType];
                }
                else
                {
                    return InOutType + "";
                }
            }
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    public class CarNoCorrectResponse : ResponseModel<List<CarNoCorrectMPModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class CarNoCorrectMPModel : CarNoCorrectModel
    {
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }
    }


    public class AbnormalReleaseResponse : ResponseModel<List<AbnormalReleaseMPModel>> {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class AbnormalReleaseMPModel : AbnormalReleaseModel
    {
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }
    }
}
