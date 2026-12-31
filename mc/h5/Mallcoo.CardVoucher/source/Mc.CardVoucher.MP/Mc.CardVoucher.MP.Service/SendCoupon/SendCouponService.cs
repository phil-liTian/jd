using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.Lapp;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 发券服务
    /// </summary>
    public class SendCouponService
    {
        #region 初始化

        ///// <summary>
        ///// 投放券管理-异步仓储
        ///// </summary>
        //private PutInCouponManageRepositoryAsync picmRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();
        //    }
        //}

        ///// <summary>
        ///// 卡券模板信息-异步仓储
        ///// </summary>
        //private CardVoucherRuleRepositoryAsync cvrRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        //}

        /// <summary>
        /// 发券信息实体-异步仓储
        /// </summary>
        private SendCouponInfoRepositoryAsync sciRepAsync
        {
            get { return RepositoryContainer.Resolve<SendCouponInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 扫码信息表-异步仓储
        /// </summary>
        private ScanCodeRepositoryAsync scRepAsync
        {
            get { return RepositoryContainer.Resolve<ScanCodeRepositoryAsync>(); }
        }

        ///// <summary>
        ///// 猫管家发券-异步仓储
        ///// </summary>
        //private OfflineCouponRespositoryAsync ocRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<OfflineCouponRespositoryAsync>(); }
        //}

        ///// <summary>
        ///// 小票二维码-异步仓储
        ///// </summary>
        //private SmallTicketQrCodeRepositoryAsync stqcRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<SmallTicketQrCodeRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 小票二维码详情-异步仓储
        ///// </summary>
        //private SmallTicketQrCodeInfoRepositoryAsync stqciRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<SmallTicketQrCodeInfoRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 卡券信息服务
        ///// </summary>
        //private static CardVoucherInfoService cviService = new CardVoucherInfoService();

        #endregion

        //#region 发券

        ///// <summary>
        ///// 发券
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<Response<SendCouponModel>> SendCoupon(SendCouponParam param)
        //{
        //    #region 数据验证与获取

        //    var result = new Response<SendCouponModel>();

        //    //入参必填为空验证
        //    if (param.CreateID < 1 || string.IsNullOrWhiteSpace(param.CreateName) || param.MallID < 1 || param.PICMID < 1)
        //    {
        //        result.Code = Enum.Code.ParameterError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    //查询券模板投放数据
        //    var picm = await picmRepAsync.Get(param.PICMID);
        //    //判断券模板投放数据是否存在
        //    if (picm == null)
        //    {
        //        result.Code = Enum.Code.ParameterError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    //查询线下发券数据
        //    var oc = await ocRepAsync.GetByPICMID(param.PICMID);
        //    //判断线下发券数据是否存在
        //    if (oc == null)
        //    {
        //        result.Code = Enum.Code.ParameterError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    //判断是否具有发券的权限
        //    if (oc.Verification == VerificationType.MallVerification && oc.JoinMallUserIDList.FindAll(x => x.ID == param.CreateID).Count == 0)
        //    {
        //        result.Code = Enum.Code.NotSendCouponPower;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }
        //    else if (oc.Verification == VerificationType.ShopVerification && oc.JoinShop.ID != param.ShopID)
        //    {
        //        result.Code = Enum.Code.NotSendCouponPower;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    //查询券模板名称
        //    var cvr = await cvrRepAsync.GetAsync(x => x.ID == picm.CardVoucherRuleID, j => new { j.Name, j.ID, j.StoreOverCount });
        //    //判断券模板是否存在
        //    if (cvr == null)
        //    {
        //        result.Code = Enum.Code.DataError;
        //        result.Message = result.Code.Description() + "【券模板信息不存在】";
        //        return result;
        //    }

        //    if (picm.StoreOverGount == 0)
        //    {
        //        result.Code = Enum.Code.StockNotEnough;
        //        result.Message = result.Code.Description();
        //        result.Data = new SendCouponModel() { Name = cvr.Name };
        //        return result;
        //    }

        //    #endregion

        //    #region 获取微信临时二维码

        //    var QrString = string.Empty;
        //    //查询未扫描的发券信息
        //    var xy_sci = await sciRepAsync.GetByCreateIDAndMallIDAndPICMID(param.CreateID, param.MallID, param.PICMID);

        //    if (xy_sci != null)
        //    {
        //        #region 解决微信临时二维码过期问题

        //        if ((DateTime.Now.Date - xy_sci.CreateTime.Date).Days > 15)
        //        {
        //            await sciRepAsync.ModifyScanCodeState(xy_sci.ID, ScanCodeState.Expire);
        //            xy_sci = null;
        //        }

        //        #endregion
        //    }

        //    if (xy_sci == null)
        //    {
        //        #region 获取临时二维码

        //        var GetWxQrParam = new Mc.OPService.ContractModel.WxQrMapRequest()
        //        {
        //            isTemp = true,
        //            MallID = param.MallID,
        //            qbt = Mc.OPService.Enum.QrBusinessType.CardVoucher_Sent,
        //        };
        //        var wxQr = Mc.OPService.Client.APIClient.GetInstance.GetWxQr(GetWxQrParam);
        //        if (wxQr.Code != Mc.OPService.Code.CodeEnum.Success)
        //        {
        //            result.Code = Enum.Code.GetWXQrCodeFailure;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        if (string.IsNullOrWhiteSpace(wxQr.Data.QrID) || string.IsNullOrWhiteSpace(wxQr.Data.QrString))
        //        {
        //            result.Code = Enum.Code.GetWXQrCodeFailure;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        QrString = wxQr.Data.QrString;

        //        #endregion

        //        #region 新增发券信息

        //        var sci = new Entity.SendCouponInfo();
        //        sci.CreateID = param.CreateID;
        //        sci.CreateName = param.CreateName;
        //        sci.MallID = param.MallID;
        //        sci.PutInChannelID = picm.PutInChannelID;
        //        sci.PutInCouponManageID = param.PICMID;
        //        sci.QrID = wxQr.Data.QrID;
        //        sci.QrString = wxQr.Data.QrString;
        //        sci.CardVoucherInfoID = 0;
        //        await sciRepAsync.Add(sci);

        //        #endregion
        //    }
        //    else
        //    {
        //        QrString = xy_sci.QrString;
        //    }

        //    #endregion

        //    #region 返回数据

        //    result.Code = Code.Success;
        //    result.Message = Code.Success.Description();
        //    result.Data = new SendCouponModel()
        //    {
        //        Name = cvr.Name,
        //        QrString = QrString
        //    };
        //    return result;

        //    #endregion
        //}

        //#endregion

        //#region 修改发券领取状态

        ///// <summary>
        ///// 修改发券领取状态
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<Response> UpdateSendCouponReceiveState(UpdateSendCouponReceiveStateParam param)
        //{
        //    var result = new Response();

        //    if (string.IsNullOrWhiteSpace(param.ID))
        //    {
        //        result.Code = Enum.Code.ParameterError;
        //        result.Message = Enum.Code.ParameterError.Description();
        //        return result;
        //    }

        //    try
        //    {
        //        await sciRepAsync.ModifyReceiveState(param.ID);
        //        Mc.Util.LocalLog.GetInstance.LogInfo("修改为未领取3：SCIID：" + param.ID);
        //        result.Code = Enum.Code.Success;
        //        result.Message = Enum.Code.Success.Description();
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = Enum.Code.Failure;
        //        result.Message = Enum.Code.Failure.Description();
        //        return result;
        //    }
        //}

        //#endregion

        //#region 通过发券ID查询券模板信息

        ///// <summary>
        ///// 通过发券ID查询券模板信息
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<Response<GetCardVoucherRuleBySCIIDModel>> GetCardVoucherRuleBySCIID(GetCardVoucherRuleBySCIIDParam param)
        //{
        //    var result = new Response<GetCardVoucherRuleBySCIIDModel>();
        //    if (string.IsNullOrWhiteSpace(param.SCIID))
        //    {
        //        result.Code = Enum.Code.ParameterError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    PutInCouponManage picm = null;
        //    CardVoucherRule cvr = null;
        //    if (param.Type == 1)
        //    {
        //        #region 猫管家

        //        var sci = await sciRepAsync.GetByID(param.SCIID);
        //        if (sci == null)
        //        {
        //            result.Code = Enum.Code.ParameterError;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        if (sci.ReceiveState != ReceiveState.NotReceive)
        //        {
        //            result.Code = Enum.Code.CouponReceive;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        picm = await picmRepAsync.GetAsync(x => x.ID == sci.PutInCouponManageID & x.State == State.Normal, y => new { y.ID, y.MallID, y.CardVoucherRuleID });
        //        if (picm == null)
        //        {
        //            result.Code = Enum.Code.DataError;
        //            result.Message = result.Code.Description() + "，投放信息不存在";
        //            return result;
        //        }

        //        #endregion
        //    }
        //    else if (param.Type == 2)
        //    {
        //        #region 小票二维码

        //        //获取小票二维码详情
        //        var stqci = await stqciRepAsync.GetAsync(x => x.ID == param.SCIID, y => new { y.ID, y.ReceiveState, y.SmallTicketQrCodeID });
        //        if (stqci == null)
        //        {
        //            result.Code = Enum.Code.ParameterError;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        if (stqci.ReceiveState == ReceiveState.Receive)
        //        {
        //            result.Code = Enum.Code.CouponReceive;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }

        //        //获取小票二维码规则
        //        var stqc = await stqcRepAsync.GetAsync(x => x.ID == stqci.SmallTicketQrCodeID, y => new { y.ID, y.PutInCouponManageID });
        //        if (stqc == null)
        //        {
        //            result.Code = Enum.Code.DataError;
        //            result.Message = result.Code.Description() + "，小票二维码信息查询失败!";
        //            return result;
        //        }

        //        picm = await picmRepAsync.GetAsync(x => x.ID == stqc.PutInCouponManageID & x.State == State.Normal, y => new { y.ID, y.MallID, y.CardVoucherRuleID });
        //        if (picm == null)
        //        {
        //            result.Code = Enum.Code.DataError;
        //            result.Message = result.Code.Description() + "，投放信息不存在";
        //            return result;
        //        }

        //        #endregion
        //    }
        //    else
        //    {
        //        result.Code = Enum.Code.ParameterError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    cvr = await cvrRepAsync.GetByCVRIDAndMallID(picm.CardVoucherRuleID, picm.MallID);
        //    if (cvr == null)
        //    {
        //        result.Code = Enum.Code.DataError;
        //        result.Message = result.Code.Description() + "，卡券模板信息不存在";
        //        return result;
        //    }

        //    var typeName = cvr.Type.Description().Substring(0, 1);

        //    var cvrbsciidm = new GetCardVoucherRuleBySCIIDModel();
        //    cvrbsciidm.ConsumerHotline = cvr.ConsumerHotline;
        //    cvrbsciidm.ID = cvr.ID;
        //    cvrbsciidm.Name = cvr.Name;
        //    cvrbsciidm.PICMID = picm.ID;
        //    cvrbsciidm.Subtitle = cvr.Subtitle;
        //    cvrbsciidm.Type = cvr.Type;
        //    cvrbsciidm.UseDesc = cvr.UseDesc;
        //    cvrbsciidm.Verification = cvr.Verification;
        //    cvrbsciidm.TypeName = typeName == "优" ? "惠" : typeName;
        //    cvrbsciidm.PartTime = CouponBusiness.GetPartTime(cvr.PartTimeList, cvr.DPTList);
        //    cvrbsciidm.Desc = CouponBusiness.GenerateCouponDesc(cvr);
        //    if (cvr.IsFixedDate)
        //    {
        //        cvrbsciidm.ValidityPeriod = string.Format("{0} - {1}", cvr.FixedDateBegin.ToString("yyyy.MM.dd"), cvr.FixedDateEnd.ToString("yyyy.MM.dd"));
        //    }
        //    else
        //    {
        //        if (cvr.DelayEffectiveDays > 0)
        //        {
        //            cvrbsciidm.ValidityPeriod = string.Format("领券{0}天后起效，{1}天内有效", cvr.DelayEffectiveDays, cvr.EffectiveDays);
        //        }
        //        else
        //        {
        //            cvrbsciidm.ValidityPeriod = string.Format("领券后{0}天内有效", cvr.EffectiveDays);
        //        }
        //    }
        //    result.Code = Enum.Code.Success;
        //    result.Message = result.Code.Description();
        //    result.Data = cvrbsciidm;
        //    return result;
        //}

        //#endregion

        //#region 微信回调发券测试接口

        ///// <summary>
        ///// 微信回调发券测试接口
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="qrString"></param>
        ///// <param name="url"></param>
        ///// <param name="uid"></param>
        ///// <returns></returns>
        //public async Task<Response<WXCallbackToSendCouponModel>> WXCallbackToSendCouponTest(long mallID, string qrString, string url, long uid)
        //{
        //    //获取发券信息
        //    var sci = await sciRepAsync.GetAsync(x => x.MallID == mallID && x.QrString == qrString);
        //    return await WXCallbackToSendCoupon(new WXCallbackToSendCouponParam() { MallID = mallID, QrID = sci.QrID, UID = uid }, new Article() { Url = url });
        //}

        //#endregion

        #region 微信回调发券

        /// <summary>
        /// 微信回调发券
        /// </summary>
        /// <param name="param"></param>
        /// <param name="article"></param>
        /// <returns></returns>
        public async Task<Response<WXCallbackToSendCouponModel>> WXCallbackToSendCoupon(WXCallbackToSendCouponParam param, Article article)
        {
            var result = new Response<WXCallbackToSendCouponModel>();

            if (param.MallID < 1 || string.IsNullOrWhiteSpace(param.QrID) || string.IsNullOrWhiteSpace(param.OpenID))
            {
                result.Code = Enum.Code.ParameterError;
                result.Message = Enum.Code.ParameterError.Description();
                return result;
            }
            //获取发券信息
            var sci = await sciRepAsync.GetByQrIDAndMallID(param.QrID, param.MallID);
            if (sci == null)
            {
                result.Code = Enum.Code.ParameterError;
                result.Message = Enum.Code.ParameterError.Description() + "，发券信息不存在！";
                return result;
            }

            //判断是否需要修改扫码状态
            if (sci.ScanCodeState == ScanCodeState.NotScan)
            {
                //修改扫码状态
                await sciRepAsync.ModifyScanCodeState(sci.ID, ScanCodeState.Scan);
            }

            //新增扫码信息
            await scRepAsync.Add(new Entity.ScanCode() { MallID = param.MallID, SendCouponInfoID = sci.ID, UID = param.UID, WXOpenID = param.OpenID });

            //组装返回结果
            var wxctscm = new WXCallbackToSendCouponModel();
            article.Url = string.Format(article.Url, param.MallID, sci.ID);
            wxctscm.ArticleList.Add(article);

            result.Code = Enum.Code.Success;
            result.Message = Enum.Code.Success.Description();
            result.Data = wxctscm;
            return result;
        }

        ///// <summary>
        ///// 查询发券信息集合
        ///// </summary>
        ///// <param name="cardInfoIDList"></param>
        ///// <returns></returns>
        //public async Task<List<SendCouponInfo>> GetSCListByIDList(List<long> cardInfoIDList)
        //{
        //    var list = new List<SendCouponInfo>();
        //    //if (cardInfoIDList == null || cardInfoIDList.Count == 0)
        //    //{
        //    //    return null;
        //    //}
        //    //return sciRepAsync.GetList(cardInfoIDList);
        //    if (cardInfoIDList != null && cardInfoIDList.Count > 0)
        //    {
        //        list=await sciRepAsync.GetList(cardInfoIDList); 
        //    }
        //    return list;
        //}

        #endregion
        
    }
}
