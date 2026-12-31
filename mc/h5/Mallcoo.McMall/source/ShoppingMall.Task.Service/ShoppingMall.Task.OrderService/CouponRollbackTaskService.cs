using MongoDB.Driver;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Group;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class CouponRollbackTaskService
    {

        #region GetInstance
        private static Lazy<CouponRollbackTaskService> _instance = new Lazy<CouponRollbackTaskService>(() => new CouponRollbackTaskService());
        public static CouponRollbackTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 3;
        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 30;

        #region 仓储
        static CouponRollbackTaskRepository couponRollbackTaskRep => RepositoryContainer.Resolve<CouponRollbackTaskRepository>();

        static DiscountCouponUseInfoRepository DiscountCouponUseInfoRep
        {
            get { return RepositoryContainer.Resolve<DiscountCouponUseInfoRepository>(); }
        }

        #endregion
        /// <summary>
        /// 券回滚任务
        /// </summary>
        public void StartRollbackJob()
        {
            var list = couponRollbackTaskRep.GetList(filterExp: o => o.Timce < ExcuteCount && (o.Status == Mallcoo.Lib.Enum.Status.Normal || o.Status == 0), limit: _pageSize, sortExp: t => t.Timce, sortType: MongoDB.Repository.SortType.Ascending);
            foreach (var task in list)
            {
                //交易单券全退 主要是取消订单 或者是自动取消订单
                if (task.Coupons == null || task.Coupons.Count == 0)
                {
                    ReturnAllOrderTradeCoupon(task);
                }
                else
                {
                    //退指定优惠券 
                    ReturnCoupons(task);
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        private void FinishTaskRecord(CouponRollbackTask task)
        {
            couponRollbackTaskRep.UpdateOne(o => o.ID == task.ID, t => t.Set(o => o.Status, Mallcoo.Lib.Enum.Status.Deleted).Inc(o => o.Timce, 1));
        }
        private void UpdateTaskRecord(CouponRollbackTask task, string msg)
        {
            couponRollbackTaskRep.UpdateOne(o => o.ID == task.ID, t => t.Inc(o => o.Timce, 1)
              .Set(r => r.Msg, msg)
            );
        }

        /// <summary>
        /// 退整笔交易单的优惠券
        /// </summary>
        /// <param name="task"></param>
        private void ReturnAllOrderTradeCoupon(CouponRollbackTask task)
        {
            var result = Mc.Park.DiscountService.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountService.ContractModel.RollBackDiscountRequest
            {
                BusinessID = task.OrderTradNo,
                BusiType = 1,
                MallID = task.MallID,
                UID = task.UID
            }).Result;
            //退券失败 更新任务执行次数 等待下次执行
            if (result.Code != 1)
            {
                UpdateTaskRecord(task, result.Message);
            }
            else
            {
                FinishTaskRecord(task);
            }
        }

        /// <summary>
        /// 退券（指定券）
        /// </summary>
        private void ReturnCoupons(CouponRollbackTask task)
        {
            var couponInfoList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();

            task.Coupons.ForEach(x => couponInfoList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam()
            {
                MallID = task.MallID,
                VCode = x.VCode,
                CancelDesc = "退货退券"
            }));
            var couponPostResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifiSync(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
            {
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                ChangePeopleID = task.UID,
                ChangePeople = "电商",
                CouponInfoList = couponInfoList,
            });
            if (couponPostResponse.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                UpdateTaskRecord(task, couponPostResponse.Message);
            }
            else
            {
                //删除 用户使用券记录 （券有用户使用限制）
                DeleteCouponUseRecordByVCode(task);

                FinishTaskRecord(task);
            }
        }

        /// <summary>
        /// 退券的同时删除用户的使用记录 （防止券规则受限，不能再使用券下单）
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="OrderTradNo"></param>
        /// <param name="vcodes"></param>
        private void DeleteCouponUseRecordByVCode(CouponRollbackTask task)
        {
            var useCouponRecord = DiscountCouponUseInfoRep.Get(o => o.OrderTradeNo == task.OrderTradNo && o.UID == task.UID);
            if (useCouponRecord == null)
            {
                return;
            }
            var vcodes = task.Coupons.Select(o => o.VCode).ToList();
            useCouponRecord.CouponList = useCouponRecord.CouponList.Where(x => !vcodes.Contains(x.VCode)).ToList();
            DiscountCouponUseInfoRep.UpdateOne(o => o.ID == useCouponRecord.ID, t => t.Set(x => x.CouponList, useCouponRecord.CouponList));
        }
    }
}
