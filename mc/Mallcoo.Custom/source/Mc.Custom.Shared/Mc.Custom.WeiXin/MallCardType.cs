using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin
{
    public static class MallCardType
    {
        private static Dictionary<long, Dictionary<long, Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel>> MallCardTypes;
        public static string GetMallCardTypeName(long mallID, long cardTypeID)
        {
            if (MallCardTypes.ContainsKey(mallID) && MallCardTypes[mallID].ContainsKey(cardTypeID))
            {
                return MallCardTypes[mallID][cardTypeID].MallCardName;
            }
            return null;
        }
        public static Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel GetMallCardType(long mallID, long cardTypeID)
        {
            if (MallCardTypes.ContainsKey(mallID) && MallCardTypes[mallID].ContainsKey(cardTypeID))
            {
                return MallCardTypes[mallID][cardTypeID];
            }
            return null;
        }
        /// <summary>
        /// 获取商场会员卡类型
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static Dictionary<long, Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel> GetMallCardTypes(long mallID)
        {
            if (MallCardTypes.ContainsKey(mallID))
            {
                return MallCardTypes[mallID];
            }
            return null;
        }
        public static void SetMallCardType(long mallID, List<Custom.Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel> mallCardTypeModels)
        {
            foreach (var item in mallCardTypeModels)
            {
                if (!MallCardTypes.ContainsKey(mallID))
                {
                    MallCardTypes[mallID] = new Dictionary<long, Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel>();
                }
                MallCardTypes[mallID][item.MallCardTypeID] = item;
            }
        }

        static MallCardType()
        {
            MallCardTypes = new Dictionary<long, Dictionary<long, Entity.MallcooOpenPlatform.CardType.GetMallCardTypeModel>>();
        }
    }
}
