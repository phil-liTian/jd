using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Mc.MVip.Contract.Param;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client.Framing.Impl;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 积分
    /// </summary>
    public class BonusController : BaseApiController
    {
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        #region 根据积分动作查询积分活动赢获取的积分值
        /// <summary>
        /// 根据积分动作查询积分活动赢获取的积分值
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<GetGainByBonusActionResponse> GetGainByBonusActionAsync([FromBody] GetGainByBonusActionRquest request)
        {

            GetGainByBonusActionRquest req = new GetGainByBonusActionRquest()
            {
                MallID = request.MallID,
                UserID = UID,
                BonusAction = Enum.BonusAction.PersonInfo,
            };
            return await Service.Client.APIClient.GetInstance.GetGainByBonusActionAsync(req);
        }
        #endregion

        /// <summary>
        /// 获取用户积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Mc.ClientUser.API.ContractModel.BonusHistoryCModelResponse> GetBonusHistoryList([FromBody] ContractModel.GetBonusHistoryListRequest request)
        {
            request.UserID = UID;
            ContractModel.BonusHistoryCModelResponse result = new ContractModel.BonusHistoryCModelResponse();
            result.Data = new ContractModel.BonusHistoryTCModel();
            result.Data.GetBonusHistoryList = new List<ContractModel.BonusHistoryCModel>();

            BonusHistoryCModelRequest bonusHistoryCModelRequest = new BonusHistoryCModelRequest()
            {
                MallID = request.MallID,
                UserID = UID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };
            DateTime bonusTime = DateTime.Now;
            if (DateTime.TryParse(request.BonusStartTime, out bonusTime))
            {
                bonusHistoryCModelRequest.BonusStartTime = Convert.ToDateTime(request.BonusStartTime);
            }

            if (DateTime.TryParse(request.BonusEndTime, out bonusTime))
            {
                bonusHistoryCModelRequest.BonusEndTime = Convert.ToDateTime(request.BonusEndTime);
            }

            //积分明细列表
            var resList = await Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(bonusHistoryCModelRequest);
            if (resList.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resList.Code;
                result.Message = resList.Message;
                return result;
            }
            var blist = new List<ContractModel.BonusHistoryCModel>();
            if (resList.Data.BonusHistoryList != null && resList.Data.BonusHistoryList.Count > 0)
            {
                foreach (var item in resList.Data.BonusHistoryList)
                {
                    blist.Add(GetData(item));
                }
            }
            result.Data.GetBonusHistoryList = blist;
            result.Data.TotalBonus = resList.Data.Bonus;
            result.Data.TelPhone = resList.Data.TelPhone;
            result.Data.ActiveBonus = resList.Data.ActiveBonus;
            ////总积分
            //BonusGetRequest reqB = new BonusGetRequest()
            //{
            //    MallID = request.MallID,
            //    UserID = request.UserID,
            //    Header = new Raven.Rpc.IContractModel.Header()
            //    {
            //        Token = request.Header.Token
            //    }
            //};
            //var resT = Service.Client.APIClient.GetInstance.GetBonus(reqB);
            ////if (resT.Code != CodeEnum.Success.GetValue())
            ////{
            ////    result.Code = resT.Code;
            ////    result.Message = resT.Message;
            ////}
            //if (resT.Data != null)
            //{
            //    result.Data.TotalBonus = resT.Data.TotleBonus;
            //}
            //else
            //{
            //    result.Data.TotalBonus = 0;
            //}


            return result;
        }
        /// <summary>
        /// 获取积分详细
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<BonusHistoryDetallsRes> GetDetallsById([FromBody] BonusHistoryWhereReq req)
        {
            req.UserID = UID;
            return await Service.Client.APIClient.GetInstance.GetDetallsById(req);

        }


        private Mc.ClientUser.API.ContractModel.BonusHistoryCModel GetData(BonusHistoryCModel bonusS)
        {
            var desc = "";
            if (bonusS.BonusAction.HasValue && bonusS.BonusAction.Value == Enum.BonusAction.Cost)
            {
                if (!string.IsNullOrEmpty(bonusS.Remark2))
                {
                    desc = bonusS.Remark2;
                }
                else
                {
                    desc = bonusS.BonusType;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(bonusS.Desc))
                {
                    desc = bonusS.Desc;
                }
                else
                {
                    desc = bonusS.BonusType;
                }
            }
            var nhcm = new ContractModel.BonusHistoryCModel()
            {
                ID = bonusS.BonusHistoryID,
                Bonus = bonusS.Bonus,
                BonusTime = bonusS.BonusTime.HasValue ? bonusS.BonusTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                BonusType = bonusS.BonusType,
                Desc = desc,
                Remark1 = bonusS.Remark1,
                Remark2 = bonusS.Remark2,
                Remark3 = bonusS.Remark3,
                MallName = bonusS.MallName,
                TotalAmount = bonusS.TotalAmount,
                PromotionAmount = bonusS.PromotionAmount,
                ConsumeSkuList = (bonusS.ConsumeSkuList != null && bonusS.ConsumeSkuList.Count > 0 ? ModelConverter.ConvertObject<List<ConsumeSkuCModel>, List<Mc.ClientUser.API.ContractModel.ConsumeSkuCModel>>(bonusS.ConsumeSkuList) : null)
            };
            DateTime remark4;
            if (DateTime.TryParse(bonusS.Remark4, out remark4))
            {
                nhcm.Remark4 = remark4.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                nhcm.Remark4 = "";
            }

            return nhcm;
        }


        [HttpPost]
        [CheckUserToken]
        public async Task<PreUserBonusResponse> GetPreUserBonus(PreUserBonusRequest request)
        {
            PreUserBonusResponse reponse = new PreUserBonusResponse();
            PreUserBonusRequest _request = new PreUserBonusRequest
            {
                ID = request.ID,
                MallID = request.MallID,
                UserID = UID,
            };
            try
            {
                reponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetPreUserBonusAsync(_request);
            }
            catch { }
            return reponse;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.ClientUser.API.ContractModel.UserExpiredBounsTipsResponse> GetUserExpiredBonus(Mc.ClientUser.API.ContractModel.UserExpiredBounsTipsRequest request)
        {
            Mc.ClientUser.API.ContractModel.UserExpiredBounsTipsResponse res = new ContractModel.UserExpiredBounsTipsResponse();
            res.Data = new ContractModel.UserExpiredBounsCModel();
            UserExpiredBounsRequest ebRequest = new UserExpiredBounsRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };
            var bccRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusClearConfigAsync(new GetBonusClearConfigRequest() { MallID = request.MallID });

            var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(ebRequest);
            if (result.Code == CodeEnum.Success.GetValue())
            {
                if (result.Data != null)
                {
                    if (result.Data.Bonus > 0 && result.Data.ClearTime != null && result.Data.ClearTime > DateTime.MinValue)
                    {
                        //如果积分清零配置为空||积分清零提示显示月份数为0||清零时间小于等于当前时间加上清零提示月份数时返回清零数据
                        if (bccRes.Data == null
                            || bccRes.Data.DisplayMonthCount == 0
                            || result.Data.ClearTime <= DateTime.Now.Date.AddMonths(bccRes.Data.DisplayMonthCount))
                        {
                            //res.Data.ExpiredBounsTips = string.Format("您有{0}积分将于{1}到期，请尽快使用", result.Data.Bonus, string.Format("{0:F}", result.Data.ClearTime));
                            res.Data.ExpiredBounsTips = string.Format("您有{0}积分将于{1}到期，请尽快使用", result.Data.Bonus, result.Data.ClearTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                        }
                    }
                }
            }
            return res;
        }

        #region 招商定制接口
        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Mc.ClientUser.API.ContractModel.GetZsskHuiDouListCResponse> ZsskGetHuiDouList([FromBody] ContractModel.GetZsskHuiDouListCRequest request)
        {
           
            ContractModel.GetZsskHuiDouListCResponse result = new ContractModel.GetZsskHuiDouListCResponse();
            result.Data = new ContractModel.GetZsskHuiDouListCModel();
            result.Data.List = new List<ContractModel.ZsskHuiDouCModel>();

            GetZsskHuiDouListRequest getZsskHuiDouListRequest = new GetZsskHuiDouListRequest()
            {
                MallID = request.MallID,
                UserID = UID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };
            DateTime bonusTime = DateTime.Now;
            if (DateTime.TryParse(request.StartTime, out bonusTime))
            {
                getZsskHuiDouListRequest.StartTime = Convert.ToDateTime(request.StartTime);
            }

            if (DateTime.TryParse(request.EndTime, out bonusTime))
            {
                getZsskHuiDouListRequest.EndTime = Convert.ToDateTime(request.EndTime);
            }

            //获取联系方式
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Mc.Mall.Enum.Status.Normal);
            if (mall != null)
            {
                result.Data.TelPhone = mall.Telphone;
            }

            //获取总积分
            BonusGetRequest reqB = new BonusGetRequest()
            {
                MallID = request.MallID,
                UserID = UID,
                Header = new Raven.Rpc.IContractModel.Header()
                {
                    Token = request.Header.Token
                }
            };
            var resT = Service.Client.APIClient.GetInstance.GetBonus(reqB);
            if (resT.Data != null)
            {
                result.Data.TotalBonus = resT.Data.TotleBonus;
            }
            else
            {
                result.Data.TotalBonus = 0;
            }

            //荟豆明细列表
            var resList = await Service.Client.APIClient.GetInstance.ZsskGetHuiDouListAsync(getZsskHuiDouListRequest);
            if (resList.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resList.Code;
                result.Message = resList.Message;
                return result;
            }
            if (resList.Data == null)
            {
                return result;
            }
            var blist = new List<ContractModel.ZsskHuiDouCModel>();
            if (resList.Data.List != null && resList.Data.List.Count > 0)
            {
                foreach (var item in resList.Data.List)
                {
                    blist.Add(GetDataZssk(item));
                }
            }
            result.Data.List = blist;
            result.Data.TotalCount = resList.Data.TotalCount;
            result.Data.PageIndex = resList.Data.PageIndex;
            result.Data.PageSize = resList.Data.PageSize;


            return result;
        }

        private Mc.ClientUser.API.ContractModel.ZsskHuiDouCModel GetDataZssk(ZsskHuiDouModel item)
        {
            var model = new ContractModel.ZsskHuiDouCModel();

            model.OneUserId = item.OneUserId;
            model.TransId = item.TransId;
            model.TransType = item.TransType;
            model.TransTime = item.TransTime;
            model.ExpirationTime = item.ExpirationTime;
            model.Points = item.Points;
            model.Remark = item.Remark;
            model.RefId = item.RefId;
            model.RemainPoints = item.RemainPoints;
            model.SceneId = item.SceneId;
            model.SceneName = item.SceneName;
            model.BizTypeName = item.BizTypeName;
            model.BizAccountName = item.BizAccountName;

            return model;
        }

        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Mc.ClientUser.API.ContractModel.GetZsskHuiDouDetailCResponse> ZsskGetHuiDouDetail([FromBody] ContractModel.GetZsskHuiDouDetailCRequest request)
        {
            ContractModel.GetZsskHuiDouDetailCResponse result = new ContractModel.GetZsskHuiDouDetailCResponse();
            result.Data = new ContractModel.ZsskHuiDouTransCModel();

            GetZsskHuiDouDetailRequest getZsskHuiDouDetailRequest = new GetZsskHuiDouDetailRequest()
            {
                MallID = request.MallID,
                UserID = UID,
                TransID=request.TransID,
                TransType=request.TransType,
            };

            //荟豆详情列表
            var detailResponse = await Service.Client.APIClient.GetInstance.ZsskGetHuiDouDetailAsync(getZsskHuiDouDetailRequest);
            if (detailResponse.Code != CodeEnum.Success.GetValue())
            {
                result.Code = detailResponse.Code;
                result.Message = detailResponse.Message;
                return result;
            }
            if (detailResponse.Data == null)
            {
                return result;
            }
            var item = detailResponse.Data;
            var model = new ContractModel.ZsskHuiDouTransCModel();

            model.OneUserId = item.OneUserId;
            model.TransId = item.TransId;
            model.TransType = item.TransType;
            model.TransTime = item.TransTime;
            model.ExpirationTime = item.ExpirationTime;
            model.Points = item.Points;
            model.Remark = item.Remark;
            model.RefId = item.RefId;
            model.RemainPoints = item.RemainPoints;
            model.SceneId = item.SceneId;
            model.SceneName = item.SceneName;
            model.BizTypeName = item.BizTypeName;
            model.BizAccountName = item.BizAccountName;

            model.OrderNo = item.OrderNo;
            model.ShopName = item.ShopName;
            model.Amount = item.Amount;
            
            if (item.TradeTime.HasValue)
            {
                model.TradeTime = item.TradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                model.TradeTime = "";
            }

            model.TotalAmount = item.TotalAmount;

            result.Data = model;
            return result;
        }

        #endregion
    }
}