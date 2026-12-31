using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using Mc.Content.MP.Repository.Sales;
using Mc.Content.ViewModel.Sales;
using Mc.Mall.SharedRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using SPMallShop=Mc.Content.MP.Repository.Shop;
using Mc.Content.Entity;
using System.Collections;
using MallCoo.Framework.MongoDB;
using Mc.Mall.Entity;

namespace Mc.Content.MP.Business.Sales
{
    /// <summary>
    /// 销售-销售数据
    /// </summary>
    public class SalesDataBusiness
    {
        private static SalesDataRepo SalesDataRepository
        {
            get
            {
                return RepositoryContainer.Resolve<SalesDataRepo>();
            }
        }
        private static SalesDataRecordRepo salesDataRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SalesDataRecordRepo>();
            }
        }

        private static SalesDataDailyRepo SalesDataDailyRepository
        {
            get
            {
                return RepositoryContainer.Resolve<SalesDataDailyRepo>();
            }
        }

        private static ShopRepo ShopRepository
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private static SPMallShop.ShopRepo shopRepository
        {
            get
            {
                return RepositoryContainer.Resolve<SPMallShop.ShopRepo>();
            }
        }



        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<IEnumerable<SalesData>> GetListAsync(long mallID, long? shopID, DateTime? startTime, DateTime? endTime, ApproveStatus? status=null, long? ShopGroupID =null,int pageIndex = 1, int pageSize = 10)
        {
            List<long> shopIDList = null;
            if (ShopGroupID.HasValue) {
                shopIDList = await SalesShopGroupBusiness.GetShopIDList(ShopGroupID.Value);
            }
               
            var result = await SalesDataRepository.GetListAsync(mallID: mallID, shopID: shopID,startTime: startTime, endTime: endTime, status: status, shopIDList: shopIDList, pageIndex: pageIndex, pageSize: pageSize);

            return result;
        }

        public static async Task<Tuple<List<SalesDataModel>,long>> GetListV2Async(long mallID, long? shopID, DateTime? createStartTime, DateTime? createEndTime, DateTime? incomeStartTime, DateTime? incomeEndTime, ApproveStatus? status = null, long? ShopGroupID = null, long? cashTypeID = null, long? sortType = null, int pageIndex = 1, int pageSize = 10,List<long> searchShopIdList = null)
        {
            var allShopList = await shopRepository.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal);
            List<long> shopIDList = null;
            if (ShopGroupID.HasValue)
            {
                shopIDList = await SalesShopGroupBusiness.GetShopIDList(ShopGroupID.Value);
            }
            if(searchShopIdList != null && searchShopIdList.Count > 0)
            {
                if (shopIDList != null && shopIDList.Count > 0)
                {
                    var commonElements = searchShopIdList.Intersect(shopIDList);
                    if(commonElements.Any())
                    {
                        shopIDList = commonElements.ToList();
                    }
                    else
                    {
                        return new Tuple<List<SalesDataModel>, long>(new List<SalesDataModel>(), 0);
                    }
                }
                else
                {
                    shopIDList = searchShopIdList;
                }
            }

            var result = await SalesDataRepository.GetListV2Async(mallID: mallID, shopID: shopID, createStartTime: createStartTime, createEndTime: createEndTime, incomeStartTime: incomeStartTime, incomeEndTime: incomeEndTime, status: status, shopIDList: shopIDList, cashTypeID: cashTypeID, sortType: sortType, pageIndex: pageIndex, pageSize: pageSize);
            var list = Mc.Util.ModelConverter.ConvertObject<List<SalesData>, List<SalesDataModel>>(result.Item1);
            if (list!=null && list.Count>0) {
                foreach (var item in list)
                {
                    var shop = allShopList.Find(t => t.ID == item.ShopID);
                    if (shop!=null && shop.ID>0) {
                        item.FloorID = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorID : 0;
                        item.FloorName = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorName : "";
                        item.DoorNo = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].DoorNo : "";
                        item.CommercialTypeID = shop.CommercialTypeID;
                        item.CommercialTypeName = shop.CommercialTypeName;
                        item.ShopID = shop.ID;
                        item.ShopCode = shop.ShopCode;
                    }
                    
                }
            }

            return new Tuple<List<SalesDataModel>, long>(list, result.Item2);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<List<SalesData>> GetListExportAsync(long mallID, long? shopID, DateTime? startTime, DateTime? endTime, int pageSize = 10, long? id = 0, ApproveStatus? status = null)
        {
            var result = await SalesDataRepository.GetListExportAsync(mallID: mallID, shopID: shopID, startTime: startTime, endTime: endTime, pageSize: pageSize, id: id, status: status);

            return result;
        }

        /// <summary>
        /// 获取列表数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<long> GetCountAsync(long mallID, long? shopID, DateTime? startTime, DateTime? endTime, ApproveStatus? status=null, long? ShopGroupID = null)
        {
            List<long> shopIDList = null;
            if (ShopGroupID.HasValue)
            {
                shopIDList = await SalesShopGroupBusiness.GetShopIDList(ShopGroupID.Value);
            }

            var result = await SalesDataRepository.GetCountAsync(mallID: mallID, shopID: shopID, startTime: startTime, endTime: endTime, status: status, shopIDList: shopIDList);

            return result;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        public static async Task<bool> DeleteAsync(long sdid)
        {
            bool isFinished = false;
            int reportShopCount = 0;

            var salesData = await SalesDataRepository.GetAsync(sdid);
            if (salesData == null)
            {
                return false;
            }

            var dataDaily = await SalesDataDailyRepository.GetByIncomeDateAsync(salesData.MallID,salesData.IncomeDate);
            if (dataDaily != null)
            {
                var hasOthers = await SalesDataRepository.ExistsAsync(salesData.ShopID, salesData.IncomeDate);

                if (hasOthers)
                {
                    isFinished = dataDaily.IsFinished ? true : false;
                    reportShopCount = 0;
                }
                else
                {
                    isFinished = false;
                    reportShopCount = 1;
                }

                await SalesDataDailyRepository.UpdateAsync(salesData.MallID,dataDaily.IncomeDate, dataDaily.IncomeAmount, dataDaily.IncomeCount, reportShopCount, isFinished);
            }

            await SalesDataRepository.DeleteAsync(sdid);

            return true;
        }

        /// <summary>
        /// 删除（商户当天所有数据）
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        public static async Task<bool> DeleteByDayAsync(long mallId, long shopId, DateTime incomeDate)
        {
            bool isFinished = false;
            int reportShopCount = 0;

            var salesData = SalesDataRepository.GetListByShop(mallId, shopId, incomeDate, incomeDate).FirstOrDefault();
            if (salesData == null)
            {
                return false;
            }

            var dataDaily = await SalesDataDailyRepository.GetByIncomeDateAsync(mallId,incomeDate);
            if (dataDaily != null)
            {
                isFinished = false;
                reportShopCount = 1;

                await SalesDataDailyRepository.UpdateAsync(mallId,dataDaily.IncomeDate, salesData.IncomeAmount, salesData.IncomeCount, reportShopCount, isFinished);
            }

            await SalesDataRepository.DeleteAsync(shopId, incomeDate);

            return true;
        }

        /// <summary>
        /// 审核（商户当天所有数据）
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="incomeDate"></param>
        /// <param name="status"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        public static async Task<bool> ApproveByDayAsync(long mallId,string mallName, long shopId, DateTime incomeDate, ApproveStatus status, string reason, long approverID, string approver)
        {
            bool isFinished = false;
            int reportShopCount = 0;
            double incomeAmount = 0;
            int incomeCount = 0;

            var salesData = SalesDataRepository.GetListByShop(mallId, shopId, incomeDate, incomeDate).FirstOrDefault();
            if (salesData == null)
            {
                return false;
            }
            if (salesData != null && salesData.ApproveStatus != ApproveStatus.Approving)
            {
                return false;
            }

            var dataDaily = await SalesDataDailyRepository.GetByIncomeDateAsync(mallId, incomeDate);
            if (dataDaily != null)
            {
                if (status == ApproveStatus.Reject)
                {
                    isFinished = false;
                    reportShopCount = 1;
                    incomeAmount = salesData.IncomeAmount;
                    incomeCount = salesData.IncomeCount;
                }
                /*if (status == ApproveStatus.Approved)
                {
                    //对比商户总数量和已上报商户数量
                    var shopCount = await Task.Run(()=>ShopRepository.GetCount(mallId, status: Mall.Enum.Status.Normal));
                    if (dataDaily.ReportShopCount== shopCount)
                    {
                        isFinished = true;
                    }
                    else
                    {
                        isFinished = false;
                    }

                    //reportShopCount = -1;
                    //incomeAmount = -salesData.IncomeAmount;
                    //incomeCount = -salesData.IncomeCount;
                }*/

                await SalesDataDailyRepository.UpdateAsync(mallId, dataDaily.IncomeDate,incomeAmount,incomeCount,reportShopCount,isFinished);
            }
            else
            {
                var salesDataDailyCountList = await Task.Run(() => SalesDataRepository.GetSumCountListByMall(mallId, incomeDate, incomeDate));
                if (salesDataDailyCountList != null && salesDataDailyCountList.Any())
                {
                    var salesDataDailyCount = salesDataDailyCountList.FirstOrDefault();
                    var shopCount = await Task.Run(()=>ShopRepository.GetCount(mallId, status: Mall.Enum.Status.Normal));

                    //Add SalesDataDaily
                    var model = new SalesDataDaily();

                    model.IncomeAmount = salesDataDailyCount.IncomeAmount;
                    model.IncomeCount = salesDataDailyCount.IncomeCount;
                    model.IncomeDate = salesDataDailyCount.IncomeDate;
                    model.ReportShopCount = salesDataDailyCount.ReportShopCount;
                    model.IsFinished = salesDataDailyCount.ReportShopCount == shopCount ? true : false;
                    model.IncomeYear = salesDataDailyCount.IncomeDate.Year;
                    model.IncomeMonth = salesDataDailyCount.IncomeDate.Month;
                    model.IncomeDay = salesDataDailyCount.IncomeDate.Day;
                    model.MallID = mallId;
                    model.MallName = mallName;

                    await SalesDataDailyRepository.InsertAsync(model);
                }
            }

            //更新审核状态
            await SalesDataRepository.ApproveAsync(shopId, incomeDate,status,reason,approverID,approver);

            return true;
        }

        /// <summary>
        /// 获取未上报商户(或未审核商户)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static IEnumerable<string> GetUnFinishedShopList(long mallID, DateTime incomeDate,List<string> ShopNameList=null)
        {
            var allShopList = new ShopRepo().GetListByFields(mallID).Select(s => s.Name).ToList();
            if (allShopList == null || !allShopList.Any())
                return null;
            if (ShopNameList!=null) {
                allShopList = ShopNameList.Where(s=> allShopList.Contains(s)).ToList();
            }
            IEnumerable<string> finishedShopNameList = null;
            var finishedShopList = SalesDataRepository.GetFinishedShopList(mallID, incomeDate);
            if (finishedShopList != null && finishedShopList.Any())
            {
                finishedShopNameList = finishedShopList.Select(s => s.ShopName);
            }

            var unFinishedShopList = finishedShopNameList != null && finishedShopNameList.Any() ? allShopList.Where(s => !finishedShopNameList.Contains(s)) : allShopList;

            return unFinishedShopList;
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static IEnumerable<SalesData> GetListByShop(long mallID, long shopID, DateTime startTime, DateTime endTime)
        {
            var list = SalesDataRepository.GetListByShop(mallID, shopID, startTime, endTime);

            return list;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static IEnumerable<SalesData> GetListByShops(long mallID, List<long> shopIDs, DateTime startTime, DateTime endTime)
        {
            var list = SalesDataRepository.GetListByShops(mallID, shopIDs, startTime, endTime);

            return list;
        }

        /// <summary>
        /// 获取已完成商户列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static List<long> GetFinishedShops(long mallID, DateTime startTime, DateTime endTime)
        {
            var list = SalesDataRepository.GetShops(mallID, startTime, endTime);
            
            return list;
        }


        /// <summary>
        /// 销售数据重算（当天所有数据）
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mallName"></param>
        /// <param name="incomeDate"></param>
        /// <returns></returns>
        public static async Task<string> ReCountByDayAsync(long mallId,string mallName, DateTime incomeDate)
        {
            string msg = "SUCCESS";
            bool isFinished = false;

            var totalCount = await SalesDataRepository.GetCountAsync(mallId,startTime: incomeDate,endTime: incomeDate,status:ApproveStatus.Approved);
            if (totalCount<=0)
            {
                msg = "该日期没有上报数据或上报数据未审核";
                return msg;
            }

            var salesDataDailyCountList = await Task.Run(()=>SalesDataRepository.GetSumCountListByMall(mallId, incomeDate, incomeDate));
            if (salesDataDailyCountList == null || salesDataDailyCountList.Count() == 0)
            {
                msg = "数据异常，重算失败";
                return msg;
            }

            var shopCount = await Task.Run(()=>ShopRepository.GetCount(mallId,status:Mall.Enum.Status.Normal));
            var reportedCount = await Task.Run(() => SalesDataRepository.GetReportedShopCount(mallId, incomeDate));

            var salesDataDailyCount = salesDataDailyCountList.FirstOrDefault();
            if (salesDataDailyCount != null)
            {
                salesDataDailyCount.IncomeAmount = Math.Round(salesDataDailyCount.IncomeAmount,2);
            }

            var dataDaily = await SalesDataDailyRepository.GetByIncomeDateAsync(mallId, incomeDate);
            if (dataDaily != null)
            {
                //isFinished = salesDataDailyCount.ReportShopCount==shopCount?true:false;
                isFinished = reportedCount == shopCount ? true : false;
                await SalesDataDailyRepository.ReCountAsync(mallId, dataDaily.IncomeDate, salesDataDailyCount.IncomeAmount, salesDataDailyCount.IncomeCount, salesDataDailyCount.ReportShopCount, isFinished);
            }
            else
            {
                var model = new SalesDataDaily();

                model.IncomeAmount = salesDataDailyCount.IncomeAmount;
                model.IncomeCount = salesDataDailyCount.IncomeCount;
                model.IncomeDate = salesDataDailyCount.IncomeDate;
                model.ReportShopCount = salesDataDailyCount.ReportShopCount;
                model.IsFinished = reportedCount == shopCount ? true : false;
                model.IncomeYear = salesDataDailyCount.IncomeDate.Year;
                model.IncomeMonth = salesDataDailyCount.IncomeDate.Month;
                model.IncomeDay = salesDataDailyCount.IncomeDate.Day;
                model.MallID = mallId;
                model.MallName = mallName;

                await SalesDataDailyRepository.InsertAsync(model);
            }

            return msg;
        }

        /// <summary>
        /// 获取商户数据上报情况
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<ShopSalesDataModel>,long>> GetReportedShop(long mallID, DateTime startTime, DateTime endTime, int? reportStatus, int pageIndex = 1, int pageSize = 10)
        {
            var allShopList = await shopRepository.GetListAsync(t=>t.MallID == mallID && t.Status ==  Mall.Enum.Status.Normal);
            bool addNoReport = true;

            var salesDataList = await SalesDataRepository.GetReportedShop(mallID, startTime, endTime);
            var list = salesDataList.GroupBy(t => new{t.ShopID,t.IncomeDate}).Select(t => t.First()).ToList();

            var shopSalesDataModelList = Mc.Util.ModelConverter.ConvertObject<List<SalesData>, List<ShopSalesDataModel>>(list);
            if (reportStatus.HasValue && reportStatus.Value == 0) 
            {
                //查询未上报 清空所有已上报数据
                shopSalesDataModelList.Clear();
            } else if (reportStatus.HasValue && reportStatus.Value == 1) 
            {
                //查询已上报 未上报的数据不添加
                addNoReport = false;
            }
            if (addNoReport) 
            {
                #region 添加未上报数据
                var shopIDs = list.Select(t => t.ShopID).ToList();
                var unFinishedShopList = allShopList.Where(s => !shopIDs.Contains(s.ID)).ToList();
                if (unFinishedShopList != null && unFinishedShopList.Count > 0)
                {
                    foreach (var item in unFinishedShopList)
                    {
                        shopSalesDataModelList.Add(new ShopSalesDataModel()
                        {
                            MallID = item.MallID,
                            ShopID = item.ID,
                            ShopName = item.Name,
                            ApproveStatus = -1,
                            FloorID = item.ShopFloorList != null && item.ShopFloorList.Count > 0 ? item.ShopFloorList[0].FloorID : 0,
                            FloorName = item.ShopFloorList != null && item.ShopFloorList.Count > 0 ? item.ShopFloorList[0].FloorName : "",
                            DoorNo = item.ShopFloorList != null && item.ShopFloorList.Count > 0 ? item.ShopFloorList[0].DoorNo : ""

                        });
                    }
                }
                #endregion
            }

            var pageList = shopSalesDataModelList.Skip((pageIndex-1) * pageSize).Take(pageSize).ToList();
            if (pageList!=null && pageList.Count>0) {
                foreach (var item in pageList)
                {
                    if (item.FloorID<=0) {
                        var shop = ShopRepository.Get(item.ShopID);
                        if (shop != null)
                        {
                            item.FloorID = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorID : 0;
                            item.FloorName = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorName : "";
                            item.DoorNo = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].DoorNo : "";
                        }

                    }
                }
            }

            return new Tuple<List<ShopSalesDataModel>, long>(pageList, shopSalesDataModelList.Count);
        }

        /// <summary>
        /// 获取商户已上报通过数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static async Task<List<ShopSalesDataModel>> GetReportedShopByIncomeDate(long mallID, long? shopID, DateTime startTime, DateTime endTime, List<long> shopIDList = null)
        {
            var salesDataList = await SalesDataRepository.GetReportedShopByIncomeDate(mallID, shopID, startTime, endTime, shopIDList);
            var shopSalesDataModelList = Mc.Util.ModelConverter.ConvertObject<List<SalesData>, List<ShopSalesDataModel>>(salesDataList);

            return shopSalesDataModelList;
        }


        #region for Test

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> InsertAsync()
        {
            var model = new SalesData();

            model.IncomeAmount = 1000;
            model.IncomeCount = 10;
            model.IncomeDate = Convert.ToDateTime(DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"));

            model.CashTypeID = 1;
            model.CashType = "现金";

            model.ShopID = 1000081;
            model.ShopName = "SAP";
            model.MallID = 10008;
            model.MallName = "Jxd测试商场";

            model.CreatorID = 1;
            model.Creator = "Admin";

            return await SalesDataRepository.InsertAsync(model);
        }


        #endregion


        #region 清理数据
        public static async Task ClearData(long mallId,long shopId,long id)
        {
            await SalesDataRepository.ClearData(mallId, shopId, id);
            await salesDataRecordRepo.ClearData(mallId,shopId,id);
        }
        #endregion

        public static async Task<List<SalesDataModel>> GetSalesDataModels(long mallID,long shopId,List<long> idList)
        {
            var allShopList = await shopRepository.GetListAsync(t => t.ID == shopId);
           
            var SalesDataList = await SalesDataRepository.GetListByIdList(mallID:mallID,shopID:shopId,idList:idList);
            var list = Mc.Util.ModelConverter.ConvertObject<List<SalesData>, List<SalesDataModel>>(SalesDataList);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    var shop = allShopList.Find(t => t.ID == item.ShopID);
                    if (shop != null && shop.ID > 0)
                    {
                        item.FloorID = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorID : 0;
                        item.FloorName = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorName : "";
                        item.DoorNo = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].DoorNo : "";
                        item.CommercialTypeID = shop.CommercialTypeID;
                        item.CommercialTypeName = shop.CommercialTypeName;
                        item.ShopID = shop.ID;
                        item.ShopCode = shop.ShopCode;
                    }

                }
            }
            return list;
        }
        public static async Task<SalesDataModel> GetSalesDataModel(long shopId, long id)
        {
            var shop = await shopRepository.GetAsync(t => t.ID == shopId);
            var SalesData = await SalesDataRepository.GetAsync(id);
            var data = Mc.Util.ModelConverter.ConvertObject<SalesData, SalesDataModel>(SalesData);
            if(data != null && data.ID > 0)
            {
                if (shop != null && shop.ID > 0)
                {
                    data.FloorID = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorID : 0;
                    data.FloorName = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorName : "";
                    data.DoorNo = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].DoorNo : "";
                    data.CommercialTypeID = shop.CommercialTypeID;
                    data.CommercialTypeName = shop.CommercialTypeName;
                    data.ShopID = shop.ID;
                    data.ShopCode = shop.ShopCode;
                }
                else
                {
                    return new SalesDataModel();
                }
            }
            else
            {
                data = new SalesDataModel();
            }
            return data;
        }
    }
}
