using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service.Util
{
    /// <summary>
    /// 判断当前日期是否在周期时间内
    /// </summary>
    public class ValidateDateRange : BaseDiscountService
    {
        public ValidateDateRange()
        {

        }

        /// <summary>
        /// 通过CommonService来获取是否为节假日
        /// 补班会有体现
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsHolidayByCommon()
        {
            bool isFlag = false;
            try
            {
                var res = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetHoliday(new Common.Service.ContractModel.VCode.GetHolidayRequest()
                {
                    dateTime = DateTime.Now
                });
                if (res.Code == 1 && res.Data != null)
                {
                    isFlag = !res.Data.IsWeekday;
                }
                else
                {
                    // 如果未查询到数据，使用车场维护的节假日数据
                    isFlag = await IsHoliday();
                }
            }
            catch (Exception ex){
                // 如果发生异常，使用车场维护的节假日数据
                isFlag = await IsHoliday();
            }
            return isFlag;
        }

        /// <summary>
        /// 判断当前时间是否是法定节假日（根据车场维护的节假日表数据）
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsHoliday()
        {
            var item = await calendarRepo.GetAsync(x => x.DateTime == DateTime.Now.ToString("yyyy-MM-dd"));
            if (item != null)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 判断当前时间是否是节假日（周六周日）
        /// </summary>
        /// <returns></returns>
        public bool IsWeekend()
        {
            return DateTime.Now.DayOfWeek == DayOfWeek.Saturday || DateTime.Now.DayOfWeek == DayOfWeek.Sunday;
        }

        /// <summary>
        /// 判断当时时间是否为工作日
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsWordDay()
        {
            var item = await calendarRepo.GetAsync(x => x.DateTime == DateTime.Now.ToString("yyyy-MM-dd"));
            if (item != null)
            {
                return false;
            }

            if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday || DateTime.Now.DayOfWeek == DayOfWeek.Saturday)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 判断当时时间的星期是否在指定星期内
        /// </summary>
        /// <returns></returns>
        public bool ValidWeekDay(List<int> days)
        {
            if (days?.Count == 0)
                return true;
            if (days.Contains((int)DateTime.Now.DayOfWeek))
                return true;
            return false;
        }

        /// <summary>
        /// 获取当前名称
        /// </summary>
        /// <returns></returns>
        public string GetWeekName()
        {
            string[] Day = new string[] { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六" };
            string week = Day[Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))].ToString();
            return week;
        }
    }
}
