using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.ContractModel;
using WuYue.BI.Dict;
using WuYue.BI.Entity;
using WuYue.BI.Enum;
using WuYue.BI.Repository;

namespace WuYue.BI.Service
{
    public class ParkingService
    {
        private static ParkLotTrafficStatisticsRepo parkLotTrafficStatisticsRepo => RepositoryContainer.Resolve<ParkLotTrafficStatisticsRepo>();

        private static EntryAndExitRecordRepo entryAndExitRecordRepo => RepositoryContainer.Resolve<EntryAndExitRecordRepo>();

        private static CarNoCorrectRecordRepo carNoCorrectRecordRepo => RepositoryContainer.Resolve<CarNoCorrectRecordRepo>();

        private static AbnormalReleaseRepo abnormalReleaseRepo => RepositoryContainer.Resolve<AbnormalReleaseRepo>();

        private static ParkInfoRepo parkInfoRepo => RepositoryContainer.Resolve<ParkInfoRepo>();

        /// <summary>
        /// 异常放行
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AbnormalRelease(AbnormalReleaseRequest request)
        {
            var parkInfo = await parkInfoRepo.GetAsync(e => e.MallID == request.MallID && e.ParkCode == request.ParkCode);
            if (parkInfo == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "停车场信息未配置"
                };
            }
            var ars = new List<AbnormalRelease>();
            foreach (var abnormalRelease in request.AbnormalReleases)
            {
                // 查询会员信息
                var userRes = await Mc.Park.Client.APIClient.GetInstance.GetUserInfoByPlateNoAsync(new Mc.Park.Service.ContractModel.GetUserInfoByPlateNoRequest
                {
                    MallID = request.MallID,
                    PlateNo = abnormalRelease.CorCarNo.UrlDecode()
                });
                ars.Add(new AbnormalRelease
                {
                    AccountNeed = abnormalRelease.AccountNeed,
                    AmountReceived = abnormalRelease.AmountReceived,
                    CorCarNo = abnormalRelease.CorCarNo.UrlDecode(),
                    CreateTime = DateTime.Now,
                    InTime = abnormalRelease.InTime,
                    MallID = request.MallID,
                    MallName = parkInfo.MallName,
                    OcrCarNo = abnormalRelease.OcrCarNo.UrlDecode(),
                    ParkCode = request.ParkCode,
                    OutTime = abnormalRelease.OutTime,
                    ParkID = parkInfo.ParkID,
                    ParkingTimes = abnormalRelease.ParkingTimes,
                    ParkName = parkInfo.ParkName,
                    Reason = abnormalRelease.Reason.UrlDecode(),
                    CardNo = userRes.Data?.CardNo,
                    Mobile = userRes.Data?.Phone,
                    UserName = userRes.Data?.UserName
                });
            }
            await abnormalReleaseRepo.InsertBatchAsync(ars);
            return new ResponseModel { };
        }

        /// <summary>
        /// 车牌修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CarNoCorrect(CarNoCorrectRequest request)
        {
            var parkInfo = await parkInfoRepo.GetAsync(e => e.MallID == request.MallID && e.ParkCode == request.ParkCode);
            if (parkInfo == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "停车场信息未配置"
                };
            }

            var cncs = new List<CarNoCorrectRecord>();
            foreach (var carNoCorrect in request.CarNoCorrects)
            {
                cncs.Add(new CarNoCorrectRecord
                {
                    CorCarNo = carNoCorrect.CorCarNo.UrlDecode(),
                    CorTime = carNoCorrect.CorTime,
                    Editor = carNoCorrect.Editor.UrlDecode(),
                    MallID = request.MallID,
                    MallName = parkInfo.MallName,
                    OcrCarNo = carNoCorrect.OcrCarNo.UrlDecode(),
                    ParkCode = request.ParkCode,
                    ParkID = parkInfo.ParkID,
                    ParkingType = (ParkingType)carNoCorrect.ParkingType,
                    ParkName = parkInfo.ParkName,
                    Place = (ParkingLotPlace)carNoCorrect.Place,
                    Reason = carNoCorrect.Reason.UrlDecode(),
                    CreateTime = DateTime.Now,
                });
            }
            await carNoCorrectRecordRepo.InsertBatchAsync(cncs);
            return new ResponseModel { };
        }


        /// <summary>
        /// 车场停车信息统计
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> Traffic(TrafficStatisticsRequest request)
        {
            var parkInfo = await parkInfoRepo.GetAsync(e => e.MallID == request.MallID && e.ParkCode == request.ParkCode);
            if (parkInfo == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "停车场信息未配置"
                };
            }

            var traffic = new ParkLotTrafficStatistics
            {
                MallID = request.MallID,
                MallName = parkInfo.MallName,
                ParkID = parkInfo.ParkID,
                ParkName = parkInfo.ParkName,
                ParkCode = request.ParkCode,
                Date = request.Date.Date,
                IsFree = parkInfo.IsFree,
                Supplier = parkInfo.Supplier,
                EmptyCount = request.EmptyCount,
                InCount = request.InCount,
                OutCount = request.OutCount,
                TotalCount = parkInfo.TotalCount,
                UpdateTime = DateTime.Now
            };
            traffic = await parkLotTrafficStatisticsRepo.FindOneAndUpdateAsync(e => e.ParkID == traffic.ParkID && e.Date == traffic.Date, traffic, true);

            if (traffic != null)
            {
                // 更新剩余车位数
                await parkInfoRepo.FindOneAndUpdateAsync(e => e.ParkID == traffic.ParkID && e.MallID == traffic.MallID, ParkInfoRepo.Update
                    .Set(e => e.EmptyCount, traffic.EmptyCount)
                    .Set(e => e.InCount, traffic.InCount)
                    .Set(e => e.OutCount, traffic.OutCount)
                    .Set(e => e.UpdateTime, DateTime.Now), false);
                return new ResponseModel { };
            }
            return new ResponseModel
            {
                Code = 0,
                Message = "保存失败,请重试!"
            };
        }

        /// <summary>
        /// 进出场纪录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> EntryAndExit(EntryAndExitRequest request)
        {

            var parkInfo = await parkInfoRepo.GetAsync(e => e.MallID == request.MallID && e.ParkCode == request.ParkCode);
            if (parkInfo == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "停车场信息未配置"
                };
            }

            var entryAndExits = new List<EntryAndExitRecord>();
            foreach (var entryAndExit in request.EntryAndExits)
            {
                // 查询会员信息
                var userRes = await Mc.Park.Client.APIClient.GetInstance.GetUserInfoByPlateNoAsync(new Mc.Park.Service.ContractModel.GetUserInfoByPlateNoRequest
                {
                    MallID = request.MallID,
                    PlateNo = entryAndExit.CorCarNo
                });
                entryAndExits.Add(new EntryAndExitRecord
                {
                    CarBrand = entryAndExit.CarBrand.UrlDecode(),
                    CarType = entryAndExit.CarType.UrlDecode(),
                    CorCarNo = entryAndExit.CorCarNo.UrlDecode(),
                    InOutType = (InOutType)entryAndExit.InOutType,
                    InTime = entryAndExit.InTime,
                    InvoiceNo = entryAndExit.InvoiceNo,
                    IsAbnormalRelease = entryAndExit.IsAbnormalRelease,
                    IsEmployee = entryAndExit.IsEmployee,
                    IsShop = entryAndExit.IsShop,
                    MallID = request.MallID,
                    MallName = parkInfo.MallName,
                    OcrCarNo = entryAndExit.OcrCarNo.UrlDecode(),
                    ParkCode = request.ParkCode,
                    OutTime = entryAndExit.OutTime,
                    ParkingTimes = entryAndExit.ParkingTimes,
                    ParkID = parkInfo.ParkID,
                    ParkingType = (ParkingType)entryAndExit.ParkingType,
                    ParkName = parkInfo.ParkName,
                    PlateColor = entryAndExit.PlateColor.UrlDecode(),
                    Remark = entryAndExit.Remark.UrlDecode(),
                    CreateTime = DateTime.Now,
                    CardNo = userRes.Data?.CardNo,
                    Mobile = userRes.Data?.Phone,
                    UserName = userRes.Data?.UserName,
                    IsDel = false,
                });
            }
            await entryAndExitRecordRepo.InsertBatchAsync(entryAndExits);
            return new ResponseModel { };
        }


        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetTrafficResponse> GetTraffic(GetTrafficRequest request)
        {
            var filter = ParkLotTrafficStatisticsRepo.Filter.Where(e => e.MallID == request.MallID);

            //var plist = new List<ParkInfo>();
            //if (request.PageIndex == 0)//不分页
            //{
            //    plist = await parkInfoRepo.GetListAsync(filter, sort: ParkInfoRepo.Sort.Descending(e => e.CreateTime));
            //}
            //else
            //{
            //    plist = await parkInfoRepo.GetListAsync(filter, sort: ParkInfoRepo.Sort.Descending(e => e.CreateTime), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            //}

            var item = await parkLotTrafficStatisticsRepo.GetAsync(filter, sort: ParkLotTrafficStatisticsRepo.Sort.Descending(e => e.Date));
            //var resData = Mc.Util.ModelConverter.ConvertObject<List<ParkInfo>, List<ParkingModel>>(list.Item2);
            if (item != null)
            {
                return new GetTrafficResponse()
                {
                    Data = new GetTrafficModel()
                    {
                        Supplier = item.Supplier.GetDesc(),
                        TotalCount = item.TotalCount,
                        InCount = item.InCount,
                        EmptyCount = item.EmptyCount,
                        OutCount = item.OutCount,

                    }
                };
            }
            return new GetTrafficResponse
            {
                Code = 0,
                Message = "车场不存在",
            };
        }

        /// <summary>
        /// 日数据清零服务
        /// </summary>
        /// <returns></returns>
        public static async Task ClearParkInfoTask()
        {
            await parkInfoRepo.ClearParkInfoAsync();
        }

        public static async Task ReflushEntryAndExit()
        {
            await entryAndExitRecordRepo.UpdateManyAsync(EntryAndExitRecordRepo.Filter.Or(EntryAndExitRecordRepo.Filter.Exists(o => o.IsDel), EntryAndExitRecordRepo.Filter.Eq(o => o.IsDel, null)), EntryAndExitRecordRepo.Update.Set(o => o.IsDel, false));
        }
    }
}
