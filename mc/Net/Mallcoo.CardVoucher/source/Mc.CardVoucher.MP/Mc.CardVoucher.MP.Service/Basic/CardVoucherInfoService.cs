using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.CMS;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Basic;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.CardVoucher.MP.Service.Info;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Mall.Entity;
using Mc.OPService.ContractModel.WxCard;
using Mc.UniqueCode.Client;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OPCodeEnum = Mc.OPService.Code.CodeEnum;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 卡券信息服务
    /// </summary>
    public class CardVoucherInfoService
    {
        #region 初始化

        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        }
        /// <summary>
        /// 卡券信息-异步仓储-ES
        /// </summary>
        private CardVoucherInfoRepositoryAsync_ES cviRepAsync_ES
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync_ES>(); }
        }

        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        ///// <summary>
        ///// 核销统计服务
        ///// </summary>
        //private static VerifyStatisticsService vsService = new VerifyStatisticsService();

        ///// <summary>
        ///// 投放券管理服务
        ///// </summary>
        //private static PutInCouponManageService picmService = new PutInCouponManageService();

        ///// <summary>
        ///// 第三方VCode管理
        ///// </summary>
        //private static ThirdPartyVCodeService tpvcService = new ThirdPartyVCodeService();

        ///// <summary>
        ///// 卡券系统配置服务
        ///// </summary>
        //private static CouponConfigService ccService = new CouponConfigService();

        ///// <summary>
        ///// 投放渠道服务
        ///// </summary>
        //private static PutInChannelService picService = new PutInChannelService();

        ///// <summary>
        ///// 用户领取券记录-异步仓储
        ///// </summary>
        //private UserGetCouponRecordRepositoryAsync ugcrRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<UserGetCouponRecordRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 每日领券记录-异步仓储
        ///// </summary>
        //private EDGetCouponRecordRepositoryAsync edgcrRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<EDGetCouponRecordRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 商户配置表-异步仓储
        ///// </summary>
        //private ShopConfigRepositoryAsync scrRedAsync
        //{
        //    get { return RepositoryContainer.Resolve<ShopConfigRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 商场配置表-异步仓储
        ///// </summary>
        //private MallConfigRepositoryReaderAsync mcrRedAsync
        //{
        //    get { return RepositoryContainer.Resolve<MallConfigRepositoryReaderAsync>(); }
        //}

        ///// <summary>
        ///// 商户表-异步仓储
        ///// </summary>
        //private ShopRepositoryReaderAsync srRedAsync
        //{
        //    get { return RepositoryContainer.Resolve<ShopRepositoryReaderAsync>(); }
        //}

        ///// <summary>
        ///// 券追踪-异步仓储
        ///// </summary>
        //private CouponTrackRepositoryAsync ctRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CouponTrackRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 投放券管理仓储
        ///// </summary>
        //private PutInCouponManageRepositoryAsync picmRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();
        //    }
        //}

        ///// <summary>
        /////投放渠道-异步仓储
        ///// </summary>
        //private PutInChannelRepositoryAsync bsRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<PutInChannelRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 卡券系统配置服务-异步仓储
        ///// </summary>
        //private CouponConfigRepositoryAsync ccRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CouponConfigRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 日志记录-异步仓储
        ///// </summary>
        //private OperatingLogRepositoryAsync olRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 券过期后通知相关业务系统任务 - 异步仓储
        ///// </summary>
        //private CouponExpiredNoticeTaskRepositoryAsync centRepAsync = RepositoryContainer.Resolve<CouponExpiredNoticeTaskRepositoryAsync>();

        ///// <summary>
        ///// 券操作记录表-异步仓储
        ///// </summary>
        //private CouponOperatingRepositoryAsync coRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CouponOperatingRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 递归次数
        ///// </summary>
        //private static int CycleIndex = 5;

        #endregion

        #region 通过IDList查询

        /// <summary>
        /// 通过IDList查询
        /// </summary>
        /// <param name="idList">ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetCVInfoList(List<long> idList)
        {
            return await cviRepAsync.GetByIDList(idList);
        }

        #endregion

        #region 券列表(后台)

        /// <summary>
        /// 分页查询(后台)
        /// </summary>
        /// <param name="param">券明细列表查询条件DTO</param>
        /// <returns></returns>
        public async Task<Result<List<CardVoucherInfo>>> GetPageList(VoucherDetailsListView param)
        {
            //Tuple<List<CardVoucherInfo>, long> data = await cviRepAsync_ES.GetPageList(param);
            Tuple<List<CardVoucherInfo>, long> data = await CouponDbSwitchService.GetInstance.GetPageList(param);

            //注：从Mongodb中读数据已经没有意义了，因为数据量太大，完全读不出来

            ////从web.config中读取配置，在 es 和 mongodb 中自如切换
            //bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["OpenEs"]);
            //if (openEs)
            //{
            //    data = await cviRepAsync_ES.GetPageList(param);
            //}
            //else
            //{
            //    data = await cviRepAsync.GetPageList(param);
            //}

            return new Result<List<CardVoucherInfo>>() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description(), Count = data.Item2, Data = data.Item1 };
        }

        /// <summary>
        /// 分页查询(后台)【无页码分页】
        /// </summary>
        /// <param name="param">券明细列表查询条件DTO</param>
        /// <returns></returns>
        public async Task<Result<List<CardVoucherInfo>>> GetPageWithOutPageNumber(VoucherDetailsListViewNoNumber param)
        {
            //越权
            if (param.MallID <= 0 && param.GroupID <= 0)
            {
                return new Result<List<CardVoucherInfo>>() { Code = Code.ParameterError, Message = "请传入商场ID或者集团ID" };
            }

            //Tuple<List<CardVoucherInfo>, long> data = await cviRepAsync_ES.GetPageWithOutPageNumber(param);
            Tuple<List<CardVoucherInfo>, long> data = await CouponDbSwitchService.GetInstance.GetPageWithOutPageNumber(param);

            //注：从Mongodb中读数据已经没有意义了，因为数据量太大，完全读不出来

            ////从web.config中读取配置，在 es 和 mongodb 中自如切换
            //bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["OpenEs"]);
            //if (openEs)
            //{
            //    data = await cviRepAsync_ES.GetPageList(param);
            //}
            //else
            //{
            //    data = await cviRepAsync.GetPageList(param);
            //}

            return new Result<List<CardVoucherInfo>>() { Code = Enum.Code.Success, Message = Enum.Code.Success.Description(), Count = data.Item2, Data = data.Item1 };
        }

        #endregion

        #region 券明细列表查询条件处理
        /// <summary>
        /// 获取券明细列表的es查询条件并转换成json字符串
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<string> GetSelectWhereJson(VoucherDetailsListViewBase param)
        {
            //return cviRepAsync_ES.GetSelectWhereJson(param);
            return await CouponDbSwitchService.GetInstance.GetSelectWhereJson(param);
        }
        #endregion

        #region 初始投放返回数据Key获取相关

        ///// <summary>
        ///// 生成初始投放返回数据的Key
        ///// </summary>
        ///// <param name="picList"></param>
        ///// <returns></returns>
        //public Dictionary<string, string> CreateInitPutInKey(List<PutInCoupon> picList)
        //{
        //    var dic = new Dictionary<string, string>();
        //    foreach (var item in picList)
        //    {
        //        var key = item.ThirdPartyID.ToString() + (item.ThirdPartyItemID != null ? item.ThirdPartyItemID.ToString() : null);
        //        if (item.ThirdPartyID is long && item.ThirdPartyItemID is long)
        //        {
        //            var value = ((long)item.ThirdPartyID + (item.ThirdPartyItemID != null ? (long)item.ThirdPartyItemID : 0)).ToString();
        //            dic.Add(key, value);
        //        }
        //        else
        //        {
        //            dic.Add(key, key);
        //        }
        //    }
        //    return dic;
        //}

        ///// <summary>
        ///// 获取初始投放返回数据的Key
        ///// </summary>
        ///// <param name="dic"></param>
        ///// <param name="picm"></param>
        ///// <returns></returns>
        //public string GetInitPutInKey(Dictionary<string, string> dic, PutInCouponManage picm)
        //{
        //    return dic[picm.ThirdPartyID + picm.ThirdPartyItemID];
        //}

        #endregion

        #region 初始化投放【接口】

        ///// <summary>
        ///// 初始化投放【接口】
        ///// </summary>
        ///// <param name="picList"></param>
        ///// <returns></returns>
        //public async Task<Response<Dictionary<string, Response<long>>>> InitPutIn(List<PutInCoupon> picList)
        //{
        //    if (picList.Count == 0)
        //    {
        //        return new Response<Dictionary<string, Response<long>>>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
        //    }

        //    var Keys = CreateInitPutInKey(picList);

        //    //把DTO对象转换为内部实体
        //    var dataList = Mc.Util.ModelConverter.ConvertObject<List<PutInCoupon>, List<PutInCouponManage>>(picList);
        //    Dictionary<string, Response<long>> dic = new Dictionary<string, Response<long>>();
        //    //循环初始化投放
        //    foreach (var item in dataList)
        //    {
        //        if (item.CardVoucherRuleID < 1 || item.MallID < 1 || item.UpdateID < 1 || item.StoreCount < 1)
        //        {
        //            //操作失败
        //            dic.Add(GetInitPutInKey(Keys, item), new Response<long>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() });
        //            continue;
        //        }

        //        //对模板数据中的可用库存进行操作，并判断是否操作成功
        //        if (await cvrService.OperatingStoreOverGount(item.CardVoucherRuleID, -Math.Abs(item.StoreCount), item.MallID, item.UpdateID, item.UpdateName) == null)
        //        {
        //            //操作失败
        //            dic.Add(GetInitPutInKey(Keys, item), new Response<long>() { Code = Code.StockNotEnough, Message = Code.StockNotEnough.Description() });
        //            continue;
        //        }
        //        item.CreateID = item.CreateID;
        //        item.CreateName = item.CreateName;
        //        item.CreateTime = DateTime.Now;
        //        item.State = State.Normal;
        //        item.UpdateTime = DateTime.Now;
        //        item.StoreOverGount = item.StoreCount;
        //        //开始投放
        //        var data = await picmService.Add(item);
        //        var key = item.ThirdPartyID + item.ThirdPartyItemID;
        //        //判断是否投放成功
        //        if (data[key].Code == Code.Success)
        //        {
        //            //投放成功
        //            dic.Add(GetInitPutInKey(Keys, item), new Response<long>()
        //            {
        //                Code = data[key].Code,
        //                Message = data[key].Message,
        //                Data = data[key].Data
        //            });

        //            //更新商户是否存在优惠及团购
        //            switch (item.PutInChannelID)
        //            {
        //                case 2:
        //                    await cmsService.UpdateShopHasActivity(item.MallID, item.CardVoucherRuleID, true, Convert.ToInt64(item.ThirdPartyID), data[key].Data);
        //                    break;
        //                case 3:
        //                    await cmsService.UpdateShopHasPromotion(item.MallID, item.CardVoucherRuleID, true, Convert.ToInt64(item.ThirdPartyID), data[key].Data);
        //                    break;
        //                case 4:
        //                    await cmsService.UpdateShopHasGroupon(item.MallID, item.CardVoucherRuleID, true, Convert.ToInt64(item.ThirdPartyID), data[key].Data);
        //                    break;
        //            }
        //            continue;
        //        }
        //        else if (data[key].Code == Code.Failure || data[key].Code == Code.PutInError)
        //        {
        //            //插入失败
        //            dic.Add(GetInitPutInKey(Keys, item), new Response<long>() { Code = Code.Failure, Message = data[key].Message + " || 特殊处理错误" });
        //            continue;
        //        }

        //        //库存取反
        //        item.StoreCount = item.StoreCount > 0 ? -item.StoreCount : Math.Abs(item.StoreCount);
        //        //开始恢复模板可用库存并判断是否恢复成功
        //        if (await UpdateCVRStoreOverGount(item.CardVoucherRuleID, item.StoreCount, item.MallID, item.UpdateID, item.UpdateName, CycleIndex, item.IsEPMaxGetInfinite, item.IsEDMaxGetInfinite))
        //        {
        //            //恢复成功
        //            dic.Add(GetInitPutInKey(Keys, item), new Response<long>() { Code = Code.Failure, Message = Code.Failure.Description() });
        //            continue;
        //        }

        //        //恢复失败
        //        dic.Add(GetInitPutInKey(Keys, item), new Response<long>() { Code = Code.RestoreFailed, Message = Code.RestoreFailed.Description() });
        //    }

        //    return new Response<Dictionary<string, Response<long>>>() { Code = Code.Success, Data = dic };
        //}

        ///// <summary>
        ///// 初始化投放【对接最新Coupon.API】
        ///// </summary>
        ///// <returns></returns>
        //public async Task<APIResponse<PutInCouponBatchModel>> InitPutInNew(long mallID, long userID, string userName, List<PutInCoupon> picList)
        //{
        //    var result = new APIResponse<PutInCouponBatchModel>();

        //    #region 参数验证

        //    if (picList.Count <= 0 || mallID <= 0)
        //    {
        //        result.Code = APIClientCode.ParamError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }
        //    #endregion 

        //    var opeParamList = new List<PutInCouponEntity>();

        //    foreach (var putInCoupon in picList)
        //    {
        //        PutInCouponEntity opeParam = new PutInCouponEntity();

        //        opeParam.CardVoucherRuleID = putInCoupon.CardVoucherRuleID;
        //        opeParam.EPMaxGet = putInCoupon.EPMaxGet;
        //        opeParam.EDMaxGet = putInCoupon.EPMaxGet;
        //        opeParam.ID = putInCoupon.ID;
        //        opeParam.IsEDMaxGetInfinite = putInCoupon.IsEDMaxGetInfinite;
        //        opeParam.IsEPMaxGetInfinite = putInCoupon.IsEPMaxGetInfinite;
        //        opeParam.PutInChannelID = putInCoupon.PutInChannelID;
        //        opeParam.StoreCount = (int)putInCoupon.StoreCount;
        //        opeParam.ThirdPartyID = putInCoupon.ThirdPartyID;
        //        opeParam.ThirdPartyName = putInCoupon.ThirdPartyName;
        //        opeParam.ThirdPartyItemID = putInCoupon.ThirdPartyItemID;
        //        opeParamList.Add(opeParam);
        //    }

        //    PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
        //    {
        //        MallID = mallID,
        //        UserID = userID,
        //        UserName = userName,
        //        AddPutInCoupon = opeParamList
        //    };

        //    ///调用批量投发接口
        //    return await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);

        //}

        #region 递归修改券模板库存

        ///// <summary>
        ///// 递归修改券模板库存
        ///// </summary>
        ///// <param name="cvrID">卡券模板ID</param>
        ///// <param name="storeOverCount">库存(正数加，负数减)</param>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="userID">用户ID</param>
        ///// <param name="userName">用户姓名</param>
        ///// <param name="i">记数器</param>
        ///// <param name="isEPMaxGetInfinite">是否开启每人无限领取</param>
        ///// <param name="isEDMaxGetInfinite">是否开启每日无限领取</param>
        ///// <returns></returns>
        //private async Task<bool> UpdateCVRStoreOverGount(long cvrID, int storeOverCount, long mallID, long userID, string userName, int i, bool isEPMaxGetInfinite, bool isEDMaxGetInfinite)
        //{
        //    if (i == 0)
        //    {
        //        return false;
        //    }

        //    if (await cvrService.OperatingStoreOverGount(cvrID, storeOverCount, mallID, userID, userName) == null)
        //    {
        //        await UpdateCVRStoreOverGount(cvrID, storeOverCount, mallID, userID, userName, i--, isEPMaxGetInfinite, isEDMaxGetInfinite);
        //    }

        //    return true;
        //}

        #endregion

        #endregion

        #region 操作投放库存 [必填字段：券模板ID、投放ID、商场ID、库存（正是加、负数减）、操作人ID、操作人名称]【接口】

        ///// <summary>
        ///// 操作投放库存 [必填字段：券模板ID、投放ID、商场ID、库存（正是加、负数减）、操作人ID、操作人名称]【接口】
        ///// </summary>
        ///// <param name="picList">投放集合</param>
        ///// <returns></returns>
        //public async Task<Response<Dictionary<long, Response>>> OperatingPutInStoreCount(List<PutInCoupon> picList)
        //{
        //    if (picList.Count == 0)
        //    {
        //        return new Response<Dictionary<long, Response>>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
        //    }
        //    Dictionary<long, Response> dic = new Dictionary<long, Response>();
        //    //循环操作投放库存
        //    foreach (var item in picList)
        //    {
        //        if (item.StoreCount > 0)
        //        {
        //            //对模板数据中的可用库存进行操作，并判断是否操作成功
        //            if (await cvrService.OperatingStoreOverGount(item.CardVoucherRuleID, -item.StoreCount, item.MallID, item.UpdateID, item.UpdateName) == null)
        //            {
        //                //操作失败
        //                dic.Add(item.ID, new Response() { Code = Code.StockNotEnough, Message = Code.StockNotEnough.Description() });
        //                continue;
        //            }

        //            //操作投放库存
        //            var data = await picmService.OperatingStoreCount(Convert.ToInt64(item.ID), item.MallID, item.StoreCount, item.UpdateID, item.UpdateName, item.EPMaxGet, item.EDMaxGet, item.IsEPMaxGetInfinite, item.IsEDMaxGetInfinite);
        //            dic = dic.Concat(data).ToDictionary(k => k.Key, v => v.Value);
        //        }
        //        else if (item.StoreCount < 0)
        //        {
        //            //操作投放库存
        //            var data = await picmService.OperatingStoreCount(Convert.ToInt64(item.ID), item.MallID, -Math.Abs(item.StoreCount), item.UpdateID, item.UpdateName, item.EPMaxGet, item.EDMaxGet, item.IsEPMaxGetInfinite, item.IsEDMaxGetInfinite);

        //            if (data[Convert.ToInt64(item.ID)].Code == Code.Failure)
        //            {
        //                dic = dic.Concat(data).ToDictionary(k => k.Key, v => v.Value);
        //                continue;
        //            }

        //            //对模板数据中的可用库存进行操作，并判断是否操作成功
        //            await cvrService.OperatingStoreOverGount(item.CardVoucherRuleID, Math.Abs(item.StoreCount), item.MallID, item.UpdateID, item.UpdateName);

        //            dic = dic.Concat(data).ToDictionary(k => k.Key, v => v.Value);
        //        }
        //        else if (item.StoreCount == 0)
        //        {
        //            //操作投放库存
        //            var data = await picmService.UpdatePutInConfig(Convert.ToInt64(item.ID), item.MallID, item.UpdateID, item.UpdateName, item.EPMaxGet, item.EDMaxGet, item.EPEDMaxGet, item.IsEPMaxGetInfinite, item.IsEDMaxGetInfinite, item.IsEPEDMaxGetInfinite);

        //            if (data[Convert.ToInt64(item.ID)].Code == Code.Failure)
        //            {
        //                dic = dic.Concat(data).ToDictionary(k => k.Key, v => v.Value);
        //                continue;
        //            }

        //            dic = dic.Concat(data).ToDictionary(k => k.Key, v => v.Value);
        //        }
        //    }

        //    return new Response<Dictionary<long, Response>>() { Code = Code.Success, Data = dic, Message = Code.Success.Description() };
        //}

        #endregion


        #region Vcode null 更新服务

        /// <summary>
        /// Vcode Null Update【Vcode更新服务使用】
        /// </summary>
        /// <returns></returns>
        public async Task CouponVcodeUpdate()
        {
            await VcodeUpdate().ConfigureAwait(false);
        }

        /// <summary>
        /// Vcode update
        /// </summary>
        /// <returns></returns>
        private async Task VcodeUpdate()
        {
            var data = await cviRepAsync.GetVcodeIsNull().ConfigureAwait(false);
            if (data.Count == 0)
            {
                return;
            }
            //减少变更券表数据的次数
            string batchNo = System.Guid.NewGuid().ToString("N");
            //await cviRepAsync.BatchVcodeIsNull(data.Select(x => x.ID).ToList()).ConfigureAwait(false);
            foreach (var cvi in data)
            {
                try
                {
                    if (!Convert.ToBoolean(cvi.IsThirdVCode))
                    {
                        var ReturnData = UniqueCodeAPIClient.GetInstance.GetNum10ByID(UCodeType.CouponSys, cvi.ID);
                        var cvr = await cvrRepAsync.GetByCVRIDAndMallID(cvi.CardVoucherRuleID, cvi.MallID);
                        //判断是否请求成功
                        if (ReturnData != null)
                        {
                            if (ReturnData.Code == UniqueCode.Code.CodeEnum.Success)
                            {
                                cvi.PlatformVCode = cvi.VCode = CouponBusiness.SynthetizeVCode(cvi.Type, ReturnData.Data.Trim(), cvr.ShowType);
                                cvi.CenterVCode = CouponBusiness.GetCenterVCode(cvi.VCode);
                                await cviRepAsync.SetVCode(cvi.ID, cvi.VCode, cvi.CenterVCode, batchNo).ConfigureAwait(false);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ;
                }
            }
        }

        #endregion

        #region 根据VCode查询返回券ID
        /// <summary>
        /// 根据商场ID与VCode查询卡券ID
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> GetCVIIDByVCode(long mallId, string vcode)
        {
            return await cviRepAsync.GetCVIIDByVCode(mallId: mallId, vcode: vcode);
        }
        #endregion
    }
}