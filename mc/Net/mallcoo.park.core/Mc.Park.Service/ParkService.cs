


using Mc.Mall.Code;
using Mc.Park.Service.Repository;
using Mc.Park.Service.ContractModel;
using Mc.Park.Entity;
using Mc.Park.ThirdParty;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Park.ThirdService.ContractModel;
using Mc.Park.Service.CacheUtil;
using Mallcoo.XmlConfigHelper;
using Mc.Park.BaseRepository;
using Microsoft.AspNetCore.Http;
using System.Threading;

namespace Mc.Park.Service
{
    public class ParkService : BasicParkService
    {
        protected static ParkThirdService parkThirdService = new ParkThirdService();
        protected static IHttpContextAccessor _httpContextAccessor = RepositoryContainer.Resolve<IHttpContextAccessor>();

        #region 小程序接口

        public async Task<GetSwitchParkResponse> SwitchPark(long mallID, long parkID, long uID, string openID, string uuid, int carInpuType)
        {
            GetSwitchParkResponse result = new GetSwitchParkResponse();
            result.Data = new SwitchParkModel();
            try
            {
                var parkRes = await ParkLocalCache<GetParkSimpleResponse>.Instance().GetCache($"{mallID}_{parkID}_parkRes", async () =>
                {
                    return await getPark(mallID, parkID);
                });
                if (parkRes.Code == Code.CodeEnum.ParkNotExsit.GetValue())
                {
                    result.Code = parkRes.Code;
                    result.Message = parkRes.Message;
                    return result;
                }

                var park = parkRes.Data;


                result.Data.IsShowParkLocation = park.IsShowParkLocation;
                result.Data.IsSupportSpecailRegion = park.IsSupportSpecailRegion;

                #region 配置信息

                var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
                var parkAuthConfigRes = await ParkLocalCache<ParkAuthConfigSimpleRespose>.Instance().GetCache($"{mallID}_{parkID}_parkAuthConfig", async () =>
                {
                    return await getParkAuthConfig(mallID, parkID);
                });
                if (parkAuthConfigRes.Code == 1)
                {
                    result.Data.IsSupportNoPwdPay = parkAuthConfigRes.Data.IsSupportNoPwdPay;
                    result.Data.AuthChannels = parkAuthConfigRes.Data.AuthChannels;
                }
                #endregion

                #region 绑定车辆信息

                if (uID > 0)
                {
                    List<CarListViewModel> tCarList = new List<CarListViewModel>();
                    var bindCarInfo = await ParkLocalCache<List<BindCarInfo>>.Instance().GetCache($"{mallID}_{uID}", async () =>
                    {
                        return await getBindCarInfo(mallID, uID);
                    }, 120);
                    foreach (var carList in bindCarInfo)
                    {
                        if (string.IsNullOrWhiteSpace(carList.PlateNo)) { continue; }
                        var carEnterInfo = await enterInfoRepo.GetEnterInfo(mallID, 0, carList.PlateNo);
                        int carStatus = 0;
                        long ParkID_In = 0;
                        bool isShowCarSpace = false;
                        string carSpace = string.Empty;
                        if (carEnterInfo != null)
                        {
                            carStatus = 1;
                            ParkID_In = carEnterInfo.ParkID;
                        }
                        tCarList.Add(new CarListViewModel()
                        {
                            PlateNo = carList.PlateNo,
                            AuthChannel = carList.AuthChannel,
                            CarStatus = carStatus,
                            IsShowCarSpace = isShowCarSpace,
                            CarSpace = carSpace,
                            ParkID = ParkID_In,
                            CarInputType = carList.CarInputType
                        });
                    }
                    result.Data.CarList = tCarList.OrderByDescending(x => x.CarStatus).ToList();
                }

                #endregion

                #region  获取常用车牌列表 不区分车场

                var plateNoList = await ParkLocalCache<List<CommonPlate>>.Instance().GetCache($"{mallID}_{(uID > 0 ? uID.ToString() : openID)}_{carInpuType}", async () =>
                {
                    return await getCommonPlate(mallID, uID, openID, uuid, carInpuType);
                }, 30);
                //plateNoList.Reverse();
                result.Data.PlateNoList = CommonUtil.GetHistoryPlateNoList(plateNoList);
                result.Data.PlateNoList = result.Data.PlateNoList.Distinct().ToList();
                result.Data.DefaultProvince = (park == null || string.IsNullOrWhiteSpace(park.DefaultProvince)) ? "京" : park.DefaultProvince;
                result.Data.isShowCardBind = (park == null) ? false : (park.IsShowCarBindGuide ?? false);
                result.Data.ParkIndexLogo = (park == null || string.IsNullOrWhiteSpace(park.ParkIndexLogo)) ? "" : park.ParkIndexLogo;
                result.Data.ParkIndexLogoHref = (park == null || string.IsNullOrWhiteSpace(park.ParkIndexLogoHref)) ? "" : park.ParkIndexLogoHref;
                result.Data.CarLocationUrl = (park == null || string.IsNullOrWhiteSpace(park.CarLocationUrl)) ? "" : park.CarLocationUrl;
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        private async Task<GetParkSimpleResponse> getPark(long mallID, long parkID)
        {
            GetParkSimpleResponse result = new GetParkSimpleResponse();
            result.Data = new ParkSimpleModel();

            DateTime start = DateTime.Now;
            var park = await parkRepo.ParkExist(mallID, parkID);
            DateTime end = DateTime.Now;
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            result.Data = new ParkSimpleModel()
            {
                IsShowParkLocation = (park.IsShowParkLocation ?? false),
                ParkIndexLogo = park.ParkIndexLogo,
                ParkIndexLogoHref = park.ParkIndexLogoHref,
                CarLocationUrl = park.CarLocationUrl,
                IsShowCarBindGuide = (park.IsShowCarBindGuide ?? false),
                DefaultProvince = park.DefaultProvince,
                IsSupportSpecailRegion = park.IsSupportSpecailRegion
            };
            return result;
        }


        private async Task<ParkAuthConfigSimpleRespose> getParkAuthConfig(long mallID, long parkID)
        {
            ParkAuthConfigSimpleRespose result = new ParkAuthConfigSimpleRespose();

            var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            if (parkAuthConfig != null)
            {
                var temp = GetData(parkAuthConfig);
                result.Data = new ParkAuthConfigSimpleModel();
                result.Data.IsSupportNoPwdPay = temp.IsSupportNoPwdPay;
                result.Data.AuthChannels = temp.AuthChannels;
            }
            else
            {
                result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
            }

            return result;
        }

        private async Task<List<BindCarInfo>> getBindCarInfo(long mallID, long uID)
        {
            List<BindCarInfo> bindCarInfos = new List<BindCarInfo>();
            var bindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uID && x.IsDel == false);
            if (bindCarInfo != null)
            {
                bindCarInfos = bindCarInfo;
            }
            return bindCarInfos;
        }

        private async Task<List<CommonPlate>> getCommonPlate(long mallID, long uID, string openID, string uuid, int carInpuType)
        {
            List<CommonPlate> list = new List<CommonPlate>();
            list = await commonPlateRepo.GetPlateNoListByUIDOrOpenId(mallID, 0, uID, openID, uuid, carInpuType, 50);
            return list;
        }



        public ParkAuthConfigModel GetData(ParkAuthConfig data)
        {
            return new ParkAuthConfigModel()
            {
                IsSupportNoPwdPay = data.IsSupportNoPwdPay,
                AuthChannels = data.AuthChannels,
            };
        }




        #endregion

        #region 车场服务
        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetVerSionResponse> GetVerSion(long mallID)
        {
            GetVerSionResponse result = new GetVerSionResponse();
            result.Data = new VerSionModel();
            var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == mallID);
            if (verSionConfig != null) result.Data.VerSion = verSionConfig.VerSion;

            return result;
        }

        /// <summary>
        /// 获取车场列表（首页下拉）
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetParkIndexListResponse> IndexList(long mallID)
        {
            GetParkIndexListResponse result = new GetParkIndexListResponse();
            result.Data = new List<ParkBaseModel>();
            //result = await ParkLocalCache.Instance().GetCache<GetParkIndexListResponse>($"{mallID}_IndexList", async () =>
            //{
            //    return await getParkIndexListModule(mallID);
            //});
            result = await ParkLocalCache<GetParkIndexListResponse>.Instance().GetCache($"{mallID}_IndexList", async () =>
            {
                return await getParkIndexListModule(mallID);
            });
            return result;
        }

        private async Task<GetParkIndexListResponse> getParkIndexListModule(long mallID)
        {
            GetParkIndexListResponse result = new GetParkIndexListResponse();
            result.Data = new List<ParkBaseModel>();

            DateTime start = DateTime.Now;
            var list = await parkRepo.ParkList(mallID);
            DateTime end = DateTime.Now;
            Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
            foreach (var park in list)
            {
                int RemainCount = 0;
                if (!park.IsHideVacancy)
                {
                    RemainCount = await remainSpacesRepo.GetRemainCount(park.MallID, park.ParkCode, park.ID);
                }
                result.Data.Add(new ParkBaseModel()
                {
                    ID = park.ID,
                    MallName = park.MallName,
                    ParkName = park.ParkName,
                    IsHideVacancy = park.IsHideVacancy,
                    RemainCount = RemainCount
                });
            }
            return result;
        }


        /// <summary>
        /// 获取车场列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetParkListResponse> List(long mallID)
        {
            GetParkListResponse result = new GetParkListResponse();
            result.Data = new List<ParkModel>();

            var list = await parkRepo.ParkList(mallID);
            foreach (var item in list)
            {
                result.Data.Add(await GetData(item));
            }

            return result;
        }

        /// <summary>
        /// 车场基本信息
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<GetParkResponse> ParkBaseInfo(long mallID, long parkID)
        {
            GetParkResponse result = new GetParkResponse();
            result.Data = new ParkModel();
            //result = await ParkLocalCache.Instance().GetCache<GetParkResponse>($"{mallID}_{parkID}_ParkBaseInfo", async () =>
            //{
            //    return await getParkBaseInfo(mallID, parkID);
            //});
            result = await ParkLocalCache<GetParkResponse>.Instance().GetCache($"{mallID}_{parkID}_ParkBaseInfo", async () =>
            {
                return await getParkBaseInfo(mallID, parkID);
            });
            return result;
        }

        /// <summary>
        /// 车场基本信息不含缴费详情
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<GetParkResponse> ParkBaseInfoWithoutDesc(long mallID, long parkID)
        {
            GetParkResponse result = new GetParkResponse();
            result.Data = new ParkModel();
            result = await ParkLocalCache<GetParkResponse>.Instance().GetCache($"{mallID}_{parkID}_ParkBaseInfoWithoutDesc", async () =>
            {
                return await getParkBaseInfoWithoutDesc(mallID, parkID);
            });
            return result;
        }

        private async Task<GetParkResponse> getParkBaseInfo(long mallID, long parkID)
        {
            GetParkResponse result = new GetParkResponse();
            result.Data = new ParkModel();
            Entity.Park park = new Entity.Park();
            if (parkID == 0)
            {
                DateTime start = DateTime.Now;
                var list = await parkRepo.ParkList(mallID);
                DateTime end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
                if (list != null && list.Count > 0)
                {
                    park = list[0];
                }
            }
            else
            {
                DateTime start = DateTime.Now;
                park = await parkRepo.ParkDetail(parkID);
                DateTime end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
            }
            if (park != null)
                result.Data = GetBaseInfoData(park);
            return result;
        }

        private async Task<GetParkResponse> getParkBaseInfoWithoutDesc(long mallID, long parkID)
        {
            GetParkResponse result = new GetParkResponse();
            result.Data = new ParkModel();
            Entity.Park park = new Entity.Park();
            if (parkID == 0)
            {
                DateTime start = DateTime.Now;
                var list = await parkRepo.ParkList(mallID);
                DateTime end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
                if (list != null && list.Count > 0)
                {
                    park = list[0];
                }
            }
            else
            {
                DateTime start = DateTime.Now;
                park = await parkRepo.ParkDetail(parkID);
                DateTime end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
            }
            if (park != null)
                result.Data = GetBaseInfoDataWithoutDesc(park);
            return result;
        }
        /// <summary>
        /// 获取车场详情
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<GetParkResponse> Detail(long parkID)
        {
            GetParkResponse result = new GetParkResponse();
            result.Data = new ParkModel();

            var park = await parkRepo.ParkDetail(parkID);
            if (park != null)
                result.Data = await GetData(park);

            return result;
        }

        /// <summary>
        ///  获取车辆停放位置
        /// </summary>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<CarLocationResponse> FindCar(long mallID, long parkID, string plateNo, int pageIndex, int pageSize)
        {
            CarLocationResponse result = new CarLocationResponse();
            var park = await parkRepo.ParkExist(mallID, parkID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            try
            {
                //改用新的方法来访问第三方接口
                GetCarLocInfoRequest request = new GetCarLocInfoRequest();
                request.MallID = mallID;
                request.PID = parkID;
                request.ParkCode = park.ParkCode;
                request.PlateNo = plateNo;
                request.PageIndex = pageIndex;
                request.PageSize = pageSize;
                ThirdParty.ResponseModel<List<CarLocInfo>> carLocInfoRes = await parkThirdService.GetCarLocInfoList(request);

                //var parkService = await ParkServiceFactory.CreateParkService(mallID);
                //var carLocInfo = await parkService.GetCarLocInfoList(park.ParkCode, plateNo, pageIndex, pageSize);
                if (carLocInfoRes.Code == 1)
                {
                    var carLocInfo = carLocInfoRes;
                    if (carLocInfo.Data != null && carLocInfo.Data.Count > 0)
                    {
                        var sepCarLocs = carLocInfo.Data.GroupBy(x => x.FloorName);
                        result.Data = new List<CarLocationModel>();
                        foreach (var locs in sepCarLocs)
                        {
                            var floorConfig = park.FloorConfigList.FirstOrDefault(x => x.Floor.Equals(locs.Key, StringComparison.CurrentCultureIgnoreCase));
                            if (floorConfig == null) continue;

                            var floorParking = await Mc.MallServiceTwo.Service.Client.ServiceClient.GetInstance.GetFloorParkingAsync(new MallServiceTwo.Service.ContractModel.GetFloorParkingRequest()
                            {
                                mallID = mallID,
                                floorName = floorConfig.CmsFloor
                            });
                            if (floorParking.Code == 1 && floorParking.Data.bizCode == 1 && floorParking.Data.data != null && floorParking.Data.data.parkingDTOS?.Count > 0)
                            {
                                foreach (var loc in locs)
                                {
                                    var parkItem = floorParking.Data.data.parkingDTOS.FirstOrDefault(p => p.parkingNo.Equals(loc.SpaceNo, StringComparison.CurrentCultureIgnoreCase));
                                    if (parkItem == null) continue;

                                    result.Data.Add(new CarLocationModel()
                                    {
                                        PlateNo = loc.PlateNo,
                                        FloorID = floorParking.Data.data.floorId,
                                        FloorName = floorConfig.CmsFloor,
                                        Area = string.IsNullOrWhiteSpace(parkItem.area) ? "" : string.Format("{0}区", parkItem.area),
                                        MapAreaID = parkItem.mapAreaID,
                                        SpaceNo = parkItem.parkingNo,
                                        CarImage = loc.CarImage,
                                    });
                                }
                            }
                        }

                        if (result.Data.Count == 0)
                        {
                            foreach (var item in carLocInfo.Data)
                            {
                                result.Data.Add(new CarLocationModel()
                                {
                                    PlateNo = item.PlateNo,
                                    FloorID = 0,
                                    FloorName = item.FloorName,
                                    Area = item.AreaName ?? "",
                                    MapAreaID = "",
                                    SpaceNo = item.SpaceNo,
                                    CarImage = item.CarImage,
                                });

                            }
                        }
                    }
                }
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }

            result.IsSupportCarSnapshot = park.IsSupportCarSnapshot;
            return result;
        }

        /// <summary>
        ///  获取车辆停放位置
        /// </summary>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<CarLocationResponse> FindCarNotCheck(long mallID, long parkID, string plateNo, int pageIndex, int pageSize)
        {
            CarLocationResponse result = new CarLocationResponse();
            var park = await parkRepo.ParkExist(mallID, parkID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            try
            {
                //改用新的方法来访问第三方接口
                GetCarLocInfoRequest request = new GetCarLocInfoRequest();
                request.MallID = mallID;
                request.PID = parkID;
                request.ParkCode = park.ParkCode;
                request.PlateNo = plateNo;
                request.PageIndex = pageIndex;
                request.PageSize = pageSize;
                ThirdParty.ResponseModel<List<CarLocInfo>> carLocInfoRes = await parkThirdService.GetCarLocInfoList(request);

                if (carLocInfoRes.Code == 1)
                {
                    var carLocInfo = carLocInfoRes;
                    if (carLocInfo.Data != null && carLocInfo.Data.Count > 0)
                    {
                        result.Data = new List<CarLocationModel>();
                        foreach (var item in carLocInfo.Data)
                        {
                            if (plateNo == item.PlateNo)
                            {
                                result.Data.Add(new CarLocationModel()
                                {
                                    PlateNo = plateNo,
                                    FloorID = 0,
                                    FloorName = item.FloorName,
                                    Area = item.AreaName,
                                    MapAreaID = "",
                                    SpaceNo = item.SpaceNo,
                                    CarImage = item.CarImage,
                                });
                            }
                        }
                    }
                }
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }

            result.IsSupportCarSnapshot = park.IsSupportCarSnapshot;
            return result;
        }

        /// <summary>
        /// 获取车场空余车位数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <returns></returns>
        public async Task<GetFreeSpaceNumResponse> GetFreeSpaceNum(long mallID, string parkCode, long pid =0)
        {
            GetFreeSpaceNumResponse result = new GetFreeSpaceNumResponse();

            try
            {
                //var parkService = await ParkServiceFactory.CreateParkService(mallID);
                //var freeSpaceNumInfo = await parkService.GetFreeSpaceNum(parkCode);
                ThirdService.ContractModel.GetFreeSpaceNumRequest request = new ThirdService.ContractModel.GetFreeSpaceNumRequest();
                request.MallID = mallID;
                request.PID = pid;
                request.ParkCode = parkCode;
                ThirdParty.ResponseModel<List<FreeSpaceNumInfo>> freeSpaceNumInfo = await parkThirdService.GetFreeSpaceNum(request);

                if (freeSpaceNumInfo.Data != null && freeSpaceNumInfo.Data.Count > 0)
                {
                    result.Data = Mc.Util.ModelConverter.ConvertObject<List<FreeSpaceNumInfo>, List<FreeSpaceNumModel>>(freeSpaceNumInfo.Data);
                }
                else
                {
                    result.Code = freeSpaceNumInfo.Code;
                    result.Message = freeSpaceNumInfo.Message;
                    return result;
                }
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        /// <summary>
        /// 获取车场空余车位数,商场所有
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <returns></returns>
        public async Task<GetFreeSpaceNumResponse> GetFreeSpaceNumByMallID(long mallID)
        {
            GetFreeSpaceNumResponse resultAll = new GetFreeSpaceNumResponse();
            resultAll.Data = new List<FreeSpaceNumModel>();
            try
            {
                // 获取所有的停车场
                var parkList = await parkRepo.getParkList(mallID);
                if (parkList?.Count > 0)
                {
                    if (parkList.Count == 1)
                    {
                        return await GetFreeSpaceNum(mallID, parkList[0].ParkCode, parkList[0].ID);
                    }
                    else
                    {
                        List<Task<GetFreeSpaceNumResponse>> parkfeeList = new List<Task<GetFreeSpaceNumResponse>>();
                        TaskFactory taskFactory = new TaskFactory();
                        for (int i = 0; i < parkList.Count; i++)
                        {
                            var j = i;
                            var park = parkList[j];
                            string tracingid = string.Empty;
                            HttpRequest requestW = null;
                            HttpResponse responseW = null;
                            try
                            {
                                tracingid = _httpContextAccessor.HttpContext?.Items["TraceID"]?.ToString();
                                requestW = _httpContextAccessor.HttpContext?.Request;
                                responseW = _httpContextAccessor.HttpContext?.Response;
                            }
                            catch (Exception)
                            {
                            }

                            parkfeeList.Add(taskFactory.StartNew<GetFreeSpaceNumResponse>((ParkCode) =>
                            {
                                ThirdService.ContractModel.GetFreeSpaceNumRequest request = new ThirdService.ContractModel.GetFreeSpaceNumRequest();
                                request.MallID = mallID;
                                request.PID = park.ID;
                                request.ParkCode = ParkCode.ToString();
                                try
                                {
                                    if (!string.IsNullOrWhiteSpace(tracingid))
                                    {
                                        if (_httpContextAccessor.HttpContext != null)
                                        {
                                            _httpContextAccessor.HttpContext?.Items.Add("TraceID", tracingid);
                                        }

                                    }
                                }
                                catch (Exception)
                                {

                                }
                                ThirdParty.ResponseModel<List<FreeSpaceNumInfo>> freeSpaceNumInfo = parkThirdService.GetFreeSpaceNum(request).Result;
                                if (freeSpaceNumInfo.Code == 1)
                                {
                                    return new GetFreeSpaceNumResponse()
                                    {
                                        Code = freeSpaceNumInfo.Code,
                                        Message = freeSpaceNumInfo.Message,
                                        Data = Mc.Util.ModelConverter.ConvertObject<List<FreeSpaceNumInfo>, List<FreeSpaceNumModel>>(freeSpaceNumInfo.Data)
                                    };
                                }
                                else
                                {
                                    return new GetFreeSpaceNumResponse()
                                    {
                                        Code = freeSpaceNumInfo.Code,
                                        Message = freeSpaceNumInfo.Message,
                                        Data = new List<FreeSpaceNumModel>()
                                    };
                                }
                            }, park.ParkCode));
                        }

                        var temp = Task.WhenAll<GetFreeSpaceNumResponse>(parkfeeList.ToArray());
                        var res = temp.Result;
                        if (res != null)
                        {
                            res.ToList().ForEach(result =>
                            {
                                if (result.Code == 1 && result.Data?.Count > 0)
                                {
                                    resultAll.Data.AddRange(result.Data);
                                }
                            });
                        }
                    }
                } 
            }
            catch (CustomException ex)
            {
                resultAll.Code = ex.ErrorCode;
                resultAll.Message = ex.Message;
                return resultAll;
            }
            catch (Exception ex)
            {
                resultAll.Code = Mall.Code.CodeEnum.Fail.GetValue();
                resultAll.Message = ex.Message;
                return resultAll;
            }

            return resultAll;
        }


        public async Task<GetInterfaceResponse> GetInterfaceStatus(long mallID, long parkID)
        {
            GetInterfaceResponse result = new GetInterfaceResponse();
            result.Data = new InterfaceModel();
            try
            {
                var config = await interfaceRepo.GetConfig(mallID);
                if (config != null)
                {
                    var res_G = config.MethodConfigs.Where(x => (x.Method == "GetParkingPaymentInfo" && x.Status == Park.Enum.Status.Normal)).FirstOrDefault();
                    var res_P = config.MethodConfigs.Where(x => ((x.Method == "PayParkingFee" && x.Status == Park.Enum.Status.Normal))).FirstOrDefault();
                    if (res_G != null && res_P != null)
                    {
                        result.Data.isNormal = true;
                    }
                }
                if (!result.Data.isNormal)
                {
                    Entity.Park park = new Entity.Park();
                    if (parkID == 0)
                    {
                        var list = await parkRepo.ParkList(mallID);
                        if (list != null && list.Count > 0)
                        {
                            park = list[0];
                        }
                    }
                    else
                    {
                        park = await parkRepo.ParkDetail(parkID);
                    }
                    if (park != null && !string.IsNullOrWhiteSpace(park.Tel))
                    {
                        result.Data.parkTel = park.Tel;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取车场空余车位数，科拓分区
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <returns></returns>
        public async Task<GetFreeSpaceNumResponse> GetAreaFreeSpaceNum(long mallID, string parkCode, long pid = 0)
        {
            GetFreeSpaceNumResponse result = new GetFreeSpaceNumResponse();

            try
            {
                ThirdService.ContractModel.GetFreeSpaceNumRequest request = new ThirdService.ContractModel.GetFreeSpaceNumRequest();
                request.MallID = mallID;
                request.PID = pid;
                request.ParkCode = parkCode;
                ThirdParty.ResponseModel<List<FreeSpaceNumInfo>> freeSpaceNumInfo = await parkThirdService.GetFreeSpaceNum(request);

                if (freeSpaceNumInfo.Data != null && freeSpaceNumInfo.Data.Count > 0)
                {
                    result.Data = Mc.Util.ModelConverter.ConvertObject<List<FreeSpaceNumInfo>, List<FreeSpaceNumModel>>(freeSpaceNumInfo.Data);
                }
                else
                {
                    result.Code = freeSpaceNumInfo.Code;
                    result.Message = freeSpaceNumInfo.Message;
                    return result;
                }
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        #region 预约车位1.0
        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="carPlaceNum"></param>
        /// <returns></returns>
        public async Task<GetCarPlaceListResponse> GetCarPlaceList(long mallID, long parkID, int carPlaceNum = 1)
        {
            GetCarPlaceListResponse result = new GetCarPlaceListResponse();
            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                var parkService = await ParkServiceFactory.CreateParkService(mallID, parkID);
                var CarPlaceList = await parkService.GetCarPlaceList(parkId: park.ParkCode, carPlaceNum: carPlaceNum);
                if (CarPlaceList.Code != 1)
                {
                    result.Code = CarPlaceList.Code;
                    result.Message = CarPlaceList.Message;
                    return result;
                }

                if (CarPlaceList.Data != null && CarPlaceList.Data.Count > 0)
                {
                    result.Data = new List<BookCarPlaceModel>();
                    foreach (var carPlaceList in CarPlaceList.Data)
                    {
                        result.Data.Add(new BookCarPlaceModel()
                        {
                            FloorName = carPlaceList.FloorName,
                            AreaName = carPlaceList.AreaName,
                            SpaceNo = carPlaceList.SpaceNo
                        });
                    }
                }
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 预定车位
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="spaceNo"></param>
        /// <param name="plateNo"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="parkId"></param>
        /// <param name="userName"></param>
        /// <returns>true:预定成功  false:预定失败</returns>
        public async Task<BookCarPlaceResponse> BookCarPlace(long mallID, string spaceNo, string plateNo, string beginTime, string endTime, long parkID, long uid)
        {
            UserGetResponse user = new UserGetResponse();
            BookCarPlaceResponse result = new BookCarPlaceResponse();
            string userName = string.Empty;
            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                if (uid != 0)
                {
                    //获取用户
                    user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                    if (user.Code == 1 && user.Data != null)
                    {
                        userName = user.Data.Mobile;
                    }
                }

                var parkService = await ParkServiceFactory.CreateParkService(mallID, parkID);
                var BookCarPlace = await parkService.BookCarPlace(spaceNo: spaceNo, plateNo: plateNo, beginTime: beginTime, endTime: endTime, parkId: park.ParkCode, userName: userName);
                if (BookCarPlace.Code != 1)
                {
                    result.Code = BookCarPlace.Code;
                    result.Message = BookCarPlace.Message;
                    return result;
                }
                if (BookCarPlace != null)
                    result.Data = BookCarPlace.Data;

            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }
        #endregion

        #region 预定车位（天河城定制）
        public async Task<GetCarPlaceResponse> GetCarPlaceListV2(long mallID, long parkID, string plateNo)
        {
            GetCarPlaceResponse result = new GetCarPlaceResponse();
            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                //车场服务
                var parkService = await ParkServiceFactory.CreateParkService(mallID, parkID);
                var CarPlaceHistory = await parkService.GetCarPlaceHistory(plateNo: plateNo, parkId: park.ParkCode);
                if (CarPlaceHistory.Code != 1 && !CarPlaceHistory.Message.Equals("无预约历史记录"))
                {
                    result.Code = CarPlaceHistory.Code;
                    result.Message = CarPlaceHistory.Message;
                    return result;
                }
                if (CarPlaceHistory.Data != null)
                {
                    var carPlaceHistory = CarPlaceHistory.Data.Where(x => x.Status == 1).OrderBy(x => x.ObligateTime).Last();
                    if (DateTime.Now < carPlaceHistory.ObligateTime)
                    {
                        result.Code = 1;
                        result.Message = "此车牌尚有生效预定";
                        result.Data = await GetData(carPlaceHistory);
                        return result;
                    }
                }
                var CarPlaceList = await parkService.GetCarPlaceList(plateNo: plateNo, parkId: park.ParkCode);
                if (CarPlaceList.Code != 1)
                {
                    result.Code = CarPlaceList.Code;
                    result.Message = CarPlaceList.Message;
                    return result;
                }
                var BookCarPlace = await parkService.BookCarPlace(orderNo: CarPlaceList.Data.OrderNo);
                if (BookCarPlace.Code != 1)
                {
                    result.Code = BookCarPlace.Code;
                    result.Message = BookCarPlace.Message;
                    return result;
                }

                if (BookCarPlace.Data)
                    result.Data = await GetData(CarPlaceList.Data);
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }
        #endregion
        #endregion

        /// <summary>
        /// 获取用户相关信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetUserInfoModelResponse> GetUserInfo(long mallID, long uid)
        {
            GetUserInfoModelResponse result = new GetUserInfoModelResponse();
            result.Data = new ContractModel.UserInfoModel();
            result.Data.Moblie = "";
            MallCardGetResponse mallCard = new MallCardGetResponse();
            MallCardCModel mallCardRes = null;
            try
            {
                #region 用户信息
                //获取用户
                var user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                if (user.Code == 1)
                {
                    result.Data.Moblie = (user.Data != null ? (string.IsNullOrWhiteSpace(user.Data.Mobile) ? "" : user.Data.Mobile) : "");
                }
                ////获取会员卡
                //mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                //if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success)
                //{
                //    mallCardRes = mallCard.Data;
                //    result.Data.Moblie = (mallCardRes != null ? mallCardRes.Mobile : "");
                //}
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        public async Task<GetParkResponse> ParkDetail(long MallID, long parkID)
        {
            GetParkResponse result = new GetParkResponse();
            result.Data = new ParkModel();
            Entity.Park park = new Entity.Park();
            if (parkID == 0)
            {
                var list = await parkRepo.ParkList(MallID);
                if (list != null && list.Count > 0)
                {
                    park = list[0];
                }
            }
            else
            {
                park = await parkRepo.ParkDetail(parkID);
            }
            if (park != null)
            {
                result.Data = await GetData(park);
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<GetUserInfoModelResponse> ClearCacheBy()
        {
            GetUserInfoModelResponse result = new GetUserInfoModelResponse();
            PurgeExpiredCaches();
            return result;
        }

        public static void PurgeExpiredCaches()
        {
            ParkLocalCache<GetParkIndexListResponse>.Instance().PurgeExpiredEntries();
            ParkLocalCache<GetParkSimpleResponse>.Instance().PurgeExpiredEntries();
            ParkLocalCache<ParkAuthConfigSimpleRespose>.Instance().PurgeExpiredEntries();
            ParkLocalCache<List<BindCarInfo>>.Instance().PurgeExpiredEntries();
            ParkLocalCache<List<CommonPlate>>.Instance().PurgeExpiredEntries();
            ParkLocalCache<GetParkResponse>.Instance().PurgeExpiredEntries();
        }

        public async Task<GetUserInfoModelResponse> ClearCacheByTwo()
        {
            GetUserInfoModelResponse result = new GetUserInfoModelResponse();
            ParkLocalCache<List<BindCarInfo>>.Instance().PurgeExpiredEntries();
            return result;
        }

        public async Task<GetUserInfoModelResponse> GetCacheBy()
        {
            GetUserInfoModelResponse result = new GetUserInfoModelResponse();
            var res = await ParkLocalCache<List<BindCarInfo>>.Instance().GetAll();
            result.Message = res;
            return result;
        }

        #region DTO对象转换
        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="park"></param>
        /// <returns></returns>
        private async Task<ParkModel> GetData(Entity.Park park)
        {
            var payButton = park.ParkingButtonList.Find(x => x.ParkingButtonType == Enum.ParkingBuutonType.Payed);
            return new ParkModel()
            {
                ID = park.ID,
                MallName = park.MallName,
                ParkName = park.ParkName,
                ParkCode = park.ParkCode,
                IsHideVacancy = park.IsHideVacancy,
                IsSupportSpecailRegion = park.IsSupportSpecailRegion,
                RemainCount = await remainSpacesRepo.GetRemainCount(park.MallID, park.ParkCode),
                TotalCount = park.TotalCount,
                FeeTips = park.FeeTips,
                Address = park.Address,
                PayDesc = park.PayDesc,//.Replace("\r\n", "</br>"),
                Tel = park.Tel,
                Ad = park.MallID.GetDefaultConfig("Advertisement"),
                ParkingButtonList = Mc.Util.ModelConverter.ConvertObject<List<ParkingButton>, List<ParkingBtn>>(park.ParkingButtonList),
                IsUseNewPageBarcode = park.IsSupportNewTemplateToBarCode,
                IsUseNewPageQrcode = park.IsSupportNewTemplateToQrCode,
                Templates = park.Templates == null ? new List<ContractModel.ParkPageTemplate>() : Mc.Util.ModelConverter.ConvertObject<List<Entity.ParkPageTemplate>, List<ContractModel.ParkPageTemplate>>(park.Templates),
                IsSupportOnlinePay = payButton != null ? payButton.IsUsed : false,
                PaymentSearchType = park.PaymentSearchType,
                RemeberSpaceType = park.RemeberSpaceType,
                IsForInvoice = park.IsForInvoice,
                RegisterGuide = park.RegisterGuide,
                PaymentStyle = park.PaymentStyle == 1, // 是否使用新版
                ParkIndexLogo = park.ParkIndexLogo,
                ParkIndexLogoHref = park.ParkIndexLogoHref,
                IsShowParkLocation = park.IsShowParkLocation.HasValue ? park.IsShowParkLocation.Value : false,
                CarLocationUrl = park.CarLocationUrl,
                IsShowCarBindGuide = park.IsShowCarBindGuide.HasValue ? park.IsShowCarBindGuide.Value : false
            };
        }

        private ParkModel GetBaseInfoData(Entity.Park park)
        {
            var payButton = park.ParkingButtonList.Find(x => x.ParkingButtonType == Enum.ParkingBuutonType.Payed);
            return new ParkModel()
            {
                ID = park.ID,
                MallName = park.MallName,
                ParkName = park.ParkName,
                IsHideVacancy = park.IsHideVacancy,
                IsSupportSpecailRegion = park.IsSupportSpecailRegion,
                TotalCount = park.TotalCount,
                Address = park.Address,
                PayDesc = park.PayDesc,
                Tel = park.Tel,
                ParkingButtonList = Mc.Util.ModelConverter.ConvertObject<List<ParkingButton>, List<ParkingBtn>>(park.ParkingButtonList),
                IsUseNewPageBarcode = park.IsSupportNewTemplateToBarCode,
                IsUseNewPageQrcode = park.IsSupportNewTemplateToQrCode,
                Templates = park.Templates == null ? new List<ContractModel.ParkPageTemplate>() : Mc.Util.ModelConverter.ConvertObject<List<Entity.ParkPageTemplate>, List<ContractModel.ParkPageTemplate>>(park.Templates),
                IsSupportOnlinePay = payButton != null ? payButton.IsUsed : false,
                PaymentSearchType = park.PaymentSearchType,
                RemeberSpaceType = park.RemeberSpaceType,
                IsForInvoice = park.IsForInvoice,
                RegisterGuide = park.RegisterGuide,
                PaymentStyle = park.PaymentStyle == 1, // 是否使用新版
                ParkIndexLogo = park.ParkIndexLogo,
                ParkIndexLogoHref = park.ParkIndexLogoHref,
                IsShowParkLocation = park.IsShowParkLocation.HasValue ? park.IsShowParkLocation.Value : false,
                CarLocationUrl = park.CarLocationUrl,
                IsShowCarBindGuide = park.IsShowCarBindGuide.HasValue ? park.IsShowCarBindGuide.Value : false,
                DefaultProvince = park.DefaultProvince
            };
        }

        private ParkModel GetBaseInfoDataWithoutDesc(Entity.Park park)
        {
            var payButton = park.ParkingButtonList.Find(x => x.ParkingButtonType == Enum.ParkingBuutonType.Payed);
            return new ParkModel()
            {
                ID = park.ID,
                MallName = park.MallName,
                ParkName = park.ParkName,
                IsHideVacancy = park.IsHideVacancy,
                IsSupportSpecailRegion = park.IsSupportSpecailRegion,
                TotalCount = park.TotalCount,
                Address = park.Address,
                Tel = park.Tel,
                ParkingButtonList = Mc.Util.ModelConverter.ConvertObject<List<ParkingButton>, List<ParkingBtn>>(park.ParkingButtonList),
                IsUseNewPageBarcode = park.IsSupportNewTemplateToBarCode,
                IsUseNewPageQrcode = park.IsSupportNewTemplateToQrCode,
                Templates = park.Templates == null ? new List<ContractModel.ParkPageTemplate>() : Mc.Util.ModelConverter.ConvertObject<List<Entity.ParkPageTemplate>, List<ContractModel.ParkPageTemplate>>(park.Templates),
                IsSupportOnlinePay = payButton != null ? payButton.IsUsed : false,
                PaymentSearchType = park.PaymentSearchType,
                RemeberSpaceType = park.RemeberSpaceType,
                IsForInvoice = park.IsForInvoice,
                RegisterGuide = park.RegisterGuide,
                PaymentStyle = park.PaymentStyle == 1, // 是否使用新版
                ParkIndexLogo = park.ParkIndexLogo,
                ParkIndexLogoHref = park.ParkIndexLogoHref,
                IsShowParkLocation = park.IsShowParkLocation.HasValue ? park.IsShowParkLocation.Value : false,
                CarLocationUrl = park.CarLocationUrl,
                IsShowCarBindGuide = park.IsShowCarBindGuide.HasValue ? park.IsShowCarBindGuide.Value : false,
                DefaultProvince = park.DefaultProvince
            };
        }

        private async Task<BookCarPlaceModel> GetData(NoCarplaceList data)
        {
            return new BookCarPlaceModel()
            {
                SpaceNo = data.SpaceNo,
                BookTime = data.BookTime,
                TimeLength = data.TimeLength
            };
        }

        private async Task<BookCarPlaceModel> GetData(CarPlaceHistory data)
        {
            return new BookCarPlaceModel()
            {
                SpaceNo = data.SpaceNo,
                ObligateTime = data.ObligateTime
            };
        }

        ///// <summary>
        ///// 停车功能按钮
        ///// </summary>
        ///// <param name="btns"></param>
        ///// <returns></returns>
        //private List<ParkingBtn> GetButtons(List<ParkingButton> btns)
        //{
        //    List<ParkingBtn> btnList = new List<ParkingBtn>();

        //    foreach (var btn in btns)
        //    {
        //        btnList.Add(new ParkingBtn()
        //        {
        //            ButtonDefaultName = btn.ButtonDefaultName,
        //            ButtonIcon = btn.ButtonIcon,
        //            ParkingButtonType = btn.ParkingButtonType,
        //            ButtonShowName = btn.ButtonShowName,
        //            IsUsed = btn.IsUsed,
        //            ButtonSort = btn.ButtonSort
        //        });
        //    }
        //    return btnList;
        //}

        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetParkIDResponse> GetParkID(long mallID, string parkCode)
        {
            GetParkIDResponse result = new GetParkIDResponse();
            result.Data = 0;
            var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode && x.Status == Park.Enum.Status.Normal);
            if (park != null)
            {
                result.Data = park.ID;
            }

            return result;
        }
        #endregion
    }
}
