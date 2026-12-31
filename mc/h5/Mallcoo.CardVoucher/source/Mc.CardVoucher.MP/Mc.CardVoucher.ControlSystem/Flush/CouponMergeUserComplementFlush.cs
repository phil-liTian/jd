using Mc.CardVoucher.ControlSystem.Repository;
using Mc.CardVoucher.ControlSystem.Util;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.Info;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    /// <summary>
    /// 将合并后的券上的用户信息做补全
    /// 注：因为之前用户那边调用券合并接口时没有传会员卡号，导致合并后的券上的会员卡号都为空
    /// </summary>
    public class CouponMergeUserComplementFlush
    {
        #region GetInstance
        private static Lazy<CouponMergeUserComplementFlush> _lazy = new Lazy<CouponMergeUserComplementFlush>(() => { return new CouponMergeUserComplementFlush(); });
        public static CouponMergeUserComplementFlush GetInstance => _lazy.Value;
        private CouponMergeUserComplementFlush() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 卡券信息-历史-异步仓储
        /// </summary>
        private CardVoucherInfo_historyRepositoryAsync Coupon_historyRepAsync => RepositoryContainer.Resolve<CardVoucherInfo_historyRepositoryAsync>();
        #endregion

        private Stopwatch sw = new Stopwatch();

        public async Task Flush()
        {
            DateTime nowTime = DateTime.Now;
            Console.WriteLine("开始处理，预计耗时 30 分钟");

            try
            {
                #region 读取 excel 内容到 DataTable 中
                DataTable table = ExcelHelper.ReadExcel();
                sw.Restart();
                if (table == null || table.Rows.Count == 0)
                {
                    Console.WriteLine("指定excel中未获取到内容，请检查后重试");
                    return;
                }
                List<NewUserModel> userModelList = Mc.CardVoucher.Entity.ModelConvertHelper<NewUserModel>.ConvertToModel(table);
                #endregion

                Console.WriteLine("本次共从excel中获取到 {0} 条数据", userModelList.Count);

                int couponCount = 0;
                int couponHistoryCount = 0;
                int userCount = 0;
                int handleUserCount = 0;
                foreach (NewUserModel userModel in userModelList)
                {
                    userCount++;
                    if (userCount % 100 == 0)
                    {
                        Console.WriteLine("当前开始处理到第 {0} 个用户，已经处理了热表数据 {1} 条，冷表数据 {2} 条", userCount, couponCount, couponHistoryCount);
                    }

                    //获取用户对应的券集合
                    List<CardVoucherInfo> couponList = await CouponRepAsync.GetListByUserComplement(userModel.MallID, userModel.NewUserID);
                    List<CardVoucherInfo_history> coupon_HistoryList = await Coupon_historyRepAsync.GetListByUserComplement(userModel.MallID, userModel.NewUserID);
                    if (couponList.Count == 0 && coupon_HistoryList.Count == 0)
                    {
                        continue;
                    }

                    //获取对应用户信息
                    UserBatchCModel userInfo = await GetUser(userModel);
                    if (userInfo == null)
                    {
                        continue;
                    }

                    if (couponList.Count > 0)
                    {
                        await CouponRepAsync.BatchUpdateCardNo(couponList.Select(x => x.ID), userInfo.CardNo);
                        couponCount += couponList.Count;
                    }
                    if (coupon_HistoryList.Count > 0)
                    {
                        await Coupon_historyRepAsync.BatchUpdateCardNo(coupon_HistoryList.Select(x => x.ID), userInfo.CardNo);
                        couponHistoryCount += coupon_HistoryList.Count;
                    }

                    handleUserCount++;
                }

                sw.Stop();
                Console.WriteLine("恭喜，全部处理完成，共耗时 {0} 秒，本次共从excel中获取到了 {1} 个用户，实际处理了 {2} 个，共处理了热表券数据 {3} 条，冷表券数据 {4} 条", sw.Elapsed.Seconds, userModelList.Count, handleUserCount, couponCount, couponHistoryCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        /// <summary>
        /// 获取指定用户信息
        /// </summary>
        /// <param name="userModel"></param>
        /// <returns></returns>
        private async Task<UserBatchCModel> GetUser(NewUserModel userModel)
        {
            var request = new GetUserBatchRequest() { GetList = new List<GetUserBatchModel>() };
            request.GetList.Add(new GetUserBatchModel()
            {
                MallID = userModel.MallID,
                ParaType = 1,
                ParaValue = userModel.NewUserID.ToString(),
                RefID = userModel.NewUserID.ToString()
            });
            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(request);
            if (response.Code != 1)
            {
                Console.WriteLine("查询用户失败，UID：{0}，错误信息：{1}", userModel.NewUserID, response.Message);
                return null;
            }
            if (response.Data == null || response.Data.UserBatchDic == null || response.Data.UserBatchDic.Count == 0)
            {
                Console.WriteLine("查询用户失败，UID：{0}，未找到对应用户信息", userModel.NewUserID);
                return null;
            }
            return response.Data.UserBatchDic.First().Value;
        }
    }

    public class NewUserModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 新的UserID
        /// </summary>
        public long NewUserID { get; set; }
    }
}
