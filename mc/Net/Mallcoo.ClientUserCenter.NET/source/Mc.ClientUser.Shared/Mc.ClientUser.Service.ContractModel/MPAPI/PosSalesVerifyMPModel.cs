using System;

namespace Mc.ClientUser.Service.ContractModel.MPAPI
{
    public class PosSalesVerifyCheckRequest : RequestModel
    {
        public long MallID { get; set; }
        public long? ShopID { get; set; }
        public DateTime? TradeTime { get; set; }
        public double Amount { get; set; }
        public string SerialNo { get; set; }
        public string DeviceID { get; set; }
    }

    /// <summary>
    /// Result：0 无需验真，1 通过，2 未通过，3 服务异常
    /// </summary>
    public class PosSalesVerifyCheckData
    {
        public int Result { get; set; }
        public string Message { get; set; }
    }

    public class PosSalesVerifyCheckResponse : ResponseModel<PosSalesVerifyCheckData>
    {
    }
}
