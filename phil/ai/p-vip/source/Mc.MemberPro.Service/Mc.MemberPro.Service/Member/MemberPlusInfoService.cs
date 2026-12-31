using Mc.MemberPro.Business;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service
{
    /// <summary>
    /// 付费会员 service
    /// </summary>
    public class MemberPlusInfoService
    {
        #region 初始化
        /// <summary>
        /// 付费会员 - 异步仓储
        /// </summary>
        private readonly MemberPlusRepositoryAsync MemberPlusRepAsync;

        /// <summary>
        /// 付费会员卡级 - 异步仓储
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        /// <summary>
        /// 付费会员订单 - 异步仓储
        /// </summary>
        private readonly OrderRepositoryAsync orderRepositoryAsync;

        public MemberPlusInfoService(MemberPlusRepositoryAsync memberPlusRepositoryAsync, CardLevelRepo cardLevelRepo, OrderRepositoryAsync orderRepositoryAsync)
        {
            this.MemberPlusRepAsync = memberPlusRepositoryAsync;
            this.cardLevelRepo = cardLevelRepo;
            this.orderRepositoryAsync = orderRepositoryAsync;
        }
        #endregion

        #region 获取某个用户的付费会员信息/获取指定用户是否为付费会员
        /// <summary>
        /// 获取某个用户的付费会员信息/获取指定用户是否为付费会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetInfoByUIDModel>> GetInfoByUID(GetInfoByUIDRequest request)
        {
            ResponseModel<GetInfoByUIDModel> response = new ResponseModel<GetInfoByUIDModel>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #endregion

            //获取指定用户的付费会员信息
            var memberPlus = await MemberPlusRepAsync.GetUseByUID(request.MallID, request.UserID);

            #region 拼接返回参数
            if (memberPlus != null)
            {
                response.Data = Mc.Util.ModelConverter.ConvertObject<MemberPlus, GetInfoByUIDModel>(memberPlus);
            }
            if (response.Data == null)
            {
                response.Data = new GetInfoByUIDModel();
            }

            //获取卡级信息
            if (memberPlus != null)
            {
                var cardLevel = await cardLevelRepo.GetAsync(A => A.ID == memberPlus.CardLevelID);
                if (cardLevel != null)
                {
                    response.Data.CardLevelName = cardLevel.CardLevelName;
                    response.Data.EstSavedMoney = cardLevel.EstSavedMoney;
                    response.Data.Photo = cardLevel.Photo;
                }
            }

            //当前生效中周期的开始时间，结束时间处理
            await GetInfoByUID_CurrentPeriodTime(request, memberPlus, response);

            //付费会员状态处理
            response.Data.MemberPlusStatus = MemberPlusBusiness.GetInstance.ChangeStatusToExternal(memberPlus);
            #endregion

            return response;
        }

        #region 当前生效中周期的开始时间，结束时间处理
        /// <summary>
        /// 当前生效中周期的开始时间，结束时间处理
        /// </summary>
        /// <param name="request">获取某个用户的付费会员信息/获取指定用户是否为付费会员 接口入参</param>
        /// <param name="memberPlus">用户付费会员信息实体</param>
        /// <param name="response">接口返回值</param>
        /// <returns></returns>
        private async Task GetInfoByUID_CurrentPeriodTime(GetInfoByUIDRequest request, MemberPlus memberPlus, ResponseModel<GetInfoByUIDModel> response)
        {
            if (memberPlus == null) { return; }

            var OrderList = await orderRepositoryAsync.GetListByUIDAndOrderTime(request.MallID, request.UserID, memberPlus.EnableTime);
            if (OrderList != null && OrderList.Count > 0)
            {
                foreach (var order in OrderList)
                {
                    if (order.EnableTime < DateTime.Now && order.ExpireTime > DateTime.Now)
                    {
                        response.Data.CurrentPeriodEnableTime = order.EnableTime;
                        response.Data.CurrentPeriodExpireTime = order.ExpireTime;
                        break;
                    }
                }
            }
        }
        #endregion

        #endregion
    }
}
