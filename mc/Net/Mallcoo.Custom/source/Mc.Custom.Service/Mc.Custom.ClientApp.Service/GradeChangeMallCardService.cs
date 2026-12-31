using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Client;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.SHGC;
using Mc.Custom.ClientApp.Service.ContractModel.YDG;
using Mc.Custom.ClientApp.Service.MQBusiness;
using Mc.Custom.ClientApp.Service.MQBusiness.WuYue.CMember;
using Mc.Custom.ClientApp.Service.SyncToTrd;
using Mc.Custom.ClientApp.Service.YuYueTianCheng;
using Mc.Custom.Entity.Upgrade;
using Mc.Mall.Code;
using Mc.MVip.Contract.Param;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service
{
    public abstract class ConsumeMQ
    {
        private static Dictionary<string, ConsumeMQ> InstanceDIc = new Dictionary<string, ConsumeMQ>();
        public abstract Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest);
        public ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();

        public static ConsumeMQ ConsumeMQFactory(string method, string key)
        {
            ConsumeMQ result = null;

            if (!InstanceDIc.ContainsKey(method + key))
            {
                switch (method)
                {
                    case "MQUserChangeStatus":
                        switch (key)
                        {
                            case "YDGUser":
                                result = new YDGUser();
                                break;
                        }
                        break;
                    case "MQGradeChange":
                        switch (key)
                        {
                            case "ChangShaJinMaoCity":
                                result = new ChangShaJinMaoCity();
                                break;
                            case "IXinTianDI":
                                result = new XinTianDI();
                                break;
                            case "UnionPay":
                                result = new UnionPay();
                                break;
                            case "BFC":
                                result = new BFC();
                                break;
                            case "BFCZy":
                                result = new BFCZy();
                                break;
                            case "XYTGH":
                                result = new XYTGH();
                                break;
                            case "SHGCSynch":
                                result = new SHGCSynchGradeChange();
                                break;
                            case "HengTaiGroup":
                                result = new HengTaiGroupMallCardGradeChange();
                                break;
                            case "LDMemberSync":
                                result = new LDMallCardGradeChange();
                                break;
                            case "OneExchange":
                                result = new OneExchangeGradeChange();
                                break;
                            case "ZYDataSync":
                                result = new ZhuoYueGradeChange();
                                break;
                        }
                        break;
                    case "MQOpenOrBindingMallCard":
                        switch (key)
                        {
                            case "XTD":
                                result = new XTD();
                                break;
                            case "BJJRJ":
                                result = new BJJRJ();
                                break;
                            case "FXJT":
                                result = new FXJT();
                                break;
                            case "UnionPay":
                                result = new UnionPayMQOpenOrBindingMallCard();
                                break;
                            case "BFCVip":
                                result = new BFCVip();
                                break;
                            case "BFCZyVip":
                                result = new BFCZyVip();
                                break;
                            case "BFCMemberSync":
                                result = new BFCMemberSync();
                                break;
                            case "XYTGH":
                                result = new XYTGHMQOpenOrBindingMallCard();
                                break;
                            case "WY-CDWH":
                                result = new WY_CDWH();
                                break;
                            case "GardenCity":
                                result = new GardenCity();
                                break;
                            case "NewCityGroup":
                                result = new NewCityGroup();
                                break;
                            case "GyFlowerOrchard":
                                result = new GyFlowerOrchard();
                                break;
                            case "SBSHGC":
                                result = new SBSHGC();
                                break;
                            case "JingDuHome":
                                result = new JingDuHome();
                                break;
                            case "SHGCSynch":
                                result = new SHGCSynchOpenOrBindingMallCard();
                                break;
                            case "FuYuGroup":
                                result = new FuYuGroupOpenOrBindingMallCard();
                                break;
                            case "YuYuan":
                                result = new YuYuanOpenOrBindingMallCard();
                                break;
                            case "WHHL":
                                result = new WHHLOpenOrBindingMallCard();
                                break;
                            case "WYMember":
                                result = new WuYueCMemberOpenOrBindingMallCard();
                                break;
                            case "WS":
                                result = new WSOpenOrBindingMallCard();
                                break;
                            case "HengTaiGroup":
                                result = new HengTaiGroupOpenOrBindingMallCard();
                                break;
                            case "HeJingGroup":
                                result = new HeJingGroupOpenOrBindingMallCard();
                                break;
                            case "YXCGroup":
                                result = new YXCGroupOpenOrBindingMallCard();
                                break;
                            case "OneExchange":
                                result = new OneExchangeOpenOrBindingMallCard();
                                break;
                            case "ZYDataSync":
                                result = new ZhuoYueOpenOrBindingMallCard();
                                break;
                            case "DYCBigScreen":
                                result = new DYCBigScreenOpenOrBindingMallCard();
                                break;
                            case "BetaUserBind":
                                result = new BetaUserBindMallCard();
                                break;
                            case "MinFaBind":
                                result = new MinFaBindMallCard();
                                break;
                            case "CTG":
                                result = new CTGOpenOrBindingMallCard();
                                break;
                            case "YuYueTianCheng":
                                result = new WXYYTCOpenOrBindingMallCard();
                                break;
                            case "CCBUnionMember":
                                result = new CCBUnionMemberOpenOrBindingMallCard();
                                break;
                            case "SyncToTrdFengGao":
                                result = new FengGaoMQOpenOrBindingMallCard();
                                break;
                        }
                        break;
                    case "MQBonusChange":
                        switch (key)
                        {
                            case "UnionPay": //银联支付即会员
                                result = new UnionPayMQBonusChange();
                                break;
                            case "SHGCSynch":
                                result = new SHGCSynchBonusChange();
                                break;
                            case "HengTaiGroup":
                                result = new HengTaiGroupBonusChange();
                                break;
                            case "LDMemberSync":
                                result = new LDGroupBonusChange();
                                break;
                            case "OneExchange":
                                result = new OneExchangeBonusChange();
                                break;
                            case "ZYDataSync":
                                result = new ZhuoYueBonusChange();
                                break;
                            case "YuYueTianCheng":
                                result = new WXYYTCBonusChange();
                                break;
                        }
                        break;
                    case "MQPerfectUserInfo":
                        switch (key)
                        {
                            case "WY-CDWH":
                                result = new WY_CDWHPerfectUserInfo();
                                break;
                            case "GardenCity":
                                result = new GardenCityPerfectUserInfo();
                                break;
                            case "SHGCSynch":
                                result = new SHGCSynchPerfectUserInfo();
                                break;
                            case "BFCZy":
                                result = new BFCZyPerfectUserInfo();
                                break;
                            case "FuYuGroup":
                                result = new FuYuGroupPerfectUserInfo();
                                break;
                            case "HengTaiGroup":
                                result = new HengTaiGroupPerfectUserInfo();
                                break;
                            case "LDMemberSync":
                                result = new LDPerfectUserInfo();
                                break;
                            case "OneExchange":
                                result = new OneExchangePerfectUserInfo();
                                break;
                            case "ZYDataSync":
                                result = new ZhuoYuePerfectUserInfo();
                                break;
                            case "YuYueTianCheng":
                                result = new WXYYTCPerfectUserInfo();
                                break;
                        }
                        break;
                    case "ConsumeBonus":
                        switch (key)
                        {
                            case "SpecialBonusRule":
                                result = new SpecialBonusRule();
                                break;
                            case "SingleConsumptionRule":
                                result = new SingleConsumptionRule();
                                break;
                            case "SHGCSynch":
                                result = new SHGCSynchConsumeBonus();
                                break;
                            case "HengTaiGroup":
                                result = new HengTaiGroupConsumeBonus();
                                break;
                            case "ITCBonusChange":
                                result = new ITCBonusChange();
                                break;
                            case "IFCBonusChange":
                                result = new IFCBonusChange();
                                break;
                            case "CSIFSConBonus":
                                result = new CSIFSConsumeBonus();
                                break;
                            case "LDMemberSync":
                                result = new LDGroupConsumeBonus();
                                break;
                            case "XHJConsumeUpgrade":
                                result = new XHJConsumeUpgrade();
                                break;
                            case "OneExchange":
                                result = new OneExchangeConsumeBonus();
                                break;
                            case "IAPMAIConsumeBonus":
                                result = new IAPMAIConsumeBonus();
                                break;
                            case "ZYDataSync":
                                result = new ZhuoYueConsumeBonus();
                                break;
                            case "FXDataSync":
                                result = new FXConsumeBonus();
                                break;
                            case "MInFaBonusChange":
                                result = new MInFaConsumeBonus();
                                break;
                            case "SyncToTrdYitianHolidayPlaza":
                                result = new SyncToTrdYitianHolidayPlazaConsumeBonus();
                                break;
                            case "SyncToTrdFengGao":
                                result = new SyncToTrdFenggaoConsumeBonus();
                                break;
                        }
                        break;
                    case "MQUserLoginOff":
                        switch (key)
                        {
                            case "WYMember":
                                result = new WuYueCMemberUserLoginOff();
                                break;
                            case "YJHJCMemberUserLoginOff":
                                result = new YJHJCMemberUserLoginOff();
                                break;
                            case "YuYueTianCheng":
                                result = new WXYYTCUserLoginOff();
                                break;
                        }
                        break;
                    case "MQMallCardChangeStatus":
                        switch (key)
                        {
                            case "WYMember":
                                result = new WuYueCMemberMallCardChangeStatus();
                                break;
                            case "YJHJCMemberMallCardChangeStatus":
                                result = new YJHJCMemberMallCardChangeStatus();
                                break;
                        }
                        break;
                    case "MQUserMobileChange":
                        switch (key)
                        {
                            case "DRC":
                                result = new DRCMQUserMobileChange();
                                break;
                            case "HengTaiGroup":
                                result = new HengTaiGroupUserMobileChange();
                                break;
                            case "WuYueGroup":
                                result = new WuYueGroupUserMobileChange();
                                break;
                            case "HLGroup":
                                result = new HengLongGroupUserMobileChange();
                                break;
                        }
                        break;
                    case "MQReturnConsumeBonus":
                        switch (key)
                        {
                            case "HengTaiGroup":
                                result = new HengTaiGroupReturnConsumeBonus();
                                break;
                            case "ZYDataSync":
                                result = new ZhuoYueReturnConsumeBonus();
                                break;
                            case "MinFaReturnConsumeBonus":
                                result = new MinFaReturnConsumeBonus();
                                break;
                            case "SyncToTrdYitianHolidayPlaza":
                                result = new SyncToTrdYitianHolidayPlazaReturnConsumeBonus();
                                break;
                            case "SyncToTrdFengGao":
                                result = new SyncToTrdFenggaoReturnConsumeBonus();
                                break;
                        }
                        break;
                }
                InstanceDIc.Add(method + key, result);
            }
            if (InstanceDIc[method + key] == null)
            {
                throw new NullReferenceException("根据传入的KEY无法实例化ConsumeMQ类");
            }
            return InstanceDIc[method + key];
        }

        protected virtual ContractModel.MQ.MQNoResultResponse ComboResult(params ContractModel.ResponseModel[] responses)
        {
            var res = new MQNoResultResponse();
            foreach (var item in responses)
            {
                if (item.Code != 1)
                {
                    res.Code = item.Code;
                    res.Message = $"{res.Message},{res.Code}:{res.Message}";
                }
            }
            res.Message = res.Message.TrimStart(',');
            return res;
        }
    }

    #region 复星集团
    /// <summary>
    /// 复星集团
    /// </summary>
    public class FXConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 复星集团 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>);
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await ConsumeBonusService.ConsumeBonus_FXGroup(request.Data);
        }
    }
    #endregion
    /// <summary>
    ///  民发集团 消费积分
    /// </summary>
    #region 民发集团
    public class MInFaConsumeBonus : ConsumeMQ
    {  /// <summary>
       ///  民发集团 消费积分
       /// </summary>
       /// <param name="Brequest"></param>
       /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>);
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await MinFaService.ConsumeBonus(request.Data);
        }

    }
    /// <summary>
    ///  民发集团 消费积分
    /// </summary>
    public class MinFaReturnConsumeBonus : ConsumeMQ
    {
        /// <summary>
        ///  民发集团 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQReturnConsumeBonusRequest request = Brequest as MQReturnConsumeBonusRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await MinFaService.ReturnConsumeBonus(request);
        }
    }
    #endregion


    #region 卓越集团

    /// <summary>
    /// 卓越集团 退货退积分
    /// </summary>
    public class ZhuoYueReturnConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 卓越集团 开绑卡
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQReturnConsumeBonusRequest request = Brequest as MQReturnConsumeBonusRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await ReturnConsumeBonusService.ReturnConsumeBonus_ZhuoYueGroup(request);
        }
    }

    /// <summary>
    /// 卓越集团 开绑卡
    /// </summary>
    public class ZhuoYueOpenOrBindingMallCard : ConsumeMQ
    {
        /// <summary>
        /// 卓越集团 开绑卡
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_ZhuoYueGroup(request);
        }
    }

    /// <summary>
    /// 卓越集团 完善资料
    /// </summary>
    public class ZhuoYuePerfectUserInfo : ConsumeMQ
    {
        /// <summary>
        /// 卓越集团 完善资料
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await PerfectUserInfoMallCardService.PerfectUserInfo_ZhuoYueGroup(request);
        }
    }

    /// <summary>
    /// 卓越集团 卡等级变更
    /// </summary>
    public class ZhuoYueGradeChange : ConsumeMQ
    {
        /// <summary>
        /// 卓越集团 卡等级变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQGradeChangeRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await GradeChangeService.GradeChange_ZhuoYueGroup(request);
        }
    }

    /// <summary>
    /// 卓越集团 积分变更
    /// </summary>
    public class ZhuoYueBonusChange : ConsumeMQ
    {
        /// <summary>
        /// 卓越集团 积分变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQBonusChangeRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await BonusChangeService.BonusChange_ZhuoYueGroup(request);
        }
    }

    /// <summary>
    /// 卓越集团 消费积分
    /// </summary>
    public class ZhuoYueConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 卓越集团 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>);
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await ConsumeBonusService.ConsumeBonus_ZhuoYueGroup(request.Data);
        }
    }

    #endregion

    #region 外滩壹号汇
    /// <summary>
    /// 外滩壹号汇 开绑卡
    /// </summary>
    public class OneExchangeOpenOrBindingMallCard : ConsumeMQ
    {
        /// <summary>
        /// 外滩壹号汇 开绑卡
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            if (request == null)
            {
                return new MQOpenOrBindingMallCardResponse();
            }
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_OneExchange(request);
        }
    }

    /// <summary>
    /// 外滩壹号汇 完善资料
    /// </summary>
    public class OneExchangePerfectUserInfo : ConsumeMQ
    {
        /// <summary>
        /// 外滩壹号汇 完善资料
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await PerfectUserInfoMallCardService.PerfectUserInfo_OneExchange(request);
        }
    }

    /// <summary>
    /// 外滩壹号汇 卡等级变更
    /// </summary>
    public class OneExchangeGradeChange : ConsumeMQ
    {
        /// <summary>
        /// 外滩壹号汇 卡等级变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQGradeChangeRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await GradeChangeService.GradeChange_OneExchange(request);
        }
    }

    /// <summary>
    /// 外滩壹号汇 积分变更
    /// </summary>
    public class OneExchangeBonusChange : ConsumeMQ
    {
        /// <summary>
        /// 外滩壹号汇 积分变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQBonusChangeRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await BonusChangeService.BonusChange_OneExchange(request);
        }
    }

    /// <summary>
    /// 外滩壹号汇 消费积分
    /// </summary>
    public class OneExchangeConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 外滩壹号汇 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>);
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await ConsumeBonusService.ConsumeBonus_OneExchange(request.Data);
        }
    }


    /// <summary>
    /// 【iAPM-10238】新鸿基第三方Ai小票识别打通需求
    /// </summary>
    public class IAPMAIConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 外滩壹号汇 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>);
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await XHJService.ConsumeBonus_AIDeal(request.Data);
        }
    }
    #endregion


    #region 无锡 榆樾天成 

    /// <summary>
    /// 无锡榆樾天成 会员同步
    /// </summary>
    public class WXYYTCOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await WXYYTCService.MQOpenOrBindingMallCardAsync(request);
        }
    }

    /// <summary>
    /// 无锡榆樾天成 积分变更
    /// </summary>
    public class WXYYTCBonusChange : ConsumeMQ
    {
        /// <summary>
        /// 无锡榆樾天成 积分变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQBonusChangeRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await WXYYTCService.MQBonusChange(request);
        }
    }

    /// <summary>
    /// 无锡榆樾天成 完善资料
    /// </summary>
    public class WXYYTCPerfectUserInfo : ConsumeMQ
    {
        /// <summary>
        /// 无锡榆樾天成 完善资料
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            return await WXYYTCService.MQPerfectUserInfo(request);
        }
    }

    /// <summary>
    /// 无锡榆樾天成 会员注销
    /// </summary>
    public class WXYYTCUserLoginOff : ConsumeMQ
    {
        /// <summary>
        /// 无锡榆樾天成 会员注销
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQUserLoginOffRequest;
            if (request == null)
            {
                return new MQNoResultResponse();
            }
            var response = await WXYYTCService.MQUserLoginOff(request);
            return response;
        }
    }

    #endregion

    #region abstract，抽象基类

    public abstract class SHGCSynch : ConsumeMQ
    {
        /// <summary>
        /// 积分变更数据同步
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<MVip.Contract.Model.ApiResult<string>> MembersBonusRecordPush(MQBonusChangeModel requestData)
        {

            var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = requestData.MallID,
                UID = requestData.UserID
            });
            var mallCardInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = requestData.MallID, UserID = requestData.UserID });

            MemberPointsSynchRequest memberPointsSynchRequest = new MemberPointsSynchRequest()
            {
                change_member_points = requestData.GetBonus + "",
                channel_code = mallCardInfo.Data.DataSourceStr(),
                pid = "1011",
                trans_type = requestData.BonusActionStr(),
                vip_code = requestData.CardNo,
                vip_phone = userInfo.Data.Mobile,
                vip_uid = requestData.UserID + "",
                change_cause = requestData.Desc,
                change_cause_code = requestData.RefID,
                change_explain = requestData.Desc,
                create_user = "",
                occur_time = requestData.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                outside_id = null,
                vip_channel = "",
                vip_id_number = "",
                vip_id_number_type = "",

            };
            return await ApiResult("MembersBonusRecordPush", requestData.MallID, memberPointsSynchRequest.ToJson());

        }

        /// <summary>
        /// 会员变更信息同步
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<MVip.Contract.Model.ApiResult<string>> MembersInformationPush(long mallid, long UserID, string data_type)
        {
            var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = mallid,
                UID = UserID
            });
            if (userInfo.Code != 1)
            {
                return new MVip.Contract.Model.ApiResult<string>()
                {
                    Code = userInfo.Code,
                    Data = null,
                    Message = userInfo.Message
                };
            }
            var mallCardInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallid, UserID = UserID });
            if (mallCardInfo.Code != 1)
            {
                return new MVip.Contract.Model.ApiResult<string>()
                {
                    Code = mallCardInfo.Code,
                    Data = null,
                    Message = mallCardInfo.Message
                };
            }
            string vip_pict = "";
            if (!string.IsNullOrEmpty(userInfo.Data.Avatar) && !userInfo.Data.Avatar.StartsWith("http"))
            {
                vip_pict = $"http://i1.mallcoo.cn/{userInfo.Data.Avatar.Replace("/", "").Replace("sp_mall", "sp_mall/")}";
            }
            MemberSynchRequest memberSynchRequest = new MemberSynchRequest()
            {
                member_source = "2",
                data_type = data_type,
                current_member_points = mallCardInfo.Data.Bonus + "",
                grade_code = ((int)mallCardInfo.Data.CardLevel) + "",
                outside_id = mallCardInfo.Data.ID,
                pid = "1011",
                sum_amount = mallCardInfo.Data.TotalConsume + "",
                uid = mallCardInfo.Data.CardNo,
                vip_birthday = userInfo.Data.Birthday?.ToString("yyyy-MM-dd"),
                vip_car_no = userInfo.Data.CarNO,
                vip_city = mallCardInfo.Data.CityID + "",
                vip_code = mallCardInfo.Data.CardNo,
                vip_contact_letter = (userInfo.Data.IsPostal_New.HasValue ? userInfo.Data.IsPostal_New.Value : false) ? "1" : "0",
                vip_area = userInfo.Data.AddressDetail()?["Districts"] + "",
                vip_culture = userInfo.Data.EducationStr(),
                vip_duty = userInfo.Data.Business,
                vip_email = userInfo.Data.Email,
                vip_id_number = userInfo.Data.IDNum,
                vip_id_number_type = "0",
                vip_income = userInfo.Data.IncomeStr(),
                vip_manager = null,
                vip_name = userInfo.Data.UserName,
                vip_nickname = userInfo.Data.NickName,
                vip_phone = userInfo.Data.Mobile,
                vip_pict = vip_pict,
                vip_status = mallCardInfo.Data.StatusStr(),
                vip_registration_time = mallCardInfo.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                vip_profession = userInfo.Data.Business,
                vip_province = userInfo.Data.AddressDetail()?["ProvinceID"] + "",
                vip_sex = userInfo.Data.GenderStr(),
                vip_street = "",
                vip_type = "",
                vip_workspace = "",
                vip_year_date = "",
                vip_zip_code = "",
                year_amount = "",
                year_grow_value = "",
                year_qty = "",
                vip_nation = "",
                vip_nationality = "",
                vip_memo = "",
                vip_last_consume_time = "",
                vip_first_consume_time = "",
                vip_effective_date = "",
                vip_electronic_no = mallCardInfo.Data.CardNo,
                vip_channel = "",
                vip_constellation = "",
                vip_contact_wechat = "",
                vip_contact_message = "",
                vip_contact_phone = "",
                channel_code = mallCardInfo.Data.DataSourceStr(),
                vip_contact_address = "",
                vip_contact_email = "",
                vip_blood_type = "",
                vip_charge = "",
                store_code = "",
                sum_grow_value = "",
                sum_member_points = "",
                sum_qty = "",
            };
            return await ApiResult("MembersInformationPush", mallid, memberSynchRequest.ToJson());
        }
        /// <summary>
        /// 会员消费积分同步
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<MVip.Contract.Model.ApiResult<string>> MembersConsumeRecordPush(SubMQConsumeBonus request)
        {

            var ThirdPartyCode = await thirdPartyShopCodeRepo.GetShopIDByshopId(request.MallID, request.ShopID);

            var mallCardInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID });
            MemberConsumePointsSynchRequest memberConsumePointsSynchRequest = new MemberConsumePointsSynchRequest()
            {
                amount = request.Amount + "",
                billno = request.TradeSerialNo,
                discount = "0",
                occur_time = request.TradeTime?.ToString("yyyy-MM-dd HH:mm:ss"),
                pay_amount = request.Amount + "",
                outside_id = null,
                points_amount = "0",
                reality_amount = request.Amount + "",
                shop_code = ThirdPartyCode,
                trans_type = request.BonusActionStr(),
                pid = "1011",
                vip_name = request.UserName,
                member_points = request.Bonus + "",
                pos_billno = request.TradeNo,
                refund_member_points = "",
                pos_cashier = "",
                vip_phone = request.Mobile,
                vip_uid = request.UserID + "",
                grade_code = ((int)mallCardInfo.Data.CardLevel) + "",
            };
            return await ApiResult("MembersConsumeRecordPush", request.MallID, memberConsumePointsSynchRequest.ToJson());
        }
        protected async Task<MVip.Contract.Model.ApiResult<string>> ApiResult(string Method, long mallid, string json)
        {
            return await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                  new AnyParam()
                  {
                      MallID = mallid,
                      Method = Method,
                      Args = new List<string>()
                      {
                          json
                      }
                  })).ConfigureAwait(false);
        }

    }


    public class MQConsumeRequest<T> : Raven.Rpc.IContractModel.RequestModel
    {
        public T Data { get; set; }
    }
    #endregion

    //会员卡升降级事件处理
    #region MQGradeChange
    public class YDGUser : ConsumeMQ
    {
        public async override Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQUserChangeStatusRequest;
            if (request.Data.UpdateStatus == Mall.Enum.Status.Freezed)
            {
                var result = await APIClientV3.GetInstance(HttpClientServiceName.CustomV3).DoPost<FrozenUserRequest, ContractModel.ResponseModel<FrozenUserResponse>>("/YiDiGang/frozenUser", new FrozenUserRequest()
                {
                    MallID = request.Data.MallID,
                    userId = request.Data.UserID
                });
                if (result.Code == 1 && result.Data.bizCode == 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = 1
                    };
                }
                else
                {
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = result.Data.msg
                    };
                }

            }
            return new MQNoResultResponse()
            {
                Code = 1
            };
        }
    }





    /// <summary>
    /// [11230] 金茂览秀城
    /// [11258] 金茂上海J·LIFE
    /// [11255] 金茂北外滩J·LIFE
    /// 会员等级调整后同步给第三方
    /// </summary>
    public class ChangShaJinMaoCity : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQGradeChangeRequest request = Brequest as MQGradeChangeRequest;
            try
            {
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UserID,
                });
                if (user.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = user.Code,
                        Message = user.Message,
                    };
                }
                var cardConfigResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.Data.MallID });
                if (cardConfigResponse.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = user.Code,
                        Message = user.Message,
                    };
                }
                var _GradeUpdator = "admin";
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.Data.MallID,
                    ConfigKey = "JM_GradeUpdator"
                });
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    _GradeUpdator = mallExtentionConfig.Data.ConfigValue;
                }
                var cardConfig = cardConfigResponse.Data.FirstOrDefault(f => f.ID == request.Data.CardTypeAfterID);
                var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                         new MVip.Contract.Param.AnyParam()
                         {
                             MallID = request.Data.MallID,
                             Method = "UpdateMemberGradeInfo",
                             Args = new List<string>()
                             {
                                 request.Data.CardNo,
                                 user.Data.Mobile,
                                 cardConfig.Code,
                                 _GradeUpdator
                             }
                         })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = response.Code, Message = response.Message };

            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 0,
                    Message = ex.Message,
                };
            }
        }
    }
    /// <summary>
    /// 新天地集团
    /// 新天地集团升降级进BI
    /// </summary>
    public class XinTianDI : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQGradeChangeRequest request = Brequest as MQGradeChangeRequest;
            try
            {
                if (request.Data.UserID == 0)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "无此会员信息" };
                }
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.Data.MallID, UID = request.Data.UserID });
                Func<int, string> getGradeType = (o) =>
                {
                    switch (o)
                    {
                        case 0: return "升级";
                        case 1: return "降级";
                        case 2: return "保级";
                    }
                    return "未知";
                };
                Func<GradeChangeType?, string> getGradeChangeType = (o) =>
                {
                    if (o.HasValue)
                    {
                        switch (o)
                        {
                            case GradeChangeType.AutoGrade: return "自动升降级";
                            case GradeChangeType.ManualAdjust: return "手工调整";
                        }
                    }
                    return "未知";
                };
                Dictionary<string, string> eventData = new Dictionary<string, string>()
                {
                    { "time", request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    { "member_card_id",request.Data.CardNo},
                    { "mobile",user.Data.Mobile},
                    { "card_grade_type",getGradeType(request.Data.GradeType)},
                    { "card_type",request.Data?.TitleAfter},
                    { "card_type_before",request.Data?.TitleBefore},
                    { "grade_rule_desc",request.Data.Desc},
                    { "grade_rule_id",request.Data.GradeChangeRuleID.ToString()},
                    { "grade_rule_type",getGradeChangeType(request.Data.GradeChangeType)}
                };
                string unique_id = request.Data.GradeChangeID;
                if (string.IsNullOrEmpty(unique_id))
                {
                    unique_id = eventData.ToJson().MD5Encrypt();
                }
                eventData.Add("unique_id", unique_id);
                var data = new
                {
                    EventType = 502002,
                    EventData = HttpUtility.UrlEncode(eventData.ToJson(), Encoding.UTF8)
                };
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "EventDataImport",
                    Args = new List<string>()
                         {
                           data.ToJson()
                         }
                })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
    }
    public class UnionPay : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQGradeChangeRequest request = Brequest as MQGradeChangeRequest;
            return await UnionPayService.MQGradeChange(request);
        }
    }
    public class BFC : ConsumeMQ
    {
        public async override Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQGradeChangeRequest;
            return await BFCVipService.BFCMQGradeChange(request);
        }
    }
    public class BFCZy : ConsumeMQ
    {
        public async override Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQGradeChangeRequest request = Brequest as MQGradeChangeRequest;
            return await BFCVipService.BFCZyMQGradeChange(request);
        }
    }
    public class XYTGH : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQGradeChangeRequest request = Brequest as MQGradeChangeRequest;
            return await XYTGHService.MQGradeChange(request);
        }
    }
    public class SHGCSynchGradeChange : SHGCSynch
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQGradeChangeRequest request = Brequest as MQGradeChangeRequest;
            var apiresult = await MembersInformationPush(request.Data.MallID, request.Data.UserID, "2");
            return new MQNoResultResponse()
            {
                Code = apiresult.Code,
                Message = apiresult.Message
            };
        }

    }
    #endregion

    //会员开绑卡事件处理
    #region MQOpenOrBindingMallCard 
    public class XTD : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await XTDService.MQOpenOrBindingMallCard(request);
        }
    }

    public class BJJRJ : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await BJJRJService.MQOpenOrBindingMallCard(request.Data);
        }
    }
    public class FXJT : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await FXDCService.MQOpenOrBindingMallCard(request.Data);
        }
    }
    public class UnionPayMQOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await UnionPayService.MQOpenOrBindingMallCard(request);
        }
    }
    public class BFCVip : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            var bfcRes = await BFCVipService.BFCMQOpenOrBindingMallCard(request.Data);
            var sbshgcRes = await SBSHGCMQOpenOrBindingMallCard(request);
            //if (sbshgcRes.Code != 1)
            //{
            //    if (bfcRes.Code == 1)
            //    {
            //        return sbshgcRes;
            //    }
            //    else
            //    {
            //        bfcRes.Message += $",{sbshgcRes.Code}:{sbshgcRes.Message}";
            //    }
            //}
            var res = ComboResult(bfcRes, sbshgcRes);
            return res;
        }
        /// <summary>
        /// 上宾生活广场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<MQOpenOrBindingMallCardResponse> SBSHGCMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            //开卡时间为null的兼容处理 使用当前时间
            if (!request.Data.ApplyTime.HasValue)
            {
                request.Data.ApplyTime = DateTime.Now;
            }
            var result = new MQOpenOrBindingMallCardResponse() { };

            #region 邀请
            //邀请 和 被邀请 发放奖励
            var res = await InviteService.SBSHGCInviteSuccess(new ContractModel.Invite.InvitSuccessRequest()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UID,
                InvitedUID = request.Data.InvitedUID,
                Mobile = request.Data.Mobile,
                UserName = request.Data.UserName,
                CardNo = request.Data.CardNo,
                RefID = request.Data.RefID,
                ApplyTime = request.Data.ApplyTime.Value,
                CreateTime = request.Data.CreateTime,
            });

            //处理返回code，当有多个处理时需注意
            if (res.Code != 1)
            {
                result.Code = res.Code;
            }
            result.Message = res.Message;
            //result.Message += (" | " + res.Message);

            #endregion

            return result;

        }
    }
    public class BFCZyVip : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await BFCVipService.BCFZyMQOpenOrBindingMallCard(request.Data);
        }
    }

    /// <summary>
    /// bfc数据同步
    /// </summary>
    public class BFCMemberSync : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_BFC(request.Data);
        }
    }

    public class BFCZyPerfectUserInfo : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            if (request == null)
            {
                return new MQNoResultResponse { Code = 500, Message = "Brequest as MQPerfectUserInfoRequest" };
            }
            return await BFCVipService.BFCZyPerfectUserInfo(request.Data);
        }
    }

    public class XYTGHMQOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await XYTGHService.MQOpenOrBindingMallCard(request);
        }
    }
    public class WY_CDWH : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await WYService.CDWHWYOpenOrBindingMallCard(request);
        }
    }
    public class GardenCity : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await GardenCityService.MQOpenOrBindingMallCard(request);
        }
    }
    public class NewCityGroup : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await NewCityGroupService.MQOpenOrBindingMallCard(request);
        }
    }
    public class GyFlowerOrchard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_GyFlowerOrchard(request);
        }
    }
    public class SBSHGC : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            var result = new ContractModel.MallCard.MQOpenOrBindingMallCardResponse() { };

            //开卡时间为null的兼容处理 使用当前时间
            if (!request.Data.ApplyTime.HasValue)
            {
                request.Data.ApplyTime = DateTime.Now;
            }

            #region 邀请
            //邀请 和 被邀请 发放奖励
            var res = await InviteService.SBSHGCInviteSuccess(new Mc.Custom.ClientApp.Service.ContractModel.Invite.InvitSuccessRequest()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UID,
                InvitedUID = request.Data.InvitedUID,
                Mobile = request.Data.Mobile,
                UserName = request.Data.UserName,
                CardNo = request.Data.CardNo,
                RefID = request.Data.RefID,
                ApplyTime = request.Data.ApplyTime.Value,
                CreateTime = request.Data.CreateTime,
            });

            //处理返回code，当有多个处理时需注意
            if (res.Code != 1)
            {
                result.Code = res.Code;
            }
            result.Message = res.Message;
            //result.Message += (" | " + res.Message);

            #endregion

            return result;
        }
    }
    public class JingDuHome : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_JingDuHome(request);
        }
    }
    public class WHHLOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            var res = await MemberCardService.QROpenSendGiftByMQOpenAsync(request.Data);
            return res;
        }
    }

    /// <summary>
    /// 会员开绑卡
    /// </summary>
    public class SHGCSynchOpenOrBindingMallCard : SHGCSynch
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            var apiresult = await MembersInformationPush(request.Data.MallID, request.Data.UID, "1");
            return new MQOpenOrBindingMallCardResponse()
            {
                Code = apiresult.Code,
                Message = apiresult.Message
            };
        }

    }

    /// <summary>
    /// 复地同步
    /// </summary>
    public class FuYuGroupOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_FuYuGroup(request);
        }
    }
    /// <summary>
    /// 豫园小电充电宝绑定用户
    /// </summary>
    public class YuYuanOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;

            var taskRes = await Task.WhenAll(YuYuanService.BindXiaoDianMember(request), OpenOrTieCardMallCardService.MQOpenOrBinding_FuYuGroup(request));
            if (taskRes == null || taskRes.Length != 2)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 0,
                    Message = "未知的异常"
                };
            }
            return new MQOpenOrBindingMallCardResponse()
            {
                Code = 0,
                Message = $"小电充电宝=》Code：{taskRes[0].Code},message:{taskRes[0].Message};会员同步=》Code：{taskRes[1].Code},message:{taskRes[1].Message}。",
            };
        }
    }

    /// <summary>
    /// 新城吾悦--大会员开卡同步
    /// </summary>
    public class WuYueCMemberOpenOrBindingMallCard : ConsumeMQ
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQOpenOrBindingMallCardRequest;
            var response = await WuYueCMemberService.wuyue_OpenOrBindingMallCard(request);
            return response;
        }
    }

    /// <summary>
    /// 吾悦集团 手机号变更
    /// </summary>
    public class WuYueGroupUserMobileChange : ConsumeMQ
    {
        /// <summary>
        /// 吾悦集团 手机号变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQUserMobileChangeRequest;
            var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                     new MVip.Contract.Param.AnyParam()
                     {
                         MallID = request.Data.MallID,
                         Method = "WYGroupUpdateMobile",
                         Args = new List<string>()
                         {
                             request.Data.OldMobile,
                             request.Data.NewMobile
                         }
                     })).ConfigureAwait(false);
            return new ContractModel.ResponseModel
            {
                Code = result.Code,
                Message = $"{result.Message}"
            };
        }
    }


    /// <summary>
    /// 恒隆集团 手机号变更
    /// </summary>
    public class HengLongGroupUserMobileChange : ConsumeMQ
    {
        /// <summary>
        /// 恒隆集团 手机号变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {

            try
            {
                var request = Brequest as MQUserMobileChangeRequest;
                //var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                //{
                //    MallID = request.Data.MallID,
                //    UserID = request.Data.UserID
                //});
                //if (mallCard.Code != 1)
                //{
                //    return new MQUserMobileChangeResponse()
                //    {
                //        Code = mallCard.Code,
                //        Message = mallCard.Message
                //    };
                //}
                UpdateMallCardRequest updateMallCard = new UpdateMallCardRequest()
                {
                    UID = request.Data.UserID,
                    MallID = request.Data.MallID,
                    Desc = "变更手机号引起外部编号更新",
                    UpdateDic = new Dictionary<string, string>()
                        {
                            { "RefID", request.Data.NewMobile}
                        }
                };
                var response = await ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(updateMallCard);

                return new ContractModel.ResponseModel
                {
                    Code = response.Code,
                    Message = $"{response.Message}"
                };
            }
            catch (Exception)
            {
                throw;
            }

        }
    }



    /// <summary>
    /// 武商-开绑卡事件
    /// </summary>

    public class WSOpenOrBindingMallCard : ConsumeMQ
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQOpenOrBindingMallCardRequest;
            var response = await WSService.WSOpenOrBindingMallCard(request);
            return response;
        }
    }

    /// <summary>
    /// 大悦城定制大屏实时数据
    /// </summary>
    public class DYCBigScreenOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQOpenOrBindingMallCardRequest;
            await new TrdData.DYCBigScreenService().UpdateNewMemberData(request.Data.MallID, request.Data.CreateTime.Date);
            return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse();
        }
    }

    public class BetaUserBindMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            if (request.Data.BusinessSourceID == 300001 && !string.IsNullOrEmpty(request.Data.BusinessSourceData))
            {
                await TGLService.BetaUserBind(new ContractModel.TGL.BetaUserBindRequest
                {
                    Mallid = request.Data.MallID,
                    FaceID = request.Data.BusinessSourceData
                });
            }
            return new MQOpenOrBindingMallCardResponse { };
        }
    }
    /// <summary>
    /// 民发集团
    /// </summary>
    public class MinFaBindMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            if (request.Data.IsBindCard)
            {
                return new MQOpenOrBindingMallCardResponse
                {
                    Code = 0,
                    Message = "绑卡不操作"
                };
            }
            else
            {
                await MinFaService.MinFaBind(new ContractModel.MinFa.MinFaBindRequest()
                {
                    Mallid = request.Data.MallID,
                    UID = request.Data.UID,
                    Mobile = request.Data.Mobile
                });
                return new MQOpenOrBindingMallCardResponse { };
            }

        }
    }

    /// <summary>
    /// 中旅会员同步
    /// </summary>
    public class CTGOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            CTGService stgService = new CTGService();
            var res = await stgService.MQOpenOrBindingMallCardAsync(request.Data);
            return new MQOpenOrBindingMallCardResponse()
            {
                Code = res.Code,
                Message = res.Message,
            };
        }
    }

    /// <summary>
    /// 建设银行联合会员
    /// </summary>
    public class CCBUnionMemberOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;

            // 查询是否已注册
            var user_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = request.Data.MallID,
                Method = "QueryUnionMember",
                Args = new List<string> { request.Data.MallID.ToString(), request.Data.CardNo, request.Data.Mobile }
            });
            if (user_res.Code == 1 && user_res.Data != null && !user_res.Data.IsSuccess)
            {
                // 注册
                await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.Data.MallID,
                    Method = "CreateUnionMember",
                    Args = new List<string> { request.Data.MallID.ToString(), request.Data.CardNo, request.Data.Mobile }
                });
            }
            // 打标签
            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.Data.MallID,
                ConfigKey = "CCBUnionMemberTag"
            });
            if (mallExtention.Code == 1 && mallExtention.Data != null)
            {
                await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.AddMemberTagRequest
                {
                    MallID = request.Data.MallID,
                    Mobile = request.Data.Mobile,
                    MemberTagIDList = new List<long> { Convert.ToInt64(mallExtention.Data.ConfigValue) }
                });
            }

            return new MQOpenOrBindingMallCardResponse()
            {
                Code = 1,
            };
        }
    }

    #endregion

    //完善会员信息事件处理
    #region MQPerfectUserInfo
    public class WY_CDWHPerfectUserInfo : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            return await WYService.CDWHWYPerfectUserInfo(request);
        }
    }
    public class GardenCityPerfectUserInfo : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            return await GardenCityService.MQPerfectUserInfo(request);
        }

    }

    /// <summary>
    /// 消息订阅 - 完善会员信息
    /// </summary>
    public class SHGCSynchPerfectUserInfo : SHGCSynch
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            var apiresult = await MembersInformationPush(request.Data.MallID, request.Data.UserID, "2");
            return new MQNoResultResponse()
            {
                Code = apiresult.Code,
                Message = apiresult.Message
            };
        }
    }

    /// <summary>
    /// 复地集团完善会员资料
    /// </summary>
    public class FuYuGroupPerfectUserInfo : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            return await PerfectUserInfoMallCardService.FuYuGroupPerfectUserInfo(request);
        }
    }
    #endregion

    //积分变动事件处理
    #region MQBonusChange
    public class UnionPayMQBonusChange : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQBonusChangeRequest request = Brequest as MQBonusChangeRequest;
            return await UnionPayService.MQBonusChange(request);
        }
    }
    /// <summary>
    /// 消息订阅 - 积分变动
    /// </summary>
    public class SHGCSynchBonusChange : SHGCSynch
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQBonusChangeRequest request = Brequest as MQBonusChangeRequest;
            if (request.Data.BonusAction != 1)
            {
                var apiresult = await MembersBonusRecordPush(request.Data);
                return new MQNoResultResponse()
                {
                    Code = apiresult.Code,
                    Message = apiresult.Message
                };
            }
            else
            {
                return new MQNoResultResponse()
                {
                    Code = 1,
                    Message = "当前积分变更类型为消费积分，不做处理"
                };
            }
        }
    }
    #endregion

    //消费积分事件处理
    #region ConsumeBonus
    public class SpecialBonusRule : ConsumeMQ
    {
        private static UpgradeConfigRepo upgradeConfigRepo => RepositoryContainer.Resolve<UpgradeConfigRepo>();
        private static SpecialBonusRecordRepo specialBonusRecordRepo => RepositoryContainer.Resolve<SpecialBonusRecordRepo>();
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            var upgradeConfig = await upgradeConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (upgradeConfig != null && upgradeConfig.SpecialBonusRules != null)
            {
                // 用户信息
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
                {
                    MallID = request.MallID,
                    UID = request.UserID
                });
                if (userRes.Code != 1)
                {
                    return new MQNoResultResponse { };
                }
                var user = userRes.Data;
                if (user.Birthday.HasValue && request.TradeTime.HasValue)
                {
                    if (user.Birthday.Value.Month != request.TradeTime.Value.Month)
                    {
                        return new MQNoResultResponse { Message = "非生日月" };
                    }
                    var year = request.TradeTime.Value.Year;
                    var muti_key = $"{request.MallID}_{request.UserID}_{request.Mobile}";
                    if (await RedisServiceClient.CacheInstance.ExistsAsync(muti_key))
                    {
                        return new MQNoResultResponse { };
                    }
                    await RedisServiceClient.CacheInstance.SetAsync(muti_key, 1, TimeSpan.FromSeconds(5));
                    // 本年度未积分
                    if (!await specialBonusRecordRepo.ExistsAsync(e => e.MallID == request.MallID
                        && e.Year == year && e.Mobile == request.Mobile))
                    {
                        var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                        {
                            MallID = request.MallID,
                            UserID = request.UserID
                        });
                        if (cardRes.Code != 1)
                        {
                            await RedisServiceClient.CacheInstance.RemoveAsync(muti_key);
                            return new MQNoResultResponse { };
                        }
                        var card = cardRes.Data;
                        // 积分规则
                        var birthdayBonusRule = upgradeConfig.SpecialBonusRules.FirstOrDefault(e => e.CardType.ID == card.CardTypeID && e.RuleType == Enum.Upgrade.BonusRuleType.BirthdayBonusRule);
                        if (birthdayBonusRule != null)
                        {
                            // 解决小数的倍率 Multiple = 倍数*100
                            var multiple = (double)birthdayBonusRule.Multiple.GetValue() / (double)100;
                            var bonus = Math.Ceiling(request.BasicConsumeBonus * multiple - request.BasicConsumeBonus);
                            var real_bonus = Math.Min(bonus, birthdayBonusRule.LimitBonus);
                            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                            {
                                Bonus = real_bonus,
                                BonusAction = BonusAction.Manual,
                                BonusTime = DateTime.Now,
                                CreatorID = request.UserID,
                                Creator = request.Mobile,
                                MallID = request.MallID,
                                Reason = birthdayBonusRule.Remark ?? $"{birthdayBonusRule.CardType.Name}会员生日当月第一笔消费双倍积分补充积分",
                                UserID = request.UserID,
                                Cost = 0,
                                Pwd = string.Empty,
                                RefID = $"{request.UserID}_{upgradeConfig.ID}_{request.TradeNo ?? request.TradeSerialNo}_{request.TradeID}_{request.MallID}"
                            });
                            if (res.Code != 1)
                            {
                                await RedisServiceClient.CacheInstance.RemoveAsync(muti_key);
                                return new MQNoResultResponse
                                {
                                    Code = 0,
                                    Message = res.Message
                                };
                            }
                            await specialBonusRecordRepo.InsertAsync(new Mc.Custom.Entity.Upgrade.SpecialBonusRecord
                            {
                                BonusTime = DateTime.Now,
                                CardID = card.RefID,
                                SrcBonus = request.Bonus,
                                CalcBonus = bonus,
                                Bonus = real_bonus,
                                CardNo = card.CardNo,
                                MallID = request.MallID,
                                Mobile = request.Mobile,
                                UID = request.UserID,
                                Year = year,
                                TradeNo = request.TradeNo ?? request.TradeSerialNo
                            });
                        }
                    }
                    await RedisServiceClient.CacheInstance.RemoveAsync(muti_key);
                }
            }
            return new MQNoResultResponse();
        }



        public static async Task<ContractModel.ResponseModel> Execute2(MQConsumeRequest<SubMQConsumeBonus> Brequest)
        {
            var request = Brequest.Data;
            var upgradeConfig = await upgradeConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (upgradeConfig != null && upgradeConfig.SpecialBonusRules != null)
            {
                // 用户信息
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                });
                if (userRes.Code != 1)
                {
                    return new MQNoResultResponse { };
                }
                var user = userRes.Data;
                if (user.Birthday.HasValue && request.TradeTime.HasValue)
                {
                    if (user.Birthday.Value.Month != request.TradeTime.Value.Month)
                    {
                        return new MQNoResultResponse { Message = "非生日月" };
                    }
                    var year = request.TradeTime.Value.Year;
                    var muti_key = $"{request.MallID}_{user.ID}_{request.Mobile}";
                    if (await RedisServiceClient.CacheInstance.ExistsAsync(muti_key))
                    {
                        return new MQNoResultResponse { };
                    }
                    await RedisServiceClient.CacheInstance.SetAsync(muti_key, 1, TimeSpan.FromSeconds(5));
                    // 本年度未积分
                    if (!await specialBonusRecordRepo.ExistsAsync(e => e.MallID == request.MallID
                        && e.Year == year && e.Mobile == request.Mobile))
                    {
                        var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                        {
                            MallID = request.MallID,
                            UserID = user.ID
                        });
                        if (cardRes.Code != 1)
                        {
                            await RedisServiceClient.CacheInstance.RemoveAsync(muti_key);
                            return new MQNoResultResponse { };
                        }
                        var card = cardRes.Data;
                        var GradeRecord = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeRecordAsync(new GetGradeRecordRequest()
                        {
                            UserID = user.ID,
                            MallID = request.MallID
                        });
                        long CardTypeID = card.CardTypeID.Value;
                        if (GradeRecord.Code == 1 && GradeRecord.Data != null && GradeRecord.Data.Count > 0)
                        {
                            if (!(GradeRecord.Data.Count(x => x.CreateTime <= request.TradeTime.Value) <= 0))
                            {
                                CardTypeID = GradeRecord.Data.Where(x => x.CreateTime <= request.TradeTime.Value).OrderBy(x => x.CreateTime).FirstOrDefault().CardTypeBeforeID;
                            }
                        }
                        // 积分规则
                        var birthdayBonusRule = upgradeConfig.SpecialBonusRules.FirstOrDefault(e => e.CardType.ID == CardTypeID && e.RuleType == Enum.Upgrade.BonusRuleType.BirthdayBonusRule);
                        if (birthdayBonusRule != null)
                        {
                            // 解决小数的倍率 Multiple = 倍数*100
                            var multiple = (double)birthdayBonusRule.Multiple.GetValue() / (double)100;
                            var bonus = Math.Ceiling(request.Bonus * multiple - request.Bonus);
                            var real_bonus = Math.Min(bonus, birthdayBonusRule.LimitBonus);
                            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                            {
                                Bonus = real_bonus,
                                BonusAction = BonusAction.Manual,
                                BonusTime = DateTime.Now,
                                CreatorID = user.ID,
                                Creator = request.Mobile,
                                MallID = request.MallID,
                                Reason = birthdayBonusRule.Remark ?? $"{birthdayBonusRule.CardType.Name}会员生日当月第一笔消费双倍积分补充积分",
                                UserID = user.ID,
                                Cost = 0,
                                Pwd = string.Empty,
                                RefID = $"{user.ID}_{upgradeConfig.ID}_{request.TradeNo ?? request.TradeSerialNo}"
                            });
                            if (res.Code != 1)
                            {
                                await RedisServiceClient.CacheInstance.RemoveAsync(muti_key);
                                return new MQNoResultResponse
                                {
                                    Code = 0,
                                    Message = res.Message
                                };
                            }
                            await specialBonusRecordRepo.InsertAsync(new Mc.Custom.Entity.Upgrade.SpecialBonusRecord
                            {
                                BonusTime = DateTime.Now,
                                CardID = card.RefID,
                                SrcBonus = request.Bonus,
                                CalcBonus = bonus,
                                Bonus = real_bonus,
                                CardNo = card.CardNo,
                                MallID = request.MallID,
                                Mobile = request.Mobile,
                                UID = user.ID,
                                Year = year,
                                TradeNo = request.TradeNo ?? request.TradeSerialNo
                            });
                        }
                    }
                    await RedisServiceClient.CacheInstance.RemoveAsync(muti_key);
                }
            }
            return new MQNoResultResponse();
        }
    }


    public class SingleConsumptionRule : ConsumeMQ
    {
        private UpgradeConfigRepo upgradeConfigRepo => RepositoryContainer.Resolve<UpgradeConfigRepo>();
        private MLong_CustomRepostory<Custom_BonusHistory> Custom_BonusHistoryRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<Custom_BonusHistory>>();

        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            var upgradeConfig = await upgradeConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (upgradeConfig != null && upgradeConfig.SingleConsumptionRules != null)
            {
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
                {
                    MallID = request.MallID,
                    UID = request.UserID
                });
                if (userRes.Code != 1)
                {
                    return new MQNoResultResponse { };
                }
                var user = userRes.Data;
                if (!request.TradeTime.HasValue)
                {
                    return new MQNoResultResponse { };
                }
                foreach (var item in upgradeConfig.SingleConsumptionRules.Where(x => x.BeginTime.Value <= request.TradeTime && x.EndTime.Value >= request.TradeTime && x.Shops.Count(k => k.ShopID == request.ShopID) > 0 && x.Amount <= request.Amount))
                {
                    var BonusHistory = await Custom_BonusHistoryRepository.GetListAsync(x => x.MallID == request.MallID && x.BonusTime >= item.BeginTime && x.BonusTime < item.EndTime);
                    if (item.WeekLimit > 0)
                    {
                        int jian = (int)DateTime.Now.DayOfWeek - 1;
                        if (jian < 0)
                        {
                            jian = 7;
                        }
                        var begin = DateTime.Now.AddDays(-jian).Date;
                        var end = begin.AddDays(7);

                        var hisUser = BonusHistory.Where(x => x.BonusTime < begin && x.BonusTime >= item.BeginTime).Select(x => x.UserId).Distinct();
                        var count = BonusHistory.Where(x => x.BonusTime >= begin && x.BonusTime <= end && x.UserId != user.ID).Select(x => x.UserId).Where(x => !hisUser.Contains(x)).Distinct().Count();
                        if (count >= item.WeekLimit)
                        {
                            continue;
                        }
                    }
                    if (item.TotalLimit > 0)
                    {
                        var count = BonusHistory.Where(x => x.UserId != user.ID).Select(x => x.UserId).Distinct().Count();
                        if (count >= item.TotalLimit)
                        {
                            continue;
                        }
                    }

                    var sumBonus = BonusHistory.Where(x => x.UserId == request.UserID).Sum(x => x.Bonus);
                    if (sumBonus <= item.LimitBonus)
                    {
                        var multiple = (double)item.Multiple.GetValue() / (double)100;
                        //获赠积分
                        double bonus = Math.Ceiling(request.Bonus * multiple - request.Bonus);

                        if (item.HasBasics == 1)
                        {
                            if (request.Bonus + bonus > item.LimitBonus)
                            {
                                bonus = item.LimitBonus - sumBonus;
                            }
                        }
                        else
                        {
                            if (bonus > item.LimitBonus)
                            {
                                bonus = item.LimitBonus - sumBonus;
                            }
                        }

                        if (sumBonus + bonus > item.LimitBonus)
                        {
                            bonus = item.LimitBonus - sumBonus;
                        }

                        if (bonus > 0)
                        {
                            string refid = $"{request.UserID}_{upgradeConfig.ID}_XFMKDBJF_{request.TradeNo ?? request.TradeSerialNo}{DateTime.Now.ToString("yyyyMMddHHmmssffff")}";
                            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                            {
                                Bonus = bonus,
                                BonusAction = BonusAction.Manual,
                                BonusTime = DateTime.Now,
                                CreatorID = request.UserID,
                                Creator = request.Mobile,
                                MallID = request.MallID,
                                Reason = $"{request.ShopName}消费门槛多倍积分活动",
                                UserID = request.UserID,
                                Cost = 0,
                                Pwd = string.Empty,
                                RefID = refid
                            });
                            if (res.Code != 1)
                            {
                                return new MQNoResultResponse
                                {
                                    Code = 0,
                                    Message = res.Message
                                };
                            }
                            else
                            {
                                await Custom_BonusHistoryRepository.InsertAsync(new Custom_BonusHistory()
                                {
                                    Bonus = bonus,
                                    BonusTime = DateTime.Now,
                                    MallID = request.MallID,
                                    MallName = request.MallName,
                                    UserId = request.UserID,
                                    UserName = request.UserName,
                                    RefID = refid,
                                    SingleConsumptionId = item.Id,
                                    ConsumeBonus = request.Bonus,
                                    HasBasics = item.HasBasics
                                });
                            }
                        }
                    }
                }
            }

            return new MQNoResultResponse();
        }
    }


    public class SHGCSynchConsumeBonus : SHGCSynch
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            var result = await MembersConsumeRecordPush(request);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = result.Code,
                Message = result.Message
            };
        }
    }

    /// <summary>
    /// 长沙IFS
    /// </summary>
    public class CSIFSConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            var response = await ConsumeBonusService.ConsumeBonus_CSIFS(request);
            return response;
        }
    }

    /// <summary>
    /// 益田假日广场
    /// </summary>
    public class SyncToTrdYitianHolidayPlazaConsumeBonus : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            var response = await (new SyncToTrdYitianHolidayPlazaService()).ConsumeBonusAsync(request);
            return response;
        }
    }
    /// <summary>
    /// 蜂高
    /// </summary>
    public class SyncToTrdFenggaoConsumeBonus : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            var response = await (new SyncToTrdFenggaoService()).ConsumeBonusAsync(request);
            return response;
        }
    }

    #endregion

    //退货退积分
    #region 退货退积分 MQReturnConsumeBonus
    /// <summary>
    ///  深圳益田假日广场 消费积分
    /// </summary>
    public class SyncToTrdYitianHolidayPlazaReturnConsumeBonus : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQReturnConsumeBonusRequest).Data;
            var response = await (new SyncToTrdYitianHolidayPlazaService()).ReturnConsumeBonusAsync(request);
            return response;
        }
    }

    /// <summary>
    /// 蜂高
    /// </summary>
    public class SyncToTrdFenggaoReturnConsumeBonus : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQReturnConsumeBonusRequest).Data;
            var response = await (new SyncToTrdFenggaoService()).ReturnConsumeBonusAsync(request);
            return response;
        }
    }
    #endregion

    #region MQMallCardChangeStatus
    /// <summary>
    /// 
    /// </summary>
    public class WuYueCMemberMallCardChangeStatus : ConsumeMQ
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQMallCardChangeStatusRequest;
            var response = await WuYueCMemberService.wuyue_MallCardChangeStatus(request);
            return response;
        }
    }
    public class YJHJCMemberMallCardChangeStatus : ConsumeMQ
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQMallCardChangeStatusRequest;
            if (request.Data.UpdateStatus == Mall.Enum.Status.Freezed)
            {
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.Data.MallID,
                    ConfigKey = "YJHJStoreCode"
                });
                if (mallExtention.Code != 1)
                {
                    return new ContractModel.ResponseModel() { Code = 0, Message = "未找到配置" };
                }
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    Method = "UnboundIKEADualMember",
                    Args = new List<string>()
                    {
                        mallExtention.Data.ConfigValue,
                        request.Data.CardNo
                    },
                    MallID = request.Data.MallID
                });
                if (result.Code == 1)
                {
                    return new ContractModel.ResponseModel() { Code = 1, Message = "" };
                }
                else
                {
                    return new ContractModel.ResponseModel() { Code = 1, Message = result.Message };
                }
            }
            return new ContractModel.ResponseModel() { Code = 1 };
        }
    }


    #endregion

    #region UserLoginOff
    /// <summary>
    /// 
    /// </summary>
    public class WuYueCMemberUserLoginOff : ConsumeMQ
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQUserLoginOffRequest;
            var response = await WuYueCMemberService.wuyue_UserLoginOff(request);
            return response;
        }
    }

    public class YJHJCMemberUserLoginOff : ConsumeMQ
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQUserLoginOffRequest;
            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.Data.MallID,
                ConfigKey = "YJHJStoreCode"
            });
            if (mallExtention.Code != 1)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "未找到配置" };
            }
            var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                Method = "UnboundIKEADualMember",
                Args = new List<string>()
                    {
                        mallExtention.Data.ConfigValue,
                        request.Data.MallCardNo
                    },
                MallID = request.Data.MallID
            });
            if (result.Code == 1)
            {
                return new ContractModel.ResponseModel() { Code = 1, Message = "" };
            }
            else
            {
                return new ContractModel.ResponseModel() { Code = 1, Message = result.Message };
            }
        }
    }
    #endregion

    #region MQUserMobileChange 
    /// <summary>
    /// 大融城变更手机号订阅
    /// </summary>
    public class DRCMQUserMobileChange : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQUserMobileChangeRequest;
            var response = await DRCService.MQUserMobileChange(request);
            return response;
        }
    }
    #endregion

    #region 恒泰集团
    /// <summary>
    /// 恒泰 开绑卡
    /// </summary>
    public class HengTaiGroupOpenOrBindingMallCard : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 开绑卡
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_HengTaiGroup(request);
        }
    }

    /// <summary>
    /// 恒泰 完善资料
    /// </summary>
    public class HengTaiGroupPerfectUserInfo : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 完善资料
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            return await PerfectUserInfoMallCardService.PerfectUserInfo_HengTaiGroup(request);
        }
    }

    /// <summary>
    /// 恒泰 卡等级变更
    /// </summary>
    public class HengTaiGroupMallCardGradeChange : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 卡等级变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {

            var request = Brequest as MQGradeChangeRequest;
            var response = await GradeChangeService.GradeChange_HengTaiGroup(request);
            return response;
        }
    }

    /// <summary>
    /// 恒泰 手机号变更
    /// </summary>
    public class HengTaiGroupUserMobileChange : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 手机号变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQUserMobileChangeRequest;
            var response = await UserMobileChangeService.UserMobileChange_HengTaiGroup(request);
            return response;
        }
    }

    /// <summary>
    /// 恒泰 积分变更
    /// </summary>
    public class HengTaiGroupBonusChange : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 积分变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQBonusChangeRequest;
            var response = await BonusChangeService.BonusChange_HengTaiGroup(request);
            return response;
        }
    }

    /// <summary>
    /// 恒泰 消费积分
    /// </summary>
    public class HengTaiGroupConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            var response = await ConsumeBonusService.ConsumeBonus_HengTaiGroup(request);
            return response;
        }
    }

    /// <summary>
    /// 恒泰 退货退积分积分
    /// </summary>
    public class HengTaiGroupReturnConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQReturnConsumeBonusRequest request = (Brequest as MQReturnConsumeBonusRequest);
            var response = await ReturnConsumeBonusService.ReturnConsumeBonus_HengTaiGroup(request);
            return response;
        }
    }

    #endregion

    #region ITC处理用户积分
    public class ITCBonusChange : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            return await ItcService.IntegralBonus(request);
        }
    }

    #region  新鸿基任意消费从微信会员升级到绿卡未审核
    /// <summary>
    /// 新鸿基任意消费从微信会员升级到绿卡未审核
    /// </summary>
    public class XHJConsumeUpgrade : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            return await XHJService.ConsumeUpgrade(request);
        }
    }

    #endregion

    #endregion

    #region IFS客服台积分换券
    public class IFCBonusChange : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            await MallCoo.CustomApi.Service.Client.APIClient.GetInstance.IFCConsume(new MallCoo.CustomApi.M.ContractModel.DTO.IFS.MQConsumeBonusRequest()
            {
                Amount = request.Amount,
                AppChannelID = request.AppChannelID,
                AppChannelName = request.AppChannelName,
                BasicConsumeBonus = request.BasicConsumeBonus,
                Bonus = request.Bonus,
                BonusAction = request.BonusAction,
                BusinessSourceData = request.BusinessSourceData,
                BusinessSourceID = request.BusinessSourceID,
                CardNo = request.CardNo,
                CommercialTypeID = request.CommercialTypeID,
                CommercialTypeName = request.CommercialTypeName,
                ConsBonusOrigin = request.ConsBonusOrigin,
                ConsumePhotoList = request.ConsumePhotoList,
                CurrentBonus = request.CurrentBonus,
                Desc = request.Desc,
                DeviceID = request.DeviceID,
                MallID = request.MallID,
                MallName = request.MallName,
                MallType = request.MallType,
                Mobile = request.Mobile,
                Other = request.Other,
                PayType = request.PayType,
                ShopCode = request.ShopCode,
                ShopID = request.ShopID,
                ShopName = request.ShopName,
                TradeID = request.TradeID,
                TradeNo = request.TradeNo,
                TradeSerialNo = request.TradeSerialNo,
                TradeTime = request.TradeTime,
                UserID = request.UserID,
                UserName = request.UserName
            });
            return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }
    }
    #endregion

    #region 绿地会员相关
    /// <summary>
    /// 绿地会员卡级别变更
    /// </summary>
    public class LDMallCardGradeChange : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 卡等级变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQGradeChangeRequest;
            return await PerfectUserInfoMallCardService.PerfectUserInfo_LDGroup(new MQPerfectUserInfoRequest
            {
                Data = new MQPerfectUserInfoModel
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                }
            });
        }
    }

    /// <summary>
    /// 完善资料
    /// </summary>
    public class LDPerfectUserInfo : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 完善资料
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQPerfectUserInfoRequest request = Brequest as MQPerfectUserInfoRequest;
            return await PerfectUserInfoMallCardService.PerfectUserInfo_LDGroup(request);
        }
    }

    /// <summary>
    /// 积分变更
    /// </summary>
    public class LDGroupBonusChange : ConsumeMQ
    {
        /// <summary>
        /// 积分变更
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = Brequest as MQBonusChangeRequest;

            var response = await BonusChangeService.BonusChange_LD(request);
            return response;
        }
    }

    public class LDGroupConsumeBonus : ConsumeMQ
    {
        /// <summary>
        /// 恒泰 消费积分
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            var request = (Brequest as MQConsumeRequest<SubMQConsumeBonus>).Data;
            var response = await ConsumeBonusService.ConsumeBonus_LDGroup(request);
            return response;
        }
    }
    #endregion

    #region 合景集团

    public class HeJingGroupOpenOrBindingMallCard : ConsumeMQ
    {
        /// <summary>
        /// 合景集团 开绑卡
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_HeJingGroup(request);
        }
    }

    #endregion

    #region 漕河泾印象城
    /// <summary>
    /// 漕河泾印象城
    /// </summary>
    public class YXCGroupOpenOrBindingMallCard : ConsumeMQ
    {
        /// <summary>
        /// 漕河泾印象城 开绑卡
        /// </summary>
        /// <param name="Brequest"></param>
        /// <returns></returns>
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            return await new YXCService().MQOpenOrBindingMallCard(request);
        }
    }
    #endregion

    #region 蜂高
    /// <summary>
    /// 蜂高会员同步
    /// </summary>
    public class FengGaoMQOpenOrBindingMallCard : ConsumeMQ
    {
        public override async Task<ContractModel.ResponseModel> Execute(Raven.Rpc.IContractModel.RequestModel Brequest)
        {
            MQOpenOrBindingMallCardRequest request = Brequest as MQOpenOrBindingMallCardRequest;
            CTGService stgService = new CTGService();
            var res = await new Service.SyncToTrd.SyncToTrdFenggaoService().MQOpenOrBindingMallCardAsync(request.Data);
            return res;
        }
    }
    #endregion
}
