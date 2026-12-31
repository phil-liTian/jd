using Mc.ClientUser.Entity.Statistics;
using Mc.Mall.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.DTO.PointsCash;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.Request.PointsCash;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.PointsCash;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.PointsCash
{
    /// <summary>
    /// 积分抵现
    /// </summary>
    public class PointsCashBusiness
    {
        #region GetInstance
        private static Lazy<PointsCashBusiness> _instance = new Lazy<PointsCashBusiness>(() => new PointsCashBusiness());

        public static PointsCashBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private PointsCashActivityRepository pointsCashActivityRepo => RepositoryContainer.Resolve<PointsCashActivityRepository>();


        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();


        private PointsCashConfigRepository pointsCashConfigRep => RepositoryContainer.Resolve<PointsCashConfigRepository>();

        #endregion

        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<PointsCashGetListDto>> GetList(PointsCashGetListRequest request)
        {
            var result = new PageResult<List<PointsCashGetListDto>>();
            result.Data = new List<PointsCashGetListDto>();

            Tuple<long, List<PointsCashActivity>> pageData = pointsCashActivityRepo.GetList(request.MallID, request.Name, request.OnlineStatus, request.PageIndex, request.PageSize);
            result.Count = (int)pageData.Item1;
            if (result.Count == 0)
            {
                return result;
            }
            var shopIds = pageData.Item2.Where(x => x.JoinType == PointsCashJoinType.PartShop && x.ShopIDList != null).SelectMany(x => x.ShopIDList).Distinct().ToList();
            List<GetShopListByIDs> shopList = new List<GetShopListByIDs>();
            if (shopIds.Count > 0)
            {
                var res = Mc.Mall.Client.APIClient.GetInstance.GetShopListByIDs(new Mc.Mall.Service.ContractModel.GetShopListByIDsRequest { MallID = request.MallID, shopIds = shopIds });
                if (res.Code != 1)
                {
                    result.SetError("获取商户信息错误：" + res.Message);
                    return result;
                }
                shopList = res.Data.ShopList ?? new List<GetShopListByIDs>();
            }
            foreach (var item in pageData.Item2)
            {
                var dto = new PointsCashGetListDto();
                dto.ID = item.ID;
                dto.Name = item.Name;
                dto.IsOnline = item.IsOnline;
                dto.RemainBudget = item.RemainBudget;
                dto.TotalBudget = item.TotalBudget;
                dto.OpenBudget = item.OpenBudget;
                dto.StartTime = item.StartTime;
                dto.EndTime = item.EndTime;
                dto.JoinType = item.JoinType;
                if (dto.JoinType == PointsCashJoinType.PartShop && item.ShopIDList != null)
                {
                    dto.ShopList = shopList.Where(x => item.ShopIDList.Contains(x.ShopID)).Select(x => x.Name).ToList();
                }
                dto.RuleDesc = PromotionRuleDescHelper.PointsCashRuleDesc(item);
                result.Data.Add(dto);
            }
            return result;
        }


        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Result<PointsCashGetDto> GetInfo(long mallId, long id)
        {
            var entity = pointsCashActivityRepo.Get(x => x.MallID == mallId && x.ID == id && x.Status == Mc.Mall.Enum.Status.Normal);
            if (entity == null)
            {
                return Result<PointsCashGetDto>.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据");
            }
            return Result<PointsCashGetDto>.Success(ModelConverter.ConvertObject<PointsCashActivity, PointsCashGetDto>(entity));
        }


        /// <summary>
        /// 修改上下架状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="isOnline"></param>
        /// <returns></returns>
        public Result ChangeOnline(long mallId, long id, bool isOnline, string userName, long uid)
        {
            var entity = pointsCashActivityRepo.Get(x => x.MallID == mallId && x.ID == id && x.Status == Mc.Mall.Enum.Status.Normal);
            if (entity == null)
            {
                return Result<PointsCashGetDto>.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据");
            }
            if (isOnline)
            {
                var config = pointsCashConfigRep.Get(x => x.MallID == mallId && x.Status == Mc.Mall.Enum.Status.Normal);
                if (config == null)
                {
                    return Result<PointsCashGetDto>.Error(CodeEnum.ParamError, "请先配置积分兑换比例后再上线");
                }
                var result = CheckSameTime(entity.MallID, entity.ID, entity.StartTime, entity.EndTime, entity.JoinType, entity.ShopIDList);
                if (result.Code != CodeEnum.Success)
                {
                    return result;
                }
            }
            pointsCashActivityRepo.UpdateOne(x => x.ID == id, x => x.Set(t => t.IsOnline, isOnline)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, uid));
            return Result.Success();
        }

        /// <summary>
        /// 修改上下架状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="isOnline"></param>
        /// <returns></returns>
        public Result DelAct(long mallId, long id, string userName, long uid)
        {
            var entity = pointsCashActivityRepo.Get(x => x.MallID == mallId && x.ID == id && x.Status == Mc.Mall.Enum.Status.Normal);
            if (entity == null)
            {
                return Result<PointsCashGetDto>.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据或已删除");
            }

            pointsCashActivityRepo.UpdateOne(x => x.ID == id, x => x.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, uid));
            return Result.Success();
        }

        /// <summary>
        /// 活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userName"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result Save(PointsCashSaveRequest request, string userName, long uid)
        {
            Result result = CheckData(request);
            if (result.Code != CodeEnum.Success) { return result; }
            if (request.ID == 0)
            {
                var model = ModelConverter.ConvertObject<PointsCashSaveRequest, PointsCashActivity>(request);
                if (request.OpenBudget)
                {
                    model.TotalBudget = Convert.ToInt64(request.TotalBudget * 100);
                    model.RemainBudget = model.TotalBudget;
                }
                model.StartTime = request.StartTime;
                model.EndTime = request.EndTime;
                model.CreateTime = DateTime.Now;
                model.UpdateTime = DateTime.Now;
                model.UpdatorID = uid;
                model.CreatorID = uid;
                model.Creator = userName;
                model.Updator = userName;
                model.Status = Mc.Mall.Enum.Status.Normal;
                pointsCashActivityRepo.Insert(model);
                return Result.Success();
            }
            var entity = pointsCashActivityRepo.Get(x => x.MallID == request.MallID && x.ID == request.ID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (entity == null)
            {
                return Result<PointsCashGetDto>.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据或已删除");
            }
            if (entity.IsOnline)
            {
                return Result<PointsCashGetDto>.Error(CodeEnum.ParamError, "当前活动已上架，请下架后重试");
            }
            //var cardLevelConfig = ModelConverter.ConvertObject<List<PointsCashCardLevelDto>, List<PointsCashCardLevel>>(request.CardLevelConfig);
            pointsCashActivityRepo.UpdateOne(x => x.ID == request.ID, x => x.Set(t => t.Name, request.Name)
            .Set(t => t.ShopIDList, request.ShopIDList).Set(t => t.ActivityMax, request.ActivityMax).Set(t => t.ActivityLimit, request.ActivityLimit)
            .Set(t => t.StartTime, request.StartTime).Set(t => t.EndTime, request.EndTime).Set(t => t.BudgetDesc, request.BudgetDesc).Set(t => t.OpenBudget, request.OpenBudget)
            .Set(t => t.DailyLimit, request.DailyLimit)
            .Set(t => t.DiscountRate, request.DiscountRate).Set(t => t.FoldConfigList, request.FoldConfigList).Set(t => t.JoinType, request.JoinType)
            .Set(t => t.OrderThreshold, request.OrderThreshold)
            .Set(t => t.SingleDayMax, request.SingleDayMax).Set(t => t.SingleOrderMax, request.SingleOrderMax)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, uid));

            return Result.Success();
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(PointsCashSaveRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 20)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：请输入活动名称，并不超过20个字");
            }
            if (request.OpenBudget && request.TotalBudget <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：请输入预算金额");
            }
            if (request.OpenBudget && (string.IsNullOrWhiteSpace(request.BudgetDesc) || request.BudgetDesc.Length > 30))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：请输入预算说明，并不超过30个字");
            }
            if (request.StartTime == default(DateTime) || request.EndTime == default(DateTime))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：请选择活动时间");
            }

            if (request.StartTime >= request.EndTime)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：活动结束时间不小于活动开始时间");
            }
            if (request.EndTime <= DateTime.Now)
            {
                return Result.Error(CodeEnum.Error, "当前活动时间已失效，请检查");
            }
            //if (request.RateMoney <= 0 || request.RatePoints <= 0)
            //{
            //    return Result.Error(CodeEnum.ParamError, "参数错误：请输入积分兑换比例");
            //}
            if (request.DiscountRate.HasValue && request.DiscountRate.Value <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：优惠占比不能为0或负数");
            }
            if (request.DiscountRate.HasValue && (request.DiscountRate.Value > 100 || request.DiscountRate.Value <= 0))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：优惠占比不能超过100%");
            }
            else if (request.DiscountRate.HasValue && request.DiscountRate.Value != (int)(request.DiscountRate.Value))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：优惠占比不能为小数");
            }

            if (request.SingleOrderMax.HasValue && request.SingleOrderMax.Value <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：单笔最高抵现金额不能为0或负数");
            }
            else if (request.SingleOrderMax.HasValue && request.SingleOrderMax.Value * 100 != (int)(request.SingleOrderMax.Value * 100))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：单笔最高抵现金额仅保留两位小数");
            }

            if (request.SingleDayMax.HasValue && request.SingleDayMax <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：单日最高抵现金额不能为0或负数");
            }
            else if (request.SingleDayMax.HasValue && request.SingleDayMax.Value * 100 != (int)(request.SingleDayMax.Value * 100))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：单日最高抵现金额仅保留两位小数");
            }

            if (request.SingleOrderMax > 0 && request.SingleDayMax > 0 && request.SingleOrderMax > request.SingleDayMax)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：单日最高抵现必须大于单笔最高抵现");
            }

            if (request.ActivityMax.HasValue && request.ActivityMax <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：活动最高抵现金额不能为负数");
            }
            else if (request.ActivityMax.HasValue && request.ActivityMax.Value * 100 != (int)(request.ActivityMax.Value * 100))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：活动最高抵现金额仅保留两位小数");
            }

            if (request.SingleDayMax > 0 && request.ActivityMax > 0 && request.SingleDayMax > request.ActivityMax)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：活动最高抵现必须大于单日最高抵现");
            }

            if (request.SingleOrderMax > 0 && request.ActivityMax > 0 && request.SingleOrderMax > request.ActivityMax)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：活动最高抵现必须大于单笔最高抵现");
            }

            if (request.DailyLimit.HasValue && request.DailyLimit.Value <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：每日限次不能为0或负数");
            }

            if (request.ActivityLimit.HasValue && request.ActivityLimit.Value <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：活动限次不能为0或负数");
            }
            if (request.DailyLimit > 0 && request.ActivityLimit > 0 && request.DailyLimit > request.ActivityLimit)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：活动限次必须大于单日限次");
            }

            if (request.OrderThreshold.HasValue && request.OrderThreshold.Value <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：订单实付满额不能为0或负数");
            }
            else if (request.OrderThreshold.HasValue && request.OrderThreshold.Value * 100 != (int)(request.OrderThreshold.Value * 100))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：订单实付满额仅保留两位小数");
            }
            if (request.JoinType == PointsCashJoinType.PartShop && (request.ShopIDList == null || request.ShopIDList.Count == 0))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：请选择参与商户");
            }
            //if (request.CardLevelConfig != null && request.CardLevelConfig.Count > 0)
            //{
            //    if (request.CardLevelConfig.Exists(x => x.RateMoney < 0 || x.RatePoints < 0) || request.CardLevelConfig.Exists(x => (x.RateMoney <= 0 && x.RatePoints > 0) || (x.RateMoney > 0 && x.RatePoints <= 0)))
            //    {
            //        return Result.Error(CodeEnum.ParamError, "参数错误：请配置正确的会员积分兑换比例");
            //    }
            //    request.CardLevelConfig = request.CardLevelConfig.Where(x => x.RateMoney > 0 && x.RatePoints > 0).ToList();
            //}
            //else
            //{
            //    request.CardLevelConfig = new List<PointsCashCardLevelDto>();
            //}

            if (request.FoldConfigList == null)
            {
                request.FoldConfigList = new List<Enum.PromotionFlodType>();
            }

            return CheckSameTime(request.MallID, request.ID, request.StartTime, request.EndTime, request.JoinType, request.ShopIDList);
        }

        /// <summary>
        /// 相同时间段活动校验
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="joinType"></param>
        /// <param name="shopIdList"></param>
        /// <returns></returns>
        private Result CheckSameTime(long mallId, long id, DateTime startTime, DateTime endTime, PointsCashJoinType joinType, List<long> shopIdList)
        {
            var pointsCashActs = pointsCashActivityRepo.GetList(t => t.MallID == mallId && t.IsOnline && t.Status == Mc.Mall.Enum.Status.Normal
            && t.EndTime >= startTime && t.StartTime <= endTime && t.ID != id);
            if (joinType == PointsCashJoinType.AllShop && pointsCashActs.Count > 0)
            {
                return Result.Error(CodeEnum.ParamError, "当前活动全部商户参与，与现有上线活动存在冲突");
            }
            foreach (var item in pointsCashActs)
            {
                if (item.JoinType == PointsCashJoinType.AllShop)
                {
                    return Result.Error(CodeEnum.ParamError, $"当前活动与现有上线活动“{item.Name}”存在冲突");
                }
                if (item.ShopIDList.Exists(x => shopIdList.Contains(x)))
                {
                    return Result.Error(CodeEnum.ParamError, $"当前活动与现有上线活动“{item.Name}”存在冲突");
                }
            }
            return Result.Success();
        }

        /// <summary>
        /// 调整预算
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userName"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result AdjustBudget(PointsCashAdjustBudgetRequest request, string userName, long uid)
        {
            if (request.AdjustBudget == 0)
            {
                return Result.Error(CodeEnum.ParamError, "请输入调整预算");
            }
            if (request.AdjustType == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，调整类型不对");
            }
            var entity = pointsCashActivityRepo.Get(x => x.MallID == request.MallID && x.ID == request.ID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定数据");
            }
            var ajustBudget = Convert.ToInt64(request.AdjustType * request.AdjustBudget * 100);
            if (entity.RemainBudget < -ajustBudget)
            {
                return Result.Error(CodeEnum.ParamError, "预算减少不能高于剩余预算");
            }
            var updateEntity = pointsCashActivityRepo.FindOneAndUpdate(x => x.ID == entity.ID && x.RemainBudget >= -ajustBudget, x => x.Inc(t => t.RemainBudget, ajustBudget).Inc(t => t.TotalBudget, ajustBudget)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, uid));
            if (updateEntity == null)
            {
                return Result.Error(CodeEnum.Error, "预算调整失败，请刷新后重试");
            }
            return Result.Success();

        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <param name="export_MaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result> Export(PointsCashGetListRequest request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.PointsCashList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/moneyOff/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetList(request).Count;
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

                var searchResult = this.GetList(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data, tempFilePath, fileName);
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

        private void ToExcel(List<PointsCashGetListDto> data, string tempFilePath, string fileName)
        {

            var excelUtils = new ExcelUtils<PointsCashExcelModel>();
            excelUtils.SetHeader();
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                PointsCashExcelModel m = new PointsCashExcelModel();
                m.ActivityDate = item.StartTime.ToString("yyyy-MM-dd HH:mm:ss") + "~" + item.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                m.Name = item.Name;
                m.JoinShop = item.JoinType == PointsCashJoinType.AllShop ? "全部" : string.Join(",", item.ShopList ?? new List<string>());
                m.ActivityRule = item.RuleDesc;
                m.BudgetDesc = $"{item.RemainBudget / 100}/{item.TotalBudget / 100}";
                m.Status = item.IsOnline ? "已上线" : "已下线";
                excelUtils.SetRow(i + 1, m);
            }

            excelUtils.WriteToFile(tempFilePath, fileName);
        }




        /// <summary>
        /// 获取活动配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<PointsCashConfigGetDto> GetConfig(long mallId)
        {
            var entity = pointsCashConfigRep.Get(x => x.MallID == mallId && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (entity == null)
            {
                return Result<PointsCashConfigGetDto>.Success(new PointsCashConfigGetDto());
            }
            return Result<PointsCashConfigGetDto>.Success(ModelConverter.ConvertObject<PointsCashConfig, PointsCashConfigGetDto>(entity));
        }

        /// <summary>
        /// 爆粗活动配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userName"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result SaveConfig(PointsCashConfigSaveRequest request, string userName, long uid)
        {
            if (request.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            if (request.RatePoints <= 0 || request.RateMoney <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请填写默认的积分兑换比例");
            }
            if (request.CardRateList != null && request.CardRateList.Count > 0)
            {
                if (request.CardRateList.Exists(x => x.RateMoney < 0 || x.RatePoints < 0) || request.CardRateList.Exists(x => (x.RateMoney <= 0 && x.RatePoints > 0) || (x.RateMoney > 0 && x.RatePoints <= 0)))
                {
                    return Result.Error(CodeEnum.ParamError, "参数错误：请配置正确的会员积分兑换比例");
                }
                request.CardRateList = request.CardRateList.Where(x => x.RateMoney > 0 && x.RatePoints > 0).ToList();
            }
            else
            {
                request.CardRateList = new List<PointsCashCardLevelDto>();
            }
            var entity = pointsCashConfigRep.Get(x => x.MallID == request.MallID && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred) ?? new PointsCashConfig();
            var cardRateList = ModelConverter.ConvertObject<List<PointsCashCardLevelDto>, List<PointsCashCardLevel>>(request.CardRateList);
            if (entity.ID == 0)
            {
                entity.MallID = request.MallID;
                entity.RateMoney = request.RateMoney;
                entity.RatePoints = request.RatePoints;
                entity.CreateTime = DateTime.Now;
                entity.CreatorID = uid;
                entity.Creator = userName;
                entity.UpdateTime = DateTime.Now;
                entity.UpdatorID = uid;
                entity.Updator = userName;
                entity.CardRateList = cardRateList;
            }

            if (entity.ID == 0)
            {
                pointsCashConfigRep.Insert(entity);
            }
            else
            {
                pointsCashConfigRep.UpdateOne(x => x.ID == entity.ID, x => x.Set(t => t.RateMoney, request.RateMoney).Set(x=>x.RatePoints,request.RatePoints).Set(t => t.CardRateList, cardRateList)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, uid));
            }
            return Result.Success();
        }
    }
}
