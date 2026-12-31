using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service
{
    /// <summary>
    /// 付费会员操作 service
    /// </summary>
    public class MemberPlusOperateService
    {
        #region 初始化
        /// <summary>
        /// 付费会员 - 异步仓储
        /// </summary>
        private readonly MemberPlusRepositoryAsync MemberPlusRepAsync;
        /// <summary>
        /// 付费会员生命周期 - 异步仓储
        /// </summary>
        private readonly MemberPlusLifeCycleRepositoryAsync MemberPlusLifeCycleRepAsync;
        /// <summary>
        /// 付费会员通知任务表
        /// </summary>
        private readonly MemberPlusNotifyTaskRepositoryAsync MemberPlusNotifyTaskRepAsync;

        public MemberPlusOperateService(MemberPlusRepositoryAsync memberPlusRepositoryAsync, MemberPlusLifeCycleRepositoryAsync memberPlusLifeCycleRepositoryAsync
            , MemberPlusNotifyTaskRepositoryAsync memberPlusNotifyTaskRepositoryAsync)
        {
            this.MemberPlusRepAsync = memberPlusRepositoryAsync;
            this.MemberPlusLifeCycleRepAsync = memberPlusLifeCycleRepositoryAsync;
            this.MemberPlusNotifyTaskRepAsync = memberPlusNotifyTaskRepositoryAsync;
        }
        #endregion

        #region 冻结/解冻 付费会员
        /// <summary>
        /// 冻结/解冻 指定的一个付费会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Freeze(FreezeRequest request)
        {
            ResponseModel response = new ResponseModel();

            #region 入参校验
            if (request == null || request.MallID <= 0 || (request.MemberPlusID <= 0 && request.UserID <= 0)
                || (request.Freeze != 0 && request.Freeze != 1) || request.OperateID <= 0 || string.IsNullOrWhiteSpace(request.OperateName))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #endregion

            #region 基础数据获取及校验
            var checkDataResponse = await FreezeCheckData(request);
            if (checkDataResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkDataResponse.Code;
                response.Message = checkDataResponse.Message;
                return response;
            }
            MemberPlus memberPlus = checkDataResponse.Data;
            #endregion

            #region 冻结/解冻 付费会员
            memberPlus.Status = request.Freeze;
            memberPlus.UpdatorID = request.OperateID;
            memberPlus.Updator = request.OperateName;
            memberPlus.UpdateTime = DateTime.Now;
            await MemberPlusRepAsync.Freeze(memberPlus.ID, memberPlus.Status, memberPlus.UpdatorID, memberPlus.Updator, memberPlus.UpdateTime);
            #endregion

            //记录 付费会员 生命周期 和 状态变更通知任务
            await FreezeSaveLog(memberPlus, request.Desc);

            return response;
        }

        #region 付费会员 冻结/解冻 数据获取及校验
        /// <summary>
        /// 付费会员 冻结/解冻 数据获取及校验
        /// </summary>
        /// <param name="request">付费会员 冻结/解冻 接口入参DTO</param>
        /// <returns></returns>
        private async Task<ResponseModel<MemberPlus>> FreezeCheckData(FreezeRequest request)
        {
            ResponseModel<MemberPlus> response = new ResponseModel<MemberPlus>();

            if (request.MemberPlusID > 0)
            {
                response.Data = await MemberPlusRepAsync.GetByID(request.MallID, request.MemberPlusID);
            }
            else
            {
                response.Data = await MemberPlusRepAsync.GetUseByUID(request.MallID, request.UserID);
            }
            if (response.Data == null)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #region 冻结/解冻 状态判断
            if (request.Freeze == response.Data.Status)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "当前付费会员已处于此状态，无法变更";
                return response;
            }
            #endregion

            return response;
        }
        #endregion

        /// <summary>
        /// 付费会员 冻结/解冻 记录生命周期 和 状态变更通知任务
        /// </summary>
        /// <param name="memberPlus">付费会员实体</param>
        /// <param name="desc">冻结/解冻 描述</param>
        /// <returns></returns>
        private async Task FreezeSaveLog(MemberPlus memberPlus, string desc)
        {
            #region 记录 付费会员 生命周期
            MemberPlusOperateType operateType = MemberPlusOperateType.Freeze;
            if (memberPlus.Status == 1)
            {
                operateType = MemberPlusOperateType.UnFreeze;
            }
            MemberPlusLifeCycle memberPlusLifeCycle = new MemberPlusLifeCycle()
            {
                MallID = memberPlus.MallID,
                MemberPlusID = memberPlus.ID,
                OperateID = memberPlus.UpdatorID,
                OperateName = memberPlus.Updator,
                OperateTime = memberPlus.UpdateTime,
                Desc = desc,
                MemberPlusOperateType = operateType
            };
            await MemberPlusLifeCycleRepAsync.Add(memberPlusLifeCycle);
            #endregion

            #region 保存付费会员状态变更通知任务表
            MemberPlusNotifyTask memberProNotifyTask = new MemberPlusNotifyTask()
            {
                MallID = memberPlus.MallID,
                MemberPlusID = memberPlus.ID,
                OperateType = operateType,
                Desc = desc
            };
            await MemberPlusNotifyTaskRepAsync.Add(memberProNotifyTask);
            #endregion
        }
        #endregion
    }
}
