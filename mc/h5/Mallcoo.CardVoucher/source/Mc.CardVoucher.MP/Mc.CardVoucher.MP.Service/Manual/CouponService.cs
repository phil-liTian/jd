using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Log;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Manual
{
    public class CouponService
    {
        #region GetInstance
        private static Lazy<CouponService> _lazy = new Lazy<CouponService>(() => { return new CouponService(); });
        public static CouponService GetInstance => _lazy.Value;
        private CouponService() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 卡券生命周期 - 异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync couponLifeCycleRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        /// <summary>
        /// 卡券操作日志记录 - 异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync OpLogRepAsync => RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();

        /// <summary>
        /// 券状态变更通知任务 - 异步仓储
        /// </summary>
        private CouponUseStateNotifyTaskRepositoryAsync CouponUSNTaskRep => RepositoryContainer.Resolve<CouponUseStateNotifyTaskRepositoryAsync>();
        #endregion

        #region 券作废【直接作废，无论当前处于什么状态】
        /// <summary>
        /// 券作废，目前仅支持作废猫酷券
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="dt">文件内容表格</param>
        /// <param name="operatID">操作人ID</param>
        /// <param name="operatName">操作人名称</param>
        /// <returns></returns>
        public async Task<Result> CouponInvalid(long mallID, System.Data.DataTable dt, long operatID, string operatName)
        {
            Result response = new Result();

            #region 上传内容校验
            if (dt == null)
            {
                response.Code = Code.FileNotEmpty;
                response.Message = response.Code.Description();
                return response;
            }
            if (dt.Rows.Count > 100000)
            {
                response.Code = Code.ParameterError;
                response.Message = "操作失败，单次处理的数据量不能超过 100000";
                return response;
            }
            #endregion

            //Excel转实体
            List<CouponInvalid_In> couponInvalidList = ModelConvertHelper<CouponInvalid_In>.ConvertToModel(dt);
            List<string> vcodeList = couponInvalidList.Select(x => x.VCode).ToList();

            await CouponRepAsync.UpdateByCouponInvalid(mallID, vcodeList);

            //增加券作废的操作日志
            await AddOpLog(mallID, vcodeList, operatID, operatName);

            List<CardVoucherInfo> couponList = await CouponRepAsync.GetInvalidIdsByVCodes(mallID, vcodeList);

            //增加生命周期
            await AddCouponLifeCycle(mallID, operatID, operatName, couponList);
            //异步处理（防止单次操作的数据量过大导致超时）
            System.Threading.Tasks.Task.Run(async () =>
            {
                //增加生命周期
                await AddCouponLifeCycle(mallID, operatID, operatName, couponList);

                //将状态变更需要通知的券保存到 券状态变更通知任务 中
                await CouponUSNTaskRep.SaveCouponUseStateNotifyTask(couponList, Enum.CouponChangeType.ReturnCoupon);
            });

            response.Message = string.Format("券作废完成，共处理 {0} 张券", couponList.Count);
            return response;
        }

        /// <summary>
        /// 增加券生命周期
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="operatID"></param>
        /// <param name="operatName"></param>
        /// <param name="couponList"></param>
        /// <returns></returns>
        private async Task AddCouponLifeCycle(long mallID, long operatID, string operatName, List<CardVoucherInfo> couponList)
        {
            if (couponList.Count == 0)
            {
                return;
            }

            var coList = new List<CouponLifeCycle>();
            foreach (var coupon in couponList)
            {
                CouponLifeCycle co = new CouponLifeCycle();
                co.CardVoucherInfoID = coupon.ID;
                co.CardVoucherRuleID = coupon.CouponCenterRuleID;
                co.ChangeChannel = CouponChangeChannelV2.CouponManual;
                co.ChangePeople = operatName;
                co.UserID = coupon.UserID;
                co.ChangePeopleID = operatID;
                co.ChangePlatform = CouponChangePlatformV2.Web;
                co.ChangeTime = DateTime.Now;
                co.ChangeType = CouponChangeType.ReturnCoupon;
                co.MallID = mallID;
                co.OperatMallID = mallID;
                coList.Add(co);
            }
            //新增券操作记录
            await couponLifeCycleRepAsync.InsertBatchAsync(coList);
        }

        /// <summary>
        /// 增加券作废的操作日志
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="vcodeList"></param>
        /// <param name="operatID"></param>
        /// <param name="operatName"></param>
        /// <returns></returns>
        private async Task AddOpLog(long mallID, List<string> vcodeList, long operatID, string operatName)
        {
            OperatingLog opLog = new OperatingLog()
            {
                ContentBefore = "手动作废券操作",
                ContentAfter = vcodeList,
                MallID = mallID,
                OperatingTime = DateTime.Now,
                TableName = nameof(CardVoucherInfo),
                Type = LogType.Update,
                OperatingID = operatID,
                OperatingName = operatName
            };
            await OpLogRepAsync.InsertAsync(opLog);
        }
        #endregion
    }
}
