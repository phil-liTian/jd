using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 酒瓶、酒标与酒标背景合成缩略图
    /// </summary>
    public class CustomPrePhotoBusiness
    {
        #region GetInstance
        private static Lazy<CustomPrePhotoBusiness> _instance = new Lazy<CustomPrePhotoBusiness>(() => new CustomPrePhotoBusiness());

        public static CustomPrePhotoBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        CustomPrePhotoRepository customPrePhotoRep => RepositoryContainer.Resolve<CustomPrePhotoRepository>();

        #endregion

        public Dictionary<string, Tuple<string, string>> GetPhotos(long mallId, List<long> wineLabelIds, List<long> wineLabelBackIds)
        {
            var list = customPrePhotoRep.GetList(x => x.MallID == mallId && wineLabelIds.Contains(x.WineLabelID) && wineLabelBackIds.Contains(x.WineLabelBackID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            return list.Distinct().ToDictionary(x => x.WineLabelID + "_" + x.WineLabelBackID, x => new Tuple<string, string>(x.Url, x.SpecUrl));
        }
        public Dictionary<string, Tuple<string,string>> GetPhotos(long mallID, List<OrderCustomizeDetail> customizeDetailList)
        {
            List<long> wineLabelIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).Distinct().ToList();
            List<long> wineLabelBackIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).Distinct().ToList();
            var list = customPrePhotoRep.GetList(x => x.MallID == mallID && wineLabelIds.Contains(x.WineLabelID) && wineLabelBackIds.Contains(x.WineLabelBackID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            return list.Distinct().ToDictionary(x => x.WineLabelID + "_" + x.WineLabelBackID, x => new Tuple<string, string>(x.Url, x.SpecUrl));
        }

        /// <summary>
        /// 获取酒瓶、酒标与酒标背景合成缩略图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="wineLabelID"></param>
        /// <param name="wineLabelBackID"></param>
        /// <returns></returns>
        public string GetPhoto(long mallID, long wineLabelID, long wineLabelBackID, string bottleType = "")
        {
            System.Enum.TryParse(bottleType, out BottleType btype);
            var info = customPrePhotoRep.Get(x => x.MallID == mallID && x.WineLabelID == wineLabelID && x.WineLabelBackID == wineLabelBackID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (btype == BottleType.liquor_gold)
            {
                return info?.SpecUrl ?? "";
            }
            return info?.Url ?? "";
        }


    }
}
