using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Code;
using System.ComponentModel;
using Newtonsoft.Json;
using Mc.Custom.Enum.Parking;
using Mc.Custom.Entity.Parking;
using Mc.Mall.Code;

namespace Mc.Custom.ClientApp.Service.TrdData
{
    /// <summary>
    /// 科拓
    /// </summary>
    public class KeytopService : ParkingReservation.ITrdParkingReservation
    {
        const string ExConfig_APIAuth = "Keytop_APIAuth";
        const string ExMallConfig_TrdDataSyncToBI = "Keytop_McOpen10App_ToBI";
        const string ExMallConfig_TrdDataSyncToBIErrorToEmail = "Keytop_ToBI_ErrorToEmail";

        const string TrdAnyMethod_GetCarInoutInfo = "KeytopGetCarInoutInfo";
        const string TrdAnyMethod_GetParkingPaymentList = "KeytopGetParkingPaymentList";
        const string TrdAnyMethod_GetParkingFlowReport = "KeytopGetParkingFlowReport";

        const string TrdAnyMallCard_AreaFreeParkingSpace = "AreaFreeParkingSpace";

        private const int SendToBIPageSize = 20;
        private KeytopAPIAuth keytopAPIAuth = new KeytopAPIAuth();
        JsonSerializerSettings setting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore };


        #region 接口

        #region 车场进出
        /// <summary>
        /// 获取查询进出记录明细
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<GetCarInoutInfoResponse.CarInoutInfoDetailItem>> GetCarInoutInfo(long mallId, DateTime startTime, DateTime endTime)
        {
            var res = new List<GetCarInoutInfoResponse.CarInoutInfoDetailItem>();
            for (int capFlag = 0; capFlag < 2; capFlag++)
            {
                var request = new GetCarInoutInfoRequest()
                {
                    startTime = startTime.ToDateTimeString(),
                    endTime = endTime.ToDateTimeString(),
                    pageIndex = 1,
                    pageSize = 1000,
                    capFlag = capFlag,
                };
                int getSize;
                do
                {
                    await Sign(request, mallId);
                    var trdRes = await TrdAnyAsync<GetCarInoutInfoResponse>(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = mallId,
                        Method = TrdAnyMethod_GetCarInoutInfo,
                        Args = new List<string>
                    {
                        "1.0.0",
                        JsonConvert.SerializeObject(request),
                    }
                    });
                    if (trdRes.Item1 && trdRes.Item2 != null && trdRes.Item2.detailList != null)
                    {
                        getSize = trdRes.Item2.detailList.Count;
                        request.pageIndex++;
                        foreach (var item in trdRes.Item2.detailList)
                        {
                            res.Add(item);
                        }
                    }
                    else
                    {
                        break;
                    }
                }
                while (getSize == request.pageSize);
            }
            return res;
        }

        public async Task<List<GetParkingPaymentListResponse.ParkingPaymentListItem>> GetParkingPaymentList(long mallId, DateTime startTime, DateTime endTime)
        {
            var request = new GetParkingPaymentListRequest()
            {
                startTime = startTime.ToDateTimeString(),
                endTime = endTime.ToDateTimeString(),
                pageIndex = 1,
                pageSize = 1000,
            };
            var res = new List<GetParkingPaymentListResponse.ParkingPaymentListItem>();
            int getSize;
            do
            {
                await Sign(request, mallId);
                var trdRes = await TrdAnyAsync<GetParkingPaymentListResponse>(new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = TrdAnyMethod_GetParkingPaymentList,
                    Args = new List<string>
                    {
                        "1.0.0",
                        JsonConvert.SerializeObject(request),
                    }
                });
                if (trdRes.Item1 && trdRes.Item2 != null && trdRes.Item2.plateList != null)
                {
                    getSize = trdRes.Item2.plateList.Count;
                    request.pageIndex++;
                    foreach (var item in trdRes.Item2.plateList)
                    {
                        res.Add(item);
                    }
                }
                else
                {
                    break;
                }
            }
            while (getSize == request.pageSize);
            return res;
        }


        /// <summary>
        /// 查询进出记录明细
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mcOpenAppSetting"></param>
        /// <param name="func"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<string>> GetCarInoutInfo(long mallId, Entity.OpenPlatform.AppSetting mcOpenAppSetting, Func<IEnumerable<GetCarInoutInfoResponse.CarInoutInfoDetailItem>, Entity.OpenPlatform.AppSetting, Task<List<string>>> func, DateTime startTime, DateTime endTime)
        {
            var res = new List<string>();
            for (int capFlag = 0; capFlag < 2; capFlag++)
            {
                var request = new GetCarInoutInfoRequest()
                {
                    startTime = startTime.ToDateTimeString(),
                    endTime = endTime.ToDateTimeString(),
                    pageIndex = 1,
                    pageSize = 1000,
                    capFlag = capFlag,
                };
                int getSize;
                do
                {
                    await Sign(request, mallId);
                    var trdRes = await TrdAnyAsync<GetCarInoutInfoResponse>(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = mallId,
                        Method = TrdAnyMethod_GetCarInoutInfo,
                        Args = new List<string>
                    {
                        "1.0.0",
                        JsonConvert.SerializeObject(request),
                    }
                    });
                    if (trdRes.Item1 && trdRes.Item2 != null && trdRes.Item2.detailList != null)
                    {
                        getSize = trdRes.Item2.detailList.Count;
                        request.pageIndex++;
                        for (int i = 0; i < trdRes.Item2.detailList.Count; i += SendToBIPageSize)
                        {
                            var _t = trdRes.Item2.detailList.Skip(i).Take(SendToBIPageSize);
                            var _r = await func(_t, mcOpenAppSetting);
                            foreach (var item in _r)
                            {
                                res.Add(item);
                            }
                        }
                        //var _r = await func(trdRes.Item2.detailList, mcOpenAppSetting);
                        //foreach (var item in _r)
                        //{
                        //    res.Add(item);
                        //}
                    }
                    else
                    {
                        break;
                    }
                }
                while (getSize == request.pageSize);
            }
            return res;
        }

        #endregion

        #region 缴费
        /// <summary>
        /// 获取缴费记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mcOpenAppSetting"></param>
        /// <param name="func"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task GetParkingPaymentList(long mallId, Entity.OpenPlatform.AppSetting mcOpenAppSetting, Func<IEnumerable<GetParkingPaymentListResponse.ParkingPaymentListItem>, Entity.OpenPlatform.AppSetting, Task> func, DateTime startTime, DateTime endTime)
        {
            var request = new GetParkingPaymentListRequest()
            {
                startTime = startTime.ToDateTimeString(),
                endTime = endTime.ToDateTimeString(),
                pageIndex = 1,
                pageSize = 1000,
            };
            int getSize;
            do
            {
                await Sign(request, mallId);
                var trdRes = await TrdAnyAsync<GetParkingPaymentListResponse>(new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = TrdAnyMethod_GetParkingPaymentList,
                    Args = new List<string>
                    {
                        "1.0.0",
                        JsonConvert.SerializeObject(request),
                    }
                });
                if (trdRes.Item1 && trdRes.Item2 != null && trdRes.Item2.plateList != null)
                {
                    getSize = trdRes.Item2.plateList.Count;
                    request.pageIndex++;
                    for (int i = 0; i < trdRes.Item2.plateList.Count; i += SendToBIPageSize)
                    {
                        var _t = trdRes.Item2.plateList.Skip(i).Take(SendToBIPageSize);
                        var tasks = new List<Task>();
                        await func(_t, mcOpenAppSetting);
                    }

                }
                else
                {
                    break;
                }
            }
            while (getSize == request.pageSize);
        }

        #endregion

        #region 报表接口
        /// <summary>
        /// 查询时间段收入、车流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<GetParkingFlowReportResponse> GetParkingFlowReport(long mallId, DateTime startTime, DateTime endTime)
        {
            var request = new GetParkingFlowReportRequest()
            {
                startTime = startTime.ToDateTimeString(),
                endTime = endTime.ToDateTimeString(),
            };
            await Sign(request, mallId);
            //var res = new GetParkingFlowReportResponse();

            var trdRes = await TrdAnyAsync<GetParkingFlowReportResponse>(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_GetParkingFlowReport,
                Args = new List<string>
                    {
                        "1.0.0",
                        JsonConvert.SerializeObject(request),
                    }
            });
            if (trdRes.Item1 && trdRes.Item2 != null)
            {
                return trdRes.Item2;
            }

            return new GetParkingFlowReportResponse();
        }

        #endregion

        #region 预约车接口

        /// <summary>
        /// 预定车位查询接口
        /// </summary>
        /// <returns></returns>
        public async Task<GetReservableInfoResponse> GetReservableInfo(long mallId, DateTime enterTime, DateTime? leaveTime = null)
        {
            //var keytopAPIAuth = await GetAPIAuth(mallId);
            var request = new GetReservableInfoRequest()
            {
                enterTime = DateTime.Now.ToDateTimeString(),
                //endTime = endTime.ToDateTimeString(),
            };
            await Sign(request, mallId);
            var res = await TrdAnyAsync<GetReservableInfoResponse>(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = "GetReservableInfo",
                Args = new List<string>()
                {
                    "1.0.0",
                    JsonConvert.SerializeObject(request),
                    //JsonConvert.SerializeObject(new{
                    //    parkId=keytopAPIAuth.ParkId,
                    //    enterTime = enterTime.ToDateTimeString(),
                    //    leaveTime = leaveTime.HasValue?leaveTime.Value.ToDateTimeString():"",
                    //})
                }
            });
            if (res.Item1)
            {
                return res.Item2;
            }
            else
            {
                return new GetReservableInfoResponse();
            }
        }

        /// <summary>
        /// 用户车位预订
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <param name="parkArea"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<FuncResult<bool>> ReserveSpace(long mallId, ParkingReservationNotifyType type, ParkingArea parkArea, ParkingReservationOrder order)
        {
            var response = await TrdAnyMallCard_TrdTool_Async<ReserveSpaceResponse>(
                new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = "ParkingReserve",
                    Args = new List<string>() {
                        JsonConvert.SerializeObject(new{
                            parkId = parkArea.TrdParkId,
                            plateNo = order.PlateNo,
                            type = 1,
                            parkSpace = parkArea.TrdAreaId,//addrId
                            enterTime = order.CreateTime.ToDateTimeString(),//预订入场时间
                            failureTime = order.ReservationTime.Value.ToDateTimeString(),//预订失效时间
                            outtime = order.ReservationTime.Value.AddHours(4).ToDateTimeString(),//默认离场为失效时间4小时后
                            flag = 0,
                            cardType = 100,//车牌类型 默认100（标准预约车）
                        }),
                    }
                });
            if (response.Item1)
            {
                order.TrdOrderNo = response.Item2.orderNo;
                return new FuncResult<bool>
                {
                    Success = true,
                    Data = true,
                };
            }


            return new FuncResult<bool> { Success = false };
        }

        /// <summary>
        /// 车位预订取消
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkArea"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<FuncResult<bool>> CancelReserveSpace(long mallId, ParkingArea parkArea, ParkingReservationOrder order)
        {
            var response = await TrdAnyMallCard_TrdTool_Async<object>(
                new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = "CancelParkingReserve",
                    Args = new List<string>() {
                        order.TrdOrderNo,
                        parkArea.TrdParkId,
                    }
                });
            if (response.Item1)
            {
                return new FuncResult<bool>
                {
                    Success = true,
                    Data = false,
                    //Message = response.Message
                };
            }

            return new FuncResult<bool> { Success = false };
        }

        /// <summary>
        /// 预约订单状态变更通知车场接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <param name="parkArea"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<FuncResult<bool>> NotifyParking(long mallId, ParkingReservationNotifyType type, ParkingArea parkArea, ParkingReservationOrder order)
        {
            switch (type)
            {
                case ParkingReservationNotifyType.Success:
                    return await ReserveSpace(mallId, type, parkArea, order);
                case ParkingReservationNotifyType.Cancel:
                    return await CancelReserveSpace(mallId, parkArea, order);
                default:
                    return new FuncResult<bool> { Success = false };
            }
        }

        #endregion

        /// <summary>
        /// 剩余车位查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="enterTime"></param>
        /// <param name="leaveTime"></param>
        /// <returns></returns>
        public async Task<GetAreaFreeSpaceNumResponse> GetAreaFreeSpaceNum(long mallId, DateTime enterTime, DateTime? leaveTime = null)
        {
            var keytopAPIAuth = await GetAPIAuth(mallId);
            var res = await TrdAnyMallCard_TrdTool_Async<GetAreaFreeSpaceNumResponse>(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMallCard_AreaFreeParkingSpace,
                Args = new List<string>()
                {
                    keytopAPIAuth.ParkId
                }
            });
            if (res.Item1)
            {
                return res.Item2;
            }
            else
            {
                return new GetAreaFreeSpaceNumResponse();
            }
        }

        /// <summary>
        /// 调用第三方接口 - Any
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="anyParam"></param>
        /// <returns></returns>
        public async Task<(bool, T, string, MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>)> TrdAnyAsync<T>(MVip.Contract.Param.AnyParam anyParam)
        {
            var anyRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(anyParam);
            if (anyRes.Code == 1)
            {
                if (anyRes.Data.IsSuccess)
                {
                    var res = JsonConvert.DeserializeObject<KeytopBaseResponse>(anyRes.Data.Response);
                    var resData = JsonConvert.DeserializeObject<T>(res.data);
                    return (true, resData, "", anyRes);
                }
                return (false, default(T), anyRes.Data.ExceptionMessage, anyRes);
            }
            return (false, default(T), anyRes.Message, anyRes);
        }

        /// <summary>
        /// 调用第三方接口 - AnyMallCard
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="anyParam"></param>
        /// <returns></returns>
        public async Task<(bool, T, string, MVip.Contract.Model.ApiResult<string>)> TrdAnyMallCardAsync<T>(MVip.Contract.Param.AnyParam anyParam)
        {
            var anyRes = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(anyParam);
            if (anyRes.Code == 1)
            {
                var res = JsonConvert.DeserializeObject<KeytopBaseResponse>(anyRes.Data);
                var resData = JsonConvert.DeserializeObject<T>(res.data);
                return (true, resData, "", anyRes);
            }
            return (false, default(T), anyRes.Message, anyRes);
        }

        /// <summary>
        /// 调用第三方接口 - AnyMallCard
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="anyParam"></param>
        /// <returns></returns>
        public async Task<(bool, T, string, MVip.Contract.Model.ApiResult<string>)> TrdAnyMallCard_TrdTool_Async<T>(MVip.Contract.Param.AnyParam anyParam)
        {
            var anyRes = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(anyParam);
            if (anyRes.Code == 1)
            {
                var resData = JsonConvert.DeserializeObject<T>(anyRes.Data);
                return (true, resData, "", anyRes);
            }
            return (false, default(T), anyRes.Message, anyRes);
        }




        #endregion

        #region 推送到BI
        /// <summary>
        /// 推送进出场数据到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<string>> SendCarInoutInfoToBI(long mallId, DateTime startTime, DateTime endTime)
        {
            var res = new List<string>();
            var openAppConfigRes = await MallExtentionConfigService.GetMallExtentionConfigMcOpen10AppSetting(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_TrdDataSyncToBI,
            });
            #region 本地调试
#if DEBUG

            openAppConfigRes = new Tuple<bool, Entity.OpenPlatform.AppSetting>(true, new Entity.OpenPlatform.AppSetting()
            {
                AppId = "60e5bb1a1c415a2340f6d8bf",
                PublicKey = "TanHni",
                PrivateKey = "56fb897df4bc437",
            });
#endif
            #endregion
            if (!openAppConfigRes.Item1)
            {
                return new List<string>();
            }

            //var carIOInfos = await GetCarInoutInfo(mallId, startTime, endTime);
            Func<IEnumerable<GetCarInoutInfoResponse.CarInoutInfoDetailItem>, Entity.OpenPlatform.AppSetting, Task<List<string>>> func = async (items, mcOpenApp) =>
             {
                 var _res = new List<string>();
                 var request = new List<McOpenAPI.McOpenAPI10ContractModel.BIEvent909002>();
                 foreach (var item in items)
                 {
                     if (string.IsNullOrWhiteSpace(item.plateNo))
                     {
                         continue;
                     }
                     var biEventRequest = new McOpenAPI.McOpenAPI10ContractModel.BIEvent909002()
                     {
                         unique_id = $"{item.trafficId}_{item.capFlag}",
                         park_plate_no = item.plateNo,
                         event_scene = "线下",
                         car_type = GetCarType(item.carType),
                         park_attr = GetCarStyle(item.carStyle),
                         time = item.capTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                         //park_name = "长沙大悦城停车场",
                     };
                     switch (item.capFlag)
                     {
                         case 0:
                             biEventRequest.access_direction = "进场";
                             biEventRequest.entrance = item.capPlace;
                             break;
                         case 1:
                             biEventRequest.access_direction = "出场";
                             biEventRequest.exit = item.capPlace;
                             break;
                         default:
                             biEventRequest.access_direction = "未知";
                             break;
                     };
                     request.Add(biEventRequest);
                     //res.Add(new KeyValuePair<string, object>(biEventRequest.unique_id, item));
                 }
                 if (request.Count > 0)
                 {
                     var biRes = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(request, mcOpenApp);
                     if (biRes.Data != null && !string.IsNullOrWhiteSpace(biRes.Data.TraceID))
                     {
                         _res.Add(biRes.Data.TraceID);
                     }
                     else
                     {
                         //重试一次
                         biRes = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(request, mcOpenApp);
                         if (biRes.Data != null && !string.IsNullOrWhiteSpace(biRes.Data.TraceID))
                         {
                             _res.Add(biRes.Data.TraceID);
                         }
                     }
                 }
                 return _res;
             };

            //重试及异常预警提示
            try
            {
                res = await GetCarInoutInfo(mallId, openAppConfigRes.Item2, func, startTime, endTime);
            }
            catch (Exception ex)
            {
                var toEmails = await MallExtentionConfigService.GetMallExtentionConfigValue<string[]>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = mallId,
                    ConfigKey = ExMallConfig_TrdDataSyncToBIErrorToEmail,
                });
                if (toEmails.Item1)
                {
                    //发送错误提醒邮件
                    //new string[] { "wuliuxiao1@jd.com", "yanshun9@jd.com", "caoxiaokang5@jd.com"}
                    await CommonService.GetInstance.SendSysEmail(toEmails.Item2, null, $"停车场出入场数据同步错误【{mallId}】", $"{DateTime.Now.ToDateTimeString()} | {ex.Message}", false);
                    await CommonService.GetInstance.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                    {
                        Type = 7,
                        Exception = ex.Message,
                        StackTrace = ex.StackTrace,
                    });
                }
                res = await GetCarInoutInfo(mallId, openAppConfigRes.Item2, func, startTime, endTime);
            }
            return res;
        }

        /// <summary>
        /// 推送缴费数据到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task SendParkingPaymentListToBI(long mallId, DateTime startTime, DateTime endTime)
        {
            //var res = new List<string>();
            var openAppConfigRes = await MallExtentionConfigService.GetMallExtentionConfigMcOpen10AppSetting(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_TrdDataSyncToBI,
            });
            #region 本地调试
#if DEBUG

            openAppConfigRes = new Tuple<bool, Entity.OpenPlatform.AppSetting>(true, new Entity.OpenPlatform.AppSetting()
            {
                AppId = "60e5bb8ac3b5f52c34799b94",
                PublicKey = "txbUnL",
                PrivateKey = "9617680e85b0717b",
            });
#endif
            #endregion
            if (!openAppConfigRes.Item1)
            {
                return;
            }
            //var parkingPayments = await GetParkingPaymentList(mallId, startTime, endTime);
            Func<IEnumerable<GetParkingPaymentListResponse.ParkingPaymentListItem>, Entity.OpenPlatform.AppSetting, Task> func = async (items, mcOpenApp) =>
             {
                 var request = new List<McOpenAPI.McOpenAPI10ContractModel.BIEvent909001>();
                 foreach (var item in items)
                 {
                     if (string.IsNullOrWhiteSpace(item.plateNo))
                     {
                         continue;
                     }
                     var eventRequest = new McOpenAPI.McOpenAPI10ContractModel.BIEvent909001()
                     {
                         unique_id = item.orderNo,
                         park_plate_no = item.plateNo,
                         in_time = item.inTime.StringToDateTime("yyyy-MM-dd HH:mm:ss"),
                         out_time = item.outTime.StringToDateTime("yyyy-MM-dd HH:mm:ss"),
                         duration = Math.Ceiling(item.parkLong / 60d),
                         car_type = GetCarType(item.carType),
                         payment_type = GetKeytopPayType(item.payType),
                         payment_method = GetKeytopPayMethod(item.payMethod),
                         order_total_price = item.parkFee / 100d,
                         order_id = item.orderNo,
                         payment_time = item.paidTime.StringToDateTime("yyyy-MM-dd HH:mm:ss"),
                         payment_amount = item.paidAmount / 100d,
                         total_free_amount = item.freeMoney / 100d,
                         //event_source = "线下同步",
                         event_scene = "线下",
                         //status = "交易成功",
                         time = item.paidTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                     };
                     request.Add(eventRequest);
                 }
                 if (request.Count > 0)
                 {
                     await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(request, mcOpenApp);
                 }
             };
            await GetParkingPaymentList(mallId, openAppConfigRes.Item2, func, startTime, endTime);
            //foreach (var item in parkingPayments)
            //{
            //    var openRes = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(new McOpenAPI.McOpenAPI10ContractModel.BIEvent909001()
            //    {
            //        unique_id = item.orderNo,
            //        park_plate_no = item.plateNo,
            //        in_time = item.inTime.StringToDateTime("yyyy-MM-dd HH:mm:ss"),
            //        out_time = item.outTime.StringToDateTime("yyyy-MM-dd HH:mm:ss"),
            //        duration = Math.Ceiling(item.parkLong / 60d),
            //        car_type = GetCarType(item.carType),
            //        payment_type = "线下",
            //        payment_method = GetKeytopPayMethod(item.payMethod),
            //        order_total_price = item.parkFee / 100d,
            //        order_id = item.orderNo,
            //        payment_time = item.paidTime.StringToDateTime("yyyy-MM-dd HH:mm:ss"),
            //        payment_amount = item.paidAmount / 100d,
            //        total_free_amount = item.freeMoney / 100d,
            //        //event_source = "线下同步",
            //        event_scene = "线下",
            //        status = "交易成功",
            //        time = item.paidTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
            //    }, openAppConfigRes.Item2);
            //    if (openRes.Code == 1 && openRes.Data != null)
            //    {
            //        res.Add(openRes.Data.TraceID);
            //    }
            //}
            //return res;
        }
        #endregion

        #region 大屏用接口

        #endregion

        #region 签名
        public async Task<KeytopAPIAuth> GetAPIAuth(long mallId)
        {
            if (string.IsNullOrWhiteSpace(keytopAPIAuth.AppID))
            {
                var exConfigRes = await MallExtentionConfigService.GetMallExtentionConfigValue<KeytopAPIAuth>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = mallId,
                    ConfigKey = ExConfig_APIAuth
                });
                if (exConfigRes.Item1)
                {
                    keytopAPIAuth = exConfigRes.Item2;
                }
                else
                {
                    //keytopAPIAuth = new KeytopAPIAuth { AppID = "10855", AppSercert = "62f2416afb08419487a0b5c86a199ce9", ParkId = "731014418" };
                    keytopAPIAuth = new KeytopAPIAuth { AppID = "10031", AppSercert = "9d682649d9f64faeb5e4477a8e27858e", ParkId = "592011253" };
                }
            }
            return keytopAPIAuth;
        }
        /// <summary>
        /// 签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<string> Sign<T>(T request, long mallId) where T : KeytopBaseRequest
        {
            await GetAPIAuth(mallId);
            //请求ID
            request.reqId = Guid.NewGuid().ToString().Replace("-", string.Empty);
            //时间戳
            request.ts = DateTime.Now.ToMilliseconds();

            request.parkId = keytopAPIAuth.ParkId;
            request.appId = keytopAPIAuth.AppID;

            var paramDic = request.ToStringValueDictionary(ignoreAttributes: new List<Type> { typeof(SignIgnoreAttribute) });
            var paramList = SignHelper.GetListSortByASCII(paramDic);
            var signParamString = paramList.ToSignParamString((o) =>
            {
                return $"{o.Key}={o.Value}";
            }, "&");
            signParamString += "&" + keytopAPIAuth.AppSercert;

            string sign = signParamString.MD5String();
            request.key = sign;
            return sign;
        }
        #endregion

        #region 枚举类型转换
        /// <summary>
        /// 车牌(卡片)类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public string GetCarType(int type)
        {
            if (type > 100)
            {
                return "自定义";
            }
            switch (type)
            {
                case 0: return "临时车";
                case 1: return "VIP车";
                case 2: return "月租车";
                case 3: return "充值车";
                case 4: return "时租车";
                case 5: return "产权车";
                case 6: return "计次车";
                case 7: return "贵宾卡";
                case 8: return "员工卡";
                case 9: return "大客车";
                case 100: return "预约车";
                default: return "未知";
            }
        }

        /// <summary>
        /// 车辆类型枚举
        /// </summary>
        /// <param name="carStyle"></param>
        /// <returns></returns>
        public string GetCarStyle(string carStyle)
        {
            switch (carStyle)
            {
                case "0": return "小轿车";
                case "1": return "大型车";
                case "2": return "中型车";
                case "3": return "摩托车";
                case "4":
                default:
                    return "其他";
            }
        }

        /// <summary>
        /// 获取支付方式
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public string GetKeytopPayMethod(int type)
        {
            switch (type)
            {
                case 1: return "现金";
                case 2: return "银行卡";
                case 3: return "电子现金";
                case 4: return "微信";
                case 5: return "支付宝";
                case 6: return "城市E通卡";
                case 7: return "其他";
                case 1007: return "线上银联";
                case 1008: return "ETC支付";
                case 1009: return "线上转账";
                case 1010: return "优惠券";
                case 1011: return "充值车卡";
                case 1012: return "会员减免";
                case 1013: return "会员积分";
                case 1014: return "小票兑换";
                case 1015: return "中行支付";
                case 1016: return "招行支付";
                case 1017: return "建行支付";
                case 1018: return "农行支付";
                case 1019: return "工行支付";
                case 1020: return "交行支付";
                default: return "其它";
            }
        }

        /// <summary>
        /// 获取收费终端
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public string GetKeytopPayType(int type)
        {
            switch (type)
            {
                case 4: return "微信平台";
                case 5: return "APP（安卓/IOS）";
                case 1000: return "其他";
                case 1001: return "场内岗亭";
                case 1002: return "出口岗亭";
                case 1003: return "商家终端机";
                case 1004: return "出口缴费机";
                case 1005: return "场内缴费机";
                case 1006: return "找车缴费机";
                case 1007: return "挂壁式自助机";
                case 1008: return "券发放机";
                case 1009: return "充电桩";
                case 1010: return "线上支付";
                case 1011: return "出口贴码";
                case 1012: return "后付费";
                default: return "其它";
            }
        }

        #endregion

        #region 实体类
        public class KeytopAPIAuth
        {
            public string AppID { get; set; }
            public string AppSercert { get; set; }
            public string ParkId { get; set; }
        }
        public class KeytopBaseRequest
        {
            [SignIgnore]
            public string appId { get; set; }
            /// <summary>
            /// 验证码 （签名）
            /// </summary>
            [SignIgnore]
            public string key { get; set; }
            /// <summary>
            /// 车场id（只有获取停车场列表时不需要）
            /// </summary>
            public string parkId { get; set; }
            /// <summary>
            /// 接口业务代码
            /// </summary>
            public string serviceCode { get; set; }
            /// <summary>
            /// 签名时自动填入
            /// </summary>
            public string ts { get; set; }
            /// <summary>
            /// 签名时自动填入
            /// </summary>
            public string reqId { get; set; }
        }
        public class KeytopBaseResponse
        {
            public int resCode { get; set; }
            public string resMag { get; set; }
            public string data { get; set; }
        }

        #region 查询进出记录明细
        /// <summary>
        /// 查询进出记录明细
        /// </summary>
        public class GetCarInoutInfoRequest : KeytopBaseRequest
        {
            public GetCarInoutInfoRequest()
            {
                serviceCode = "getCarInoutInfo";
            }

            /// <summary>
            /// 条件：车牌号，全车牌
            /// </summary>
            public string plateNo { get; set; }
            /// <summary>
            /// 入场取票号/无牌车入场的卡号
            /// </summary>
            public string cardNo { get; set; }
            /// <summary>
            /// 条件：开始时间（之后出入场）yyyy-MM-dd HH:mm:ss
            /// </summary>
            public string startTime { get; set; }
            /// <summary>
            /// 条件：结束时间（之前出入场）yyyy-MM-dd HH:mm:ss
            /// </summary>
            public string endTime { get; set; }
            /// <summary>
            /// 第N页，N>0
            /// </summary>
            public int pageIndex { get; set; }
            /// <summary>
            /// 每一页数量 >=1；默认：15
            /// </summary>
            public int pageSize { get; set; }
            /// <summary>
            /// 0：进场，1：出场
            /// </summary>
            public int capFlag { get; set; }
        }
        /// <summary>
        /// 查询进出记录明细
        /// </summary>
        public class GetCarInoutInfoResponse
        {
            /// <summary>
            /// 进出记录明细
            /// </summary>
            public class CarInoutInfoDetailItem
            {
                /// <summary>
                /// 车牌号
                /// </summary>
                public string plateNo { get; set; }
                /// <summary>
                /// 进出标志 0-进 1-出
                /// </summary>
                public int capFlag { get; set; }
                /// <summary>
                /// 入出场时间（yyyy-MM-dd HH:mm:ss）
                /// </summary>
                public string capTime { get; set; }
                /// <summary>
                /// 车辆进出场图片名称
                /// </summary>
                public string imgName { get; set; }
                /// <summary>
                /// 图片信息类型：1：base64位图片信息；2=图片URL（可公网访问地址）
                /// </summary>
                public string imgType { get; set; }
                /// <summary>
                /// 图片信息
                /// </summary>
                public string imgInfo { get; set; }
                /// <summary>
                /// 车辆进出场地点
                /// </summary>
                public string capPlace { get; set; }
                /// <summary>
                /// 固定车类型  详见参数枚举 1.6.2
                /// </summary>
                public int carType { get; set; }
                /// <summary>
                /// 车颜色 黑、白、蓝、红等
                /// </summary>
                public string carColor { get; set; }
                /// <summary>
                /// 车辆类型 ,详见参数枚举1.6.8
                /// </summary>
                public string carStyle { get; set; }
                /// <summary>
                /// 入场取票号/无牌车入场的卡号
                /// </summary>
                public string cardNo { get; set; }
                /// <summary>
                /// 放行类型 ，详见参数枚举1.6.10
                /// </summary>
                public int passType { get; set; }
                /// <summary>
                /// 放行说明
                /// </summary>
                public string passRemark { get; set; }
                /// <summary>
                /// 出入场唯一记录ID
                /// </summary>
                public string trafficId { get; set; }
                /// <summary>
                /// 流水号
                /// </summary>
                public string carSerial { get; set; }
                /// <summary>
                /// 通道id
                /// </summary>
                public int nodeId { get; set; }
            }
            /// <summary>
            /// 页数：>=1
            /// </summary>
            public int pageIndex { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public int pageSize { get; set; }
            /// <summary>
            /// 总记录数
            /// </summary>
            public int totalCount { get; set; }
            /// <summary>
            /// 车场列表 Json Array
            /// </summary>
            public List<CarInoutInfoDetailItem> detailList { get; set; }
        }
        #endregion

        #region 查询缴费记录

        public class GetParkingPaymentListRequest : KeytopBaseRequest
        {
            public GetParkingPaymentListRequest()
            {
                serviceCode = "getParkingPaymentList";
            }
            public string plateNo { get; set; }
            public string cardNo { get; set; }
            public string inTime { get; set; }
            public string outTime { get; set; }
            public int pageIndex { get; set; }
            public int pageSize { get; set; }
            public string startTime { get; set; }
            public string endTime { get; set; }

        }
        public class GetParkingPaymentListResponse
        {
            public class ParkingPaymentListItem
            {
                public string plateNo { get; set; }
                public string inTime { get; set; }
                public string outTime { get; set; }
                public int parkLong { get; set; }
                public int carType { get; set; }
                public int payType { get; set; }
                public int payMethod { get; set; }
                public int parkFee { get; set; }
                public string orderNo { get; set; }
                public string paidTime { get; set; }
                public int paidAmount { get; set; }
                public int freeTime { get; set; }
                public int freeMoney { get; set; }
                public int paySource { get; set; }
                public string billId { get; set; }
                public string payId { get; set; }
            }
            public int pageIndex { get; set; }
            public int pageSize { get; set; }
            public int totalCount { get; set; }
            public List<ParkingPaymentListItem> plateList { get; set; }
        }
        #endregion


        #region 查询时间段收入、车流
        /// <summary>
        /// 查询时间段收入、车流
        /// </summary>
        public class GetParkingFlowReportRequest : KeytopBaseRequest
        {
            public GetParkingFlowReportRequest()
            {
                serviceCode = "getParkingFlowReport";
            }
            /// <summary>
            /// 开始时间 yyyy-MM-dd HH:mm:ss
            /// </summary>
            public string startTime { get; set; }
            /// <summary>
            /// 结束时间 yyyy-MM-dd HH:mm:ss
            /// </summary>
            public string endTime { get; set; }
        }
        /// <summary>
        /// 查询时间段收入、车流
        /// </summary>
        public class GetParkingFlowReportResponse
        {
            /// <summary>
            /// 总车流量
            /// </summary>
            public int totalTraffic { get; set; }
            /// <summary>
            /// 进场总数
            /// </summary>
            public int inNum { get; set; }
            /// <summary>
            /// 出场总数
            /// </summary>
            public int outNum { get; set; }
            /// <summary>
            /// 总收费笔数
            /// </summary>
            public int totalPay { get; set; }
            /// <summary>
            /// 总收费金额(分)
            /// </summary>
            public int totalMoney { get; set; }
            /// <summary>
            /// 抵用券金额(分)
            /// </summary>
            public int ticketMoney { get; set; }
            /// <summary>
            /// 抵用券时长(小时)
            /// </summary>
            public int ticketTime { get; set; }
        }

        #endregion

        #region 预约车接口
        /// <summary>
        /// 预约车位查询接口
        /// </summary>
        public class GetReservableInfoRequest : KeytopBaseRequest
        {
            public GetReservableInfoRequest()
            {
                serviceCode = "getReservableInfo";
            }
            public string enterTime { get; set; }
            public string leaveTime { get; set; }
        }
        /// <summary>
        /// 预约车位查询接口
        /// </summary>
        public class GetReservableInfoResponse : KeytopBaseResponse
        {
            /// <summary>
            /// 总可预约车位数
            /// </summary>
            public int totalNum { get; set; }
            /// <summary>
            /// 预约信息
            /// </summary>
            public List<ReserveListItem> reserveList { get; set; }

            /// <summary>
            /// 预约信息
            /// </summary>
            public class ReserveListItem
            {
                /// <summary>
                /// 类型：0.车位，1.区域
                /// </summary>
                public int type { get; set; }
                /// <summary>
                /// 车位/区域ID
                /// </summary>
                public string addrId { get; set; }
                /// <summary>
                /// 车位/区域名称
                /// </summary>
                public string addrName { get; set; }
                /// <summary>
                /// 该区域剩余车位数
                /// </summary>
                public int free { get; set; }
            }
        }

        public class ReserveSpaceResponse : KeytopBaseResponse
        {
            /// <summary>
            /// 预约订单号
            /// </summary>
            public string orderNo { get; set; }
            /// <summary>
            /// 保留时间(最迟入场时间)
            /// </summary>
            public string keepTime { get; set; }
        }
        #endregion

        public class GetAreaFreeSpaceNumResponse : KeytopBaseResponse
        {
            public int parkId { get; set; }
            public string parkName { get; set; }
            /// <summary>
            /// 总可预约车位数
            /// </summary>
            public int totalNum { get; set; }
            /// <summary>
            /// 空闲车位数
            /// </summary>
            public int freeSpaceNum { get; set; }
            /// <summary>
            /// 区域列表
            /// </summary>
            public List<AreaInfo> areaInfo { get; set; }

            /// <summary>
            /// 区域列表
            /// </summary>
            public class AreaInfo
            {
                /// <summary>
                /// 区域编号
                /// </summary>
                public int areaCode { get; set; }
                /// <summary>
                /// 区域名称
                /// </summary>
                public string areaName { get; set; }
                /// <summary>
                /// 区域停车位数
                /// </summary>
                public int placeCount { get; set; }
                /// <summary>
                /// 区域剩余停车位数
                /// </summary>
                public int freeSpaceNum { get; set; }
            }
        }

        /// <summary>
        /// 签名示例参数
        /// </summary>
        public class KeytopSignDemoRequest : KeytopBaseRequest
        {
            public int amount { get; set; }
            public string orderNo { get; set; }
            public DateTime payTime { get; set; }
            public object freeDetail { get; set; }
            public string paySource { get; set; }
            public string outOrderNo { get; set; }
            public int payableAmount { get; set; }
            public int payType { get; set; }
            public int payMethod { get; set; }
            public int freeTime { get; set; }
            public object paymentExt { get; set; }
            public int freeMoney { get; set; }
        }
        #endregion
    }
}
