using Mc.Coupon.Weixin.API.Repository.WxCoupon;
using Mc.Coupon.Weixin.ContractModel.V1;
using Mc.Coupon.Weixin.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.ContractModel.V1.Coupon.Entity;
using Mc.Coupon.Weixin.ContractModel.V1.Coupon.Model;
using Mc.Coupon.Weixin.Entity.CouponCenter;
using Mc.Coupon.Weixin.Entity.SPMall;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Service.V1;
using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.Code;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.WebApi.MQService.MQ;
using Mc.Coupon.Weixin.WebApi.Repository.CouponCenter;
using Mc.Coupon.Weixin.WebApi.Repository.SPMall;
using Mc.Coupon.Weixin.WebApi.Repository.WxCoupon;
using Mc.Coupon.Weixin.WebApi.Service.V1;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Business.V1
{
    public class CouponBusiness
    {
        #region 服务初始化
        /// <summary>
        /// 微信券接口服务
        /// </summary>
        private static CouponService couponService = new CouponService();
        /// <summary>
        /// 微信券批次接口服务
        /// </summary>
        private static StockService stockService = new StockService();
        /// <summary>
        /// 本地券规则服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();
        /// <summary>
        /// 错误日志服务
        /// </summary>
        private static ErrorLogService errLogService = new ErrorLogService();

        #endregion

        #region 仓储初始化
        /// <summary>
        /// 投放券管理-异步仓储
        /// </summary>
        private PutInCouponManageRepoAsync picmRepAsync => RepositoryContainer.Resolve<PutInCouponManageRepoAsync>();
        /// <summary>
        /// 用户领取券记录-异步仓储
        /// </summary>
        private UserGetCouponRecordRepoAsync ugcrRepAsync => RepositoryContainer.Resolve<UserGetCouponRecordRepoAsync>();

        /// <summary>
        /// 每日领券记录-异步仓储
        /// </summary>
        private EDGetCouponRecordRepoAsync edgcrRepAsync => RepositoryContainer.Resolve<EDGetCouponRecordRepoAsync>();

        /// <summary>
        /// 每人每日领券记录 - 异步仓储
        /// </summary>
        private UserEDGetCouponRecordRepoAsync UserEDGetCouponRecordRep => RepositoryContainer.Resolve<UserEDGetCouponRecordRepoAsync>();

        /// <summary>
        /// 发券成功仓储
        /// </summary>
        private CouponSuccessRepoAsync couponSuccessRepo = RepositoryContainer.Resolve<CouponSuccessRepoAsync>();

        /// <summary>
        /// 接口日志仓储
        /// </summary>
        private WxNotifyLogRepoAsync logRepo = RepositoryContainer.Resolve<WxNotifyLogRepoAsync>();


        /// <summary>
        /// 商户DB
        /// </summary>
        private static ShopRepositoryAsync shopRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ShopRepositoryAsync>(); }
        }

        #endregion

        #region 发券
        /// <summary>
        /// 发放微信代金券（业务层）
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<SendCouponModel>>> SendCouponsAsync(SendCouponParam request)
        {
            var result = new APIResponse<List<SendCouponModel>> { Data = new List<SendCouponModel>() };

            #region 参数验证
            //参数基础验证
            if (request == null || request.MallID <= 0 || request.UserList == null || request.UserList.Count == 0)
            {
                return new APIResponse<List<SendCouponModel>>
                {
                    Code = APIClientCode.ParamError,
                    Message = APIClientCode.ParamError.Description()
                };
            };
            if (request.UserList.Count > 100)
            {
                return new APIResponse<List<SendCouponModel>>
                {
                    Code = APIClientCode.ParamError,
                    Message = APIClientCode.ParamError.Description() + "【单次发券不能超过一百张】"
                };
            };
            if (request.UserList.Where(x => string.IsNullOrWhiteSpace(x.OrderNo) || string.IsNullOrWhiteSpace(x.TraceID) || x.UserID < 1
                || x.PICMID < 1).ToList().Count > 0 || request.ChangeChannel == CouponChangeChannelV2.None || request.ChangePlatform == CouponChangePlatformV2.None)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.Description() + ".01";
                return result;
            }
            #endregion

            #region 获取商场配置
            var certConfig = await CommpnBusiness.GetCertConfig(request.MallID);
            if (certConfig.Code != Code.APIClientCode.Success)
            {
                return new APIResponse<List<SendCouponModel>>
                {
                    Code = certConfig.Code,
                    Message = certConfig.Message
                };
            }
            #endregion

            #region 验证并获取券规则投放数据
            //获取不重复的投放ID
            var picmIDList = request.UserList.Select(x => x.PICMID).Distinct().ToList();
            if (picmIDList == null || picmIDList.Count == 0)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.Description() + "【部分投放ID有问题】";
                return result;
            }
            //获取券规则投放信息
            var picmList = await picmRepAsync.GetAsync(picmIDList);
            //判断投放数据是否正常
            if (picmList == null || picmIDList.Count != picmList.Count)
            {
                result.Code = APIClientCode.ParamError;
                result.Message = result.Code.Description() + "【所有投放ID有问题】";
                return result;
            }
            #endregion

            #region 获取券规则数据
            var ruleIds = picmList.Select(x => x.CardVoucherRuleID).Distinct();
            var cvrList = await cvrService.GetCVRListByIdsAsync(ruleIds);
            if (cvrList == null || cvrList.Count != ruleIds.Count())
            {
                result.Code = APIClientCode.DataError;
                result.Message = result.Code.Description() + "【券规则数据有问题】";
                return result;
            }
            #endregion

            #region 获取用户openid
            if (request.UserList.Any(x => string.IsNullOrWhiteSpace(x.UserRefID)))
            {
                var openidResult = await CommpnBusiness.GetUserOpenIdsAsync(request);
                if (openidResult.Code != APIClientCode.Success)
                {
                    return new APIResponse<List<SendCouponModel>>
                    {
                        Code = openidResult.Code,
                        Message = openidResult.Message
                    };
                }
            }
            #endregion

            #region 循环发券
            foreach (var user in request.UserList)
            {
                if (string.IsNullOrWhiteSpace(user.UserRefID))
                {
                    var model = Mc.Util.ModelConverter.ConvertObject<SendCouponUserInfo, SendCouponModel>(user);
                    model.MallID = request.MallID;
                    model.Code = APIClientCode.PlatformSendFail;
                    model.CodeMsg = "用户OpenID为空";
                    result.Data.Add(model);
                    continue;
                }
                var picm = picmList.FirstOrDefault(x => x.ID == user.PICMID);
                var cvr = cvrList.FirstOrDefault(x => x.ID == picm.CardVoucherRuleID);
                var sendCoupon = await SendCouponAsync(request.MallID, user, certConfig.Data, picm, cvr);
                result.Data.Add(sendCoupon);
            }
            #endregion

            return result;
        }
        /// <summary>
        /// 发券
        /// </summary>
        /// <returns></returns>
        public async Task<SendCouponModel> SendCouponAsync(long mallId, SendCouponUserInfo user, WxCertConfig config, PutInCouponManage picm, CardVoucherRule cvr)
        {
            var result = Mc.Util.ModelConverter.ConvertObject<SendCouponUserInfo, SendCouponModel>(user);
            result.MallID = mallId;
            result.PICMID = picm.ID.ToString();
            result.CVRID = cvr.ID;
            result.Type = CardVoucherType.Vouchers;
            result.EnableTime = cvr.AvailableBeginTime;
            result.OverdueTime = cvr.AvailableEndTime;
            result.ReceiveState = ReceiveState.Receive;
            result.UseState = UseCouponState.Normal;
            result.ShowType = 5;
            //根据OrderNo查询是否已成功发券
            var couponsuccess = await couponSuccessRepo.GetAsync(user.OrderNo);
            if (couponsuccess != null)
            {
                result.Code = APIClientCode.Success;
                result.CodeMsg = result.Code.Description();
                result.VCode = couponsuccess.CouponId;
                return result;
            }

            #region 每日领取限制验证
            //判断是否开启每日无限领取
            if (!picm.IsEDMaxGetInfinite)
            {
                //当未开启每日无限领取时，判断后台设置的每日最多领取数量是否有值
                if (picm.EDMaxGet <= 0)
                {
                    result.Code = APIClientCode.UpdateEDGetFailure;
                    result.CodeMsg = result.Code.Description() + "【后台设置的每日最多领取数量为0】";
                    return result;
                }
            }
            //增加券规则的当日领取数量
            var edgcr = await edgcrRepAsync.UpdateGetCount(picm.ID, picm.EDMaxGet, Mc.Web.Util.Common.GetDaysNumber(), mallId, picm.IsEDMaxGetInfinite);
            if (edgcr == null)
            {
                result.Code = APIClientCode.EDGetInventoryShortage;
                result.CodeMsg = result.Code.Description();
                return result;
            }
            #endregion

            #region 每人领取限制验证
            if (!picm.IsEPMaxGetInfinite)
            {
                //当未开启每人无限领取时，判断后台设置的每人最多领取数量是否有值
                if (picm.EPMaxGet <= 0)
                {
                    result.Code = APIClientCode.UpdateEPGetFailure;
                    result.CodeMsg = result.Code.Description() + "【后台设置的每人最多领取数量为0】";
                    return result;
                }
            }
            //增加券规则的每人领取数量
            var ugcr = await ugcrRepAsync.UpdateUserGetCount(user.UserID, user.PICMID, mallId, picm.EPMaxGet, picm.IsEPMaxGetInfinite);
            if (ugcr == null)
            {
                await RestoreGetCount(mallId, user.UserID, user.PICMID, true);
                result.Code = APIClientCode.UserGetInventoryShortage;
                result.CodeMsg = result.Code.Description();
                return result;
            }
            #endregion

            #region 每人每日领取限制
            //当未开启每人无限领取时，判断后台设置的每人最多领取数量是否有值
            if (picm.IsEPEDMaxGetInfinite.HasValue) //兼容老数据和老的操作
            {
                if (!picm.IsEPEDMaxGetInfinite.Value && picm.EPEDMaxGet <= 0)
                {
                    result.Code = APIClientCode.UpdateEPEDGetFailure;
                    result.CodeMsg = result.Code.Description() + "【后台设置的每人每日最多领取数量为0】";
                    return result;
                }
                //增加券规则的每人领取数量
                var userEDGet = await UserEDGetCouponRecordRep.AddGetCount(mallId, user.PICMID, user.UserID, Mc.Web.Util.Common.GetDaysNumber(), picm.EPEDMaxGet, picm.IsEPEDMaxGetInfinite.Value);
                if (userEDGet == null)
                {
                    await RestoreGetCount(mallId, user.UserID, user.PICMID, true, true);
                    result.Code = APIClientCode.UserEDGetInventoryShortage;
                    result.CodeMsg = result.Code.Description();
                    return result;
                }
            }
            #endregion

            #region 扣除库存
            //扣除库存
            var StoreOverCount = await picmRepAsync.OperatingStoreOverCount(user.PICMID, mallId, -1);
            //判断库存是否扣除成功
            if (StoreOverCount == null) //扣除失败
            {
                await RestoreGetCount(mallId, user.UserID, user.PICMID, true, true, true);
                result.Code = APIClientCode.StockNotEnough;
                result.CodeMsg = result.Code.Description() + "【投放库存扣除失败】";
                return result;
            }
            #endregion

            #region 微信发券
            var wxresult = await couponService.SendCouponAsync(config, user.UserRefID, cvr.RuleNo, CommpnBusiness.ServerMchid, user.OrderNo, mallId, user.UserID);
            #endregion

            #region 失败还原
            //没有拿到couponid就算失败，超时不算失败
            if (wxresult == null || (string.IsNullOrWhiteSpace(wxresult.coupon_id) && wxresult.StatusCode != System.Net.HttpStatusCode.RequestTimeout))
            {
                await RestoreGetCount(mallId, user.UserID, user.PICMID, true, true, true);
                await picmRepAsync.OperatingStoreOverCount(picm.ID, mallId, 1);
                result.Code = APIClientCode.PlatformSendFail;
                result.CodeMsg = result.Code.Description();
                //领取上限异常信息返回
                if (wxresult.code == "RULE_LIMIT")
                {
                    result.Code = APIClientCode.UserGetInventoryShortage;
                    result.CodeMsg = result.Code.Description();
                }
                return result;
            }
            #endregion

            #region 组装发券成功结果
            result.VCode = wxresult.coupon_id;
            result.Code = APIClientCode.Success;
            result.CodeMsg = result.Code.Description();
            #endregion

            #region 记下发券记录
            try
            {
                couponsuccess = new CouponSuccess
                {
                    ID = user.OrderNo,
                    CouponId = wxresult.coupon_id,
                    UserID = user.UserID,
                    OpenId = user.UserRefID,
                    UserName = string.IsNullOrWhiteSpace(user.NickName) ? "用户" : user.NickName,
                    MallID = mallId,
                    MallName = cvr.MallName,
                    StockID = cvr.RuleNo,
                    SendTime = DateTime.Now,
                    Status = WxCouponStatus.SENDED
                };
                await couponSuccessRepo.InsertAsync(couponsuccess, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            catch (Exception)
            {
                //记录失败，触发重复主键，回滚库存
                await RestoreGetCount(mallId, user.UserID, user.PICMID, true, true, true);
                await picmRepAsync.OperatingStoreOverCount(picm.ID, mallId, 1);
            }

            #endregion

            return result;
        }

        #region 领取数量还原（【每日领取数量还原】和【每人领取数量还原】）
        /// <summary>
        /// 领取数量还原（【每日领取数量还原】和【每人领取数量还原】）
        /// </summary>
        /// <param name="param">发券入参</param>
        /// <param name="item">发券入参详情</param>
        /// <param name="RestoreEDGC">是否需要回滚每日领取数量</param>
        /// <param name="RestoreUGCR">是否需要回滚每人领取数量</param>
        /// <param name="restoreUGEDGC">是否需要回滚每人每日领取数量</param>
        /// <returns></returns>
        private async Task RestoreGetCount(long mallID, long userID, long picmID, bool RestoreEDGC = false, bool RestoreUGCR = false, bool restoreUGEDGC = false)
        {
            #region 每日领取数量还原、每人领取数量还原 和 每人每日领取数量还原
            if (RestoreEDGC)
            {
                //回滚每日领取数量
                //不判断 picm.IsEDMaxGetInfinite 是因为即使开启了无限领取，也会在领取时增加领取数量
                await edgcrRepAsync.RestoreCount(picmID, Mc.Web.Util.Common.GetDaysNumber(), mallID);
            }

            if (RestoreUGCR)
            {
                //回滚每人领取数量
                //同上
                await ugcrRepAsync.RestoreCount(picmID, userID, mallID);
            }

            if (restoreUGEDGC)
            {
                //回滚每人每日领取数量
                //同上
                await UserEDGetCouponRecordRep.ReduceGetCount(mallID, picmID, userID, Mc.Web.Util.Common.GetDaysNumber());
            }
            #endregion
        }
        #endregion
        #endregion

        /// <summary>
        /// 查看券详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<InnerCouponDetailModel>> CouponDataSync(InnerCouponDetailParam request)
        {
            #region 参数验证
            //参数基础验证
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.PlatformVCode))
            {
                return new APIResponse<InnerCouponDetailModel>
                {
                    Code = APIClientCode.ParamError,
                    Message = APIClientCode.ParamError.Description()
                };
            };
            #endregion

            #region 获取商场配置
            var certConfig = await CommpnBusiness.GetCertConfig(request.MallID);
            if (certConfig.Code != Code.APIClientCode.Success)
            {
                return new APIResponse<InnerCouponDetailModel>
                {
                    Code = certConfig.Code,
                    Message = certConfig.Message
                };
            }
            #endregion
            //券详情
            var couponDetail = await couponService.GetCouponDetailAsync(certConfig.Data, request.MallID, request.UserID, request.PlatformVCode, request.UserRefID);
            if (couponDetail == null || string.IsNullOrWhiteSpace(couponDetail.coupon_id))
            {
                return new APIResponse<InnerCouponDetailModel>
                {
                    Code = APIClientCode.CouponNull,
                    Message = APIClientCode.CouponNull.Description()
                };
            }

            //券规则（批次）详情
            var ruleDetail = await cvrService.GetRuleByIdAsync(ruleNo: couponDetail.stock_id);

            var detail = new InnerCouponDetailModel();
            //代金券
            detail.Type = CardVoucherType.Vouchers;
            //券名称
            detail.Name = couponDetail.coupon_name;
            //商户核销
            detail.Verification = VerificationType.ShopVerification;
            //删除时间 不传
            detail.DelTime = null;
            //启用时间  = 券可用开始时间
            detail.EnableTime = couponDetail.available_begin_time.ToDateTime();
            //过期时间 = 券可用结束时间
            detail.OverdueTime = couponDetail.available_end_time.ToDateTime();
            //使用状态 = 券详情里微信券的状态   已约定好转换规则
            detail.UseState = (UseCouponState)couponDetail.status.ToEnum(typeof(WxCouponStatus));
            //批次号
            detail.BatchNO = ruleDetail.RuleID;
            //核销商户版本号
            detail.VerifiRuleVersionID = ruleDetail.VersionId;


            //附属规则信息
            detail.InnerCouponAffiliate = new InnerCouponAffiliate_Out();
            //单张成本=单张券面额
            detail.InnerCouponAffiliate.SingleCosts = (double)ruleDetail.CouponAmount / 100;
            //减免金额 = 微信券面额
            detail.InnerCouponAffiliate.ReduceMoney = (double)couponDetail.normal_coupon_information.coupon_amount / 100;
            //抵扣条件 = 使用门槛
            detail.InnerCouponAffiliate.Deductible = (double)couponDetail.normal_coupon_information.transaction_minimum / 100;

            //固定有效期类别
            detail.InnerCouponAffiliate.IndateType = IndateType.Fixed;
            //有效期开始 = 券规则可用开始时间
            detail.InnerCouponAffiliate.FixedDateBegin = ruleDetail.AvailableBeginTime;
            //有效期结束 = 券规则可用结束时间
            detail.InnerCouponAffiliate.FixedDateEnd = ruleDetail.AvailableEndTime;
            //商户核销
            detail.InnerCouponAffiliate.Verification = VerificationType.ShopVerification;
            //参与核销的商户
            detail.InnerCouponAffiliate.JoinShopList = ruleDetail.JoinShopList;
            //参与核销的商场
            detail.InnerCouponAffiliate.JoinMallIDList = new List<long> { ruleDetail.MallID };
            ////展示类型与券中心约定传5
            //detail.InnerCouponAffiliate.ShowType = 5;
            //展示类型传0隐藏
            detail.InnerCouponAffiliate.ShowType = 0;
            //使用须知=使用说明
            detail.InnerCouponAffiliate.UseDesc = "当订单全额退款后，如此时券仍在有效期内，将原路退回用户券包，因为与微信数据同步的原因，此时该券可能仍显示\"已使用\"，但并不影响该券在下次支付时的正常使用。<br />" + couponDetail.description;
            //微信券全业务支持
            detail.InnerCouponAffiliate.IsAllApplyBusiness = true;
            detail.InnerCouponAffiliate.IsPwdForVerify = false;

            detail.InnerCouponAffiliate.PartTimeList = new List<int> { };

            detail.InnerCouponAffiliate.UseButton = new UseButton { UseButtonName = "去使用", UseButtonType = UseButtonType.CustomUrl, UseButtonUrl = "" };

            detail.InnerCouponAffiliate.Desc = string.Empty;
            detail.InnerCouponAffiliate.Subtitle = string.Empty;
            detail.InnerCouponAffiliate.Color = string.Empty;
            detail.InnerCouponAffiliate.DiscountAmount = null;
            detail.InnerCouponAffiliate.CoverImage = string.Empty;
            detail.InnerCouponAffiliate.GraphicDescList = null;
            detail.InnerCouponAffiliate.ConsumerHotline = null;

            detail.InnerCouponAffiliate.IsShareLQLink = null;

            detail.InnerCouponAffiliate.OperationTips = "使用微信支付买单时自动抵扣";
            detail.InnerCouponAffiliate.MallLogo = ruleDetail.MallLogo;

            detail.InnerCouponAffiliate.ExchangeInfo = string.Empty;
            detail.InnerCouponAffiliate.YouHuiInfo = string.Empty;
            detail.InnerCouponAffiliate.Subsidy = null;
            detail.InnerCouponAffiliate.DPTList = new List<DailyPartTime>();
            detail.InnerCouponAffiliate.ApplyChannelList = null;

            //是否无资金流字段备注
            detail.InnerCouponAffiliate.Remark1 = new RemarkNode();
            detail.InnerCouponAffiliate.Remark1.OriginalName = "no_cash";
            detail.InnerCouponAffiliate.Remark1.OriginalValue = couponDetail.no_cash.ToString();

            //是否单品优惠字段备注
            detail.InnerCouponAffiliate.Remark2 = new RemarkNode();
            detail.InnerCouponAffiliate.Remark2.OriginalName = "singleitem";
            detail.InnerCouponAffiliate.Remark2.OriginalValue = couponDetail.singleitem.ToString();


            return new APIResponse<InnerCouponDetailModel>
            {
                Code = APIClientCode.Success,
                Data = detail
            };

        }

        /// <summary>
        /// 设置微信回调地址
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="notifyUrl"></param>
        /// <returns></returns>
        public async Task<APIResponse> SetNotifyUrl(string notifyUrl)
        {
            #region 获取商场配置
            var certConfig = await CommpnBusiness.GetCertConfig();
            if (certConfig.Code != Code.APIClientCode.Success)
            {
                return new APIResponse
                {
                    Code = certConfig.Code,
                    Message = certConfig.Message
                };
            }
            #endregion
            await couponService.SetNotifyUrl(certConfig.Data, notifyUrl);

            return new APIResponse
            {
                Code = APIClientCode.Success
            };
        }

        public async Task<bool> Notify(WxNotify notify)
        {
            //记录日志
            var log = await logRepo.RequestLog("/", "POST", JsonConvert.SerializeObject(notify), "回调信息", WxApiType.Notify);
            try
            {
                //解密
                notify.resource.decodeResult = AesGcm.AesGcmDecrypt(CommpnBusiness.ServerAPIV3, notify.resource.ciphertext, notify.resource.associated_data, notify.resource.nonce);

                //解析实体
                var couponNotify = JsonConvert.DeserializeObject<CouponNotify>(notify.resource.decodeResult);

                //记录解密成功后的结果
                log.StockID = couponNotify.stock_id;
                log.CouponID = couponNotify.coupon_id;
                await logRepo.SuccessLog(log, notify.resource.decodeResult);

                //新增核销通知第三方任务
                await UseNoticeService.GetInstance.AddUseNoticeTask(couponNotify.stock_id, couponNotify.coupon_id, notify.resource.decodeResult);

                //获取本地存储的券信息
                var couponSuccessDetail = await couponSuccessRepo.GetByCouponID(couponNotify.coupon_id);

                if (couponSuccessDetail == null)
                {
                    await logRepo.ErrorLog(log, new Exception("无法查询本地券信息"));
                    return true;
                }

                //通知券中心  由于微信存在二次核销的可能，此处需判断核销订单号不同重新向券中心发起核销
                if (!couponSuccessDetail.IsConsume || !couponSuccessDetail.ConsumeTransactionId.Equals(couponNotify.consume_information.transaction_id))
                {
                    couponSuccessDetail.IsConsume = await CouponConsumePublish(couponSuccessDetail, couponNotify);
                    couponSuccessDetail.ConsumeTime = DateTime.Now;
                    couponSuccessDetail.ConsumeTransactionId = couponNotify.consume_information.transaction_id;
                }
                //将券变更为已使用
                couponSuccessDetail.Status = WxCouponStatus.USED;
                //更新券核销信息
                await couponSuccessRepo.UpdateByCouponId(couponSuccessDetail.CouponId, couponSuccessDetail);
                return couponSuccessDetail.IsConsume;

            }
            catch (Exception ex)
            {
                await logRepo.ErrorLog(log, ex);
                return false;
            }
        }
        /// <summary>
        /// 券核销通知券中心
        /// </summary>
        /// <returns></returns>
        private async Task<bool> CouponConsumePublish(CouponSuccess coupon, CouponNotify notify)
        {
            try
            {
                #region 开放平台获取当核销商户的猫酷商户ID
                var shop = await OpenServiceGetShop(coupon.MallID, notify.consume_information.consume_mchid);
                #endregion
                return CouponConsumeMQ.GetInstance.Publish(new MQService.Model.UploadCouponUseModel
                {
                    MallID = coupon.MallID,
                    MallName = coupon.MallName,
                    UserID = coupon.UserID,
                    UserRefID = coupon.OpenId,
                    VCode = coupon.CouponId,
                    PlatformType = 3,
                    UseState = UseCouponState.Used,
                    UseShopID = shop.ID,
                    UseShopName = shop.Name,
                    ChangeChannel = 29,
                    ChangePlatform = 10,
                    OperatorTime = notify.consume_information.consume_time.ToDateTime(),
                    OperatorID = coupon.UserID,
                    OperatorName = coupon.UserName,
                    OrderNo = notify.consume_information.transaction_id,

                });
            }
            catch (Exception ex)
            {
                await errLogService.InsertExceptionLogAsync("CouponBusiness.CouponConsumePublish", "券核销通知券中心入队失败", ex, JsonConvert.SerializeObject(coupon));
                return false;
            }

        }

        ///// <summary>
        ///// 券核销通知清结算中心
        ///// </summary>
        ///// <returns></returns>
        //private async Task<bool> CouponSettlementPublish(CouponSuccess coupon, CouponNotify notify)
        //{
        //    try
        //    {
        //        //通知清结算中心（队列）
        //        return CouponSettlementMQ.GetInstance.Send(new MQService.Model.CouponSettlementDetail
        //        {
        //            MallID = coupon.MallID,
        //            Amount = notify.normal_coupon_information.coupon_amount,
        //            CashBusinessID = 1,
        //            CashPlatformID = 1,
        //            UseType = Settlement.Enum.UseType.Use,
        //            OneBusRefID = notify.consume_information.transaction_id,
        //            RefID = coupon.CouponId
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        await errLogService.InsertLogAsync(new Entity.Error.ErrorLog
        //        {
        //            ErrMessage = "券核销通知清结算中心入队失败",
        //            ErrorFunc = "CouponBusiness.CouponSettlementPublish",
        //            Exception = JsonConvert.SerializeObject(ex),
        //            Params = JsonConvert.SerializeObject(coupon)
        //        });
        //        return false;
        //    }
        //}

        /// <summary>
        /// 开放平台获取猫酷商户信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tpsCode"></param>
        /// <returns></returns>
        private async Task<Shop> OpenServiceGetShop(long mallId, string tpsCode)
        {
            var shop = new Shop();
            try
            {
                var shopResult = await OpenPlatform.Service.Client.APIClient.GetInstance.GetShopIDByThirdCodeAndTPSIDAsync(
                   new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetShopIDByThirdCodeAndTPSIDParam
                   {
                       MallID = mallId,
                       TPSID = "wechat",
                       ThirdPartyCode = tpsCode
                   }
                );
                if (shopResult.Code != 1)
                {
                    throw new Exception(shopResult.Message);
                }
                else
                {
                    #region DB查商户Name  Logo 
                    shop = await shopRepo.GetAsync(shopResult.Data);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                await errLogService.InsertExceptionLogAsync("OpenPlatform.GetShopIDByThirdCodeAndTPSIDAsync", "券核销通知券中心查询商户失败", ex, JsonConvert.SerializeObject(new
                {
                    MallID = mallId,
                    TPSID = "wechat",
                    ThirdPartyCode = tpsCode
                }));
            }

            return shop;
        }

        public async Task<APIResponse<string>> RepairNotify()
        {
            var startTime = new DateTime(2020, 10, 27, 16, 00, 00);
            var endTime = new DateTime(2020, 10, 27, 22, 00, 00);
            var logList = await logRepo.GetRepairData(startTime, endTime);
            var coupons = await couponSuccessRepo.GetRepairData(startTime, endTime);
            var count = logList.Count();
            var successCount = 0;
            var code = new List<object>();
            foreach (var log in logList)
            {
                if (!string.IsNullOrWhiteSpace(log.Response))
                {
                    code.Add(new { log.CouponID, log.MallID });
                    var notify = JsonConvert.DeserializeObject<CouponNotify>(log.Response);
                    var coupon = coupons.FirstOrDefault(x => x.CouponId == log.CouponID);
                    if (coupon != null)
                    {
                        var success = coupon.IsConsume = await CouponConsumePublish(coupon, notify);
                        if (success)
                        {
                            coupon.IsConsume = true;
                            await couponSuccessRepo.UpdateByCouponId(coupon.CouponId, coupon);
                            successCount++;
                        }
                    }
                }
            }
            return new APIResponse<string>
            {
                Code = APIClientCode.Success,
                Data = JsonConvert.SerializeObject(code),
                Message = string.Format("总共需要刷的数量为：{0}，刷成功的数量为：{1}", count, successCount),
            };
        }

        /// <summary>
        /// 测试环境回调通知再到正式环境通知一遍
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<string>> NotifyTest2Prod()
        {
            var startTime = new DateTime(2023, 10, 18, 16, 00, 00);
            var endTime = new DateTime(2023, 11, 21, 15, 00, 00);
            var logList = await logRepo.GetNotifyData(startTime, endTime);
            if (logList.Count == 0)
            {
                return new APIResponse<string>() { Message = "未获取到日志数据" };
            }

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://m.mallcoo.cn/api/couponwx/");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT header


            foreach (var log in logList)
            {
                HttpContent content = new StringContent(log.Request, Encoding.UTF8, "application/json");
                HttpResponseMessage responseMsg = await client.PostAsync("Coupon/Operating/V1/Notify", content);
                string responseStr = await responseMsg.Content.ReadAsStringAsync();
                ;
            }

            return new APIResponse<string>() { Message = string.Format("处理完成，本次共处理 {0} 条数据", logList.Count) };
        }
    }
}
