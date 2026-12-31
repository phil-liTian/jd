using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Entity.PQRTCode;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.Core;
using Mc.Mall.ViewModel;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    public class PQRTService
    {

        #region 仓储
        #region 异步
        /// <summary>
        /// 小票二维码详情-异步仓储
        /// </summary>
        private SmallTicketQrCodeInfoRepositoryAsync stqciRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeInfoRepositoryAsync>();
            }
        }
        /// <summary>
        /// 小票二维码-异步仓储
        /// </summary>
        private SmallTicketQrCodeRepositoryAsync stqcRepAsync
        {
            get { return RepositoryContainer.Resolve<SmallTicketQrCodeRepositoryAsync>(); }
        }
        /// <summary>
        /// 扫码信息表-异步仓储
        /// </summary>
        private ScanCodeRepositoryAsync scRepAsync
        {
            get { return RepositoryContainer.Resolve<ScanCodeRepositoryAsync>(); }
        }
        /// <summary>
        /// 投放点
        /// </summary>
        private DeliveryPointRepositoryAsync deliveryRepo
        {
            get { return RepositoryContainer.Resolve<DeliveryPointRepositoryAsync>(); }
        }
        #endregion


        #endregion

        #region 微信回调接口方法

        /// <summary>
        /// 微信回调接口方法
        /// </summary>
        /// <param name="param"></param>
        /// <param name="site_MP_Home">标准版轻应用地址</param>
        /// <param name="site_Lottery">标准版抽奖地址 改版跳转到页面点击领取【废弃】</param>
        /// <param name="sendCoupon_WXCallback_Url">发券消息推送详情跳转地址</param>
        /// <param name="service_Lottery">抽奖接口地址 改版跳转到页面点击领取【废弃】</param>
        /// <param name="site_MP_Coupon">领取积分与抽奖已移动到Home 所以可以直接使用 site_MP_Home 【废弃】</param>
        /// <returns></returns>
        //public async Task<ResponseModel<WXCallbackToSendCouponModel>> WXCallback(WXCallbackToSendCouponParam param, string site_MP_Home, string site_Lottery, string sendCoupon_WXCallback_Url, string service_Lottery, string site_MP_Coupon)
        public async Task<ResponseModel<WXCallbackToSendCouponModel>> WXCallback(WXCallbackToSendCouponParam param, string site_MP_Home,string siteDomain_hui, string sendCoupon_WXCallback_Url)
        {
            var result = new ResponseModel<WXCallbackToSendCouponModel>();

            if (param.MallID < 1 || string.IsNullOrWhiteSpace(param.QrID) || string.IsNullOrWhiteSpace(param.OpenID))
            {
                result.Code = 0;
                result.Message = CodeEnum.ParamsError.Description();
                return result;
            }
            //获取小票二维码详情
            var stqci = await stqciRepAsync.GetByQrIDAndMallID(param.QrID, param.MallID);
            if (stqci == null)
            {
                result.Code = 0;
                result.Message = CodeEnum.ParamsError.Description() + "，小票二维码详情不存在！";
                return result;
            }
            //判断是否需要修改扫码状态
            if (stqci.ScanCodeState == ScanCodeState.NotScan)
            {
                //修改扫码状态
                await stqciRepAsync.UpdateScanCodeState(stqci.ID, ScanCodeState.Scan);
            }

            //新增扫码信息
            await scRepAsync.Add(new ScanCode() { MallID = param.MallID, SmallTicketQrCodeInfoID = stqci.ID, UID = param.UID, WXOpenID = param.OpenID });

            #region 获取小票二维码扫码配置

            //查询条件
            var filterBuilder = SmallTicketQrCodeRepositoryAsync.Filter;
            var filter = filterBuilder.And(
                filterBuilder.Eq(nameof(SmallTicketQrCode.ID), stqci.SmallTicketQrCodeID),
                filterBuilder.Eq(nameof(SmallTicketQrCode.State), State.Normal));
            //返回字段
            var projectionBuilder = SmallTicketQrCodeRepositoryAsync.Projection;
            var projection = projectionBuilder
                .Include(nameof(SmallTicketQrCode.ReplyTitle))
                .Include(nameof(SmallTicketQrCode.ReplyDesc))
                .Include(nameof(SmallTicketQrCode.ReplyImg))
                .Include(nameof(SmallTicketQrCode.Name))
                .Include(nameof(SmallTicketQrCode.JumpType))
                .Include(nameof(SmallTicketQrCode.ThirdPartyID))
                .Include(nameof(SmallTicketQrCode.CardType))
                .Include(nameof(SmallTicketQrCode.JumpLink))
                .Include(nameof(SmallTicketQrCode.Points))
                .Include(nameof(SmallTicketQrCode.JumpContent))
                .Include(nameof(SmallTicketQrCode.EPCount))
                .Include(nameof(SmallTicketQrCode.DPType))

                .Include(nameof(SmallTicketQrCode.MessageType))//消息类型【1、图文；2、小程序；3、文本】
                .Include(nameof(SmallTicketQrCode.JumpApplet))
                .Include(nameof(SmallTicketQrCode.ThirdAppID))

                .Include(nameof(SmallTicketQrCode.EndTime));
            //查询小票二维码
            var stqc = await stqcRepAsync.GetAsync(filter, projection);
            if (stqc == null)
            {
                result.Code = 0;
                result.Message = CodeEnum.ParamsError.Description() + "，小票二维码扫码配置不存在！";
                return result;
            }

            #endregion

            var url = string.Empty;

            // 首先判断
            //if（(stqc.MessageType==2 ||)
            try
            {
                #region 增加小票二维码发布订阅
                var publishEventModel = new PQRTSubscribeModel();
                publishEventModel.BusinessType = stqc.DPType;
                publishEventModel.EventStartTime = DateTime.Now;
                publishEventModel.FailureTime = stqc.EndTime;
                var deliveryPointEn = await deliveryRepo.GetByID(id: stqci.DeliveryPointID);
                if(deliveryPointEn!=null)
                {
                    publishEventModel.Location = deliveryPointEn.ThirdPartyName;
                }
                publishEventModel.MallID = param.MallID;
                publishEventModel.Scene = stqc.Name;
                publishEventModel.UserID = param.UID;
                // 发布订阅
                PQRTMQClient.Publish(publishEventModel);
                #endregion
            }
            catch
            {

            }

            switch (stqc.JumpType)
            {                
                case JumpType.Activity:
                    if (stqc.JumpContent.Type == 1)
                    {
                        url = string.Format("{0}{1}/promotion/List?t=1&cateID={2}&subCateID={3}&isNew=true", siteDomain_hui, param.MallID, stqc.JumpContent.OneID, stqc.JumpContent.TowID);
                    }
                    else if (stqc.JumpContent.Type == 2)
                    {
                        url = string.Format("{0}{1}/activity/detailV2?id={2}", siteDomain_hui, param.MallID, stqc.ThirdPartyID);
                        //url = string.Format("{0}{1}/activity/detail?id={3}", siteDomain_Home, param.MallID, stqc.ThirdPartyID);
                        //url = stqc.JumpLink;
                    }
                    break;
                case JumpType.GetCouponPage:
                    url = string.Format(sendCoupon_WXCallback_Url, param.MallID, stqci.ID);
                    break;
                case JumpType.GetPointsPage:
                    //url = string.Format("{0}SmallTicketQrCode/PlusBonus/?id={1}", site_MP_Coupon, stqci.ID);
                    url = string.Format("{0}SmallTicketQrCode/PlusBonus/?id={1}&_needLogin=1", site_MP_Home, stqci.ID);
                    break;
                case JumpType.Link:
                    url = stqc.JumpLink;
                    break;
                case JumpType.Lottery:
                    //url = string.Format("{0}{1}/SmallTicketQrCode/PlusLotteryChance/?id={2}", site_MP_Coupon, param.MallID, stqci.ID);
                    url = string.Format("{0}{1}/SmallTicketQrCode/PlusLotteryChance/?id={2}&_needLogin=1", site_MP_Home, param.MallID, stqci.ID);                   
                    break;
                case JumpType.Preferential:
                    #region 优惠

                    if (stqc.JumpContent.Type == 1)
                    {
                        url = string.Format("{0}{1}/promotion/List?t=2&cateID={2}&subCateID={3}&isNew=true", siteDomain_hui, param.MallID, stqc.JumpContent.OneID, stqc.JumpContent.TowID);
                    }
                    else if (stqc.JumpContent.Type == 2)
                    {
                        url = string.Format("{0}{1}/promotion/detail?id={2}", siteDomain_hui, param.MallID, stqc.ThirdPartyID);
                        //url = stqc.JumpLink;
                    }

                    #endregion
                    break;

            }
            if (stqc.MessageType == 0 || stqc.MessageType == 1)
            {
                //组装返回结果
                var wxctscm = new WXCallbackToSendCouponModel();
                var article = new Article();
                article.PicUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(stqc.ReplyImg);
                article.Title = stqc.ReplyTitle;
                article.Description = stqc.ReplyDesc;
                article.Url = url;
                wxctscm.ArticleList.Add(article);

                result.Code = 1;
                result.Message = CodeEnum.Success.GetDesc();
                result.Data = wxctscm;
                return result;
            }
            else
            {
                #region 小程序
                if (stqc.MessageType == 2)
                {
                    if(stqc.JumpApplet!="-100")
                    {
                        url = $"pages/index/index?q={System.Web.HttpUtility.UrlEncode(url)}";
                    }
                    else
                    {
                        url = stqc.JumpLink;
                    }
                    var appletSendParam = new MessageCenter.Protocol.NewsMessage()
                    {
                        MallId = param.MallID,
                        OpenId = param.OpenID,
                        Title = stqc.ReplyTitle,
                        ThumbMediaID = "",
                        ThumbFileUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(stqc.ReplyImg, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase),
                        MiniProgramAppId = stqc.JumpApplet == "-100" ? stqc.ThirdAppID : stqc.JumpApplet,
                        MiniProgramPagepath = url
                    };


                    var sendResult = Mc.MessageCenter.Client.NewsMessageService.Instance.Send(appletSendParam);
                    result.Code = sendResult.Code;
                    result.Message = sendResult.Message;
                    result.Data = null;
                }
                else if(stqc.MessageType==3)
                {
                    result.Code = 0;
                    result.Message = "小程序文本消息暂未开通";
                }
                #endregion

                return result;
            }
        }

        #endregion

        #region 获取小票二维码信息
        /// <summary>
        /// 获取小票二维码信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetSTQRCodeInfoModel>> GetSTQrCodeInfo(GetSTQRCodeInfoParam request)
        {
            ResponseModel<GetSTQRCodeInfoModel> response = new ResponseModel<GetSTQRCodeInfoModel>() { Code = 1 };

            #region 数据验证
            //传入参数验证
            if (request == null || string.IsNullOrWhiteSpace(request.ID))
            {
                response.Code = 0;
                response.Message = "参数错误";
                return response;
            }

            //获取小票二维码详情
            var stQrCodeInfo = await stqciRepAsync.GetInfo(request.MallID, request.ID);
            if (stQrCodeInfo == null)
            {
                //小票二维码不存在或已被使用
                response.Code = 613;
                response.Message = "数据不存在";
                return response;
            }

            //获取其对应的小票二维码规则
            var stQrCode = await stqcRepAsync.GetInfo(request.MallID, stQrCodeInfo.SmallTicketQrCodeID, request.JumpType);
            if (stQrCode == null)
            {
                response.Code = 0;
                response.Message = "参数错误";
                return response;
            }
            //小票二维码不能超过有效期
            if (stQrCode.EndTime < DateTime.Now)
            {
                response.Code = 617;
                response.Message = "已过期";
                return response;
            }
            #endregion

            response.Data = new GetSTQRCodeInfoModel()
            {
                EPCount = stQrCode.EPCount,
                ID = stQrCodeInfo.ID,
                SmallTicketQrCodeID = stQrCode.ID,
                JumpLink = stQrCode.JumpLink,
                JumpType = stQrCode.JumpType,
                Name = stQrCode.Name,
                Points = stQrCode.Points,
                ThirdPartyID = stQrCode.ThirdPartyID
            };
            return response;
        }
        #endregion

        #region 通过发券ID查询券模板信息
        /// <summary>
        /// 通过发券ID查询券模板信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetPQRTCodeCouponInfoBySTQCIDModel>> GetCardVoucherRuleBySCIID(GetPQRTCodeCouponInfoBySTQCID request)
        {
            var result = new ResponseModel<GetPQRTCodeCouponInfoBySTQCIDModel>();

            #region 基础参数校验
            if (string.IsNullOrWhiteSpace(request.STQCID))
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 小票二维码
            //获取小票二维码详情
            var stqci = await stqciRepAsync.GetAsync(x => x.ID == request.STQCID, y => new { y.ID, y.ReceiveState, y.SmallTicketQrCodeID });
            if (stqci == null)
            {
                result.Code = 3;
                result.Message = "参数错误";
                return result;
            }

            if (stqci.ReceiveState == ReceiveState.Receive)
            {
                result.Code = 638;
                result.Message = "已经领取过";
                return result;
            }

            //获取小票二维码规则
            var stqc = await stqcRepAsync.GetAsync(x => x.ID == stqci.SmallTicketQrCodeID, y => new { y.ID, y.PutInCouponManageID, y.ThirdPartyID });
            if (stqc == null)
            {
                result.Code = 3;
                result.Message = "数据异常，小票二维码信息查询失败!";
                return result;
            }
            #endregion

            var couponParam = new Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetRuleDetailByIDParam()
            {
                RuleID = Convert.ToInt64(stqc.ThirdPartyID)
            };

            var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleDetailByIDAsync(couponParam);
            if (couponResult.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success || couponResult.Data == null)
            {
                result.Code = 3;
                result.Message = "券规则或投放信息不存在";
                return result;
            }

            var couponData = couponResult.Data;


            #region 拼接结果集
            var typeName = couponData.Type.Description().Substring(0, 1);

            var cvrbsciidm = new GetPQRTCodeCouponInfoBySTQCIDModel();
            cvrbsciidm.ConsumerHotline = couponData.ConsumerHotline;
            cvrbsciidm.ID = couponData.RuleID;
            cvrbsciidm.Name = couponData.Name;
            cvrbsciidm.PICMID = stqc.PutInCouponManageID;
            cvrbsciidm.Subtitle = couponData.Subtitle;
            cvrbsciidm.Type = (int)couponData.Type;
            cvrbsciidm.UseDesc = couponData.UseDesc;
            cvrbsciidm.Verification = (int)couponData.Verification;
            cvrbsciidm.TypeName = typeName == "优" ? "惠" : typeName;
            cvrbsciidm.PartTime = couponData.ValidityDateDesc;
            cvrbsciidm.Desc = string.IsNullOrEmpty(couponData.Desc) ? "" : couponData.Desc;
            cvrbsciidm.ValidityPeriod = string.IsNullOrEmpty(couponData.ValidityDateDesc) ? "" : couponData.ValidityDateDesc;
            result.Code = 1;
            result.Message = "成功";
            result.Data = cvrbsciidm;
            #endregion

            return result;
        }
        #endregion

        #region 小票二维码发券
        /// <summary>
        /// 小票二维码发券
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        public async Task<ResponseModel<SendCouponBySCIIDModel>> SendCouponBySCIID(SendCouponBySCIIDParam param)
        {
            //var modifyModel = await stqciRepAsync.UpdateReceiveInfo(id: param.STQCIID, uid: param.UID, scanCodeState: param.ScanCodeState, receiveState: param.ReceiveState);
            var result = new ResponseModel<SendCouponBySCIIDModel>();
            #region 参数判断
            if (string.IsNullOrWhiteSpace(param.SCIID) || param.UserID < 1 || param.GetOPType == 0)
            {
                result.Code = 3;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            #region 获取小票二维码详细
            var stqci = await stqciRepAsync.GetAsync(x => x.ID == param.SCIID, y => new { y.ID, y.ReceiveState, y.SmallTicketQrCodeID });
            if (stqci == null)
            {
                result.Code = 3;
                result.Message = "参数错误";
                return result;
            }

            if (stqci.ReceiveState == ReceiveState.Receive)
            {
                result.Code = 638;
                result.Message = "已经领取过";
                return result;
            }
            #endregion

            #region 获取小票二维码规则
            //获取小票二维码规则
            var stqc = await stqcRepAsync.GetAsync(x => x.ID == stqci.SmallTicketQrCodeID, y => new { y.ID, y.PutInCouponManageID,y.MallID });
            if (stqc == null)
            {
                result.Code = 618;
                result.Message = "小票二维码信息查询失败!";
                return result;
            }
            #endregion

            #region 把发券信息改为已领取
            var data = await stqciRepAsync.UpdateReceiveInfo(id: param.SCIID, uid: param.UserID, scanCodeState: ScanCodeState.Scan,
                                                             receiveState: ReceiveState.Receive);
            if (data == null || data.ReceiveState != ReceiveState.Receive)
            {
                result.Code = 2;
                result.Message = "发券信息改为已经领取失败";
                return result;
            }
            #endregion

            #region 拼接发券参数
            var sendParam = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
            sendParam.ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PrintSendCoupon;
            sendParam.ChangePeople = stqci.CreateName;
            sendParam.ChangePeopleID = stqci.CreateID;
            sendParam.ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web;
            sendParam.IsAllSuccess = false;
            sendParam.MallID = stqc.MallID;
            sendParam.ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive;
            var userList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            var userEn = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo();
            userEn.CardNo = param.CardNo;
            userEn.Mobile = param.Mobile;
            userEn.NickName = param.NickName;
            userEn.PICMID = stqc.PutInCouponManageID;
            userEn.TraceID = "SmallTicketQrCode_" + param.SCIID;
            userEn.UserID = param.UserID;
            userEn.UserName = param.UserName;
            userList.Add(userEn);
            sendParam.UserList = userList;
            #endregion

            #region 调用发券接口
            var sendResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendParam);
            if (sendResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && sendResult.Data != null)
            {
                var itemResult = sendResult.Data.FirstOrDefault();
                if (itemResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var model = new SendCouponBySCIIDModel();
                    model.ID= itemResult.CVIID;

                    result.Code =1;
                    result.Message = "成功";
                    result.Data = model;
                    await stqciRepAsync.ModifyThirdPartyID(param.SCIID, result.Data.ID.ToString());

                    return result;
                }
                else
                {
                    result.Code = (int)itemResult.Code;
                    result.Message = itemResult.CodeMsg;
                    await stqciRepAsync.UpdateReceiveInfo(id: param.SCIID, uid: 0, scanCodeState: ScanCodeState.NotScan,
                                                                 receiveState: ReceiveState.NotReceive);
                    return result;
                }
            }
            else
            {
                result.Code = (int)sendResult.Code;
                result.Message = sendResult.Message;                
                await stqciRepAsync.UpdateReceiveInfo(id: param.SCIID, uid: 0, scanCodeState: ScanCodeState.NotScan,
                                                             receiveState: ReceiveState.NotReceive);
                return result;
            }
            #endregion
        }
        #endregion
    }
}
