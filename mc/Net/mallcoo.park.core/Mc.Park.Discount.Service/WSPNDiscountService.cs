using Mallcoo.XmlConfigHelper;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.Discount.Service
{
    public class WSPNDiscountService : BaseDiscountService, IDiscountService
    {
        public WSPNDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public string apiUrl
        {
            get
            {
                return !string.IsNullOrWhiteSpace(MallID.GetConfig("WS_apiUrl")) ? MallID.GetConfig("WS_apiUrl") : "http://111.47.26.191:11234/WSMK_wg/services/FeeModel?wsdl";
            }
        }


        public string apiContent
        {
            get
            {
                return !string.IsNullOrWhiteSpace(MallID.GetConfig("WS_apiContent")) ? MallID.GetConfig("WS_apiContent") : "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:tns=\"http://189.0.1.79:8080/WSMK_war/services/FeeModel\" xmlns:types=\"http://61.183.185.242:8888/WSMK_war/services/FeeModel/encodedTypes\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body soap:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"><q1:GetWSOfflineDeductionAmount xmlns:q1=\"http://wspark.com\"><jsonstr xsi:type=\"xsd:string\">{{\"plateNo\":\"{0}\",\"feeID\":\"{1}\"}}</jsonstr></q1:GetWSOfflineDeductionAmount></soap:Body></soap:Envelope>";
            }
        }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            string name = "停车优惠{0}元";
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 0;
            result.Data.Checked = true;

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            var joPars = JObject.Parse(request.ExtendFields);
            var plateNo = (string)joPars["PlateNo"];
            var feeID = (string)joPars["FeeId"];
            if (string.IsNullOrEmpty(plateNo) || (plateNo.Length != 7 && plateNo.Length != 8) || string.IsNullOrWhiteSpace(feeID))
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc() + (!string.IsNullOrWhiteSpace(feeID) ? ":交易编号有误" : ":车牌有误");
                return result;
            }

            DiscountService.ContractModel.ResponseModel<ParkExternCall> res = new DiscountService.ContractModel.ResponseModel<ParkExternCall>();

            try
            {
                string method = string.Format("{0}", apiUrl);
                string queryModel = string.Format(apiContent, plateNo, feeID);
                    
                var temp = await ParkServiceProxy.Request(request.MallID, method, method, (queryModel), "application/json;charset=utf-8"
                    , "POST", "WS车场车牌优惠查询", null, "<pre>SOAPAction: ''</pre>");

                XmlDocument docRoot = new XmlDocument();
                docRoot.XmlResolver = null;
                docRoot.LoadXml(temp.Response);
                JObject contentJO = JObject.Parse(docRoot.InnerText);

                if ((int)contentJO["resCode"] == 0 && (int)contentJO["disAmount"] > 0)
                {
                    result.Data.IsShow = true;//展示
                    result.Data.Status = true;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = "WSPN_RightsID_"+ feeID;//WSPN_RightsID_这个前缀在武商的支付接口有用到不能随意改动
                    m.RightsName = string.Format(name, ((int)contentJO["disAmount"] / 100.0).ToString("#0.##"));
                    m.RightsType = 0;
                    m.Amount = (int)contentJO["disAmount"];
                    m.Minutes =0;
                    result.Data.RightsList.Add(m);
                }
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }

            return result;
        }

        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                   
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            result.Message = "无需回滚";
            return result;
        }


    }
}
