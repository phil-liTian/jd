using Mc.CardVoucher.ContractModel.DTO.Taskz.MPSend;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.MpSend
{
    /// <summary>
    /// 后台发券Service
    /// </summary>
    public class MPSendCouponService
    {
        #region GetInstance
        private static Lazy<MPSendCouponService> _lazy = new Lazy<MPSendCouponService>(() => { return new MPSendCouponService(); });
        public static MPSendCouponService GetInstance => _lazy.Value;
        private MPSendCouponService() { }
        #endregion

        #region Init
        /// <summary>
        /// 后台发券调用发券接口请求任务表 异步仓储
        /// </summary>
        private MPSendRequestTaskRepositoryAsync MPSendRTRepAsync => RepositoryContainer.Resolve<MPSendRequestTaskRepositoryAsync>();

        /// <summary>
        /// 后台发券任务表 - 异步仓储
        /// </summary>
        private MPPutInCouponRuleRepositoryAsync MPPICRRepAsync => RepositoryContainer.Resolve<MPPutInCouponRuleRepositoryAsync>();

        /// <summary>
        /// 后台发券的每张券发放结果信息表 - 异步仓储
        /// </summary>
        private MPPutInInfoTRuleInfoRepositoryAsync MPPICInfoRepAsync => RepositoryContainer.Resolve<MPPutInInfoTRuleInfoRepositoryAsync>();

        /// <summary>
        /// 后台发券结束后的给用户发送消息聚合任务表 仓储实例
        /// </summary>
        private MpSendMsgGroupTaskRepository mpSendMsgGroupTaskRepAsync => RepositoryContainer.Resolve<MpSendMsgGroupTaskRepository>();

        /// <summary>
        /// 后台发券任务发券结束后给对应用户推送消息通知任务表 仓储实例
        /// </summary>
        private MpSendUserMsgTaskRepository mpSendUserMsgTaskRepAsync => RepositoryContainer.Resolve<MpSendUserMsgTaskRepository>();
        #endregion

        #region 后台发券（调用发券接口进行发券）
        /// <summary>
        /// 后台发券（调用发券接口进行发券）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> SendCoupon(JobRequestString request)
        {
            #region 获取对应任务数据
            var task = await MPSendRTRepAsync.GetByLock(request.Data);
            if (task == null) { return await TaskExistsHandle(request.Data); }
            #endregion

            #region 调用发券接口
            List<SendCouponModel> couponModelList = await CallCoupon(task);
            if (couponModelList == null)
            {
                await MPSendRTRepAsync.Fail(task);
                return JobResponse.Bad(request.Data, "调用发券接口失败，具体结果见关联任务数据");
            }
            #endregion

            #region 处理发券结果
            await HandCouponResult(task, couponModelList);
            #endregion

            #region 完成任务
            await MPSendRTRepAsync.Finish(task.ID);
            #endregion

            //返回任务执行成功结果
            return JobResponse.Ok(task.ID, string.Format("任务执行成功"));
        }

        #region 没有锁定到的任务返回结果处理
        /// <summary>
        /// 没有锁定到的任务返回结果处理
        /// </summary>
        /// <param name="taskID">任务ID</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> TaskExistsHandle(string taskID)
        {
            bool taskExists = await MPSendRTRepAsync.ExistsByID(taskID);
            if (taskExists)
            {
                //如果任务还存在，则表示已经被锁住了，本次无法执行
                return JobResponse.Bad(taskID, "任务已锁住，本次无法执行");
            }
            else
            {
                return JobResponse.Ok(taskID, "未找到到对应任务，直接完成");
            }
        }
        #endregion

        #region 调用发券接口
        /// <summary>
        /// 调用发券接口
        /// </summary>
        /// <param name="task">调用发券任务实体</param>
        /// <returns></returns>
        private async Task<List<SendCouponModel>> CallCoupon(MPSendRequestTask task)
        {
            try
            {
                //调用发券接口
                SendCouponParam sendParam = JsonConvert.DeserializeObject<SendCouponParam>(task.CouponRequestJson);
                var sendCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendParam);
                //保存发券信息
                task.CouponResponseJson = JsonConvert.SerializeObject(sendCouponResult);
                return sendCouponResult.Data;
            }
            catch (Exception ex)
            {
                task.CouponResponseJson = ex.ToString();
                return null;
            }
        }
        #endregion

        #region 处理发券结果
        //后台发券所有结束的投放状态
        private List<MPPutInState> finishPutInStateList = new List<MPPutInState>() { MPPutInState.Success, MPPutInState.PartSuccess, MPPutInState.AllFail };
        /// <summary>
        /// 处理发券结果
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="couponModelList">发券接口返回结果实体</param>
        private async Task HandCouponResult(MPSendRequestTask task, List<SendCouponModel> couponModelList)
        {
            //获取其对应的后台发券任务实体
            MPPutInCouponRule mppicr = await MPPICRRepAsync.GetByID(task.MPPutInCouponRuleID);

            //反序列化此次发券的投放信息集合
            List<GetPutListByIDsModel> picmList = JsonConvert.DeserializeObject<List<GetPutListByIDsModel>>(task.PICMListJson);
            //反序列化此次发券的用户集合
            List<TupleUserItem> userItemList = JsonConvert.DeserializeObject<List<TupleUserItem>>(task.UserItemListJson);

            //发券失败需要返还库存
            List<PutInCouponEntity> resetPutList = new List<PutInCouponEntity>();

            //发券结果信息集合
            List<MPPutInInfoTRuleInfo> sendInfoList = new List<MPPutInInfoTRuleInfo>();

            int successCount = 0;   //本次发券成功的数量
            int failCount = 0;      //本次发券失败的数量
            #region 循环处理每张券的发放结果
            foreach (var couponModel in couponModelList)
            {
                //增加发券详细数据
                MPPutInInfoTRuleInfo infoEntity = new MPPutInInfoTRuleInfo()
                {
                    MallID = task.MallID,
                    MPPutInCouponRuleID = task.MPPutInCouponRuleID,
                    IsEnable = true,
                    IsSend = true
                };
                sendInfoList.Add(infoEntity);

                //发券成功
                if (couponModel.Code == Coupon.API.ClientCode.APIClientCode.Success || couponModel.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                {
                    infoEntity.IsSuccess = true;
                    ////更新投放成功的数量
                    //await mppicrRepAsync.UpdateSuccessCount(mppicrID);
                    successCount++;
                    infoEntity.Desc = "成功";
                }
                else  //发券失败
                {
                    infoEntity.Desc = "返回失败" + couponModel.CodeMsg;
                    infoEntity.IsSuccess = false;
                    ////更新投放失败的数量
                    //await mppicrRepAsync.UpdateFailCount(mppicr.ID);
                    failCount++;
                }

                //拼接用户信息
                HandUserInfo(couponModel, infoEntity, userItemList);

                if (!infoEntity.IsSuccess.Value)
                {
                    //发券失败后拼接退还库存数据
                    HandResetPut(resetPutList, picmList, couponModel.PICMID, mppicr);
                }
                else
                {
                    //记录到用户推送任务表中（先记录，任务不是现在就去执行）
                    await mpSendUserMsgTaskRepAsync.Add(infoEntity);
                }
            }
            #endregion

            //保存发券结果明细
            await MPPICInfoRepAsync.AddBatch(sendInfoList);

            //退还库存（如果有发券失败的）
            await ResetPutStore(resetPutList, mppicr);

            //更新发券结果
            MPPutInCouponRule finalMppicr = await MPPICRRepAsync.UpdateSend(mppicr.ID, successCount, failCount);

            //如果发券结束（整条后台发券任务都结束了）
            if (finishPutInStateList.Contains(finalMppicr.PutInState))
            {
                await mpSendMsgGroupTaskRepAsync.Add(finalMppicr.MallID, finalMppicr.ID);
            }
        }

        #region 处理需要退还库存的数据
        /// <summary>
        /// 处理需要退还库存的数据
        /// </summary>
        /// <param name="resetPutList">需要退还库存的数据实体集合</param>
        /// <param name="picmList">投放集合</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="mppicr">后台发券任务模板实体</param>
        private void HandResetPut(List<PutInCouponEntity> resetPutList, List<GetPutListByIDsModel> picmList, long picmID, MPPutInCouponRule mppicr)
        {
            var resetPut = resetPutList.FirstOrDefault(x => x.ID == picmID);
            if (resetPut == null)
            {
                var putManage = picmList.FirstOrDefault(x => x.ID == picmID);
                resetPut = GetResetPutEntity(putManage, mppicr);
                resetPutList.Add(resetPut);
            }
            else
            {
                resetPut.StoreCount -= 1;
            }
        }

        #region 获取要退还库存的请求实体
        /// <summary>
        /// 获取要退还库存的请求实体
        /// </summary>
        /// <param name="putManage">对应的投放实体</param>
        /// <param name="mppicr">后台发券模板任务实体</param>
        /// <returns></returns>
        private PutInCouponEntity GetResetPutEntity(GetPutListByIDsModel putManage, MPPutInCouponRule mppicr)
        {
            var opeParam = new PutInCouponEntity();
            opeParam.CardVoucherRuleID = putManage.CardVoucherRuleID;
            opeParam.EPMaxGet = putManage.EPMaxGet;
            opeParam.EDMaxGet = putManage.EDMaxGet;
            opeParam.ID = putManage.ID;
            opeParam.IsEDMaxGetInfinite = putManage.IsEDMaxGetInfinite;
            opeParam.IsEPMaxGetInfinite = putManage.IsEPMaxGetInfinite;
            opeParam.PutInChannelID = putManage.PutInChannelID;
            opeParam.StoreCount = -1;
            opeParam.ThirdPartyID = mppicr.ID;
            opeParam.ThirdPartyItemID = Guid.NewGuid().ToString();
            opeParam.ThirdPartyName = mppicr.Title;
            opeParam.Type = putManage.Type;
            return opeParam;
        }
        #endregion

        #endregion

        #region 处理发券结果上的用户信息
        /// <summary>
        /// 处理发券结果上的用户信息
        /// </summary>
        /// <param name="couponModel">发券接口返回结果Model</param>
        /// <param name="infoEntity">发券结果信息实体</param>
        /// <param name="userItemList">用户信息集合</param>
        private void HandUserInfo(SendCouponModel couponModel, MPPutInInfoTRuleInfo infoEntity, List<TupleUserItem> userItemList)
        {
            var findUser = userItemList.Find(x => x.GUID == couponModel.TraceID);
            if (findUser != null)
            {
                infoEntity.CardNumber = findUser.SendCouponUserInfo.CardNo;
                infoEntity.CardVoucherInfoID = couponModel.CVIID;
                infoEntity.CouponRuleNo = findUser.CVRNo;
                infoEntity.CouponName = findUser.CVRName;
                infoEntity.CardVoucherRuleID = findUser.CVRID;
                infoEntity.NickName = findUser.SendCouponUserInfo.NickName;
                infoEntity.PhoneNumber = findUser.SendCouponUserInfo.Mobile;
                infoEntity.UserID = findUser.SendCouponUserInfo.UserID;
            }
        }
        #endregion

        #region 调用投放接口退还发券失败失败的库存
        /// <summary>
        /// 调用投放接口退还发券失败失败的库存
        /// </summary>
        /// <param name="resetPutList">需要退还库存的数据集合</param>
        /// <param name="mppicr">后台发券模板任务实体</param>
        /// <returns></returns>
        private async Task ResetPutStore(List<PutInCouponEntity> resetPutList, MPPutInCouponRule mppicr)
        {
            if (resetPutList.Count == 0) { return; }

            PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
            {
                MallID = mppicr.MallID,
                UserID = mppicr.UpdateID,
                UserName = mppicr.UpdateName,
                UpdatePutInCoupon = resetPutList
            };

            await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);
        }
        #endregion

        #endregion

        #endregion
    }
}
