using EmitMapper;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.Article;
using Mc.Custom.ClientApp.Repository.Parking;
using Mc.Custom.ClientApp.Repository.XC;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.NoPlateCar;
using Mc.Custom.ClientApp.Service.ContractModel.SHHQGModel;
using Mc.Custom.ClientApp.Service.ContractModel.XC;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY.CMember;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY.Model;
using Mc.Custom.ClientApp.Service.MQBusiness.WuYue.CMember;
using Mc.Custom.ClientApp.Service.SSO;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Custom.ClientApp.Service.ZoINa;
using Mc.Custom.ClientApp.Service.ZZW;
using Mc.Custom.Code;
using Mc.Custom.Entity;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.HGY;
using Mc.Custom.Entity.Mall;
using Mc.Custom.Entity.QRNavigator;
using Mc.Custom.Entity.XC;
using Mc.Custom.Enum.XC;
using Mc.Custom.Extensions;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class XCWYService : BaseBusiness
    {
        private static string ZCDesKey = "D~p_(&%K";
        ApplyConfigRepo applyConfigRepo => RepositoryContainer.Resolve<ApplyConfigRepo>();

        ApplyMessageRepo applyMessageRepo => RepositoryContainer.Resolve<ApplyMessageRepo>();

        QRNavigatorRepo qrNavRepo => RepositoryContainer.Resolve<QRNavigatorRepo>();
        GenPlateNoRepo genPlateNoRepo => RepositoryContainer.Resolve<GenPlateNoRepo>();

        NoPlateNoRecordRepo noPlateNoRecordRepo => RepositoryContainer.Resolve<NoPlateNoRecordRepo>();
        MLong_CustomRepostory<CustomMallPinYin> mallPinYinRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomMallPinYin>>();
        MLong_CustomRepostory<WYHomeCustom> HomeCustomRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<WYHomeCustom>>();
        MLong_CustomRepostory<WYHotSearchCustom> HotSearchRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<WYHotSearchCustom>>();
        MString_CustomRepostory<WYSearchHis> SearchHisRepostory => RepositoryContainer.Resolve<MString_CustomRepostory<WYSearchHis>>();
        MLong_CustomRepostory<WYSelectionCustom> WYSelectionCustomRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<WYSelectionCustom>>();
        MLong_CustomRepostory<UserCoupon> userCouponRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<UserCoupon>>();
        MLong_CustomRepostory<MarketingProductRelatedCoupon> marketingProductRelatedCouponRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<MarketingProductRelatedCoupon>>();
        MLong_CustomRepostory<XCWYMonthConsume> monthConsumeBill => RepositoryContainer.Resolve<MLong_CustomRepostory<XCWYMonthConsume>>();
        CustomMemberRightsRepo focusPhotosRepo => RepositoryContainer.Resolve<CustomMemberRightsRepo>();

        XCMPSinglePointAuthRepo mpSinglePointAuthRepo => RepositoryContainer.Resolve<XCMPSinglePointAuthRepo>();
        private MLong_CustomRepostory<TradeRecord> tradeRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<TradeRecord>>();

        private static RedisCacheService redisCacheService = new RedisCacheService();

        private Lazy<ParkingService> ParkingService = new Lazy<ParkingService>();

        MLong_CustomRepostory<UserCouponSyncLog> userCouponSyncLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<UserCouponSyncLog>>();

        PreExitRecordRepo preExitRecordRepo => RepositoryContainer.Resolve<PreExitRecordRepo>();

        /// <summary>
        /// 无牌车入场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> UnlicensedCarInOrOut(NoCarNotifyRequest request)
        {
            if (string.IsNullOrEmpty(request.OpenID))
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请在微信或支付宝下使用该功能!"
                };
            }
            if (string.IsNullOrEmpty(request.ParkCode))
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "无效的车场ID,请检查二维码!"
                };
            }

            // 处理并发
            var notify_key = string.Format("NoCarNotify:{0}{1}{2}{3}", request.OpenID, request.ParkCode, request.DeviceId, request.Type);
            var isNotifyed = await redisCacheService.GetAsync<bool>(notify_key);
            if (isNotifyed)
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请求处理中!"
                };
            }
            await redisCacheService.SetAsync<bool>(notify_key, true, TimeSpan.FromMinutes(1));
            try
            {
                await redisCacheService.SetAsync<bool>(notify_key, true, TimeSpan.FromMinutes(1));
                var parkRes = await Mc.Park.Client.APIClient.GetInstance.GetParkIDAsync(new Park.Service.ContractModel.GetParkIDRequest
                {
                    MallID = request.MallID,
                    ParkCode = request.ParkCode
                });
                if (parkRes.Code != 1)
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = "请先配置停车场编号!"
                    };
                }

                if (request.Supplier == "kt3")
                {
                    return await UnlicensedCarInOut_KT3(request, parkRes.Data);
                }
                else if (request.Supplier == "hk")
                {
                    // 海康逻辑
                    return await HKNoCarNotify(request, parkRes.Data, notify_key);

                }
                else if (request.Supplier == "ydt")
                {
                    // 一点停定制逻辑
                    return await YDTNoCarNotify(request, parkRes.Data, notify_key);
                }
                else if (request.Supplier == "fs")
                {
                    // 富士定制逻辑
                    return await FSE8NoCarNotify(request, parkRes.Data, notify_key);
                }
                else if (request.Supplier == "fse7")
                {
                    // 富士E7定制逻辑
                    return await FSE7NoCarNotify(request, parkRes.Data, notify_key);
                }
                else if (request.Supplier == "lsgw")
                {
                    // 蓝色港湾逻辑(猫酷生成虚拟车牌号)
                    return await LSGWNoCarNotify(request, parkRes.Data, notify_key);
                }
                else if (request.Supplier == "lf")
                {
                    // 立方逻辑
                    return await LFNoCarNotify(request, parkRes.Data, notify_key);
                }
            }
            catch { }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
            return new NoCarNotifyResponse
            {
                Code = 0,
                Message = "暂不支持!"
            };
        }


        /// <summary>
        /// 无牌车出入场-科拓
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> UnlicensedCarInOut_KT3(NoCarNotifyRequest request,
            long parkId)
        {
            var method = "";
            var param = "";
            // 车牌号修改成18位
            var plateNo = request.OpenID;
            if (request.OpenID.Length > 18)
            {
                plateNo = request.OpenID.Substring(request.OpenID.Length - 18, 18);
            }
            #region 科拓V3无牌车
            if (request.Type == 1)
            {
                method = "UnlicensedCarScanEnter";
                param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanEnterModel
                {
                    EnterCode = request.DeviceId,
                    OpenId = plateNo,
                    ParkId = request.ParkCode
                });
            }
            else if (request.Type == 2)
            {
                var outRecord = new NoPlateNoRecord
                {
                    MallID = request.MallID,
                    CreateTime = DateTime.Now,
                    NoCarStatus = (NoCarStatus)request.Type,
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Supplier = request.Supplier,
                    OpenID = request.OpenID,
                    NickName = "",
                    NoCarOutStatus = NoCarOutStatus.In,
                    DeviceId = request.DeviceId,
                    VirtualCar = new VirtualCar
                    {
                        Plate = plateNo,
                        licenseType = 2
                    },
                };

                // 查询此时匝道车牌号
                var currentCarRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetCarInfo",
                    Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(new ScanExitModel
                    {
                        ExitCode = request.DeviceId,
                        ParkId = request.ParkCode
                    }) }
                })).ConfigureAwait(false);
                if (currentCarRes.Code == 1)
                {
                    var realTimePlate = currentCarRes.Data.ToObject<RealTimePlate>();
                    if (realTimePlate != null && !string.IsNullOrEmpty(realTimePlate.PlateNo))
                    {
                        // 是否包含省份
                        var pss = new List<string> { "京", "沪","津","渝","鲁","冀","鄂","黑","苏","浙","皖",
                            "闽","赣","豫","粤","桂","琼","晋","蒙","辽","吉","云","藏","陕","甘",
                            "青","宁","湘","川","贵","新","港","澳","台" };
                        if (pss.Any(e => realTimePlate.PlateNo.Contains(e)))
                        {
                            // 有牌车
                            outRecord.VirtualCar = new VirtualCar
                            {
                                licenseType = 1,
                                Plate = realTimePlate.PlateNo
                            };
                        }
                    }
                }

                var retModel = new VirtualCarModel
                {
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Plate = outRecord.VirtualCar.Plate,
                    LicenseType = outRecord.VirtualCar.licenseType,
                    IsFree = false
                };

                // 出场信息
                await noPlateNoRecordRepo.InsertAsync(outRecord);

                // 查询费用是否为0元,0元自动出场
                var currentFeeRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetChargeCost",
                    Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(new ScanEnterModel
                    {
                        EnterCode = request.DeviceId,
                        CardNo = outRecord.VirtualCar.Plate,
                        OpenId = outRecord.OpenID,
                        ParkId = request.ParkCode
                    }) }
                })).ConfigureAwait(false);
                if (currentFeeRes.Code == 1)
                {
                    var currFeePlate = currentFeeRes.Data.ToObject<CurrentParkFee>();
                    // 代缴费用修改
                    if (currFeePlate != null && currFeePlate.TotalAmount == 0)
                    {
                        // 有牌车
                        retModel.IsFree = true;
                        // 直接出场
                        await UnlicensedCarRealOut_KT3(outRecord.MallID, outRecord.VirtualCar.Plate);
                    }
                }
                else
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = currentFeeRes.Message
                    };
                }


                return new NoCarNotifyResponse
                {
                    Code = 1,
                    Data = retModel
                };
            }
            #endregion

            if (string.IsNullOrEmpty(method))
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "当前商场不支持无牌车"
                };
            }
            var notifyRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = method,
                Args = new List<string> { param }
            })).ConfigureAwait(false);

            if (notifyRes.Code != 1)
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = notifyRes.Message
                };
            }

            var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
            {
                MallID = request.MallID,
                OpenID = request.OpenID
            });
            var nickName = "";
            if (wxUser.Code == 1)
            {
                nickName = wxUser.Data.NickName;
            }

            var virtualCar = notifyRes.Data.ToObject<NoPlateCarModel>();

            // 进场or出场
            await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
            {
                MallID = request.MallID,
                CreateTime = DateTime.Now,
                NoCarStatus = (NoCarStatus)request.Type,
                ParkID = parkId,
                ParkCode = request.ParkCode,
                Supplier = request.Supplier,
                OpenID = request.OpenID,
                NickName = nickName,
                VirtualCar = new VirtualCar
                {
                    Plate = virtualCar.PlateNo
                },
            });

            return new NoCarNotifyResponse
            {
                Code = 1,
                Data = new VirtualCarModel
                {
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Plate = virtualCar.PlateNo
                }
            };
        }

        /// <summary>
        /// 无牌车触发抬杆-科拓
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> UnlicensedCarRealOut_KT3(long mallID, string plateNo)
        {
            var lastOut = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == mallID
                        && e.VirtualCar.Plate == plateNo
                        && e.NoCarStatus == NoCarStatus.ComeOut
                        && e.NoCarOutStatus == NoCarOutStatus.In), sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));
            if (lastOut == null)
            {
                return new MQNoResultResponse { Code = 0, Message = "无待出场的无牌车" };
            }

            if (lastOut.VirtualCar.licenseType == 1)
            {
                return new MQNoResultResponse { Code = 0, Message = "不支持有牌车出场" };
            }

            var outRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = mallID,
                Method = "UnlicensedCarScanExit",
                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(new ScanEnterModel
                    {
                        EnterCode = lastOut.DeviceId,
                        OpenId = lastOut.VirtualCar.Plate,
                        ParkId = lastOut.ParkCode
                    }) }
            })).ConfigureAwait(false);
            if (outRes.Code == 1)
            {
                lastOut.NoCarOutStatus = NoCarOutStatus.Out;
                await noPlateNoRecordRepo.UpdateOneAsync(e => e.ID == lastOut.ID, lastOut);
                return new MQNoResultResponse { Code = 1 };
            }
            return new MQNoResultResponse { Code = 0, Message = "出场失败:" + outRes.Message };
        }


        #region 报名配置
        /// <summary>
        /// 获取报名配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        public async Task<ApplyConfigResponse> GetApplyConfigByMallID(ApplyRequest request)
        {
            var res = new ApplyConfigResponse();

            // 数据
            var data = await applyConfigRepo.GetApplyConfigByMallID(request.MallID, request.AID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<ApplyConfig, ApplyConfigModel>().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }

        /// <summary>
        /// 活动终止
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> MarketingProductEventEndNotice(MarketingProductEventEndNoticeRequest request)
        {
            await marketingProductRelatedCouponRepostory.UpdateManyAsync(e => e.PrjMainID == request.MainPrjID && request.ProductIDs.Contains(e.ProductID),
                Builders<MarketingProductRelatedCoupon>.Update.Set(e => e.Status, Mall.Enum.Status.Deleted));
            return new ResponseModel { };
        }

        #endregion

        #region 报名信息
        public async Task<ApplyResponse> GetApplyMessage(ApplyRequest request)
        {
            var res = new ApplyResponse();
            res.Data = new ApplyModel();

            // 数据
            var data = await applyConfigRepo.GetApplyConfigByMallID(request.MallID, request.AID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data.applyConfig = ObjectMapperManager.DefaultInstance.GetMapper<ApplyConfig, ApplyConfigModel>().Map(data);

            var datares = await applyMessageRepo.GetLastApplyMessage(request.MallID, request.UserID, request.AID);
            if (datares != null && datares.Count > 0)
            {
                var model = datares[0];

                var resdata = ObjectMapperManager.DefaultInstance.GetMapper<ApplyMessage, ApplyMessageModel>().Map(model);

                if (DateTime.Compare(DateTime.Today, model.CreateTime) <= 0)
                {
                    //当天已经参加过报名
                    resdata.isApply = true;
                }
                else
                {
                    //当天还没有参加过报名
                    resdata.isApply = false;
                }

                res.Data.applyMessage = resdata;
            }
            else
            {
                //未参加过报名

            }
            res.Code = 1;
            return res;

        }

        public async Task<ApplyMessageResponse> SaveApplyMessage(SaveApplyRequest request)
        {
            var res = new ApplyMessageResponse();

            var datares = await applyMessageRepo.GetApplyMessage(request.MallID, request.UserID);
            if (datares != null)
            {
                res.Code = 0;
                res.Message = "当天已参加过报名";
                return res;
            }

            if (request.IsUpdateUser)
            {//更新用户信息
                var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
                {
                    UserInfo = $"{{\"UserName\":\"{request.UserName}\",\"Gender\":\"{request.Gender}\",\"Birthday\":\"{request.Birthday}\",\"UpdateTime\":\"{DateTime.Now}\"}}",
                    UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                    {
                        MallID = request.MallID,
                        ID = request.UserID,
                        BusinessSourceID = request.BusinessSourceID,
                        BusinessSourceData = request.BusinessSourceData
                    }
                };
                var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);
                if (userResponse.Code != 1)
                {//更新用户信息失败
                    res.Code = userResponse.Code;
                    res.Message = userResponse.Message;
                    return res;

                }

                var memberResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.AddMemberTagRequest
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    MemberTagIDList = request.MemberTagIDs
                });
                if (memberResponse.Code != 1)
                {//更新会员标签失败
                    res.Code = memberResponse.Code;
                    res.Message = memberResponse.Message;
                    return res;

                }


            }

            //赠送游戏机会
            //抽奖服务(lottery.service.mallcoo.cn)已下线，赠送游戏机会已失效，但不阻断报名流程
            //var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
            //{
            //    BiID = long.Parse(request.GameID),
            //    ChanceType = Lottery.Enum.ChanceType.Largess,
            //    Count = 1,
            //    MallID = request.MallID,
            //    UserID = request.UserID
            //});

            //if (lotteryRes.Code != Lottery.Enum.Code.Success)
            //{
            //    res.Code = 0;
            //    res.Message = "赠送游戏机会失败";
            //    return res;
            //}



            var data = ObjectMapperManager.DefaultInstance.GetMapper<SaveApplyRequest, ApplyMessage>().Map(request);
            data.CreateTime = DateTime.Now;
            var applyRes = await applyMessageRepo.Add(data);

            res.Code = 1;
            res.Message = "报名成功";
            return res;

        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> RewardGames(ApplyRequest request)
        {

            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel();

            //抽奖服务(lottery.service.mallcoo.cn)已下线，赠送游戏机会已失效，直接返回失败
            //var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
            //{
            //    BiID = long.Parse(request.GameID),
            //    ChanceType = Lottery.Enum.ChanceType.Largess,
            //    Count = 1,
            //    MallID = request.MallID,
            //    UserID = request.UserID
            //});

            //if (lotteryRes.Code == Lottery.Enum.Code.Success)
            //{
            //    res.Code = 1;
            //    res.Message = lotteryRes.Message;
            //    return res;
            //}

            res.Code = 0;
            res.Message = "抽奖服务已下线";
            return res;

        }


        #endregion

        #region 无车牌进出场
        /// <summary>
        /// 无车牌进出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> NoCarNotify(NoCarNotifyRequest request)
        {
            if (string.IsNullOrEmpty(request.OpenID))
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请在微信或支付宝下使用该功能!"
                };
            }
            if (string.IsNullOrEmpty(request.ParkCode))
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "无效的车场ID,请检查二维码!"
                };
            }
            var parkRes = await Mc.Park.Client.APIClient.GetInstance.GetParkIDAsync(new Park.Service.ContractModel.GetParkIDRequest
            {
                MallID = request.MallID,
                ParkCode = request.ParkCode
            });
            if (parkRes.Code != 1)
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请先配置停车场编号!"
                };
            }

            // 处理并发
            var notify_key = string.Format("NoCarNotify:{0}{1}{2}{3}", request.OpenID, request.ParkCode, request.DeviceId, request.Type);
            var isNotifyed = await redisCacheService.GetAsync<bool>(notify_key);
            if (isNotifyed)
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请求处理中!"
                };
            }
            await redisCacheService.SetAsync<bool>(notify_key, true, TimeSpan.FromMinutes(1));
            var method = "NoCarNotify";
            if (request.Supplier == "pk")
            {
                method = "NoCarNotify";
            }
            else if (request.Supplier == "kt")
            {
                method = "KtNoCarNotify";
            }
            else if (request.Supplier == "xlb")
            {
                method = "SLTNoCarNotify";
            }
            else if (request.Supplier == "mp")
            {
                // 猫扑逻辑
                return await MPNoCarNotify(request, parkRes.Data, notify_key);
            }
            else if (request.Supplier == "hr")
            {
                // 华睿智兴
                return await HRZXNoCarNotify(request, parkRes.Data, notify_key);
            }
            else if (request.Supplier == "jh")
            {
                // 济辉定制逻辑
                return await JHNoCarNotify(request, parkRes.Data, notify_key);
            }
            else
            {
                // 其余无牌车单独处理
                return await StandardNoCarNotify(request, parkRes.Data, notify_key);
            }
            var notifyRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID == 10008 ? 11100 : request.MallID,
                Method = method,
                Args = new List<string> { request.OpenID, request.ParkCode, request.DeviceId, request.Building }
            })).ConfigureAwait(false);

            if (notifyRes.Code != 1)
            {
                await redisCacheService.RemoveAsync(notify_key);
                // 取五分钟内最新的一次
                if (request.Type == 2)
                {
                    var lastOut = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.MallID
                        && e.OpenID == request.OpenID
                        && e.ParkCode == request.ParkCode
                        && e.NoCarStatus == NoCarStatus.ComeOut
                        && e.CreateTime > DateTime.Now.AddMinutes(-5)), sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));
                    if (lastOut != null)
                    {
                        return new NoCarNotifyResponse
                        {
                            Code = 1,
                            Data = new VirtualCarModel
                            {
                                ParkID = lastOut.ParkID,
                                ParkCode = lastOut.ParkCode,
                                Plate = lastOut.VirtualCar.Plate,
                                RecordID = lastOut.VirtualCar.RecordID,
                                RecordTime = lastOut.VirtualCar.RecordTime
                            }
                        };
                    }
                }

                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = notifyRes.Message
                };
            }

            var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
            {
                MallID = request.MallID,
                OpenID = request.OpenID
            });
            var nickName = "";
            if (wxUser.Code == 1)
            {
                nickName = wxUser.Data.NickName;
            }

            var virtualCar = notifyRes.Data.ToObject<VirtualCar>();

            // 进场or出场
            await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
            {
                MallID = request.MallID,
                CreateTime = DateTime.Now,
                NoCarStatus = (NoCarStatus)request.Type,
                ParkID = parkRes.Data,
                ParkCode = request.ParkCode,
                Supplier = request.Supplier,
                OpenID = request.OpenID,
                NickName = nickName,
                VirtualCar = virtualCar,
            });
            await redisCacheService.RemoveAsync(notify_key);

            return new NoCarNotifyResponse
            {
                Code = 1,
                Data = new VirtualCarModel
                {
                    ParkID = parkRes.Data,
                    ParkCode = request.ParkCode,
                    Plate = virtualCar.Plate,
                    RecordID = virtualCar.RecordID,
                    RecordTime = virtualCar.RecordTime,
                    IsFree = (request.Supplier == "kt" && virtualCar.amount == 0)
                }
            };
        }


        /// <summary>
        /// 登陆后的无牌车展示页面
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> NoCarResult(NoCarNotifyRequest request)
        {
            var lastIn = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.MallID
                          && e.OpenID == request.OpenID
                          && e.ParkCode == request.ParkCode
                          && e.NoCarStatus == NoCarStatus.ComeIn), sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));

            if (lastIn == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "未查询到进场的无牌车"
                };
            }

            return new ResponseModel { };
        }

        /// <summary>
        /// 无牌车通用流程
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> StandardNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            var method = "";
            var param = "";
            #region 安满能 科拓V2版本无牌车
            if (request.Supplier == "sl" || request.Supplier == "kt2")
            {
                // 安满能无牌车
                if (request.Type == 1)
                {
                    method = "UnlicensedCarScanEnter";
                    param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanEnterModel
                    {
                        EnterCode = request.DeviceId,
                        OpenId = request.OpenID,
                        ParkId = request.ParkCode
                    });
                }
                else if (request.Supplier == "kt2" && request.Type == 2)
                {
                    // 定制出场，先记录出场信息
                    await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                    {
                        MallID = request.MallID,
                        CreateTime = DateTime.Now,
                        NoCarStatus = (NoCarStatus)request.Type,
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Supplier = request.Supplier,
                        OpenID = request.OpenID,
                        NickName = "",
                        NoCarOutStatus = NoCarOutStatus.In,
                        DeviceId = request.DeviceId,
                        VirtualCar = new VirtualCar
                        {
                            Plate = request.OpenID
                        },
                    });
                    await redisCacheService.RemoveAsync(notify_key);

                    var retModel = new VirtualCarModel
                    {
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Plate = request.OpenID
                    };

                    // 查询是否是0元，0元直接出场
                    try
                    {
                        var fee_res = await Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeV2Async(new Park.Service.ContractModel.GetParkFeeRequest
                        {
                            MallID = request.MallID,
                            ParkID = parkId,
                            Barcode = request.OpenID,
                        });
                        if (fee_res.Code == 1 && fee_res.Data.NeedPayAmount == 0)
                        {
                            // 直接抬杆
                            retModel.IsFree = true;
                            // 直接出场
                            await UnlicensedCarRealOut_KT3(request.MallID, retModel.Plate);
                        }
                    }
                    catch { }
                    return new NoCarNotifyResponse
                    {
                        Code = 1,
                        Data = retModel
                    };
                }
                else
                {
                    method = "UnlicensedCarScanExit";
                    param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanExitModel
                    {
                        ExitCode = request.DeviceId,
                        OpenId = request.OpenID,
                        ParkId = request.ParkCode
                    });
                }
            }
            #endregion

            #region 富士无牌车
            else if (request.Supplier == "fs")
            {
                if (request.Type == 1)// 入场
                {
                    method = "UnlicensedCarScanEnter";
                    // 判断是否每次扫码进场都需要生成虚拟车牌号(默认不需要)
                    var exConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        MallID = request.MallID,
                        ConfigKey = "FSGenRandomPlateNo"
                    });
                    string plateNo = String.Empty;
                    if (exConfig == null || exConfig.Data == null || exConfig.Data.ConfigValue != "1")
                    {
                        // 查询是否已存在对应的虚拟车牌号
                        var comein = await noPlateNoRecordRepo.GetAsync(Builders<NoPlateNoRecord>.Filter.Where(e => e.MallID == request.MallID && e.NoCarStatus == NoCarStatus.ComeIn
                            && e.OpenID == request.OpenID && e.ParkCode == request.ParkCode), sort: Builders<NoPlateNoRecord>.Sort.Descending(e => e.CreateTime));
                        if (comein != null)
                        {
                            plateNo = comein.VirtualCar.Plate;
                        }
                    }

                    if (string.IsNullOrEmpty(plateNo))
                    {
                        plateNo = await genPlateNoRepo.GenRandomPlateNo(request.MallID);
                    }

                    param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanEnterModel
                    {
                        EnterCode = request.DeviceId,
                        OpenId = plateNo,
                        ParkId = request.ParkCode
                    });
                }
                else // 出场
                {
                    var comein = await noPlateNoRecordRepo.GetAsync(Builders<NoPlateNoRecord>.Filter.Where(e => e.MallID == request.MallID && e.NoCarStatus == NoCarStatus.ComeIn
                        && e.OpenID == request.OpenID && e.ParkCode == request.ParkCode), sort: Builders<NoPlateNoRecord>.Sort.Descending(e => e.CreateTime));
                    if (comein == null || comein.VirtualCar == null)
                    {
                        await redisCacheService.RemoveAsync(notify_key);
                        return new NoCarNotifyResponse
                        {
                            Code = 0,
                            Message = "当前车辆不在场内"
                        };
                    }
                    // 出场通知
                    method = "UnlicensedCarScanExit";
                    param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanExitModel
                    {
                        ExitCode = request.DeviceId,
                        OpenId = comein.VirtualCar.Plate,
                        ParkId = request.ParkCode
                    });

                    //await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                    //{
                    //    MallID = request.MallID,
                    //    CreateTime = DateTime.Now,
                    //    NoCarStatus = (NoCarStatus)request.Type,
                    //    ParkID = parkId,
                    //    ParkCode = request.ParkCode,
                    //    Supplier = request.Supplier,
                    //    OpenID = request.OpenID,
                    //    NickName = "",
                    //    NoCarOutStatus = NoCarOutStatus.In,
                    //    DeviceId = request.DeviceId,
                    //    VirtualCar = new VirtualCar
                    //    {
                    //        Plate = comein.VirtualCar.Plate
                    //    },
                    //});
                    //await redisCacheService.RemoveAsync(notify_key);

                    //return new NoCarNotifyResponse
                    //{
                    //    Code = 1,
                    //    Data = new VirtualCarModel
                    //    {
                    //        ParkID = parkId,
                    //        ParkCode = request.ParkCode,
                    //        Plate = comein.VirtualCar.Plate
                    //    }
                    //};
                }
            }
            #endregion

            #region 富安居宝无牌车
            else if (request.Supplier == "ajb")
            {
                if (request.Type == 1)// 入场
                {
                    method = "UnlicensedCarScanEnter";
                    param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanEnterModel
                    {
                        EnterCode = request.DeviceId,
                        OpenId = request.OpenID,
                        ParkId = request.ParkCode,
                        CardNo = request.CardNo,
                    });
                }
                else // 出场
                {
                    var noPlateNo = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(s => s.MallID == request.MallID && s.OpenID == request.OpenID && s.ParkCode == request.ParkCode && s.NoCarStatus == NoCarStatus.ComeIn), sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));

                    // 定制出场，先记录出场信息
                    await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                    {
                        MallID = request.MallID,
                        CreateTime = DateTime.Now,
                        NoCarStatus = (NoCarStatus)request.Type,
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Supplier = request.Supplier,
                        OpenID = request.OpenID,
                        NickName = "",
                        NoCarOutStatus = NoCarOutStatus.Out,
                        DeviceId = request.DeviceId,
                        VirtualCar = new VirtualCar
                        {
                            Plate = request.OpenID
                        }
                    });
                    await redisCacheService.RemoveAsync(notify_key);

                    if (noPlateNo == null)
                    {
                        return new NoCarNotifyResponse
                        {
                            Code = 0,
                            Message = "未找到入场记录"
                        };
                    }

                    return new NoCarNotifyResponse
                    {
                        Code = 1,
                        Data = new VirtualCarModel
                        {
                            ParkID = parkId,
                            ParkCode = request.ParkCode,
                            Plate = noPlateNo.VirtualCar.Plate
                        }
                    };
                }
            }
            #endregion

            if (string.IsNullOrEmpty(method))
            {
                await redisCacheService.RemoveAsync(notify_key);
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "当前商场不支持无牌车"
                };
            }
            var notifyRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = method,
                Args = new List<string> { param }
            })).ConfigureAwait(false);

            if (notifyRes.Code != 1)
            {
                await redisCacheService.RemoveAsync(notify_key);
                // 取五分钟内最新的一次
                if (request.Type == 2)
                {
                    var lastOut = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.MallID
                        && e.OpenID == request.OpenID
                        && e.ParkCode == request.ParkCode
                        && e.NoCarStatus == NoCarStatus.ComeOut
                        && e.CreateTime > DateTime.Now.AddMinutes(-5)), sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));
                    if (lastOut != null)
                    {
                        return new NoCarNotifyResponse
                        {
                            Code = 1,
                            Data = new VirtualCarModel
                            {
                                ParkID = lastOut.ParkID,
                                ParkCode = lastOut.ParkCode,
                                Plate = lastOut.VirtualCar.Plate,
                                RecordID = lastOut.VirtualCar.RecordID,
                                RecordTime = lastOut.VirtualCar.RecordTime
                            }
                        };
                    }
                }

                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = notifyRes.Message
                };
            }

            var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
            {
                MallID = request.MallID,
                OpenID = request.OpenID
            });
            var nickName = "";
            if (wxUser.Code == 1)
            {
                nickName = wxUser.Data.NickName;
            }

            var virtualCar = notifyRes.Data.ToObject<NoPlateCarModel>();

            // 进场or出场
            await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
            {
                MallID = request.MallID,
                CreateTime = DateTime.Now,
                NoCarStatus = (NoCarStatus)request.Type,
                ParkID = parkId,
                ParkCode = request.ParkCode,
                Supplier = request.Supplier,
                OpenID = request.OpenID,
                NickName = nickName,
                VirtualCar = new VirtualCar
                {
                    Plate = virtualCar.PlateNo
                }
            });
            await redisCacheService.RemoveAsync(notify_key);

            var IsFree = false;
            if(request.Supplier == "sl" && virtualCar.TotalAmount.HasValue && virtualCar.IsFree)
            {
                IsFree = virtualCar.TotalAmount.Value == 0;
            }
            return new NoCarNotifyResponse
            {
                Code = 1,
                Data = new VirtualCarModel
                {
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    IsFree = IsFree,
                    Plate = virtualCar.PlateNo
                }
            };
        }


        /// <summary>
        /// 华睿智兴无牌车流程
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> HRZXNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            var method = "UnlicensedCarScanEnter";
            if (request.Type == 2)
            {
                method = "UnlicensedCarScanExit";
            }

            try
            {
                var notifyRes = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = method,
                    Args = new List<string> { request.OpenID, request.DeviceId, request.ParkCode }
                });
                if (notifyRes.Code == 1)
                {
                    var code = notifyRes.Data.Response.GetJsonString("code");
                    if (code == "200" || code == "1003")// 成功
                    {
                        var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                        {
                            MallID = request.MallID,
                            OpenID = request.OpenID
                        });
                        var nickName = "";
                        if (wxUser.Code == 1)
                        {
                            nickName = wxUser.Data.NickName;
                        }

                        var plateNo = notifyRes.Data.Response.GetJsonString("result").GetJsonString("carNo");
                        // 进场or出场
                        await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                        {
                            MallID = request.MallID,
                            CreateTime = DateTime.Now,
                            NoCarStatus = (NoCarStatus)request.Type,
                            ParkID = parkId,
                            DeviceId = request.DeviceId,
                            ParkCode = request.ParkCode,
                            NoCarOutStatus = code == "1003" ? NoCarOutStatus.Out : NoCarOutStatus.In,
                            Supplier = request.Supplier,
                            OpenID = request.OpenID,
                            NickName = nickName,
                            VirtualCar = new VirtualCar
                            {
                                Plate = plateNo,
                            },
                        });


                        return new NoCarNotifyResponse
                        {
                            Code = 1,
                            Data = new VirtualCarModel
                            {
                                ParkID = parkId,
                                ParkCode = request.ParkCode,
                                IsFree = code == "1003",
                                Plate = plateNo
                            }
                        };
                    }
                    else
                    {
                        return new NoCarNotifyResponse
                        {
                            Code = 0,
                            Message = notifyRes.Data.Response.GetJsonString("message")
                        };
                    }
                }

                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "网络请求失败,请重试"
                };
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }


        /// <summary>
        /// 猫扑定制逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> MPNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            try
            {
                if (request.Type == 1)
                {
                    var notifyRes = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "EnterEmptyPlate",
                        Args = new List<string> { request.ParkCode, request.OpenID, request.DeviceId }
                    });
                    if (notifyRes.Code == 1)
                    {
                        if (notifyRes.Data.IsSuccess)
                        {
                            var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                            {
                                MallID = request.MallID,
                                OpenID = request.OpenID
                            });
                            var nickName = "";
                            if (wxUser.Code == 1)
                            {
                                nickName = wxUser.Data.NickName;
                            }

                            // 进场or出场
                            await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                            {
                                MallID = request.MallID,
                                CreateTime = DateTime.Now,
                                NoCarStatus = NoCarStatus.ComeIn,
                                ParkID = parkId,
                                DeviceId = request.DeviceId,
                                ParkCode = request.ParkCode,
                                NoCarOutStatus = NoCarOutStatus.In,
                                Supplier = request.Supplier,
                                OpenID = request.OpenID,
                                NickName = nickName,
                                VirtualCar = new VirtualCar
                                {
                                    Plate = notifyRes.Data.Response.GetJsonString("plateNo")
                                },
                            });


                            return new NoCarNotifyResponse
                            {
                                Code = 1,
                                Data = new VirtualCarModel
                                {
                                    ParkID = parkId,
                                    ParkCode = request.ParkCode,
                                    Plate = notifyRes.Data.Response.GetJsonString("resMsg")
                                }
                            };
                        }
                    }
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = notifyRes.Data.Response.GetJsonString("resMsg")
                    };

                }

                // 出口车牌查询
                // 查询费用 0元直接出场即可
                var real_result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryPlateByChannel",
                    Args = new List<string> {
                            request.ParkCode, request.DeviceId
                     }
                });
                var outPlateNo = "";
                var licenseType = 1;// 2 无牌车  1有牌车
                if (real_result.Code == 1 && real_result.Data.IsSuccess)
                {
                    outPlateNo = real_result.Data.Response.GetJsonString("plateNo");
                }
                if (string.IsNullOrEmpty(outPlateNo))
                {
                    // 取最后一次进场且未出场的记录
                    var lastIn = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.MallID
                        && e.OpenID == request.OpenID
                        && e.ParkCode == request.ParkCode
                        && e.NoCarStatus == NoCarStatus.ComeIn && e.NoCarOutStatus == NoCarOutStatus.In),
                        sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));
                    if (lastIn != null)
                    {
                        licenseType = 2;
                        outPlateNo = lastIn.VirtualCar.Plate;
                        // 进场or出场
                        await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                        {
                            MallID = request.MallID,
                            CreateTime = DateTime.Now,
                            NoCarStatus = NoCarStatus.ComeOut,
                            ParkID = parkId,
                            ParkCode = request.ParkCode,
                            Supplier = request.Supplier,
                            DeviceId = request.DeviceId,
                            NoCarOutStatus = NoCarOutStatus.In,
                            OpenID = request.OpenID,
                            NickName = lastIn.NickName,
                            VirtualCar = new VirtualCar
                            {
                                Plate = lastIn.VirtualCar.Plate
                            },
                        });
                    }
                }
                if (!string.IsNullOrEmpty(outPlateNo))
                {
                    // 查询费用 0元直接出场即可
                    var fee_result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "GetParkingPaymentInfo",
                        Args = new List<string> {
                                request.ParkCode,
                                outPlateNo,
                            }
                    });

                    if (fee_result.Code == 1 && fee_result.Data.IsSuccess)
                    {
                        var amount = double.Parse(fee_result.Data.Response.GetJsonString("unPayAmount"));
                        var feeId = fee_result.Data.Response.GetJsonString("feeId");
                        if (amount == 0)
                        {
                            // 缴费通知
                            var orderNo = $"{outPlateNo}{DateTime.Now.ToString("yyyyMMddHHmmss")}";
                            var pay_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                            {
                                MallID = request.MallID,
                                Method = "PayParkingFee",
                                Args = new List<string> {
                                request.ParkCode,
                                feeId,
                                orderNo,
                                "",
                                 outPlateNo,
                                 "",
                                 DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            }
                            });
                            if (pay_res.Code == 1 && pay_res.Data.IsSuccess)
                            {
                                // 未进入计费周期
                                var exit_result = true;
                                if (licenseType == 2)//无牌车
                                {
                                    var out_result = await ParkingService.Value.PARK11117PayParkFeeNotity(new MQPayParkFeeRequest
                                    {
                                        MallType = "PARK11117",
                                        Data = new MQPayParkFeeMsgModel
                                        {
                                            MallID = request.MallID,
                                            PlateNo = outPlateNo,
                                            OrderTradeNo = orderNo
                                        }
                                    });
                                    exit_result = out_result.Code == 1;
                                    if (!exit_result)
                                    {
                                        return new NoCarNotifyResponse
                                        {
                                            Code = 0,
                                            Message = out_result.Message
                                        };
                                    }
                                }

                                if (exit_result)
                                {
                                    return new NoCarNotifyResponse
                                    {
                                        Code = 1,
                                        Data = new VirtualCarModel
                                        {
                                            ParkID = parkId,
                                            ParkCode = request.ParkCode,
                                            Plate = outPlateNo,
                                            IsFree = true
                                        }
                                    };
                                }

                            }
                            else
                            {
                                return new NoCarNotifyResponse
                                {
                                    Code = 0,
                                    Message = pay_res.Message ?? pay_res.Data?.ExceptionMessage
                                };
                            }
                        }
                        else
                        {
                            return new NoCarNotifyResponse
                            {
                                Code = 1,
                                Data = new VirtualCarModel
                                {
                                    ParkID = parkId,
                                    ParkCode = request.ParkCode,
                                    Plate = outPlateNo,
                                    IsFree = false
                                }
                            };
                        }
                    }
                }
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "用户无待出场的无牌车"
                };
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }



        /// <summary>
        /// 海康定制逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> HKNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            try
            {
                if (request.Type == 1)
                {
                    var notifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "EnterEmptyPlate",
                        Args = new List<string> { request.ParkCode, request.OpenID, request.DeviceId }
                    });
                    if (notifyRes.Code == 1)
                    {
                        var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                        {
                            MallID = request.MallID,
                            OpenID = request.OpenID
                        });
                        var nickName = "";
                        if (wxUser.Code == 1)
                        {
                            nickName = wxUser.Data.NickName;
                        }

                        // 进场or出场
                        await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                        {
                            MallID = request.MallID,
                            CreateTime = DateTime.Now,
                            NoCarStatus = NoCarStatus.ComeIn,
                            ParkID = parkId,
                            DeviceId = request.DeviceId,
                            ParkCode = request.ParkCode,
                            NoCarOutStatus = NoCarOutStatus.In,
                            Supplier = request.Supplier,
                            OpenID = request.OpenID,
                            NickName = nickName,
                            VirtualCar = new VirtualCar
                            {
                                Plate = request.OpenID
                            },
                        });


                        return new NoCarNotifyResponse
                        {
                            Code = 1,
                            Data = new VirtualCarModel
                            {
                                ParkID = parkId,
                                ParkCode = request.ParkCode,
                                Plate = request.OpenID
                            }
                        };
                    }
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = notifyRes.Message ?? notifyRes.Data.GetJsonString("msg")
                    };
                }

                var outPlateNo = request.OpenID;
                var parkingFee = 0D;
                var isVirtual = false;
                // 先查车牌，在查费
                var car_result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryPlateByChannel",
                    Args = new List<string> {
                            request.DeviceId
                     }
                });
                if (car_result.Code == 1)
                {
                    parkingFee = double.Parse(car_result.Data.GetJsonString("data.supposeCost"));
                    outPlateNo = car_result.Data.GetJsonString("data.plateNo");
                    isVirtual = outPlateNo == "无车牌";
                    if (isVirtual)
                        outPlateNo = request.OpenID;
                }
                //else
                //{
                //    return new NoCarNotifyResponse
                //    {
                //        Code = 0,
                //        Message = car_result.Message ?? car_result.Data.GetJsonString("msg")
                //    };
                //}

                if (isVirtual || car_result.Code != 1)
                {
                    // 出口车牌查询 0元直接出场即可
                    var real_result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "GetParkingPaymentInfo",
                        Args = new List<string> {
                            request.ParkCode, request.OpenID, request.DeviceId
                     }
                    });

                    if (real_result.Code == 1)
                    {
                        isVirtual = true;
                        parkingFee = double.Parse(real_result.Data.GetJsonString("data.supposeCost"));
                    }
                    else
                    {
                        return new NoCarNotifyResponse
                        {
                            Code = 0,
                            Message = real_result.Message ?? real_result.Data.GetJsonString("msg")
                        };
                    }
                }

                // 出场车辆信息
                if (isVirtual)
                {
                    await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                    {
                        MallID = request.MallID,
                        CreateTime = DateTime.Now,
                        NoCarStatus = NoCarStatus.ComeOut,
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Supplier = request.Supplier,
                        DeviceId = request.DeviceId,
                        NoCarOutStatus = NoCarOutStatus.In,
                        OpenID = request.OpenID,
                        VirtualCar = new VirtualCar
                        {
                            Plate = outPlateNo,
                            licenseType = isVirtual ? 2 : 1,
                            RefID = ""
                        },
                    });
                }

                if (parkingFee == 0)
                {
                    // 出场
                    if (isVirtual)
                    {
                        // 虚拟车牌抬杆
                        await ParkingService.Value.HKPayParkFeeNotity(new MQPayParkFeeMsgModel
                        {
                            MallID = request.MallID,
                            PlateNo = outPlateNo,
                        });
                    }
                    return new NoCarNotifyResponse
                    {
                        Code = 1,
                        Data = new VirtualCarModel
                        {
                            ParkID = parkId,
                            ParkCode = request.ParkCode,
                            Plate = outPlateNo,
                            IsFree = true
                        }
                    };
                }
                else
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 1,
                        Data = new VirtualCarModel
                        {
                            ParkID = parkId,
                            ParkCode = request.ParkCode,
                            Plate = outPlateNo,
                            LicenseType = isVirtual ? 2 : 1,
                            IsFree = false
                        }
                    };
                }
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }


        /// <summary>
        /// 一点停定制逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> YDTNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            try
            {
                if (request.Type == 1)
                {
                    var notifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "Sim_EnterEmptyPlate",
                        Args = new List<string> { request.ParkCode, request.OpenID, request.DeviceId }
                    });
                    if (notifyRes.Code == 1)
                    {
                        var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                        {
                            MallID = request.MallID,
                            OpenID = request.OpenID
                        });
                        var nickName = "";
                        if (wxUser.Code == 1)
                        {
                            nickName = wxUser.Data.NickName;
                        }

                        var virtualCar = new VirtualCar
                        {
                            Plate = request.OpenID,
                            licenseType = 2
                        };

                        // 进场
                        await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                        {
                            MallID = request.MallID,
                            CreateTime = DateTime.Now,
                            NoCarStatus = NoCarStatus.ComeIn,
                            ParkID = parkId,
                            DeviceId = request.DeviceId,
                            ParkCode = request.ParkCode,
                            NoCarOutStatus = NoCarOutStatus.In,
                            Supplier = request.Supplier,
                            OpenID = request.OpenID,
                            NickName = nickName,
                            VirtualCar = virtualCar
                        });



                        return new NoCarNotifyResponse
                        {
                            Code = 1,
                            Data = new VirtualCarModel
                            {
                                ParkID = parkId,
                                ParkCode = request.ParkCode,
                                Plate = virtualCar.Plate,
                                LicenseType = virtualCar.licenseType
                            }
                        };
                    }
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = notifyRes.Message ?? notifyRes.Data.GetJsonString("message")
                    };
                }

                var parkingFee = 0D;
                
                // 出场
                var outNotifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "Sim_ExitEmptyPlate",
                    Args = new List<string> { request.ParkCode, request.OpenID, request.DeviceId }
                });
                if (outNotifyRes.Code != 1)
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = outNotifyRes.Message ?? outNotifyRes.Data.GetJsonString("message")
                    };
                }

                if (outNotifyRes.Data.GetJsonString("code") != "0"&& outNotifyRes.Data.GetJsonString("code") != "3")
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = outNotifyRes.Data.GetJsonString("msg")
                    };
                }
                
                // 查询费用
                var parkFeeRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "Sim_GetParkFee",
                    Args = new List<string> { request.ParkCode,"", request.OpenID, request.OpenID }
                });
                if (parkFeeRes.Code != 1)
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = parkFeeRes.Message ?? parkFeeRes.Data.GetJsonString("message")
                    };
                }
                parkingFee = double.Parse(parkFeeRes.Data.GetJsonString("shouldPayValue"));
                // 出场车辆信息
                await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                {
                    MallID = request.MallID,
                    CreateTime = DateTime.Now,
                    NoCarStatus = NoCarStatus.ComeOut,
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Supplier = request.Supplier,
                    DeviceId = request.DeviceId,
                    NoCarOutStatus = NoCarOutStatus.In,
                    OpenID = request.OpenID,
                    VirtualCar = new VirtualCar
                    {
                        Plate = request.OpenID,
                        licenseType = 2,
                        RefID = ""
                    },
                });

                return new NoCarNotifyResponse
                {
                    Code = 1,
                    Data = new VirtualCarModel
                    {
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Plate = request.OpenID,
                        LicenseType = 2,
                        IsFree = parkingFee == 0
                    }
                };
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }

        /// <summary>
        /// 富士E8定制逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> FSE8NoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            try
            {
                if (request.Type == 1)
                {
                    var notifyRes = await FSE8ApiExtend.NoPlateFbInAsync(request.MallID, request.ParkCode, request.DeviceId, request.OpenID);
                    if (notifyRes.Code == 1 && notifyRes.Data.IsSuccess)
                    {
                        var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                        {
                            MallID = request.MallID,
                            OpenID = request.OpenID
                        });
                        var nickName = "";
                        if (wxUser.Code == 1)
                        {
                            nickName = wxUser.Data.NickName;
                        }

                        var virtualCar = new VirtualCar
                        {
                            Plate = notifyRes.Data.Response.GetJsonString("licensenumber1"),
                            licenseType = 2
                        };

                        // 进场
                        await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                        {
                            MallID = request.MallID,
                            CreateTime = DateTime.Now,
                            NoCarStatus = NoCarStatus.ComeIn,
                            ParkID = parkId,
                            DeviceId = request.DeviceId,
                            ParkCode = request.ParkCode,
                            NoCarOutStatus = NoCarOutStatus.In,
                            Supplier = request.Supplier,
                            OpenID = request.OpenID,
                            NickName = nickName,
                            VirtualCar = virtualCar
                        });



                        return new NoCarNotifyResponse
                        {
                            Code = 1,
                            Data = new VirtualCarModel
                            {
                                ParkID = parkId,
                                ParkCode = request.ParkCode,
                                Plate = virtualCar.Plate,
                                LicenseType = virtualCar.licenseType
                            }
                        };
                    }
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = notifyRes.Message ?? notifyRes.Data.ExceptionMessage ?? notifyRes.Data.Response.GetJsonString("returnMsg")
                    };
                }

                // 出场
                var outNotifyRes = await FSE8ApiExtend.NoPlateFbOutAsync(request.MallID, request.ParkCode, request.DeviceId, request.OpenID);

                var returnCode = outNotifyRes.Data?.Response?.GetJsonString("returnCode");

                // returnCode == 1070001 表示有牌车（success=false但需特殊处理），通过DeviceId查询PreExitRecord获取入口信息
                if (returnCode == "1070001")
                {
                    var preExitRecord = await preExitRecordRepo.GetAsync(
                        Builders<PreExitRecord>.Filter.Where(e => e.EntranceID == request.DeviceId
                            && e.CreateTime > DateTime.Now.AddMinutes(-15)),
                        sort: Builders<PreExitRecord>.Sort.Descending(e => e.CreateTime));

                    if (preExitRecord != null)
                    {
                        return new NoCarNotifyResponse
                        {
                            Code = 1,
                            Data = new VirtualCarModel
                            {
                                ParkID = parkId,
                                ParkCode = request.ParkCode,
                                Plate = preExitRecord.CarNo,
                                LicenseType = 1,
                                IsFree = false
                            }
                        };
                    }

                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = "未查询到有牌车出场记录"
                    };
                }

                if (outNotifyRes.Code != 1 || outNotifyRes.Data?.IsSuccess == false || returnCode != "1000000")
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = outNotifyRes.Data?.ExceptionMessage ?? outNotifyRes.Data?.Response?.GetJsonString("returnMsg")
                    };
                }

                var parkingFee = double.Parse(outNotifyRes.Data.Response.GetJsonString("cashAmount"));
                var outPlateNo = outNotifyRes.Data.Response.GetJsonString("licensenumber1");
                

                // 出场车辆信息
                await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                {
                    MallID = request.MallID,
                    CreateTime = DateTime.Now,
                    NoCarStatus = NoCarStatus.ComeOut,
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Supplier = request.Supplier,
                    DeviceId = request.DeviceId,
                    NoCarOutStatus = NoCarOutStatus.In,
                    OpenID = request.OpenID,
                    VirtualCar = new VirtualCar
                    {
                        Plate = outPlateNo,
                        licenseType = 2,
                        RefID = ""
                    },
                });

                return new NoCarNotifyResponse
                {
                    Code = 1,
                    Data = new VirtualCarModel
                    {
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Plate = outPlateNo,
                        LicenseType = 2,
                        IsFree = parkingFee == 0
                    }
                };
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }



        /// <summary>
        /// 富士E7定制逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> FSE7NoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            try
            {
                var notifyRes = await FSE7ApiExtend.QueryLaneVehicleInfoAsync(request.MallID, request.DeviceId);
                if (notifyRes.Code != 1 || !notifyRes.Data.IsSuccess)
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = notifyRes.Message ?? notifyRes.Data.ExceptionMessage ?? notifyRes.Data.Response.GetJsonString("resMsg")
                    };
                }
                var plate = notifyRes.Data.Response.GetJsonString("plate");
                if (string.IsNullOrEmpty(plate) || !plate.Contains("无"))
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = "当前闸机未识别到无牌车"
                    };
                }

                string plateNo = await GenerateVirualPlateNo(request);
                if (!string.IsNullOrEmpty(plateNo) && !plateNo.Contains("虚"))
                {
                    plateNo = "虚" + plateNo;
                }
                var virtualCar = new VirtualCar
                {
                    Plate = plateNo,
                    licenseType = 2
                };

                if (request.Type == 1)
                {
                    var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                    {
                        MallID = request.MallID,
                        OpenID = request.OpenID
                    });
                    var nickName = "";
                    if (wxUser.Code == 1)
                    {
                        nickName = wxUser.Data.NickName;
                    }
                    

                    // 通知抬杆
                    var openNotify = await FSE7ApiExtend.NoPlateNotifyAsync(request.MallID, request.DeviceId, virtualCar.Plate);
                    if (openNotify.Code != 1 || !openNotify.Data.IsSuccess)
                    {
                        return new NoCarNotifyResponse
                        {
                            Code = 0,
                            Message = openNotify.Message ?? openNotify.Data.ExceptionMessage ?? openNotify.Data.Response.GetJsonString("resMsg")
                        };
                    }

                    // 进场
                    await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                    {
                        MallID = request.MallID,
                        CreateTime = DateTime.Now,
                        NoCarStatus = NoCarStatus.ComeIn,
                        ParkID = parkId,
                        DeviceId = request.DeviceId,
                        ParkCode = request.ParkCode,
                        NoCarOutStatus = NoCarOutStatus.In,
                        Supplier = request.Supplier,
                        OpenID = request.OpenID,
                        NickName = nickName,
                        VirtualCar = virtualCar
                    });

                    return new NoCarNotifyResponse
                    {
                        Code = 1,
                        Data = new VirtualCarModel
                        {
                            ParkID = parkId,
                            ParkCode = request.ParkCode,
                            Plate = virtualCar.Plate,
                            LicenseType = virtualCar.licenseType
                        }
                    };
                }


                // 通过openid查询费用
                var feeResult = await FSE7ApiExtend.GetParkingPaymentInfoAsync(request.MallID, plateNo, request.ParkCode);
                if (feeResult.Code != 1 || !feeResult.Data.IsSuccess)
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = feeResult.Message ?? feeResult.Data.ExceptionMessage ?? feeResult.Data.Response.GetJsonString("resMsg")
                    };
                }
                var fee = feeResult.Data.Response.GetJsonString("unPayAmount").ToDouble();
                if(fee == 0)
                {
                    // 直接出场
                    var openNotify = await FSE7ApiExtend.NoPlateNotifyAsync(request.MallID, request.DeviceId, plateNo);
                    if (openNotify.Code != 1 || !openNotify.Data.IsSuccess)
                    {
                        return new NoCarNotifyResponse
                        {
                            Code = 0,
                            Message = openNotify.Message ?? openNotify.Data.ExceptionMessage ?? openNotify.Data.Response.GetJsonString("resMsg")
                        };
                    }
                }
                
                // 出场车辆信息
                await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                {
                    MallID = request.MallID,
                    CreateTime = DateTime.Now,
                    NoCarStatus = NoCarStatus.ComeOut,
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Supplier = request.Supplier,
                    DeviceId = request.DeviceId,
                    NoCarOutStatus = NoCarOutStatus.In,
                    OpenID = request.OpenID,
                    VirtualCar = new VirtualCar
                    {
                        Plate = plateNo,
                        licenseType = 2,
                        RefID = ""
                    },
                });

                return new NoCarNotifyResponse
                {
                    Code = 1,
                    Data = new VirtualCarModel
                    {
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Plate = plateNo,
                        LicenseType = 1,
                        IsFree = fee == 0
                    }
                };
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }

        /// <summary>
        /// 富士E7出场回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> FSE7PayParkFeeNotity(MQPayParkFeeMsgModel request)
        {
            if (string.IsNullOrEmpty(request.PlateNo))
            {
                request.PlateNo = request.Barcode;
            }
            // 查询待出场的无牌车
            var lastOut = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.MallID
                         && e.VirtualCar.Plate == request.PlateNo
                         && e.NoCarStatus == NoCarStatus.ComeOut
                         && e.NoCarOutStatus == NoCarOutStatus.In),
                         sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime), readPreference: ReadPreference.Primary);
            if (lastOut == null || lastOut.VirtualCar == null)
            {
                return new MQNoResultResponse { Code = 0, Message = "无待出场的无牌车" };
            }
            // 直接出场
            var openNotify = await FSE7ApiExtend.NoPlateNotifyAsync(request.MallID, lastOut.DeviceId, lastOut.VirtualCar.Plate);
            if (openNotify.Code == 1 && openNotify.Data.IsSuccess)
            {
                lastOut.NoCarOutStatus = NoCarOutStatus.Out;
                await noPlateNoRecordRepo.UpdateOneAsync(e => e.ID == lastOut.ID, lastOut);
                return new MQNoResultResponse { Code = 1 };
            }
            return new MQNoResultResponse
            {
                Code = 0,
                Message = "出场失败:" + openNotify.Message ?? openNotify.Data.ExceptionMessage ?? openNotify.Data.Response.GetJsonString("resMsg")
            };
        }


        /// <summary>
        /// 富士出场回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> FSE8PayParkFeeNotity(MQPayParkFeeMsgModel request)
        {
            if (string.IsNullOrEmpty(request.PlateNo))
            {
                request.PlateNo = request.Barcode;
            }
            // 查询待出场的无牌车
            var lastOut = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.MallID
                         && e.VirtualCar.Plate == request.PlateNo
                         && e.NoCarStatus == NoCarStatus.ComeOut
                         && e.NoCarOutStatus == NoCarOutStatus.In),
                         sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime), readPreference: ReadPreference.Primary);
            if (lastOut == null || lastOut.VirtualCar == null)
            {
                return new MQNoResultResponse { Code = 0, Message = "无待出场的无牌车" };
            }
            // 出场
            var outNotifyRes = await FSE8ApiExtend.NoPlateFbOutAsync(request.MallID, lastOut.ParkCode, lastOut.DeviceId, lastOut.OpenID);
            if (outNotifyRes.Code == 1 && outNotifyRes.Data.IsSuccess)
            {
                lastOut.NoCarOutStatus = NoCarOutStatus.Out;
                await noPlateNoRecordRepo.UpdateOneAsync(e => e.ID == lastOut.ID, lastOut);
                return new MQNoResultResponse { Code = 1 };
            }
            return new MQNoResultResponse { Code = 0, Message = "出场失败:" + outNotifyRes.Data.ExceptionMessage ?? outNotifyRes.Data.Response.GetJsonString("returnMsg") };
        }


        /// <summary>
        /// 济辉定制逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> JHNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            try
            {
                if (request.Type == 1)
                {
                    // 无牌车入场
                    var notifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "JHUnlicensedCarScanEnter",
                        Args = new List<string> { request.ParkCode, request.OpenID, request.DeviceId }
                    });
                    if (notifyRes.Code == 1)
                    {
                        var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                        {
                            MallID = request.MallID,
                            OpenID = request.OpenID
                        });
                        var nickName = "";
                        if (wxUser.Code == 1)
                        {
                            nickName = wxUser.Data.NickName;
                        }

                        var ticket = notifyRes.Data.GetJsonString("ticket");
                        if (string.IsNullOrEmpty(ticket))
                        {
                            ticket = request.OpenID;
                        }

                        var virtualCar = new VirtualCar
                        {
                            Plate = ticket,
                            licenseType = 2
                        };

                        // 进场
                        await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                        {
                            MallID = request.MallID,
                            CreateTime = DateTime.Now,
                            NoCarStatus = NoCarStatus.ComeIn,
                            ParkID = parkId,
                            DeviceId = request.DeviceId,
                            ParkCode = request.ParkCode,
                            NoCarOutStatus = NoCarOutStatus.In,
                            Supplier = request.Supplier,
                            OpenID = request.OpenID,
                            NickName = nickName,
                            VirtualCar = virtualCar
                        });

                        return new NoCarNotifyResponse
                        {
                            Code = 1,
                            Data = new VirtualCarModel
                            {
                                ParkID = parkId,
                                ParkCode = request.ParkCode,
                                Plate = virtualCar.Plate,
                                LicenseType = virtualCar.licenseType
                            } 
                        };
                    }
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = notifyRes.Message ?? "无牌车扫码进场异常" //notifyRes.Data.GetJsonString("message")
                    };
                }

                // 无牌车出场
                var outPlateNo = request.OpenID;
                var parkingFee = 0D;
                var isVirtual = true;

                var outNotifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "JHUnlicensedCarScanExit",
                    Args = new List<string> { request.ParkCode, request.OpenID, request.DeviceId }
                });

                if (outNotifyRes.Code != 1)
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = outNotifyRes.Message ?? "无牌车扫码出场异常" //outNotifyRes.Data.GetJsonString("message")
                    };
                }

                //if (outNotifyRes.Data.GetJsonString("status") != "0")
                //{
                //    return new NoCarNotifyResponse
                //    {
                //        Code = 0,
                //        Message = outNotifyRes.Data.GetJsonString("message")
                //    };
                //}

                // 获取出场信息
                // Data 是双重序列化的 JSON 字符串，需要先反序列化一次
                var outDataStr = JsonConvert.DeserializeObject<string>(outNotifyRes.Data);
                outPlateNo = outDataStr.GetJsonString("plate");
                if (string.IsNullOrEmpty(outPlateNo))
                {
                    outPlateNo = outDataStr.GetJsonString("ticket");
                }
                if (string.IsNullOrEmpty(outPlateNo))
                {
                    outPlateNo = request.OpenID;
                }

                // 应收金额（单位：分）
                var shouldSumStr = outDataStr.GetJsonString("shouldSum");
                if (!string.IsNullOrEmpty(shouldSumStr))
                {
                    parkingFee = double.Parse(shouldSumStr) / 100; // 分转元
                }

                // 出场车辆信息
                await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                {
                    MallID = request.MallID,
                    CreateTime = DateTime.Now,
                    NoCarStatus = NoCarStatus.ComeOut,
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Supplier = request.Supplier,
                    DeviceId = request.DeviceId,
                    NoCarOutStatus = NoCarOutStatus.In,
                    OpenID = request.OpenID,
                    VirtualCar = new VirtualCar
                    {
                        Plate = outPlateNo,
                        licenseType = isVirtual ? 2 : 1,
                        RefID = ""
                    },
                });

                return new NoCarNotifyResponse
                {
                    Code = 1,
                    Data = new VirtualCarModel
                    {
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Plate = $"NOP|{request.OpenID}|{request.DeviceId}", // 无牌车约定车牌号  NOP_openId_deviceId
                        LicenseType = isVirtual ? 2 : 1,
                        IsFree = parkingFee == 0
                    }
                };
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }


        /// <summary>
        /// 猫酷通用逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> LSGWNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            try
            {
                var retModel = new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = ""
                };
                if (request.Type == 1)//入场
                {
                    string plateNo = await GenerateVirualPlateNo(request);
                    var param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanEnterModel
                    {
                        EnterCode = request.DeviceId,
                        OpenId = request.OpenID,
                        ParkId = request.ParkCode,
                        PlateNo = plateNo
                    });

                    var notifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "UnlicensedCarScanEnter",
                        Args = new List<string> { param }
                    });
                    retModel.Message = notifyRes.Message;
                    if (notifyRes.Code == 1)
                    {
                        var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                        {
                            MallID = request.MallID,
                            OpenID = request.OpenID
                        });
                        var nickName = "";
                        if (wxUser.Code == 1)
                        {
                            nickName = wxUser.Data.NickName;
                        }
                        var enterModle = JsonConvert.DeserializeObject<ScanEnterModel>(notifyRes.Data);
                        // 进场or出场
                        await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                        {
                            MallID = request.MallID,
                            CreateTime = DateTime.Now,
                            NoCarStatus = NoCarStatus.ComeIn,
                            ParkID = parkId,
                            DeviceId = request.DeviceId,
                            ParkCode = request.ParkCode,
                            NoCarOutStatus = NoCarOutStatus.In,
                            Supplier = request.Supplier,
                            OpenID = request.OpenID,
                            NickName = nickName,
                            VirtualCar = new VirtualCar
                            {
                                Plate = enterModle.PlateNo,
                                RecordTime = DateTime.Now
                            },
                        });
                        retModel.Code = 1;
                        retModel.Data = new VirtualCarModel
                        {
                            ParkID = parkId,
                            ParkCode = request.ParkCode,
                            Plate = request.OpenID
                        };
                    }
                    return retModel;
                }

                var comein = await noPlateNoRecordRepo.GetAsync(Builders<NoPlateNoRecord>.Filter.Where(e => e.MallID == request.MallID && e.NoCarStatus == NoCarStatus.ComeIn
                        && e.OpenID == request.OpenID && e.ParkCode == request.ParkCode), sort: Builders<NoPlateNoRecord>.Sort.Descending(e => e.CreateTime));
                if (comein == null || comein.VirtualCar == null || string.IsNullOrEmpty(comein.VirtualCar.Plate))
                {
                    await redisCacheService.RemoveAsync(notify_key);
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = "当前车辆不在场内"
                    };
                }

                var outPlateNo = comein.VirtualCar.Plate;
                var real_result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetParkingPaymentInfo",
                    Args = new List<string> {
                            request.ParkCode, outPlateNo
                     }
                });
                retModel.Message = real_result.Message;
                if (real_result.Code == 1)
                {
                    var parkingFee = double.Parse(real_result.Data.GetJsonString("data.should_pay_money"));
                    retModel = new NoCarNotifyResponse
                    {
                        Code = 1,
                        Data = new VirtualCarModel
                        {
                            ParkID = parkId,
                            ParkCode = request.ParkCode,
                            Plate = outPlateNo + "_" + request.DeviceId,
                            IsFree = false,
                            LicenseType = 2
                        }
                    };
                    if (parkingFee == 0)
                    {
                        // 直接抬杆
                        retModel.Data.IsFree = true;
                        // 直接出场
                        var param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanExitModel
                        {
                            ExitCode = request.DeviceId,
                            OpenId = request.OpenID,
                            ParkId = request.ParkCode,
                            PlateNo = outPlateNo,
                            ThirdOrderNo = real_result.Data.GetJsonString("data.park_order_no")
                        });

                        var notifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                        {
                            MallID = request.MallID,
                            Method = "UnlicensedCarScanExit",
                            Args = new List<string> { param }
                        });
                        if (notifyRes.Code != 1)
                        {
                            retModel.Message = notifyRes.Message;
                            return retModel;
                        }
                    }
                    // 出场车辆信息
                    await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                    {
                        MallID = request.MallID,
                        CreateTime = DateTime.Now,
                        NoCarStatus = NoCarStatus.ComeOut,
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Supplier = request.Supplier,
                        DeviceId = request.DeviceId,
                        NoCarOutStatus = NoCarOutStatus.In,
                        OpenID = request.OpenID,
                        VirtualCar = new VirtualCar
                        {
                            Plate = outPlateNo,
                            licenseType = 2,
                            amount = parkingFee,
                            RefID = ""
                        },
                    });
                }
                return retModel;
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }

        /// <summary>
        /// 无牌车出入场-立方
        /// 入场：调用立方 NullCarCodeScanCodeService 生成入场凭证
        /// 出场：按 openId_deviceId(渠道) 查询停车费，返回前端跳转缴费
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> LFNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
        {
            try
            {
                var retModel = new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = ""
                };
                if (request.Type == 1)// 入场
                {
                    var notifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "NullCarCodeScanCodeService",
                        Args = new List<string> { request.OpenID, request.DeviceId }
                    });
                    retModel.Message = notifyRes.Message;
                    if (notifyRes.Code != 1)
                    {
                        return retModel;
                    }

                    var nickName = "";
                    var wxUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest
                    {
                        MallID = request.MallID,
                        OpenID = request.OpenID
                    });
                    if (wxUser.Code == 1)
                    {
                        nickName = wxUser.Data.NickName;
                    }

                    // 入场记录
                    await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                    {
                        MallID = request.MallID,
                        CreateTime = DateTime.Now,
                        NoCarStatus = NoCarStatus.ComeIn,
                        ParkID = parkId,
                        DeviceId = request.DeviceId,
                        ParkCode = request.ParkCode,
                        NoCarOutStatus = NoCarOutStatus.In,
                        Supplier = request.Supplier,
                        OpenID = request.OpenID,
                        NickName = nickName,
                        VirtualCar = new VirtualCar
                        {
                            Plate = request.OpenID,
                            RecordTime = DateTime.Now
                        },
                    });

                    retModel.Code = 1;
                    retModel.Data = new VirtualCarModel
                    {
                        ParkID = parkId,
                        ParkCode = request.ParkCode,
                        Plate = request.OpenID,
                        RecordTime = DateTime.Now,
                        LicenseType = 2
                    };
                    return retModel;
                }

                // 出场：立方以 openId_deviceId(渠道) 作为查询条码
                var barCode = string.Format("{0}_{1}", request.OpenID, request.DeviceId);
                var fee_res = await Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeV2Async(new Park.Service.ContractModel.GetParkFeeRequest
                {
                    MallID = request.MallID,
                    ParkID = parkId,
                    Barcode = barCode
                });
                if (fee_res == null || fee_res.Code != 1 || fee_res.Data == null)
                {
                    retModel.Code = 0;
                    retModel.Message = fee_res == null ? "查询停车费失败" : fee_res.Message;
                    return retModel;
                }

                var chargeMoney = fee_res.Data.ParkingFee;

                retModel.Code = 1;
                retModel.Data = new VirtualCarModel
                {
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Plate = barCode,
                    LicenseType = 2,
                    UseBarCode = true,
                    // 有费用需要前端跳转缴费，0元直接放行
                    IsFree = chargeMoney <= 0
                };

                // 出场记录
                await noPlateNoRecordRepo.InsertAsync(new NoPlateNoRecord
                {
                    MallID = request.MallID,
                    CreateTime = DateTime.Now,
                    NoCarStatus = NoCarStatus.ComeOut,
                    ParkID = parkId,
                    ParkCode = request.ParkCode,
                    Supplier = request.Supplier,
                    DeviceId = request.DeviceId,
                    NoCarOutStatus = NoCarOutStatus.In,
                    OpenID = request.OpenID,
                    VirtualCar = new VirtualCar
                    {
                        Plate = request.OpenID,
                        licenseType = 2,
                        amount = (double)chargeMoney,
                        RefID = ""
                    },
                });

                return retModel;
            }
            finally
            {
                await redisCacheService.RemoveAsync(notify_key);
            }
        }

        private async Task<string> GenerateVirualPlateNo(NoCarNotifyRequest request)
        {
            // 判断是否需要生成车牌 Gen
            // 判断是否每次扫码进场都需要生成虚拟车牌号(默认不需要) Every
            var exConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "SupportGenRandomPlateNo"
            });
            var configVal = "";
            if (exConfig != null && exConfig.Data != null && exConfig.Data.ConfigValue != null)
                configVal = exConfig.Data.ConfigValue;
            string plateNo = "";
            if (configVal.Contains("Gen#Every"))
            {
                // 查询是否已存在对应的虚拟车牌号
                var hoststory_comein = await noPlateNoRecordRepo.GetAsync(Builders<NoPlateNoRecord>.Filter.Where(e => e.MallID == request.MallID && e.NoCarStatus == NoCarStatus.ComeIn
                    && e.OpenID == request.OpenID && e.ParkCode == request.ParkCode), sort: Builders<NoPlateNoRecord>.Sort.Descending(e => e.CreateTime));
                if (hoststory_comein != null)
                {
                    plateNo = hoststory_comein.VirtualCar.Plate;
                }
            }

            if (string.IsNullOrEmpty(plateNo) && configVal.Contains("Gen"))
            {
                plateNo = await genPlateNoRepo.GenRandomPlateNo(request.MallID, prex:"");
            }

            return plateNo;
        }

        #endregion

        #region WJWY 武进吾悦广场扫码导航获取配置
        public async Task<QRNavigatorConfigResponse> GetQRNavConfig(QRNavigatorConfigRequest request)
        {
            var res = new QRNavigatorConfigResponse();
            // 数据
            var data = await qrNavRepo.GetQRNavigatorConfigInfo(request.MallID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<QRNavigatorConfig, QRNavModel>().Map(data);
            res.Code = 1;
            return res;

        }

        public async Task<BizInfoResponse> GetBizMapLocation(QRNavigatorConfigRequest request)
        {
            BizInfoResponse bizinfo = await GetMapInfo(request);//获取商户mapareaid
            if (bizinfo.Code != 1)
            {
                return bizinfo;
            }
            if (bizinfo.Data.dx > 0 && bizinfo.Data.dy > 0)
            {
                bizinfo.Data.floorId = request.FloorID;
                bizinfo.Data.floorName = request.FloorName;
                bizinfo.Data.doorNo = request.DoorNo;

                return bizinfo;//已有地图坐标位置
            }

            ResponseModel<string> svginfo = await GetMapSvg(request);

            if (svginfo.Code != 1 || string.IsNullOrEmpty(svginfo.Data))
            {
                return new BizInfoResponse { Code = (int)CodeEnum.Error, Message = "获取地图位置数据失败" };
            }

            string str = bizinfo.Data.mapAreaId + @".+?>"; //定义正则表达式
            Regex reg = new Regex(str, RegexOptions.IgnoreCase);
            MatchCollection mc = reg.Matches(svginfo.Data);  //在内容中匹配与正则表达式匹配的字符
            string cxydata = "";
            foreach (Match item in mc)     //循环匹配到的字符
            {
                if (item.Success)
                {
                    cxydata = item.Value;
                }
            }
            string regcxy = $"(?<=cxy=\").+(?=\">)";
            reg = new Regex(regcxy, RegexOptions.IgnoreCase);
            mc = reg.Matches(cxydata);  //在内容中匹配与正则表达式匹配的字符
            foreach (Match item in mc)     //循环匹配到的字符
            {
                if (item.Success)
                {
                    cxydata = item.Value;
                }
            }
            if (string.IsNullOrEmpty(cxydata))
            {
                return new BizInfoResponse { Code = (int)CodeEnum.Error, Message = "获取地图位置数据失败" };
            }
            string[] sArray = cxydata.Split(',');
            if (sArray.Length != 2)
            {
                return new BizInfoResponse { Code = (int)CodeEnum.Error, Message = "获取地图位置数据失败" };
            }
            bizinfo.Data.dx = float.Parse(sArray[0]);
            bizinfo.Data.dy = float.Parse(sArray[1]);
            bizinfo.Data.floorId = request.FloorID;
            bizinfo.Data.floorName = request.FloorName;
            bizinfo.Data.doorNo = request.DoorNo;

            return bizinfo;

        }


        public async Task<ResponseModel<string>> GetMapSvg(QRNavigatorConfigRequest request)
        {
            // 缓存处理
            string redisKey = $"WJWYMapSvg:{request.MallID}_{request.FloorID}";

            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);
            if (redisModel != null)
            {
                return new ResponseModel<string> { Code = 1, Data = redisModel }; ;
            }

            var resdata = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMapSVG", new List<string> { request.MallID.ToString(), request.FloorID.ToString() })).ConfigureAwait(false);

            if (resdata.m == -1)
            {
                return new ResponseModel<string> { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
            }

            // 添加缓存
            RedisServiceClient.CacheInstance.Set<string>(redisKey, resdata.d.Response, TimeSpan.FromHours(1));

            return new ResponseModel<string> { Code = 1, Data = resdata.d.Response };

        }

        public async Task<BizInfoResponse> GetMapInfo(QRNavigatorConfigRequest request)
        {
            // 缓存处理
            string redisKey = $"WJWYMapInfo:{request.MallID}_{request.FloorID}";
            string infodata = "";
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);
            if (redisModel != null)
            {
                infodata = redisModel;
            }
            else
            {
                var resdata = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMapInfo", new List<string> { request.MallID.ToString(), request.FloorID.ToString() })).ConfigureAwait(false);
                if (resdata.m == -1)
                {
                    return new BizInfoResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
                }
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<string>(redisKey, resdata.d.Response, TimeSpan.FromHours(1));

                infodata = resdata.d.Response;
            }

            var model = Newtonsoft.Json.JsonConvert.DeserializeObject<MallMapBiz>(infodata);

            if (model.data != null && model.data.floorList.Count > 0)
            {
                var bizModel = model.data.floorList[0];

                foreach (var item in bizModel.bizList)
                {
                    if (request.BizType == 1 && item.bizId.ToString() == request.BizID)
                    {
                        return new BizInfoResponse { Code = 1, Data = item };
                    }
                    else if (request.BizType == 2 && item.name.ToUpper() == request.BizID.ToUpper())
                    {
                        return new BizInfoResponse { Code = 1, Data = item };
                    }
                }
            }
            return new BizInfoResponse { Code = (int)CodeEnum.Error, Message = "获取铺位数据失败" };
        }

        #endregion

        /// <summary>
        /// 查询出口处实时车辆的车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<NoCarNotifyResponse> GetRealTimePlateNo(NoCarNotifyRequest request)
        {
            var parkRes = await Mc.Park.Client.APIClient.GetInstance.GetParkIDAsync(new Park.Service.ContractModel.GetParkIDRequest
            {
                MallID = request.MallID,
                ParkCode = request.ParkCode
            });
            if (parkRes.Code != 1)
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请先配置停车场编号!"
                };
            }


            var notifyRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID == 10069 ? 9999 : request.MallID,
                Method = "GetRealTimePlateNo",
                Args = new List<string> { request.ParkCode, request.DeviceId }
            })).ConfigureAwait(false);

            if (notifyRes.Code == 1)
            {
                return new NoCarNotifyResponse
                {
                    Data = new VirtualCarModel
                    {
                        ParkCode = request.ParkCode,
                        ParkID = parkRes.Data,
                        Plate = notifyRes.Data
                    }
                };
            }
            return new NoCarNotifyResponse
            {
                Code = 0,
                Message = notifyRes.Message
            };
        }



        public async Task<NoCarNotifyResponse> GetOutPlateNo(NoCarNotifyRequest request)
        {
            var parkRes = await Mc.Park.Client.APIClient.GetInstance.GetParkIDAsync(new Park.Service.ContractModel.GetParkIDRequest
            {
                MallID = request.MallID,
                ParkCode = request.ParkCode
            });
            if (parkRes.Code != 1 || parkRes.Data == 0)
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请先配置停车场编号!"
                };
            }
            var method = "GetOutPlateNo";
            if (request.Supplier == "kt")
            {
                method = "GetKtRealTimePlateNo";
            }
            var notifyRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID == 10069 ? 9999 : request.MallID,
                Method = method,
                Args = new List<string> { request.ParkCode, request.DeviceId }
            })).ConfigureAwait(false);

            if (notifyRes.Code == 1)
            {
                if (notifyRes.Data == "-1")//无牌车出场扫码
                {
                    return new NoCarNotifyResponse
                    {
                        Code = -101,// 无牌车
                    };
                }
                return new NoCarNotifyResponse
                {
                    Data = new VirtualCarModel
                    {
                        ParkCode = request.ParkCode,
                        ParkID = parkRes.Data,
                        Plate = notifyRes.Data
                    }
                };
            }
            return new NoCarNotifyResponse
            {
                Code = 0,
                Message = notifyRes.Message
            };
        }


        public async static Task<GetZCAuthResponse> GetUID(GetZCAuthRequest request, string environmentType)
        {
            //从10653商场获取智齿接口允许的MallID
            var exConfigKey = "ZC_MallIDs";
            long exConfigMallID = 10653;
            if (environmentType == "0")
            {
                //测试环境用10228配置
                exConfigMallID = 10228;
            }

            //参数验证
            if (request.MallID < 1 || string.IsNullOrWhiteSpace(request.OpenID))
            {
                return new GetZCAuthResponse()
                {
                    Code = 0,
                    Message = "参数错误"
                };
            }

            //获取商场ID配置
            var exConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = exConfigMallID,
                ConfigKey = exConfigKey
            });
            if (exConfig.Code != 1)
            {
                return new GetZCAuthResponse()
                {
                    Code = -1,
                    Message = "未配置该功能"
                };
            }
            //Dictionary<long, string> configInfos = JsonConvert.DeserializeObject<Dictionary<long, string>>(exConfig.Data.ConfigValue);
            var mallIds = exConfig.Data.ConfigValue.Split(',');
            //if (!configInfos.ContainsKey(request.MallID))
            if (!mallIds.Contains(request.MallID.ToString()))
            {
                return new GetZCAuthResponse()
                {
                    Code = -1,
                    Message = "该商场不支持此接口"
                };
            }

            var result = new GetZCAuthResponse() { };
            int paraType = 6;//6:微信OpenID
            var userReq = new ClientUser.Service.ContractModel.GetUserBatchRequest { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() };
            userReq.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel { MallID = request.MallID, ParaType = paraType, ParaValue = request.OpenID, RefID = paraType.ToString() });
            var gmcRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userReq);
            if (gmcRes.Code != 1 || gmcRes.Data == null || gmcRes.Data.UserBatchDic == null || gmcRes.Data.UserBatchDic[paraType.ToString()] == null)
            {
                result.Code = 0;
                result.Message = "用户不存在";
                return result;
            }
            var userBatch = gmcRes.Data.UserBatchDic[paraType.ToString()];
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = userBatch.UserID
            });
            if (userRes.Code != 1 || userRes.Data == null)
            {
                result.Code = userRes.Code;
                result.Message = userRes.Message;
                return result;
            }
            result = new GetZCAuthResponse()
            {
                Data = new GetZCAuthModel
                {
                    token = Mc.Web.Util.Common.DesEncrypt(userRes.Data.ID + "", ZCDesKey),
                }
            };

            return result;
        }

        /// <summary>
        /// 智齿查询会员信息接口
        /// 使用开放平台配置验签
        /// 使用HMACSHA256签名，签名结构为MallID+WXOpenID+A+PublicKey，HMAC使用PrivateKey作为密钥
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<GetMallCardDetailResponse> GetDetial(GetMallCardDetailRequest request, string environmentType)
        {
            //从10653商场获取智齿接口允许的MallID
            var exConfigKey = "ZC_MallIDs";
            long exConfigMallID = 10653;

            //参数验证
            if (request.MallID < 1 || string.IsNullOrWhiteSpace(request.UID))
            {
                return new GetMallCardDetailResponse()
                {
                    Code = 0,
                    Message = "参数错误"
                };
            }

            if (environmentType == "0")
            {
                //测试环境用10228配置
                exConfigMallID = 10228;
            }

            //获取商场ID配置
            var exConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = exConfigMallID,
                ConfigKey = exConfigKey
            });
            if (exConfig.Code != 1)
            {
                return new GetMallCardDetailResponse()
                {
                    Code = -1,
                    Message = "未配置该功能"
                };
            }
            var mallIds = exConfig.Data.ConfigValue.Split(',');
            if (!mallIds.Contains(request.MallID.ToString()))
            {
                return new GetMallCardDetailResponse()
                {
                    Code = -1,
                    Message = "该商场不支持此接口"
                };
            }

            var result = new GetMallCardDetailResponse() { };
            //int paraType = 6;//6:微信OpenID
            //var userReq = new ClientUser.Service.ContractModel.GetUserBatchRequest { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() };
            //userReq.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel { MallID = request.MallID, ParaType = paraType, ParaValue = request.OpenID, RefID = paraType.ToString() });
            //var gmcRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userReq);
            //if (gmcRes.Code != 1 || gmcRes.Data == null || gmcRes.Data.UserBatchDic == null || gmcRes.Data.UserBatchDic[paraType.ToString()] == null)
            //{
            //    result.Code = 0;
            //    result.Message = "用户不存在";
            //    return result;
            //}
            //var userBatch = gmcRes.Data.UserBatchDic[paraType.ToString()];
            long uid = 0;
            var _uidStr = Mc.Web.Util.Common.DesDecrypt(request.UID, ZCDesKey);
            long.TryParse(_uidStr, out uid);
            if (uid == 0)
            {
                result.Code = 0;
                return result;
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = uid
            });
            if (userRes.Code != 1 || userRes.Data == null)
            {
                result.Code = userRes.Code;
                result.Message = userRes.Message;
                return result;
            }
            var user = userRes.Data;
            var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (mallcardRes.Code != 1 || mallcardRes.Data == null)
            {
                result.Code = mallcardRes.Code;
                result.Message = mallcardRes.Message;
                return result;
            }
            var mallcard = mallcardRes.Data;
            result = new GetMallCardDetailResponse()
            {
                Data = new GetMallCardDetailModel()
                {
                    CardNo = mallcard.CardNo,
                    Bonus = mallcard.Bonus,
                    Name = user.UserName,
                    NickName = user.NickName,
                    Gender = (int)user.Gender_New,
                    Mobile = $"{mallcard.Mobile.Substring(0, 4)}****{mallcard.Mobile.Substring(8)}",
                    CardTypeName = mallcard.CardTitle,
                    CreateTime = mallcard.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),

                }
            };
            var memberProRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (memberProRes.Code != 1 || memberProRes.Data == null)
            {
                return result;
            }
            result.Data.MemberProStatus = (int)memberProRes.Data.MemberPlusStatus;
            result.Data.MemberProTypeName = memberProRes.Data.CardLevelName;

            return result;
        }

        /// <summary>
        /// 新城集团切换商场定制
        /// 返回城市拼音首字母
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<MallsResponse>>> GetMalls(MallsRequest request)
        {
            var result = new ResponseModel<List<MallsResponse>>();
            var data = await mallPinYinRepostory.GetListAsync(x => x.groupId == request.groupId && x.Status == 1);
            result.Data = data.GroupBy(x => x.PinYin).Select(x => new MallsResponse()
            {
                PinYin = x.Key,
                list = x.GroupBy(k => new { k.CityID, k.MallCityName }).Select(k => new CityMalls()
                {
                    cityId = k.Key.CityID,
                    MallCityName = k.Key.MallCityName,
                    list = k.Select(n => new Malls()
                    {
                        Address = n.Address,
                        Latitude = n.Latitude,
                        Longitude = n.Longitude,
                        MallID = n.MallID,
                        MallName = n.MallName,
                        SearchMall = n.SearchMall.HasValue ? n.SearchMall.Value : false,
                        IsJumpApplet = n.IsJumpApplet.HasValue ? n.IsJumpApplet.Value : false,
                        WXAppAppId = n.WXAppAppId,
                        WXAppPath = n.WXAppPath,
                        WXAppExtraData = n.WXAppExtraData
                    }).ToList()
                }).ToList()
            }).OrderBy(x => x.PinYin.ToUpper()).ToList();
            //result.Data = data.Select(x => new MallsResponse()
            //{
            //    Latitude = x.Latitude,
            //    Longitude = x.Longitude,
            //    MallCityName = x.MallCityName,
            //    MallID = x.MallID,
            //    MallName = x.MallName,
            //    PinYin = x.PinYin,
            //    cityId = x.CityID,
            //    SearchMall=x.SearchMall.HasValue?x.SearchMall.Value:false,
            //    Address=x.Address
            //}).OrderBy(x => x.PinYin.ToUpper()).ToList();
            return result;
        }

        /// <summary>
        /// 新城集团自定义获取用户升级规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<UpgradeDifferenceModel>> UpgradeDifference(ConfigKeyRequest request)
        {
            //request.UID = 2245501;
            var result = new ResponseModel<UpgradeDifferenceModel>();
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = request.ConfigKey, MallID = 10000 });
            XCWY_CustomRightsConfig XCconfig = null;
            if (config.Code == 1 && config.Data != null)
            {
                XCconfig = JsonConvert.DeserializeObject<XCWY_CustomRightsConfig>(config.Data.ConfigValue);
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到配置信息";
                return result;
            }
            var Cards = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = XCconfig.Mallid
            });
            if (Cards.Code != 1 || Cards.Data == null)
            {
                result.Code = 0;
                result.Message = "获取商场会员卡信息失败";
                return result;
            }
            var usercard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (usercard.Code == 1 && usercard.Data != null)
            {
                var ups = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new ClientUser.Service.ContractModel.GradeMarginConditionModelRequest()
                {
                    MallID = request.Mallid,
                    UserID = request.UID
                });
                //var ups = await MallCardOutSideHelper.GetUpConditionAsync(new MVip.Contract.Param.GetUpConditionParam() { MallID = request.Mallid, CardNo = usercard.Data.RefID });
                if (ups.Code == 1 && ups.Data != null)
                {
                    var mallCard = Cards.Data.Where(x => x.Code == ups.Data.MemberCardID + "").FirstOrDefault();
                    result.Data = new UpgradeDifferenceModel()
                    {
                        CurrCardLevel = usercard.Data.CardLevel,
                        CurrCardTitle = usercard.Data.CardTitle,
                        GradeConditionList = ups.Data.GradeConditionList != null && ups.Data.GradeConditionList.Count > 0 ? ups.Data.GradeConditionList.Take(2).ToList() : new List<ClientUser.Service.ContractModel.GradeConditionModel>()
                    };
                    if (mallCard != null)
                    {
                        result.Data.AimsCardLevel = mallCard.CardLevel;
                        result.Data.AimsCardTitle = mallCard.Title;
                        result.Data.IsHighest = XCconfig.CardToSubCategoryID[usercard.Data.CardLevel].getIsShow();
                    }
                    else
                    {
                        result.Data.IsHighest = false;
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = ups.Message;
                }
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到会员信息";
            }
            return result;
        }
        public async Task<ResponseModel<UpgradeDifferenceModelV2>> UpgradeDifferenceV2(ConfigKeyRequest request)
        {
            //request.UID = 2245501;
            var result = new ResponseModel<UpgradeDifferenceModelV2>();
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = request.ConfigKey, MallID = 10000 });
            XCWY_CustomRightsConfig XCconfig = null;
            if (config.Code == 1 && config.Data != null)
            {
                XCconfig = JsonConvert.DeserializeObject<XCWY_CustomRightsConfig>(config.Data.ConfigValue);
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到配置信息";
                return result;
            }
            var Cards = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = XCconfig.Mallid
            });
            if (Cards.Code != 1 || Cards.Data == null)
            {
                result.Code = 0;
                result.Message = "获取商场会员卡信息失败";
                return result;
            }
            var usercard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (usercard.Code == 1 && usercard.Data != null)
            {
                var ups = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new ClientUser.Service.ContractModel.GradeMarginConditionModelRequest
                {
                    MallID = request.Mallid,
                    UserID = request.UID
                });


                //var ups = await MallCardOutSideHelper.GetUpConditionAsync(new MVip.Contract.Param.GetUpConditionParam() { MallID = request.Mallid, CardNo = usercard.Data.RefID });
                if (ups.Code == 1 && ups.Data != null)
                {
                    var mallCard = Cards.Data.Where(x => x.ID == ups.Data.MemberCardID).FirstOrDefault();
                    result.Data = new UpgradeDifferenceModelV2()
                    {
                        CurrCardLevel = usercard.Data.CardLevel,
                        CurrCardTitle = usercard.Data.CardTitle,
                        GradeConditionList = ups.Data.GradeConditionList != null && ups.Data.GradeConditionList.Count > 0 ? ups.Data.GradeConditionList.Take(2).ToList() : new List<Mc.ClientUser.Service.ContractModel.GradeConditionModel>()
                    };
                    if (mallCard != null)
                    {
                        result.Data.AimsCardLevel = mallCard.CardLevel;
                        result.Data.AimsCardTitle = mallCard.Title;
                        result.Data.IsHighest = XCconfig.CardToSubCategoryID[usercard.Data.CardLevel].getIsShow();
                    }
                    else
                    {
                        result.Data.IsHighest = false;
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = ups.Message;
                }
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到会员信息";
            }
            return result;
        }

        /// <summary>
        /// 会员等级特权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<CardDetail>>> HierarchicalPrivilege(ConfigKeyRequest request)
        {
            ResponseModel<List<CardDetail>> result = new ResponseModel<List<CardDetail>>() { Data = new List<CardDetail>() };
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = request.ConfigKey, MallID = 10000 });
            XCWY_CustomRightsConfig XCconfig = null;
            if (config.Code == 1 && config.Data != null)
            {
                XCconfig = JsonConvert.DeserializeObject<XCWY_CustomRightsConfig>(config.Data.ConfigValue);
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到配置信息";
                return result;
            }
            //会员卡配置
            var Cards = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = XCconfig.Mallid
            });
            if (Cards.Code != 1 || Cards.Data == null)
            {
                result.Code = 0;
                result.Message = "获取商场会员卡信息失败";
                return result;
            }

            var mallUps = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeChangeRuleV2ListAsync(new ClientUser.Service.ContractModel.GradeChangeRuleV2CModelRequest() { MallID = XCconfig.Mallid });
            if (mallUps.Code != 1 || mallUps.Data == null)
            {
                result.Code = 0;
                result.Message = "未获取到升降级规则";
                return result;
            }
            else
            {
                mallUps.Data = mallUps.Data.Where(x => x.GradeType == ClientUser.Enum.GradeType.Upgrade).ToList();
            }

            var data = await focusPhotosRepo.GetList(XCconfig.Mallid, XCconfig.CategoryID);
            Cards.Data.ForEach(x =>
            {
                var carddetail = new CardDetail()
                {
                    CardImg = x.Photo,
                    CardLevel = x.CardLevel,
                    CardTitle = x.Title
                };
                if (XCconfig.CardToSubCategoryID.ContainsKey(x.CardLevel))
                {
                    if (!XCconfig.CardToSubCategoryID[x.CardLevel].getIsShow())
                    {
                        return;
                    }
                    var subConfigID = XCconfig.CardToSubCategoryID[x.CardLevel].Categoryid;
                    if (!string.IsNullOrEmpty(XCconfig.CardToSubCategoryID[x.CardLevel].Uptitle))
                    {
                        carddetail.UpgradeTitle = XCconfig.CardToSubCategoryID[x.CardLevel].Uptitle;
                    }
                    else
                    {
                        var mallupEntity = mallUps.Data.FirstOrDefault(k => k.PositionCardLevel == x.CardLevel);
                        if (mallupEntity != null && mallupEntity.GradeConditionList != null && mallupEntity.GradeConditionList.Count > 0)
                        {
                            carddetail.UpgradeTitle = string.Join("或", mallupEntity.GradeConditionList.Select(k =>
                            {
                                return k.GetGradeConditionText();
                            }));
                        }
                    }
                    data.ForEach(item =>
                    {
                        if (item.SubCategoryID == subConfigID)
                        {
                            carddetail.Hierarchicals.Add(new Hierarchical()
                            {
                                Content = item.Content,
                                HierarchicalIco = item.LTitleImage,
                                OutLink = item.OuterLinkUrl,
                                Title = item.Title
                            });
                        }
                    });
                }
                result.Data.Add(carddetail);
            });
            return result;
        }

        public async Task<ResponseModel<string>> GetMPSinglePointTicket(GetMPSinglePointTicketRequest request)
        {
            DateTime expiredTime = DateTime.Now.AddDays(request.Expires);
            string expired = expiredTime.ToString("yyyy-MM-dd HH:mm:ss");
            string salt = RandomHelper.GetCSPRNGString(32);
            string param = $"{request.AccountID}_{expired}_{salt}";
            string ticket = EncryptHelper.SHA256String(param, true);

            await mpSinglePointAuthRepo.Save(new XCMPSinglePointAuth()
            {
                AccountID = request.AccountID,
                ExpiredTime = expiredTime,
                Ticket = ticket,
            });

            return new ResponseModel<string>() { Code = 1, Data = ticket };
        }

        public async Task<ResponseModel<string>> MPSinglePointTicketAuth(MPSinglePointTicketAuthRequest request)
        {
            if (request.PrjID == 31 || request.PrjID == 5)
            {
                // 中南集团
                return await ZolNaAuthService.ZolNaTicketAuth(request.Ticket);
            }
            if (request.PrjID == 30 || request.PrjID == 4)
            {
                // 中南集团
                var cf_res = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = 11756,
                    ConfigKey = "Use_Weaver_Channel"
                });
                if (cf_res.Code == 1 && cf_res.Data.ConfigValue == "1")
                {
                    return await ZolNaAuthService.CheckUserTicket(request.Ticket);
                }
                return await ZolNaAuthService.ZolNaMallTicketAuth(request.Ticket);
            }
            if (request.PrjID == 12)
            {
                // 金茂集团
                return await JinMaoService.JMTicketAuth(request.Ticket);
            }
            if (request.PrjID == 34 || request.PrjID == 7)
            {
                return await JinDiService.TicketAuth(request.Ticket);
            }
            // 中洲湾(测试31)
            if (request.PrjID == 36 || request.PrjID == 10)
            {
                return await ZZWSSOService.GetTokenByCode(request.Ticket);
            }
            // 无锡榆樾天成(测试39)
            if (request.PrjID == 39 || request.PrjID == 8)
            {
                return await YYTCSSOService.GetTokenByCode(request.Ticket);
            }
            // 荟聚集团(测试38)
            if (request.PrjID == 38 || request.PrjID == 9)
            {
                return await YJHJService.GetTokenByCode(request.Ticket);
            }
            // 格信集团
            if (request.PrjID == 44 || request.PrjID == 14)
            {
                return await CommonService.GetGXAccountByCode(request.Ticket);
            }
            // 咸阳机场
            if (request.PrjID == 40 || request.PrjID == 11)
            {
                return await XYJCService.GetTokenByCode(request.Ticket);
            }
            var entity = await mpSinglePointAuthRepo.GetAsync(request.Ticket);
            if (entity != null)
            {
                if (entity.ExpiredTime > DateTime.Now)
                {
                    return new ResponseModel<string>() { Code = 1, Data = entity.AccountID };
                }
                else
                {
                    return new ResponseModel<string>() { Code = 2, Message = "ticket已过期" };
                }
            }
            return new ResponseModel<string>() { Code = 0, Message = "无登录信息" };
        }



        #region 吾悦待同步订单定时积分服务
        /// <summary>
        /// 吾悦待同步订单定时积分服务
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> XCTradeBonusJob()
        {

            new Task(async () =>
            {
                // 超过3天的直接设置成失败
                await tradeRecordRepository.UpdateManyAsync(Builders<TradeRecord>.Filter.Where(e => e.Status == Enum.XC.TradeRecordStatus.Doing && e.CreateTime < DateTime.Now.AddDays(-3)),
                    Builders<TradeRecord>.Update.Set(e => e.Status, TradeRecordStatus.Fail).Set(e => e.UpdateTime, DateTime.Now));
                // 待处理的交易
                var recordList = await tradeRecordRepository.GetListAsync(Builders<TradeRecord>.Filter.Where(e => e.Status == Enum.XC.TradeRecordStatus.Doing
                    && e.CreateTime < DateTime.Now && e.CreateTime > DateTime.Now.AddDays(-3)),
                    sort: Builders<TradeRecord>.Sort.Ascending(e => e.Count), limit: 50);
                if (recordList == null || recordList.Count == 0)
                {
                    return;
                }
                foreach (var record in recordList)
                {
                    try
                    {
                        var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = record.MallID,
                            Method = (record.BillType.ToLower() == "hd" ? "GetHDMemberTrade" : "GetGAGMemberTrade"),
                            Args = new List<string> { record.TradeNo }
                        })).ConfigureAwait(false);
                        record.Remark = result.Message;
                        if (result.Code != 1)
                        {
                            // 接口调用失败 继续轮询
                            await UpdateCycleCount(record);
                            continue;
                            //// 超时特殊处理
                            //if (result.Message.Contains("第三方接口超时"))
                            //{
                            //    continue;
                            //}
                            //// 失败
                            //record.Status = Enum.XC.TradeRecordStatus.Fail;
                        }

                        if (record.BillType.ToLower() == "hd")
                        {
                            var resObj = JsonConvert.DeserializeObject<HDTradeRes>(result.Data);
                            if (resObj.retCode == -1 || resObj.retCode == -2 || resObj.retCode == -3
                                || resObj.retCode == -4 || resObj.retCode == -3001)
                            {
                                // 失败
                                record.Status = Enum.XC.TradeRecordStatus.Fail;
                            }
                            else if (resObj.retCode == 0)
                            {
                                var trade = resObj.data;
                                trade.shopCode = trade.thirdSysShopCode;
                                record.Amount = trade.tradeAmount;
                                record.ShopCode = trade.shopCode;
                                record.ShopName = trade.shopName;
                                record.TicketNumber = trade.ticketNumber;
                                record.TradeTime = trade.tradeTime;
                                record.PosID = trade.collectionTerminalNo;
                                record.Status = Enum.XC.TradeRecordStatus.Doing;
                            }
                            else
                            {
                                await UpdateCycleCount(record);
                                continue;
                            }
                        }
                        else
                        {
                            // 购阿购
                            var resObj = JsonConvert.DeserializeObject<GAGTradeRes>(result.Data);
                            if (resObj.rescode == "OPEN_SUCCESS")
                            {
                                var tradeTime = DateTime.Now;
                                DateTime.TryParseExact(resObj.saleTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tradeTime);
                                record.Amount = Convert.ToDouble(resObj.amount);
                                record.ShopCode = resObj.merchantCode;
                                record.ShopName = resObj.merchantName;
                                record.TicketNumber = resObj.billserialnumber;
                                record.TradeTime = tradeTime;
                                record.PosID = resObj.deskno;
                                record.Status = Enum.XC.TradeRecordStatus.Doing;
                            }
                            else
                            {
                                record.Status = Enum.XC.TradeRecordStatus.Fail;
                            }
                        }
                        record.UpdateTime = DateTime.Now;
                        if (record.Status == TradeRecordStatus.Doing)
                        {
                            // 扫码积分（走用户中心）
                            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                            {
                                Amount = record.Amount,
                                MallID = record.MallID,
                                OpreateUserID = record.UID,
                                UserID = record.UID,
                                TradeTime = record.TradeTime,
                                TradeSerialNo = record.TicketNumber,
                                //TradeNO = record.TradeNo,
                                ShopCode = record.ShopCode,
                                Channel = 4,
                                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                            });
                            record.Remark = bonusRel.Message;
                            record.Status = Enum.XC.TradeRecordStatus.Success;
                            if (bonusRel.Code == 3 || bonusRel.Code == 8)
                            {
                                record.Status = TradeRecordStatus.Fail;
                                record.Remark = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                            }
                            else if (bonusRel.Code == 7)
                            {
                                record.Status = Enum.XC.TradeRecordStatus.Timeout;
                            }
                            else if (bonusRel.Code != 1)
                            {
                                record.Status = Enum.XC.TradeRecordStatus.Fail;
                                record.Remark = bonusRel.Message;
                            }
                            else
                            {
                                record.Bonus = bonusRel.Data.Bonus;
                            }
                        }

                        var AutoConsume = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                        {
                            MallID = record.MallID,
                            ShopCode = record.ShopCode
                        });
                        if (AutoConsume.Code == 1 && AutoConsume.Data != null)
                        {
                            if (!AutoConsume.Data.IsBonusShop)
                            {
                                record.Remark = "亲，该商户已开通自动积分功能，不支持扫码积分，若您未积分成功请持小票至客服台处理";
                                record.Status = TradeRecordStatus.Fail;
                            }
                        }
                        else
                        {
                            record.Remark = $"获取商户是否自动积分异常：{AutoConsume.Message}";
                            record.Status = TradeRecordStatus.Fail;
                        }
                        await tradeRecordRepository.UpdateOneAsync(e => e.ID == record.ID, record);
                    }
                    catch (Exception)
                    {
                        //  Mc.Util.LocalLog.GetInstance.LogError("执行异常", ex);
                    }
                }
            }).Start();
            return new ResponseModel { };
        }
        public async Task<TradeRecord> UpdateCycleCount(TradeRecord trade)
        {
            return await tradeRecordRepository.FindOneAndUpdateAsync(e => e.ID == trade.ID, Builders<TradeRecord>.Update.Set(e => e.UpdateTime, DateTime.Now)
                .Inc(e => e.Count, 1).Set(e => e.Remark, trade.Remark));
        }
        #endregion


        /// <summary>
        /// 首页配置
        /// </summary>
        /// <param name="baseMallIdRequest"></param>
        /// <returns></returns>
        public async Task<ResponseModel<HomeConfig>> XCHomeConfig(ConfigKeyRequest baseMallIdRequest)
        {
            var result = new ResponseModel<HomeConfig>();
            var entity = await HomeCustomRepostory.GetAsync(x => x.MallID == baseMallIdRequest.Mallid && !x.IsDel);
            if (entity != null)
            {
                result.Data = new HomeConfig()
                {
                    Banners = entity.Banners?.OrderByDescending(x => x.Rank).Select(x => new ContractModel.XC.ImageInfo() { ImageUrl = x.ImageUrl, JumpUrl = x.JumpUrl, Title = x.Title }).ToList(),
                    CircleIcons = entity.CircleIcons?.OrderByDescending(x => x.Rank).Select(x => new ContractModel.XC.ImageInfo() { ImageUrl = x.ImageUrl, JumpUrl = x.JumpUrl, Title = x.Title }).ToList(),
                    FloatIcon = new ContractModel.XC.FloatIcon() { ImageUrl = entity.FloatIcon?.ImageUrl, JumpUrl = entity.FloatIcon?.JumpUrl, Title = entity.FloatIcon?.Title, IsShow = (entity.FloatIcon?.IsShow).HasValue ? entity.FloatIcon.IsShow : false, QrCode = entity.FloatIcon?.QrCode },
                    SquareIcons = entity.SquareIcons?.OrderByDescending(x => x.Rank).Select(x => new ContractModel.XC.ImageInfo() { ImageUrl = x.ImageUrl, JumpUrl = x.JumpUrl, Title = x.Title }).ToList()
                };
                if (result.Data.SquareIcons == null)
                {
                    result.Data.SquareIcons = new List<ContractModel.XC.ImageInfo>();
                }

                var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = baseMallIdRequest.ConfigKey, MallID = 10000 });
                XCWY_CustomRightsConfig XCconfig = null;
                if (config.Code == 1 && config.Data != null)
                {
                    XCconfig = JsonConvert.DeserializeObject<XCWY_CustomRightsConfig>(config.Data.ConfigValue);
                }
                if (XCconfig != null)
                {
                    var Baseentity = await HomeCustomRepostory.GetAsync(x => x.MallID == XCconfig.Mallid && !x.IsDel);
                    if (Baseentity != null)
                    {
                        if (Baseentity.Banners != null && Baseentity.Banners.Count > 0)
                        {
                            var tempBanners = Baseentity.Banners.Take(2).Select(x => new ContractModel.XC.ImageInfo() { ImageUrl = x.ImageUrl, JumpUrl = x.JumpUrl, Title = x.Title });
                            result.Data.Banners.InsertRange(0, tempBanners);
                        }
                        if (Baseentity.SquareIcons != null && Baseentity.SquareIcons.Count > 0)
                        {
                            var tempSquareIcons = Baseentity.SquareIcons.Take(1).Select(x => new ContractModel.XC.ImageInfo() { ImageUrl = x.ImageUrl, JumpUrl = x.JumpUrl, Title = x.Title });
                            result.Data.SquareIcons.InsertRange(0, tempSquareIcons);
                        }
                    }
                }
                result.Data.SquareIcons = result.Data.SquareIcons.Take(2).ToList();
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到首页配置信息";
            }
            return result;
        }

        /// <summary>
        /// 首页配置
        /// </summary>
        /// <param name="baseMallIdRequest"></param>
        /// <returns></returns>
        public async Task<ResponseModel<HomeConfig>> XCGroupHomeADConfig(ConfigKeyRequest baseMallIdRequest)
        {
            var result = new ResponseModel<HomeConfig>();

            var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = baseMallIdRequest.ConfigKey, MallID = 10000 });
            XCWY_CustomRightsConfig XCconfig = null;
            if (config.Code == 1 && config.Data != null)
            {
                XCconfig = JsonConvert.DeserializeObject<XCWY_CustomRightsConfig>(config.Data.ConfigValue);
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到首页配置信息";
                return result;
            }
            if (XCconfig != null)
            {
                var Baseentity = await HomeCustomRepostory.GetAsync(x => x.MallID == XCconfig.Mallid && !x.IsDel);
                if (Baseentity != null)
                {
                    //增加广告位（集团 商场）
                    if (Baseentity.ADIcons != null && Baseentity.ADIcons.Count > 0)
                    {

                        var adIcons = Baseentity.ADIcons.Take(1).Select(x => new ContractModel.XC.ImageInfo() { ImageUrl = x.ImageUrl, JumpUrl = x.JumpUrl, Title = x.Title }).ToList();
                        result.Data = new HomeConfig()
                        {
                            AdIcons = adIcons
                        };
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = "未找到首页广告位配置信息";
                }
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到首页配置信息";
            }
            return result;

        }

        /// <summary>
        /// 热门搜索
        /// </summary>
        /// <param name="baseMallIdRequest"></param>
        /// <returns></returns>
        public async Task<List<string>> XCHotSearch(BaseMallIdRequest baseMallIdRequest)
        {
            var result = new List<string>();
            var hotList = await HotSearchRepostory.GetListAsync(x => x.MallID == baseMallIdRequest.Mallid && !x.IsDel);
            if (hotList != null && hotList.Count > 0)
            {
                result = hotList.Select(x => x.Name).ToList();
            }
            return result;
        }

        /// <summary>
        /// 历史搜索记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<SearchKeyHis>> GetHisSearchKey(GetSearchKey request)
        {
            var searchKeys = await SearchHisRepostory.GetListAsync(x => x.MallID == request.Mallid && x.UserId == request.UID && !x.IsDel);
            return searchKeys.OrderByDescending(x => x.CreateTime).Select(x => new SearchKeyHis(x.CreateTime) { SearchKey = x.SearchKey }).Take(request.NeedCount).ToList();
        }

        /// <summary>
        /// 一键清空历史记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> DelHisSearchKey(BaseMallIdUIDRequest request)
        {
            SearchHisRepostory.UpdateManyAsync(x => x.MallID == request.Mallid && x.UserId == request.UID, Builders<WYSearchHis>.Update.Set(x => x.IsDel, true));
            return true;
        }

        /// <summary>
        /// 添加历史记录
        /// </summary>
        /// <returns></returns>
        public async Task<bool> AddHis(AddSearchKeys request)
        {
            try
            {
                var list = await SearchHisRepostory.GetListAsync(x => x.UserId == request.UID);
                List<WYSearchHis> wYSearchHis = request.SearchProducts.Select(x =>
                {
                    var item = list.FirstOrDefault(k => k.SearchKey == x.SearchKey);
                    if (item != null)
                    {
                        item.CreateTime = x.SearchTime.HasValue ? x.SearchTime.Value : DateTime.Now;
                    }
                    else
                    {
                        item = new WYSearchHis()
                        {
                            IsDel = false,
                            MallID = request.Mallid,
                            SearchKey = x.SearchKey,
                            UserId = request.UID,
                            CreateTime = x.SearchTime.HasValue ? x.SearchTime.Value : DateTime.Now
                        };
                    }
                    return item;
                }).ToList();
                if (wYSearchHis.Count(x => string.IsNullOrEmpty(x.ID)) > 0)
                {
                    await SearchHisRepostory.InsertBatchAsync(wYSearchHis.Where(x => string.IsNullOrEmpty(x.ID)));
                }
                foreach (var item in wYSearchHis.Where(x => !string.IsNullOrEmpty(x.ID)))
                {
                    item.IsDel = false;
                    await SearchHisRepostory.UpdateOneAsync(x => x.ID == item.ID, item);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 吾悦精选配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        private async Task<WYSelectionCustom> getSelectionConfig(long mallid)
        {
            WYSelectionCustom entity = await WYSelectionCustomRepostory.GetAsync(x => x.MallID == mallid);
            return entity;
            //return await CacheUtil.getCache($"WYSelectionCustom_{mallid}.cahce", async () =>
            //{
            //    WYSelectionCustom entity = await WYSelectionCustomRepostory.GetAsync(x => x.MallID == mallid);
            //    return entity;
            //},60*1000);
        }


        /// <summary>
        /// 吾悦精选-头图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<ContractModel.XC.ImageInfo>> WYchoice(BaseMallIdRequest request)
        {
            var entity = await getSelectionConfig(request.Mallid);
            if (entity == null)
            {
                return new List<ContractModel.XC.ImageInfo>();
            }
            return entity.Banners.Select(x => new ContractModel.XC.ImageInfo()
            {
                ImageUrl = x.ImageUrl,
                JumpUrl = x.JumpUrl,
                Title = x.Title
            }).ToList();
        }

        /// <summary>
        /// 吾悦精选，品牌活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PageResponseModel<List<BrandActivity>>> WYBrandActivity(BrandActivityRequest request)
        {
            var entity = await getSelectionConfig(request.Mallid);
            if (entity == null)
            {
                throw new Exception("敬请期待");
            }
            if (entity.BrandModule == null)
            {
                throw new Exception("敬请期待");
            }
            if (entity.BrandModule.Shops == null || entity.BrandModule.Shops.Count == 0)
            {
                throw new Exception("敬请期待");
            }
            var shops = await Mc.Mall.Client.APIClient.GetInstance.GetShopListByIDsAsync(new Mall.Service.ContractModel.GetShopListByIDsRequest()
            {
                MallID = request.Mallid,
                shopIds = entity.BrandModule.Shops.Select(x => x.Id).ToList()
            });
            if (shops.Code != 1)
            {
                throw new Exception(shops.Message);
            }
            List<BrandActivity> brandActivities = entity.BrandModule.Shops.Skip((request.PageInfo.PageIndex - 1) * request.PageInfo.PageSize).Take(request.PageInfo.PageSize).Select(x => new BrandActivity()
            {
                ShopLogo = shops.Data.ShopList.FirstOrDefault(k => k.ShopID == x.Id)?.Logo,
                ShopName = shops.Data.ShopList.FirstOrDefault(k => k.ShopID == x.Id)?.Name,
                CommodityUrl = entity.BrandModule.SelectType == SelectType.Ebusiness ? $"/api/shopping/Product/GetProductList?_mid={request.Mallid}" : "/api/custom/XCWY/TuanList",
                PostData = entity.BrandModule.SelectType == SelectType.Ebusiness ? $"{{\"categoryId\": 0,\"pi\": 1,\"ps\": 3000,\"_sid\": {x.Id}}}" : $"{{\"ShopId\":{x.Id},\"Mallid\":{request.Mallid}}}",
                HasPage = entity.BrandModule.SelectType == SelectType.Ebusiness ? true : false,
                Commodityource = entity.BrandModule.SelectType.ToString()
            }).ToList();
            return new PageResponseModel<List<BrandActivity>>()
            {
                Count = entity.BrandModule.Shops.Count,
                Data = brandActivities.ToList(),
                pageModel = request.PageInfo
            };
        }

        /// <summary>
        /// 对于团购接口的封装
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<XCTuan_m> TuanList(TuanRequest request)
        {
            XCTuan_m result = new XCTuan_m();
            var res = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetShopTuanListAsync(
                new Mc.Tuan.API.ContractModel.GetShopTuanListRequest()
                {
                    MallID = request.Mallid,
                    ShopID = request.ShopId
                }
            );
            if (res.Code == 1)
            {
                DateTime now = DateTime.Now;
                result.ProducList = res.Data.Tuans.Where(x => x.BeginTime <= now && x.EndTime >= now && x.ShowBeginTime <= now && x.ShowEndTime >= now && x.Status == Mall.Enum.Status.Normal && x.ShelfStatus == Tuan.Enum.ShelfStatusType.ShelfOn && x.Stock > 0).OrderByDescending(x => x.Weight).Select(x => new XCTuan()
                {
                    Bonus = 0,
                    ID = x.ID,
                    Name = x.Name,
                    PhotoDefault = x.SmallImage,
                    Price = x.Price
                }).ToList();
                result.page = 1;
                return result;
            }
            else
            {
                throw new Exception(res.Message);
            }
        }

        /// <summary>
        /// 新城吾悦 大会员查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<XCWYCMemberInfoResponse> queryCMemberInfo(QueryCMemberInfoRequest request)
        {
            XCWYCMemberInfoResponse response = new XCWYCMemberInfoResponse { Code = 1 };
            try
            {
                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.mallID,
                    UserID = request.userID
                });
                if (mallCard.Code != 1)
                {
                    response.Code = mallCard.Code;
                    response.Message = mallCard.Message;
                    return response;
                }
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.mallID,
                    UID = request.userID
                });
                string nickName = null, gender = "N";
                if (user.Code == 1 && user.Data != null)
                {
                    nickName = user.Data.NickName;
                    if (user.Data.Gender_New.HasValue)
                    {
                        switch (user.Data.Gender_New.Value)
                        {
                            case Mall.Enum.GenderType.Unknown:
                                gender = "N";
                                break;
                            case Mall.Enum.GenderType.Male:
                                gender = "M";
                                break;
                            case Mall.Enum.GenderType.Female:
                                gender = "F";
                                break;
                            default:
                                gender = "N";
                                break;
                        }
                    }
                }
                request.query = mallCard.Data.RefID.IsNullOrWhiteSpace() ? mallCard.Data.CardNo : mallCard.Data.RefID;
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.mallID,
                    Method = "QueryCMemberInfo",
                    Args = new List<string>()
                    {
                      request.query,
                      mallCard.Data.Mobile,
                      request.wxOpenId.ToNoNullTrim(),
                      request.wxUnionId.ToNoNullTrim(),
                      request.wxServiceId.ToNoNullTrim(),
                      gender,
                      nickName
                    }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Data.IsNullOrWhiteSpace())
                {
                    //未查询到大会员
                    response.Code = 501;
                    return response;
                }
                else
                {
                    var xCWYCMemberInfo = result.Data.ToJsonObject<XCWYCMemberInfoEntity>();
                    if (xCWYCMemberInfo.status == "1")
                    {
                        response.Code = 1;
                        response.Data = xCWYCMemberInfo;
                    }
                    else
                    {
                        response.Code = 502;
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 新城吾悦 大会员注册
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RegisterCMemberResponse> registerCMember(RegisterCMemberRequest request)
        {
            RegisterCMemberResponse response = new RegisterCMemberResponse() { Code = 1 };
            try
            {
                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.mallID,
                    UserID = request.userID
                });
                if (mallCard.Code != 1)
                {
                    response.Code = mallCard.Code;
                    response.Message = mallCard.Message;
                    return response;
                }
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.mallID,
                    UID = request.userID
                });
                string nickName = null, name = null, gender = "N";
                if (user.Code == 1 && user.Data != null)
                {
                    nickName = user.Data.NickName;
                    name = user.Data.UserName;
                    if (user.Data.Gender_New.HasValue)
                    {
                        switch (user.Data.Gender_New.Value)
                        {
                            case Mall.Enum.GenderType.Unknown:
                                gender = "N";
                                break;
                            case Mall.Enum.GenderType.Male:
                                gender = "M";
                                break;
                            case Mall.Enum.GenderType.Female:
                                gender = "F";
                                break;
                            default:
                                gender = "N";
                                break;
                        }
                    }
                }
                var dataSource = 0;
                if (mallCard.Data.DataSource.HasValue)
                {
                    dataSource = (int)mallCard.Data.DataSource;
                }
                string refID = mallCard.Data.RefID.IsNullOrWhiteSpace() ? mallCard.Data.CardNo : mallCard.Data.RefID;
                var param = new
                {
                    businessMemberId = refID,
                    channelCode = dataSource != 0 ? mallCard.Data.DataSource.GetValue() : 0,
                    channelName = dataSource != 0 ? mallCard.Data.DataSource.GetDesc() : "",
                    wxOpenId = request.wxOpenId.ToNoNullTrim(),
                    wxUnionId = request.wxUnionId.ToNoNullTrim(),
                    wxServiceId = request.wxServiceId.ToNoNullTrim(),
                    mobile = mallCard.Data.Mobile,
                    registerTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    nickName = nickName,
                    name = name,
                    gender = gender
                }.ToJson();
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.mallID,
                    Method = "RegisterCMember",
                    Args = new List<string>()
                    {
                      param
                    }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                response.Data = result.Data.ToJsonObject<RegisterCMemberEntity>();
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }



        #region 营销产品对应的券模板的券核销记录
        /// <summary>
        /// 营销产品对应的券模板的券核销记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetCouponListByMarketingProductIDRes>> GetCouponListByMarketingProductID(GetCouponListByMarketingProductIDRequest request)
        {
            if (request.PageSize > 100)
            {
                return new ResponseModel<GetCouponListByMarketingProductIDRes> { Code = 0, Message = "单词最多查询100条" };
            }
            if (request.MarketingProductIDs == null || request.MarketingProductIDs.Count == 0)
            {
                return new ResponseModel<GetCouponListByMarketingProductIDRes> { Code = 0, Message = "营销产品ID不能为空" };
            }
            var relatedCoupons = await marketingProductRelatedCouponRepostory.GetListAsync(e => !e.IsDel && request.MarketingProductIDs.Contains(e.ProductID));
            if (relatedCoupons == null || relatedCoupons.Count == 0)
            {
                return new ResponseModel<GetCouponListByMarketingProductIDRes> { Code = 0, Message = "有营销活动未关联券，请检查。若已关联，请忽略。" };
            }
            var putinCouponIDs = relatedCoupons.Select(e => e.RuleID).ToList();
            var Filter = MLong_CustomRepostory<UserCoupon>.Filter;
            var filter = Filter.Where(e => !e.IsDel && putinCouponIDs.Contains(e.CVRID));
            if (request.MainShopIDs != null && request.MainShopIDs.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => request.MainShopIDs.Contains(e.OperatorMainShopID)));
            }
            if (!string.IsNullOrEmpty(request.MainPrjID))
            {
                filter = Filter.And(filter, Filter.Where(e => e.MainPrjID == request.MainPrjID));
            }

            var coupons = await userCouponRepostory.TupleList(filter, sort: MLong_CustomRepostory<UserCoupon>.Sort.Descending(e => e.CouponID),
                    pageIndex: request.PageIndex, pageSize: request.PageSize);

            return new ResponseModel<GetCouponListByMarketingProductIDRes>
            {
                Code = 1,
                Data = new GetCouponListByMarketingProductIDRes
                {
                    Count = coupons.Item2,
                    Coupons = coupons.Item1.Select(e => new GetCLMPIDModel
                    {
                        MarketingProductID = e.MarketingProductID,
                        CardNo = e.CardNo,
                        CreateTime = e.SendTime,
                        CVRID = e.CVRID,
                        RuleNo = e.RuleNo,
                        ID = e.CouponID,
                        MainPrjID = e.MainPrjID,
                        Mobile = e.Mobile,
                        Name = e.Name,
                        OperatorMainShopID = e.OperatorMainShopID,
                        OperatorMallName = e.OperatorMallName,
                        OperatorName = e.OperatorName,
                        OperatorShopID = e.OperatorShopID,
                        OperatorShopName = e.OperatorShopName,
                        OperatorTime = e.OperatorTime,
                        PlatformType = e.PlatformType,
                        ReceiveState = e.ReceiveState,
                        State = e.State,
                        Type = e.Type,
                        VCode = e.VCode,
                        Verification = e.Verification,
                        VerificationSource = e.VerificationSource,
                        SendChannel = e.SendChannel,
                        SendChannelName = e.SendChannelName
                    }).ToList()
                }
            };
        }


        /// <summary>
        /// 券规则模板查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetCouponTemplateListByMarketingProductIDResult>>> GetCouponTemplateListByMarketingProductID(GetCouponTemplateListByMarketingProductIDRequest request)
        {
            if (request.MarketingProductIDs == null || request.MarketingProductIDs.Count == 0)
            {
                return new ResponseModel<List<GetCouponTemplateListByMarketingProductIDResult>> { Code = 0, Message = "营销产品ID不能为空" };
            }
            var relatedCoupons = await marketingProductRelatedCouponRepostory.GetListAsync(e => !e.IsDel
                && request.MarketingProductIDs.Contains(e.ProductID) && e.PrjMainID == request.MainPrjID);
            if (relatedCoupons == null || relatedCoupons.Count == 0)
            {
                return new ResponseModel<List<GetCouponTemplateListByMarketingProductIDResult>> { Code = 0, Message = "有营销活动未关联券，请检查。若已关联，请忽略。" };
            }
            var couponRules = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleListByIDsAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsParam
            {
                RuleIDs = relatedCoupons.Select(e => e.RuleID).ToList()
            });
            var result = new List<GetCouponTemplateListByMarketingProductIDResult>();
            if (couponRules.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                result = couponRules.Data.Select(e => new GetCouponTemplateListByMarketingProductIDResult
                {
                    Deductible = e.Deductible,
                    DiscountAmount = e.DiscountAmount,
                    FixedDateBegin = e.FixedDateBegin,
                    FixedDateEnd = e.FixedDateEnd,
                    IndateType = (int)e.IndateType,
                    InsteadMoney = e.InsteadMoney,
                    InsteadTime = e.InsteadTime,
                    MallID = e.MallID,
                    Name = e.Name,
                    PlatformType = (int)e.PlatformType,
                    ReduceMoney = e.ReduceMoney,
                    RuleID = e.RuleID,
                    RuleNo = e.RuleNo,
                    SingleCosts = e.SingleCosts,
                    StoreCount = e.StoreCount,
                    Subsidy = e.Subsidy,
                    Subtitle = e.Subtitle,
                    Type = (int)e.Type,
                    ValidityDateDesc = e.ValidityDateDesc,
                    MarketingProductID = relatedCoupons.FirstOrDefault(f => f.RuleID == e.RuleID)?.ProductID
                }).ToList();
            }
            return new ResponseModel<List<GetCouponTemplateListByMarketingProductIDResult>> { Code = 1, Data = result };
        }

        /// <summary>
        /// 重新关联券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> RefreshMarketingProductBindCoupon(RefreshMarketingProductBindCouponByRelatedCouponIDRequest request)
        {
            return await WuYueCMemberService.RefreshMarketingProductBindCoupon(request);
        }

        /// <summary>
        /// 团购绑定关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetMarketingProductBindListByMainPrjIDRes>> GetMarketingProductBindListByMainPrjID(GetMarketingProductBindListByMainPrjIDRequest request)
        {
            var relatedCoupons = await marketingProductRelatedCouponRepostory.GetListAsync(Builders<MarketingProductRelatedCoupon>.Filter.Where(e => !e.IsDel
                && e.PrjMainID == request.MainPrjID && e.Status == Mall.Enum.Status.Normal),
                sort: Builders<MarketingProductRelatedCoupon>.Sort.Descending(e => e.CreateTime)
                , limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            if (relatedCoupons == null || relatedCoupons.Count() == 0)
            {
                return new ResponseModel<GetMarketingProductBindListByMainPrjIDRes> { Code = 0, Message = "项目未关联营销活动，请检查。若已关联，请忽略。" };
            }

            var count = await marketingProductRelatedCouponRepostory.CountAsync(e => !e.IsDel
                && e.PrjMainID == request.MainPrjID && e.Status == Mall.Enum.Status.Normal);

            var result = relatedCoupons.Where(e => e.Coupon != null).Select(e => new GetMarketingProductBindListByMainPrjIDResult
            {
                PrjMainID = request.MainPrjID,
                IsGroupOn = e.IsGroupOn,
                GroupOnID = e.GroupOn?.GroupOnID ?? 0,
                GroupOnName = e.GroupOn?.GroupOnName,
                CouponName = e.Coupon.Name,
                CouponRuleID = e.RuleID,
                CouponRuleNo = e.RuleNo,
                Period = e.Period,
                ProductID = e.ProductID,
                ProductName = e.ProductName,
                Scheduling = e.Scheduling,
                SchedulingID = e.SchedulingID
            }).ToList();
            return new ResponseModel<GetMarketingProductBindListByMainPrjIDRes>
            {
                Code = 1,
                Data = new GetMarketingProductBindListByMainPrjIDRes
                {
                    Count = count,
                    Data = result
                }
            };
        }
        #endregion

        #region 会员月消费账单
        /// <summary>
        /// 会员月消费账单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetMemberMonthConsumeBill>> GetMemberMonthConsumeBill(BaseMallIdUIDRequest request)
        {
            var result = new GetMemberMonthConsumeBill();

            var mallCardReq = new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Mallid, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                return new ResponseModel<GetMemberMonthConsumeBill> { Code = mallCardRes.Code, Message = mallCardRes.Message };
            }
            request.CardNo = mallCardRes.Data.CardNo;

            var billData = await monthConsumeBill.GetAsync(e => e.MallID == request.Mallid && e.CardNo == request.CardNo);
            if (billData == null)
            {
                return new ResponseModel<GetMemberMonthConsumeBill> { Code = 0, Message = "当前用户没有消费账单" };
            }
            try
            {
                result = Mc.Util.ModelConverter.ConvertObject<XCWYMonthConsume, GetMemberMonthConsumeBill>(billData);
                result.CardTitle = mallCardRes.Data.CardTitle;
                return new ResponseModel<GetMemberMonthConsumeBill> { Code = 1, Data = result };
            }
            catch
            {
                return new ResponseModel<GetMemberMonthConsumeBill> { Code = 0, Message = "消费账单异常" };
            }
        }
        #endregion


        #region  新城定制首页 集团商场 轮播图配置
        /// <summary>
        /// 新城定制首页 集团商场 轮播图配置
        /// </summary>
        /// <param name="baseMallIdRequest"></param>
        /// <returns></returns>
        public async Task<ResponseModel<HomeConfig>> XCGroupHomeBannerConfig(ConfigKeyRequest baseMallIdRequest)
        {
            var result = new ResponseModel<HomeConfig>();
            result.Data = new HomeConfig()
            {
                Banners = new List<ContractModel.XC.ImageInfo>()
            };
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = baseMallIdRequest.ConfigKey, MallID = 10000 });
            XCWY_CustomRightsConfig XCconfig = null;
            if (config.Code == 1 && config.Data != null)
            {
                XCconfig = JsonConvert.DeserializeObject<XCWY_CustomRightsConfig>(config.Data.ConfigValue);
            }
            if (XCconfig == null)
            {
                result.Code = 0;
                result.Data = null;
                result.Message = "未找到配置信息";
                return result;
            }

            var Baseentity = await HomeCustomRepostory.GetAsync(x => x.MallID == XCconfig.Mallid && !x.IsDel);
            if (Baseentity != null)
            {
                if (Baseentity.Banners != null && Baseentity.Banners.Count > 0)
                {
                    var tempBanners = Baseentity.Banners.Take(2).Select(x => new ContractModel.XC.ImageInfo() { ImageUrl = x.ImageUrl, JumpUrl = x.JumpUrl, Title = x.Title });
                    result.Data.Banners.InsertRange(0, tempBanners);
                }
            }
            else
            {
                result.Code = 0;
                result.Data = null;
                result.Message = "未找到首页配置信息";
                return result;
            }


            return result;
        }

        public async Task MarketingProductSync()
        {
            // 分页操作
            var pageIndex = 1;
            var pageSize = 50;
        ReListLog:
            var releateList = await marketingProductRelatedCouponRepostory.GetListAsync(e => e.IsDel == false && e.Status != Mall.Enum.Status.Deleted, sortExp: e => e.ID, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            if (releateList != null && releateList.Count > 0)
            {
                foreach (var releate in releateList)
                {
                    var log = new UserCouponSyncLog
                    {
                        MallID = releate.MallID,
                        Creator = "自动刷新",
                        CreatorID = 0,
                        CreateTime = DateTime.Now,
                        RCID = releate.ID,
                        SyncType = 1,
                        State = ClientUser.Enum.SyncState.Processing
                    };
                    await userCouponSyncLogRepostory.FindOneAndUpdateAsync(e => e.MallID == log.MallID && e.RCID == log.RCID && e.SyncType == 1, log, isUpsert: true);
                }
                if (releateList.Count == pageSize)
                {
                    pageIndex += 1;
                    goto ReListLog;
                }
            }
        }

        public async Task MarketingCouponRefresh()
        {
            var syncLogs = await userCouponSyncLogRepostory.GetListAsync(e => e.State == ClientUser.Enum.SyncState.Processing, sortExp: e => e.CreateTime, limit: 20);
            if (syncLogs != null && syncLogs.Count > 0)
            {
                var groupids = syncLogs.Where(e => !string.IsNullOrEmpty(e.GroupID)).Select(e => e.GroupID).ToList();
                var rcids = syncLogs.Where(e => e.RCID > 0).Select(e => e.RCID).ToList();
                // 分组ids
                if (groupids.Count > 0 || rcids.Count > 0)
                {
                    var filter = Builders<MarketingProductRelatedCoupon>.Filter.Where(e => e.IsDel == false && e.Status != Mall.Enum.Status.Deleted);
                    if (groupids.Count > 0 && rcids.Count > 0)
                    {
                        filter = Builders<MarketingProductRelatedCoupon>.Filter.And(filter,
                            Builders<MarketingProductRelatedCoupon>.Filter.Where(e => groupids.Contains(e.GroupID) || rcids.Contains(e.ID)));
                    }
                    else if (groupids.Count > 0)
                    {
                        filter = Builders<MarketingProductRelatedCoupon>.Filter.And(filter, Builders<MarketingProductRelatedCoupon>.Filter.Where(e => groupids.Contains(e.GroupID)));
                    }
                    else if (rcids.Count > 0)
                    {
                        filter = Builders<MarketingProductRelatedCoupon>.Filter.And(filter, Builders<MarketingProductRelatedCoupon>.Filter.Where(e => rcids.Contains(e.ID)));
                    }
                    var releateList = await marketingProductRelatedCouponRepostory.GetListAsync(filter);
                    if (releateList != null && releateList.Count > 0)
                    {
                        foreach (var releate in releateList)
                        {
                            await ReSyncCouponListByMPRC(releate);
                        }
                        // 清除log
                        var logids = syncLogs.Select(e => e.ID).ToList();
                        await userCouponSyncLogRepostory.UpdateManyAsync(e => logids.Contains(e.ID),
                            Builders<UserCouponSyncLog>.Update.Set(e => e.State, ClientUser.Enum.SyncState.Success)
                            .Set(e => e.OperatorTime, DateTime.Now));
                    }
                }
            }
        }


        /// <summary>
        /// 通过绑定的营销活动重新同步券信息
        /// </summary>
        /// <returns></returns>
        public async Task ReSyncCouponListByMPRC(MarketingProductRelatedCoupon releate)
        {
            long pageId = 0;
            // 首先设置为删除态
            await userCouponRepostory.UpdateManyAsync(e => e.MallID == releate.MallID && e.RuleNo == releate.RuleNo,
                        Builders<UserCoupon>.Update.Set(e => e.IsDel, true));
        RefreshCouponList:
            var couponList = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByRule(new Coupon.API.ContractModel.DTO.V1.Custom.GetCouponListByRuleRequest
            {
                MallID = releate.MallID,
                PageID = pageId,
                PageSize = 100,
                RuleNo = releate.RuleNo,
                UseState = CouponCenter.Enum.UseCouponState.Used
            });

            if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Success && couponList.Data != null && couponList.Data.CouponList != null)
            {
                foreach (var coupon in couponList.Data.CouponList)
                {
                    var exist_coupon = await userCouponRepostory.GetAsync(e => e.MallID == releate.MallID && e.CouponID == coupon.CouponID);
                    if (exist_coupon == null)
                    {
                        exist_coupon = new UserCoupon
                        {
                            CardNo = coupon.CardNo,
                            CouponID = coupon.CouponID,
                            CVRID = coupon.RuleID,
                            MallID = releate.MallID,
                            Mobile = coupon.Mobile,
                            PlatformType = 1,
                            ReceiveState = 1,
                            State = 1,
                            UserId = coupon.UserID
                        };
                    }
                    exist_coupon.Name = coupon.Name;
                    exist_coupon.SendTime = coupon.SendTime;
                    exist_coupon.UpdateTime = DateTime.Now;
                    exist_coupon.VCode = coupon.VCode;
                    exist_coupon.OperatorShopID = coupon.OperatorShopID;
                    exist_coupon.OperatorShopName = coupon.OperatorShopName;
                    exist_coupon.OperatorMallID = coupon.OperatorMallID;
                    exist_coupon.OperatorMallName = coupon.OperatorMallName;
                    exist_coupon.OperatorTime = coupon.OperatorTime;
                    exist_coupon.OperatorName = coupon.OperatorName;
                    exist_coupon.Verification = (int)coupon.Verification;
                    exist_coupon.VerificationSource = (int)coupon.VerificationSource;
                    exist_coupon.Type = (int)coupon.Type;
                    exist_coupon.MarketingProductID = releate.ProductID;
                    exist_coupon.RelatedCouponID = releate.ID;
                    exist_coupon.RuleNo = coupon.RuleNo;
                    exist_coupon.IsDel = false;
                    exist_coupon.SendChannel = (int)coupon.SendChannel;
                    exist_coupon.SendChannelName = coupon.SendChannel.GetDesc();
                    exist_coupon.ThirdPartyID = coupon.ThirdPartyID;
                    exist_coupon.ThirdPartyName = coupon.ThirdPartyName;

                    var releate_mall = await GetMallMainID(exist_coupon.MallID);
                    if (!string.IsNullOrEmpty(releate_mall.MainID))
                    {
                        exist_coupon.MainPrjID = releate_mall.MainID;
                    }
                    if (exist_coupon.OperatorShopID > 0)
                    {
                        var releate_shop = await GetShopMainID(exist_coupon.MallID, exist_coupon.OperatorShopID);
                        if (!string.IsNullOrEmpty(releate_shop.MainID))
                        {
                            exist_coupon.OperatorMainShopID = releate_shop.MainID;
                        }
                    }
                    await userCouponRepostory.FindOneAndUpdateAsync(e => e.MallID == exist_coupon.MallID && e.CouponID == coupon.CouponID, exist_coupon, isUpsert: true);
                }
                if (couponList.Data.CouponList.Count >= 100)
                {
                    pageId = couponList.Data.PageID;
                    goto RefreshCouponList;
                }
            }
        }

        /// <summary>
        /// 查询商户主数据ID
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<MainDataModel> GetMallMainID(long mid)
        {
            var cache_key = $"MallMainID:{mid}";
            var result = await redisCacheService.GetAsync<MainDataModel>(cache_key);
            if (result == null)
            {
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                { MallID = mid });
                result = new MainDataModel
                {
                    ID = mid,
                    MainID = mall.Data?.MainID
                };
                await redisCacheService.SetAsync(cache_key, result, TimeSpan.FromHours(1));
            }
            return result;
        }

        public async Task<MainDataModel> GetShopMainID(long mid, long sid)
        {
            var cache_key = $"ShopMainID:{mid}_{sid}";
            var result = await redisCacheService.GetAsync<MainDataModel>(cache_key);
            if (result == null)
            {
                var shop = Mc.Mall.Client.APIClient.GetInstance.GetShopInfo(new Mall.Service.ContractModel.GetShopInfoRequest
                {
                    MallID = mid,
                    ShopID = sid,
                    IsIgoredStatus = true
                });
                result = new MainDataModel
                {
                    ID = sid,
                    MainID = shop.Data?.MainID
                };
                await redisCacheService.SetAsync(cache_key, result, TimeSpan.FromHours(1));
            }
            return result;
        }
        #endregion 新城定制首页 集团商场 轮播图配置

    }
}
