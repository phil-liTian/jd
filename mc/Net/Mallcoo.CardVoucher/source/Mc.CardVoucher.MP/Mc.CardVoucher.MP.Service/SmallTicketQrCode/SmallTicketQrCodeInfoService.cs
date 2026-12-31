using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using MongoDB.Driver;
using Raven.Rpc.HttpProtocol;
using Mc.CardVoucher.MP.Repository.Log;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 小票二维码详情服务
    /// </summary>
    public class SmallTicketQrCodeInfoService
    {
        #region 初始化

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
        /// 小票二维码详情-同步仓储
        /// </summary>
        private SmallTicketQrCodeInfoRepositorySync stqciRepSync
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeInfoRepositorySync>();
            }
        }

        /// <summary>
        /// 扫码信息表-异步仓储
        /// </summary>
        private ScanCodeRepositoryAsync scRepAsync
        {
            get { return RepositoryContainer.Resolve<ScanCodeRepositoryAsync>(); }
        }

        /// <summary>
        /// 小票二维码-异步仓储
        /// </summary>
        private SmallTicketQrCodeRepositoryAsync stqcRepAsync
        {
            get { return RepositoryContainer.Resolve<SmallTicketQrCodeRepositoryAsync>(); }
        }

        /// <summary>
        /// 日志异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync ologRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();
            }
        }

        private RpcHttpClient _client;

        /// <summary>
        /// 抽奖机会增加接口
        /// </summary>
        internal const string Lottery_AddUserChance = "Lottery/AddUserChance";

        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(SmallTicketQrCodeInfo entity)
        {
            entity.ID= Mc.Util.GUDIHelper.GetBy16();
            while (entity.ID.Contains("-"))
            {
                entity.ID = Mc.Util.GUDIHelper.GetBy16();
            }
            await stqciRepAsync.Add(entity);
        }

        /// <summary>
        /// 新增<同步>
        /// </summary>
        /// <param name="entity"></param>
        public void Add_Sync(SmallTicketQrCodeInfo entity)
        {
            entity.ID = Mc.Util.GUDIHelper.GetBy16();
            while (entity.ID.Contains("-"))
            {
                entity.ID = Mc.Util.GUDIHelper.GetBy16();
            }
            stqciRepSync.Insert(entity: entity);
        }

        #endregion

        /// <summary>
        /// 根据投放IDList查询
        /// </summary>
        /// <param name="pointIDList"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> GetByPointIDList(List<long> pointIDList)
        {
            return await stqciRepAsync.GetByPointIDList(pointIDList: pointIDList);
        }
        /// <summary>
        /// 根据投放ID查询
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<long> GetByPointID(long pointID)
        {
            return await stqciRepAsync.GetByPointID(pointID: pointID);
        }
        /// <summary>
        /// 查询最近一次生成的记录
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public async Task<bool> GetCreateTimeByPointID(long pointID, DateTime time)
        {
            return await stqciRepAsync.GetCreateTimeByPointID(pointID: pointID, time: time);
        }

        /// <summary>
        /// 根据投放ID查询_同步
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public long GetByPointID_Sync(long pointID)
        {
            return stqciRepSync.GetByPointID_Sync(pointID: pointID);
        }

        /// <summary>
        /// 根据IDList修改是否已经生成PDF
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<bool> ModifyIsGeneratePDF(List<string> idList)
        {
            return await stqciRepAsync.ModifyIsGeneratePDF(idList: idList);
        }

        /// <summary>
        /// 根据二维码表SmallTicketQrCode IDList查询
        /// </summary>
        /// <param name="pointIDList"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> GetByTicketIDList(List<long> ticketIDList)
        {
            return await stqciRepAsync.GetByTicketIDList(ticketIDList: ticketIDList);
        }

        public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> Get_ByTicketIDList(List<long> ticketIDList)
        {
            return await stqciRepAsync.Get_ByTicketIDList(ticketIDList: ticketIDList);
        }

        /// <summary>
        /// 根据二维码表SmallTicketQrCode ID查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> GetByTicketID(long ticketID)
        {
            return await stqciRepAsync.GetByTicketID(ticketID: ticketID);
        }

        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<bool> GetByTicketID_IsDL(long ticketID)
        {
            return await stqciRepAsync.GetByTicketID_IsDL(ticketID: ticketID);
        }

        /// <summary>
        /// 返回已生存的数量与已打印的数量
        /// </summary>
        /// <param name="dpID"></param>
        /// <returns></returns>
        public async Task<Tuple<long, long>> GetByDPIDAIsGeneTrue(long dpID)
        {
            return await stqciRepAsync.GetByDPIDAIsGeneTrue(dpID: dpID);
        }

        /// <summary>
        /// 通过小票ID查询是否已经生成
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async Task<Tuple<long, bool>> GetByTicketIDIsDown(long ticketID)
        {
            return await stqciRepAsync.GetByTicketIDIsDown(ticketID: ticketID);
        }

        #region 同步

        public List<SmallTicketQrCodeInfo> GetByTicketID_Sync(long ticketID)
        {
            return stqciRepSync.GetByTicketID_Sync(ticketID: ticketID);
        }

        public bool ModifyIsGeneratePDF_Sync(List<string> idList)
        {
            return stqciRepSync.ModifyIsGeneratePDF_Sync(idList: idList);
        }

        #endregion 

        /// <summary>
        /// 根据二维码表SmallTicketQrCode IDdiyige查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<SmallTicketQrCodeInfo> GetOneByTicketID(long ticketID)
        {
            return await stqciRepAsync.GetOneByTicketID(ticketID: ticketID);
        }

        #region 微信回调接口方法

        /// <summary>
        /// 微信回调接口方法
        /// </summary>
        /// <param name="param"></param>
        /// <param name="site_MP_Home">标准版轻应用地址</param>
        /// <param name="site_Lottery">标准版抽奖地址</param>
        /// <param name="sendCoupon_WXCallback_Url">发券消息推送详情跳转地址</param>
        /// <param name="service_Lottery">抽奖接口地址</param>
        /// <param name="site_MP_Coupon">标准版卡券地址</param>
        /// <returns></returns>
        public async Task<Response<WXCallbackToSendCouponModel>> WXCallback(WXCallbackToSendCouponParam param, string site_MP_Home, string site_Lottery, string sendCoupon_WXCallback_Url, string service_Lottery, string site_MP_Coupon)
        {
            var result = new Response<WXCallbackToSendCouponModel>();

            if (param.MallID < 1 || string.IsNullOrWhiteSpace(param.QrID) || string.IsNullOrWhiteSpace(param.OpenID))
            {
                result.Code = Enum.Code.ParameterError;
                result.Message = Enum.Code.ParameterError.Description();
                return result;
            }
            //获取小票二维码详情
            var stqci = await stqciRepAsync.GetByQrIDAndMallID(param.QrID, param.MallID);
            if (stqci == null)
            {
                result.Code = Enum.Code.ParameterError;
                result.Message = Enum.Code.ParameterError.Description() + "，小票二维码详情不存在！";
                return result;
            }
            //判断是否需要修改扫码状态
            if (stqci.ScanCodeState == ScanCodeState.NotScan)
            {
                //修改扫码状态
                await stqciRepAsync.UpdateScanCodeState(stqci.ID, ScanCodeState.Scan);
            }

            //新增扫码信息
            await scRepAsync.Add(new Entity.ScanCode() { MallID = param.MallID, SmallTicketQrCodeInfoID = stqci.ID, UID = param.UID, WXOpenID = param.OpenID });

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
                .Include(nameof(SmallTicketQrCode.JumpType))
                .Include(nameof(SmallTicketQrCode.ThirdPartyID))
                .Include(nameof(SmallTicketQrCode.CardType))
                .Include(nameof(SmallTicketQrCode.JumpLink))
                .Include(nameof(SmallTicketQrCode.Points))
                .Include(nameof(SmallTicketQrCode.JumpContent))
                .Include(nameof(SmallTicketQrCode.EPCount))
                .Include(nameof(SmallTicketQrCode.EndTime));
            //查询小票二维码
            var stqc = await stqcRepAsync.GetAsync(filter, projection);
            if (stqc == null)
            {
                result.Code = Enum.Code.ParameterError;
                result.Message = Enum.Code.ParameterError.Description() + "，小票二维码扫码配置不存在！";
                return result;
            }

            #endregion

            var url = string.Empty;
            switch (stqc.JumpType)
            {
                case JumpType.Activity:
                    if (stqc.JumpContent.Type == 1)
                    {
                        url = string.Format("{0}{1}/promotion/List?t=1&cateID={2}&subCateID={3}&isNew=true", site_MP_Home, param.MallID, stqc.JumpContent.OneID, stqc.JumpContent.TowID);
                    }
                    else if (stqc.JumpContent.Type == 2)
                    {
                        //url = string.Format("{0}{1}/activity/detail?id={3}", siteDomain_Home, param.MallID, stqc.ThirdPartyID);
                        url = stqc.JumpLink;
                    }
                    break;
                case JumpType.GetCouponPage:
                    url = string.Format(sendCoupon_WXCallback_Url, param.MallID, stqci.ID);
                    break;
                case JumpType.GetPointsPage:
                    url = string.Format("{0}SmallTicketQrCode/PlusBonus/?id={1}", site_MP_Coupon, stqci.ID);
                    break;
                case JumpType.Link:
                    url = stqc.JumpLink;
                    break;
                case JumpType.Lottery:
                    url = string.Format("{0}{1}/SmallTicketQrCode/PlusLotteryChance/?id={2}", site_MP_Coupon, param.MallID, stqci.ID);
                    #region 抽奖

                    //if (stqci.ReceiveState == ReceiveState.NotReceive)
                    //{
                    //    #region 增加抽奖机会

                    //    var apl_param = new Dictionary<string, string>();
                    //    apl_param.Add("mallID", param.MallID.ToString());
                    //    apl_param.Add("biid", stqc.ThirdPartyID);
                    //    apl_param.Add("userID", param.UID.ToString());
                    //    apl_param.Add("count", stqc.EPCount.ToString());

                    //    try
                    //    {
                    //        _client = new RpcHttpClient(service_Lottery);
                    //        var api_result = await _client.PostAsync<APIResult>(Lottery_AddUserChance, new byte[0], urlParameters: apl_param);
                    //        if (api_result.Code != 1)
                    //        {
                    //            api_result = await _client.PostAsync<APIResult>(Lottery_AddUserChance, new byte[0], urlParameters: apl_param);
                    //        }

                    //        #region 记录日志

                    //        var olog = new OperatingLog();
                    //        olog.TableName = "/SmallTicketQrCode/WXCallback";
                    //        olog.MallID = param.MallID;
                    //        olog.Type = LogType.API;
                    //        olog.ContentBefore = apl_param;
                    //        olog.ContentAfter = api_result;
                    //        await ologRepAsync.Add(olog);

                    //        #endregion

                    //        if (api_result.Code == 1)
                    //        {
                    //            //把领券状态改为已经领取
                    //            await stqciRepAsync.UpdateReceiveInfo(stqci.ID, param.UID, stqc.ThirdPartyID, ScanCodeState.Scan, ReceiveState.Receive);
                    //        }
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        #region 记录日志

                    //        var olog = new OperatingLog();
                    //        olog.TableName = "/SmallTicketQrCode/WXCallback";
                    //        olog.MallID = param.MallID;
                    //        olog.Type = LogType.API;
                    //        olog.ContentBefore = apl_param;
                    //        olog.ContentAfter = "调用抽奖机会增加接口报错";
                    //        olog.SysErrorMsg = ex.ToString();
                    //        await ologRepAsync.Add(olog);

                    //        #endregion
                    //    }

                    //    #endregion
                    //}

                    //url = string.Format("{0}{1}/?biid={2}", site_Lottery, param.MallID, stqc.ThirdPartyID);

                    #endregion
                    break;
                case JumpType.Preferential:
                    #region 优惠

                    if (stqc.JumpContent.Type == 1)
                    {
                        url = string.Format("{0}{1}/promotion/List?t=2&cateID={2}&subCateID={3}&isNew=true", site_MP_Home, param.MallID, stqc.JumpContent.OneID, stqc.JumpContent.TowID);
                    }
                    else if (stqc.JumpContent.Type == 2)
                    {
                        //url = string.Format("{0}{1}/promotion/detail?id={3}", siteDomain_Home, param.MallID, stqc.ThirdPartyID);
                        url = stqc.JumpLink;
                    }

                    #endregion
                    break;
            }


            //组装返回结果
            var wxctscm = new WXCallbackToSendCouponModel();
            var article = new Article();
            article.PicUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(stqc.ReplyImg);
            article.Title = stqc.ReplyTitle;
            article.Description = stqc.ReplyDesc;
            article.Url = url;
            wxctscm.ArticleList.Add(article);

            result.Code = Enum.Code.Success;
            result.Message = Enum.Code.Success.Description();
            result.Data = wxctscm;
            return result;
        }

        #endregion


    }
}
