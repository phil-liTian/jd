using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.BatchCustom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.BatchCustom
{
    /// <summary>
    /// 批量下单 导入记录相关
    /// </summary>
    public class BCOrderImportBussiness
    {
        #region GetInstance

        private static Lazy<BCOrderImportBussiness> _instance = new Lazy<BCOrderImportBussiness>(() => new BCOrderImportBussiness());
        public static BCOrderImportBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓库
        BCImportDetailRepository bcImportDetailRep => RepositoryContainer.Resolve<BCImportDetailRepository>();

        /// <summary>
        /// 定制商品配置
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();
        #endregion


        /// <summary>
        /// 获取预览图数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderPreDataModel> GetPreData(GetImportPreDataRequest request)
        {
            var result = new ResponseModel<GetOrderPreDataModel>();
            var detail = bcImportDetailRep.Get(x => x.MallID == request.MallID && x.UniqueCode == request.UniqueCode);
            if (detail == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var lableIds = new List<long>() {
            detail.WineLabelID,
            detail.WineLabelBackID
            };
            var configs = customConfigRep.GetList(x => x.MallID == request.MallID && (lableIds.Contains(x.ID) || x.Type == CustomConfigType.Wishes));
            result.Data = new GetOrderPreDataModel();
            result.Data.ContentImg = detail.WishContentImg;
            result.Data.TitleImg = detail.WishTitleImg;
            result.Data.WineLabel = GetLabel(configs, detail.WineLabelID);
            result.Data.WinLabelBack = GetLabel(configs, detail.WineLabelBackID);
            var wish = configs.FirstOrDefault(x => x.ID == detail.WineWishID || x.Type == CustomConfigType.Wishes) ?? new CustomConfig();
            result.Data.Wishes = GetWish(wish, detail);
            var splitStr = detail.SkuID.Split(',');
            long wineBodyId = 0;
            if (splitStr.Count() > 0)
            {
                long.TryParse(splitStr[0], out wineBodyId);
            }
            var wineBody = customConfigRep.Get(x => x.MallID == request.MallID && x.Type == CustomConfigType.WineBody && x.ProductID == detail.ProductID
            && x.PropertyValueID == wineBodyId);
            result.Data.BottleType = wineBody?.Property4 ?? BottleType.liquor.ToString();
            return result;
        }

        /// <summary>
        /// 获取寄语参数
        /// </summary>
        /// <param name="wish"></param>
        /// <param name="detail"></param>
        /// <returns></returns>
        private WishesSModel GetWish(CustomConfig wish, BatchCustomImportDetail detail)
        {
            var info = new WishesSModel();
            info.MainTitleExample = detail.WishTitle;
            info.SubTitleExample = detail.WishContent;
            info.FrontEffectPhoto = wish.Photo1;
            info.BackEffectPhoto = wish.Photo2;
            info.SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wish.SizeAttr);
            info.ColorAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<ColorAttributeSModel>>(wish.ColorAttr);
            info.ColorAttr.ForEach(x =>
            {
                if (x.Type == ColorTypeEnum.MainTitle)
                {
                    x.Font = detail.WTFont;
                }
                else
                {
                    x.Font = detail.WCFont;
                    x.Size = detail.WCFontSize;
                }
            });
            return info;
        }

        /// <summary>
        /// 获取酒标与酒标背景相关预览参数
        /// </summary>
        /// <param name="configs"></param>
        /// <param name="labelID"></param>
        /// <returns></returns>
        private WineLabelAndBackSModel GetLabel(List<CustomConfig> configs, long labelID)
        {
            var info = new WineLabelAndBackSModel();
            var wineLabel = configs.FirstOrDefault(x => x.ID == labelID) ?? new CustomConfig();
            info.Name = wineLabel.Property2;
            info.Code = wineLabel.Property1;
            info.Photo = wineLabel.Photo1;
            info.Sort = wineLabel.Sort;
            return info;
        }
    }
}
