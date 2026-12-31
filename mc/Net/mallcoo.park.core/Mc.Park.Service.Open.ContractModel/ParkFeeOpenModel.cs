using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
{
    public class ParkFeeOpenModel
    {
        /// <summary>
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 停车费名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 缴费查询方式 (0:输入车牌号，1:磁卡，2:二维码小票，3:条形码小票)
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 小票号
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public string EntryTime { get; set; }

        /// <summary>
        /// 停车时长
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 总金额  （车场返回）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 本次需要支付金额（车场返回）
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        ///  已付金额
        /// </summary>
        public double PaidAmount { get; set; }
    }

    public class GetParkFeeOpenRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }

        public string PlateNo { get; set; }

        public string Barcode { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class GetParkFeeOpenResponse : ResponseModel<ParkFeeOpenModel>
    {

    }
}
