using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Open.ContractModel;
using Mc.Park.Service.Repository;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.OpenService
{
    public class DzDiscountService : BasicParkService
    {
        protected DZMemberRightSetRepo dzMemberRightSetRepo = RepositoryContainer.Resolve<DZMemberRightSetRepo>();

        static CalculateDiscountService calcuDiscountService = new CalculateDiscountService();
        #region 获取会员权益
        /// <summary>
        /// 获取会员权益
        /// </summary>                                                                                      ``
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<Open.ContractModel.GetDzMemberRightResponse> GetMemberRight(GetDzMemberRightRequest request)
        {
            Open.ContractModel.GetDzMemberRightResponse result = new Open.ContractModel.GetDzMemberRightResponse();
            if (request == null || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.ParkCode == request.ParkCode && x.Status == Park.Enum.Status.Normal);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            var mallCardRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, CardNO = request.CardNo, Mobile = request.Mobile, IsOnlyThirdCRM = false,ISRealBonus =false });
            if (mallCardRes.Code != 1 || mallCardRes.Data == null)
            {
                result.Code = CodeEnum.MallCardIsNull.GetValue();
                result.Message = CodeEnum.MallCardIsNull.GetDesc();
                return result;
            }
            var mallCard = mallCardRes.Data;

            GetStandardRightsRequest parms = new GetStandardRightsRequest();
            parms.MallID = request.MallID;
            parms.ParkID = park.ID;
            parms.UID = (mallCard != null ? mallCard.UID : 0);
            parms.RefID = (mallCard != null ? mallCard.RefID : "");
            parms.CardNo = (mallCard != null ? mallCard.CardNo : "");
            parms.Mobile = (mallCard != null ? mallCard.Mobile : "");
            parms.CardTitle = (mallCard != null ? mallCard.CardTitle : "");
            parms.ExtendFields = "{\"PlateNo\":\""+request.PlateNo+"\"}";
            parms.OrderRecord = "11";
            parms.DiscountName = "会员权益";
            parms._ServiceName = "Rhzd";
            string queryUrl = ConfigUtil.ParkDiscountServiceURL + "Third/Query";

            var response = await calcuDiscountService.DoPost(JsonConvert.SerializeObject(parms),queryUrl,request.MallID);
            if (response.Code == 1 && response.Data!=null)
            {
                var discountRes = JsonConvert.DeserializeObject<GetStandardRightsResponse>(response.Data.Response);
                if (discountRes.Code == 1)
                {
                    if (discountRes.Data?.RightsList?.Count > 0)
                    {
                        result.Data = new DzMemberRightOpenModel
                        {
                            RightID = discountRes.Data.RightsList[0].RightsID,
                            RightType = discountRes.Data.RightsList[0].RightsType,
                            RightAmount = discountRes.Data.RightsList[0].Amount,
                            RightTime = discountRes.Data.RightsList[0].Minutes
                        };
                    }
                }
                result.Code = discountRes.Code;
                result.Message = discountRes.Message;
                return result;
            }
            result.Code = response.Code;
            result.Message = response.Message;
            return result;
        }
        #endregion

        #region 核销会员权益
        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="rightID"></param>
        /// <returns></returns>
        public async Task<Open.ContractModel.ResponseModel> UseMemberRight(UseDzMemberRightRequest request)
        {
            Open.ContractModel.ResponseModel result = new Open.ContractModel.ResponseModel();
            if (request == null || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.ParkCode == request.ParkCode && x.Status == Park.Enum.Status.Normal);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            var mallCardRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, CardNO = request.CardNo, Mobile = request.Mobile, IsOnlyThirdCRM = false, ISRealBonus = false });
            if (mallCardRes.Code != 1 || mallCardRes.Data == null)
            {
                result.Code = CodeEnum.MallCardIsNull.GetValue();
                result.Message = CodeEnum.MallCardIsNull.GetDesc();
                return result;
            }
            var mallCard = mallCardRes.Data;

            DeductStandardRightsRequest parms = new DeductStandardRightsRequest();
            parms.MallID = request.MallID;
            parms.ParkID = park.ID;
            parms.UID = (mallCard != null ? mallCard.UID : 0);
            parms.RefID = (mallCard != null ? mallCard.RefID : "");
            parms.CardNo = (mallCard != null ? mallCard.CardNo : "");
            parms.Mobile = (mallCard != null ? mallCard.Mobile : "");
            parms.CardTitle = (mallCard != null ? mallCard.CardTitle : "");
            parms.OrderRecord = "11";
            parms.RightID = request.RightID;
            parms._ServiceName = "Rhzd";
            //parms.Amount = item.Amount;
            //parms.Minutes = item.Minutes;
            string deductUrl = ConfigUtil.ParkDiscountServiceURL + "Third/Deduction";

            var deduParkFeeRes = await calcuDiscountService.DeduParkFeeDiscountItem(deductUrl, parms);
            result.Code = deduParkFeeRes.Code;
            result.Message = deduParkFeeRes.Message;

            
            return result;
        }
        #endregion
    }
}
