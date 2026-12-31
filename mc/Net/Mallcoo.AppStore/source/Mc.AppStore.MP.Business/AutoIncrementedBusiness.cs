using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.MP.Repository;

namespace Mc.AppStore.MP.Business
{
    public class AutoIncrementedBusiness
    {
        private static readonly AutoIncrementedRepo autoIncrementedRepo = MongoDB.Repository.RepositoryContainer.Resolve<AutoIncrementedRepo>();

        public static async Task<string> GetOrderNo(long mid)
        {
            var no = await autoIncrementedRepo.GetSerialNumberWidthMallID("MallPlugIn", "OrderNo", mid);
            return string.Format("{0}{1}{2}", "mpo", FormatDateTime(DateTime.Now), no);
        }


        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private static string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return value.ToString("X");
        }

    }
}
