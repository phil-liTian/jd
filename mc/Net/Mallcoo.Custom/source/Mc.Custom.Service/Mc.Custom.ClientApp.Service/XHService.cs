using Mc.Custom.ClientApp.Service.ContractModel.XH;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;
using Mallcoo.MVip.InterfaceHttpEntity.XingHe_CZK;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.NXYXC;
using Mc.PayCenter.Protocol.Responses;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Client;
using Mc.Custom.ClientApp.Service.ContractModel.YDG;
using Senparc.NeuChar.NeuralSystems;
using System.Web.Services.Description;
using Mc.Custom.ClientApp.Service.ContractModel;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 星河集团
    /// </summary>
    public class XHService
    {
        private static readonly string LockStockRedisKey = "XH_PayOrderCardConsume:_{0}_{1}";

        public async static Task<GetVipSalesTotalBonusResponse> GetVipSalesTotalBonus(GetVipSalesTotalBonusRequest request)
        {
            var result = new GetVipSalesTotalBonusResponse();
            var vipInfoResponse = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetVipSalesTotalBonus",
                Args = new List<string> { request.CardNO, request.StartDate, request.EndDate }
            })).ConfigureAwait(false);
            if (vipInfoResponse.Code != 1)
            {
                result.Code = 0;
                result.Message = vipInfoResponse.Message;
                return result;
            }
            var vipInfo = JsonConvert.DeserializeObject<VipSalesTotalBonusModel>(vipInfoResponse.Data);
            result.Data = vipInfo;
            return result;
        }

        public async static Task<GetUserInfoResponse> GetUserInfo(GetUserInfoRequest request)
        {
            var result = new GetUserInfoResponse();
            var userInfoResult = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (userInfoResult.Code != 1)
            {
                result.Code = 0;
                result.Message = userInfoResult.Message;
                return result;
            }
            result.Data = new UserInfoModel()
            {
                UserName = userInfoResult.Data.UserName
            };
            var cardInfoResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true,
            });
            if (cardInfoResult.Code != 1)
            {
                result.Code = 0;
                result.Message = cardInfoResult.Message;
            }
            if (cardInfoResult.Data != null)
            {
                result.Data.Bonus = cardInfoResult.Data.Bonus;
                result.Data.CardNo = cardInfoResult.Data.CardNo;
                result.Data.CardLevel = cardInfoResult.Data.CardLevel;
                result.Data.CardTitle = cardInfoResult.Data.CardTitle;
                result.Data.RefID = cardInfoResult.Data.RefID;
                result.Data.Mobile = cardInfoResult.Data.Mobile;
                result.Data.SyncState = cardInfoResult.Data.SyncState;
            }
            return result;
        }


        /// <summary>
        /// 支付订单信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<GetPayOrderInfoResponse> GetPayOrderInfo(GetPayOrderInfoRequest request)
        {
            if (string.IsNullOrEmpty(request.OrderNo))
            {
                return new GetPayOrderInfoResponse()
                {
                    Code = -2,
                    Message = "参数异常"
                };
            }

            var result = await APIClientV3.GetInstance(HttpClientServiceName.Customv3_Service).DoPost<GetPayOrderInfoRequest, ContractModel.ResponseModel<GetPayOrderInfoModelResponse>>("XingHe/GetPayOrderInfo", new GetPayOrderInfoRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                OrderNo = request.OrderNo
            });

            if (result.Code == 1 && result.Data != null)
            {
                if (result.Data.bizCode == 1)
                {
                    return new GetPayOrderInfoResponse()
                    {
                        Code = 1,
                        Data = result.Data.data
                    };
                }else
                {
                    return new GetPayOrderInfoResponse()
                    {
                        Code = result.Data.bizCode,
                        Message = result.Data.msg
                    };
                }

            }
            else
            {
                return new GetPayOrderInfoResponse()
                {
                    Code = 0,
                    Message = result.Message
                };
            }

        }


        /// <summary>
        /// 密码设置信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ResponseModel<bool>> HasPaymentPassword(GetPayOrderInfoRequest request)
        {

            var result = await APIClientV3.GetInstance(HttpClientServiceName.Customv3_Service).DoPost<GetPayOrderInfoRequest, ContractModel.ResponseModel<PayOrderCardConsumeResponse>>("XingHe/HasPaymentPassword", new GetPayOrderInfoRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID,
            });

            if (result.Code == 1 && result.Data.bizCode == 1)
            {
                return new ResponseModel<bool>()
                {
                    Code = 1,
                    Data = true
                };
            }
            else
            {
                return new ResponseModel<bool>()
                {
                    Code = 0,
                    Message = result.Data.msg
                };
            }
        }


        /// <summary>
        /// 支付订单 扣款接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ResponseModel<bool>> PayOrderCardConsume(PayOrderCardConsumeRequest request)
        {
            if (string.IsNullOrEmpty(request.OrderNo) || string.IsNullOrEmpty(request.OrderTime) || request.CardNoList == null || request.CardNoList.Count == 0)
            {
                return new ResponseModel<bool>()
                {
                    Code = -2,
                    Message = "参数异常"
                };
            }


            string redisKey = string.Format(LockStockRedisKey, request.MallID, request.OrderNo);
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, request.OrderNo, TimeSpan.FromSeconds(5));
            var startTime = DateTime.Now;
            while (!isLock)//未获取锁
            {
                isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, request.OrderNo, TimeSpan.FromSeconds(5));
                if (!isLock && DateTime.Now.Subtract(startTime).TotalSeconds > 3)
                    return new ResponseModel<bool>
                    {
                        Code = -1,
                        Message = "请求失败,请重试",
                    };
            }

            try
            {

                var result = await APIClientV3.GetInstance(HttpClientServiceName.Customv3_Service).DoPost<PayOrderCardConsumeRequest, ContractModel.ResponseModel<PayOrderCardConsumeResponse>>("XingHe/PayOrderCardConsume", new PayOrderCardConsumeRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    OrderNo = request.OrderNo,
                    OrderTime = request.OrderTime,
                    OrderPwd = request.OrderPwd,
                    Version = request.Version,
                    CardNoList = request.CardNoList
                });

                if (result.Code == 1 && result.Data.bizCode == 1)
                {
                    return new ResponseModel<bool>()
                    {
                        Code = 1,
                        Data = true
                    };
                }
                else
                {
                    return new ResponseModel<bool>()
                    {
                        Code = 0,
                        Message = result.Data.msg
                    };
                }
            }
            finally
            {
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(redisKey, request.OrderNo);
            }

        }
        public async static Task<ResponseModel<string>> GetPayConfig(GetUserInfoRequest request)
        {
            var result = await APIClientV3.GetInstance(HttpClientServiceName.Customv3_Service).DoPost<GetPayConfigRequest, ContractModel.ResponseModel<GetPayConfigResponse>>("XingHe/ShoppingCardConfig", new GetPayConfigRequest()
            {
                MallID = request.MallID,
                type = 3
            });
            if (result.Code == 1 && result.Data.bizCode == 1)
            {
                return new ResponseModel<string>()
                {
                    Code = 1,
                    Data = result.Data.data
                };
            }
            else
            {
                return new ResponseModel<string>()
                {
                    Code = 0,
                    Message = result.Data.msg
                };
            }

        }
    }
}
