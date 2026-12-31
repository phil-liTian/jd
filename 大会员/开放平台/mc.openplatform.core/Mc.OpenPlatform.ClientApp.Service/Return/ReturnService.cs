using Mc.ClientUser.Enum;
using Mc.DataAccess.Model.ConsumeRecord;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Param;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Return
{
    /// <summary>
    /// 退货
    /// </summary>
    public class ReturnService
    {

        #region 实例化
        /// <summary>
        /// 用户积分操作记录表--异步仓储
        /// </summary>
        private UserScoreOperationRepositoryAsync usoRepAsync
        {
            get { return RepositoryContainer.Resolve<UserScoreOperationRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用--异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        #endregion


        #region 查询消费记录

        /// <summary>
        /// 查询消费记录，单日117
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeRecordResponseModel>> GetConsumeRecords(CheckAPIAuthority basicInfo, long shopID, ConsumeRecordsParam param, int type = 1)
        {
            var result = new APIResponse<ConsumeRecordResponseModel>();

            if (basicInfo.MallID <= 0)
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.ParamsError);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonusListAsync(
            new ClientUser.Service.ContractModel.GetConsumeBonusModelRequest
            {
                MallID = basicInfo.MallID,
                ShopID = shopID,
                Mobile = type == 1 ? param.Mobile : string.Empty,
                ConsumeStartTime = param.TradeStartTime,
                ConsumeEndTime = param.TradeEndTime,
                ConsumeAmount = param.Amount,
                DeviceID = param.PosID,
                TradeSerialNo = param.TradeSerialNo,
                PagingID = param.PagingID,
                PageSize = param.PageSize,
            });

            if (response.Code != (int)ClientCode.Success)
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.Fail);

            if (response.Data == null || response.Data.ConsBonusDetailList == null || response.Data.ConsBonusDetailList.Count == 0)
            {
                return ResponseBuilder.Create<ConsumeRecordResponseModel>(ClientCode.DataIsNull);
            }

            result.Code = 1;

            result.Data = new ConsumeRecordResponseModel
            {
                Count = response.Data.Count,
                PagingID = response.Data.PagingID,
                ConsumeRecordList = response.Data.ConsBonusDetailList.Select(t => new ConsumeRecordModel
                {
                    TransID = t.TradeNo,
                    Mobile = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, t.Mobile),
                    McShopID = t.ShopID.HasValue ? t.ShopID.Value : 0,
                    CrmShopID = t.ShopCode,
                    TradeSerialNo = t.TradeSerialNo,
                    PosID = t.DeviceID,
                    TradeTime = t.TradeTime,
                    Amount = t.Amount,
                    Score = t.Bonus,
                    ReturnAmount = t.RealAmount,
                }).ToList()
            };

            return result;
        }

        /// <summary>
        /// 通过OpenUserID查询消费记录 单日2800次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeRecordsByOpenUserIDResponseModel>> GetConsumeRecordsByOpenUserID(CheckAPIAuthority basicInfo, long userID, ConsumeRecordsByOpenUserIDParam param)
        {
            var result = new APIResponse<ConsumeRecordsByOpenUserIDResponseModel>();

            if (basicInfo.MallID <= 0)
                return ResponseBuilder.Create<ConsumeRecordsByOpenUserIDResponseModel>(ClientCode.ParamsError);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonusListAsync(
            new ClientUser.Service.ContractModel.GetConsumeBonusModelRequest
            {
                MallID = basicInfo.MallID,
                ConsumeStartTime = param.StartTime,
                ConsumeEndTime = param.EndTime,
                UserID = userID,
                PagingID = param.PagingID,
                PageSize = param.PageSize,
            });

            if (response.Code != (int)ClientCode.Success)
                return ResponseBuilder.Create<ConsumeRecordsByOpenUserIDResponseModel>(ClientCode.Fail);

            if (response.Data == null || response.Data.ConsBonusDetailList == null || response.Data.ConsBonusDetailList.Count == 0)
            {
                return ResponseBuilder.Create<ConsumeRecordsByOpenUserIDResponseModel>(ClientCode.DataIsNull);
            }

            result.Code = 1;

            result.Data = new ConsumeRecordsByOpenUserIDResponseModel
            {
                Count = response.Data.Count,
                PagingID = response.Data.PagingID,
                ConsumeList = response.Data.ConsBonusDetailList.Select(t => new ConsumeInfoModel
                {
                    ShopName = t.ShopName,
                    McShopID = t.ShopID.HasValue ? t.ShopID.Value : 0,
                    CrmShopID = t.ShopCode,
                    TradeSerialNo = t.TradeSerialNo,
                    TradeTime = t.TradeTime,
                    Amount = t.Amount,
                }).ToList()
            };

            return result;
        }

        #endregion

        #region 查询消费数据是否参与消费积分或满赠

        /// <summary>
        /// 查询消费数据是否参与消费积分或满赠 单日166
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeOrderCheckModel>> ConsumeCheck(CheckAPIAuthority basicInfo,long shopID, ConsumeOrderCheckParam param)
        {
            var result = new APIResponse<ConsumeOrderCheckModel>();

            //调用接口
            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckIsConsBonusOrFullGiftAsync(
            new ClientUser.Service.ContractModel.ConsBonusFullGiftRequest
            {
                SerialNumberWeak = new ClientUser.Service.ContractModel.SerialNumberWeak
                {
                    MallID = basicInfo.MallID,
                    ShopID = shopID,
                    ShopCode = shopID == 0 ? param.CrmShopID : string.Empty,
                    Amount =param.Amount,
                    TradeTime=param.TradeTime,
                    DeviceID=param.PosID
                 }
            });


            if (response.Code != (int)ClientCode.Success || response.Data == null)
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            //成功
            result.Code = (int)ClientCode.Success;
            result.Data = new ConsumeOrderCheckModel
            {
                HasScore= response.Data.IsConsBonus,
                ConsumeScore= (response.Data.IsConsBonus==false || response.Data.ConsumeBonus==null)?null:new ConsumeScoreModel
                {
                    MallCardNo= response.Data.ConsumeBonus.CardNo,
                    Mobile = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, response.Data.ConsumeBonus.Mobile),
                    McShopID = response.Data.ConsumeBonus.ShopID,
                    CrmShopID = response.Data.ConsumeBonus.ShopCode,
                    TradeTime = response.Data.ConsumeBonus.TradeTime,
                    Score = response.Data.ConsumeBonus.Bonus,
                    Amount = response.Data.ConsumeBonus.Amount,
                    ReturnAmount = response.Data.ConsumeBonus.RealAmount,
                    ReturnScore = response.Data.ConsumeBonus.RealBonus
                },
                HasGift = response.Data.IsFullGift
            };
            result.Message = "成功";

            return result;
        }

        #endregion

        #region 查询消费是否参与IMS满赠

        /// <summary>
        /// 查询消费是否参与IMS满赠
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeCheckIMSResponseModel>> ConsumeCheckIMS(CheckAPIAuthority basicInfo, long shopID, ConsumeCheckIMSParam param)
        {
            var result = new APIResponse<ConsumeCheckIMSResponseModel>();

            //取消费记录
            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckIsConsBonusOrFullGiftAsync(
            new ClientUser.Service.ContractModel.ConsBonusFullGiftRequest
            {
                SerialNumberWeak = new ClientUser.Service.ContractModel.SerialNumberWeak
                {
                    MallID = basicInfo.MallID,
                    ShopID = shopID,
                    ShopCode = shopID == 0 ? param.CrmShopID : string.Empty,
                    Amount = param.Amount,
                    TradeTime = param.TradeTime,
                    DeviceID = param.PosID
                }
            });


            if (response.Code != (int)ClientCode.Success || response.Data == null)
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            } else if (string.IsNullOrEmpty(response.Data.ConsumeBonus.TradeID)) {
                result.Code = 0;
                result.Message = "没有查询到消费记录";
                return result;
            }

            //调用接口
            var getConsumeRecordsResponse = new Mc.IMS.Service.ContractModel.GetConsumeRecordsResponse_Origin();
            try
            {
                getConsumeRecordsResponse = Mc.IMS.Client.ServiceClient.GetInstance.GetConsumeRecordsNoUserID(new Mc.IMS.Service.ContractModel.GetConsumeRecordsRequest
                {
                    TradeID = response.Data.ConsumeBonus.TradeID,
                    MallId = basicInfo.MallID
                });
            }
            catch (Exception e) {
            }


            if (getConsumeRecordsResponse.Code != (int)ClientCode.Success || getConsumeRecordsResponse.list == null)
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            //成功
            result.Code = (int)ClientCode.Success;
            result.Data = new ConsumeCheckIMSResponseModel
            {
                HasImsFullGift = getConsumeRecordsResponse.totalCount>0 ?true:false,
                ImsFullGiftData = getConsumeRecordsResponse.list.Select( t => new ImsFullGiftModel
                {
                    PlanId = t.PlanId,
                    PlanName = t.PlanName,
                    EventType = t.EventType,
                    Bonus = t.Bonus,
                    Coupons = t.Coupons,
                    LotteryChance = t.LotteryChance,
   
                }).ToList()
            };
            result.Message = "成功";

            return result;
        }

        #endregion


        #region 执行退货（退积分）

        /// <summary>
        /// 执行退货（退积分）单日16万
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeOrderExecuteModel>> Execute(CheckAPIAuthority basicInfo, long shopID, ConsumeOrderExecuteParam param)
        {
            var result = new APIResponse<ConsumeOrderExecuteModel>();

            var app = await appRepAsync.GetByAppID(basicInfo.AppID);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(
            new ClientUser.Service.ContractModel.ReturnConsumeForOpenRequest
            {
                SerialNumberWeak = new ClientUser.Service.ContractModel.SerialNumberWeak
                {
                    MallID = basicInfo.MallID,
                    ShopID = shopID,
                    ShopCode = shopID == 0 ? param.CrmShopID : string.Empty,
                    Amount = param.Amount,
                    TradeTime = param.TradeTime,
                    DeviceID = param.PosID,
                    TradeSerialNo = param.TradeSerialNo
                },
                ReturnSerialNo = param.ReturnTradeID,
                ReturnAmount = param.ReturnAmount,
                Channel = ReturnChannelType.OpenInterface,
                ThirdPartyID = basicInfo.AppID,
                ThirdPartyName = app == null ? string.Empty : app.Name,
                IsAmountDifference = false,
                IsCheckFullGift = param.IsCheckFullGift,
                IsReturnMA = param.IsReturnMA,
                ConsumePayList = param.ConsumePayList
            });


            if (response.Code == (int)ClientCode.BonusNeedDifference)
            {
                result.Code = (int)ClientCode.BonusNeedDifference;
                result.Message = ClientCode.BonusNeedDifference.Description();
                return result;
            }
            if (response.Code == (int)ClientCode.ConBonusExistFullGift)
            {
                result.Code = (int)ClientCode.ConBonusExistFullGift;
                result.Message = ClientCode.ConBonusExistFullGift.Description();
                return result;
            }

            if (response.Code != (int)ClientCode.Success || response.Data==null)
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            //成功
            result.Code = (int)ClientCode.Success;
            result.Data = new ConsumeOrderExecuteModel
            {
                //McReturnID= response.Data.CurrentReturnID,
                ReturnScore=response.Data.RealBonus,
                //DifferentScore=response.Data.BonusDifference
            };
            result.Message = "成功";

            return result;
        }

        #endregion

        #region 退货退积分预计算接口）

        /// <summary>
        /// 退货退积分预计算接口 单日292次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeOrderExecuteModel>> PreCalculate(CheckAPIAuthority basicInfo, long shopID, ConsumeOrderExecuteParam param)
        {
            var result = new APIResponse<ConsumeOrderExecuteModel>();

            var app = await appRepAsync.GetByAppID(basicInfo.AppID);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(
            new ClientUser.Service.ContractModel.ReturnConsumeForOpenRequest
            {
                SerialNumberWeak = new ClientUser.Service.ContractModel.SerialNumberWeak
                {
                    MallID = basicInfo.MallID,
                    ShopID = shopID,
                    ShopCode = shopID == 0 ? param.CrmShopID : string.Empty,
                    Amount = param.Amount,
                    TradeTime = param.TradeTime,
                    DeviceID = param.PosID,
                    TradeSerialNo = param.TradeSerialNo
                },
                ReturnSerialNo = param.ReturnTradeID,
                ReturnAmount = param.ReturnAmount,
                Channel = ReturnChannelType.OpenInterface,
                ThirdPartyID = basicInfo.AppID,
                ThirdPartyName = app == null ? string.Empty : app.Name,
                IsAmountDifference = false,
                IsOnlyCheck = true,
                IsCheckFullGift = param.IsCheckFullGift,
                ConsumePayList = param.ConsumePayList
            });


            if (response.Code == (int)ClientCode.BonusNeedDifference)
            {
                result.Code = (int)ClientCode.BonusNeedDifference;
                result.Message = ClientCode.BonusNeedDifference.Description();
                result.Data = new ConsumeOrderExecuteModel
                {
                    DifferentScore = response.Data.BonusDifference,
                };
                return result;
            }
            if (response.Code == (int)ClientCode.ConBonusExistFullGift)
            {
                result.Code = (int)ClientCode.ConBonusExistFullGift;
                result.Message = ClientCode.ConBonusExistFullGift.Description();
                return result;
            }

            if (response.Code != (int)ClientCode.Success || response.Data == null)
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            //成功
            result.Code = (int)ClientCode.Success;
            result.Data = new ConsumeOrderExecuteModel
            {
                ReturnScore = response.Data.RealBonus,
            };
            result.Message = "成功";

            return result;
        }

        #endregion

    }

}
