using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Custom
{
    /// <summary>
    /// 酉无忌 品鉴会活动帮助类
    /// </summary>
    public static class TastingActHelper
    {
        /// <summary>
        /// 获取活动状态描述
        /// </summary>
        /// <param name="actStartTime"></param>
        /// <param name="actEndTime"></param>
        /// <returns></returns>
        public static string GetConfigStatusDesc(DateTime actStartTime, DateTime actEndTime)
        {
            if (actStartTime > DateTime.Now)
            {
                return "未开始";
            }

            if (actEndTime <= DateTime.Now)
            {
                return "已结束";
            }

            return "进行中";
        }

        /// <summary>
        /// 获取活动ID
        /// </summary>
        /// <param name="organizerType"></param>
        /// <returns></returns>
        public static string GetTastingActNo(TastingActOrganizerType organizerType)
        {
            string prefix = GetActNoPrefix(organizerType);

            string miden = DateTime.Now.ToString("yyyyMMdd");

            string num = (new Random().Next(10000000, 99999999)).ToString();

            return $"{prefix}{miden}{num}";
        }

        /// <summary>
        /// 获取活动ID的前缀
        /// </summary>
        /// <param name="organizerType"></param>
        /// <returns></returns>
        private static string GetActNoPrefix(TastingActOrganizerType organizerType)
        {
            string prefix = "";
            switch (organizerType)
            {
                case TastingActOrganizerType.Platform:
                    prefix = "PT";
                    break;
                case TastingActOrganizerType.Agency:
                    prefix = "JX";
                    break;
            }

            return prefix;
        }

        /// <summary>
        /// 获取活动ID
        /// </summary>
        /// <param name="organizerType"></param>
        /// <returns></returns>
        public static string GetWineTasteActNo(string prefix="PJ")
        {
            string miden = DateTime.Now.ToString("yyyyMMdd");

            string num = (new Random().Next(10000000, 99999999)).ToString();

            return $"{prefix}{miden}{num}";
        }
    }
}
