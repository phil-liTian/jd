using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Coupon.API.Service.Rule;

namespace Mc.Coupon.API.Service.OpenAPI
{
    /// <summary>
    /// 开放平台
    /// </summary>
    public class OpenAPIService
    {
        //#region 仓储与Service
        ///// <summary>
        ///// 发券
        ///// </summary>
        //private SendCouponService scService = new SendCouponService();

        ///// <summary>
        ///// 券操作
        ///// </summary>
        //private OperatingCouponService opCouponSer = new OperatingCouponService();

        ///// <summary>
        ///// 券查询
        ///// </summary>
        //private QueryCouponService qcService = new QueryCouponService();

        ///// <summary>
        ///// 投放券管理-异步仓储
        ///// </summary>
        //private PutInCouponManageRepositoryAsync picRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 卡券模板管理-异步仓储
        ///// </summary>
        //private CardVoucherRuleRepositoryAsync cvrAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 卡券管理-异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync cviAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 第三方券管理-异步仓储
        ///// </summary>
        //private ThirdPartyVCodeRepositoryAsync tpvcRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>(); }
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

        ///// <summary>
        ///// 商场信息-异步仓储
        ///// </summary>
        //private MallRepositoryReaderAsync mallRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<MallRepositoryReaderAsync>();
        //    }
        //}

        ///// <summary>
        ///// 商户信息-异步仓储
        ///// </summary>
        //private ShopRepositoryReaderAsync shopRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
        //    }
        //}

        //#endregion

        //#region 获取券模板与对应投放库存信息接口【第三方平台专用】
        ///// <summary>
        ///// 获取券模板与对应投放库存信息接口【第三方平台专用】
        ///// </summary>
        ///// <param name="param">参数</param>
        ///// <returns></returns>
        //public async Task<APIResponse<List<GetPutInCouponRuleManageModel>>> GetPutInCouponRuleManage(GetPutInCouponRuleManageParam param)
        //{
        //    var result = new APIResponse<List<GetPutInCouponRuleManageModel>>();
        //    #region 参数判断

        //    #region 必填值判断
        //    if (param.PicmIDList == null || param.PicmIDList.Count == 0 || param.MallID < 1)
        //    {
        //        result.Code = ClientCode.APIClientCode.ParamError;
        //        result.Message = result.Code.Description() + ".";
        //        return result;
        //    }

        //    var mallParam = new ClientUser.Service.ContractModel.MallGetRequest();
        //    mallParam.ID = param.MallID;

        //    var mallResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallAsync(mallParam);
        //    if (mallResult.Code != 1)
        //    {
        //        result.Code = ClientCode.APIClientCode.ParamError;
        //        result.Message = mallResult.Message + ".";
        //        return result;
        //    }
        //    var mall = mallResult.Data;

        //    List<long> PICMIDList;

        //    try
        //    {
        //        PICMIDList = CouponBusiness.PICMIDDecrypt(param.PicmIDList);
        //    }
        //    catch (Exception)
        //    {
        //        result.Code = ClientCode.APIClientCode.ParamError;
        //        result.Message = result.Code.Description() + "..";
        //        return result;
        //    }
        //    #endregion

        //    #region 获取投放数据
        //    //获取投放数据
        //    var PutInList = await picRepAsync.GetListAsync(x => x.MallID == param.MallID && PICMIDList.Contains(x.ID));
        //    if (PutInList == null || PutInList.Count == 0)
        //    {
        //        result.Code = ClientCode.APIClientCode.ParamError;
        //        result.Message = result.Code.Description() + "...";
        //        return result;
        //    }
        //    #endregion

        //    #region 获取所有卡券模板ID
        //    var CVRIDList = PutInList.Select(x => x.CardVoucherRuleID).ToList();
        //    #endregion

        //    #region 通过卡券模板ID查询卡券模板信息
        //    var CVRList = await cvrAsync.GetListAsync(x => CVRIDList.Contains(x.ID) && x.MallID == param.MallID);
        //    if (CVRList == null || CVRList.Count == 0)
        //    {
        //        result.Code = ClientCode.APIClientCode.ParamError;
        //        result.Message = result.Code.Description() + "...";
        //        return result;
        //    }
        //    #endregion

        //    #endregion

        //    #region 获取返回数据
        //    var CVRDic = CVRList.ToDictionary(k => k.ID, v => v);

        //    #region 

        //    #endregion 查询当天的领取记录

        //    #endregion

        //    #region 查询当天的领取记录
        //    List<Mc.CardVoucher.Entity.EDGetCouponRecord> edgcrList = null;
        //    if (PutInList != null || PutInList.Count > 0)
        //    {
        //        edgcrList = await edgcrRepAsync.GetList(PutInList[0].MallID, PutInList.Select(x => x.ID).ToList(), Mc.Web.Util.Common.GetDaysNumber());
        //    }
        //    #endregion

        //    #region 拼接返回值
        //    result.Data = new List<GetPutInCouponRuleManageModel>();
        //    GetPutInCouponRuleManageModel model;
        //    foreach (var item in PutInList)
        //    {
        //        model = new GetPutInCouponRuleManageModel();
        //        model.PICMID = CouponBusiness.PICMIDEncrypt(item.ID);
        //        model.EPMaxGet = item.EPMaxGet;
        //        model.EDMaxGet = item.EDMaxGet;
        //        model.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
        //        model.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;
        //        var edgcr = edgcrList.Find(delegate (Mc.CardVoucher.Entity.EDGetCouponRecord item1)
        //        {
        //            return item1.PICMID == item.ID;
        //        });
        //        model.EDMaxGetOverplus = (edgcr == null ? item.EDMaxGet : (item.EDMaxGet - edgcr.Count));
        //        model.StoreCount = item.StoreCount;
        //        model.StoreOverGount = item.StoreOverGount;
        //        model.ConsumerHotline = CVRDic[item.CardVoucherRuleID].ConsumerHotline;
        //        model.CouponDesc = CouponBusiness.GenerateCouponDesc(CVRDic[item.CardVoucherRuleID]);
        //        model.CouponName = CVRDic[item.CardVoucherRuleID].Name;
        //        model.CouponRuleNo = CVRDic[item.CardVoucherRuleID].RuleNo;
        //        model.CouponSubtitle = CVRDic[item.CardVoucherRuleID].Subtitle;
        //        model.CouponType = CVRDic[item.CardVoucherRuleID].Type;
        //        model.DelayEffectiveDays = CVRDic[item.CardVoucherRuleID].DelayEffectiveDays;
        //        model.DPTList = Mc.Util.ModelConverter.ConvertObject<List<Mc.CardVoucher.Entity.DailyPartTime>, List<DailyPartTime>>(CVRDic[item.CardVoucherRuleID].DPTList);
        //        model.EffectiveDays = CVRDic[item.CardVoucherRuleID].EffectiveDays;
        //        model.FixedDateBegin = CVRDic[item.CardVoucherRuleID].FixedDateBegin;
        //        model.FixedDateEnd = CVRDic[item.CardVoucherRuleID].FixedDateEnd;
        //        model.IndateType = CVRDic[item.CardVoucherRuleID].IndateType;
        //        model.DateCycleType = CVRDic[item.CardVoucherRuleID].DateCycleType;
        //        model.IsFixedDate = (model.IndateType == IndateType.Fixed); //冗余
        //        model.IsEmptyValidityDate = (model.IndateType == IndateType.Empty); //冗余
        //        model.DelayEffectiveTime = CVRDic[item.CardVoucherRuleID].DelayEffectiveTime;
        //        model.EffectiveTime = CVRDic[item.CardVoucherRuleID].EffectiveTime;
        //        model.IsPwdForVerify = CVRDic[item.CardVoucherRuleID].IsPwdForVerify;
        //        model.JoinShopList = Mc.Util.ModelConverter.ConvertObject<List<Mc.CardVoucher.Entity.JoinShop>, List<JoinShop>>(CVRDic[item.CardVoucherRuleID].JoinShopList);
        //        model.MallID = param.MallID;
        //        model.MallName = mall.Name;
        //        model.OperationTips = CVRDic[item.CardVoucherRuleID].OperationTips;
        //        model.PartTimeList = CVRDic[item.CardVoucherRuleID].PartTimeList;
        //        model.ShowType = CVRDic[item.CardVoucherRuleID].ShowType;
        //        model.UseDesc = CVRDic[item.CardVoucherRuleID].UseDesc;
        //        model.Verification = (int)CVRDic[item.CardVoucherRuleID].Verification;
        //        result.Data.Add(model);
        //    }
        //    #endregion

        //    result.Code = ClientCode.APIClientCode.Success;
        //    result.Message = result.Code.Description();
        //    return result;
        //}

        //#endregion

        //#region 多券领取接口【第三方平台专用】
        ///// <summary>
        ///// 多券领取接口【第三方平台专用】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<List<GetCouponModel>>> GetMultiCoupon(GetMultiCouponParam param)
        //{
        //    var resutl = new APIResponse<List<GetCouponModel>>();
        //    resutl.Data = new List<GetCouponModel>();
        //    if (param.UserList == null || param.UserList.Count == 0 || param.MallID < 1)
        //    {
        //        resutl.Code = ClientCode.APIClientCode.ParamError;
        //        resutl.Message = resutl.Code.Description();
        //        return resutl;
        //    }
        //    //商家发券还是商场发券

        //    var sendParam = new ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
        //    sendParam.ChangeChannel = CouponChangeChannelV2.OpenPlatform;
        //    sendParam.ChangePlatform = CouponChangePlatformV2.Web;
        //    sendParam.IsAllSuccess = false;
        //    sendParam.MallID = param.MallID;
        //    sendParam.ReceiveState = ReceiveState.Receive;
        //    //sendParam.SendType = OperationMethod.Mall;

        //    #region 拼接发券用户数据
        //    var userList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
        //    List<SendCouponUserParam> sendCouponUserParamList = new List<SendCouponUserParam>();
        //    GetCouponModel model;
        //    foreach (var item in param.UserList)
        //    {
        //        model = new GetCouponModel();
        //        model.TraceID = item.TraceID;
        //        model.OpenUserID = item.OpenUserID;
        //        model.BussinessID = item.BussinessID;
        //        model.PICMID = item.PICMID;
        //        model.Mobile = item.Mobile;

        //        if (string.IsNullOrWhiteSpace(item.OpenUserID))
        //        {
        //            item.OpenUserID = "0";
        //        }
        //        var UserID = Convert.ToInt64(item.OpenUserID);
        //        #region 参数验证
        //        if (string.IsNullOrWhiteSpace(item.TraceID) || item.TraceID == "null")
        //        {
        //            model.IsSuccess = false;
        //            model.FailReason = "【追踪ID】不能为空!";
        //            model.Code = (int)Code.TraceIDNotEmpty;
        //            resutl.Data.Add(model);
        //            continue;
        //        }

        //        if (UserID < 1)
        //        {
        //            model.IsSuccess = false;
        //            model.FailReason = "【OpenID(用户ID)】错误!";
        //            model.Code = (int)Code.UserIDError;
        //            resutl.Data.Add(model);
        //            continue;
        //        }

        //        if (string.IsNullOrWhiteSpace(item.PICMID))
        //        {
        //            model.IsSuccess = false;
        //            model.FailReason = "【投放ID】错误!";
        //            model.Code = (int)Code.PICMIDError;
        //            resutl.Data.Add(model);
        //            continue;
        //        }

        //        #region 解析投放ID

        //        long picmID = 0;
        //        try
        //        {
        //            picmID = Convert.ToInt64(Mc.Web.Util.EncryptHelper.DES3Decrypt(item.PICMID));
        //        }
        //        catch (Exception)
        //        {
        //            model.IsSuccess = false;
        //            model.FailReason = "【投放ID】错误!";
        //            model.Code = (int)Code.PICMIDError;
        //            resutl.Data.Add(model);
        //            continue;
        //        }

        //        #endregion

        //        #endregion

        //        var sendCouponUserParamEn = new SendCouponUserParam();
        //        var userParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo();
        //        userParam.BussinessID = item.BussinessID;
        //        userParam.CardNo = item.CardNo;
        //        userParam.Mobile = item.Mobile;
        //        userParam.NickName = item.NickName;
        //        userParam.PICMID = picmID;
        //        userParam.TraceID = item.TraceID;
        //        userParam.UserID = UserID;
        //        userParam.UserName = item.UserName;
        //        userList.Add(userParam);
        //        sendCouponUserParamEn.Mobile = item.Mobile;
        //        sendCouponUserParamEn.TracID = item.TraceID;
        //        sendCouponUserParamEn.UserID = UserID;
        //        sendCouponUserParamList.Add(sendCouponUserParamEn);
        //    }
        //    #endregion

        //    #region 发券
        //    if (userList.Count > 0)
        //    {
        //        sendParam.UserList = userList;
        //        var sendCouponResult = await scService.SendCoupon(sendParam);
        //        if (sendCouponResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
        //        {
        //            foreach (var item in sendCouponResult.Data)
        //            {
        //                var userModel = sendCouponUserParamList.Find(x => x.TracID == item.TraceID);
        //                model = new GetCouponModel();
        //                model.TraceID = item.TraceID;
        //                if (userModel != null)
        //                {
        //                    model.OpenUserID = userModel.UserID.ToString();
        //                    model.Mobile = userModel.Mobile;
        //                }
        //                model.BussinessID = item.BussinessID;
        //                model.PICMID = Mc.Web.Util.EncryptHelper.DES3Encrypt(item.PICMID);
        //                //model.PICMID = item.PICMID;
        //                if (item.Code == Coupon.API.ClientCode.APIClientCode.Success)
        //                {
        //                    model.Code = (int)Coupon.API.ClientCode.APIClientCode.Success;
        //                    model.VCode = CouponBusiness.GetVCodeByShowType(item.VCode, item.ShowType);
        //                    model.EnableTime = item.EnableTime;
        //                    model.OverdueTime = item.OverdueTime;
        //                    model.IsSuccess = true;
        //                    resutl.Data.Add(model);
        //                }
        //                else
        //                {
        //                    model.IsSuccess = false;
        //                    model.Code = (int)item.Code;
        //                    model.FailReason = string.Format("[{0}]{1}", (int)item.Code, item.CodeMsg);
        //                    if (item.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
        //                    {
        //                        model.VCode = CouponBusiness.GetVCodeByShowType(item.VCode, item.ShowType);
        //                        model.EnableTime = item.EnableTime;
        //                        model.OverdueTime = item.OverdueTime;
        //                    }
        //                    resutl.Data.Add(model);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            foreach (var item in sendParam.UserList)
        //            {
        //                model = new GetCouponModel();
        //                model.TraceID = item.TraceID;
        //                model.OpenUserID = item.UserID.ToString();
        //                model.Mobile = item.Mobile;
        //                model.BussinessID = item.BussinessID;
        //                model.PICMID = item.PICMID.ToString();
        //                model.IsSuccess = false;
        //                model.Code = (int)sendCouponResult.Code;
        //                model.FailReason = string.Format("[{0}]{1}", (int)sendCouponResult.Code, sendCouponResult.Message);

        //                resutl.Data.Add(model);
        //            }
        //        }
        //    }
        //    #endregion

        //    resutl.Code = ClientCode.APIClientCode.Success;
        //    resutl.Message = resutl.Code.Description();
        //    return resutl;
        //}

        //#endregion

        //#region 核销撤销接口【第三方平台专用】
        ///// <summary>
        ///// 核销撤销接口【第三方平台专用】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <param name="batchAPIMaxCount"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<CancelUseModel>> CancelUse(CancelUseParam param, int batchAPIMaxCount)
        //{
        //    var _param = Mc.Util.ModelConverter.ConvertObject<CancelUseParam, CancelVerifiParam>(param);
        //    _param.ChangeChannel = CouponChangeChannelV2.OpenPlatform;
        //    _param.ChangePlatform = CouponChangePlatformV2.Web;

        //    #region 兼容没有前缀的第三方VCode
        //    //注：因为可能有的VCode是本地券码，有的是第三方券码，所以此处没法一次查出所有对应的卡券信息
        //    if (_param.CouponInfoList != null && _param.CouponInfoList.Count > 0)
        //    {
        //        foreach (var item in _param.CouponInfoList)
        //        {
        //            var cvi = await OpenVCodeService.GetInstance.GetCVIInfo(item.MallID, item.VCode);
        //            if (cvi != null)
        //            {
        //                item.VCode = cvi.VCode;
        //            }
        //        }
        //    }
        //    #endregion

        //    var rawResult = await opCouponSer.CancelVerifi(_param, batchAPIMaxCount);
        //    var result = Mc.Util.ModelConverter.ConvertObject<APIResponse<CancelVerifiModel>, APIResponse<CancelUseModel>>(rawResult);
        //    #region 开放平台特殊处理，如果是第三方展示类型的券码，则去掉前缀
        //    if (result != null && result.Data != null && result.Data.CouponInfoList != null && result.Data.CouponInfoList.Count > 0)
        //    {
        //        var cvrIDs = result.Data.CouponInfoList.Select(x => x.CVRID);
        //        var cvrFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => cvrIDs.Contains(x.ID));
        //        var cvrProjection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.ShowType);
        //        var cvrList = await cvrAsync.GetListAsync(filter: cvrFilter, projection: cvrProjection);
        //        if (cvrList == null || cvrList.Count == 0)
        //        {
        //            return result;
        //        }
        //        foreach (var item in result.Data.CouponInfoList)
        //        {
        //            var cvr = cvrList.FirstOrDefault(x => x.ID == item.CVRID);
        //            if (cvr == null)
        //            {
        //                continue;
        //            }
        //            item.VCode = CouponBusiness.GetVCodeByShowType(item.VCode, cvr.ShowType);
        //        }
        //    }
        //    #endregion

        //    return result;
        //}

        //#endregion

        //#region 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】
        ///// <summary>
        ///// 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<OpenAPIResponse<GetCouponByUserAndShopModel>> GetCouponByUserAndShop(GetCouponByUserAndShopParam param)
        //{
        //    var result = new OpenAPIResponse<GetCouponByUserAndShopModel>();
        //    if (param.MallID < 1 || param.MinID < 0 || param.PageSize < 1 || param.UserID < 1)
        //    {
        //        result.Code = ClientCode.ClientCode_OpenAPI.ParameterError;
        //        result.Message = result.Code.Description();
        //        result.Data = null;
        //        return result;
        //    }
        //    #region 获取满足条件的券模板数据
        //    var cvrList = await cvrAsync.GetByMallIDAndShopID(type: param.Type, shopID: param.ShopID, mallID: param.MallID);
        //    //判断是否存在数据
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        result.Code = ClientCode.ClientCode_OpenAPI.DataIsNull;
        //        result.Message = result.Code.Description();
        //        result.Data = null;
        //        return result;
        //    }
        //    #endregion

        //    #region 获取当前用户下状态正常的券
        //    var cviData = await cviAsync.GetByUserList(param, cvrList.Select(x => x.ID).ToList());
        //    //判断是否存在数据
        //    if (cviData.Item1 == null || cviData.Item1.Count == 0)
        //    {
        //        result.Code = ClientCode.ClientCode_OpenAPI.DataIsNull;
        //        result.Message = result.Code.Description();
        //        result.Data = null;
        //        return result;
        //    }
        //    #endregion

        //    #region 拼接结果集
        //    result.Code = ClientCode.ClientCode_OpenAPI.Success;
        //    result.Message = result.Code.Description();
        //    result.Data = new GetCouponByUserAndShopModel();
        //    result.Data.Count = (int)cviData.Item2;

        //    GetCouponByUserAndShop_CouponInfo model = null;
        //    foreach (var item in cviData.Item1)
        //    {
        //        model = new GetCouponByUserAndShop_CouponInfo();
        //        var _cvrList = cvrList.Where(x => x.ID == item.CardVoucherRuleID).ToList();
        //        if (_cvrList == null || _cvrList.Count < 1)
        //        {
        //            continue;
        //        }
        //        var cvr = _cvrList[0];
        //        model.CouponID = item.ID;
        //        model.CouponName = cvr.Name;
        //        model.CouponRuleNo = cvr.RuleNo;
        //        model.CouponSubtitle = cvr.Subtitle;
        //        model.CouponType = (int)cvr.Type;
        //        model.DPTList = Mc.Util.ModelConverter.ConvertObject<List<CardVoucher.Entity.DailyPartTime>, List<DailyPartTime>>(cvr.DPTList);
        //        model.EnableTime = item.EnableTime;
        //        model.OverdueTime = item.OverdueTime;
        //        model.PartTimeList = cvr.PartTimeList;
        //        //model.VCode = item.VCode;
        //        model.VCode = CouponBusiness.GetVCodeByShowType(item.VCode, cvr.ShowType);
        //        model.CouponDesc = CouponBusiness.GenerateCouponDesc(cvr);
        //        model.Deductible = cvr.Deductible == null ? 0 : (double)cvr.Deductible; ;
        //        model.DiscountAmount = cvr.DiscountAmount == null ? 0 : (double)cvr.DiscountAmount;
        //        model.ExchangeInfo = cvr.ExchangeInfo;
        //        model.InsteadMoney = cvr.InsteadMoney;
        //        model.InsteadTime = cvr.InsteadTime;
        //        model.PromotionInfo = cvr.YouHuiInfo;
        //        model.ReduceMoney = cvr.ReduceMoney == null ? 0 : (double)cvr.ReduceMoney;
        //        result.Data.CouponInfoList.Add(model);
        //    }
        //    #endregion

        //    return result;

        //}
        //#endregion

        //#region 通过券码获取券信息接口【第三方平台专用】
        ///// <summary>
        ///// 通过券码获取券信息接口【第三方平台专用】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <param name="canUseParkingTicket">是否可以使用“停车券”类型的卡券（true：可以使用）</param>
        ///// <returns></returns>
        //public async Task<OpenAPIResponse<GetCouponByVCodeModel>> GetCouponByVCode(GetCouponByVCodeParam param, bool canUseParkingTicket = false)
        //{
        //    var result = new OpenAPIResponse<GetCouponByVCodeModel>();
        //    #region 必填判断
        //    if (param.MallID < 1 || string.IsNullOrWhiteSpace(param.VCode))
        //    {
        //        result.Code = ClientCode.ClientCode_OpenAPI.ParameterError;
        //        result.Message = result.Code.Description();
        //        result.Data = null;
        //        return result;
        //    }
        //    #endregion
        //    #region 兼容没有前缀的VCode以及查询券是否存在            
        //    var cvi = await OpenVCodeService.GetInstance.GetCVIInfo(param.MallID, param.VCode);
        //    if (cvi == null)
        //    {
        //        result.Code = ClientCode.ClientCode_OpenAPI.DataIsNull;
        //        result.Message = result.Code.Description();
        //        result.Data = null;
        //        return result;
        //    }
        //    #endregion

        //    #region 当不支持使用停车券，且当前核销的是停车券类型时，禁止核销
        //    if (!canUseParkingTicket && cvi.Type == CardVoucherType.ParkingTicket)
        //    {
        //        result.Code = (ClientCode.ClientCode_OpenAPI)ClientCode.APIClientCode.OpenAPICanNotUseParkingTicket;
        //        result.Message = ClientCode.APIClientCode.OpenAPICanNotUseParkingTicket.Description();
        //        return result;
        //    }
        //    #endregion

        //    #region 查询券模板信息
        //    var cvr = await cvrAsync.Get(cvrID: cvi.CardVoucherRuleID, shopID: param.ShopID);
        //    if (cvr == null)
        //    {
        //        result.Code = ClientCode.ClientCode_OpenAPI.VerificationShopError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }
        //    #endregion

        //    #region 券使用业务检查
        //    if (!cvr.IsAllApplyBusiness && !cvr.ApplyChannelList.Contains(CouponChangeChannelV2.OpenPlatform))
        //    {
        //        result.Code = ClientCode.ClientCode_OpenAPI.UseChangeChannelError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }
        //    #endregion

        //    #region 判断券异常状态
        //    if ((cvi.UseState != UseCouponState.Used && cvi.UseState != UseCouponState.Normal) || cvi.ReceiveState != ReceiveState.Receive || cvi.State != State.Normal)
        //    {
        //        result.Code = ClientCode.ClientCode_OpenAPI.NotVerification;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }
        //    #endregion

        //    #region 拼接返回参数
        //    result.Data = new GetCouponByVCodeModel();
        //    result.Data.CouponID = cvi.ID;
        //    result.Data.CouponName = cvr.Name;
        //    result.Data.CouponRuleNo = cvr.RuleNo;
        //    result.Data.CouponSubtitle = cvr.Subtitle;
        //    result.Data.CouponType = (int)cvr.Type;
        //    result.Data.CouponDesc = CouponBusiness.GenerateCouponDesc(cvr);
        //    result.Data.Deductible = cvr.Deductible == null ? 0 : (double)cvr.Deductible;
        //    result.Data.DiscountAmount = cvr.DiscountAmount == null ? 0 : (double)cvr.DiscountAmount;
        //    result.Data.DPTList = Mc.Util.ModelConverter.ConvertObject<List<CardVoucher.Entity.DailyPartTime>, List<DailyPartTime>>(cvr.DPTList);
        //    result.Data.EnableTime = cvi.EnableTime;
        //    result.Data.ExchangeInfo = cvr.ExchangeInfo;
        //    result.Data.InsteadMoney = cvr.InsteadMoney;
        //    result.Data.InsteadTime = cvr.InsteadTime;
        //    result.Data.OverdueTime = cvi.OverdueTime;
        //    result.Data.PartTimeList = cvr.PartTimeList;
        //    result.Data.PromotionInfo = cvr.YouHuiInfo;
        //    result.Data.ReduceMoney = cvr.ReduceMoney == null ? 0 : (double)cvr.ReduceMoney;
        //    result.Data.Mobile = cvi.Mobile;
        //    #endregion
        //    #region 判断是否核销过

        //    //判断此券是否已经核销过啦
        //    if (cvi.UseState == UseCouponState.Used)
        //    {
        //        result.Data.UseState = 1;
        //        result.Data.UseTiem = cvi.OperatorTime;
        //        result.Code = ClientCode.ClientCode_OpenAPI.Used;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }
        //    #endregion

        //    result.Data.UseState = 2;
        //    result.Data.UseTiem = null;
        //    result.Code = ClientCode.ClientCode_OpenAPI.Success;
        //    result.Message = result.Code.Description();
        //    return result;
        //}
        //#endregion

        //#region 券作废（券领取撤销）接口【第三方平台专用】
        ///// <summary>
        ///// 券领取撤销（券作废）【第三方平台专用】
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<OpenAPIResponse<List<ContractModel.DTO.V1.OpenAPI.CancelByBusinessIDModel>>> CancelByBusinessID(ContractModel.DTO.V1.OpenAPI.CancelByBusinessIDParam request)
        //{
        //    var param = Mc.Util.ModelConverter.ConvertObject<ContractModel.DTO.V1.OpenAPI.CancelByBusinessIDParam
        //        , ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam>(request);
        //    param.ChangeChannel = CouponChangeChannelV2.OpenPlatform;

        //    var rawResult = await opCouponSer.CancelByBusinessID(param);
        //    var result = Mc.Util.ModelConverter.ConvertObject<APIResponse<List<ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDModel>>
        //        , OpenAPIResponse<List<ContractModel.DTO.V1.OpenAPI.CancelByBusinessIDModel>>>(rawResult);
        //    #region 返回的VCode做特殊处理（去掉前缀）
        //    if (result.Data != null && result.Data.Count > 0)
        //    {
        //        var cvrIDs = result.Data.Select(x => x.CVRID);
        //        var cvrFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => cvrIDs.Contains(x.ID));
        //        var cvrProjection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.ShowType);
        //        var cvrList = await cvrAsync.GetListAsync(filter: cvrFilter, projection: cvrProjection);
        //        if (cvrList == null || cvrList.Count == 0)
        //        {
        //            return result;
        //        }
        //        foreach (var item in result.Data)
        //        {
        //            var cvr = cvrList.FirstOrDefault(x => x.ID == item.CVRID);
        //            if (cvr == null)
        //            {
        //                continue;
        //            }
        //            item.VCode = CouponBusiness.GetVCodeByShowType(item.VCode, cvr.ShowType);
        //        }
        //    }
        //    #endregion

        //    return result;
        //}
        //#endregion

        //#region 根据UID查询该用户所有指定的券（分页）【第三方平台专用】
        ///// <summary>
        ///// 根据UID查询该用户所有指定的券（分页）【第三方平台专用】
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<OpenAPIResponse<CouponPageByUIDModel>> CouponPageByUID(CouponPageByUIDParam request, int CouponMaxPageSize)
        //{
        //    var _param = Mc.Util.ModelConverter.ConvertObject<CouponPageByUIDParam, ContractModel.DTO.V1.QueryCoupon.CouponPageByUIDParam>(request);
        //    var rawResult = await qcService.CouponPageByUID(_param, CouponMaxPageSize);

        //    var result = Mc.Util.ModelConverter.ConvertObject<APIResponse<ContractModel.DTO.V1.QueryCoupon.CouponPageByUIDModel>, OpenAPIResponse<CouponPageByUIDModel>>(rawResult);

        //    #region 开放平台处理卡券VCode
        //    if (result.Data != null && result.Data.CouponPageByUIDList != null && result.Data.CouponPageByUIDList.Count > 0)
        //    {
        //        foreach (var item in result.Data.CouponPageByUIDList)
        //        {
        //            item.VCode = CouponBusiness.GetVCodeByShowType(item.VCode, item.ShowType);
        //        }
        //    }
        //    #endregion

        //    return result;
        //}
        //#endregion 

        //#region 根据CouponID或VCode获取指定券的明细【第三方平台专用】
        ///// <summary>
        ///// 根据CouponID或VCode获取指定券的明细【第三方平台专用】
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<OpenAPIResponse<CouponByIDOrVCodeModel>> CouponByIDOrVCode(CouponByIDOrVCodeParam request)
        //{
        //    OpenAPIResponse<CouponByIDOrVCodeModel> result = new OpenAPIResponse<CouponByIDOrVCodeModel>();
        //    #region 兼容第三方券展示类型的没有前缀的VCode
        //    if (!string.IsNullOrWhiteSpace(request.VCode))
        //    {
        //        var cvi = await OpenVCodeService.GetInstance.GetCVIInfo(request.MallID, request.VCode);
        //        if (cvi != null)
        //        {
        //            request.VCode = cvi.VCode;
        //        }
        //    }
        //    #endregion

        //    var _param = Mc.Util.ModelConverter.ConvertObject<CouponByIDOrVCodeParam, ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam>(request);
        //    var rawResult = await qcService.CouponByIDOrVCode(_param);

        //    result = Mc.Util.ModelConverter.ConvertObject<APIResponse<ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeModel>
        //        , OpenAPIResponse<CouponByIDOrVCodeModel>>(rawResult);

        //    #region 开放平台处理卡券VCode
        //    if (result.Data != null)
        //    {
        //        result.Data.VCode = CouponBusiness.GetVCodeByShowType(result.Data.VCode, result.Data.ShowType);
        //    }
        //    #endregion

        //    return result;
        //}
        //#endregion 
    }
}
