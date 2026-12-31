using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Dict;

namespace WuYue.BI.ContractModel
{

    public class BaseRequestModel : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>                                                       
        public long MallID { get; set; }

        /// <summary>
        /// 车场Code
        /// </summary>
        public string ParkCode { get; set; }

        public virtual string GetSearchKey()
        {
            return $"mid:{MallID},parkcode:{ParkCode}";
        }
    }

    public class TrafficStatisticsRequest : BaseRequestModel
    {
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime Date { get; set; } = DateTime.Today;

        /// <summary>
        /// 进场数量
        /// </summary>
        public int InCount { get; set; }

        /// <summary>
        /// 出场数量
        /// </summary>
        public int OutCount { get; set; }

        /// <summary>
        /// 空车位数
        /// </summary>
        public int EmptyCount { get; set; }
    }

    public class EntryAndExitRequest : BaseRequestModel
    {
        /// <summary>
        /// 批量数据
        /// </summary>
        public List<EntryAndExitModel> EntryAndExits { get; set; }
    }

    public class EntryAndExitModel
    {
        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 是否员工
        /// </summary>
        public bool IsEmployee { get; set; } = false;

        /// <summary>
        /// 是否商户
        /// </summary>
        public bool IsShop { get; set; } = false;

        /// <summary>
        /// 停车类型  1：临停 2：月租 3：特殊车辆
        /// </summary>
        public int ParkingType { get; set; }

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

        /// <summary>
        /// 车品牌
        /// </summary>
        public string CarBrand { get; set; }

        /// <summary>
        /// 发票号
        /// </summary>
        public string InvoiceNo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }



    public class CarNoCorrectRequest : BaseRequestModel
    {
        /// <summary>
        /// 批量数据
        /// </summary>
        public List<CarNoCorrectModel> CarNoCorrects { get; set; }
    }

    public class CarNoCorrectModel
    {
        /// <summary>
        /// 位置 1：进口 2：出口
        /// </summary>
        public int Place { get; set; }

        public string PlaceName
        {
            get
            {
                //return BaseDataDict.ParkingLotPlaceDict[Place];
                if (BaseDataDict.ParkingLotPlaceDict.ContainsKey(Place))
                {
                    return BaseDataDict.ParkingLotPlaceDict[Place];
                }
                else
                {
                    return Place + "";
                }
            }
        }

        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime CorTime { get; set; }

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
        /// 修改原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Editor { get; set; }
    }


    public class AbnormalReleaseRequest : BaseRequestModel
    {
        public List<AbnormalReleaseModel> AbnormalReleases { get; set; }
    }

    public class AbnormalReleaseModel
    {
        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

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
        /// 应收金额
        /// </summary>
        public double AccountNeed { get; set; }

        /// <summary>
        /// 实收金额
        /// </summary>
        public double AmountReceived { get; set; }

        /// <summary>
        /// 放行原因
        /// </summary>
        public string Reason { get; set; }
    }

}
