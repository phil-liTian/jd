using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public class SyncGiftBusiness
    {
        #region 创建礼品
        /// <summary>
        /// 创建礼品
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="giftItemNo"></param>
        /// <param name="giftName"></param>
        /// <param name="giftType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="content"></param>
        /// <param name="desc"></param>
        /// <param name="giftStock"></param>
        /// <param name="countLimit"></param>
        /// <param name="parkInTimes"></param>
        /// <param name="onePersonCanParkInTimes"></param>
        /// <param name="bonus"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool CreateGift(long mallID, string giftItemNo, string giftName, string giftType, string startTime, string endTime, string content, string desc, int giftStock, int countLimit, int parkInTimes, int onePersonCanParkInTimes, double bonus, out string err)
        {
            err = "";
            var param = new List<string> {
                startTime,
                endTime,
                content,
                desc,
                giftStock.ToString(),
                parkInTimes.ToString(),
                onePersonCanParkInTimes.ToString(),
                onePersonCanParkInTimes.ToString(),
                "0",
                bonus.ToString(),
                "999999",
                giftItemNo,
                giftName,
                giftType,
                bonus.ToString(),
                giftStock.ToString(),
                "0",
                content,
                $"{giftItemNo}1"
            };

            var ret = MallCardHelper.MallCardOutSideHelper.AnyMallCard(mallID, "SyncCampaignGift", param);
            if (ret.m == 1)
            {
                return true;
            }
            else
            {
                err = ret._e;
            }
            return false;
        }
        #endregion

        #region 查询实时礼品库存
        /// <summary>
        /// 查询实时礼品库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="giftItemNo"></param>
        /// <returns></returns>
        public static int GetGiftStock(long mallID, string giftItemNo)
        {
            var ret = MallCardHelper.MallCardOutSideHelper.QueryGiftQoh(Convert.ToInt64((-1L).GetDefaultConfig(mallID.ToString(), mallID.ToString())), giftItemNo);
            if (ret.m == 1)
            {
                return ret.d;
            }
            return 0;
        } 
        #endregion


        /// <summary>
        /// 礼品退还
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="param"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ExchangeGiftCancel(long mallID, string method, List<string> param, out string err)
        {
            err = "";
            try
            {
                var ret = MallCardHelper.MallCardOutSideHelper.AnyMallCard(mallID, method, param);
                if (ret.m == 1)
                {
                    return true;
                }
                err = ret._e;
            }
            catch (Exception ex)
            {
                err = ex.ToString();
            }
            return false;
        }
    }
}