using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using ShoppingMall.Web.Util;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using MallCoo.Framework.MongoDB;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 定制购物车
    /// </summary>
    public class DShoppingCartBusiness
    {
        #region GetInstance
        private static Lazy<DShoppingCartBusiness> _instance = new Lazy<DShoppingCartBusiness>(() => new DShoppingCartBusiness());

        public static DShoppingCartBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        private DShoppingCartBusiness()
        { }
        /// <summary>
        /// 购物车
        /// </summary>
        DShoppingCartRepository dShoppingCartRep => RepositoryContainer.Resolve<DShoppingCartRepository>();


        /// <summary>
        /// 修改数量
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="productId"></param>
        /// <param name="mid"></param>
        /// <param name="increment"></param>
        /// <returns></returns>
        public DShoppingCart FindAndModifyForUpdateQuantity(long uid, string propertyValueIds, long productId, long mid, int increment)
        {
            return dShoppingCartRep.FindOneAndUpdate(x => x.UID == uid && x.PropertyValueIds == propertyValueIds && x.ProductID == productId && x.MallID == mid && x.Status == Status.Normal,
                u => u.Inc(x => x.Quantity, increment)
                     );
        }

        /// <summary>
        /// 新增购物车
        /// </summary>
        /// <param name="dShoppingCart"></param>
        public void AddShoppingCart(DShoppingCart dShoppingCart)
        {
            var cart = dShoppingCartRep.Get(x => x.Status == Status.Normal && x.ProductID == dShoppingCart.ProductID && x.PropertyValueIds == dShoppingCart.PropertyValueIds
              && x.WineLabelID == dShoppingCart.WineLabelID && x.WineLabelBackID == dShoppingCart.WineLabelBackID && x.WineWishID == dShoppingCart.WineWishID
              && x.WCFont == dShoppingCart.WCFont && x.WTFont == dShoppingCart.WTFont
              && x.UID == dShoppingCart.UID
              && x.WishTitle == dShoppingCart.WishTitle && x.WishContent == dShoppingCart.WishContent
             );
            if (cart != null)
            {
                dShoppingCartRep.UpdateOne(x => x.ID == cart.ID, x => x.Set(t => t.ActID, dShoppingCart.ActID)
                .Inc(t => t.Quantity, dShoppingCart.Quantity)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, dShoppingCart.Updator).Set(t => t.UpdatorID, dShoppingCart.UpdatorID));
            }
            else
            {
                dShoppingCartRep.Insert(dShoppingCart);
            }
            //相同sku 按照扫描最后一个分销码 更新
            if (!string.IsNullOrWhiteSpace(dShoppingCart.DistributCode))
            {
                dShoppingCartRep.UpdateMany(x => x.UID == dShoppingCart.UID && x.ProductID == dShoppingCart.ProductID && x.PropertyValueIds == dShoppingCart.PropertyValueIds,
                    x => x.Set(t => t.DistributCode, dShoppingCart.DistributCode).Set(t => t.DistributTime, DateTime.Now));
            }
        }

        /// <summary>
        /// 获取指定的购物车对象
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public DShoppingCart Get(long mallID, long uid, long id)
        {
            return dShoppingCartRep.Get(x => x.MallID == mallID && x.UID == uid && x.ID == id);
        }

        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="id">主键</param>
        /// <param name="quantity">数量</param>
        public Result UpdateQuantity(long uid, long id, int quantity)
        {
            Result result = new Result();
            dShoppingCartRep.FindOneAndUpdate(x => x.ID == id && x.UID == uid,
                u => u.Set(x => x.Quantity, quantity).Set(t => t.UpdateTime, DateTime.Now)
                     );
            return result;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result UpdateStatus(long uid, List<long> ids)
        {
            Result result = new Result();
            dShoppingCartRep.UpdateMany(x => ids.Contains(x.ID) && x.UID == uid,
                u => u.Set(x => x.Status, Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                     );
            return result;
        }

        /// <summary>
        /// 获取当前用户的在当前商城的购物车列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public List<DShoppingCart> GetList(long uid, long mid, Status s = Status.Normal)
        {
            return dShoppingCartRep.GetList(x => x.UID == uid && x.MallID == mid && x.Status == s, sortExp: x => x.CreateTime, sortType: SortType.Descending);
        }

        /// <summary>
        /// 根据用户、商品ID获取该用户在该商场下的商品数量
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public int CountByUserOfProductId(long uid, long mid, long productId)
        {
            int count = 0;
            List<DShoppingCart> list = dShoppingCartRep.GetList(x => x.UID == uid && x.MallID == mid && x.ProductID == productId && x.Status == Status.Normal).ToList();
            if (list != null && list.Count > 0)
            {
                count = list.Sum(x => x.Quantity);
            }
            return count;
        }

        /// <summary>
        /// 获取用户购物车详情
        /// </summary>
        /// <param name="id"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public DShoppingCart GetById(long id, long uid)
        {
            return dShoppingCartRep.Get(x => x.ID == id && x.UID == uid && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取单条购物明细
        /// </summary>
        /// <param name="cart"></param>
        /// <returns></returns>
        public Result<GetCProductPreDataModel> GetCartDetailData(DShoppingCart cart)
        {
            var res = new Result<GetCProductPreDataModel>();
            var data = new GetCProductPreDataModel();
            var act = CustomBusiness.GetInstance.getActivityByID(cart.ActID);
            if (act == null || act.ProductID != cart.ProductID)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "未找到商品配置";
                return res;
            }
            data.ActID = act.ID;
            data.Tips = act.Tips;
            var configs = CustomBusiness.GetInstance.GetConfigByActID(cart.ActID);
            Product product = null;
            List<ProductProperty> productProperties = null;
            List<ProductPropertyValue> productPropertyValues = null;
            List<ProductSpec> productSpecs = null;
            List<ProductSpecExpenses> productSpecExpenseList = null;
            Result result = CustomBusiness.GetInstance.GetProductInfo(act.ProductID, out product, out productProperties, out productPropertyValues, out productSpecs, out productSpecExpenseList);
            if (result.Code != Code.CodeEnum.Success)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }
            data.AfterSalePolicy = act.AfterSalePolicy;
            if (cart.TitleConfigID > 0)
            {
                configs = configs.Where(x => x.Type != CustomConfigType.WineLabel && x.Type != CustomConfigType.WineLabelBack).ToList();
                configs.AddRange(CustomOrderBusiness.GetInstance.GetCustomConfigsByTitleIds(cart.MallID, new List<long> { cart.TitleConfigID }));
                configs = configs.Distinct(t => t.ID).ToList();
            }
            data.WineBody = CustomBusiness.GetInstance.GetWineBody(act, data, productSpecExpenseList, productSpecs, productProperties, productPropertyValues, configs.FirstOrDefault(x => x.ProductID == cart.ProductID && x.PropertyValueID == cart.Property1ValueID && x.Type == CustomConfigType.WineBody));
            var relish = configs.FirstOrDefault(x => x.ProductID == cart.ProductID && x.PropertyValueID == cart.Property2ValueID && x.Type == CustomConfigType.Relish);
            if (cart.ActType == ActTypeEnum.Creation)
            {
                relish = new CustomConfig();
                relish.PropertyValueID = cart.Property2ValueID;
            }
            data.Relish = CustomBusiness.GetInstance.GetRelish(productPropertyValues, relish);

            var wineLabel = configs.FirstOrDefault(x => x.ID == cart.WineLabelID && x.Type == CustomConfigType.WineLabel);
            var wineLabelBack = configs.FirstOrDefault(x => x.ID == cart.WineLabelBackID && x.Type == CustomConfigType.WineLabelBack);
            var wish = configs.FirstOrDefault(x =>x.Type == CustomConfigType.Wishes);
            if (cart.ActType == ActTypeEnum.Creation)
            {
                wineLabel = configs.FirstOrDefault(x => x.ProductID == cart.ProductID && x.SkuID == cart.PropertyValueIds && x.Type == CustomConfigType.WineLabel);
                wineLabelBack = configs.FirstOrDefault(x => x.ProductID == cart.ProductID && x.SkuID == cart.PropertyValueIds && x.Type == CustomConfigType.WineLabelBack);
                wish = configs.FirstOrDefault(x => x.ProductID == cart.ProductID && x.SkuID == cart.PropertyValueIds && x.Type == CustomConfigType.Wishes);
            }
            data.WineLabel = CustomBusiness.GetInstance.GetWineLabel(wineLabel);
            data.WinLabelBack = CustomBusiness.GetInstance.GetWineLabel(wineLabelBack);
            data.Wishes = CustomBusiness.GetInstance.GetWishs(wish);
            if (cart.UID > 0) { CustomBusiness.GetInstance.GetDiscount(data, act, cart.UID, product); }
            //前端显示酒标背景文案 
            data.WineLabel.Name = data.WinLabelBack.Name;
            data.IsDeposit = act.IsDeposit;
            if (act.ActType == ActTypeEnum.Normal)
            {
                data.Wishes.MainTitleExample = cart.WishTitle;
                data.Wishes.SubTitleExample = cart.WishContent;
            }

            var customTitleConfig = CustomTitleBusiness.GetInstance.GetTitleConfigById(cart.TitleConfigID) ?? new CustomTitleConfig();
            data.CustomTitleConfigBody = new CustomConfigTitleModel()
            {
                ID = cart.TitleConfigID,
                Name = customTitleConfig.Name,
                IsValid = customTitleConfig?.ConfigStatus == CustomTitleConfigStatus.OnLine && customTitleConfig?.Status == Status.Normal
            };
            var template = CustomTitleBusiness.GetInstance.GetTitleTemplateById(cart.TitleTemplateID, cart.MallID) ?? new CustomTitleTemplate();
            data.CustomTitleTemplateBody = new CustomTitleTemplateModel()
            {
                ID = cart.TitleTemplateID,
                Name = template.Name,
                IsValid = template.Status == Status.Normal
            };
            data.BottleType = configs.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == data.WineBody.PropertyValueID)?.Property4 ?? BottleType.liquor.ToString();
            res.Data = data;
            return res;
        }

        /// <summary>
        /// 更新购物车配置
        /// </summary>
        /// <param name="shoppingCart"></param>
        public void UpdShoppingCart(DShoppingCart shoppingCart)
        {
            dShoppingCartRep.UpdateOne(x => x.ID == shoppingCart.ID, x => x.Set(t => t.WineLabelID, shoppingCart.WineLabelID)
                 .Set(t => t.WineLabelBackID, shoppingCart.WineLabelBackID).Set(t => t.WineWishID, shoppingCart.WineWishID)
                 .Set(t => t.WishContent, shoppingCart.WishContent).Set(t => t.WishTitle, shoppingCart.WishTitle)
                 .Set(t => t.WTFont, shoppingCart.WTFont)
                 .Set(t => t.WCFont, shoppingCart.WCFont)
                 .Set(t => t.WCFontSize, shoppingCart.WCFontSize)
                 .Set(t => t.ProductName, shoppingCart.ProductName)
                 .Set(t => t.PropertyNames, shoppingCart.PropertyNames)
                 .Set(t => t.PropertyIds, shoppingCart.PropertyIds)
                 .Set(t => t.PropertyValueIds, shoppingCart.PropertyValueIds)
                 .Set(t => t.PropertyValueNames, shoppingCart.PropertyValueNames)
                 .Set(t => t.Property1ValueID, shoppingCart.Property1ValueID).Set(t => t.Property2ValueID, shoppingCart.Property2ValueID)
                 .Set(t => t.PropertyValueName, shoppingCart.PropertyValueName).Set(t => t.Property2ValueName, shoppingCart.Property2ValueName)
                 .Set(t => t.TitleConfigID, shoppingCart.TitleConfigID).Set(t => t.TitleTemplateID, shoppingCart.TitleTemplateID)
                 .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, shoppingCart.Updator).Set(t => t.UpdatorID, shoppingCart.UpdatorID));
        }

        /// <summary>
        /// 根据购物车id集合获取购车信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="cartIds"></param>
        /// <returns></returns>
        public List<DShoppingCart> GetList(long uid, long mid, List<long> cartIds)
        {
            var filter = DShoppingCartRepository.Filter.Where(x => x.UID == uid && x.MallID == mid && cartIds.Contains(x.ID) && x.Status == Status.Normal);
            var project = DShoppingCartRepository.Projection.Exclude(t => t.CreateTime).Exclude(t => t.Creator).Exclude(t => t.CreatorID)
                .Exclude(t => t.UpdateTime).Exclude(t => t.Updator).Exclude(t => t.UpdatorID).Exclude(t => t.Status);
            return dShoppingCartRep.GetList(filter: filter, projection: project);
        }


    }
}
