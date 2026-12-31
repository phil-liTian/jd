using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Entity;
using WuYue.BI.Enum;
using WuYue.BI.Repository;

namespace WuYue.BI.Service.MP
{
    public class VehicleMPService
    {
        private static EntryAndExitRecordRepo entryAndExitRecordRepo => RepositoryContainer.Resolve<EntryAndExitRecordRepo>();
        private static CarNoCorrectRecordRepo carNoCorrectRecordRepo => RepositoryContainer.Resolve<CarNoCorrectRecordRepo>();
        private static AbnormalReleaseRepo abnormalReleaseRepo => RepositoryContainer.Resolve<AbnormalReleaseRepo>();
        /// <summary>
        /// 进出场纪录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<EntryAndExitResponse> EntryAndExitList(EntryAndExitRequest request)
        {
            var filter = EntryAndExitRecordRepo.Filter.Where(e => true);

            filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => request.MallIDs.Contains(e.MallID)));

            if (!string.IsNullOrEmpty(request.OcrCarNo))
            {
                request.OcrCarNo = request.OcrCarNo.Trim();
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Eq(e => e.OcrCarNo, request.OcrCarNo));
            }
            if (!string.IsNullOrEmpty(request.CorCarNo))
            {
                request.CorCarNo = request.CorCarNo.Trim();
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Eq(e => e.CorCarNo, request.CorCarNo));
            }
            if (request.InTimeStart.HasValue)
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.InTime >= request.InTimeStart));
            }
            if (request.InTimeEnd.HasValue)
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.InTime <= request.InTimeEnd));
            }
            if (request.OutTimeStart.HasValue)
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.OutTime >= request.OutTimeStart));
            }
            if (request.OutTimeEnd.HasValue)
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.OutTime <= request.OutTimeEnd));
            }
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.Mobile == request.Mobile));
            }
            if (!string.IsNullOrEmpty(request.CardNo))
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.CardNo == request.CardNo));
            }
            if (request.IsEmployee.HasValue)
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.IsEmployee == request.IsEmployee));
            }
            if (request.IsShop.HasValue)
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.IsShop == request.IsShop));
            }
            if (request.ParkingType.HasValue)
            {
                filter = EntryAndExitRecordRepo.Filter.And(filter, EntryAndExitRecordRepo.Filter.Where(e => e.ParkingType == (ParkingType)request.ParkingType));
            }
            // 分页
            var count = await entryAndExitRecordRepo.CountAsync(filter);
            var recordList = await entryAndExitRecordRepo.GetListAsync(filter, sort: EntryAndExitRecordRepo.Sort.Descending(e => e.InTime), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var mds = Mc.Util.ModelConverter.ConvertObject<List<EntryAndExitRecord>, List<EntryAndExitModel>>(recordList);
            return new EntryAndExitResponse
            {
                Data = mds,
                Count = count
            };
        }

        /// <summary>
        /// 异常放行明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<AbnormalReleaseResponse> AbnormalReleaseList(AbnormalReleaseRequest request)
        {
#if DEBUG
            var resStr = await BIMPService.PostAsync("http://parkbi.api.mallcoo.cn/api/vehicle/arlist", Newtonsoft.Json.JsonConvert.SerializeObject(request));
            return Newtonsoft.Json.JsonConvert.DeserializeObject<AbnormalReleaseResponse>(resStr);
#endif
            var filter = AbnormalReleaseRepo.Filter.Where(e => true);
            filter = AbnormalReleaseRepo.Filter.And(filter, AbnormalReleaseRepo.Filter.Where(e => request.MallIDs.Contains(e.MallID)));
            if (!string.IsNullOrEmpty(request.OcrCarNo))
            {
                request.OcrCarNo = request.OcrCarNo.Trim();
                filter = AbnormalReleaseRepo.Filter.And(filter, AbnormalReleaseRepo.Filter.Eq(e => e.OcrCarNo, request.OcrCarNo));
            }
            if (!string.IsNullOrEmpty(request.CorCarNo))
            {
                request.CorCarNo = request.CorCarNo.Trim();
                filter = AbnormalReleaseRepo.Filter.And(filter, AbnormalReleaseRepo.Filter.Eq(e => e.CorCarNo, request.CorCarNo));
            }
            if (request.OutTimeStart.HasValue)
            {
                filter = AbnormalReleaseRepo.Filter.And(filter, AbnormalReleaseRepo.Filter.Where(e => e.OutTime >= request.OutTimeStart));
            }
            if (request.OutTimeEnd.HasValue)
            {
                filter = AbnormalReleaseRepo.Filter.And(filter, AbnormalReleaseRepo.Filter.Where(e => e.OutTime <= request.OutTimeEnd));
            }
            // 分页
            var count = await abnormalReleaseRepo.CountAsync(filter);
            var recordList = await abnormalReleaseRepo.GetListAsync(filter, sort: AbnormalReleaseRepo.Sort.Descending(e => e.InTime), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var mds = Mc.Util.ModelConverter.ConvertObject<List<AbnormalRelease>, List<AbnormalReleaseMPModel>>(recordList);
            return new AbnormalReleaseResponse
            {
                Data = mds,
                Count = count
            };
        }

        /// <summary>
        /// 车牌修改记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CarNoCorrectResponse> CarNoCorrectList(CarNoCorrectRequest request)
        {
            var filter = CarNoCorrectRecordRepo.Filter.Where(e => true);
            filter = CarNoCorrectRecordRepo.Filter.And(filter, CarNoCorrectRecordRepo.Filter.Where(e => request.MallIDs.Contains(e.MallID)));
            if (request.Place.HasValue)
            {
                filter = CarNoCorrectRecordRepo.Filter.And(filter, CarNoCorrectRecordRepo.Filter.Where(e => e.Place == (ParkingLotPlace)request.Place));
            }
            if (request.CorTimeStart.HasValue)
            {
                filter = CarNoCorrectRecordRepo.Filter.And(filter, CarNoCorrectRecordRepo.Filter.Where(e => e.CorTime >= request.CorTimeStart));
            }
            if (request.CorTimeEnd.HasValue)
            {
                filter = CarNoCorrectRecordRepo.Filter.And(filter, CarNoCorrectRecordRepo.Filter.Where(e => e.CorTime <= request.CorTimeEnd));
            }
            if (!string.IsNullOrEmpty(request.OcrCarNo))
            {
                request.OcrCarNo = request.OcrCarNo.Trim();
                filter = CarNoCorrectRecordRepo.Filter.And(filter, CarNoCorrectRecordRepo.Filter.Eq(e => e.OcrCarNo, request.OcrCarNo));
            }
            if (!string.IsNullOrEmpty(request.CorCarNo))
            {
                request.CorCarNo = request.CorCarNo.Trim();
                filter = CarNoCorrectRecordRepo.Filter.And(filter, CarNoCorrectRecordRepo.Filter.Eq(e => e.CorCarNo, request.CorCarNo));
            }
            // 分页
            var count = await carNoCorrectRecordRepo.CountAsync(filter);
            var recordList = await carNoCorrectRecordRepo.GetListAsync(filter, sort: CarNoCorrectRecordRepo.Sort.Descending(e => e.CorTime), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var mds = Mc.Util.ModelConverter.ConvertObject<List<CarNoCorrectRecord>, List<CarNoCorrectMPModel>>(recordList);
            return new CarNoCorrectResponse
            {
                Data = mds,
                Count = count
            };
        }
    }
}
