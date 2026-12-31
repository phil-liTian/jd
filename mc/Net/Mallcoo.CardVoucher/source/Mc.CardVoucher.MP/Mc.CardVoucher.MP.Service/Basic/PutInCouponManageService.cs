using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.OpenAPI;
using Mc.CardVoucher.ContractModel.DTO.Lapp;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon;
using MongoDB.Driver;
using Mc.CardVoucher.MP.Repository.Basic;
using Newtonsoft.Json;
using MongoDB.Bson;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 投放券管理服务
    /// </summary>
    public class PutInCouponManageService
    {
        #region 初始化

        /// <summary>
        /// 投放券管理仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();
            }
        }

        ///// <summary>
        ///// 卡券模板信息仓储
        ///// </summary>
        //private CardVoucherRuleRepositoryAsync cvrRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        //    }
        //}

        ///// <summary>
        ///// 卡券信息仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync cviRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();
        //    }
        //}

        ///// <summary>
        ///// 卡券系统配置仓储
        ///// </summary>
        //private CouponConfigRepositoryAsync ccRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<CouponConfigRepositoryAsync>();
        //    }
        //}

        ///// <summary>
        ///// 商场信息-异步仓储
        ///// </summary>
        //private MallRepositoryAsync mallRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<MallRepositoryAsync>();
        //    }
        //}

        ///// <summary>
        ///// 每日领券记录-异步仓储
        ///// </summary>
        //private EDGetCouponRecordRepositoryAsync edgcrRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<EDGetCouponRecordRepositoryAsync>();
        //    }
        //}


        /// <summary>
        /// 投放渠道仓储
        /// </summary>
        private PutInChannelRepositoryAsync putinRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();
            }
        }

        /// <summary>
        /// 任务服务
        /// </summary>
        private static UserExportTaskService uetService = new UserExportTaskService();

        #endregion

        //#region 新增

        ///// <summary>
        ///// 新增
        ///// </summary>
        ///// <param name="picm">投放券管理实体</param>
        ///// <returns></returns>
        //public async Task<Dictionary<string, Response<long>>> Add(PutInCouponManage picm)
        //{
        //    Dictionary<string, Response<long>> dic = new Dictionary<string, Response<long>>();
        //    Response<long> response = new Response<long>();

        //    if (picm.CardVoucherRuleID < 1 || picm.MallID < 1 || picm.PutInChannelID < 1 || picm.StoreCount < 0 || picm.StoreOverGount < 0 || string.IsNullOrEmpty(picm.ThirdPartyID) || picm.UpdateID < 1)
        //    {
        //        response.Code = Code.ParameterError;
        //        response.Message = response.Code.Description();
        //        dic.Add(picm.ThirdPartyID + picm.ThirdPartyItemID, response);
        //        return dic;
        //    }

        //    try
        //    {
        //        response.Data = await picmRepAsync.Add(picm);
        //    }
        //    catch (Exception ex)
        //    {
        //        var data = await picmRepAsync.GetPICMID(picm.MallID, picm.Type, picm.PutInChannelID, picm.ThirdPartyID, picm.ThirdPartyItemID);
        //        if (data != null)
        //        {
        //            response.Code = Code.PutInError;
        //            response.Message = response.Code.Description();
        //            response.Data = data.ID;
        //        }
        //        else
        //        {
        //            response.Code = Code.Failure;
        //            response.Message = ex.ToString();
        //        }
        //        dic.Add(picm.ThirdPartyID + picm.ThirdPartyItemID, response);
        //        return dic;
        //    }
        //    response.Code = Code.Success;
        //    response.Message = response.Code.Description();
        //    dic.Add(picm.ThirdPartyID + picm.ThirdPartyItemID, response);
        //    return dic;
        //}

        //#endregion

        //#region 操作投放库存

        ///// <summary>
        ///// 操作投放库存
        ///// </summary>
        ///// <param name="picmID">投放券ID</param>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="storeCount">库存</param>
        ///// <param name="userID">操作人ID</param>
        ///// <param name="userName">操作人名称</param>
        ///// <param name="eachPersonMaxGet">每人最多领取多少</param>
        ///// <param name="everyDayMaxGet">每日至多领取多少</param>
        ///// <param name="isEPMaxGetInfinite">是否开启每人无限领取</param>
        ///// <param name="isEDMaxGetInfinite">是否开启每日无限领取</param>
        ///// <returns></returns>
        //public async Task<Dictionary<long, Response>> OperatingStoreCount(long picmID, long mallID, int storeCount, long userID, string userName, int eachPersonMaxGet, int everyDayMaxGet, bool isEPMaxGetInfinite, bool isEDMaxGetInfinite)
        //{
        //    Dictionary<long, Response> dic = new Dictionary<long, Response>();
        //    Response response = new Response();
        //    if (picmID < 1 || mallID < 1 || userID < 1 || string.IsNullOrEmpty(userName) || eachPersonMaxGet < 0 || everyDayMaxGet < 0)
        //    {
        //        response.Code = Code.ParameterError;
        //        response.Message = response.Code.Description();
        //        dic.Add(picmID, response);
        //        return dic;
        //    }

        //    try
        //    {
        //        var data = await picmRepAsync.OperatingStoreCount(picmID, mallID, storeCount, userID, userName, eachPersonMaxGet, everyDayMaxGet, isEPMaxGetInfinite, isEDMaxGetInfinite);
        //        response.Code = data == null ? Code.Failure : Code.Success;
        //        response.Message = response.Code.Description();
        //        dic.Add(picmID, response);
        //        return dic;
        //    }
        //    catch (Exception)
        //    {
        //        response.Code = Code.Failure;
        //        response.Message = response.Code.Description();
        //        dic.Add(picmID, response);
        //        return dic;
        //    }
        //}

        //#endregion

        //#region 修改投放配置

        ///// <summary>
        ///// 修改投放配置
        ///// </summary>
        ///// <param name="picmID">投放券ID</param>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="userID">操作人ID[后台用户]</param>
        ///// <param name="userName">操作人名称[后台用户]</param>
        ///// <param name="eachPersonMaxGet">每人至多领取多少</param>
        ///// <param name="everyDayMaxGet">每日至多领取多少</param>
        ///// <param name="eachPersonEveryDayMaxGet">每人每日至多领取多少</param>
        ///// <param name="isEPMaxGetInfinite">是否开启每人无限领取</param>
        ///// <param name="isEDMaxGetInfinite">是否开启每日无限领取</param>
        ///// <param name="isEPEDMaxGetInfinite">是否开启每人每日无限领取</param>
        ///// <returns></returns>
        //public async Task<Dictionary<long, Response>> UpdatePutInConfig(long picmID, long mallID, long userID, string userName, int eachPersonMaxGet, int everyDayMaxGet, int eachPersonEveryDayMaxGet, bool isEPMaxGetInfinite, bool isEDMaxGetInfinite, bool? isEPEDMaxGetInfinite)
        //{
        //    Dictionary<long, Response> dic = new Dictionary<long, Response>();
        //    Response response = new Response();
        //    if (picmID < 1 || mallID < 1 || userID < 1 || string.IsNullOrEmpty(userName) || eachPersonMaxGet < 0 || everyDayMaxGet < 0 || eachPersonEveryDayMaxGet < 0)
        //    {
        //        response.Code = Code.ParameterError;
        //        response.Message = response.Code.Description();
        //        dic.Add(picmID, response);
        //        return dic;
        //    }

        //    try
        //    {
        //        var data = await picmRepAsync.UpdatePutInConfig(picmID, mallID, userID, userName, eachPersonMaxGet, everyDayMaxGet, eachPersonEveryDayMaxGet, isEPMaxGetInfinite, isEDMaxGetInfinite, isEPEDMaxGetInfinite);
        //        response.Code = data == null ? Code.Failure : Code.Success;
        //        response.Message = response.Code.Description();
        //        dic.Add(picmID, response);
        //        return dic;
        //    }
        //    catch (Exception)
        //    {
        //        response.Code = Code.Failure;
        //        response.Message = response.Code.Description();
        //        dic.Add(picmID, response);
        //        return dic;
        //    }
        //}

        //#endregion

        //#region 通过券投放券模板ID集合获取券投放详情集合

        ///// <summary>
        ///// 通过券投放券模板ID集合获取券投放详情集合
        ///// </summary>
        ///// <param name="idList">投放券模板ID集合</param>
        ///// <returns></returns>
        //public Task<List<PutInCouponManage>> GetList(List<long> idList)
        //{
        //    if (idList == null || idList.Count == 0)
        //    {
        //        return null;
        //    }
        //    return picmRepAsync.GetList(idList);
        //}

        //#endregion

        #region 卡券投放情况分页查询

        /// <summary>
        /// 卡券投放情况分页查询
        /// </summary>
        /// <returns></returns>
        public async Task<Result<List<PutInCouponManageModel>>> GetPageList(PutInCouponManageParam param)
        {
            //越权
            if (param.MallID <= 0 && param.GroupID <= 0)
            {
                return new Result<List<PutInCouponManageModel>>() { Code = Code.ParameterError, Message = "请传入商场或者集团ID" };
            }

            #region 按规则取出卡券投放数据
            var piCMList = await picmRepAsync.GetPage(param);
            #endregion

            #region 按条件取出卡券模板信息
            var getRuleListRequest = new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsParam()
            {
                RuleIDs = piCMList.Select(x => x.CouponCenterRuleID).Distinct()
            };
            var getRuleListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleListByIDsAsync(getRuleListRequest);
            if (piCMList.Count == 0 || getRuleListResponse.Data == null || getRuleListResponse.Data.Count == 0)
            {
                return new Result<List<PutInCouponManageModel>>();
            }
            #endregion


            #region 关联数据源，计算查询结果
            var putInList = await GetPutInList(getRuleListResponse.Data, piCMList);
            #endregion

            #region 组装返回模型
            foreach (var putIn in putInList)
            {
                #region 集团层投放的集团券，跟商场没关系
                if (param.MPLevelType == MPLevelType.Group && putIn.PutInLevelType == PutInLevelType.Group)
                {
                    putIn.RuleNo = "";
                }
                #endregion
            }

            return new Result<List<PutInCouponManageModel>>()
            {
                Code = Enum.Code.Success,
                Message = Enum.Code.Success.Description(),
                Count = await GetPageTotalCount(param),
                Data = putInList.ToList()
            };

            #endregion
        }

        /// <summary>
        /// 获取分页下的总数量
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<long> GetPageTotalCount(PutInCouponManageParam param)
        {
            return await picmRepAsync.GetTotalCount(param);
        }

        #region 组装投放相关信息集合
        /// <summary>
        /// 组装投放相关信息集合
        /// </summary>
        /// <param name="ruleList">券模板信息集合</param>
        /// <param name="piCMList">投放数据集合</param>
        /// <returns></returns>
        private async Task<IEnumerable<PutInCouponManageModel>> GetPutInList(List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsModel> ruleList
            , List<PutInCouponManage> piCMList)
        {
            var projectionPutInChannel = PutInChannelRepositoryAsync.Projection.Include(nameof(PutInChannel.ID)).Include(nameof(PutInChannel.Name));
            var putinChannelList = await putinRepAsync.GetListAsync(filter: null, projection: projectionPutInChannel);
            var putInList = from c in ruleList
                            join p in piCMList on c.RuleID equals p.CouponCenterRuleID
                            select new PutInCouponManageModel
                            {
                                ID = p.ID,
                                MallID = p.MallID,
                                MallName = p.MallName,
                                GroupID = p.GroupID,
                                ShopID = p.ShopID,
                                RuleNo = c.RuleNo,
                                GroupRuleNo = c.GroupRuleNo,
                                ShopRuleNo = c.ShopRuleNo,
                                CardVoucherTypeName = c.Type.Description(),
                                RuleName = c.Name,
                                UseSpanDsc = c.ValidityDateDesc,
                                PutInChannelID = p.PutInChannelID,
                                PutInChannelName = (putinChannelList.FirstOrDefault(l => l.ID == p.PutInChannelID) ?? new PutInChannel()).Name,
                                ThirdPartyID = p.ThirdPartyID,
                                ThirdPartyName = p.ThirdPartyName,
                                StoreCount = c.StoreCount,
                                StoreOverCount = c.StoreOverCount,
                                ChannelStoreCount = p.StoreCount,
                                ChannelStoreOverCount = p.StoreOverGount,
                                UserModifiedDesc = CouponBusiness.GetUserModifiedDsc(p.CreateName, p.UpdateName, p.UpdateTime),
                                IsUseSpanEnd = c.IndateType == CouponCenter.Enum.IndateType.Fixed && c.FixedDateEnd < DateTime.Now,

                                LevelType = p.LevelType,
                                LevelTypeDesc = p.LevelType.Description(),
                                PutInLevelType = p.PutInLevelType,
                                PutInLevelTypeDesc = p.PutInLevelType.Description(),

                                PlatformType = p.PlatformType,
                                PlatformTypeDesc = ((Mc.CouponCenter.Enum.PlatformType)p.PlatformType).Description()
                            };

            return putInList;
        }
        #endregion
        #endregion

        /// <summary>
        /// 库存投放渠道数据导出
        /// </summary>
        /// <returns></returns>
        public async Task<Result> CardVoucherPutInChannelExport(PutInCouponManageParam putinCM
            , int search_minute, long currentUserID)
        {
            if (currentUserID <= 0)
            {
                return new Result() { Code = Code.ParameterError, Message = "查询条件错误" };
            }

            //越权
            if (putinCM.MallID <= 0 && putinCM.GroupID <= 0)
            {
                return new Result() { Code = Code.ParameterError, Message = "请传入商场或者集团ID" };
            }

            #region 查询条件是否在限定时间内再次查询
            bool flag = await uetService.GetByTimeSlot(currentUserID, putinCM.ToJson(), search_minute, Enum.ExportTaskType.PutInChannelList);
            if (flag)
            {
                return new Result() { Code = Code.Success, Message = search_minute + "分钟内已下载过" };
            }

            UserExportTask entity = new UserExportTask();
            entity.QueryString = JsonConvert.SerializeObject(putinCM);
            entity.MallID = putinCM.MallID;
            entity.GroupID = putinCM.GroupID;
            entity.UID = currentUserID;
            entity.ExportTaskType = ExportTaskType.PutInChannelList;
            entity.Status = ExportTaskStatus.Queue;
            //插入数据
            await uetService.TaskInsert(entity);
            return new Result() { Code = Code.Success, Message = "请等待一段时间后去下载页面下载" };
            #endregion
        }
    }
}
