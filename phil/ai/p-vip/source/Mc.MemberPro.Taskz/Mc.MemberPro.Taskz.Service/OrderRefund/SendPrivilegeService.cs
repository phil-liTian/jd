using Mc.ClientUser.Service.ContractModel;
using Mc.CouponCenter.Enum;
using Mc.HF.ContractModels;
using Mc.MemberPro.Business;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Entity.Orders;
using Mc.MemberPro.Taskz.Repository.Orders;
using Mc.MemberPro.Taskz.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 付费会员发放权益service
    /// </summary>
    public class SendPrivilegeService
    {
        #region Init
        /// <summary>
        /// 退单表仓储
        /// </summary>
        private OrderRefundRepository orderRefundRep;

        /// <summary>
        /// 会员发放权益作废任务表 仓储
        /// </summary>
        private InvalidPrivilegeTaskRepository invalidPrivilegeTaskRep;

        /// <summary>
        /// 会员发放权益表 仓储
        /// </summary>
        private MemberSendPrivilegeRepository memberSendPrivilegeRep;

        private LogService logService;

        public SendPrivilegeService(OrderRefundRepository orderRefundRepository, InvalidPrivilegeTaskRepository invalidPrivilegeTaskRepository
            , MemberSendPrivilegeRepository memberSendPrivilegeRepository, LogService logService)
        {
            this.orderRefundRep = orderRefundRepository;
            this.invalidPrivilegeTaskRep = invalidPrivilegeTaskRepository;
            this.memberSendPrivilegeRep = memberSendPrivilegeRepository;
            this.logService = logService;
        }
        #endregion

        /// <summary>
        /// 退款单对应发放权益作废任务 最大执行次数
        /// </summary>
        private const int SEND_INVALID_TASK_MAX_COUNT = 3;


        #region 退款单对应发放权益作废任务
        /// <summary>
        /// 退款单对应发放权益作废任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> SendInvalid()
        {
            #region 获取一条待处理任务
            InvalidPrivilegeTask task = await invalidPrivilegeTaskRep.FindOneWait(SEND_INVALID_TASK_MAX_COUNT);
            if (task == null)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }
            if (task.InvalidDetailList == null)
            {
                task.InvalidDetailList = new List<InvalidPrivilegeDetail>();
            }
            #endregion

            //获取对应退款单
            OrderRefund refund = await orderRefundRep.GetByID(task.RefundNo);
            if (refund.PrivilegeIDList == null || refund.PrivilegeIDList.Count == 0)
            {
                //任务执行成功
                await logService.AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Operate, null, "该退款单没有需要作废的权益", refund.CreatorID, refund.Creator);
                return await TaskSuccess(task, $"该任务（ID：{task.ID}）没有需要作废的权益");
            }

            //发放权益ID过滤
            List<long> privilegeIDList = GetFilterMspID(task, refund);

            //获取其对应的所有权益信息
            List<MemberSendPrivilege> privilegeList = await memberSendPrivilegeRep.GetListByIDs(privilegeIDList);
            if (privilegeList.Count == 0)
            {
                //任务执行成功
                await logService.AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Operate, null, "该退款单没有需要作废的权益", refund.CreatorID, refund.Creator);
                return await TaskSuccess(task, $"该任务（ID：{task.ID}）未找到任务对应还需要处理的会员发放权益信息");
            }

            //券类型奖励处理
            await CouponInvalid(task, privilegeList, refund);

            //积分类型奖励处理
            await BonusInvalid(task, privilegeList, refund);

            //处理任务结果
            return await TaskFinish(task, refund);
        }

        /// <summary>
        /// 任务执行成功
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="msg">消息实体</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> TaskSuccess(InvalidPrivilegeTask task, string msg)
        {
            await invalidPrivilegeTaskRep.Success(task.ID, task.InvalidDetailList, msg);
            return JobResponse.Ok(null, msg);
        }

        /// <summary>
        /// 任务执行结束
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="refund">任务对应退单实体</param>
        /// <param name="privilegeList">退单对应权益发放实体集合</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> TaskFinish(InvalidPrivilegeTask task, OrderRefund refund)
        {
            TaskExecuteStatus executeStatus = TaskExecuteStatus.Success;
            foreach (long privilegeID in refund.PrivilegeIDList)
            {
                InvalidPrivilegeDetail invalidDetail = task.InvalidDetailList.FirstOrDefault(x => x.MSPID == privilegeID);
                //有一条权益没有成功作废，整条任务都算做失败
                if (invalidDetail == null || !invalidDetail.InvalidResult)
                {
                    executeStatus = TaskExecuteStatus.Fail;
                    continue;
                }

                //将对应权益置为已作废
                await memberSendPrivilegeRep.Invalid(privilegeID, refund.ID, invalidDetail.BackQuantity, refund.CreatorID, refund.Creator);
            }

            //结束任务
            await invalidPrivilegeTaskRep.Finish(task.ID, task.InvalidDetailList, executeStatus, "执行结束");

            int code = (int)(executeStatus == TaskExecuteStatus.Success ? Code.CodeEnum.Success : Code.CodeEnum.Fail);
            return JobResponse.Create(null, code, "执行结束");
        }

        /// <summary>
        /// 发放权益ID过滤
        /// </summary>
        /// <param name="task"></param>
        /// <param name="refund"></param>
        private List<long> GetFilterMspID(InvalidPrivilegeTask task, OrderRefund refund)
        {
            if (task.InvalidDetailList.Count == 0)
            {
                return refund.PrivilegeIDList;
            }

            //从中剔除所有已经作废成功的权益，仅处理未成功的
            List<long> mspIDs = task.InvalidDetailList.Where(x => x.InvalidResult).Select(x => x.MSPID).ToList();
            if (mspIDs.Count > 0)
            {
                return refund.PrivilegeIDList.Where(x => !mspIDs.Contains(x)).ToList();
            }

            return refund.PrivilegeIDList;
        }

        #region 积分扣除
        /// <summary>
        /// 积分扣除
        /// </summary>
        /// <param name="task"></param>
        /// <param name="privilegeList"></param>
        /// <param name="refund"></param>
        /// <returns></returns>
        private async Task<JobResponse<string>> BonusInvalid(InvalidPrivilegeTask task, List<MemberSendPrivilege> privilegeList, OrderRefund refund)
        {
            List<MemberSendPrivilege> bonusPrivilegeList = privilegeList.Where(x => x.ResourceType == Enum.PrivilegeResourceType.integral).ToList();
            if (bonusPrivilegeList.Count == 0)
            {
                return JobResponse.Ok(null, "没有积分类型的权益需要作废");
            }

            List<bool> resultList = new List<bool>(bonusPrivilegeList.Count);
            foreach (MemberSendPrivilege bonusPrivilege in bonusPrivilegeList)
            {
                InvalidPrivilegeDetail invalidDetail = GetInvalidDetail(task, bonusPrivilege);

                //调用券作废接口
                double bonus = bonusPrivilege.Quantity - bonusPrivilege.BackQuantity;
                resultList.Add(await CallBonusReturn(invalidDetail, refund, bonus));
            }

            string msg = $"退款作废权益，共要作废 {resultList.Count} 笔积分，成功 {resultList.Count(x => x)} 笔，失败 {resultList.Count(x => !x)} 笔";
            await logService.AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Operate, null, msg, refund.CreatorID, refund.Creator);

            return JobResponse.Ok(null, "处理完成");
        }


        /// <summary>
        /// 调用积分退还接口
        /// </summary>
        /// <param name="invalidDetail">任务中的当前权益明细</param>
        /// <param name="refund">退单实体</param>
        /// <param name="bonus">要扣除的积分</param>
        /// <returns>每笔积分作废结果集合（List<bool>）</returns>
        private async Task<bool> CallBonusReturn(InvalidPrivilegeDetail invalidDetail, OrderRefund refund, double bonus)
        {
            //如果未作废成功且没有作废失败的原因，则表示为第一次去作废，此时正常作废即可，否则就需要去作废用户的剩余可用积分
            if (!invalidDetail.InvalidResult && string.IsNullOrWhiteSpace(invalidDetail.InvalidFailDesc))
            {
                //调用扣积分接口
                var response = await CallModifyVipBonus(invalidDetail, refund, bonus);
                if (response.Code == (int)Code.CodeEnum.Success)
                {
                    return HandleInvalidDetail(invalidDetail, bonus, true, "扣除成功");
                }
                return HandleInvalidDetail(invalidDetail, 0, false, response.Message);
            }
            else
            {
                //积分不足，则尝试扣除剩余部分可用的积分
                double remainBonus = await GetBonusByUser(refund.MallID, refund.UserID);
                if (remainBonus <= 0)
                {
                    return HandleInvalidDetail(invalidDetail, 0, false, "尝试扣除剩余积分时，获取到的剩余积分为0");
                }
                //如果用户剩余积分超出当前可用积分，则还是只用扣除作废积分即可
                if (remainBonus >= bonus)
                {
                    remainBonus = bonus;
                }

                //再次调用扣积分接口，去扣除剩余积分
                var againResponse = await CallModifyVipBonus(invalidDetail, refund, remainBonus);
                if (againResponse.Code == (int)Code.CodeEnum.Success)
                {
                    return HandleInvalidDetail(invalidDetail, remainBonus, true, "扣除成功");
                }
                return HandleInvalidDetail(invalidDetail, 0, false, againResponse.Message);
            }
        }

        /// <summary>
        /// 调用积分扣减接口
        /// </summary>
        /// <param name="invalidDetail"></param>
        /// <param name="refund"></param>
        /// <param name="bonus"></param>
        /// <returns></returns>
        private async Task<BonusPostResponse> CallModifyVipBonus(InvalidPrivilegeDetail invalidDetail, OrderRefund refund, double bonus)
        {
            var request = new BonusPostRequest()
            {
                Bonus = -Math.Abs(bonus),
                BonusAction = ClientUser.Enum.BonusAction.MemberPro_Rights_Return,
                MallID = refund.MallID,
                UserID = refund.UserID,
                Reason = "退款",
                CreatorID = refund.CreatorID,
                Creator = refund.Creator,
                RefID = invalidDetail.IdentityID
            };
            invalidDetail.Request = Newtonsoft.Json.JsonConvert.SerializeObject(request);

            try
            {
                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(request);
                invalidDetail.Response = Newtonsoft.Json.JsonConvert.SerializeObject(response);
                return response;
            }
            catch (Exception ex)
            {
                var response = new BonusPostResponse() { Code = -1, Message = $"扣除积分失败，错误：{ex.ToString()}" };
                invalidDetail.Response = Newtonsoft.Json.JsonConvert.SerializeObject(response);
                return response;
            }
        }

        /// <summary>
        /// 获取指定用户的可用积分
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private async Task<double> GetBonusByUser(long mallID, long userID)
        {
            var request = new MallCardGetRequest()
            {
                MallID = mallID,
                UserID = userID,
                ISRealBonus = true,
            };
            try
            {
                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
                if (response.Data == null)
                {
                    return 0;
                }
                return response.Data.Bonus;
            }
            catch { }

            return 0;
        }

        ///// <summary>
        ///// 调用积分退还接口
        ///// </summary>
        ///// <param name="task"></param>
        ///// <param name="bonusPrivilegeList"></param>
        ///// <param name="refund"></param>
        ///// <returns>每笔积分作废结果集合（List<bool>）</returns>
        //private async Task<List<bool>> CallBonusReturn(InvalidPrivilegeTask task, List<MemberSendPrivilege> bonusPrivilegeList, OrderRefund refund)
        //{
        //    List<InvalidPrivilegeDetail> invalidDetailList = new List<InvalidPrivilegeDetail>(bonusPrivilegeList.Count);
        //    var request = new ModifyVipBonusBatchRequest()
        //    {
        //        ModifyVipBonusList = new List<ModifyVipBonusCModel>(bonusPrivilegeList.Count)
        //    };
        //    foreach (MemberSendPrivilege privilege in bonusPrivilegeList)
        //    {
        //        InvalidPrivilegeDetail invalidDetail = GetInvalidDetail(task, privilege);
        //        invalidDetailList.Add(invalidDetail);

        //        request.ModifyVipBonusList.Add(new ModifyVipBonusCModel()
        //        {
        //            Bonus = -Math.Abs(privilege.Quantity),
        //            BonusAction = ClientUser.Enum.BonusAction.MemberPro_Rights_Return,
        //            MallID = privilege.MallID,
        //            UserID = privilege.UserID,
        //            Reason = "退款",
        //            CreatorID = refund.CreatorID,
        //            Creator = refund.Creator,
        //            RefID = invalidDetail.IdentityID
        //        });
        //    }

        //    string requestJson = Newtonsoft.Json.JsonConvert.SerializeObject(request);

        //    //积分作废结果集合
        //    List<bool> resultList = new List<bool>(invalidDetailList.Count);
        //    try
        //    {
        //        //批量调用
        //        var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusBatchAsync(request);
        //        string responseJson = Newtonsoft.Json.JsonConvert.SerializeObject(response);

        //        foreach (InvalidPrivilegeDetail invalidDetail in invalidDetailList)
        //        {
        //            invalidDetail.Request = requestJson;
        //            invalidDetail.Response = responseJson;

        //            if (response.Data.ReturnList == null || response.Data.ReturnList.Count == 0)
        //            {
        //                resultList.Add(HandleInvalidDetail(invalidDetail, false, "未获取到任何退还结果"));
        //                continue;
        //            }

        //            ModifyVipBonusR modifyModel = response.Data.ReturnList.FirstOrDefault(x => x.RefID == invalidDetail.IdentityID);
        //            if (modifyModel == null)
        //            {
        //                resultList.Add(HandleInvalidDetail(invalidDetail, false, "未找到对应退还结果"));
        //                continue;
        //            }

        //            bool invalidResult = modifyModel.Code == (int)Code.CodeEnum.Success || modifyModel.Code == (int)Code.CodeEnum.RepeatSubmit;
        //            resultList.Add(HandleInvalidDetail(invalidDetail, invalidResult, modifyModel.Msg));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        resultList = new List<bool>(invalidDetailList.Count);
        //        foreach (InvalidPrivilegeDetail invalidDetail in invalidDetailList)
        //        {
        //            invalidDetail.Request = requestJson;
        //            resultList.Add(HandleInvalidDetail(invalidDetail, false, ex.ToString()));
        //        }
        //    }

        //    return resultList;
        //}
        #endregion

        #region 券作废
        /// <summary>
        /// 券作废
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="privilegeList">任务对应的全量发放权益实体集合</param>
        /// <param name="refund">任务对应的退单实体</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> CouponInvalid(InvalidPrivilegeTask task, List<MemberSendPrivilege> privilegeList, OrderRefund refund)
        {
            List<MemberSendPrivilege> couponPrivilegeList = privilegeList.Where(x => x.ResourceType == Enum.PrivilegeResourceType.Coupon).ToList();
            if (couponPrivilegeList.Count == 0)
            {
                return JobResponse.Ok(null, "没有券类型的权益需要作废");
            }

            List<bool> resultList = new List<bool>(couponPrivilegeList.Count);
            foreach (MemberSendPrivilege couponPrivilege in couponPrivilegeList)
            {
                InvalidPrivilegeDetail invalidDetail = GetInvalidDetail(task, couponPrivilege);

                //调用券作废接口
                resultList.Add(await CallCouponInvalid(invalidDetail, refund, couponPrivilege));
            }
            string msg = $"退款作废权益，共要作废 {resultList.Count} 张券，成功 {resultList.Count(x => x)} 张，失败 {resultList.Count(x => !x)} 张";
            await logService.AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Operate, null, msg, refund.CreatorID, refund.Creator);

            return JobResponse.Ok(null, "处理完成");
        }

        /// <summary>
        /// 调用券作废
        /// </summary>
        /// <param name="invalidDetail">任务中该条权益对应的作废信息实体</param>
        /// <param name="refund">任务对应的退单实体</param>
        /// <param name="couponPrivilege">券权益</param>
        /// <returns></returns>
        private async Task<bool> CallCouponInvalid(InvalidPrivilegeDetail invalidDetail, OrderRefund refund, MemberSendPrivilege couponPrivilege)
        {

            //调用券作废接口，作废指定三级渠道对应的券

            var request = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByVCodesParam()
            {
                ChangeChannel = CouponChangeChannelV2.MemberPro,
                ChangePlatform = CouponChangePlatformV2.Web,
                ChangePeopleID = refund.CreatorID, //作废人应该是提交退款的人
                ChangePeople = refund.Creator,
                VCodes = new List<string>() { couponPrivilege.CouponVCode },
                MallID = refund.MallID,
                UID = refund.UserID,
            };

            try
            {
                var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByVCodesAsync(request);
                invalidDetail.Request = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                invalidDetail.Response = Newtonsoft.Json.JsonConvert.SerializeObject(response);

                if (response.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return HandleInvalidDetail(invalidDetail, 0, false, response.Message);
                }
                if (response.Data == null || response.Data.Count == 0)
                {
                    return HandleInvalidDetail(invalidDetail, 0, false, "返回结果的Data中没有值");
                }

                //一次作废一个券码，所以结果集中只会有一张券
                Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDModel invalidModel = response.Data.First();
                if (invalidModel.Code != Coupon.API.ClientCode.APIClientCode.Success && invalidModel.Code != Coupon.API.ClientCode.APIClientCode.CancelCouponAgain)
                {
                    return HandleInvalidDetail(invalidDetail, 0, false, invalidModel.CodeMsg);
                }

                return HandleInvalidDetail(invalidDetail, 1, true, "作废成功");
            }
            catch (Exception ex)
            {
                return HandleInvalidDetail(invalidDetail, 0, false, "作废报错，错误：" + ex.ToString());
            }

            ////调用券作废接口，作废指定三级渠道对应的券
            //var request = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
            //{
            //    ChangeChannel = CouponChangeChannelV2.MemberPro,
            //    ChangePlatform = CouponChangePlatformV2.Web,
            //    ChangePeopleID = refund.CreatorID, //作废人应该是提交退款的人
            //    ChangePeople = refund.Creator,
            //    IsAllSuccess = false,
            //    MallID = refund.MallID,
            //    UID = refund.UserID,
            //    BussinessID = couponPrivilege.ThirdPartyID3
            //};
            //try
            //{
            //    var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(request);

            //    invalidDetail.Request = Newtonsoft.Json.JsonConvert.SerializeObject(request);
            //    invalidDetail.Response = Newtonsoft.Json.JsonConvert.SerializeObject(response);

            //    if (response.Code != Coupon.API.ClientCode.APIClientCode.Success)
            //    {
            //        return HandleInvalidDetail(invalidDetail, 0, false, response.Message);
            //    }
            //    if (response.Data == null || response.Data.Count == 0)
            //    {
            //        return HandleInvalidDetail(invalidDetail, 0, false, "返回结果的Data中没有值");
            //    }

            //    //按照跟IMS确认的，一个BusinessID只会对应一张券
            //    Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDModel invalidModel = response.Data.First();
            //    if (invalidModel.Code != Coupon.API.ClientCode.APIClientCode.Success && invalidModel.Code != Coupon.API.ClientCode.APIClientCode.CancelCouponAgain)
            //    {
            //        return HandleInvalidDetail(invalidDetail, 0, false, invalidModel.CodeMsg);
            //    }

            //    return HandleInvalidDetail(invalidDetail, 1, true, "作废成功");
            //}
            //catch (Exception ex)
            //{
            //    return HandleInvalidDetail(invalidDetail, 0, false, "作废报错，错误：" + ex.ToString());
            //}
        }
        #endregion

        /// <summary>
        /// 获取当前作废任务明细对象
        /// </summary>
        /// <param name="task">任务</param>
        /// <param name="privilege">发放权益实体</param>
        /// <returns></returns>
        private static InvalidPrivilegeDetail GetInvalidDetail(InvalidPrivilegeTask task, MemberSendPrivilege privilege)
        {
            InvalidPrivilegeDetail invalidDetail = task.InvalidDetailList.FirstOrDefault(x => x.MSPID == privilege.ID);
            if (invalidDetail == null)
            {
                invalidDetail = new InvalidPrivilegeDetail()
                {
                    MSPID = privilege.ID,
                    IdentityID = Guid.NewGuid().ToString().Replace("-", "")
                };
                task.InvalidDetailList.Add(invalidDetail);
            }
            invalidDetail.UpdateTime = DateTime.Now;

            return invalidDetail;
        }

        /// <summary>
        /// 任务的权益作废明细赋值
        /// </summary>
        /// <param name="invalidDetail"></param>
        /// <param name="invalidResult"></param>
        /// <param name="invalidFailDesc"></param>
        private bool HandleInvalidDetail(InvalidPrivilegeDetail invalidDetail, double backQuantity, bool invalidResult, string invalidFailDesc)
        {
            invalidDetail.BackQuantity = backQuantity;
            invalidDetail.InvalidResult = invalidResult;
            invalidDetail.InvalidFailDesc = invalidFailDesc;
            invalidDetail.UpdateTime = DateTime.Now;

            return invalidResult;
        }
        #endregion
    }
}
