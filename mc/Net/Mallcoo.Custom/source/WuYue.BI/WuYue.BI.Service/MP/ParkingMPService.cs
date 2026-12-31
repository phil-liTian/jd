using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.ContractModel;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Entity;
using WuYue.BI.Enum;
using WuYue.BI.Repository;
using WuYue.BI.Dict;
using ResponseModel = WuYue.BI.ContractModel.ResponseModel;

namespace WuYue.BI.Service.MP
{
    public class ParkingMPService
    {
        static ParkingMPService()
        {

        }
        private static ParkInfoRepo parkInfoRepo => RepositoryContainer.Resolve<ParkInfoRepo>();

        private static ParkTargetRepo parkTargetRepo => RepositoryContainer.Resolve<ParkTargetRepo>();

        private static ParkSupplierInfoRepo parkSupplierInfoRepo => RepositoryContainer.Resolve<ParkSupplierInfoRepo>();

        /// <summary>
        /// 新增车场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddPark(AddParkRequest request, CMSUserSModel CMSUser)
        {
            //request.Location = new ContractModel.MP.Location
            //{
            //    Longitude = request.Longitude,
            //    Latitude = request.Latitude
            //};
            var parkInfo = Mc.Util.ModelConverter.ConvertObject<AddParkRequest, ParkInfo>(request);
            if (parkInfo.ID == 0)
            {
                parkInfo.Status = 1;
                parkInfo.CreateTime = parkInfo.UpdateTime = DateTime.Now;
                parkInfo.Creator = parkInfo.Updator = CMSUser.NickName;
                parkInfo.CreatorID = parkInfo.UpdatorID = CMSUser.ID;
                await parkInfoRepo.InsertAsync(parkInfo);
            }
            else
            {
                var src_parkinfo = await parkInfoRepo.GetAsync(e => e.ID == request.ID);
                parkInfo.Status = src_parkinfo.Status;
                parkInfo.CreateTime = src_parkinfo.CreateTime;
                parkInfo.Creator = src_parkinfo.Creator;
                parkInfo.CreatorID = src_parkinfo.CreatorID;
                parkInfo.UpdateTime = src_parkinfo.UpdateTime;
                parkInfo.InCount = src_parkinfo.InCount;
                parkInfo.EmptyCount = src_parkinfo.EmptyCount;
                parkInfo.UpdatorID = CMSUser.ID;
                parkInfo.Updator = CMSUser.NickName;
                await parkInfoRepo.FindOneAndUpdateAsync(e => e.ID == request.ID, parkInfo, true);
            }
            return new ResponseModel { };
        }

        public static async Task<GetParkInfoResponse> GetParkInfo(GetParkRequest request)
        {
            var item = await parkInfoRepo.GetAsync(o => o.ID == request.ID);
            if (item != null)
            {
                var _res = Mc.Util.ModelConverter.ConvertObject<ParkInfo, ParkingModel>(item);
                _res.SupplierName = item.Supplier.GetDesc();
                return new GetParkInfoResponse()
                {
                    Data = _res
                };
            }
            return new GetParkInfoResponse()
            {
                Code = 0,
                Message = "车场信息不存在"
            };
        }

        public static async Task<ContractModel.ResponseModel> DeleteParkTarget(GetParkRequest request, CMSUserSModel CMSUser)
        {
            var target = await parkTargetRepo.GetAsync(e => e.ID == request.ID && e.Status == 1);
            if (target == null)
            {
                return new ContractModel.ResponseModel
                {
                    Code = 0,
                    Message = "编辑的指标不存在或已删除"
                };
            }
            target.Status = -1;
            target.UpdateTime = DateTime.Now;
            target.Updator = CMSUser.NickName;
            target.UpdatorID = CMSUser.ID;
            await parkTargetRepo.UpdateOneAsync(e => e.ID == target.ID, target);
            return new ContractModel.ResponseModel { };
        }



        /// <summary>
        /// 新增修改车场指标
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddParkTarget(AddParkTargetRequest request, CMSUserSModel CMSUser)
        {
            var dates = request.Date.Split('-');
            // 修改指标
            if (request.ID > 0)
            {
                var target = await parkTargetRepo.GetAsync(e => e.ID == request.ID && e.Status == 1);
                if (target == null)
                {
                    return new ContractModel.ResponseModel
                    {
                        Code = 0,
                        Message = "编辑的指标不存在或已删除"
                    };
                }
                if (await parkTargetRepo.ExistsAsync(e => e.ParkID == target.ParkID && e.Date == request.Date && e.ID != target.ID && e.Status == 1))
                {
                    return new ContractModel.ResponseModel
                    {
                        Code = 0,
                        Message = "保存失败！该车场本月指标已存在～"
                    };
                }
                target.Date = request.Date;
                target.Target = request.Target;
                target.Year = int.Parse(dates[0]);
                target.Month = int.Parse(dates[1]);
                target.UpdateTime = DateTime.Now;
                target.Updator = CMSUser.NickName;
                target.UpdatorID = CMSUser.ID;
                await parkTargetRepo.UpdateOneAsync(e => e.ID == target.ID, target);
            }
            else
            {
                if (await parkTargetRepo.ExistsAsync(e => request.MallIDs.Contains(e.MallID) && e.Date == request.Date && e.Status == 1))
                {
                    return new ContractModel.ResponseModel
                    {
                        Code = 0,
                        Message = "保存失败！某些商场的本月指标已存在～"
                    };
                }
                var parks = await parkInfoRepo.GetListAsync(e => request.MallIDs.Contains(e.MallID) && e.Status == 1);
                var targets = new List<ParkTarget>();
                foreach (var park in parks)
                {
                    targets.Add(new ParkTarget
                    {
                        CreateTime = DateTime.Now,
                        Creator = CMSUser.NickName,
                        CreatorID = CMSUser.ID,
                        Date = request.Date,
                        MallID = park.MallID,
                        MallName = park.MallName,
                        ParkCode = park.ParkCode,
                        ParkID = park.ParkID,
                        ParkName = park.ParkName,
                        Status = 1,
                        Target = request.Target,
                        UpdateTime = DateTime.Now,
                        Updator = CMSUser.NickName,
                        UpdatorID = CMSUser.ID,
                        Year = int.Parse(dates[0]),
                        Month = int.Parse(dates[1])
                    });
                }
                await parkTargetRepo.InsertBatchAsync(targets);
            }
            return new ResponseModel { };
        }

        public static async Task<ContractModel.ResponseModel<ParkTargetModel>> GetParkTarget(GetParkRequest request)
        {
            var target = await parkTargetRepo.GetAsync(e => e.ID == request.ID && e.Status == 1);
            return new ContractModel.ResponseModel<ParkTargetModel>
            {
                Data = Mc.Util.ModelConverter.ConvertObject<ParkTarget, ParkTargetModel>(target)
            };
        }

        /// <summary>
        /// 分页获取指标
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ParkTargetResponse> GetParkTargetList(ParkTargetRequest request)
        {
            var filter = ParkTargetRepo.Filter.Where(e => e.Status == 1);
            //if (request.MallID.HasValue && request.MallID.Value > 0)
            //{
            filter = ParkTargetRepo.Filter.And(filter, ParkTargetRepo.Filter.Where(e => request.MallIDs.Contains(e.MallID)));
            //}
            // 分页
            var count = await parkTargetRepo.CountAsync(filter);
            var recordList = await parkTargetRepo.GetListAsync(filter, sort: ParkTargetRepo.Sort.Descending(e => e.UpdateTime), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var mds = Mc.Util.ModelConverter.ConvertObject<List<ParkTarget>, List<ParkTargetModel>>(recordList);
            return new ParkTargetResponse
            {
                Data = mds,
                Count = count,
            };
        }

        /// <summary>
        /// 获取指标
        /// </summary>
        /// <param name="request"></param>
        /// <returns>结构：Key="Date,MallName,ParkName"</returns>
        public static async Task<Dictionary<string, ParkTarget>> GetAllParkTargetList(List<long> mallIDs, DateTime startDate, DateTime endDate)
        {
            var filter = ParkTargetRepo.Filter.Where(e => e.Status == 1);
            //if (mallIDs != null && mallIDs.Count > 0)
            //{
            filter = ParkTargetRepo.Filter.And(filter, ParkTargetRepo.Filter.In(o => o.MallID, mallIDs));
            //}
            if (startDate != null)
            {
                filter = ParkTargetRepo.Filter.And(filter, ParkTargetRepo.Filter.Where(o => o.Year >= startDate.Year && o.Month >= startDate.Month));
            }
            if (endDate != null)
            {
                filter = ParkTargetRepo.Filter.And(filter, ParkTargetRepo.Filter.Where(o => o.Year <= endDate.Year && o.Month <= endDate.Month));
            }
            var recordList = await parkTargetRepo.GetListAsync(filter, sort: ParkTargetRepo.Sort.Descending(e => e.ID));
            var resultDic = new Dictionary<string, ParkTarget>();
            foreach (var item in recordList)
            {
                var _key = $"{item.Date},{item.MallName}";
                if (resultDic.ContainsKey(_key))
                {
                    resultDic[_key].Target += item.Target;
                }
                else
                {
                    resultDic.Add(_key, item);
                }
            }
            return resultDic;
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="CMSUser"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateParkStatus(UpdateParkStatusRequest request, CMSUserSModel CMSUser)
        {
            await parkInfoRepo.UpdateOneAsync(e => e.ID == request.ID, ParkInfoRepo.Update.Set(e => e.Status, request.Status)
                .Set(e => e.UpdateTime, DateTime.Now)
                .Set(e => e.Updator, CMSUser.NickName)
                .Set(e => e.UpdatorID, CMSUser.ID));
            return new ResponseModel { };
        }

        public static async Task<List<ParkInfo>> GetParkListByMallIDs(IEnumerable<long> mallIDs)
        {
            var list = new List<ParkInfo>();
            //if (mallIDs == null || mallIDs.Count() == 0)
            //{
            //    list = await parkInfoRepo.GetListAsync(o => o.Status == 1);
            //}
            //else
            //{
            list = await parkInfoRepo.GetListAsync(o => mallIDs.Contains(o.MallID) && o.Status == 1);
            //}
            return list;
        }

        public static async Task<WYMallListResponse> GetWYMallList(List<long> mallIds)
        {
            var parklist = await GetParkListByMallIDs(mallIds);
            var mallDic = new List<ParkInfo>();
            mallDic = mallDic.Union(parklist).ToList<ParkInfo>();
            //foreach (var item in parklist)
            //{
            //    if (!mallDic.Contains(item.MallID))
            //    {
            //        mallDic[item.MallID] = item.MallName+","+item.ParkPinYin;
            //    }
            //}
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("zh-cn");
            var list = mallDic.Select(o => new WYMallListModel()
            {
                MallID = o.MallID,
                MallName = o.MallName,
                ParkPin = o.ParkPinYin

            });
            return new WYMallListResponse
            {
                Data = list.OrderBy(o => o.ParkPin)
            };
        }

        public static async Task<List<long>> GetWYMallIds(List<long> mallIds)
        {
            var parklist = await GetParkListByMallIDs(mallIds);
            return parklist.Select(o => o.MallID).Distinct().ToList();
        }

        public static async Task<List<long>> GetAllWYMallIDs()
         {
            var list = await parkInfoRepo.GetListAsync(o => o.Status == 1);
            return list.Select(o => o.MallID).Distinct().ToList();
        }

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ParkingResponse> GetParkList(ParkingRequest request)
        {
            var filter = ParkInfoRepo.Filter.Where(e => e.Status == 1);
            //if (request.MallIDs != null && request.MallIDs.Count > 0)
            //{
            filter = ParkInfoRepo.Filter.And(filter, ParkInfoRepo.Filter.Where(e => request.MallIDs.Contains(e.MallID)));
            //}
            if (request.ParkID.HasValue)
            {
                filter = ParkInfoRepo.Filter.And(filter, ParkInfoRepo.Filter.Where(e => e.ID == request.ParkID));
            }
            if (request.Supplier.HasValue)
            {
                filter = ParkInfoRepo.Filter.And(filter, ParkInfoRepo.Filter.Where(e => e.Supplier == (Supplier)request.Supplier));
            }
            if (request.IsFree.HasValue)
            {
                filter = ParkInfoRepo.Filter.And(filter, ParkInfoRepo.Filter.Where(e => e.IsFree == request.IsFree));
            }

            //var plist = new List<ParkInfo>();
            //if (request.PageIndex == 0)//不分页
            //{
            //    plist = await parkInfoRepo.GetListAsync(filter, sort: ParkInfoRepo.Sort.Descending(e => e.CreateTime));
            //}
            //else
            //{
            //    plist = await parkInfoRepo.GetListAsync(filter, sort: ParkInfoRepo.Sort.Descending(e => e.CreateTime), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            //}

            if (string.IsNullOrEmpty(request.SortType))
            {
                request.SortType = "Ascending";
            }

            //if (string.IsNullOrEmpty(request.Sort))
            //{
            //    request.Sort = "";
            //}
            Expression<Func<ParkInfo, object>> sortExp = o => o.MallID;

            switch (request.Sort)
            {
                case "TotalCount":
                    sortExp = o => o.TotalCount;
                    break;
                case "EmptyCount":
                    sortExp = o => o.EmptyCount;
                    break;
                case "InCount":
                    sortExp = o => o.InCount;
                    break;
                case "OutCount":
                    sortExp = o => o.OutCount;
                    break;
            }
            SortDefinition<ParkInfo> sort;
            if ("Ascending".Equals(request.SortType))
            {
                sort = ParkInfoRepo.Sort.Ascending(sortExp);
            }
            else
            {
                sort = ParkInfoRepo.Sort.Descending(sortExp);
            }

            var list = await parkInfoRepo.GetListPageAsync(filter, sort: sort, pageIndex: request.PageIndex, pageSize: request.PageSize);
            //var resData = Mc.Util.ModelConverter.ConvertObject<List<ParkInfo>, List<ParkingModel>>(list.Item2);
            var resData = list.Item2.Select(o => new ParkingModel()
            {
                ID = o.ID,
                MallID = o.MallID,
                MallName = o.MallName,
                ParkCode = o.ParkCode,
                ParkName = o.ParkName,
                ParkID = o.ParkID,
                ParkPinYin = o.ParkPinYin,
                Supplier = o.Supplier,
                SupplierName = o.Supplier.GetDesc(),
                Location = new ContractModel.MP.Location()
                {
                    Longitude = o.Location.Longitude,
                    Latitude = o.Location.Latitude
                },
                TotalCount = o.TotalCount,
                IsFree = o.IsFree,
                InCount = o.InCount,
                OutCount = o.OutCount,
                EmptyCount = o.EmptyCount,
                CreateTime = o.CreateTime,
                UpdateTime = o.UpdateTime,
                ParkingFeeInfo = o.ParkingFeeInfo,

            }).ToList();
            return new ParkingResponse
            {
                Data = new PageResponseDataModel<ParkingModel>()
                {
                    Count = list.Item1,
                    Items = resData
                }
            };
        }

        /// <summary>
        /// 车场供应商列表--基于枚举
        /// </summary>
        /// <returns></returns>
        public static async Task<GetParkSupplierListResponse> GetParkSupplierList()
        {
            var dic = EnumExpand.EnumToDictionary(typeof(Supplier));
            dic.Remove(0);
            return new GetParkSupplierListResponse
            {
                Data = new ParkSupplierListModel()
                {
                    Items = dic.Select(o => new ParkSupplierModel()
                    {
                        ID = o.Key,
                        SupplierName = o.Value
                    })
                }
            };
            //return new GetParkSupplierListResponse()
            //{
            //    Data = new ParkSupplierListModel()
            //    {
            //        Count = 1,
            //        Items = new List<ParkSupplierModel>()
            //        {
            //           new ParkSupplierModel(){
            //               ID = (long)Supplier.KT,
            //               SupplierName = Supplier.KT.GetDesc()
            //           }
            //        }
            //    }
            //};
        }


        #region 车场缴费信息
        /// <summary>
        /// 新增车场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddParkingFeeInfo(AddParkingFeeRequest request, CMSUserSModel CMSUser)
        {
            //request.Location = new ContractModel.MP.Location
            //{
            //    Longitude = request.Longitude,
            //    Latitude = request.Latitude
            //};
            var parkInfo = Mc.Util.ModelConverter.ConvertObject<AddParkingFeeRequest, ParkInfo>(request);
            if (parkInfo.ID == 0)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "参数错误" };
            }
            else
            {
                var src_parkinfo = await parkInfoRepo.GetAsync(e => e.ID == request.ID);
                src_parkinfo.ParkingFeeInfo = request.ParkingFeeInfo;
                src_parkinfo.ParkingFeeInfoUpdator = CMSUser.Name;
                src_parkinfo.ParkingFeeInfoUpdatorID = CMSUser.ID;
                src_parkinfo.ParkingFeeInfoUpdateTime = DateTime.Now;
                await parkInfoRepo.FindOneAndUpdateAsync(e => e.ID == request.ID, update: ParkInfoRepo.Update
                    .Set(o => o.ParkingFeeInfo, src_parkinfo.ParkingFeeInfo)
                    .Set(o => o.ParkingFeeInfoUpdator, src_parkinfo.ParkingFeeInfoUpdator)
                    .Set(o => o.ParkingFeeInfoUpdatorID, src_parkinfo.ParkingFeeInfoUpdatorID)
                    .Set(o => o.ParkingFeeInfoUpdateTime, src_parkinfo.ParkingFeeInfoUpdateTime), false);
            }
            return new ResponseModel { };
        }

        public static async Task<GetParkingFeeInfoResponse> GetParkingFeeInfo(GetParkingFeeRequest request)
        {
            var item = await parkInfoRepo.GetAsync(o => o.ID == request.ID);
            if (item != null)
            {
                var _res = Mc.Util.ModelConverter.ConvertObject<ParkInfo, ParkingFeeInfoResponseModel>(item);
                return new GetParkingFeeInfoResponse()
                {
                    Data = _res
                };
            }
            return new GetParkingFeeInfoResponse()
            {
                Code = 0,
                Message = "车场信息不存在"
            };
        }
        public static async Task<GetParkingFeeInfoListResponse> GetParkingFeeInfoList(GetParkingFeeListRequest request)
        {
            var res = await parkInfoRepo.GetListPageAsync(filter: ParkInfoRepo.Filter.Where(o => request.MallIDs.Contains(o.MallID)), sort: ParkInfoRepo.Sort.Ascending(o => o.MallID), pageIndex: request.PageIndex, pageSize: request.PageSize);
            if (res != null)
            {
                var _res = Mc.Util.ModelConverter.ConvertObject<List<ParkInfo>, List<ParkingFeeInfoResponseModel>>(res.Item2);
                return new GetParkingFeeInfoListResponse()
                {
                    Data = new PageResponseDataModel<ParkingFeeInfoResponseModel>()
                    {
                        Items = _res,
                        Count = res.Item1
                    }
                };
            }
            return new GetParkingFeeInfoListResponse()
            {
                Code = 0,
                Message = "车场信息不存在"
            };
        }

        #endregion


        #region 车场供应商管理 (目前使用固定枚举，因此无效)

        /// <summary>
        /// 新增车场供应商
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddParkSupplier(AddParkSupplierRequest request, CMSUserSModel CMSUser)
        {
            var parkSupplierInfo = Mc.Util.ModelConverter.ConvertObject<AddParkSupplierRequest, ParkSupplierInfo>(request);
            if (parkSupplierInfo.ID == 0)
            {
                parkSupplierInfo.CreateTime = parkSupplierInfo.UpdateTime = DateTime.Now;
                parkSupplierInfo.Creator = parkSupplierInfo.Updator = CMSUser.NickName;
                parkSupplierInfo.CreatorID = parkSupplierInfo.UpdatorID = CMSUser.ID;
                await parkSupplierInfoRepo.InsertAsync(parkSupplierInfo);
            }
            else
            {
                var src_parkSupplierInfo = await parkSupplierInfoRepo.GetAsync(e => e.ID == request.ID);
                parkSupplierInfo.CreateTime = src_parkSupplierInfo.CreateTime;
                parkSupplierInfo.Creator = src_parkSupplierInfo.Creator;
                parkSupplierInfo.CreatorID = src_parkSupplierInfo.CreatorID;
                parkSupplierInfo.UpdateTime = DateTime.Now;
                parkSupplierInfo.UpdatorID = CMSUser.ID;
                parkSupplierInfo.Updator = CMSUser.NickName;
                await parkSupplierInfoRepo.FindOneAndUpdateAsync(e => e.ID == request.ID, parkSupplierInfo);
            }
            return new ResponseModel { };
        }

        public static async Task<GetParkSupplierResponse> GetParkSupplier(GetParkSupplierRequest request)
        {
            var parkSupplier = await parkSupplierInfoRepo.GetAsync(o => o.ID == request.ID);
            if (parkSupplier == null)
            {
                return new GetParkSupplierResponse() { Code = 0, Message = "不存在此条记录" };
            }
            else
            {
                return new GetParkSupplierResponse()
                {
                    Data = Mc.Util.ModelConverter.ConvertObject<ParkSupplierInfo, ParkSupplierModel>(parkSupplier)
                };
            }
        }

        public static async Task<GetParkSupplierListResponse> GetParkSupplierList(GetParkSupplierListRequest request)
        {
            var parkSuppliers = await parkSupplierInfoRepo.GetListPageAsync(pageIndex: request.PageIndex, pageSize: request.PageSize);
            return new GetParkSupplierListResponse()
            {
                Data = new ParkSupplierListModel
                {
                    Count = parkSuppliers.Item1,
                    Items = Mc.Util.ModelConverter.ConvertObject<List<ParkSupplierInfo>, List<ParkSupplierModel>>(parkSuppliers.Item2)
                }
            };
        }
        #endregion
    }
}
