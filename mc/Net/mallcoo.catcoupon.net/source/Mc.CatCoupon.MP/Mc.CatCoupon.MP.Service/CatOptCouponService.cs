using Mc.CatCoupon.ContractModel;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 选择券
    /// </summary>
    [DependencyIoc(typeof(CatOptCouponService))]
    public class CatOptCouponService
    {
        #region 仓储
        /// <summary>
        /// 券冻结
        /// </summary>
        private CatOptCouponRespository catOptRes
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatOptCouponRespository>();
            }
        }

        /// <summary>
        /// 猫管家发券记录仓储
        /// </summary>
        private CatSendCouponRecordRespository catSendAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatSendCouponRecordRespository>(); }
        }

        /// <summary>
        /// 猫管家投放券管理仓储 针对冻结
        /// </summary>
        private CatPutInCouponManageRespository picmRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatPutInCouponManageRespository>();
            }
        }

        /// <summary>
        /// 领取明细
        /// </summary>
        private ReceiveOrderRespository receiveOdAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<ReceiveOrderRespository>();
            }
        }

        /// <summary>
        /// 商场配置  如:获取长效二维码 
        /// </summary>
        private CatCouponConfigRespository catCouponConfigRep
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatCouponConfigRespository>();
            }
        }

        /// <summary>
        /// 卡券信息服务
        /// </summary>
        private static CardVoucherInfoService cviService = new CardVoucherInfoService();

        /// <summary>
        /// 投放管理服务
        /// </summary>
        private static PutInCouponManageService picmService = new PutInCouponManageService();

        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();
        #endregion

        #region 服务定时修改状态
        /// <summary>
        /// 服务定时修改状态
        /// </summary>
        public async Task<UpdateResult> ModifyStatusTiming()
        {
            return await catOptRes.ModifyStatusTiming();
        }
        #endregion

        #region 冻结库存
        /// <summary>
        /// 选择券冻结库存
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<RefFrozenStockModel>> FrozenStock(SelCouponParam param)
        {
            var result = new Response<RefFrozenStockModel>();

            #region 参数是否正常
            if (param.OptCouponList.Count < 1 || param.MallID < 1)
            {
                return new Response<RefFrozenStockModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }

            if(param.IsSPMallUser==false && param.ShopID<1)
            {
                return new Response<RefFrozenStockModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            #endregion

            DateTime dayTime = DateTime.Now;
            #region 判断是否是长时效数据
            //获取长时效 
            if (param.IsLTQrCode)
            {
                var days = 1;
                var configEn = await catCouponConfigRep.Get(mallID: param.MallID);
                if (configEn != null)
                {
                    days = configEn.LongDayQRCode == 0 ? 1 : configEn.LongDayQRCode;
                }
                dayTime = Convert.ToDateTime(DateTime.Now.AddDays(days).ToString("yyyy-MM-dd") + " 23:59:59");
            }
            #endregion

            #region 使用类
            CatOptCoupon entity = new CatOptCoupon();
            List<OptCoupon> optCouponList = new List<OptCoupon>();
            OptCoupon optEntity = null;
            List<OptCouponParam> list = new List<OptCouponParam>();
            bool isAllSuccess = true;
            #endregion
            //券总数量
            int totalCouponCount = 0;


            var cvrIDList = param.OptCouponList.Select(o => o.CVRID).ToList();
            var cvrList = new List<CVRByMallIDAndIDs>();
            //如果是长效二维码
            if (cvrList.Count > 0)
            {
                cvrList = cvrService.GetListByMallIDAndIDs(param.MallID, idList: cvrIDList);
            }

            var selCouponRecordList = new List<SelCouponRecord>();
            SelCouponRecord recordEntity = null;
            #region 冻结库存
            foreach (var item in param.OptCouponList)
            {
                recordEntity = new SelCouponRecord();
                optEntity = new OptCoupon();
                totalCouponCount += item.OptNumber;
                var upEntity = await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber);
                if (upEntity == null)
                {
                    isAllSuccess = false;
                    break;
                }
                else
                {
                    #region 如果是长效二维码
                    //if (param.IsLTQrCode)
                    //{
                    recordEntity = new SelCouponRecord();
                    var ruleEn = cvrList.Find(x => x.CVRID == item.CVRID);
                  
                    if (ruleEn != null)
                    {
                        recordEntity.CouponDesc = RefDesc(ruleEn);
                       
                        recordEntity.CVRName = ruleEn.Name;
                        recordEntity.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)ruleEn.Type).ToString());
                    }
                    recordEntity.CVRID = item.CVRID;
                    recordEntity.PICMID = item.PICMID;
                    recordEntity.PutCount = item.OptNumber;
                    selCouponRecordList.Add(recordEntity);
                    // }
                    #endregion
                    optEntity.CatSendID = item.ID;
                    optEntity.CVRID = upEntity.CardVoucherRuleID;
                    optEntity.MallID = item.MallID;
                    optEntity.PutID = item.PICMID;
                    optEntity.OptCount = item.OptNumber;
                    optCouponList.Add(optEntity);

                    list.Add(item);
                }
            }
            #endregion 

            if (isAllSuccess)
            {
                #region 冻结成功存储冻结数据
                //添加选择的数据
                entity.MallID = param.MallID;
                entity.OperatName = param.UserName;
                entity.Operator = param.UserID;
                entity.OperatTime = DateTime.Now;
                entity.OptCouponList = optCouponList;
                entity.OptCouponTotal = totalCouponCount;
                entity.Status = GrantStatus.FrozenIn;
                entity.IsLongQRCode = param.IsLTQrCode;
                entity.IsSPMallUser = param.IsSPMallUser;
                entity.ShopName = param.ShopName;
                entity.ShopID = param.ShopID;
                //获取有效时间(秒)
                var expireSeconds = 0;
                if (!param.IsLTQrCode)
                {
                    expireSeconds = 3 * 24 * 60 * 60; //默认3天
                    entity.EffectiveEndTime = dayTime.AddMinutes(param.Minutes == 0 ? 10 : param.Minutes);
                }
                else
                {
                    entity.EffectiveEndTime = dayTime;
                    var timeSpan = (dayTime - DateTime.Now);
                    expireSeconds = timeSpan.Days * 24 * 60 * 60 + timeSpan.Hours * 60 * 60 + timeSpan.Minutes * 60 + timeSpan.Seconds;
                }
                //调用微信获取二维码
                var request2 = new Mc.OPService.ContractModel.WxQrMapRequest
                {
                    MallID = param.MallID,
                    isTemp = true,
                    ExpireSeconds = expireSeconds,
                    qbt = OPService.Enum.QrBusinessType.CardVoucher_Cat //待变更
                };
                bool isSuccessQrCode = true;
                var res = OPService.Client.APIClient.GetInstance.GetWxQr(request2);
                if (res.Code == OPService.Code.CodeEnum.Success)
                {
                    var qrData = res.Data;
                    entity.QrID = qrData.QrID;
                    entity.QrString = qrData.QrString;
                }
                else
                {
                    result.Code = Enum.Code.GetWXQrCodeFailure;
                    result.Message = Enum.Code.GetWXQrCodeFailure.Description();
                    isSuccessQrCode = false;
                }
                if (isSuccessQrCode)
                {
                    await catOptRes.Insert_Async(entity: entity);
                    #region 拼接返回数据
                    RefFrozenStockModel refModel = new RefFrozenStockModel();
                    refModel.ID = entity.ID;
                    refModel.MallID = entity.MallID;
                    refModel.QrID = entity.QrID;
                    refModel.QrString = entity.QrString;
                    refModel.CouponRecordList = selCouponRecordList;
                    #endregion
                    #region 如果是长效二维码生成发券记录
                    if (param.IsLTQrCode)
                    {
                        //查询记录是否已经生成过
                        bool isExists = await catSendAsync.IsQrExists(mallid: param.MallID, freezeID: entity.ID);
                        if (!isExists)
                        {
                            #region 券规则
                            List<CVRByMallIDAndIDs> ruleList = new List<CVRByMallIDAndIDs>();
                            //券规则ID列表
                            //var cvrIDList = param.OptCouponList.Select(o => o.CVRID).ToList();
                            if (cvrIDList.Count > 0)
                            {
                                ruleList =cvrService.GetListByMallIDAndIDs(param.MallID, idList: cvrIDList);
                            }
                            #endregion
                            var currentDay = DateTime.Now;
                            var plusDay = currentDay.Month + "" + currentDay.Day + "" + currentDay.Hour + "" + currentDay.Minute + "" + currentDay.Second + "" + currentDay.Millisecond;
                            var groupNo = GetGroupData(Convert.ToInt64(plusDay));

                            foreach (var item in param.OptCouponList)
                            {
                                var cvrEn = ruleList.Find(x => x.CVRID == item.CVRID);
                                for (int i = 0; i < item.OptNumber; i++)
                                {
                                    await Record_Insert(freezeID: entity.ID, sendID: item.ID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: "", operaID: param.UserID, operaName: param.UserName, sendGroup: groupNo, sendType: CatSendCouponType.LongTermQRCode, sendDesc: "待领取", userCard: "", userPhone: "", vcode: "", vtype: param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: param.IsSPMallUser ? "商场" : param.ShopName, receiveTime: DateTime.MinValue, guid: "", sendResultID: 2);
                                }
                            }
                        }
                    }
                    #endregion
                    return new Response<RefFrozenStockModel>() { Code = Code.Success, Message = Code.Success.Description(), Data = refModel };
                }
                else
                {
                    #region  调用微信失败 回滚冻结数据                    
                    foreach (var item in list)
                    {
                        await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber, isReset: true);
                    }
                    return result;
                    #endregion
                }
                #endregion
            }
            else
            {
                #region 冻结失败回滚数据 库存不足
                foreach (var item in list)
                {
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber, isReset: true);
                }
                #endregion
                return new Response<RefFrozenStockModel>() { Code = Code.StockNotEnough, Message = Code.StockNotEnough.Description() };
            }
        }
        #endregion

        #region 解冻库存
        /// <summary>
        /// 解冻库存
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<bool>> ResetFrozenStock(SelResetFrozenStock param)
        {
            #region 参数是否正常
            if (param.ID < 1 || param.MallID < 1)
            {
                return new Response<bool>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            #endregion

            #region 解冻库存
            CatOptCoupon frozenStockEn = await catOptRes.ModifyStatus(mallId: param.MallID, id: param.ID, beforeStatus: GrantStatus.FrozenIn, afterStatus: GrantStatus.Normal);
            #endregion

            #region  返还库存
            if (frozenStockEn != null)
            {
                #region 如果是长效二维码则更改记录状态
                if (param.IsLongQrCode)
                {
                    await catSendAsync.ModifyRecordStatus(mallID: param.MallID, freezeID: param.ID, sendResult: "放弃发券");
                }
                #endregion 

                #region 返还库存
                foreach (var item in frozenStockEn.OptCouponList)
                {
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount, isReset: true);
                }
                #endregion

                return new Response<bool>() { Code = Code.Success, Message = Code.Success.Description(), Data = true };
            }
            else
            {
                return new Response<bool>() { Code = Code.Success, Message = "" };
            }
            #endregion 
        }
        #endregion

        #region 扫一扫推送消息
        /// <summary>
        /// 扫一扫回调
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<WXCallbackToSendCouponModel>> WXCallbackToCatManager(CallbackToCatManagerParam param, Article article, string guid)
        {
            var result = new Response<WXCallbackToSendCouponModel>();

            #region 判断参数
            if (param.MallID < 1)
            {
                return new Response<WXCallbackToSendCouponModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            #endregion

            #region 判断数据是否已经存在
            var frozenEntity = await catOptRes.GetByQrID(qrid: param.QrID);
            if (frozenEntity == null)

                if (frozenEntity == null || frozenEntity.Status != GrantStatus.FrozenIn)
                {
                    return new Response<WXCallbackToSendCouponModel>() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
                }
            #endregion            

            #region 取券数据
            // SelCouponRecord selCouponEntity = null;//选择的券数据
            if (frozenEntity == null)
            {
                return new Response<WXCallbackToSendCouponModel>() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
            }

            #endregion

            #region 组装返回数据

            var wxctscm = new WXCallbackToSendCouponModel();
            article.Url = string.Format(article.Url, frozenEntity.ID, guid);
            wxctscm.ArticleList.Add(article);
            result.Code = Enum.Code.Success;
            result.Message = Enum.Code.Success.Description();
            result.Data = wxctscm;

            #endregion 

            return result;
        }
        #endregion

        #region 扫会员卡号二维码或点击确认 跳转到信息确认页面
        /// <summary>
        /// 点击确认输入手机号或会员卡号调用接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<WXCallbackToCatManagerModel>> GetUserWithCoupon(SureCallbackToCatManagerParam param)
        {
            var result = new Response<WXCallbackToCatManagerModel>();
            //返回data数据
            var model = new WXCallbackToCatManagerModel();
            model.MallID = param.MallID;
            model.ID = param.ID;

            #region 判断参数
            if (param.MallID < 1 || param.ID < 1 || string.IsNullOrEmpty(param.CardOrPhone))
            {
                return new Response<WXCallbackToCatManagerModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            #endregion

            #region 通过手机号OR会员卡号查询
            var cardParam = new MallCardGetRequest
            {
                MallID = param.MallID,
            };

            ///如果是手机号 则先通过手机号查询 再查询卡号信息
            if (param.IsMobile)
            {
                #region 如果是手机号 先通过手机号查询然后通过UID再去查卡号相关信息
                var userParam = new UserGetRequest
                {
                    MallID = param.MallID,
                    Mobile = param.CardOrPhone
                };
                //手机号查询用户相关信息
                var cardNoResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request: userParam);
                if (cardNoResult.Code != 1 || cardNoResult == null || cardNoResult.Data == null)
                {
                    cardParam.CardNO = param.CardOrPhone;
                    var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
                    if (cardModel != null && cardModel.Data != null && cardModel.Code == 1)
                    {
                        model.UserCard = cardModel.Data.CardNo;
                        model.UserCardTitle = cardModel.Data.CardTitle;
                        model.UserID = cardModel.Data.UID;
                        //model.UserName = cardModel.Data.UserName;
                        model.UserMobile = cardModel.Data.Mobile;
                    }
                    else
                    {
                        return new Response<WXCallbackToCatManagerModel>() { Code = Code.DataEmpty, Message = "手机号或会员卡号不存在" };
                    }
                }
                else
                {
                    model.UserID = cardNoResult.Data.ID;
                    model.UserName = cardNoResult.Data.NickName;
                    if (!string.IsNullOrEmpty(cardNoResult.Data.UserName))
                    {
                        model.UserName = model.UserName + "(" + cardNoResult.Data.UserName + ")";
                    }
                    model.UserMobile = cardNoResult.Data.Mobile;
                    model.NickName = cardNoResult.Data.NickName;

                    cardParam.UserID = cardNoResult.Data.ID;
                    var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
                    if (cardModel != null && cardModel.Data != null && cardModel.Code == 1)
                    {
                        model.UserCard = cardModel.Data.CardNo;
                        model.UserCardTitle = cardModel.Data.CardTitle;
                    }
                }
                #endregion
            }
            else
            {
                cardParam.CardNO = param.CardOrPhone;
                var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
                if (cardModel != null && cardModel.Code == 1 && cardModel.Data != null)
                {
                    model.UserCard = cardModel.Data.CardNo;
                    model.UserCardTitle = cardModel.Data.CardTitle;
                    model.UserID = cardModel.Data.UID;
                    //model.UserName = cardModel.Data.UserName;
                    //model.UserMobile = cardModel.Data.Mobile;
                    var userParam = new UserGetRequest
                    {
                        MallID = param.MallID,
                        UID = cardModel.Data.UID
                    };
                    //手机号查询用户相关信息
                    var userResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request: userParam);
                    if (userResult != null && userResult.Code == 1 && userResult.Data != null)
                    {
                        model.UserName = userResult.Data.NickName;
                        model.UserMobile = userResult.Data.Mobile;
                        if (!string.IsNullOrEmpty(userResult.Data.UserName))
                        {
                            model.UserName = model.UserName + "(" + userResult.Data.UserName + ")";
                        }
                        model.NickName = userResult.Data.NickName;
                    }
                }
            }
            #endregion

            #region 查询拼接券数据
            var frozenEntity = await catOptRes.GetByID(id: param.ID);
            SelCouponRecord selCouponEntity = null;//选择的券数据
            if (frozenEntity == null)
            {
                return new Response<WXCallbackToCatManagerModel>() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
            }

            #region 券规则
            List<CVRByMallIDAndIDs> ruleList = new List<CVRByMallIDAndIDs>();
            //券规则ID列表
            var cvrIDList = frozenEntity.OptCouponList.Select(o => o.CVRID).ToList();
            if (cvrIDList.Count > 0)
            {
                ruleList = cvrService.GetListByMallIDAndIDs(param.MallID, idList: cvrIDList);
            }
            #endregion

            #region  选择的券
            foreach (var item in frozenEntity.OptCouponList)
            {
                selCouponEntity = new SelCouponRecord();
                var ruleEn = ruleList.Find(x => x.CVRID == item.CVRID);
                if (ruleEn != null)
                {
                    selCouponEntity.CouponDesc = RefDesc(ruleEn);
                    selCouponEntity.CVRName = ruleEn.Name;
                    selCouponEntity.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)ruleEn.Type).ToString());
                }
                selCouponEntity.CVRID = item.CVRID;
                selCouponEntity.PICMID = item.PutID;
                selCouponEntity.PutCount = item.OptCount;
                model.CouponRecordList.Add(selCouponEntity);
            }
            #endregion

            #endregion

            result.Data = model;
            result.Code = Code.Success;
            return result;
        }
        #endregion

        #region 确认发券
        /// <summary>
        /// 确认发券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        //public async Task<Response<Tuple<long, long>>> ConfirmGrant(CatGrantCouponParam param)
        public async Task<Response<CatGrantCouponModel>> SendCoupon(CatGrantCouponParam param)
        {
            var result = new Response<CatGrantCouponModel>();
            var returnModel = new CatGrantCouponModel();
            int failCount = 0; int successCount = 0;
            List<ResetCatPutManager> resetList = new List<ResetCatPutManager>();
            ResetCatPutManager resetCatPutManager = null;

            #region 判断参数
            if (param.MallID < 1 || param.ID < 1 || param.UserID < 1)
            {
                return new Response<CatGrantCouponModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            #endregion

            #region 取券数据
            var frozenEntity = await catOptRes.GetByID(id: param.ID);
            if (frozenEntity == null || frozenEntity.OptCouponList == null || frozenEntity.OptCouponList.Count < 1)
            {
                return new Response<CatGrantCouponModel>() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
            }

            returnModel.FrozenID = param.ID;

            #region 取得规则信息数据
            var cvrList = new List<CVRByMallIDAndIDs>();
            var cvridList = frozenEntity.OptCouponList.Select(o => o.CVRID).ToList();
            if (cvridList.Count > 0)
            {
                cvrList = cvrService.GetListByMallIDAndIDs(param.MallID, idList: cvridList);
            }
            #endregion
            var currentDay = DateTime.Now;
            var plusDay = currentDay.Month + "" + currentDay.Day + "" + currentDay.Hour + "" + currentDay.Minute + "" + currentDay.Second + "" + currentDay.Millisecond;
            var groupNo = GetGroupData(Convert.ToInt64(plusDay));

            #region 定义正确与错误返回列表信息
            var successResultList = new List<ReceiveCouponResult>();
            var faileResultList = new List<ReceiveCouponResult>();
            #endregion

            //把冻结状态改为已发放
            var finEn = await catOptRes.FindAndModifySendStatus(mallId: param.MallID, id: param.ID);
            if (finEn != null)
            {
                #region 冻结状态下
                foreach (var item in frozenEntity.OptCouponList)
                {
                    //成功列表
                    var successResult = new ReceiveCouponResult();
                    var cvrEn = cvrList.Find(x => x.CVRID == item.CVRID);
                    int optcount = 0;
                    int successRuleCount = 0;//该规则信息发放成功的次数

                    #region 多券领取

                    #region V2版发券接口参数拼接
                    var sendParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                    sendParam.ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MallManager; 
                    sendParam.ChangePeople = param.OperatorName;
                    sendParam.ChangePeopleID = param.OperatorID;
                    sendParam.ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.WiXin; 
                    sendParam.IsAllSuccess = false;
                    sendParam.MallID = param.MallID;
                    sendParam.SendShopID = frozenEntity.ShopID;
                    sendParam.SendType = frozenEntity.IsSPMallUser ? Mc.CouponCenter.Enum.OperationMethod.Mall : Mc.CouponCenter.Enum.OperationMethod.Shop;
                    sendParam.ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive;
                    var sendUserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    for (var i = 0; i < item.OptCount; i++)
                    {
                        var sendUser = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo();
                        sendUser.BussinessID = param.ID.ToString();
                        sendUser.CardNo = param.CardNumber;
                        sendUser.Mobile = param.PhoneNumber;
                        sendUser.NickName = param.NickName;
                        sendUser.PICMID = item.PutID;
                        sendUser.TraceID = Mc.Util.GUDIHelper.GetBy16();
                        sendUser.UserID = param.UserID;
                        sendUserList.Add(sendUser);
                    }
                    sendParam.UserList = sendUserList;
                    #endregion

                    #region  多券发放 以及结果记录

                    var sendCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendParam);
                    if (sendCouponResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        #region 多券领取第一步就失败
                        for (var i = 0; i < item.OptCount; i++)
                        {
                            var sendResult = "";
                            int descID = 0;
                            int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误
                            #region 结果
                            switch (sendCouponResult.Code)
                            {
                                #region 结果
                                case Coupon.API.ClientCode.APIClientCode.CouponReceive:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                default:
                                    sendResultID = 6;
                                    sendResult = "服务器错误";
                                    break;
                                    #endregion
                            }
                            #endregion
                            var faileResult = new ReceiveCouponResult();
                            faileResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                            faileResult.Desc = sendResult;
                            faileResult.DescID = descID;
                            faileResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                            faileResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); 
                            faileResult.TotalCount = 1;
                            faileResultList.Add(faileResult);

                            var verName = "";
                            if (cvrEn != null && (int)cvrEn.Verification == (int)VerificationType.MallVerification)
                            {
                                verName = "商场";
                            }
                            else if (cvrEn != null && (int)cvrEn.Verification == (int)VerificationType.ShopVerification)
                            {
                                verName = frozenEntity.OperatName;
                            }

                            await AddReceiveOrder(param.MallID, frozenEntity.ID, cvr: cvrEn, resultDesc: sendCouponResult.Message, userID: param.UserID, guid: param.GUID);
                            await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendGroup: groupNo, sendType: CatSendCouponType.AppointUser, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", vtype: param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: param.IsSPMallUser ? "商场" : param.ShopName, receiveTime: DateTime.Now, guid: "", sendResultID: sendResultID, code: ((int)sendCouponResult.Code) + "", msg: sendCouponResult.Message);
                            optcount++; failCount++;

                        }
                        #endregion 
                    }
                    else
                    {
                        #region 外层成功 
                        var sendItemCouponResult = sendCouponResult.Data;
                        foreach (var itemResult in sendItemCouponResult)
                        {
                            var sendResult = "";
                            int descID = 0;
                            int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误

                            #region 领取结果
                            switch (itemResult.Code)
                            {
                                #region 结果
                                case Coupon.API.ClientCode.APIClientCode.CouponReceive:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                default:
                                    sendResultID = 6;
                                    sendResult = "服务器错误";
                                    break;
                                    #endregion
                            }
                            #endregion
                            #region 增加领取记录
                            if (itemResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                #region 失败
                                var faileResult = new ReceiveCouponResult();
                                faileResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                                faileResult.Desc = sendResult;
                                faileResult.DescID = descID;
                                faileResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                                faileResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString());
                                faileResult.TotalCount = 1;
                                faileResultList.Add(faileResult);

                                var verName = "";
                                if (cvrEn != null && (int)cvrEn.Verification == (int)VerificationType.MallVerification)
                                {
                                    verName = "商场";
                                }
                                else if (cvrEn != null && (int)cvrEn.Verification == (int)VerificationType.ShopVerification)
                                {
                                    verName = frozenEntity.OperatName;
                                }

                                await AddReceiveOrder(param.MallID, frozenEntity.ID, cvr: cvrEn, resultDesc: itemResult.CodeMsg, userID: param.UserID, guid: param.GUID);
                                await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendGroup: groupNo, sendType: CatSendCouponType.AppointUser, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", vtype: param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: param.IsSPMallUser ? "商场" : param.ShopName, receiveTime: DateTime.Now, guid: "", sendResultID: sendResultID, code: ((int)itemResult.Code) + "", msg: itemResult.CodeMsg);
                                optcount++; failCount++;
                                #endregion 
                            }
                            else
                            {
                                #region 成功

                                await AddReceiveOrder(param.MallID, frozenEntity.ID, cvr: cvrEn, resultDesc: itemResult.CodeMsg, userID: param.UserID, guid: param.GUID);

                                await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendGroup: groupNo, sendType: CatSendCouponType.AppointUser, sendDesc: "成功", userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: itemResult.VCode, vtype: param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: param.IsSPMallUser ? "商场" : param.ShopName, receiveTime: DateTime.Now, guid: "", sendResultID: 1, code: ((int)itemResult.Code) + "", msg: itemResult.CodeMsg);
                                successCount++; successRuleCount++;
                                #endregion 
                            }
                            #endregion 
                        }
                        #endregion
                    }
                    #endregion

                    #endregion

                    if (successRuleCount > 0)
                    {
                        successResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                        successResult.Desc = "领取成功";
                        successResult.DescID = 3;
                        successResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                        successResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString());
                        successResult.TotalCount = successRuleCount;
                        successResultList.Add(successResult);
                    }


                    if (optcount > 0)
                    {
                        //发放失败时
                        resetCatPutManager = new ResetCatPutManager();
                        resetCatPutManager.MallID = param.MallID;
                        resetCatPutManager.PutID = item.PutID;
                        resetCatPutManager.ResetCount = optcount;
                        resetList.Add(resetCatPutManager);
                    }
                }
                #endregion 
            }
            else
            {
                #region  非冻结状态下  判断库存是否足够
                var storeEnouchEntity = await StoreIsEnough(frozenEntity);
                if (storeEnouchEntity != null && storeEnouchEntity.ID < 1)
                {
                    return new Response<CatGrantCouponModel>() { Code = Code.StockNotEnough, Message = Code.StockNotEnough.Description() };
                }
                //先把状态变为已发放
                await catOptRes.FindAndModifySendStatus(mallId: param.MallID, id: storeEnouchEntity.ID);
                await catOptRes.ModifySendStatus(mallId: param.MallID, id: frozenEntity.ID);



                foreach (var item in frozenEntity.OptCouponList)
                {
                    int optcount = 0;
                    int successRuleCount = 0;//该规则信息发放成功的次数
                    var successResult = new ReceiveCouponResult();

                    #region 拼接批量发券参数
                    var sendParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                    sendParam.ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MallManager;
                    sendParam.ChangePeople = param.OperatorName;
                    sendParam.ChangePeopleID = param.OperatorID;
                    sendParam.ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.WiXin;
                    sendParam.IsAllSuccess = false;
                    sendParam.MallID = param.MallID;
                    sendParam.SendShopID = storeEnouchEntity.ShopID;
                    sendParam.SendType = storeEnouchEntity.IsSPMallUser ? Mc.CouponCenter.Enum.OperationMethod.Mall : Mc.CouponCenter.Enum.OperationMethod.Shop;
                    sendParam.ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive;
                    var sendUserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    var cvrEn = cvrList.Find(x => x.CVRID == item.CVRID);
                    for (var i = 0; i < item.OptCount; i++)
                    {
                        var sendUser = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo();
                        sendUser.BussinessID = param.ID.ToString();
                        sendUser.CardNo = param.CardNumber;
                        sendUser.Mobile = param.PhoneNumber;
                        sendUser.NickName = param.NickName;
                        sendUser.PICMID = item.PutID;
                        sendUser.TraceID = Mc.Util.GUDIHelper.GetBy16();
                        sendUser.UserID = param.UserID;
                        sendUserList.Add(sendUser);
                    }
                    sendParam.UserList = sendUserList;
                    #endregion

                    #region 发券以及返回结果
                    var sendCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendParam);
                    if (sendCouponResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        var sendResult = "";
                        int descID = 0;
                        int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误                            
                        switch (sendCouponResult.Code)
                        {
                            #region 结果
                            case Coupon.API.ClientCode.APIClientCode.CouponReceive:
                                sendResult = "重复领取";
                                sendResultID = 4;
                                descID = 4;
                                break;
                            case Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure:
                                sendResult = "重复领取";
                                sendResultID = 4;
                                descID = 4;
                                break;
                            case Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage:
                                sendResult = "重复领取";
                                sendResultID = 4;
                                descID = 4;
                                break;
                            case Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure:
                                descID = 5;
                                sendResultID = 5;
                                sendResult = "库存不足";
                                break;
                            case Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage:
                                descID = 5;
                                sendResultID = 5;
                                sendResult = "库存不足";
                                break;
                            case Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                                descID = 5;
                                sendResultID = 5;
                                sendResult = "库存不足";
                                break;
                            default:
                                sendResultID = 6;
                                sendResult = "服务器错误";
                                break;
                                #endregion
                        }
                        var faileResult = new ReceiveCouponResult();
                        faileResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                        faileResult.Desc = sendResult;
                        faileResult.DescID = descID;
                        faileResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                        faileResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString());
                        faileResult.TotalCount = 1;
                        faileResultList.Add(faileResult);

                        var verName = "";
                        if (cvrEn != null && (int)cvrEn.Verification == (int)VerificationType.MallVerification)
                        {
                            verName = "商场";
                        }
                        else if (cvrEn != null && (int)cvrEn.Verification == (int)VerificationType.ShopVerification)
                        {
                            verName = frozenEntity.OperatName;
                        }

                        await AddReceiveOrder(param.MallID, storeEnouchEntity.ID, cvr: cvrEn, resultDesc: sendCouponResult.Message, userID: param.UserID, guid: param.GUID);
                        await Record_Insert(freezeID: storeEnouchEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendGroup: groupNo, sendType: CatSendCouponType.AppointUser, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", vtype: param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: param.IsSPMallUser ? "商场" : param.ShopName, receiveTime: DateTime.Now, guid: "", sendResultID: sendResultID, code: ((int)sendCouponResult.Code) + "", msg: sendCouponResult.Message);
                        optcount++; failCount++;
                    }
                    else
                    {
                        foreach (var sendItemResult in sendCouponResult.Data)
                        {
                            var sendResult = "";
                            int descID = 0;
                            int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误                            
                            switch (sendItemResult.Code)
                            {
                                #region 结果
                                case Coupon.API.ClientCode.APIClientCode.CouponReceive:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                default:
                                    sendResultID = 6;
                                    sendResult = "服务器错误";
                                    break;
                                    #endregion
                            }
                            if (sendItemResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                var faileResult = new ReceiveCouponResult();
                                faileResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                                faileResult.Desc = sendResult;
                                faileResult.DescID = descID;
                                faileResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                                faileResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString());
                                faileResult.TotalCount = 1;
                                faileResultList.Add(faileResult);

                                var verName = "";
                                if (cvrEn != null && (int)cvrEn.Verification == (int)VerificationType.MallVerification)
                                {
                                    verName = "商场";
                                }
                                else if (cvrEn != null && (int)cvrEn.Verification == (int)VerificationType.ShopVerification)
                                {
                                    verName = frozenEntity.OperatName;
                                }

                                await AddReceiveOrder(param.MallID, storeEnouchEntity.ID, cvr: cvrEn, resultDesc: sendItemResult.CodeMsg, userID: param.UserID, guid: param.GUID);
                                await Record_Insert(freezeID: storeEnouchEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendGroup: groupNo, sendType: CatSendCouponType.AppointUser, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", vtype: param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: param.IsSPMallUser ? "商场" : param.ShopName, receiveTime: DateTime.Now, guid: "", sendResultID: sendResultID, code: ((int)sendItemResult.Code) + "", msg: sendItemResult.CodeMsg);
                                optcount++; failCount++;
                            }
                            else
                            {
                                await AddReceiveOrder(param.MallID, storeEnouchEntity.ID, cvr: cvrEn, resultDesc: sendItemResult.CodeMsg, userID: param.UserID, guid: param.GUID);
                                await Record_Insert(freezeID: storeEnouchEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendGroup: groupNo, sendType: CatSendCouponType.AppointUser, sendDesc: "成功", userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: sendItemResult.VCode, vtype: param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: param.IsSPMallUser ? "商场" : param.ShopName, receiveTime: DateTime.Now, guid: "", sendResultID: 1, code: ((int)sendItemResult.Code) + "", msg: sendItemResult.CodeMsg);
                                successCount++; successRuleCount++;
                            }


                            if (successRuleCount > 0)
                            {
                                successResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                                successResult.Desc = "领取成功";
                                successResult.DescID = 3;
                                successResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                                successResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString());
                                successResult.TotalCount = successRuleCount;
                                successResultList.Add(successResult);
                            }
                        }
                    }
                    #endregion


                    if (optcount > 0)
                    {
                        //发放失败时
                        resetCatPutManager = new ResetCatPutManager();
                        resetCatPutManager.MallID = param.MallID;
                        resetCatPutManager.PutID = item.PutID;
                        resetCatPutManager.ResetCount = optcount;
                        resetList.Add(resetCatPutManager);
                    }

                }

                
                #endregion
            }
            #endregion

            #region  回滚发券失败冻结的库存
            if (resetList.Count > 0)
            {
                //发券错误 回滚
                foreach (var item in resetList)
                {
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.ResetCount, isReset: true);
                }
            }
            #endregion

            returnModel.SuccessCount = successCount;
            returnModel.FaileCount = failCount;
            returnModel.SuccessList = successResultList;
            returnModel.FaileList = faileResultList;
            result.Data = returnModel;
            result.Code = Code.Success;
            return result;
        }
        #endregion

        #region 再发一位
        /// <summary>
        /// 再发一位
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<RefFrozenStockModel>> SendCouponAgain(SelResetFrozenStock param)
        {
            var result = new Response<RefFrozenStockModel>();

            #region 参数是否正常
            if (param.ID < 1 || param.MallID < 1)
            {
                return new Response<RefFrozenStockModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            #endregion

            #region 查询数据是否存在
            var selEntity = await catOptRes.GetByID(param.ID);
            if (selEntity == null)
            {
                return new Response<RefFrozenStockModel>() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
            }
            if (selEntity.MallID != param.MallID)
            {
                return new Response<RefFrozenStockModel>() { Code = Code.DataEmpty, Message = "该冻结数据不在此商场" };
            }
            #endregion

            #region 是否长效二维码
            DateTime dayTime = DateTime.Now;
            #region 判断是否是长时效数据
            //获取长时效 
            if (param.IsLongQrCode)
            {
                var days = 1;
                var configEn = await catCouponConfigRep.Get(mallID: param.MallID);
                if (configEn != null)
                {
                    days = configEn.LongDayQRCode == 0 ? 1 : configEn.LongDayQRCode;
                }
                dayTime = Convert.ToDateTime(DateTime.Now.AddDays(days).ToString("yyyy-MM-dd") + " 23:59:59");
            }
            #endregion
            #endregion 

            #region 获取卡券规则信息
            var cvrIDList = selEntity.OptCouponList.Select(o => o.CVRID).ToList();
            var cvrList = new List<CVRByMallIDAndIDs>();
            //如果是长效二维码
            if (cvrIDList.Count > 0)
            {
                cvrList = cvrService.GetListByMallIDAndIDs(param.MallID, idList: cvrIDList);
            }
            #endregion

            #region 库存是否足够
            var selCouponRecordList = new List<SelCouponRecord>();
            SelCouponRecord recordEntity = null;
            CatOptCoupon entity = new CatOptCoupon();
            List<OptCoupon> optCouponList = new List<OptCoupon>();
            OptCoupon optEntity = null;
            List<OptCouponParam> list = new List<OptCouponParam>();
            OptCouponParam optCouponParam = null;
            bool isAllSuccess = true;
            int totalCouponCount = 0;

            #region 冻结库存
            foreach (var item in selEntity.OptCouponList)
            {
                optEntity = new OptCoupon();
                optCouponParam = new OptCouponParam();
                totalCouponCount += item.OptCount;
                var upEntity = await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount);
                if (upEntity == null)
                {
                    isAllSuccess = false;
                    break;
                }
                else
                {
                    #region 如果是长效二维码

                    recordEntity = new SelCouponRecord();
                    var ruleEn = cvrList.Find(x => x.CVRID == item.CVRID);
                    if (ruleEn != null)
                    {
                        recordEntity.CouponDesc = RefDesc(ruleEn);
                        recordEntity.CVRName = ruleEn.Name;
                        recordEntity.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)ruleEn.Type).ToString());
                    }
                    recordEntity.CVRID = item.CVRID;
                    recordEntity.PICMID = item.PutID;
                    recordEntity.PutCount = item.OptCount;
                    selCouponRecordList.Add(recordEntity);

                    #endregion

                    optEntity.CatSendID = item.CatSendID;
                    optEntity.CVRID = upEntity.CardVoucherRuleID;
                    optEntity.MallID = item.MallID;
                    optEntity.PutID = item.PutID;
                    optEntity.OptCount = item.OptCount;
                    optCouponList.Add(optEntity);

                    optCouponParam.CVRID = item.CVRID;
                    optCouponParam.ID = item.CatSendID;
                    optCouponParam.MallID = item.MallID;
                    optCouponParam.OptNumber = item.OptCount;
                    optCouponParam.PICMID = item.PutID;

                    list.Add(optCouponParam);
                }
            }
            #endregion
            #endregion

            if (isAllSuccess)
            {
                #region 冻结成功存储冻结数据
                //添加选择的数据
                entity.MallID = param.MallID;
                entity.OperatName = selEntity.OperatName;
                entity.Operator = selEntity.Operator;
                entity.OperatTime = DateTime.Now;
                entity.OptCouponList = optCouponList;
                entity.OptCouponTotal = totalCouponCount;
                entity.Status = GrantStatus.FrozenIn;
                entity.IsLongQRCode = param.IsLongQrCode;
                entity.IsSPMallUser = param.IsSPMallUser;
                entity.ShopName = selEntity.ShopName;
                entity.ShopID = selEntity.ShopID;
                //获取有效时间(秒)
                var expireSeconds = 0;
                if (!param.IsLongQrCode)
                {
                    expireSeconds = 3 * 24 * 60 * 60; //默认3天
                    entity.EffectiveEndTime = dayTime.AddMinutes(10);
                }
                else
                {
                    entity.EffectiveEndTime = dayTime;
                    var timeSpan = (dayTime - DateTime.Now);
                    expireSeconds = timeSpan.Days * 24 * 60 * 60 + timeSpan.Hours * 60 * 60 + timeSpan.Minutes * 60 + timeSpan.Seconds;
                }
                //调用微信获取二维码
                var request2 = new Mc.OPService.ContractModel.WxQrMapRequest
                {
                    MallID = param.MallID,
                    isTemp = true,
                    ExpireSeconds = expireSeconds,
                    qbt = OPService.Enum.QrBusinessType.CardVoucher_Cat  //待变更
                };
                bool isSuccessQrCode = true;
                var res = OPService.Client.APIClient.GetInstance.GetWxQr(request2);
                if (res.Code == OPService.Code.CodeEnum.Success)
                {
                    var qrData = res.Data;
                    entity.QrID = qrData.QrID;
                    entity.QrString = qrData.QrString;
                }
                else
                {
                    result.Code = Enum.Code.GetWXQrCodeFailure;
                    result.Message = res.Code.Description();
                    isSuccessQrCode = false;
                }
                if (isSuccessQrCode)
                {
                    await catOptRes.Insert_Async(entity: entity);
                    #region 拼接返回数据
                    RefFrozenStockModel refModel = new RefFrozenStockModel();
                    refModel.ID = entity.ID;
                    refModel.MallID = entity.MallID;
                    refModel.QrID = entity.QrID;
                    refModel.QrString = entity.QrString;
                    refModel.CouponRecordList = selCouponRecordList;
                    refModel.QrCodeValidity = dayTime;
                    #endregion
                    #region 如果是长效二维码生成发券记录
                    if (param.IsLongQrCode)
                    {
                        //查询记录是否已经生成过
                        bool isExists = await catSendAsync.IsQrExists(mallid: param.MallID, freezeID: entity.ID);
                        if (!isExists)
                        {
                            var currentDay = DateTime.Now;
                            var plusDay = currentDay.Month + "" + currentDay.Day + "" + currentDay.Hour + "" + currentDay.Minute + "" + currentDay.Second + "" + currentDay.Millisecond;
                            var groupNo = GetGroupData(Convert.ToInt64(plusDay));

                            foreach (var item in selEntity.OptCouponList)
                            {
                                var cvrEn = cvrList.Find(x => x.CVRID == item.CVRID);
                                for (int i = 0; i < item.OptCount; i++)
                                {
                                    await Record_Insert(freezeID: entity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: "", operaID: entity.Operator, operaName: entity.OperatName, sendGroup: groupNo, sendType: CatSendCouponType.LongTermQRCode, sendDesc: "待领取", userCard: "", userPhone: "", vcode: "", vtype: param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: param.IsSPMallUser ? "商场" : param.ShopName, guid: "", receiveTime: DateTime.MinValue, sendResultID: 2);
                                }
                            }
                        }
                    }
                    #endregion
                    return new Response<RefFrozenStockModel>() { Code = Code.Success, Message = Code.Success.Description(), Data = refModel };
                }
                else
                {
                    #region  调用微信失败 回滚冻结数据                    
                    foreach (var item in list)
                    {
                        await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber, isReset: true);
                    }
                    return result;
                    #endregion
                }
                #endregion
            }
            else
            {
                #region 冻结失败回滚数据 库存不足
                foreach (var item in list)
                {
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber, isReset: true);
                }
                #endregion
                return new Response<RefFrozenStockModel>() { Code = Code.StockNotEnough, Message = Code.StockNotEnough.Description() };
            }

        }

        #endregion 

        #region 全部领取
        /// <summary>
        /// 全部领取
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<CatGrantCouponModel>> ReceiveCoupon(CatGrantCouponParam param)
        {
            var result = new Response<CatGrantCouponModel>();
            var returnModel = new CatGrantCouponModel();
            int failCount = 0; int successCount = 0;
            List<ResetCatPutManager> resetList = new List<ResetCatPutManager>();
            ResetCatPutManager resetCatPutManager = null;

            #region 判断参数
            if (param.MallID < 1 || param.ID < 1 || param.UserID < 1 || string.IsNullOrEmpty(param.GUID))
            {
                return new Response<CatGrantCouponModel>() { Code = Code.ParameterError, Message = "服务器错误(01),请联系商场工作人员" };
            }
            #endregion

            #region 查询需要领取的券
            var frozenEntity = await catOptRes.GetByID(id: param.ID);
            if (frozenEntity == null || frozenEntity.OptCouponList == null || frozenEntity.OptCouponList.Count < 1)
            {
                return new Response<CatGrantCouponModel>() { Code = Code.DataEmpty, Message = "服务器错误(02),请联系商场工作人员" };
            }
            #region 数据若已经发放则提示
            if (frozenEntity.IsSend)
            {
                return new Response<CatGrantCouponModel>() { Code = Code.QrCodeIsInvalid, Message = "优惠券已被领取,请联系商场工作人员" };
            }
            #endregion 

            returnModel.FrozenID = param.ID;
            #endregion 
            #region 取得规则信息数据
            var cvrList = new List<CVRByMallIDAndIDs>();
            var cvridList = frozenEntity.OptCouponList.Select(o => o.CVRID).ToList();
            if (cvridList.Count > 0)
            {
                cvrList = cvrService.GetListByMallIDAndIDs(param.MallID, idList: cvridList);
            }
            #endregion
            #region 发券
            #region 获取券组
            var currentDay = DateTime.Now;
            var plusDay = currentDay.Month + "" + currentDay.Day + "" + currentDay.Hour + "" + currentDay.Minute + "" + currentDay.Second + "" + currentDay.Millisecond;
            var groupNo = GetGroupData(Convert.ToInt64(plusDay));
            #endregion 

            var recordList = new List<CatSendCouponRecord>();
            if (frozenEntity.IsLongQRCode)
            {
                recordList = await catSendAsync.GetListByFreezeID(mallID: param.MallID, freezeID: param.ID);
            }

            #region 定义正确与错误返回列表信息
            var successResultList = new List<ReceiveCouponResult>();
            var faileResultList = new List<ReceiveCouponResult>();
            #endregion
            var finEn = await catOptRes.FindAndModifySendStatus(mallId: param.MallID, id: param.ID);
            if (finEn != null)
            {
                #region 冻结状态下
                foreach (var item in frozenEntity.OptCouponList)
                {
                    //成功列表
                    var successResult = new ReceiveCouponResult();
                    var findRecordList = recordList.FindAll(x => x.CardVoucherRuleID == item.CVRID);
                    var cvrEn = cvrList.Find(x => x.CVRID == item.CVRID);
                    int successRuleCount = 0;//该规则信息发放成功的次数
                    int optcount = 0;
                    
                    for (var i = 0; i < item.OptCount; i++)
                    {
                        var recordEn = new CatSendCouponRecord();
                        if (findRecordList != null && findRecordList.Count > i)
                        {
                            recordEn = findRecordList[i];
                        }

                        #region V2版发券接口参数

                        var sendParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                        sendParam.ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MallManager;
                        sendParam.ChangePeople = param.OperatorName;
                        sendParam.ChangePeopleID = param.OperatorID;
                        sendParam.ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.WiXin;
                        sendParam.IsAllSuccess = false;
                        sendParam.MallID = param.MallID;
                        sendParam.SendShopID = frozenEntity.ShopID;
                        sendParam.SendType = frozenEntity.IsSPMallUser ? Mc.CouponCenter.Enum.OperationMethod.Mall : Mc.CouponCenter.Enum.OperationMethod.Shop;
                        sendParam.ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive;
                        var sendUserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                        var sendUser = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo();
                        sendUser.BussinessID = param.ID.ToString();
                        sendUser.CardNo = param.CardNumber;
                        sendUser.Mobile = param.PhoneNumber;
                        sendUser.NickName = param.NickName;
                        sendUser.PICMID = item.PutID;
                        sendUser.TraceID = Mc.Util.GUDIHelper.GetBy16();
                        sendUser.UserID = param.UserID;
                        sendUserList.Add(sendUser);
                        sendParam.UserList = sendUserList;
                        #endregion

                        var sendCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendParam);
                        
                        if (sendCouponResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            #region 失败 
                            var sendResult = "";
                            int descID = 2;
                            int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误
                            #region 结果
                            switch (sendCouponResult.Code)
                            {
                                #region 结果
                                case Coupon.API.ClientCode.APIClientCode.CouponReceive:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                default:
                                    sendResultID = 6;
                                    sendResult = "服务器错误";
                                    break;
                                    #endregion
                            }
                            #endregion
                            await AddReceiveOrder(param.MallID, frozenEntity.ID, cvr: cvrEn, resultDesc: sendCouponResult.Message, userID: param.UserID, guid: param.GUID);
                            var faileResult = new ReceiveCouponResult();
                            faileResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                            faileResult.Desc = sendResult;
                            faileResult.DescID = descID;
                            faileResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                            faileResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString());
                            faileResult.SubTitle = cvrEn == null ? "" : (string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle);
                            faileResult.TotalCount = 1;
                            faileResultList.Add(faileResult);

                            if (recordEn.ID > 0 && frozenEntity.IsLongQRCode)
                            {
                                await catSendAsync.ModifySendRecordOfLongQCode(id: recordEn.ID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", verName: (frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName), guid: param.GUID, type: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, reciveTime: DateTime.Now);
                            }
                            if (!frozenEntity.IsLongQRCode)
                            {
                                await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: frozenEntity.Operator, operaName: frozenEntity.OperatName, sendGroup: groupNo, sendType: CatSendCouponType.QrCode, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", vtype: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName, receiveTime: DateTime.MinValue, guid: param.GUID, sendResultID: sendResultID, code: ((int)sendCouponResult.Code) + "", msg: sendCouponResult.Message);
                            }
                            optcount++; failCount++;
                            #endregion
                        }
                        else
                        {
                            var couponEn = sendCouponResult.Data.FirstOrDefault();
                            if (couponEn.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                #region 失败
                                var sendResult = "";
                                int descID = 2;
                                int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误
                                #region 结果
                                switch (couponEn.Code)
                                {
                                    #region 结果
                                    case Coupon.API.ClientCode.APIClientCode.CouponReceive:
                                        sendResult = "重复领取";
                                        sendResultID = 4;
                                        descID = 4;
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure:
                                        sendResult = "重复领取";
                                        sendResultID = 4;
                                        descID = 4;
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage:
                                        sendResult = "重复领取";
                                        sendResultID = 4;
                                        descID = 4;
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure:
                                        descID = 5;
                                        sendResultID = 5;
                                        sendResult = "库存不足";
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage:
                                        descID = 5;
                                        sendResultID = 5;
                                        sendResult = "库存不足";
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                                        descID = 5;
                                        sendResultID = 5;
                                        sendResult = "库存不足";
                                        break;
                                    default:
                                        sendResultID = 6;
                                        sendResult = "服务器错误";
                                        break;
                                        #endregion
                                }
                                #endregion
                                await AddReceiveOrder(param.MallID, frozenEntity.ID, cvr: cvrEn, resultDesc: sendCouponResult.Message, userID: param.UserID, guid: param.GUID);
                                var faileResult = new ReceiveCouponResult();
                                faileResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                                faileResult.Desc = sendResult;
                                faileResult.DescID = descID;
                                faileResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                                faileResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); ;
                                faileResult.SubTitle = cvrEn == null ? "" : (string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle);
                                faileResult.TotalCount = 1;
                                faileResultList.Add(faileResult);

                                if (recordEn.ID > 0 && frozenEntity.IsLongQRCode)
                                {
                                    await catSendAsync.ModifySendRecordOfLongQCode(id: recordEn.ID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", verName: (frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName), guid: param.GUID, type: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, reciveTime: DateTime.Now);
                                }
                                if (!frozenEntity.IsLongQRCode)
                                {
                                    await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: frozenEntity.Operator, operaName: frozenEntity.OperatName, sendGroup: groupNo, sendType: CatSendCouponType.QrCode, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", vtype: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName, receiveTime: DateTime.MinValue, guid: param.GUID, sendResultID: sendResultID, code: ((int)couponEn.Code) + "", msg: couponEn.CodeMsg);
                                }
                                optcount++; failCount++;
                                #endregion
                            }
                            else
                            {
                                await AddReceiveOrder(param.MallID,frozenEntity.ID, cvr: cvrEn, resultDesc: sendCouponResult.Message, userID: param.UserID, guid: param.GUID);

                                if (recordEn.ID > 0)
                                {
                                    var sendResult = "成功";
                                    if (frozenEntity.IsLongQRCode)
                                    {
                                        await catSendAsync.ModifySendRecordOfLongQCode(id: recordEn.ID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: couponEn.VCode, verName: (frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName), guid: param.GUID, type: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, reciveTime: DateTime.Now);
                                    }
                                }
                                if (!frozenEntity.IsLongQRCode)
                                {
                                    await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: frozenEntity.Operator, operaName: frozenEntity.OperatName, sendGroup: groupNo, sendType: CatSendCouponType.QrCode, sendDesc: "成功", userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: couponEn.VCode, vtype: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName, receiveTime: DateTime.MinValue, guid: param.GUID, sendResultID: 1, code: ((int)couponEn.Code) + "", msg: couponEn.CodeMsg);
                                }
                                successCount++; successRuleCount++;
                            }
                        }
                    }

                    if (successRuleCount > 0)
                    {
                        for (int i = 0; i < successRuleCount; i++)
                        {
                            successResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                            successResult.Desc = "";
                            successResult.DescID = 3;
                            successResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                            successResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); ;
                            successResult.TotalCount = successRuleCount;
                            successResult.SubTitle = cvrEn == null ? "" : (string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle);
                            successResultList.Add(successResult);
                        }
                    }

                    if (optcount > 0)
                    {
                        //发放失败时
                        resetCatPutManager = new ResetCatPutManager();
                        resetCatPutManager.MallID =param.MallID;
                        resetCatPutManager.PutID = item.PutID;
                        resetCatPutManager.ResetCount = optcount;
                        resetList.Add(resetCatPutManager);
                    }
                }
                #endregion 
            }
            else
            {
                #region  非冻结状态下  判断库存是否足够
                var storeEnouchEntity = await StoreIsEnough(frozenEntity);
                if (storeEnouchEntity != null && storeEnouchEntity.ID < 1)
                {
                    return new Response<CatGrantCouponModel>() { Code = Code.StockNotEnough, Message = "优惠券已发完,请联系商场工作人员" };
                }
                await catOptRes.FindAndModifySendStatus(mallId: param.MallID, id: storeEnouchEntity.ID);
                await catOptRes.ModifySendStatus(mallId: param.MallID, id: frozenEntity.ID);

                foreach (var item in frozenEntity.OptCouponList)
                {
                    //成功列表
                    var successResult = new ReceiveCouponResult();
                    var findRecordList = recordList.FindAll(x => x.CardVoucherRuleID == item.CVRID);
                    var cvrEn = cvrList.Find(x => x.CVRID == item.CVRID);
                    int optcount = 0;
                    int successRuleCount = 0;//该规则信息发放成功的次数
                    for (var i = 0; i < item.OptCount; i++)
                    {
                        var recordEn = new CatSendCouponRecord();
                        if (findRecordList != null && findRecordList.Count > i)
                        {
                            recordEn = findRecordList[i];
                        }

                        #region V2版发券接口参数

                        var sendParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                        sendParam.ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MallManager;
                        sendParam.ChangePeople = param.OperatorName;
                        sendParam.ChangePeopleID = param.OperatorID;
                        sendParam.ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.WiXin;
                        sendParam.IsAllSuccess = false;
                        sendParam.MallID = param.MallID;
                        sendParam.SendShopID = storeEnouchEntity.ShopID;
                        sendParam.SendType = storeEnouchEntity.IsSPMallUser ? Mc.CouponCenter.Enum.OperationMethod.Mall : Mc.CouponCenter.Enum.OperationMethod.Shop;
                        sendParam.ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive;
                        var sendUserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                        var sendUser = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo();
                        sendUser.BussinessID = param.ID.ToString();
                        sendUser.CardNo = param.CardNumber;
                        sendUser.Mobile = param.PhoneNumber;
                        sendUser.NickName = param.NickName;
                        sendUser.PICMID = item.PutID;
                        sendUser.TraceID = Mc.Util.GUDIHelper.GetBy16();
                        sendUser.UserID = param.UserID;
                        sendUserList.Add(sendUser);
                        sendParam.UserList = sendUserList;
                        #endregion
                        var sendCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendParam);
                        
                        if (sendCouponResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            await AddReceiveOrder(param.MallID, storeEnouchEntity.ID, cvr: cvrEn, resultDesc: sendCouponResult.Message, userID: param.UserID, guid: param.GUID);

                            var sendResult = "";
                            int descID = 2;
                            int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误
                            switch (sendCouponResult.Code)
                            {
                                #region 结果
                                case Coupon.API.ClientCode.APIClientCode.CouponReceive:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage:
                                    sendResult = "重复领取";
                                    sendResultID = 4;
                                    descID = 4;
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                case Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                                    descID = 5;
                                    sendResultID = 5;
                                    sendResult = "库存不足";
                                    break;
                                default:
                                    sendResultID = 6;
                                    sendResult = "服务器错误";
                                    break;
                                    #endregion
                            }

                            var faileResult = new ReceiveCouponResult();
                            faileResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                            faileResult.Desc = sendResult;
                            faileResult.DescID = descID;
                            faileResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                            faileResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); ;
                            faileResult.TotalCount = 1;
                            faileResult.SubTitle = cvrEn == null ? "" : (string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle);
                            faileResultList.Add(faileResult);

                            if (recordEn.ID > 0 && frozenEntity.IsLongQRCode)
                            {
                                var couponEn = sendCouponResult.Data;
                                await catSendAsync.ModifySendRecordOfLongQCode(id: recordEn.ID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", verName: (frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName), guid: param.GUID, type: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, reciveTime: DateTime.Now);
                            }

                            if (!frozenEntity.IsLongQRCode)
                            {
                                await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: frozenEntity.Operator, operaName: frozenEntity.OperatName, sendGroup: groupNo, sendType: CatSendCouponType.QrCode, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", vtype: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName, receiveTime: DateTime.MinValue, guid: param.GUID,sendResultID:sendResultID,code:((int)sendCouponResult.Code)+"",msg:sendCouponResult.Message);
                            }

                            optcount++; failCount++;
                        }
                        else
                        {
                            var couponEn = sendCouponResult.Data.FirstOrDefault() ;
                            if (couponEn.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                #region 失败
                                await AddReceiveOrder(param.MallID, storeEnouchEntity.ID, cvr: cvrEn, resultDesc: couponEn.CodeMsg, userID: param.UserID, guid: param.GUID);

                                var sendResult = "";
                                int descID = 2;
                                int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误
                                switch (couponEn.Code)
                                {
                                    #region 结果
                                    case Coupon.API.ClientCode.APIClientCode.CouponReceive:
                                        sendResult = "重复领取";
                                        sendResultID = 4;
                                        descID = 4;
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure:
                                        sendResult = "重复领取";
                                        sendResultID = 4;
                                        descID = 4;
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage:
                                        sendResult = "重复领取";
                                        sendResultID = 4;
                                        descID = 4;
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure:
                                        descID = 5;
                                        sendResultID = 5;
                                        sendResult = "库存不足";
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage:
                                        descID = 5;
                                        sendResultID = 5;
                                        sendResult = "库存不足";
                                        break;
                                    case Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                                        descID = 5;
                                        sendResultID = 5;
                                        sendResult = "库存不足";
                                        break;
                                    default:
                                        sendResultID = 6;
                                        sendResult = "服务器错误";
                                        break;
                                        #endregion
                                }

                                var faileResult = new ReceiveCouponResult();
                                faileResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                                faileResult.Desc = sendResult;
                                faileResult.DescID = descID;
                                faileResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                                faileResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); ;
                                faileResult.TotalCount = 1;
                                faileResult.SubTitle = cvrEn == null ? "" : (string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle);
                                faileResultList.Add(faileResult);

                                if (recordEn.ID > 0 && frozenEntity.IsLongQRCode)
                                {
                                    await catSendAsync.ModifySendRecordOfLongQCode(id: recordEn.ID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", verName: (frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName), guid: param.GUID, type: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, reciveTime: DateTime.Now);
                                }

                                if (!frozenEntity.IsLongQRCode)
                                {
                                    await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: frozenEntity.Operator, operaName: frozenEntity.OperatName, sendGroup: groupNo, sendType: CatSendCouponType.QrCode, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: "", vtype: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName, receiveTime: DateTime.MinValue, guid: param.GUID, sendResultID: sendResultID, code: ((int)couponEn.Code) + "", msg: couponEn.CodeMsg);
                                }

                                optcount++; failCount++;

                                #endregion 
                            }
                            else
                            {
                                await AddReceiveOrder(param.MallID, storeEnouchEntity.ID, cvr: cvrEn, resultDesc: sendCouponResult.Message, userID: param.UserID, guid: param.GUID);

                                if (recordEn.ID > 0 && frozenEntity.IsLongQRCode)
                                {
                                    var sendResult = "成功";
                                    await catSendAsync.ModifySendRecordOfLongQCode(id: recordEn.ID, nickName: param.NickName, operaID: param.OperatorID, operaName: param.OperatorName, sendDesc: sendResult, userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: couponEn.VCode, verName: (frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName), guid: param.GUID, type: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, reciveTime: DateTime.Now);
                                }
                                if (!frozenEntity.IsLongQRCode)
                                {
                                    await Record_Insert(freezeID: frozenEntity.ID, sendID: item.CatSendID, cvrID: item.CVRID, cvrName: cvrEn == null ? "" : cvrEn.Name, cvrNo: cvrEn == null ? "" : cvrEn.RuleNo, mallId: param.MallID, nickName: param.NickName, operaID: frozenEntity.Operator, operaName: frozenEntity.OperatName, sendGroup: groupNo, sendType: CatSendCouponType.QrCode, sendDesc: "成功", userCard: param.CardNumber, userPhone: param.PhoneNumber, vcode: couponEn.VCode, vtype: frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification, verName: frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName, receiveTime: DateTime.MinValue, guid: param.GUID, sendResultID: 1, code: ((int)couponEn.Code) + "", msg: couponEn.CodeMsg);
                                }
                                successCount++; successRuleCount++;
                            }
                        }
                    }
                    if (successRuleCount > 0)
                    {
                        for (int i = 0; i < successRuleCount; i++)
                        {
                            successResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                            successResult.Desc = "";
                            successResult.DescID = 3;
                            successResult.TermOfValidity = cvrEn == null ? "" : RefDesc(cvrEn);
                            successResult.Type = cvrEn == null ? CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); ;
                            successResult.TotalCount = successRuleCount;
                            successResult.SubTitle = cvrEn == null ? "" : (string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle);
                            successResultList.Add(successResult);
                        }
                    }
                    if (optcount > 0)
                    {
                        //发放失败时
                        resetCatPutManager = new ResetCatPutManager();
                        resetCatPutManager.MallID = param.MallID;
                        resetCatPutManager.PutID = item.PutID;
                        resetCatPutManager.ResetCount = optcount;
                        resetList.Add(resetCatPutManager);
                    }
                }
                #endregion
            }
            #endregion 
            #region  回滚发券失败冻结的库存
            if (resetList.Count > 0)
            {
                //发券错误 回滚
                foreach (var item in resetList)
                {
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.ResetCount, isReset: true);
                }
            }
            #endregion
            #region 拼接返回值
            returnModel.FaileList = faileResultList;
            returnModel.SuccessList = successResultList;
            returnModel.SuccessCount = successCount;
            returnModel.FaileCount = failCount;
            result.Data = returnModel;
            result.Code = Code.Success;
            #endregion
            return result;

        }

        #endregion 

        #region 收券列表 领取完成
        /// <summary>
        /// 收券列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<WXReceiveListModel>> GetReceiveList_Lapp(WXCallbackToCatManagerParam param)
        {
            var result = new Response<WXReceiveListModel>();

            #region 判断参数
            if (param.MallID < 1 || param.ID < 1)
            {
                return new Response<WXReceiveListModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            #endregion

            #region 查询数据
            var frozenEntity = await catOptRes.GetByID(id: param.ID);
            if (frozenEntity == null || frozenEntity.OptCouponList.Count < 1)
            {
                return new Response<WXReceiveListModel>() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
            }
            #endregion

            #region 取得规则信息数据
            var cvrList = new List<CVRByMallIDAndIDs>();
            var cvridList = frozenEntity.OptCouponList.Select(o => o.CVRID).ToList();
            if (cvridList.Count > 0)
            {
                cvrList = cvrService.GetListByMallIDAndIDs(param.MallID, idList: cvridList);
            }
            #endregion

            #region 拼接返回数据
            var receiveOrderList = await receiveOdAsync.GetList_Async(mallID: param.MallID, userID: 0, freezeID: param.ID);

            WXReceiveListModel receiveModel = new WXReceiveListModel();
            receiveModel.ID = param.ID;
            receiveModel.MallID = param.MallID;
            receiveModel.UserID = param.UID;
            List<RefCouponRecord> list = new List<RefCouponRecord>();
            RefCouponRecord model = null;
            foreach (var item in frozenEntity.OptCouponList)
            {
                var cvrEn = cvrList.Find(x => x.CVRID == item.CVRID);
                if (receiveOrderList != null && receiveOrderList.Count > 0)
                {
                    #region 已经领取
                    receiveModel.IsReceived = true;
                    if (param.UID > 0)
                    {
                        var receiveList = receiveOrderList.FindAll(x => x.UserID == param.UID);
                        foreach (var item1 in receiveList)
                        {
                            model = new RefCouponRecord();
                            model.CouponDesc = RefDesc(cvrEn);
                            model.CVRID = item.CVRID;
                            model.CVRName = cvrEn.Name;
                            model.PICMID = item.PutID;
                            model.PutCount = 1;
                            model.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); ;
                            model.SubTitle = string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle;
                            model.WXReceiveStateDesc = item1.Desc; //领取状态描述
                            list.Add(model);
                        }
                    }
                    else
                    {
                        for (var i = 0; i < item.OptCount; i++)
                        {
                            model = new RefCouponRecord();
                            model.CouponDesc = RefDesc(cvrEn);
                            model.CVRID = item.CVRID;
                            model.CVRName = cvrEn.Name;
                            model.PICMID = item.PutID;
                            model.PutCount = 1;
                            model.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); ;
                            model.SubTitle = string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle;
                            model.WXReceiveStateDesc = "未领取";
                            list.Add(model);
                        }
                    }
                    #endregion
                }
                else
                {
                    #region 未领取
                    receiveModel.IsReceived = false;
                    for (var i = 0; i < item.OptCount; i++)
                    {
                        model = new RefCouponRecord();
                        model.CouponDesc = RefDesc(cvrEn);
                        model.CVRID = item.CVRID;
                        model.CVRName = cvrEn.Name;
                        model.PICMID = item.PutID;
                        model.SubTitle = string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle;
                        model.PutCount = 1;
                        model.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()); ;
                        model.WXReceiveStateDesc = "未领取";
                        list.Add(model);
                    }
                    #endregion 
                }
            }

            receiveModel.RefCouponRecordList = list;
            result.Data = receiveModel;
            result.Code = Code.Success;

            #endregion

            return result;
        }


        #endregion

        #region 返回选择数据列表
        /// <summary>
        /// 返回选择数据列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Response<GetOptCouponListModel>> GetOptCouponList(SelResetFrozenStock param)
        {
            var result = new Response<GetOptCouponListModel>();
            #region 参数是否正常
            if (param.ID < 1 || param.MallID < 1)
            {
                return new Response<GetOptCouponListModel>() { Code = Code.ParameterError, Message = Code.ParameterError.Description() };
            }
            #endregion
            #region 查询数据是否存在
            var findEn = await catOptRes.GetByID(id: param.ID);
            if (findEn == null)
            {
                return new Response<GetOptCouponListModel>() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
            }
            #endregion

            #region 使用类
            GetOptCouponListModel optCouponModel = new GetOptCouponListModel();
            optCouponModel.FreezeID = param.ID;
            List<SelCouponRecord> list = new List<SelCouponRecord>();
            SelCouponRecord selCouponModel = null;
            #endregion

            #region 查询券数据
            var cvrList = new List<CVRByMallIDAndIDs>();
            var cvridList = findEn.OptCouponList.Select(o => o.CVRID).ToList();
            if (cvridList.Count > 0)
            {
                cvrList = cvrService.GetListByMallIDAndIDs(param.MallID, idList: cvridList);
            }
            #endregion

            #region 返回选择数据
            foreach (var item in findEn.OptCouponList)
            {
                var ruleEn = cvrList.Find(x => x.CVRID == item.CVRID);
                selCouponModel = new SelCouponRecord();
                if (ruleEn != null)
                {
                    selCouponModel.CouponDesc = RefDesc(ruleEn);
                    selCouponModel.CVRName = ruleEn.Name;
                    selCouponModel.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)ruleEn.Type).ToString());
                }
                selCouponModel.CVRID = item.CVRID;
                selCouponModel.PICMID = item.PutID;
                selCouponModel.PutCount = item.OptCount;
                list.Add(selCouponModel);
            }
            #endregion 
            optCouponModel.CouponRecordList = list;
            result.Data = optCouponModel;
            result.Code = Code.Success;
            return result;
        }

        #endregion 

        #region 接口内部使用

        #region 增加领券结果订单数据
        /// <summary>
        /// 增加领券结果订单数据
        /// </summary>
        /// <param name="freezeID">冻结表ID</param>
        /// <param name="cvr">规则</param>
        /// <param name="userID">用户ID</param>
        /// <param name="resultDesc">领取结果描述</param>
        /// <param name="isReceived">是否已经领取</param>
        /// <returns></returns>
        private async Task AddReceiveOrder(long mallID, long freezeID, CVRByMallIDAndIDs cvr, string resultDesc, long userID, bool isReceived = true, string guid = "")
        {
            var model = new ReceiveOrder();
            model.CardVoucherRuleID = cvr.CVRID;
            model.Desc = resultDesc;
            model.EffectiveDesc = RefDesc(cvr);
            model.UserID = userID;
            model.FreezeID = freezeID;
            model.IsReceive = isReceived;
            model.MallID = mallID;
            model.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvr.Type).ToString()); ;
            model.GUID = guid;
            await receiveOdAsync.InsertAsync(model);
        }

        #endregion

        #region 判断库存是否足够

        /// <summary>
        /// 判断库存是否足够
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task<CatOptCoupon> StoreIsEnough(CatOptCoupon entity)
        {
            OptCoupon optEntity = null;
            List<OptCoupon> list = new List<OptCoupon>();
            bool isAllSuccess = true;
            #region 冻结库存
            foreach (var item in entity.OptCouponList)
            {
                var upEntity = await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount);
                if (upEntity == null)
                {
                    isAllSuccess = false;
                    break;
                }
                else
                {
                    optEntity = new OptCoupon();
                    optEntity.CVRID = upEntity.CardVoucherRuleID;
                    optEntity.MallID = item.MallID;
                    optEntity.PutID = item.PutID;
                    optEntity.OptCount = item.OptCount;
                    list.Add(item);
                }
            }
            #endregion 
            if (!isAllSuccess)
            {
                #region 冻结失败回滚数据 库存不足
                foreach (var item in list)
                {
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount, isReset: true);
                }
                #endregion
                return new CatOptCoupon();
            }
            else
            {
                CatOptCoupon catOptCoupon = new CatOptCoupon();
                catOptCoupon.EffectiveEndTime = DateTime.Now.AddMinutes(10);
                catOptCoupon.IsLongQRCode = false;
                catOptCoupon.IsSend = false;
                catOptCoupon.IsSPMallUser = entity.IsSPMallUser;
                catOptCoupon.MallID = entity.MallID;
                catOptCoupon.OperatName = entity.OperatName;
                catOptCoupon.Operator = entity.Operator;
                catOptCoupon.OperatTime = DateTime.Now;
                catOptCoupon.OptCouponList = entity.OptCouponList;
                catOptCoupon.OptCouponTotal = entity.OptCouponTotal;
                catOptCoupon.ShopName = entity.ShopName;
                catOptCoupon.ShopID = entity.ShopID;
                catOptCoupon.Status = GrantStatus.FrozenIn;
                await catOptRes.Insert_Async(catOptCoupon);

                return catOptCoupon;
            }
        }

        #endregion 

        #region 查找需要回滚库存的数据
        /// <summary>
        /// 获取需要回滚库存的数据
        /// </summary>
        /// <returns></returns>
        public async Task<CatOptCoupon> GetResetData()
        {
            return await catOptRes.GetResetData();
        }
        #endregion

        #region 查询是否需要解冻的数据
        /// <summary>
        /// 查询是否有需要解冻的数据
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetListCount()
        {
            return await catOptRes.GetListCount();
        }
        #endregion

        #region 新增发券数据
        /// <summary>
        /// 新增发放记录
        /// </summary>
        /// <param name="cvrID">规则ID</param>
        /// <param name="cvrName">规则名称</param>
        /// <param name="cvrNo">规则编号</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="nickName">昵称</param>
        /// <param name="operaID">操作人ID</param>
        /// <param name="operaName">操作人姓名</param>
        /// <param name="sendGroup">组</param>
        /// <param name="sendType">发送类型</param>
        /// <param name="sendDesc">发送接口</param>
        /// <param name="userCard">用户卡号</param>
        /// <param name="userPhone">用户手机号</param>
        /// <param name="vcode">券码</param>
        /// <param name="vtype">类型</param>
        /// <param name="verName">类型名称</param>
        /// <returns></returns>
        private async Task Record_Insert(long freezeID, long sendID, long cvrID, string cvrName, string cvrNo, long mallId, string nickName, long operaID, string operaName, string sendGroup, CatSendCouponType sendType, string sendDesc, string userCard, string userPhone, string vcode, VerificationType vtype, string verName, DateTime receiveTime, string guid = "", int sendResultID = 0, string code = "", string msg = "")
        {
            CatSendCouponRecord model = new CatSendCouponRecord();
            model.FreezeID = freezeID;
            model.CatSendID = sendID;
            model.CardVoucherRuleID = cvrID;
            model.CardVoucherRuleName = cvrName;
            model.CardVoucherRuleNO = cvrNo;
            model.MallID = mallId;
            model.NickName = nickName;
            model.OperateTime = DateTime.Now;
            model.ReceiveTime = receiveTime;
            model.OperatorID = operaID;
            model.OperatorName = operaName;
            model.SendCouponGroup = sendGroup;
            model.SendCouponType = sendType;
            model.SendResult = sendDesc;
            model.SendResultID = sendResultID;
            model.UserCard = userCard;
            model.UserPhone = userPhone;
            model.VCode = vcode;
            model.Verification = vtype;
            model.VerificationName = verName;
            model.GUID = guid;
            model.Code = code;
            model.Msg = msg;
            await catSendAsync.InsertAsync(model);

        }
        #endregion

        #region 发券分组组号

        /// <summary>
        /// 获取分组号码
        /// </summary>
        /// <param name="id"></param>
        /// <param name="baseNum"></param>
        /// <returns></returns>
        private string GetGroupData(long id, int baseNum = 10000000)
        {
            string idStr = id.ToString();
            var beDivided = id / baseNum;
            if (beDivided > 0)
            {
                idStr = (id - (beDivided * baseNum)).ToString();
            }
            var cover = "";
            if (idStr.Length < baseNum.ToString().Length)
            {
                string plusZero = "0";
                for (int i = idStr.Length; i < baseNum.ToString().Length; i++)
                {
                    cover += plusZero;
                }
            }
            return Gethundigit(id) + GetTen(id) + Individual(id) + cover + idStr;
        }

        /// <summary>
        /// 取个位
        /// </summary>
        /// <param name="addCount"></param>
        /// <returns></returns>
        private string Individual(long addCount)
        {
            char startChar = 'A';
            long numb = addCount % 26;
            var getChar = Convert.ToChar(startChar + numb);
            return getChar.ToString();
        }

        /// <summary>
        /// 取十位数量
        /// </summary>
        /// <param name="addCount"></param>
        /// <returns></returns>
        private string GetTen(long addCount)
        {
            long numb = addCount / 26;
            return Individual(numb);
        }

        /// <summary>
        /// 取百位数
        /// </summary>
        /// <param name="addCount"></param>
        /// <returns></returns>
        private string Gethundigit(long addCount)
        {
            long numb = addCount / 676;
            return Individual(numb);
        }
        #endregion

        #region 拼接有效期描述信息
        /// <summary>
        /// 拼接有效期描述信息
        /// </summary>
        /// <param name="cvr"></param>
        /// <returns></returns>

        private string RefDesc(CVRByMallIDAndIDs cvr)
        {
            var desc = "";
            #region 拼接描述
            if (cvr.IndateType== CouponCenter.Enum.IndateType.Fixed)
            {
                desc = cvr.FixedDateBegin.ToString("yyyy.MM.dd") + "-" + cvr.FixedDateEnd.ToString("yyyy.MM.dd");
            }
            else
            {
                if (cvr.DelayEffectiveDays == 0)
                {
                    desc = string.Format("领券后{0}天内有效", cvr.EffectiveDays);
                }
                else
                {
                    desc = string.Format("领券{0}天后起效,{1}天内有效", cvr.DelayEffectiveDays, cvr.EffectiveDays);
                }
            }
            #endregion
            return desc;
        }
        #endregion

        #endregion
    }

    /// <summary>
    /// 发券失败之后修改猫管家的投放表
    /// </summary>
    public class ResetCatPutManager
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 修改数量
        /// </summary>
        public int ResetCount { get; set; }
    }
}
