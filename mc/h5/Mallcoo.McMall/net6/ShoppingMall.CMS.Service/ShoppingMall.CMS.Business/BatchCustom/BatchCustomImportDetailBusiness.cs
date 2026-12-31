using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.Repository.MongoDB.BatchCustom;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Web.Util;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum;
using Mc.MPUserIdentity.ContractModel;
using System.IO;
using ShoppingMall.CMS.Business.Flush.Custom;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;
using MySql.Data.MySqlClient;
using System.Transactions;
using Mc.Mall.Enum;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Response;
using ShoppingMall.Entity.Custom.ERP;
using TransactionOptions = System.Transactions.TransactionOptions;

namespace ShoppingMall.CMS.Business.BatchCustom
{
    /// <summary>
    /// 批量定制单导入记录
    /// </summary>
    public class BatchCustomImportDetailBusiness
    {
        #region GetInstance

        private static Lazy<BatchCustomImportDetailBusiness> _instance = new Lazy<BatchCustomImportDetailBusiness>(() => new BatchCustomImportDetailBusiness());
        public static BatchCustomImportDetailBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        BCImportDetailRepository bcImportDetailRep => RepositoryContainer.Resolve<BCImportDetailRepository>();

        /// <summary>
        /// 定制商品活动仓储
        /// </summary>
        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();
        BCImportHistoryRepository bcImportHistoryRep => RepositoryContainer.Resolve<BCImportHistoryRepository>();

        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();


        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        DownLoadTaskRepositoryAsync downLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        WorkShopPrintConfigRepository workShopPrintConfigRep => RepositoryContainer.Resolve<WorkShopPrintConfigRepository>();

        #endregion

        /// <summary>
        /// 获取订单导入记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetBCImportDetailDto>> GetPageList(GetBCImportDetailRequest request)
        {
            var result = new PageResult<List<GetBCImportDetailDto>>();

            var filter = GetFilter(request);
            result.Count = (int)bcImportDetailRep.Count(filter);
            var project = BCImportDetailRepository.Projection.Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            var sort = BCImportDetailRepository.Sort.Descending(x => x.ID);
            var totalCount = bcImportDetailRep.Count(filter);
            var importDetails = bcImportDetailRep.GetList(filter: filter, projection: project, sort: sort, skip: (request.PageIndex - 1) * request.PageSize, limit: request.PageSize);
            result.Data = new List<GetBCImportDetailDto>();
            if (importDetails.Count == 0)
            {
                return result;
            }
            var atcId = importDetails.FirstOrDefault().ActID;
            var customConfigs = customConfigRep.GetList(x => x.MallID == request.MallID && x.ActID == atcId);
            foreach (var item in importDetails)
            {
                GetBCImportDetailDto dto = ModelConverter.ConvertObject<BatchCustomImportDetail, GetBCImportDetailDto>(item);
                dto.ImportStatusDesc = dto.ImportStatus.GetDescription();
                var sp = item.SkuName.Split(',');
                dto.WineBody = sp[0];
                dto.Relish = sp[1];
                dto.WineLabel = customConfigs.FirstOrDefault(x => x.ID == dto.WineLabelID)?.Property2 ?? "";
                dto.WineLabelBack = customConfigs.FirstOrDefault(x => x.ID == dto.WineLabelBackID)?.Property2 ?? "";
                result.Data.Add(dto);
            }
            return result;
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private FilterDefinition<BatchCustomImportDetail> GetFilter(GetBCImportDetailRequest request)
        {
            var filter = BCImportDetailRepository.Filter.Where(x => x.MallID == request.MallID && x.BCOrderNo == request.OrderNo && x.ImportStatus != BCImportStatus.UnPreImg && x.Status == Mc.Mall.Enum.Status.Normal);
            if (request.ImportStatus != 0)
            {
                filter &= BCImportDetailRepository.Filter.Where(x => x.ImportStatus == request.ImportStatus);
            }
            if (!string.IsNullOrWhiteSpace(request.BatchNo))
            {
                filter &= BCImportDetailRepository.Filter.Where(x => x.BatchNo == request.BatchNo);
            }
            if (!string.IsNullOrWhiteSpace(request.CreateBatchNo))
            {
                filter &= BCImportDetailRepository.Filter.Where(x => x.CreateBatchNo == request.CreateBatchNo);
            }
            return filter;
        }

        /// <summary>
        /// 获取酒标相关信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<GetWineLabelDto> GetWineLabel(long mallId)
        {
            var result = new Result<GetWineLabelDto>();
            result.Data = new GetWineLabelDto();
            var act = customActivityRep.Get(x => x.MallID == mallId && x.ActType == ActTypeEnum.Normal && x.IsOnline && x.Status == Mc.Mall.Enum.Status.Normal);
            if (act == null)
            {
                result.SetError("当前无私定活动，请检查");
                return result;
            }
            var configs = customConfigRep.GetList(x => x.MallID == act.MallID && x.Status == Mc.Mall.Enum.Status.Normal && (x.Type == CustomConfigType.WineLabel || x.Type == CustomConfigType.WineLabelBack));
            result.Data.WineLabelList = configs.Where(x => x.Type == CustomConfigType.WineLabel).OrderBy(x => x.Sort).ToDictionary(x => x.ID.ToString(), x => x.Property2);
            result.Data.WineLabelBackList = configs.Where(x => x.Type == CustomConfigType.WineLabelBack).OrderBy(x => x.Sort).ToDictionary(x => x.ID.ToString(), x => x.Property2);
            return result;
        }


        /// <summary>
        /// 保存导入信息
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="fileExt"></param>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> SaveImport(Stream fs, string fileExt, BCOrderImportRequest request, CMSUserSModel user)
        {
            var result = new Result();
            //添加分布式锁
            var locked = rep_Redis.LockeTake(request.OrderNo, "SaveImport");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }
            var res = GetExcelData(fs, fileExt);
            BatchCustomImportHistory history = new BatchCustomImportHistory(request.MallID, request.OrderNo, 0, "", 1);
            history.Creator = user.Name;
            history.CreatorID = user.ID;
            history.Updator = user.Name;
            history.UpdatorID = user.ID;
            if (res.Code != CodeEnum.Success)
            {
                history.ImportStatus = 2;
                history.Msg = res.Message;
                bcImportHistoryRep.Insert(history);
                rep_Redis.LockRelease(request.OrderNo, "SaveImport");
                return res;
            }

           var  check_Data = CheckData(res.Data, request.MallID, request.OrderNo
                , request.IsReset
                , user
                , out List<BatchCustomOrderDetail> orderDetails
                , out Product product
                , out CustomActivity act
                , out Dictionary<string, Tuple<long, long>> wineBodysDict
                , out Dictionary<string, Tuple<long, long>> relishsDict);
            if (check_Data.Code != CodeEnum.Success)
            {
                history.ImportStatus = 2;
                history.Msg = check_Data.Message;
                bcImportHistoryRep.Insert(history);
                rep_Redis.LockRelease(request.OrderNo, "SaveImport");
                result.SetError(check_Data.Message);
                return result;
            }

            var list = res.Data;
            var customConfigs = customConfigRep.GetList(x => x.MallID == act.MallID && x.Status == Mc.Mall.Enum.Status.Normal);
            List<BatchCustomImportDetail> importDetails = new List<BatchCustomImportDetail>();
            var index = 0;
            StringBuilder errStrBuiler = new StringBuilder();
            int.TryParse(check_Data.Data, out int batchNbr);
            batchNbr = batchNbr == 0 ? 1 : (batchNbr + 1);
            string batchNo = batchNbr.ToString("D3");
            var shopConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(product.MallID, product.ShopID).Data;
          
            var workShopConfig = workShopPrintConfigRep.Get(x => x.WorkShopType == act.WorkShopType);
            foreach (var item in list)
            {
                var detail = new BatchCustomImportDetail();
                detail.MallID = product.MallID;
                detail.ShopID = product.ShopID;
                detail.ShopCode = shopConfig.ShopCode;
                detail.ProductID = product.ID;
                var property1ValueID = wineBodysDict[item.WineBody].Item1;
                var property2ValueID = relishsDict[item.Relish].Item1;
                detail.SkuID = $"{ property1ValueID},{property2ValueID}";
                var orderDetail = orderDetails.FirstOrDefault(x => x.PropertyValueIds == detail.SkuID);
                detail.WineBody = item.WineBody;
                detail.Relish = item.Relish;
                detail.SkuName = item.WineBody + "," + item.Relish;
                detail.Quantity = item.Qty;
                detail.BCOrderNo = request.OrderNo;
                detail.BCOrderID = orderDetail.BCOrderID;
                detail.BCOrderDetailID = orderDetail.ID;
                detail.Province = item.Provice.Trim().Replace(" ", "");
                detail.City = item.City.Trim().Replace(" ", "");
                detail.District = item.Area.Trim().Replace(" ", "");
                detail.ReceiveAddress = item.Address.Trim().Replace(" ", "");
                detail.Receiver = item.Recipient.Trim().Replace(" ", "");
                detail.ReceiverPhone = item.Mobile.Trim().Replace(" ", "");
                var checkRes = await CheckAddr(product.MallID,act, detail.UniqueCode, detail, workShopConfig);
                if (checkRes.BizCode != 1)
                {
                    errStrBuiler.Append($"第{index + 1}条,邮寄地址信息有误:{checkRes.Msg};");
                }
                var labelBack = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack && x.Property2 == item.WineLabelBack);
                if (labelBack == null)
                {
                    errStrBuiler.Append($"第{index + 1}条,酒标背景填写错误;");
                }
                detail.WineLabelBackID = labelBack?.ID ?? 0;
                var wineBody = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == property1ValueID);
                detail.Year = wineBody.Property2;
                detail.WineBodyID = wineBody.ID;
                var wineRelish = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.Relish && x.PropertyValueID == property2ValueID);
                detail.RelishID = wineRelish.ID;
                var label = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel && x.Property2 == item.WineLabel);
                if (label == null)
                {
                    errStrBuiler.Append($"第{index + 1}条,酒标填写错误;");
                }
                detail.WineLabelID = label?.ID ?? 0;
                var wish = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                detail.WineWishID = wish.ID;
                detail.WishTitle = item.WishTitle;
                if (!string.IsNullOrWhiteSpace(item.WTFont))
                {
                    detail.WTFont = item.WTFont;
                }
                if (!string.IsNullOrWhiteSpace(item.WCFont))
                {
                    detail.WCFont = item.WCFont;
                }
                detail.WishContent = item.WishContent;
                detail.UpdateTime = DateTime.Now;
                detail.CreateTime = DateTime.Now;
                detail.Creator = user.Name;
                detail.Updator = user.Name;
                detail.CreatorID = user.ID;
                detail.UpdatorID = user.ID;
                detail.ActID = act.ID;
                detail.ActType = act.ActType;

                detail.MallID = request.MallID;
                detail.Status = Status.Normal;
                detail.BatchNo = batchNo;
                importDetails.Add(detail);
                index++;
            }
            history.BatchNo = batchNo;
            history.Qutity = importDetails.Sum(x => x.Quantity);
            if (errStrBuiler.Length > 0)
            {
                result.SetErrorMsg(errStrBuiler.ToString());
                history.Msg = errStrBuiler.ToString();
                history.ImportStatus = 2;
                bcImportHistoryRep.Insert(history);
                rep_Redis.LockRelease(request.OrderNo, "SaveImport");
                return result;
            }
            //result = updDetailQty(importDetails, user);
            //if (result.Code != CodeEnum.Success) {
            //    return result;
            //}
            bcImportDetailRep.InsertBatch(importDetails);
            //添加导入记录
            bcImportHistoryRep.Insert(history);
            rep_Redis.LockRelease(request.OrderNo, "SaveImport");
            return result;
        }

        /// <summary>
        /// 顺丰接口检查地址是否有效
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uniqueCode"></param>
        /// <param name="item"></param>
        /// <param name="jdSendConfig"></param>
        /// <returns></returns>
        private async Task<ERPBase<object>> CheckAddr(long mallID, CustomActivity act, string uniqueCode, BatchCustomImportDetail item, WorkShopPrintConfig workShopConfig)
        {
            var request = new SfOrderPreRequest();
            request.CargoName = "酒";
            request.MallID = mallID;
            request.OrderNo = uniqueCode;
            request.Quantity = item.Quantity;
            var contactInfos = new List<SfContactInfoModel>();
            contactInfos.Add(new SfContactInfoModel
            {
                ContactType = 1,
                Province = "省",
                City = "市",
                County = "区",
                Contact = workShopConfig.Sender,
                Mobile = workShopConfig.SenderMobile,
                Address = workShopConfig.SendAddress
            });
            contactInfos.Add(new SfContactInfoModel
            {
                ContactType = 2,
                Province = item.Province,
                City = item.City,
                County = item.District,
                Contact = item.Receiver,
                Mobile = item.ReceiverPhone,
                Address = item.ReceiverPhone
            });
            request.ContactInfos = contactInfos;
            request.ActType = (int)act.ActType;
            request.LogisticyType = (int)workShopConfig.LogisticyType;
            return await SfOrderPreService.GetInstance.Execute(request, mallID, uniqueCode);
        }

        private Result updDetailQty(List<BatchCustomImportDetail> importDetails, CMSUserSModel user)
        {
            var result = new Result();
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (var context = new EFContext())
                {
                    var gp = importDetails.GroupBy(x => x.BCOrderDetailID).Select(x => new
                    {
                        id = x.Key,
                        qty = x.Sum(t => t.Quantity)
                    }).ToList();
                    foreach (var item in gp)
                    {
                        bool isOk = UpdateQty(context, item.id, -item.qty, user.ID, user.Name);
                        if (!isOk)
                        {
                            result.SetError("更新订单明细剩余数量失败");
                            return result;
                        }
                    }
                    context.SaveChanges();
                    scope.Complete();
                }
            }

            return result;

        }

        /// <summary>
        /// 更新批量订单明细剩余数量
        /// </summary>
        /// <param name="context"></param>
        /// <param name="id"></param>
        /// <param name="qty"></param>
        /// <param name="userId"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        public bool UpdateQty(EFContext context, long id, int qty, long userId, string uname)
        {
            string sql = "  update `batch_custom_order_detail` set " +
               "remain_quantity =remain_quantity+ @RemainQuantity," +
               "updator_id = @updatorId,Updator = @updator,update_time = @updateTime " +
               "where id = @id and remain_quantity>=-@RemainQuantity";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@RemainQuantity",qty),
                new MySqlParameter("@updatorId",userId),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",uname),
           };
            return context.Database.ExecuteSqlCommand(sql, parms) > 0;
        }

        /// <summary>
        /// 读取Excel数据
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="fileExt"></param>
        /// <returns></returns>
        public Result<List<BatchOrderExcelDto>> GetExcelData(Stream fs, string fileExt)
        {
            var result = new Result<List<BatchOrderExcelDto>>();
            IWorkbook workbook;
            if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
            else if (fileExt == ".xls") { workbook = new HSSFWorkbook(fs); }
            else { workbook = null; }
            if (workbook == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件格式不正确";
                return result;
            }
            ISheet sheet = workbook.GetSheetAt(0);
            var list = new List<BatchOrderExcelDto>();
            try
            {
                //数据
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    BatchOrderExcelDto dr = new BatchOrderExcelDto();
                    dr.WineBody = sheet.GetRow(i).GetCell(0) == null ? "" : sheet.GetRow(i).GetCell(0).ToString();
                    dr.Relish = sheet.GetRow(i).GetCell(1) == null ? "" : sheet.GetRow(i).GetCell(1).ToString();
                    dr.WineLabel = sheet.GetRow(i).GetCell(2) == null ? "" : sheet.GetRow(i).GetCell(2).ToString();
                    dr.WineLabelBack = sheet.GetRow(i).GetCell(3) == null ? "" : sheet.GetRow(i).GetCell(3).ToString();
                    dr.Qty = sheet.GetRow(i).GetCell(4) == null ? 0 : Convert.ToInt32(sheet.GetRow(i).GetCell(4).ToString());
                    dr.WishTitle = sheet.GetRow(i).GetCell(5) == null ? "" : sheet.GetRow(i).GetCell(5).ToString();
                    dr.WTFont = sheet.GetRow(i).GetCell(6) == null ? "" : sheet.GetRow(i).GetCell(6).ToString();
                    dr.WishContent = sheet.GetRow(i).GetCell(7) == null ? "" : sheet.GetRow(i).GetCell(7).ToString();
                    dr.WCFont = sheet.GetRow(i).GetCell(8) == null ? "" : sheet.GetRow(i).GetCell(8).ToString();
                    dr.Recipient = sheet.GetRow(i).GetCell(9) == null ? "" : sheet.GetRow(i).GetCell(9).ToString();
                    dr.Mobile = sheet.GetRow(i).GetCell(10) == null ? "" : sheet.GetRow(i).GetCell(10).ToString();
                    dr.Provice = sheet.GetRow(i).GetCell(11) == null ? "" : sheet.GetRow(i).GetCell(11).ToString();
                    dr.City = sheet.GetRow(i).GetCell(12) == null ? "" : sheet.GetRow(i).GetCell(12).ToString();
                    dr.Area = sheet.GetRow(i).GetCell(13) == null ? "" : sheet.GetRow(i).GetCell(13).ToString();
                    dr.Address = sheet.GetRow(i).GetCell(14) == null ? "" : sheet.GetRow(i).GetCell(14).ToString();
                    list.Add(dr);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = "表数据解析错误";
            }
            result.Data = list;
            return result;
        }

        /// <summary>
        /// 重置明细
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallID"></param>
        /// <param name="orderNo"></param>
        /// <param name="user"></param>
        private void ResetImportDetail(UnitOfWork work, long mallID, string orderNo, CMSUserSModel user)
        {
            var list = bcImportDetailRep.GetList(x => x.MallID == mallID && x.BCOrderNo == orderNo && x.ImportStatus == BCImportStatus.UnGenerate);
            if (list.Count == 0) { return; }
            var dict = list.GroupBy(x => x.BCOrderDetailID).ToDictionary(x => x.Key, x => x.Sum(t => t.Quantity));
            foreach (var item in dict)
            {
                //work.BatchCustomOrderDetailRep.UpdateQty(item.Key, item.Value, user.ID, user.Name);
                bcImportDetailRep.UpdateMany(x => x.BCOrderDetailID == item.Key && x.ImportStatus == BCImportStatus.UnGenerate
                , x => x.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="list"></param>
        /// <param name="mallID"></param>
        /// <param name="act"></param>
        /// <param name="wineBodysDict"></param>
        /// <param name="relishsDict"></param>
        /// <returns></returns>
        private Result<string> CheckData(List<BatchOrderExcelDto> list, long mallID
            , string bcOrderNo, bool isReset, CMSUserSModel user
            , out List<BatchCustomOrderDetail> orderDetails
            , out Product product, out CustomActivity act
            , out Dictionary<string, Tuple<long, long>> wineBodysDict
            , out Dictionary<string, Tuple<long, long>> relishsDict)
        {
            var result = new Result<string>();
            orderDetails = new List<BatchCustomOrderDetail>();
            product = new Product();
            act = new CustomActivity();
            wineBodysDict = new Dictionary<string, Tuple<long, long>>();
            relishsDict = new Dictionary<string, Tuple<long, long>>();
            if (list == null || list.Count == 0)
            {
                result.SetErrorMsg("表格无数据");
                return result;

            }
            if (list.Any(x => x.Qty <= 0 || string.IsNullOrWhiteSpace(x.Mobile) || string.IsNullOrWhiteSpace(x.Recipient)
           || string.IsNullOrWhiteSpace(x.WishContent) || string.IsNullOrWhiteSpace(x.WishTitle) || string.IsNullOrWhiteSpace(x.WineLabelBack)
           || string.IsNullOrWhiteSpace(x.Provice) || string.IsNullOrWhiteSpace(x.City) || string.IsNullOrWhiteSpace(x.Area)
           || string.IsNullOrWhiteSpace(x.WineLabel) || string.IsNullOrWhiteSpace(x.Relish)
           || string.IsNullOrWhiteSpace(x.WineBody) || string.IsNullOrWhiteSpace(x.Address)))
            {
                result.SetErrorMsg("表格数据存在缺失，请检查");
                return result;
            }

            act = customActivityRep.Get(x => x.Status == Mc.Mall.Enum.Status.Normal && x.MallID == mallID && x.ActType == ActTypeEnum.Normal && x.IsOnline);
            if (act == null)
            {
                result.SetErrorMsg("暂无私定商品");
                return result;
            }
            var wineBodys = list.Select(x => x.WineBody).Distinct().ToList();
            var relishs = list.Select(x => x.Relish).Distinct().ToList();
            var activity = act;
            using (UnitOfWork work = new UnitOfWork())
            {
                var bcOrder = work.BatchCustomOrderRep.Get(x => x.BCOrderNo == bcOrderNo);
                if (bcOrder == null)
                {
                    result.SetError("参数错误,未查寻到对应的批量下单数据");
                    return result;
                }
                var returnOrder = work.BatchCustomReturnOrderRep.Get(x => x.BCOrderID == bcOrder.ID && x.Status == Status.Normal && x.ReturnStatus != BCReturnStatus.Cancel && x.ReturnStatus != BCReturnStatus.Reject);
                if (returnOrder != null)
                {
                    result.SetError($"当前订单退款中");
                    if (returnOrder.ReturnStatus == BCReturnStatus.Returned)
                    {
                        result.SetError($"当前订单已退款");
                    }
                    return result;
                }
                if (bcOrder.BCOrderStatus != BCOrderStatus.Payed && bcOrder.BCOrderStatus != BCOrderStatus.PartCompleted)
                {
                    result.SetError($"当前批量下单订单状态不能操作：{bcOrder.BCOrderStatus.GetDescription()}");
                    return result;
                }
                product = work.ProductRep.Get(x => x.ID == activity.ProductID);
                var propertyValues = work.PropertyValueRep.GetList(x => x.ProductID == activity.ProductID && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
                wineBodysDict = propertyValues.Where(x => wineBodys.Contains(x.Name)).ToList().ToDictionary(x => x.Name, x => new Tuple<long, long>(x.ID, x.ProductPropertyID));
                relishsDict = propertyValues.Where(x => relishs.Contains(x.Name)).ToList().ToDictionary(x => x.Name, x => new Tuple<long, long>(x.ID, x.ProductPropertyID));
                orderDetails = work.BatchCustomOrderDetailRep.GetList(x => x.BCOrderNo == bcOrderNo).ToList();
                if (orderDetails.Count == 0)
                {
                    result.SetError("参数错误");
                    return result;
                }
                if (isReset)
                {
                    ResetImportDetail(work, mallID, bcOrderNo, user);
                }
            }
            if (wineBodysDict.Count != wineBodys.Count)
            {
                result.SetErrorMsg("酒体有误，请检查");
                return result;
            }
            if (relishsDict.Count != relishs.Count)
            {
                result.SetErrorMsg("风味有误，请检查");
                return result;
            }
            var gpList = list.GroupBy(x => x.WineBody + "," + x.Relish).Select(x => new
            {
                skuName = x.Key,
                qty = x.Sum(t => t.Qty)
            }).ToList();
            var bcImportDetails = bcImportDetailRep.GetList(x => x.BCOrderNo == bcOrderNo && x.Status == Status.Normal);
            var _bcImportDetails = bcImportDetails.Where(x => x.ImportStatus == BCImportStatus.UnGenerate || x.ImportStatus == BCImportStatus.UnPreImg).ToList();
            foreach (var gp in gpList)
            {
                var orderDetail = orderDetails.FirstOrDefault(x => x.PropertyValueNames == gp.skuName);
                if (orderDetail == null)
                {
                    result.SetErrorMsg("酒体风味有误，请检查");
                    return result;
                }
                var qty = _bcImportDetails.Where(x => x.SkuID == orderDetail.PropertyValueIds).Sum(x => x.Quantity);
                if (orderDetail.RemainQuantity < gp.qty + qty)
                {
                    result.SetErrorMsg($"【{gp.skuName}】导入数量超过下单数据，请检查");
                    return result;
                }
            }
            result.Data = bcImportDetails.OrderByDescending(x => x.ID)?.FirstOrDefault()?.BatchNo ?? "0";
            return result;
        }


        /// <summary>
        /// 更新寄语内容
        /// </summary>
        /// <param name="request"></param>
        /// <param name="client_Base_Url"></param>
        /// <returns></returns>
        public async Task<Result> UpdateBCWish(BCUpdateWishRequest request, string client_Base_Url, CMSUserSModel user)
        {
            Result result = CheckData(request);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }
            var list = bcImportDetailRep.GetList(x => request.IdList.Contains(x.ID) && x.MallID == request.MallID).ToList();
            if (list.Count == 0)
            {
                result.SetError("导入记录不存在");
                return result;
            }
            if (list.Exists(t => t.ImportStatus != BCImportStatus.UnGenerate))
            {
                result.SetError("存在不可以修改的导入记录，请刷新后重试");
                return result;
            }
            string year = list.FirstOrDefault().Year;
            CustomOrderFlushBusiness.GetInstance.baseUrl = client_Base_Url;
            string imgUrl = await CustomOrderFlushBusiness.GetInstance.GetImg(request.Content, request.Type == ColorTypeEnum.MainTitle ? 2 : 3, year, request.Font, request.FontSize, request.TextAlign, request.VerticalAlign);
            if (string.IsNullOrWhiteSpace(imgUrl))
            {
                result.SetError("生成图片错误");
                return result;
            }
            if (request.Type == ColorTypeEnum.Wishes)
            {
                bcImportDetailRep.UpdateMany(x => request.IdList.Contains(x.ID), x => x.Set(t => t.WishContent, request.Content)
                .Set(t => t.WishContentImg, imgUrl).Set(t => t.WCFont, request.Font).Set(t => t.WCFontSize, request.FontSize)
                .Set(t=>t.WCTextAlign,request.TextAlign).Set(t=>t.WCVerticalAlign,request.VerticalAlign)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
            else if (request.Type == ColorTypeEnum.MainTitle)
            {
                bcImportDetailRep.UpdateMany(x => request.IdList.Contains(x.ID), x => x.Set(t => t.WishTitle, request.Content)
                .Set(t => t.WishTitleImg, imgUrl).Set(t => t.WTFont, request.Font)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
            return result;
        }

        /// <summary>
        /// 更新寄语内容---数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(BCUpdateWishRequest request)
        {
            Result result = new Result();
            if (request.MallID < 1000)
            {
                result.SetError("参数错误");
                return result;
            }
            if (request.IdList == null || request.IdList.Count == 0 || request.Type == 0)
            {
                result.SetError("请选择需要修改的数据");
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.Content) || string.IsNullOrWhiteSpace(request.Font))
            {
                result.SetError("请填写相关寄语信息");
                return result;
            }
            if (request.Type == ColorTypeEnum.Wishes && string.IsNullOrWhiteSpace(request.FontSize))
            {
                result.SetError("请填写寄语字体");
                return result;
            }

            return result;
        }


        /// <summary>
        /// 更新导入信息数量
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdBCImportDetailQty(UpdBCImportDetailQtyRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.BCOrderNo) || request.ID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            if (request.Quantity <= 0)
            {
                result.SetError("数量不能为0");
                return result;
            }
            var details = bcImportDetailRep.GetList(x => x.MallID == request.MallID && x.BCOrderNo == request.BCOrderNo && x.Status == Status.Normal);
            var detail = details.FirstOrDefault(x => x.ID == request.ID);
            if (detail.Quantity == request.Quantity)
            {
                result.Code = CodeEnum.NoTips;
                result.Message = "与原始值相同不需要更新";
                return result;
            }
            if (detail == null)
            {
                result.SetError("参数错误,未查询到相应的记录");
                return result;
            }
            if (detail.ImportStatus != BCImportStatus.UnGenerate)
            {
                result.SetError("该条数据不能调整，请刷新后重试");
                return result;
            }

            var qty = request.Quantity - detail.Quantity;

            if (qty > 0)
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var bcOrderDetail = work.BatchCustomOrderDetailRep.Get(x => x.BCOrderNo == request.BCOrderNo && x.ID == detail.BCOrderDetailID);
                    var quantity = details.Where(x => x.ID != request.ID && x.SkuID == bcOrderDetail.PropertyValueIds && (x.ImportStatus == BCImportStatus.UnGenerate || x.ImportStatus == BCImportStatus.UnPreImg)).Sum(x => x.Quantity);
                    if (bcOrderDetail.RemainQuantity < Math.Abs(qty) + quantity + detail.Quantity)
                    {
                        result.SetError("该商品的余量不足");
                        return result;
                    }
                    //var isOk = work.BatchCustomOrderDetailRep.UpdateQty(bcOrderDetail.ID, qty, user.ID, user.Name);
                    //if (!isOk)
                    //{
                    //    result.SetError("更新失败，请检查余量");
                    //    return result;
                    //}
                }
            }
            bcImportDetailRep.UpdateOne(x => x.ID == detail.ID, x => x.Inc(t => t.Quantity, qty)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            return result;
        }

        /// <summary>
        /// 更新导入记录 收货人地址
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public async Task<Result> UpdBCImportDetailAddr(UpdBCImportDetailAddrRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.BCOrderNo) || request.ID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.Province) || string.IsNullOrWhiteSpace(request.City) || string.IsNullOrWhiteSpace(request.District)
              || string.IsNullOrWhiteSpace(request.Receiver) || string.IsNullOrWhiteSpace(request.ReceiveAddress) || string.IsNullOrWhiteSpace(request.ReceiverPhone))
            {
                result.SetError("邮寄地址不完整，请检查");
                return result;
            }
            var detail = bcImportDetailRep.Get(x => x.ID == request.ID && x.MallID == request.MallID && x.BCOrderNo == request.BCOrderNo);
            if (detail == null)
            {
                result.SetError("参数错误,未查询到相应的记录");
                return result;
            }
            if (detail.ImportStatus != BCImportStatus.UnGenerate)
            {
                result.SetError("该条数据不能调整，请刷新后重试");
                return result;
            }
            detail.Province = request.Province.Trim().Replace(" ", "");
            detail.City = request.City.Trim().Replace(" ", "");
            detail.District = request.District.Trim().Replace(" ", "");
            detail.ReceiveAddress = request.ReceiveAddress.Trim().Replace(" ", "");
            detail.Receiver = request.Receiver.Trim().Replace(" ", "");
            detail.ReceiverPhone = request.ReceiverPhone.Trim().Replace(" ", "");
            var jdSendConfig = JDSendConfigBusiness.GetInstance.Get(request.MallID, detail.ShopID)?.Data ?? new JDSendConfig();
            var act = customActivityRep.Get(x => x.ProductID == detail.ProductID && x.Status == Status.Normal && x.IsOnline);
            var workShopConfig = workShopPrintConfigRep.Get(x => x.WorkShopType == act.WorkShopType);
            var res = await CheckAddr(request.MallID, act, detail.UniqueCode, detail, workShopConfig);
            if (res.BizCode != 1)
            {
                result.SetError($"邮寄地址有误，请检查：{res.Msg}");
                return result;
            }
            bcImportDetailRep.UpdateOne(x => x.ID == detail.ID, x => x
            .Set(t => t.Province, detail.Province).Set(t => t.City, detail.City).Set(t => t.District, detail.District)
            .Set(t => t.ReceiveAddress, detail.ReceiveAddress).Set(t => t.Receiver, detail.Receiver).Set(t => t.ReceiverPhone, detail.ReceiverPhone)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            return result;
        }


        /// <summary>
        /// 更新酒标与酒标背景
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdBCImportDetailLabel(UpdBCImportDetailLabelRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.BCOrderNo) || request.ID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            //添加分布式锁
            var locked = rep_Redis.LockeTake(request.BCOrderNo, "UpdBCImportDetailLabel");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }
            var detail = bcImportDetailRep.Get(x => x.ID == request.ID && x.MallID == request.MallID && x.BCOrderNo == request.BCOrderNo);
            if (detail == null)
            {
                result.SetError("参数错误,未查询到相应的记录");
                rep_Redis.LockRelease(request.BCOrderNo, "UpdBCImportDetailLabel");
                return result;
            }
            if (detail.ImportStatus != BCImportStatus.UnGenerate)
            {
                result.SetError("该条数据不能调整，请刷新后重试");
                rep_Redis.LockRelease(request.BCOrderNo, "UpdBCImportDetailLabel");
                return result;
            }
            bcImportDetailRep.UpdateOne(x => x.ID == detail.ID, x => x
           .Set(t => t.WineLabelID, request.WineLabelID).Set(t => t.WineLabelBackID, request.WineLabelBackID)
           .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            rep_Redis.LockRelease(request.BCOrderNo, "UpdBCImportDetailLabel");
            return result;
        }

        /// <summary>
        /// 导入记录查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetImportHistoryDto>> GetImportHistory(GetImportHistoryRequest request)
        {
            var result = new PageResult<List<GetImportHistoryDto>>();
            var filter = BCImportHistoryRepository.Filter.Where(x => x.MallID == request.MallID);
            if (request.ImportStatus > 0)
            {
                filter = BCImportHistoryRepository.Filter.And(filter, BCImportHistoryRepository.Filter.Where(x => x.ImportStatus == request.ImportStatus));
            }
            if (!string.IsNullOrWhiteSpace(request.BCOrderNo))
            {
                filter = BCImportHistoryRepository.Filter.And(filter, BCImportHistoryRepository.Filter.Where(x => x.BCOrderNo.Contains(request.BCOrderNo)));
            }

            if (request.StartTime.HasValue)
            {
                filter = BCImportHistoryRepository.Filter.And(filter, BCImportHistoryRepository.Filter.Where(x => x.CreateTime >= request.StartTime.Value));
            }
            if (request.EndTime.HasValue)
            {
                filter = BCImportHistoryRepository.Filter.And(filter, BCImportHistoryRepository.Filter.Where(x => x.CreateTime <= request.EndTime.Value));
            }
            var sort = BCImportHistoryRepository.Sort.Descending(x => x.CreateTime);
            result.Count = (int)bcImportHistoryRep.Count(filter);
            var list = bcImportHistoryRep.GetList(filter: filter, sort: sort, skip: (request.PageIndex - 1) * request.PageSize, limit: request.PageSize);
            result.Data = ModelConverter.ConvertObject<List<BatchCustomImportHistory>, List<GetImportHistoryDto>>(list);
            return result;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="client_Base_Url"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> Export(GetBCImportDetailRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, string client_Base_Url, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.BatchOrderImport;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/batchOrder/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            int totalCount = GetPageList(request).Count;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await downLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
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

                var searchResult = this.GetPageList(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data, request.MallID, tempFilePath, fileName, client_Base_Url);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await downLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion
            return result;
        }

        /// <summary>
        /// 生成excel
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<GetBCImportDetailDto> data, long mallId, string tempFilePath, string fileName, string client_Base_Url)
        {
            var excelUtils = new ExcelUtils<BatchOrderImportExcelModel>();
            excelUtils.SetHeaderForAuto();
            var rowIndex = 1;
            foreach (var item in data)
            {
                var tr = new BatchOrderImportExcelModel();
                tr.BatchNo = item.BatchNo;
                tr.CreateBatchNo = item.CreateBatchNo;
                tr.Creator = item.Creator;
                tr.ImportStatusDesc = item.ImportStatusDesc;
                tr.Quantity = item.Quantity;
                tr.Receiver = item.Receiver;
                tr.ReceiverPhone = item.ReceiverPhone;
                tr.WineBody = item.WineBody;
                tr.Relish = item.Relish;
                tr.WineLabel = item.WineLabel;
                tr.WineLabelBack = item.WineLabelBack;
                tr.WishTitle = item.WishTitle;
                tr.WishContent = item.WishContent;
                tr.CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                tr.ReceiveAddress = $"{item.Province}{item.City}{item.District}{item.ReceiveAddress}";
                tr.LinkUrl = $"{client_Base_Url}a/view/shopping/winebottlemp?mallId={mallId}&id={item.UniqueCode}";//todo
                excelUtils.SetRowForAuto(rowIndex, tr);
                rowIndex++;
            }
            var row = excelUtils.worksheet.CreateRow(rowIndex);
            row.CreateCell(0).SetCellValue("合计");
            row.CreateCell(1).SetCellValue(data.Sum(t => t.Quantity) + "瓶");
            excelUtils.WriteToFile(tempFilePath, fileName);
        }



        #region 刷数据
        /// <summary>
        /// 更新导入数据的状态
        /// </summary>
        /// <param name="ids"></param>
        public void UpdateImportDetailStatus(List<long> ids)
        {
            bcImportDetailRep.UpdateMany(x => ids.Contains(x.ID) && x.ImportStatus == BCImportStatus.Generating, x => x.Set(t => t.ImportStatus, BCImportStatus.UnGenerate));
        }

        public void UpdateImportDetail(long id, string content, string contentUrl)
        {
            bcImportDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.WishContent, content).Set(t => t.WishContentImg, contentUrl));
        }
        #endregion
    }
}
