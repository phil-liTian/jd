using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.MP.Repository.Sales;
using Mc.Mall.SharedRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Business.Sales
{
    /// <summary>
    /// 销售-销售数据
    /// </summary>
    public class SalesDataDailyBusiness
    {
        private static SalesDataDailyRepo SalesDataDailyRepository
        {
            get
            {
                return RepositoryContainer.Resolve<SalesDataDailyRepo>();
            }
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<IEnumerable<SalesDataDaily>> GetListAsync(long mallID, bool? isFinished, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            var result = await SalesDataDailyRepository.GetListAsync(mallID: mallID, isFinished: isFinished, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);

            return result;
        }

        /// <summary>
        /// 获取月度销售数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<IEnumerable<SalesDataDaily>> GetMonthlyListAsync(long mallID, bool? isFinished, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            var result = await SalesDataDailyRepository.GetMonthlyListAsync(mallID: mallID, isFinished: isFinished, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);

            return result;
        }


        /// <summary>
        /// 判断当月是否已经上报
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static bool HasUnFinishedMonthly(long mallID, DateTime startTime, DateTime endTime)
        {
            return Task.Run(()=>SalesDataDailyRepository.HasUnFinishedMonthly(mallID, startTime, endTime)).Result;
        }

        /// <summary>
        /// 获取列表数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<long> GetCountAsync(long mallID, bool? isFinished, DateTime? startTime, DateTime? endTime)
        {
            var result = await SalesDataDailyRepository.GetCountAsync(mallID: mallID, isFinished: isFinished, startTime: startTime, endTime: endTime);

            return result;
        }
        
        #region for Test

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> InsertAsync()
        {
            var model = new SalesDataDaily();

            model.IncomeAmount = 5000;
            model.IncomeCount = 50;
            model.IncomeDate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
            model.ReportShopCount = 20;
            model.IsFinished = false;

            model.MallID = 10008;
            model.MallName = "Jxd测试商场";

            return await SalesDataDailyRepository.InsertAsync(model);
        }



        #endregion

    }
}
