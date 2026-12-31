using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util.Custom
{
    /// <summary>
    /// 酉无忌常量
    /// </summary>
    public static class YOSInstance
    {
        #region 三五好友组局活动
        /// <summary>
        /// 组局成功的参与人数量
        /// </summary>
        public const int PARTICIPANT_COMPOSED_COUNT = 5;
        #endregion

        /// <summary>
        /// 品鉴会三五好友组局活动 组局成功的参与人数量
        /// </summary>
        public const int TASTING_PARTICIPANT_COMPOSED_COUNT = 5;

        /// <summary>
        /// 品鉴辉三五好友组局 入参Code DES加解密 key
        /// </summary>
        public const string TASTING_CODE_DES_KEY = "sdptwc12";

        /// <summary>
        /// 根据businessSourceID 获取sourceType
        /// </summary>
        /// <param name="businessSourceID"></param>
        /// <returns></returns>
        public static CustomSourceType GetSourceType(int businessSourceID)
        {
            switch (businessSourceID)
            {
                case 28884:
                    return CustomSourceType.Outbound_OldUser;
                case 28885:
                    return CustomSourceType.Outbound_JD;
                case 28886:
                    return CustomSourceType.LaXinAct;
                default:
                    return CustomSourceType.Other;
            }
        }
    }
}
