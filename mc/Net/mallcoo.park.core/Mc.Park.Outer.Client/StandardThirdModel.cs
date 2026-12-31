using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdService.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class StandardThirdModel
    {
    }


    /// <summary>
    /// 
    /// </summary>
    public class GetPaymentRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long PID { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string PlateNo { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string Barcode { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string CardNo { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string MemberCardID { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string MemberCardNo { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string MemberMobile { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public int FreeMinutes { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public double FreeAmount { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string CouponId { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string ParkCode { get; set; }

        /// <summary>
        /// 超时时间
        /// </summary>
        public int Timeout { get; set; }

        /// <summary>
        /// 
        /// </summary>

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }

        /// <summary>
        /// 
        /// </summary>
        public GetPaymentRequest()
        {
            MallID = 0;
            Barcode = "";
            MemberCardID = "";
            MemberCardNo = "";
            MemberMobile = "";
            FreeMinutes = 0;
            FreeAmount = 0;
            CouponId = "";
            ParkCode = "-1";
        }
    }

    /// <summary>
    /// 
    /// </summary>

    public class GetCarPlaceRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string ParkCode { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }

        /// <summary>
        /// 
        /// </summary>
        public GetCarPlaceRequest()
        {
            MallID = 0;
            ParkCode = "-1";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetBookCarRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string OrderNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string GetSearchKey()
        {
            return $"{MallID}_{OrderNo}";
        }

        /// <summary>
        /// 
        /// </summary>
        public GetBookCarRequest()
        {
            MallID = 0;
            OrderNo = "";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetSpaceInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long PID { get; set; }
        /// <summary>
        /// 此处是Int 注意
        /// </summary>
        public int ParkCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FloorId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string GetSearchKey()
        {
            return $"{MallID}_{FloorId}";
        }

        /// <summary>
        /// 
        /// </summary>
        public GetSpaceInfoRequest()
        {
            MallID = 0;
            ParkCode = 1;
            FloorId = "-1";
        }
    }


    /// <summary>
    /// 
    /// </summary>
    public class GetFreeSpaceNumRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long PID { get; set; }
        /// <summary>
        /// 车场ID(该参数为-1时,查询所有停车场)
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 楼层ID ( >0: 查询指定楼层的空余车位数0：查询所有楼层的空余车位数(分组)-1：不使用楼层作为条件来分组显示；)
        /// </summary>
        public int FloorId { get; set; }

        /// <summary>
        /// 分区ID ( >0：查询指定区域的空余车位数0：查询所有区域的空余车位数(分组)-1：不使用区域作为条件来分组显示；)
        /// </summary>
        public int AreaId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string GetSearchKey()
        {
            return $"{MallID}";
        }

        /// <summary>
        /// 
        /// </summary>
        public GetFreeSpaceNumRequest()
        {
            MallID = 0;
            ParkCode = "-1";
            FloorId = -1;
            AreaId = -1;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetCarLocInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long PID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }

        /// <summary>
        /// 
        /// </summary>
        public GetCarLocInfoRequest()
        {
            MallID = 0;
            PageIndex = 1;
            PageSize = 4;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetPayParkingFeeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long PID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string orderDetails { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }

        /// <summary>
        /// 
        /// </summary>
        public GetPayParkingFeeRequest()
        {
            MallID = 0;
            PlateNo = "";
            orderDetails = "";
        }
    }

}
