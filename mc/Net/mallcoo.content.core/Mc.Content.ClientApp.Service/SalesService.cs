using EmitMapper;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Content.ClientApp.Repository.Sales;
using MongoDB.Driver;
using Mc.Content.Entity;
using Mc.Mall.SharedRepository;
using Mc.Mall.GeneralEntity;
using Mc.Content.ClientApp.MQService.MQ;

namespace Mc.Content.ClientApp.Service
{
    public class SalesService
    {
        private SalesService() { }
        private static Lazy<SalesService> sales => new Lazy<SalesService>(() => new SalesService());
        private static SalesCashTypeRepo salesCashTypeRepo => RepositoryContainer.Resolve<SalesCashTypeRepo>();

        private static SalesDataRepo salesDataRepo => RepositoryContainer.Resolve<SalesDataRepo>();
        private static SalesDataRecordRepo salesDataRecordRepo => RepositoryContainer.Resolve<SalesDataRecordRepo>();

        private static SalesDataDailyRepo salesDataDailyRepo => RepositoryContainer.Resolve<SalesDataDailyRepo>();

        private static ShopRepo shopRepo => RepositoryContainer.Resolve<ShopRepo>();


        private static SPMallConfigRepo mallConfigRepo => RepositoryContainer.Resolve<SPMallConfigRepo>();

        private static SalesShopGroupRepo salesShopGroupRepo => RepositoryContainer.Resolve<SalesShopGroupRepo>();



        public static SalesService GetInstance
        {
            get { return sales.Value; }
        }

        #region MyRegion
        /// <summary>
        /// 获取收银类型
        /// </summary>
        /// <returns></returns>
        public async Task<List<SalesCashTypeModel>> GetSalesCashType(GetSalesCashTypeRequest request)
        {
            var cashType = await salesCashTypeRepo.Get(request.MallID);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<SalesCashType>, List<SalesCashTypeModel>>().Map(cashType);
            return ret;
        }

        /// <summary>
        /// 添加销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddSalesData(AddSalesDataRequest request)
        {
            var obj = ObjectMapperManager.DefaultInstance.GetMapper<List<SalesDataModel>, List<SalesData>>().Map(request.List);

            if (obj == null || obj.Count == 0)
            {
                return new ResponseModel { Code = 0, Message = "错误的上报数据" };
            }
            //判断是否已上报
            var reported = await salesDataRepo.HasReported(request.List[0].ShopID, request.List[0].MallID, request.List[0].IncomeDate);

            if (reported)
                return new ResponseModel { Code = 0, Message = "该上报日期存在数据" };


            //消息推送
            try
            {
                SalesDataMQ.GetInstance.Publish(request.List);
            }
            catch
            {
            }

            //TODO:验证数据

            await salesDataRepo.Add(obj);

            //更新每日销售数据
            await UpdateDailyData(obj);

            return new ResponseModel { Code = 1 };
        }






        public async Task<ResponseModel<List<GetSalesDataModel>>> GetSalesData(GetSalesDataRequest request)
        {
            var salesData = await salesDataRepo.GetSalesDataByDate(request);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<SalesData>, List<GetSalesDataModel>>().Map(salesData);
            ret.ForEach(m => m.IncomeAmount = string.Format("{0:N2}", double.Parse(m.IncomeAmount)));
            return new ResponseModel<List<GetSalesDataModel>> { Data = ret };
        }

        public async Task<ResponseModel<Dictionary<string, List<int>>>> GetReportedStatus(GetReportedStatusRequest request)
        {
            var salesData = await salesDataRepo.GetReportedStatus(request);
            var dict = new Dictionary<string, List<int>>();
            var dict2 = new List<string>();
            foreach (var item in salesData)
            {
                dict2.Add(DateTime.Parse(item["year"] + "-" + item["month"].ToString().PadLeft(2, '0') + "-" + item["day"].ToString().PadLeft(2, '0')).AddDays(1).ToString("yyyy-MM-dd"));
            }

            var startDate = DateTime.Parse(request.StartDate + "-01");
            var endDate = DateTime.Parse(DateTime.Parse(request.EndDate + "-01").AddMonths(1).ToString("yyyy-MM-01"));
            for (DateTime i = startDate; i < endDate; i = i.AddDays(1))
            {
                var yearMonth = i.ToString("yyyy-MM");
                if (i.Day == 1)
                    dict[yearMonth] = new List<int>();

                if (dict2.Contains(i.ToString("yyyy-MM-dd")))
                    dict[yearMonth].Add(1);
                else
                    dict[yearMonth].Add(0);
            }
            return new ResponseModel<Dictionary<string, List<int>>> { Data = dict };
        }

        /// <summary>
        /// 更新每日销售数据
        /// </summary>
        /// <param name="salesData"></param>
        /// <returns></returns>
        private async Task UpdateDailyData(List<SalesData> salesData)
        {
            //是否存在日销售数据
            var dailyData = await salesDataDailyRepo.Get(salesData[0].MallID, salesData[0].IncomeDate);
            if (dailyData == null)
            {
                dailyData = new SalesDataDaily();
                dailyData.MallID = salesData[0].MallID;
                dailyData.MallName = salesData[0].MallName;
                dailyData.IncomeDate = salesData[0].IncomeDate;
                dailyData.IncomeYear = salesData[0].IncomeDate.Year;
                dailyData.IncomeMonth = salesData[0].IncomeDate.Month;
                dailyData.IncomeDay = salesData[0].IncomeDate.Day;
            }

            foreach (var item in salesData)
            {
                dailyData.IncomeAmount = Convert.ToDouble(Convert.ToDecimal(dailyData.IncomeAmount) + Convert.ToDecimal(item.IncomeAmount));
                dailyData.IncomeCount += item.IncomeCount;
            }
            dailyData.ReportShopCount += 1;
            dailyData.UpdateTime = DateTime.Now;

            //获取总商家数
            var count = shopRepo.GetCount(dailyData.MallID, Mall.Enum.Status.Normal);
            if (count == dailyData.ReportShopCount)
            {
                dailyData.IsFinished = true;
            }

            await salesDataDailyRepo.UpdateData(dailyData);
        }

        #endregion

        #region 销售数据V2



        #region 商户
        /// <summary>
        /// 获取收银类型
        /// </summary>
        /// <returns></returns>
        public async Task<List<SalesCashTypeModel>> GetSalesCashTypeV2(GetSalesCashTypeRequest request)
        {
            var cashType = await salesCashTypeRepo.Get(request.MallID);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<SalesCashType>, List<SalesCashTypeModel>>().Map(cashType);
            return ret;
        }

        /// <summary>
        /// 添加销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddSalesDataV2(AddSalesDataRequest request)
        {
            var obj = ObjectMapperManager.DefaultInstance.GetMapper<List<SalesDataModel>, List<SalesData>>().Map(request.List);

            if (obj == null || obj.Count == 0)
            {
                return new ResponseModel { Code = 0, Message = "错误的上报数据" };
            }

            //TODO:验证数据
            var mallConfig = await mallConfigRepo.GetByMallId(request.List[0].MallID);
            if (mallConfig == null)
            {
                return new ResponseModel { Code = 0, Message = "读取配置信息出错" };
            }

            //判断是否审核
            var reporteds = await salesDataRepo.HasReportedV2(request.List[0].ShopID, request.List[0].MallID, request.List[0].IncomeDate);
            //排除了 已审核的
            if (reporteds != null && reporteds.Count > 0 && reporteds.FirstOrDefault().ApproveStatus == ApproveStatus.Approved)
                return new ResponseModel { Code = 0, Message = "该上报日期存在数据" };

            foreach (var item in obj)
            {
                if (mallConfig.IsSaleDataNeedApprove)
                {
                    item.ApproveStatus = ApproveStatus.Approving;
                }
                else
                {
                    item.Approver = "admin";
                    item.ApproverID = 1;
                    item.ApproveStatus = ApproveStatus.Approved;
                    item.AutoApproved = 2;
                    item.ApproveTime = DateTime.Now;
                    item.MallName = "";
                }

            }

            // 如果是驳回 或者 待审核的时候
            if (reporteds != null && reporteds.Count > 0 && (reporteds.FirstOrDefault().ApproveStatus == ApproveStatus.Reject || reporteds.FirstOrDefault().ApproveStatus == ApproveStatus.Approving))
            {

                var laoAmount = reporteds.Sum(x => x.IncomeAmount);
                var IaoCount = reporteds.Sum(x => x.IncomeCount);

                if (reporteds.FirstOrDefault().ApproveStatus == ApproveStatus.Approving)
                { 
                    //将老的金额减去
                     await salesDataDailyRepo.UpdateAsync(reporteds.FirstOrDefault().MallID, reporteds.FirstOrDefault().IncomeDate, laoAmount, IaoCount,1,false);
                }

                // 驳回或者待审核之前的数据 和当前的数据求差集， 然后删除掉
                var ds = reporteds.Where(s => !obj.Select(x => x.ID).Contains(s.ID)); //求并集
                //老的数据给删除了
                foreach (var item in ds.Where(x => x.ID > 0))
                {
                    item.Status = Status.Deleted;
                    await salesDataRepo.UpdateOneAsync(x => x.ID == item.ID, item);
                }

                foreach (var item in obj)
                {
                    if (item.ID > 0)  // 更改原来的数据
                    {
                        //
                        //if ((item.IncomeAmount <0 && item.IncomeCount < 0))
                        //{
                        //    item.Status = Status.Deleted;
                        //}
                        await salesDataRepo.UpdateOneAsync(x => x.ID == item.ID, item);
                    }
                    else //新增了数据
                    {
                        await salesDataRepo.InsertAsync(item);
                    }
                }
            }
            else //待审核的状态
            {
                await salesDataRepo.Add(obj);
            }

            var salesDataList = await salesDataRepo.GetListAsync(t=>t.IncomeDate == request.List[0].IncomeDate &&t.ShopID == request.List[0].ShopID && t.MallID == request.List[0].MallID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (salesDataList!=null && salesDataList.Count>0) {
                foreach (var item in salesDataList)
                {
                    //新增事件记录
                    var entity = new SalesDataRecord()
                    {
                        SalesDataID = item.ID,
                        EventType = 1,
                        IncomeDate = item.IncomeDate,
                        IncomeAmount = item.IncomeAmount,
                        IncomeCount = item.IncomeCount,
                        CashTypeID = item.CashTypeID,
                        CashType = item.CashType,
                        ShopID = item.ShopID,
                        ShopName = item.ShopName,
                        MallID = item.MallID,
                        MallName = item.MallName,
                        Photos = item.Photos,
                        Status = item.Status,
                        ApproveStatus = item.ApproveStatus,
                        CreatorID = item.CreatorID,
                        Creator = item.Creator,
                        CreateTime = DateTime.Now,
                        ApproveTime = item.ApproveTime,
                        ApproverID = item.ApproverID,
                        Approver = item.Approver,
                        Reason = item.Reason,
                        UpdatorID = item.UpdatorID,
                        Updator = item.Updator,
                        UpdateTime = DateTime.Now,
                        Remark = item.Remark,
                        BusinessStartTime = item.BusinessStartTime,
                        BusinessEndTime = item.BusinessEndTime
                    };
                    await salesDataRecordRepo.InsertAsync(entity);
                }
            }
            // 更新数据
            //更新每日销售数据
            await UpdateDailyDataV2(obj);


            //消息推送
            try
            {
                SalesDataMQ.GetInstance.Publish(request.List);
            }
            catch
            {
            }


            return new ResponseModel { Code = 1 };
        }

        /// <summary>
        /// 更新每日销售数据
        /// </summary>
        /// <param name="salesData"></param>
        /// <returns></returns>
        private async Task UpdateDailyDataV2(List<SalesData> salesData)
        {

            //是否存在日销售数据
            var dailyData = await salesDataDailyRepo.Get(salesData[0].MallID, salesData[0].IncomeDate);
            if (dailyData == null)
            {
                dailyData = new SalesDataDaily();
                dailyData.MallID = salesData[0].MallID;
                dailyData.MallName = salesData[0].MallName;
                dailyData.IncomeDate = salesData[0].IncomeDate;
                dailyData.IncomeYear = salesData[0].IncomeDate.Year;
                dailyData.IncomeMonth = salesData[0].IncomeDate.Month;
                dailyData.IncomeDay = salesData[0].IncomeDate.Day;
            }

            foreach (var item in salesData)
            {
                dailyData.IncomeAmount = Convert.ToDouble(Convert.ToDecimal(dailyData.IncomeAmount) + Convert.ToDecimal(item.IncomeAmount));
                dailyData.IncomeCount += item.IncomeCount;
            }
            dailyData.ReportShopCount += 1;
            dailyData.UpdateTime = DateTime.Now;

            //获取总商家数
            var count = shopRepo.GetCount(dailyData.MallID, Mall.Enum.Status.Normal);
            if (count == dailyData.ReportShopCount)
            {
                dailyData.IsFinished = true;
            }

            await salesDataDailyRepo.UpdateData(dailyData);
        }



        public async Task<ResponseModel<MallSalesConfig>> GetMallConfig(long mallId)
        {
            if (mallId <= 0)
            {
                return new ResponseModel<MallSalesConfig>() { Code = -1, Message = "参数有误" };
            }
            try
            {
                 var  mallConfig = await mallConfigRepo.GetByMallId(mallId);
                if (mallConfig == null)
                {
                    return new ResponseModel<MallSalesConfig>() { Code = -1, Message = "未查询到该数据" };
                }
                var d = new MallSalesConfig();
                d.ID = mallConfig.ID;
                d.IsSaleDataNeedApprove = mallConfig.IsSaleDataNeedApprove;
                d.IsSaleDataNeedPhoto = mallConfig.IsSaleDataNeedPhoto;
                d.IsBusinessHours = mallConfig.IsBusinessHours;
                d.MallID = mallConfig.MallID;
                return new ResponseModel<MallSalesConfig>() { Code = 1, Data = d };
            }
            catch (Exception ex)
            {

                throw;
            }




        }


        /// <summary>
        /// 商户上月统计
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ResponseModel<SalesDataMonth>> GetSalesDataMonth(GetSalesDataWhere req)
        {
            //昨日
            DateTime d1 = Convert.ToDateTime(req.IncomeDate.AddDays(-1).ToString("yyyy-MM-dd") + " 00:00:00");
            DateTime d2 = Convert.ToDateTime(req.IncomeDate.AddDays(-1).ToString("yyyy-MM-dd") + " 23:59:59");
            //周
            DateTime w1 = req.IncomeDate;
            DateTime w2 = req.IncomeDate;
            int week = Convert.ToInt32(req.IncomeDate.DayOfWeek.ToString("d"));
            if (week == 0)
            {
                w1 = Convert.ToDateTime(req.IncomeDate.AddDays(-7).ToString("yyyy-MM-dd") + " 00:00:00");
            }
            else
            {
                w1 = Convert.ToDateTime(req.IncomeDate.AddDays(-week).ToString("yyyy-MM-dd") + " 23:59:59");
            }
            //月
            DateTime h1 = new DateTime(req.IncomeDate.Year, req.IncomeDate.Month, 1);
            DateTime h2 = Convert.ToDateTime(req.IncomeDate.ToString("yyyy-MM-dd") + " 23:59:59");
            var data = new SalesDataMonth();
            SalesDetails salesData = null;
            List<SalesData> d = await salesDataRepo.GetDaySalesDataArr(d1, d2, req.MallId, 2, req.ShopId);//    GetDaySalesData(d1, d2, req.MallId, 1, req.ShopId);
            if (d != null && d.Count > 0)
            {
                salesData = GetSalesDatails(d);
            }
            data.DayAmount = salesData;

            var weekData = await salesDataRepo.GetDaySalesDataArr(w1, w2, req.MallId, 2, req.ShopId);// GetDaySalesData(w1, w2, req.MallId, 1, req.ShopId);
            var monthData = await salesDataRepo.GetDaySalesDataArr(h1, h2, req.MallId, 2, req.ShopId);// GetDaySalesData(h1, h2, req.MallId, 1, req.ShopId);

            data.MonthAmount = monthData.Sum(x => x.IncomeAmount).ToString("0.00");
            data.WeekAmount = weekData.Sum(x => x.IncomeAmount).ToString("0.00");

            List<string> listTime = new List<string>();
            for (int i = 1; i <= h2.Day; i++)
            {
                DateTime tm1 = Convert.ToDateTime(h2.ToString("yyyy-MM") + "-" + i + " 00:00:00");
                DateTime tm2 = Convert.ToDateTime(h2.ToString("yyyy-MM") + "-" + i + " 23:59:59");
                var ds = monthData.Where(x => x.IncomeDate >= tm1 && x.IncomeDate <= tm2).ToList();
                if (ds == null || ds.Count == 0)
                {
                    listTime.Add(tm2.ToString("yyyy-MM-dd"));
                }
            }
            data.NoLoadTime = listTime;
            return new ResponseModel<SalesDataMonth>() { Code = 1, Data = data };
        }


        #endregion


        #region 商场

        //审核

        public async Task<ResponseModel> SalesReviewed(SalesReviewedReq req)
        {
            int state = req.State;

            DateTime d1 = Convert.ToDateTime(req.Time.ToString("yyyy-MM-dd") + " 00:00:00");
            DateTime d2 = Convert.ToDateTime(req.Time.ToString("yyyy-MM-dd") + " 23:59:59");
            var d = await salesDataRepo.GetDaySalesData(d1, d2, req.MallId, null, req.ShopId);
            if (d == null || d.Count <= 0)
            {
                return new ResponseModel() { Code = -1, Message = "数据不存在" };
            }

            if (d.FirstOrDefault().ApproveStatus == ApproveStatus.Approved)
            {
                return new ResponseModel() { Code = -1, Message = "不能重复审核" };
            }
            if (req.State == 1)//审核通过  只更改状态
            {
                await salesDataRepo.ApproveAsync(req.MallId, req.ShopId, req.Time, ApproveStatus.Approved, "", req.ApproverID, req.Approver);
                return new ResponseModel() { Code = 1 };
            }
            else //如果是驳回
            {
                var dataDaily = (await salesDataDailyRepo.GetWhere(req.MallId, d1, d2)).FirstOrDefault();

                //把之前汇总的金额再减去
                await salesDataDailyRepo.UpdateAsync(req.MallId, d[0].IncomeDate, d.Sum(x => x.IncomeAmount), d.Sum(x => x.IncomeCount), 1, false);
                //更改状态  
                await salesDataRepo.ApproveAsync(req.MallId, req.ShopId, req.Time, ApproveStatus.Reject, req.Reason, req.ApproverID, req.Approver);
                return new ResponseModel() { Code = 1 };
            }

        }



        /// <summary>
        /// 删除（商户当天所有数据）
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DeleteByDayAsync(GetSalesDataWhere req)
        {
            long mallId = req.MallId;
            long shopId = req.ShopId;
            DateTime incomeDate = req.IncomeDate;

            try
            {
                bool isFinished = false;
                int reportShopCount = 0;

                var salesData = salesDataRepo.GetListByShop(mallId, shopId, incomeDate, incomeDate).FirstOrDefault();
                if (salesData == null)
                {
                    return new ResponseModel { Code = -1, Message = "删除出错" };
                }

                var dataDaily = await salesDataDailyRepo.GetByIncomeDateAsync(mallId, incomeDate);
                if (dataDaily != null)
                {
                    isFinished = false;
                    reportShopCount = 1;

                    await salesDataDailyRepo.UpdateAsync(mallId, dataDaily.IncomeDate, salesData.IncomeAmount, salesData.IncomeCount, reportShopCount, isFinished);
                }

                await salesDataRepo.DeleteAsync(shopId, incomeDate);

                return new ResponseModel { Code = 1 };
            }
            catch (Exception ex)
            {
                return new ResponseModel { Code = -1, Message = "删除出错" };
            }
        }


        //上报明细
        public async Task<ResponseModel<SalesDetails>> GetSalesDataDetails(GetSalesDetails request)
        {
            DateTime d1 = Convert.ToDateTime(request.IncomeDate.ToString("yyyy-MM-dd") + " 00:00:00");
            DateTime d2 = Convert.ToDateTime(request.IncomeDate.ToString("yyyy-MM-dd") + " 23:59:59");
            var d = await salesDataRepo.GetDaySalesData(d1, d2, request.MallId, null, request.ShopId);
            if (d == null || d.Count <= 0)
            {
                return new ResponseModel<SalesDetails>() { Code = -1, Data = null };
            }
            var salesData = GetSalesDatails(d);
            return new ResponseModel<SalesDetails>() { Code = 1, Data = salesData };
        }
        /// <summary>
        /// 销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetSalesDataModel>>> GetSalesDataV2(GetSalesDataRequest request)
        {
            var salesData = await salesDataRepo.GetSalesDataByDate2(request);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<SalesData>, List<GetSalesDataModel>>().Map(salesData);
            ret.ForEach(m => m.IncomeAmount = string.Format("{0:N2}", double.Parse(m.IncomeAmount)));

            ret.ForEach(x => x.ApproveStatusStr = ((ApproveStatus)x.ApproveStatus).GetDesc());

            return new ResponseModel<List<GetSalesDataModel>> { Data = ret };
        }

        public async Task<ResponseModel<Dictionary<string, List<int>>>> GetReportedStatusV2(GetReportedStatusRequest request)
        {
            var salesData = await salesDataRepo.GetReportedStatus(request);
            var dict = new Dictionary<string, List<int>>();
            var dict2 = new List<string>();
            foreach (var item in salesData)
            {
                dict2.Add(DateTime.Parse(item["year"] + "-" + item["month"].ToString().PadLeft(2, '0') + "-" + item["day"].ToString().PadLeft(2, '0')).AddDays(1).ToString("yyyy-MM-dd"));
            }

            var startDate = DateTime.Parse(request.StartDate + "-01");
            var endDate = DateTime.Parse(DateTime.Parse(request.EndDate + "-01").AddMonths(1).ToString("yyyy-MM-01"));
            for (DateTime i = startDate; i < endDate; i = i.AddDays(1))
            {
                var yearMonth = i.ToString("yyyy-MM");
                if (i.Day == 1)
                    dict[yearMonth] = new List<int>();

                if (dict2.Contains(i.ToString("yyyy-MM-dd")))
                    dict[yearMonth].Add(1);
                else
                    dict[yearMonth].Add(0);
            }
            return new ResponseModel<Dictionary<string, List<int>>> { Data = dict };
        }

        public ResponseModel<List<ShopInfo>> GetShopListByMallId(long mallId)
        {
            var d = shopRepo.GetShopListByMallId(mallId).Select(x => new ShopInfo()
            {
                Address = x.Address,
                ID = x.ID,
                MallID = x.MallID,
                Name = x.Name,
                PinYin = x.PinYin,
                SecondaryName = x.SecondaryName

            }).ToList();
            return new ResponseModel<List<ShopInfo>> { Data = d, Code = 1 };
        }

        public ResponseModel<ShopInfo> GetShopById(GetSalesDataWhere req)
        {
            var x = shopRepo.Get(req.ShopId);
            var d=new ShopInfo()
            {
                Address = x.Address,
                ID = x.ID,
                MallID = x.MallID,
                Name = x.Name,
                PinYin = x.PinYin,
                SecondaryName = x.SecondaryName,
                 ShopType=(int)x.ShopType,
                  Status=(int)x.Status
            };
            return new ResponseModel<ShopInfo> { Data = d, Code = 1 };
        }




        /// <summary>
        /// 获取日销售数据
        /// </summary>
        /// <param name="_t"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetDaySalesDataRes>>> GetDaySalesData(GetDaySalesData req)
        {
            DateTime _t = req.Time;
            long mallId = req.MallId;
            DateTime d1 = new DateTime(_t.Year, _t.Month, 1); //第一天
            DateTime d2 = DateTime.Now;
            if (_t.ToString("yyyy-MM") != DateTime.Now.ToString("yyyy-MM"))//如果是当月
            {
                d2 = d1.AddMonths(1).AddMinutes(-1);//最后一天
            }

            List<GetDaySalesDataRes> list = new List<GetDaySalesDataRes>();
            var d = await salesDataRepo.GetDaySalesData(d1, d2, mallId, null);
            var shopList = shopRepo.GetShopListByMallId(mallId);
            var data = from s in d
                       join c in shopList
                       on s.ShopID equals c.ID
                       select s;
            var YsalesData = data.ToList();

            if (YsalesData != null && YsalesData.Count() > 0)
            {
                for (int i = 1; i <= d2.Day; i++)
                {
                    var statTime = Convert.ToDateTime(_t.ToString("yyyy-MM") + "-" + i + " 00:00:00");
                    var endTime = Convert.ToDateTime(_t.ToString("yyyy-MM") + "-" + i + " 23:59:59");
                    //驳回的 
                    var g = YsalesData.Where(x => x.IncomeDate >= statTime && x.IncomeDate <= endTime && x.ApproveStatus == ApproveStatus.Reject).GroupBy(x => x.ShopID).Select(x => x.Key);
                    //待审核  审核通过
                    var g2 = YsalesData.Where(x => x.IncomeDate >= statTime && x.IncomeDate <= endTime && x.ApproveStatus != ApproveStatus.Reject).GroupBy(x => x.ShopID).Select(x => x.Key);

                    int n2 = shopList.Count - g2.Count();//上报完成的
                    list.Add(new GetDaySalesDataRes() { Day = i, UploadStart = (n2 == 0 ? 1 : 0), Count = n2, DateYH = _t.ToString("yyyy-MM") });
                }
            }
            else
            {
                for (int i = 1; i <= d2.Day; i++)
                {
                    int n2 = shopList.Count;//上报完成的
                    list.Add(new GetDaySalesDataRes() { Day = i, UploadStart = (n2 == 0 ? 1 : 0), Count = n2, DateYH = _t.ToString("yyyy-MM") });
                }
            }

            return new ResponseModel<List<GetDaySalesDataRes>> { Data = list, Code = 1 };
        }
        /// <summary>
        /// 获取未上报商户根据组别分组
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<UnFinishedShopGroup>>> GetUnFinishedShopGroupList(GetDaySalesData req)
        {
            var mallConfig = await mallConfigRepo.GetByMallId(req.MallId);
            var shopGroupList = await salesShopGroupRepo.GetSalesShopGroupListAsync(req.MallId);
            var unFinishedShopGroupList = new List<UnFinishedShopGroup>();//商户组别未上报
            var unFinishedShopList = await GetUnFinishedShopListCommon(req);//获取所有未上报的商户

            if (mallConfig != null && mallConfig.IsSalesShopGroup)
            {
                foreach (var item in shopGroupList)
                {
                    var salesShopGroup = new UnFinishedShopGroup();
                    var res = await GetUnFinishedShopListCommon(req, item.ShopNameLists);
                    salesShopGroup.Name = item.Name;
                    salesShopGroup.ShopNameLists = res;
                    if (salesShopGroup.ShopNameLists.Count > 0)
                    {//组别内有数据才添加
                        unFinishedShopGroupList.Add(salesShopGroup);
                    }

                    unFinishedShopList = unFinishedShopList.Where(s => !res.Contains(s)).ToList();//每次去除组别的商户 剩余未其他分组
                }
                if (unFinishedShopList.ToList().Count > 0)
                {
                    unFinishedShopGroupList.Add(new UnFinishedShopGroup()
                    {
                        Name = "其他",
                        ShopNameLists = unFinishedShopList,
                    });
                }

            }
            else {
                unFinishedShopGroupList.Add(new UnFinishedShopGroup()
                {
                    Name = "所有",
                    ShopNameLists = unFinishedShopList,
                });

            }
            return new ResponseModel<List<UnFinishedShopGroup>>() { Code = 1, Data = unFinishedShopGroupList };
        }

        /// <summary>
        /// 通过商户组别ID获取未上报用户信息
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<string>>> GetUnFinishedShopListByShopGroupID(UnFinishedShopByShopGroup req) {

            var request = new GetDaySalesData()
            {
                Time= req.Time,
                MallId=req.MallID
            };
            List<string> ShopList = null;
            var shopGroup = await salesShopGroupRepo.GetSalesShopByID(req.ShopGroupID);
            if (shopGroup!=null) {
                ShopList = shopGroup.ShopNameLists;
            }
            var result = await GetUnFinishedShopListCommon(request, ShopList, req.ShopName);
            return new ResponseModel<List<string>>() { Code = 1, Data = result };
        }

        /// <summary>
        /// 获取未上报商户
        /// </summary>
        /// <param name="req"></param>
        /// <param name="ShopList"></param>
        /// <returns></returns>
        public async Task<List<string>> GetUnFinishedShopListCommon(GetDaySalesData req, List<string> ShopList = null,string shopName= "")
        {
            var allShopList = shopRepo.GetListByFields(req.MallId).Select(s => s.Name).ToList();
            if (allShopList == null || !allShopList.Any())
            {
                return null;
            }
            if (ShopList != null)
            {
                allShopList = ShopList.Where(s=> allShopList.Contains(s)).ToList();
            }

            DateTime d1 = Convert.ToDateTime(req.Time.ToString("yyyy-MM-dd") + " 00:00:00");
            DateTime d2 = Convert.ToDateTime(req.Time.ToString("yyyy-MM-dd") + " 23:59:59");

            List<string> finishedShopNameList = null;
            //已经上报 未审核通过的
            var finishedShopList = (await salesDataRepo.GetDaySalesData(d1, d2, req.MallId, null)).Where(x => x.ApproveStatus != ApproveStatus.Reject);

            if (finishedShopList != null && finishedShopList.Any())
            {
                finishedShopNameList = finishedShopList.Select(s => s.ShopName).ToList();
            }

            var unFinishedShopList = finishedShopNameList != null && finishedShopNameList.Any() ? allShopList.Where(s => !finishedShopNameList.Contains(s)).ToList() : allShopList;
            if (!string.IsNullOrEmpty(shopName)) {
                unFinishedShopList = unFinishedShopList.Where(x=>x.Contains(shopName)).ToList();
            }

            return unFinishedShopList;
        }

        /// <summary>
        /// 获取未上报商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<UnFinishedShop>>> GetUnFinishedShopList(GetDaySalesData req)
        {
            var allShopList = shopRepo.GetListByFields(req.MallId);
            if (allShopList == null || allShopList.Count <= 0)
            {
                return new ResponseModel<List<UnFinishedShop>>() { Code = -1, Data = null, Message = "该商场还没有商户" };
            }

            DateTime d1 = Convert.ToDateTime(req.Time.ToString("yyyy-MM-dd") + " 00:00:00");
            DateTime d2 = Convert.ToDateTime(req.Time.ToString("yyyy-MM-dd") + " 23:59:59");

            List<UnFinishedShop> finishedShopNameList = allShopList.Select(x => new UnFinishedShop() { ShopId = x.ID, ShopName = x.Name }).ToList();
            //已经上报 未审核通过的
            var listData = (await salesDataRepo.GetDaySalesData(d1, d2, req.MallId, null)).Where(x => x.ApproveStatus != ApproveStatus.Reject);

            var finishedShopList = listData.GroupBy(x => x.ShopID).Select(x => new UnFinishedShop() { ShopId = x.Key, ShopName = x.Max(s => s.ShopName) }).ToList();
            List<UnFinishedShop> list = new List<UnFinishedShop>();

            if (finishedShopList != null && finishedShopList.Count() > 0)
            {
                var wheres = allShopList.Where(x => !finishedShopList.Select(s => s.ShopId).ToList().Contains(x.ID));
                finishedShopNameList = wheres.Select(x => new UnFinishedShop() { ShopId = x.ID, ShopName = x.Name }).ToList();
            }


            return new ResponseModel<List<UnFinishedShop>>() { Code = 1, Data = finishedShopNameList };
        }


        /// <summary>
        /// 搜索商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ResponseModel<SearchDataPageRes>> SearchData(GetSearchData req)
        {
            SearchDataPageRes result = new SearchDataPageRes();
            DateTime d1 = Convert.ToDateTime(req.ThisTime.ToString("yyyy-MM-dd") + " 00:00:00");
            DateTime d2 = Convert.ToDateTime(req.ThisTime.ToString("yyyy-MM-dd") + " 23:59:59");

            // var allShopList = shopRepo.GetSuggestList(req.MallId, req.ShopName);
            var shopGroup = await salesShopGroupRepo.GetSalesShopByID(req.ShopGroupID);
            List<long> shopIDList = null;
            if (shopGroup!=null && shopGroup.ShopIDLists.Count>0) {
                shopIDList = shopGroup.ShopIDLists;
            }

            var listData = salesDataRepo.GetDaySalesDataPage(d1, d2, req.MallId,req.Status, req.PageIndex, req.PageSize, req.ShopName, shopIDList);
            var allListData = salesDataRepo.GetDaySalesDataPage(d1, d2, req.MallId, req.Status, 1, 999999, req.ShopName, shopIDList);

            // var listData = await salesDataRepo.GetDaySalesData(d1, d2, req.MallId, req.Status, shopName: req.ShopName, pageIndex:req.PageIndex,pageSize: req.PageSize);
            //  var listCount = await salesDataRepo.GetDaySalesDataCount(d1, d2, req.MallId, req.Status, shopName: req.ShopName);
            List<SearchDataRes> list = new List<SearchDataRes>();
            foreach (var item in listData)
            {
                var d = new SearchDataRes();
                d.ShopId = item.ShopID;
              //  var mod = item.ToList()[0];
                d.ShopName = item.ShopName;
                d.Status = (int)item.ApproveStatus;
                d.StatusStr = item.ApproveStatus.GetDesc();
                d.IncomeDate = item.IncomeDate;
                list.Add(d);
            }
            result.Data = list;
            result.Count = allListData.Count;

            return new ResponseModel<SearchDataPageRes>() { Code = 1, Data = result }; 
        }

        #endregion

        private Dictionary<long, List<SalesData>> getShopSales(List<SalesData> d, List< Shop> shopList, Func<SalesData, bool> fun)
        {
            Dictionary<long, List<SalesData>> list = new Dictionary<long, List<SalesData>>();
            var data = from s in d
                       join c in shopList
                       on s.ShopID equals c.ID
                       select s;
            if (data != null && d.Count > 0)
            {

                var g = data.Where(fun).GroupBy(x => x.ShopID).Select(x => new { key = x.Key, mod = x.ToList() });
                foreach (var item in g)
                {
                    list.Add(item.key, item.mod);
                }
                return list;
            }
            return null;
        }
        private SalesDetails GetSalesDatails(List<SalesData> d)
        {
            var data = d.GroupBy(x => x.CashTypeID);
            var salesData = new SalesDetails();
            salesData.ApproveStatus = (int)d[0].ApproveStatus;
            salesData.ApproveStatusStr = d[0].ApproveStatus.GetDesc();
            salesData.IncomeDate = d[0].IncomeDate;
            salesData.ShopID = d[0].ShopID;
            salesData.ShopName = d[0].ShopName;
            salesData.Photos = d[0].Photos;
            salesData.Remark = d[0].Remark;
            var list = new List<SalesDataDetailsModel>();
            foreach (var item in data)
            {
                var model = new SalesDataDetailsModel();
                model.CashTypeID = item.Key;
                model.CashType = item.Max(x => x.CashType);
                model.IncomeAmount = item.Sum(x => x.IncomeAmount);
                model.IncomeCount = item.Sum(x => x.IncomeCount);
                list.Add(model);
            }
            list.Add(new SalesDataDetailsModel() { CashType = "今日总计", CashTypeID = -1, IncomeAmount = list.Sum(x => x.IncomeAmount), IncomeCount = list.Sum(x => x.IncomeCount) });

            salesData.DetailsModel = list;
            return salesData;
        }


        #endregion


    }
}