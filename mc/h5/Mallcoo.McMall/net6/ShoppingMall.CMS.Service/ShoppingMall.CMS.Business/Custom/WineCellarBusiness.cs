using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Custom;
using ShoppingMall.General.GeneralRepository.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 酒窖相关
    /// </summary>
    public class WineCellarBusiness
    {
        #region GetInstance

        private static Lazy<WineCellarBusiness> _instance = new Lazy<WineCellarBusiness>(() => new WineCellarBusiness());
        public static WineCellarBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region repo
        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();
        /// <summary>
        /// 酒窖记录
        /// </summary>
        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();


        /// <summary>
        /// 续费订单
        /// </summary>
        RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        private static CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        private static CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        private static CellarCustomizeDetailRepository cellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();

        private static OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        private static CellarNotifyTaskGeneralRepository cellarNotifyTaskRep => RepositoryContainer.Resolve<CellarNotifyTaskGeneralRepository>();
        #endregion

        /// <summary>
        /// 后台 -  寄存单列表(酒窖列表)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetWineCellarListResponse> GetWineCellarList(GetWineCellarListRequest search)
        {
            Result<GetWineCellarListResponse> result = new Result<GetWineCellarListResponse>()
            {
                Data = new GetWineCellarListResponse()
            };
            try
            {
                var filter = GetSearchWhere(search);

                var sortBy = WineCellarRepository.Sort.Descending(r => r.CreateTime);
                search.PageSize = search.PageSize <= 0 ? 10 : search.PageSize;
                int limit = search.PageSize;
                int skip = (search.PageIndex - 1) * search.PageSize;
                var wineCellarList = wineCellarRep.GetList(filter, null, sortBy, limit, skip);
                if (wineCellarList.Count == 0)
                {
                    return result;
                }

                var cOrderIds = wineCellarList.Select(x => x.COrderID).Distinct().ToList();
                var cOrderDetailIds = wineCellarList.Select(x => x.COrderDetailID).Distinct().ToList();

                var cOrderList = customOrderRep.GetList(x => cOrderIds.Contains(x.ID));
                var cOrderDetailList = customOrderDetailRep.GetList(x => cOrderDetailIds.Contains(x.ID));

                var wineCellarIds = wineCellarList.Select(x => x.ID).ToList();
                var renewOrderList = renewOrderRep.GetList(x => wineCellarIds.Contains(x.CellarID) && x.ReOrderStatus == Enum.Custom.ReOrderStatus.Paid);

                var cellarDeliveryList = cellarDeliveryDetailRep.GetList(x => wineCellarIds.Contains(x.CellarID)
                && x.DeliveryStatus != CDeliveryStatus.SendSuccess && x.DeliveryStatus != CDeliveryStatus.Complete && x.Status == Status.Normal);

                foreach (WineCellar wineCellar in wineCellarList)
                {
                    var cOrder = cOrderList.FirstOrDefault(x => x.ID == wineCellar.COrderID);

                    var cOrderDetail = cOrderDetailList.FirstOrDefault(x => x.ID == wineCellar.COrderDetailID);

                    WineCellarListModel wineCellarListModel = new WineCellarListModel();
                    wineCellarListModel.ID = wineCellar.ID;
                    wineCellarListModel.OrderNo = cOrder.OrderNo;
                    wineCellarListModel.ProductName = cOrderDetail.ProductName;
                    wineCellarListModel.SpecName = cOrderDetail.PropertyValueNames;
                    wineCellarListModel.Quantity = wineCellar.Quantity;
                    wineCellarListModel.DepositItemName = wineCellar.DepositName;
                    wineCellarListModel.StartTime = wineCellar.StartTime;
                    wineCellarListModel.TotalDay = wineCellar.StartTime.HasValue ? DateDiff(wineCellar.StartTime.Value, DateTime.Now) : 1;
                    wineCellarListModel.OverDay = wineCellar.ExpireTime.HasValue ? DateDiff(wineCellar.ExpireTime.Value, DateTime.Now) : 1;
                    wineCellarListModel.UserName = cOrder.UserName;
                    wineCellarListModel.Mobile = cOrder.Mobile;
                    wineCellarListModel.PayType = cOrder.PayType;

                    //已续费、已续费(已转存)、未续费
                    var renewOrders = renewOrderList.Where(x => x.CellarID == wineCellar.ID).ToList();
                    var renewStatus = "未续费";
                    var exsitChange = renewOrders.Exists(x => x.OrderType == RenewOrderType.Change);
                    var exsitRenew = renewOrders.Exists(x => x.OrderType == RenewOrderType.Renew);
                    if (exsitChange && exsitRenew)
                    {
                        renewStatus = "已续费(已转存)";
                    }
                    else if (exsitChange)
                    {
                        renewStatus = "已转存";
                    }
                    else if (exsitRenew)
                    {
                        renewStatus = "已续费";
                    }

                    wineCellarListModel.RenewStatus = renewStatus;
                    wineCellarListModel.CellarStatus = wineCellar.CellarStatus;
                    if (wineCellar.Quantity > 0 && wineCellar.ExpireTime.HasValue && wineCellar.ExpireTime.Value < DateTime.Now)
                    {
                        wineCellarListModel.CellarStatus = CellarStatus.Expire;
                    }
                    if (wineCellar.CellarStatus == CellarStatus.UnSend && wineCellar.Quantity == 0 && cellarDeliveryList.Count(x => x.CellarID == wineCellar.ID) == 0)
                    {
                        wineCellarListModel.CellarStatus = CellarStatus.Send;
                    }
                    if (wineCellar.Quantity > 0 && wineCellar.RecycleTime.HasValue && wineCellar.RecycleTime.Value < DateTime.Now)
                    {
                        wineCellarListModel.CellarStatus = CellarStatus.Invalid;
                    }

                    wineCellarListModel.Comment = wineCellar.Comment;

                    result.Data.WineCellars.Add(wineCellarListModel);

                }

                result.Data.TotalCount = wineCellarRep.Count(filter);
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 后台 -  寄存单明细(酒窖明细)
        /// </summary>
        /// <param name="wineCellarID"></param>
        /// <returns></returns>
        public Result<GetWineCellarGetDetailResponse> GetWineCellarDetail(long wineCellarID)
        {
            Result<GetWineCellarGetDetailResponse> result = new Result<GetWineCellarGetDetailResponse>()
            {
                Data = new GetWineCellarGetDetailResponse()
            };

            try
            {
                var wineCellar = wineCellarRep.Get(wineCellarID);
                if (wineCellar == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未找到对应寄存单数据";
                    return result;
                }

                var cOrder = customOrderRep.Get(wineCellar.COrderID);
                if (cOrder == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未找到对应定制单数据";
                    return result;
                }

                var cOrderDetail = customOrderDetailRep.Get(wineCellar.COrderDetailID);
                if (cOrderDetail == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未找到对应定制单明细数据";
                    return result;
                }

                var renewOrders = renewOrderRep.GetList(x => x.CellarID == wineCellarID && x.ReOrderStatus == ReOrderStatus.Paid);

                GetWineCellarGetDetailResponse data = new GetWineCellarGetDetailResponse();
                data.OrderNo = cOrder.OrderNo;
                data.ProductName = cOrderDetail.ProductName;
                data.SpecName = cOrderDetail.PropertyValueNames;
                data.UserName = cOrder.UserName;
                data.Mobile = cOrder.Mobile;
                data.SubTotalPrice = cOrder.SubTotalPrice;
                data.SubTotalPoints = cOrder.SubTotalPoints;

                data.RenewOrders = renewOrders;

                result.Data = data;

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取时间差 - Day
        /// </summary>
        /// <param name="dateStart"></param>
        /// <param name="dateEnd"></param>
        /// <returns></returns>
        public int DateDiff(DateTime dateStart, DateTime dateEnd)
        {
            DateTime start = Convert.ToDateTime(dateStart.ToShortDateString());
            DateTime end = Convert.ToDateTime(dateEnd.ToShortDateString());
            TimeSpan sp = end.Subtract(start);
            return sp.Days;
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        private FilterDefinition<WineCellar> GetSearchWhere(GetWineCellarListRequest search)
        {
            var filterList = new List<FilterDefinition<WineCellar>>();
            var filterListCOrder = new List<FilterDefinition<CustomOrder>>();
            var filterListCOrderDetail = new List<FilterDefinition<CustomOrderDetail>>();
            filterList.Add(WineCellarRepository.Filter.Where(x => x.Status == Status.Normal));

            if (search.MallID > 0)
            {
                filterList.Add(WineCellarRepository.Filter.Where(r => r.MallID == search.MallID));
            }

            if (!string.IsNullOrWhiteSpace(search.OrderNo))
            {
                filterListCOrder.Add(CustomOrderRepository.Filter.Where(r => r.OrderNo.Contains(search.OrderNo)));
            }
            if (!string.IsNullOrWhiteSpace(search.ProductName))
            {
                filterListCOrderDetail.Add(CustomOrderDetailRepository.Filter.Where(r => r.ProductName.Contains(search.ProductName)));
            }

            if (!string.IsNullOrWhiteSpace(search.DepositItemName))
            {
                filterList.Add(WineCellarRepository.Filter.Where(r => r.DepositName.Contains(search.DepositItemName)));
            }

            if (search.CellarStatus.HasValue && search.CellarStatus.Value > 0)
            {
                filterList.Add(WineCellarRepository.Filter.Where(r => r.CellarStatus == search.CellarStatus));
            }
            if (!string.IsNullOrWhiteSpace(search.Mobile))
            {
                //filterListCOrder.Add(CustomOrderRepository.Filter.Where(r => r.Mobile.Contains(search.Mobile)));
                filterList.Add(WineCellarRepository.Filter.Where(r => r.Mobile == search.Mobile));
            }
            #region 寄存开始时间

            if (search.StartTimeStart.HasValue)
            {
                filterList.Add(WineCellarRepository.Filter.Where(r => r.StartTime >= search.StartTimeStart.Value));
            }
            if (search.StartTimeEnd.HasValue)
            {
                var time = search.StartTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(WineCellarRepository.Filter.Where(r => r.StartTime <= time));
            }

            #endregion
            if (filterListCOrder.Count > 0)
            {
                var filterCOrder = CustomOrderRepository.Filter.And(filterListCOrder);
                var customOrders = customOrderRep.GetList(filterCOrder);

                var corderIds = customOrders.Select(x => x.ID).Distinct().ToList();

                if (corderIds.Count > 0)
                {
                    filterList.Add(WineCellarRepository.Filter.Where(x => corderIds.Contains(x.COrderID)));
                }
                else
                {
                    filterList.Add(WineCellarRepository.Filter.Where(x => x.ID == -1));
                    var filter_empty = WineCellarRepository.Filter.And(filterList);
                    return filter_empty;//如果为空，则直接返回空数据
                }
            }

            if (filterListCOrderDetail.Count > 0)
            {
                var filterCOrderDetail = CustomOrderDetailRepository.Filter.And(filterListCOrderDetail);
                var customOrderDetails = customOrderDetailRep.GetList(filterCOrderDetail);

                var corderDetailIds = customOrderDetails.Select(x => x.ID).ToList();

                if (corderDetailIds.Count > 0)
                {
                    filterList.Add(WineCellarRepository.Filter.Where(x => corderDetailIds.Contains(x.COrderDetailID)));
                }
                else
                {
                    filterList.Add(WineCellarRepository.Filter.Where(x => x.ID == -1));
                    var filter_empty = WineCellarRepository.Filter.And(filterList);
                    return filter_empty;//如果为空，则直接返回空数据
                }
            }

            var filter = WineCellarRepository.Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 酒窖单导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> Export(GetWineCellarListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.WineCellar;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/winecellar/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetWineCellarList(request).Data.TotalCount;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }
            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;
            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetWineCellarList(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Data.TotalCount == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data.WineCellars, tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;

        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="wineCellars"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<WineCellarListModel> wineCellars, string tempFilePath, string fileName)
        {
            List<WineCellarExcelModel> table = new List<WineCellarExcelModel>();
            foreach (var item in wineCellars)
            {
                WineCellarExcelModel m = ModelConverter.ConvertObject<WineCellarListModel, WineCellarExcelModel>(item);
                m.CellarStatus = item.CellarStatus.GetDescription();
                m.PayType = OrderHelper.GetPayDesc(OrderPayStatus.Payed, item.PayType, false);
                m.OverDay = item.OverDay <= 0 ? "--" : item.OverDay.ToString();
                m.StartTime = item.StartTime.HasValue ? item.StartTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                table.Add(m);
            }
            new ExcelUtils<WineCellarExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }


        #region 刷数据

        public void CellarDeliveryCancel(long cellarDeliveryID)
        {
            var cellarDelivery = cellarDeliveryDetailRep.Get(x => x.ID == cellarDeliveryID && x.Status == Status.Normal);
            wineCellarRep.UpdateOne(x => x.ID == cellarDelivery.CellarID, x => x.Inc(t => t.Quantity, cellarDelivery.Quantity).Set(t => t.CellarStatus, CellarStatus.Depositing));
            cellarDeliveryDetailRep.UpdateOne(x => x.ID == cellarDelivery.ID, x => x.Set(t => t.Status, Status.Deleted));
            var orderSkuIds = cellarDelivery.CustomOrderSkuList.Select(x => x.CustomOrderSkuID).ToList();
            customOrderSkuRep.UpdateMany(x => orderSkuIds.Contains(x.ID), x => x.Set(t => t.OrderSkuStatus, CustomOrderSkuStatus.Completed).Set(t => t.UpdateTime
              , DateTime.Now));
        }


        /// <summary>
        /// 更新发货单 定制明细信息 （创世版）
        /// </summary>
        /// <param name="cellarDeliveryId"></param>
        public void UpdateCellarCustomizeDetail(long cellarDeliveryId)
        {
            cellarCustomizeDetailRep.DeleteMany(x => x.RID == 0);
            var delivery = cellarDeliveryDetailRep.Get(x => x.ID == cellarDeliveryId);
            if (delivery == null)
            {
                return;
            }

            var wineBody = cellarCustomizeDetailRep.Get(x => x.RID == cellarDeliveryId && delivery.COrderDetailID == x.COrderDetailID && x.Type == CustomConfigType.WineBody, readPreference: ReadPreference.PrimaryPreferred);
            if (wineBody != null)
            {
                return;
            }
            var orderWineBody = orderCustomizeDetailRep.Get(x => x.COrderDetailID == delivery.COrderDetailID && x.Type == CustomConfigType.WineBody);
            if (orderWineBody == null)
            {
                return;
            }
            var model = new CellarCustomizeDetail();
            model.UpdatorID = 0;
            model.Updator = "";
            model.Creator = "";
            model.CreatorID = 0;
            model.CustomStatus = CustomStatus.UnCustom;
            model.ProductID = orderWineBody.ProductID;
            model.PropertyValueID = orderWineBody.PropertyValueID;
            model.Property1 = orderWineBody.Property1;
            model.Property2 = orderWineBody.Property2;
            model.Photo1 = orderWineBody.Photo1;
            model.CellarID = delivery.CellarID;
            model.MallID = delivery.MallID;
            model.ShopID = delivery.ShopID;
            model.COrderID = delivery.COrderID;
            model.COrderDetailID = delivery.COrderDetailID;
            model.CustomConfigID = orderWineBody.CustomConfigID;
            model.RID = delivery.ID;
            model.Type = CustomConfigType.WineBody;
            cellarCustomizeDetailRep.Insert(model);
        }

        /// <summary>
        /// 把待赠予状态改成已完成
        /// </summary>
        /// <param name="mallId"></param>
        public void UpdateOrderSkuStatus(long mallId)
        {
            customOrderSkuRep.UpdateMany(x => x.MallID == mallId && x.OrderSkuStatus == CustomOrderSkuStatus.Grant, x =>
                     x.Set(t => t.OrderSkuStatus, CustomOrderSkuStatus.Completed));
        }

        /// <summary>
        /// 更新酒窖单数据与状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cellarId"></param>
        /// <param name="qty"></param>
        public void UpdateWineQty(long mallId, long cellarId, int qty)
        {
            wineCellarRep.UpdateOne(x => x.MallID == mallId && x.ID == cellarId
            , x => x.Inc(t => t.Quantity, qty).Set(t => t.CellarStatus, CellarStatus.Depositing));
        }


        /// <summary>
        /// 储存过期任务数据
        /// </summary>
        /// <param name="mallId"></param>
        public void SaveCellarExpireTask(long mallId)
        {
            var list = wineCellarRep.GetList(x => x.MallID == mallId && x.ExpireTime > DateTime.Now && x.Status == Status.Normal && (x.CellarStatus == CellarStatus.Customing || x.CellarStatus == CellarStatus.Depositing || x.CellarStatus == CellarStatus.Transfer));
            List<WineCellarNotifyTask> tasks = new List<WineCellarNotifyTask>();
            foreach (var item in list)
            {
                var tup = CellarNotifyTaskService.GetInstance.GetCellarNotifyNode(item.ExpireTime.Value);
                WineCellarNotifyTask task = new WineCellarNotifyTask(item.MallID, item.ID, tup.Item1, tup.Item2);
                tasks.Add(task);
            }
            if (tasks.Count > 0)
            {
                cellarNotifyTaskRep.InsertBatch(tasks);
            }
        }

        /// <summary>
        /// 更新酒窖单过期时间
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cellarId"></param>
        /// <param name="newExpireTime"></param>
        public void UpdateCellarExpireTime(long mallId, long cellarId, DateTime newExpireTime)
        {
            var cellar = wineCellarRep.Get(x => x.MallID == mallId && x.ID == cellarId);
            var lastPayTime = cellar.ExpireTime.Value.AddDays(-30);
            var recycleTime = cellar.ExpireTime.Value.AddMonths(12);
            var remark = $"|{cellar.Remark}-LastPayTime：{cellar.LastPayTime.Value.ToString("yyyy-MM-dd HH:mm:ss")}改成{lastPayTime.ToString("yyyy-MM-dd HH:mm:ss")}";
            remark = $"|{remark}-RecycleTime：{cellar.RecycleTime.Value.ToString("yyyy-MM-dd HH:mm:ss")}改成{recycleTime.ToString("yyyy-MM-dd HH:mm:ss")}";
            wineCellarRep.UpdateOne(x => x.ID == cellar.ID, x => x.Set(t => t.LastPayTime, lastPayTime)
            .Set(t => t.RecycleTime, recycleTime).Set(t => t.Remark, remark)
            .Set(t => t.UpdateTime, DateTime.Now));
        }
        #endregion
    }
}
