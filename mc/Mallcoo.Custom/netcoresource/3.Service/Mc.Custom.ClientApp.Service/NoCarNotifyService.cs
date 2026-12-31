using Mc.ClientUser.Cache;
using Mc.Custom.ClientApp.Repository.Lease;
using Mc.Custom.ClientApp.Repository.NoCarNotify;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.NoCarNotify;
using Mc.Custom.Entity.NoCarNotify;
using Mc.Custom.Enum;
using Mc.Custom.Util;
using Mc.MallCardHelper;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.API.Service
{
    public class NoCarNotifyService
    {
        private static CacheBase redisCacheService => ServiceContainer.Resolve<CacheBase>();
        private static NoPlateNoRecordRepo noPlateNoRecordRepo => ServiceContainer.Resolve<NoPlateNoRecordRepo>();

        public static async Task<NoCarNotifyResponse> NoCarNotify(NoCarNotifyRequest request)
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
            var parkList_res = await Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkListAsync(new Park.Service.ContractModel.GetParkListRequest
            {
                MallID = request.MallID
            });
            if (parkList_res.Code != 1 || parkList_res.Data == null || parkList_res.Data.Count == 0)
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请先配置停车场!"
                };
            }
            var parkInfo = parkList_res.Data.FirstOrDefault(e => e.ParkCode == request.ParkCode);
            if (parkInfo == null)
            {
                return new NoCarNotifyResponse
                {
                    Code = 0,
                    Message = "请先配置停车场编号!"
                };
            }
            var parkId = parkInfo.ID;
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
            var method = "";
            var param = "";
            if (request.Supplier == "kt")
            {
                method = "KtNoCarNotify";
            }
            #region 安满能 科拓V2版本无牌车
            else if (request.Supplier == "sl" || request.Supplier == "kt2")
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
                    await noPlateNoRecordRepo.Repository().InsertAsync(new NoPlateNoRecord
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
                    var lastOut = await noPlateNoRecordRepo.Repository().GetAsync(Builders<NoPlateNoRecord>.Filter.Where(e => e.MallID == request.MallID
                        && e.OpenID == request.OpenID
                        && e.ParkCode == request.ParkCode
                        && e.NoCarStatus == NoCarStatus.ComeOut
                        && e.CreateTime > DateTime.Now.AddMinutes(-5)), sort: Builders<NoPlateNoRecord>.Sort.Descending(e => e.CreateTime));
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

            var virtualCar = JsonConvert.DeserializeObject<NoPlateCarModel>(notifyRes.Data);
            // 进场or出场
            await noPlateNoRecordRepo.Repository().InsertAsync(new NoPlateNoRecord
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
        public static async Task<MQNoResultResponse> UnlicensedCarRealOut_KT3(long mallID, string plateNo)
        {
            var lastOut = await noPlateNoRecordRepo.Repository().GetAsync(Builders<NoPlateNoRecord>.Filter.Where(e => e.MallID == mallID
                        && e.VirtualCar.Plate == plateNo
                        && e.NoCarStatus == NoCarStatus.ComeOut
                        && e.NoCarOutStatus == NoCarOutStatus.In), sort: Builders<NoPlateNoRecord>.Sort.Descending(e => e.CreateTime));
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
                await noPlateNoRecordRepo.Repository().UpdateOneAsync(e => e.ID == lastOut.ID, lastOut);
                return new MQNoResultResponse { Code = 1 };
            }
            return new MQNoResultResponse { Code = 0, Message = "出场失败:" + outRes.Message };
        }

        public static void PayParkFeeNotify(string data)
        {
            new Task(async () =>
            {
                try
                {
                    var payFee = JsonConvert.DeserializeObject<MQPayParkFeeMsgModel>(data);
                    await UnlicensedCarRealOut_KT3(payFee.MallID, !string.IsNullOrEmpty(payFee.Barcode) ? payFee.Barcode : payFee.PlateNo);
                }
                catch (Exception ex) { }
            }).Start();
        }


        /// <summary>
        /// 无牌车入场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<NoCarNotifyResponse> UnlicensedCarInOrOut(NoCarNotifyRequest request)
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
                var parkList_res = await Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkListAsync(new Park.Service.ContractModel.GetParkListRequest
                {
                    MallID = request.MallID
                });
                if (parkList_res.Code != 1 || parkList_res.Data == null || parkList_res.Data.Count == 0)
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = "请先配置停车场!"
                    };
                }
                var parkInfo = parkList_res.Data.FirstOrDefault(e => e.ParkCode == request.ParkCode);
                if (parkInfo == null)
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = "请先配置停车场编号!"
                    };
                }
                var parkId = parkInfo.ID;

                if (request.Supplier == "kt3")
                {
                    return await UnlicensedCarInOut_KT3(request, parkId);
                }
                else if (request.Supplier == "ydt")
                {
                    // 一点停
                    return await YDTNoCarNotify(request, parkId, notify_key);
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
        /// 一点停定制逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <param name="notify_key"></param>
        /// <returns></returns>
        public static async Task<NoCarNotifyResponse> YDTNoCarNotify(NoCarNotifyRequest request, long parkId, string notify_key)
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
                            Plate = notifyRes.Data.GetJsonString("carCode"),
                            licenseType = 1
                        };
                        if (string.IsNullOrEmpty(virtualCar.Plate))
                        {
                            virtualCar.Plate = notifyRes.Data.GetJsonString("selfInRandomCode");
                            virtualCar.licenseType = 2;
                        }


                        // 进场
                        await noPlateNoRecordRepo.Repository().InsertAsync(new NoPlateNoRecord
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

                var outPlateNo = request.OpenID;
                var parkingFee = 0D;

                var isVirtual = false;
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

                if (outNotifyRes.Data.GetJsonString("code") != "0" && outNotifyRes.Data.GetJsonString("code") != "3")
                {
                    return new NoCarNotifyResponse
                    {
                        Code = 0,
                        Message = outNotifyRes.Data.GetJsonString("msg")
                    };
                }

                outPlateNo = outNotifyRes.Data.GetJsonString("carCode");
                isVirtual = string.IsNullOrEmpty(outPlateNo);
                if (isVirtual)
                    outPlateNo = outNotifyRes.Data.GetJsonString("selfOutRandomCode");
                // 查询费用
                var parkFeeRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "Sim_GetParkFee",
                    Args = new List<string> { request.ParkCode, isVirtual ? "" : outPlateNo, isVirtual ? outPlateNo : "" }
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
                await noPlateNoRecordRepo.Repository().InsertAsync(new NoPlateNoRecord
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
                        Plate = outPlateNo,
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
        /// 无牌车出入场-科拓
        /// </summary>
        /// <param name="request"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public static async Task<NoCarNotifyResponse> UnlicensedCarInOut_KT3(NoCarNotifyRequest request,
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
                await noPlateNoRecordRepo.Repository().InsertAsync(outRecord);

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
            await noPlateNoRecordRepo.Repository().InsertAsync(new NoPlateNoRecord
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

    }
}
