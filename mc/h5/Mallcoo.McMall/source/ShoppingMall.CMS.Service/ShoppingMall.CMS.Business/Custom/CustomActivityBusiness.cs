using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 商品定制活动相关
    /// </summary>
    public class CustomActivityBusiness
    {
        #region GetInstance

        private static Lazy<CustomActivityBusiness> _instance = new Lazy<CustomActivityBusiness>(() => new CustomActivityBusiness());
        public static CustomActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region repo

        /// <summary>
        /// 定制商品活动仓储
        /// </summary>
        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 定制商品活动配置仓储
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// 定制活动数据统计表
        /// </summary>
        CustomStatisticsRepository customStatisticsRep => RepositoryContainer.Resolve<CustomStatisticsRepository>();

        CustomWishConfigRepository customWishConfigRep => RepositoryContainer.Resolve<CustomWishConfigRepository>();

        #endregion

        #region 定制商品活动保存

        /// <summary>
        /// 定制商品活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveActivity(SaveCustomActivityRequest request, CMSUserSModel user)
        {
            var result = new Result();
            // 数据校验
            var res = CheckData(request);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            var entity = new CustomActivity();
            if (request.ID > 0)
            {
                entity = customActivityRep.Get(x => x.MallID == request.MallID && x.ID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    result.SetError("当前活动不存在，请刷新列表后重试");
                    return result;
                }
                if (entity.IsOnline)
                {
                    result.SetError("当前活动上线状态不可修改，请下线后重试");
                    return result;
                }
                entity.UpdateTime = DateTime.Now;
            }
            else
            {
                entity.Creator = user.Name;
                entity.CreatorID = user.ID;
            }
            entity.MallID = request.MallID;
            entity.ProductID = request.ProductID;
            entity.ShopID = request.ShopID;
            entity.IsDeposit = request.IsDeposit;
            entity.IsGift = request.IsGift;
            entity.Tips = request.Tips;
            entity.AfterSalePolicy = request.AfterSalePolicy;
            entity.BatchDesc = request.BatchDesc;
            entity.EstimateTime = request.EstimateTime;
            entity.WineBodyDesc = request.WineBodyDesc;
            entity.WineBodyImg = request.WineBodyImg;
            entity.RelishImg = request.RelishImg;
            entity.Updator = user.Name;
            entity.UpdatorID = user.ID;
            if (entity.ID == 0)
            {
                customActivityRep.Insert(entity);
                AddCustomStatistics(entity, user, res.Data);
            }
            else
            {
                customActivityRep.UpdateOne(x => x.ID == entity.ID, entity);
                customStatisticsRep.UpdateOne(x => x.ActID == entity.ID, x => x.Set(t => t.ProductName, res.Data));
            }
            SaveConfigs(entity, request, user, request.ID > 0);
            return result;
        }



        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result<string> CheckData(SaveCustomActivityRequest request)
        {
            var result = new Result<string>();
            if (request.ProductID == 0)
            {
                result.SetError("请选择商品");
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var entity = work.ProductRep.Get(x => x.ID == request.ProductID && x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OnSaleStatus == Enum.OnSaleStatus.OnSale);
                if (entity == null)
                {
                    result.SetError("商品不存在，请重新选择");
                    return result;
                }
                result.Data = entity.Name;
            }
            var act = customActivityRep.Get(x => x.MallID == request.MallID && x.ID != request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ProductID == request.ProductID);
            if (act != null)
            {
                result.SetError("该商品已参加定制，请重新选择商品");
                return result;
            }
            if (request.EstimateTime <= 0)
            {
                result.SetError("定制预计总耗时不能小于等于0");
                return result;
            }

            var res = new Result();
            res = CheckDataWineBodyData(request.WineBody);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            res = CheckDataWineRelish(request.WineRelish);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            //res = CheckDataWineLable(request.WineLabel);
            //if (res.Code != CodeEnum.Success)
            //{
            //    result.Code = res.Code;
            //    result.Message = res.Message;
            //    return result;
            //}

            //res = CheckDataWineLableBack(request.WineLabelBack);
            //if (res.Code != CodeEnum.Success)
            //{
            //    result.Code = res.Code;
            //    result.Message = res.Message;
            //    return result;
            //}

            res = CheckDataWineWish(request.WineWish, request.WishColor, request.WishSize);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            //if (request.WishConfig != null && request.WishConfig.Count > 0)
            //{
            //    request.WishConfig = request.WishConfig.Where(x => !string.IsNullOrWhiteSpace(x.Content)).ToList();
            //    if (request.WishConfig.Count != request.WishConfig.Select(x => x.Content).Distinct().Count())
            //    {
            //        result.Code = CodeEnum.ParamError;
            //        result.Message = "定制寄语示例文案存在重复，请检查后提交";
            //        return result;
            //    }
            //}
            return result;

        }

        /// <summary>
        /// 定制文字数据校验
        /// </summary>
        /// <param name="wineWish"></param>
        /// <returns></returns>
        private Result CheckDataWineWish(WineWishModel wineWish, List<WishColorModel> wishColor, List<WishSizeModel> wishSize)
        {
            var result = new Result();
            if (wineWish == null)
            {
                result.SetError("文字定制配置不能为空");
                return result;
            }
            if (string.IsNullOrWhiteSpace(wineWish.Property1) || string.IsNullOrWhiteSpace(wineWish.Property2))
            {
                result.SetError("文案示例不能为空");
                return result;
            }
            if (string.IsNullOrWhiteSpace(wineWish.Photo1) || string.IsNullOrWhiteSpace(wineWish.Photo2))
            {
                result.SetError("酒瓶效果图不能为空");
                return result;
            }
            foreach (var item in wishSize)
            {
                if (string.IsNullOrWhiteSpace(item.Height) || string.IsNullOrWhiteSpace(item.Width))
                {
                    result.SetError($"{item.Type.ToString()}高或宽不能为空");
                    return result;
                }
                if (item.Type == Enum.Custom.SizeTypeEnum.Body) { continue; }
                if (string.IsNullOrWhiteSpace(item.Left) || string.IsNullOrWhiteSpace(item.Left))
                {
                    result.SetError($"{item.Type.ToString()}顶部距离或左侧距离不能为空");
                    return result;
                }
            }
            foreach (var item in wishColor)
            {
                if (string.IsNullOrWhiteSpace(item.Size) || string.IsNullOrWhiteSpace(item.Color))
                {
                    result.SetError($"{item.Type.ToString()}字体大小或颜色不能为空");
                    return result;
                }
                if (item.Limit <= 0)
                {
                    result.SetError($"{item.Type.ToString()}字数限制需大于0");
                    return result;
                }
            }

            return result;
        }

        /// <summary>
        /// 酒标背景数据校验
        /// </summary>
        /// <param name="wineLabelBack"></param>
        /// <returns></returns>
        private Result CheckDataWineLableBack(List<WineLabelBackModel> wineLabelBack)
        {
            var result = new Result();
            if (wineLabelBack == null || wineLabelBack.Count == 0)
            {
                result.SetError("酒标背景配置不能为空");
                return result;
            }
            foreach (var item in wineLabelBack)
            {
                if (string.IsNullOrWhiteSpace(item.Property2) || string.IsNullOrWhiteSpace(item.Photo1) || string.IsNullOrWhiteSpace(item.Property1))
                {
                    result.SetError("酒标背景配置不完整，请检查");
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 酒标数据校验
        /// </summary>
        /// <param name="wineLabel"></param>
        /// <returns></returns>
        private Result CheckDataWineLable(List<WineLabelModel> wineLabel)
        {
            var result = new Result();
            if (wineLabel == null || wineLabel.Count == 0)
            {
                result.SetError("酒标配置不能为空");
                return result;
            }
            foreach (var item in wineLabel)
            {
                if (string.IsNullOrWhiteSpace(item.Property2) || string.IsNullOrWhiteSpace(item.Photo1) || string.IsNullOrWhiteSpace(item.Property1))
                {
                    result.SetError("酒标配置不完整，请检查");
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 风味数据校验
        /// </summary>
        /// <param name="wineRelish"></param>
        /// <returns></returns>
        private Result CheckDataWineRelish(List<WineRelishModel> wineRelish)
        {
            var result = new Result();
            if (wineRelish == null || wineRelish.Count == 0)
            {
                result.SetError("风味配置不能为空");
                return result;
            }
            foreach (var item in wineRelish)
            {
                if (string.IsNullOrWhiteSpace(item.Property2) || string.IsNullOrWhiteSpace(item.Photo1) || string.IsNullOrWhiteSpace(item.Property1))
                {
                    result.SetError("风味配置不完整，请检查");
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 酒体数据校验
        /// </summary>
        /// <param name="wineBody"></param>
        /// <returns></returns>
        private Result CheckDataWineBodyData(List<WineBodyModel> wineBody)
        {
            var result = new Result();
            if (wineBody == null || wineBody.Count == 0)
            {
                result.SetError("酒体页面配置不能为空");
                return result;
            }
            foreach (var item in wineBody)
            {
                if (string.IsNullOrWhiteSpace(item.Photo1) || string.IsNullOrWhiteSpace(item.Property1) || string.IsNullOrWhiteSpace(item.Property2) || string.IsNullOrWhiteSpace(item.Property3))
                {
                    result.SetError("酒体页面配置不完整，请检查");
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 添加定制活动数据统计表
        /// </summary>
        /// <param name="entity"></param>
        private void AddCustomStatistics(CustomActivity entity, CMSUserSModel user, string productName)
        {
            var m = new CustomActivityStatistics();
            m.Creator = user.Name;
            m.CreatorID = user.ID;
            m.Updator = user.Name;
            m.UpdatorID = user.ID;
            m.ActID = entity.ID;
            m.MallID = entity.MallID;
            m.ShopID = entity.ShopID;
            m.ProductID = entity.ProductID;
            m.ProductName = productName;
            m.ActType = entity.ActType;
            customStatisticsRep.Insert(m);
        }

        /// <summary>
        /// 保存配置数据
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="isEdit"></param>
        private void SaveConfigs(CustomActivity act, SaveCustomActivityRequest request, CMSUserSModel user, bool isEdit)
        {
            long actId = act.ID;
            var configList = new List<CustomConfig>();
            if (isEdit) { configList = customConfigRep.GetList(x => x.MallID == request.MallID && x.ProductID == request.ProductID && x.ActID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal); }
            SaveWineBody(actId, request.MallID, request.ProductID, request.WineBody, configList.Where(x => x.Type == Enum.Custom.CustomConfigType.WineBody).ToList(), user);
            SaveWineRelish(actId, request.MallID, request.ProductID, request.WineRelish, configList.Where(x => x.Type == Enum.Custom.CustomConfigType.Relish).ToList(), user);
            //SaveWineLabel(actId, request.MallID, request.ProductID, request.WineLabel, configList.Where(x => x.Type == Enum.Custom.CustomConfigType.WineLabel).ToList(), user);
            //SaveWineLabelBack(actId, request.MallID, request.ProductID, request.WineLabelBack, configList.Where(x => x.Type == Enum.Custom.CustomConfigType.WineLabelBack).ToList(), user);
            SaveWishes(actId, request.MallID, request.ProductID, request.WineWish, request.WishColor, request.WishSize, configList.FirstOrDefault(x => x.Type == Enum.Custom.CustomConfigType.Wishes), user);
            //SaveWishConfigs(act, request.WishConfig, user);
        }

        /// <summary>
        /// 保存寄语示例配置
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="wishConfig"></param>
        private void SaveWishConfigs(CustomActivity act, List<WishConfigModel> wishConfigs, CMSUserSModel user)
        {
            if (act.ActType != ActTypeEnum.Normal) { return; }
            if (wishConfigs == null || wishConfigs.Count == 0)
            {
                customWishConfigRep.UpdateMany(x => x.ActID == act.ID,
                  x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                  .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
            var configs = customWishConfigRep.GetList(x => x.ActID == act.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var delList = new List<long>();
            var addList = new List<CustomWishConfig>();
            foreach (var item in wishConfigs)
            {
                var m = configs.FirstOrDefault(x => x.ID == item.ID);
                if (m == null)
                {
                    addList.Add(new CustomWishConfig()
                    {
                        MallID = act.MallID,
                        ActID = act.ID,
                        Content = item.Content,
                        Creator = user.Name,
                        CreatorID = user.ID,
                        Updator = user.Name,
                        UpdatorID = user.ID,
                    });
                }
                else
                {
                    customWishConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Content, item.Content)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                    configs.Remove(m);
                }
            }

            delList = configs.Select(x => x.ID).ToList();
            if (addList.Count > 0) { customWishConfigRep.InsertBatch(addList); }
            if (delList.Count > 0)
            {
                customWishConfigRep.UpdateMany(x => delList.Contains(x.ID),
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        /// <summary>
        /// 保存定制文字配置
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="wineWish"></param>
        /// <param name="wishColor"></param>
        /// <param name="wishSize"></param>
        /// <param name="customConfigs"></param>
        /// <param name="user"></param>
        private void SaveWishes(long actId, long mallId, long productId, WineWishModel wineWish, List<WishColorModel> wishColor, List<WishSizeModel> wishSize, CustomConfig oldWineWish, CMSUserSModel user)
        {

            var m = oldWineWish ?? new CustomConfig(Enum.Custom.CustomConfigType.Wishes);

            if (oldWineWish != null)
            {
                customConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                  .Set(t => t.Property1, wineWish.Property1).Set(t => t.Property2, wineWish.Property2)
                  .Set(t => t.Photo1, wineWish.Photo1).Set(t => t.Photo2, wineWish.Photo2)
                  .Set(t => t.ProductID, productId)
                  .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                return;
            }
            m.CreatorID = user.ID;
            m.Creator = user.Name;
            m.Updator = user.Name;
            m.UpdatorID = user.ID;
            m.MallID = mallId;
            m.ActID = actId;
            m.ProductID = productId;
            m.Property1 = wineWish.Property1;
            m.Property2 = wineWish.Property2;
            m.Photo1 = wineWish.Photo1;
            m.Photo2 = wineWish.Photo2;
            m.ColorAttr = ModelConverter.ConvertObject<List<WishColorModel>, List<ColorAttribute>>(wishColor);
            m.SizeAttr = ModelConverter.ConvertObject<List<WishSizeModel>, List<SizeAttribute>>(wishSize);
            customConfigRep.Insert(m);
        }

        /// <summary>
        /// 保存标签背景图数据
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="wineLabelBack"></param>
        /// <param name="oldWineLabelBack"></param>
        /// <param name="user"></param>
        private void SaveWineLabelBack(long actId, long mallId, long productId, List<WineLabelBackModel> wineLabelBack, List<CustomConfig> oldWineLabelBack, CMSUserSModel user)
        {
            var addList = new List<CustomConfig>();
            var delList = new List<long>();
            foreach (var item in wineLabelBack)
            {
                var m = oldWineLabelBack.FirstOrDefault(x => x.ID == item.ID);
                if (m == null)
                {
                    addList.Add(new CustomConfig(Enum.Custom.CustomConfigType.WineLabelBack)
                    {
                        MallID = mallId,
                        ActID = actId,
                        ProductID = productId,
                        Property1 = item.Property1,
                        Property2 = item.Property2,
                        Photo1 = item.Photo1,
                        Creator = user.Name,
                        CreatorID = user.ID,
                        Updator = user.Name,
                        UpdatorID = user.ID,
                        Sort = item.Sort
                    });
                }
                else
                {
                    customConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Property1, item.Property1).Set(t => t.Property2, item.Property2).Set(t => t.Photo1, item.Photo1)
                    .Set(t => t.ProductID, productId).Set(t => t.Sort, item.Sort)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                    oldWineLabelBack.Remove(m);
                }
            }

            delList = oldWineLabelBack.Select(x => x.ID).ToList();
            if (addList.Count > 0) { customConfigRep.InsertBatch(addList); }
            if (delList.Count > 0)
            {
                customConfigRep.UpdateMany(x => delList.Contains(x.ID),
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        /// <summary>
        /// 保存标签数据
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="wineLabel"></param>
        /// <param name="oldWineLabel"></param>
        /// <param name="user"></param>
        private void SaveWineLabel(long actId, long mallId, long productId, List<WineLabelModel> wineLabel, List<CustomConfig> oldWineLabel, CMSUserSModel user)
        {
            var addList = new List<CustomConfig>();
            var delList = new List<long>();
            foreach (var item in wineLabel)
            {
                var m = oldWineLabel.FirstOrDefault(x => x.ID == item.ID);
                if (m == null)
                {
                    addList.Add(new CustomConfig(Enum.Custom.CustomConfigType.WineLabel)
                    {
                        MallID = mallId,
                        ActID = actId,
                        ProductID = productId,
                        Property1 = item.Property1,
                        Property2 = item.Property2,
                        Photo1 = item.Photo1,
                        Creator = user.Name,
                        CreatorID = user.ID,
                        Updator = user.Name,
                        UpdatorID = user.ID,
                        Sort = item.Sort
                    });
                }
                else
                {
                    customConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Property1, item.Property1).Set(t => t.Property2, item.Property2).Set(t => t.Photo1, item.Photo1)
                    .Set(t => t.ProductID, productId).Set(t => t.Sort, item.Sort)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                    oldWineLabel.Remove(m);
                }
            }

            delList = oldWineLabel.Select(x => x.ID).ToList();
            if (addList.Count > 0) { customConfigRep.InsertBatch(addList); }
            if (delList.Count > 0)
            {
                customConfigRep.UpdateMany(x => delList.Contains(x.ID),
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        /// <summary>
        /// 保存风味数据
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="wineRelish"></param>
        /// <param name="oldWineRelish"></param>
        /// <param name="user"></param>
        private void SaveWineRelish(long actId, long mallId, long productId, List<WineRelishModel> wineRelish, List<CustomConfig> oldWineRelish, CMSUserSModel user)
        {
            var addList = new List<CustomConfig>();
            var delList = new List<long>();
            foreach (var item in wineRelish)
            {
                var m = oldWineRelish.FirstOrDefault(x => x.ID == item.ID);
                if (m == null)
                {
                    addList.Add(new CustomConfig(Enum.Custom.CustomConfigType.Relish)
                    {
                        MallID = mallId,
                        ActID = actId,
                        ProductID = productId,
                        PropertyValueID = item.PropertyValueID,
                        Property1 = item.Property1,
                        Property2 = item.Property2,
                        Photo1 = item.Photo1,
                        Creator = user.Name,
                        CreatorID = user.ID,
                        Updator = user.Name,
                        UpdatorID = user.ID
                    });
                }
                else
                {
                    customConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Property1, item.Property1).Set(t => t.Property2, item.Property2).Set(t => t.Photo1, item.Photo1)
                    .Set(t => t.ProductID, productId).Set(t => t.PropertyValueID, item.PropertyValueID)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                    oldWineRelish.Remove(m);
                }
            }

            delList = oldWineRelish.Select(x => x.ID).ToList();
            if (addList.Count > 0) { customConfigRep.InsertBatch(addList); }
            if (delList.Count > 0)
            {
                customConfigRep.UpdateOne(x => delList.Contains(x.ID),
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        /// <summary>
        /// 保存酒体数据
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="wineBody"></param>
        /// <param name="oldWineBody"></param>
        /// <param name="user"></param>
        private void SaveWineBody(long actId, long mallId, long productId, List<WineBodyModel> wineBody, List<CustomConfig> oldWineBody, CMSUserSModel user)
        {
            var addList = new List<CustomConfig>();
            var delList = new List<long>();
            foreach (var item in wineBody)
            {
                var m = oldWineBody.FirstOrDefault(x => x.ID == item.ID);
                if (m == null)
                {
                    addList.Add(new CustomConfig(Enum.Custom.CustomConfigType.WineBody)
                    {
                        MallID = mallId,
                        ActID = actId,
                        ProductID = productId,
                        PropertyValueID = item.PropertyValueID,
                        Property1 = item.Property1,
                        Property2 = item.Property2,
                        Property3 = item.Property3,
                        Property4 = item.Property4,
                        Photo1 = item.Photo1,
                        Creator = user.Name,
                        CreatorID = user.ID,
                        Updator = user.Name,
                        UpdatorID = user.ID
                    });
                }
                else
                {
                    customConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Property1, item.Property1).Set(t => t.Property2, item.Property2).Set(t => t.Property3, item.Property3).Set(t => t.Property4, item.Property4)
                    .Set(t => t.Photo1, item.Photo1).Set(t => t.ProductID, productId).Set(t => t.PropertyValueID, item.PropertyValueID)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                    oldWineBody.Remove(m);
                }
            }

            delList = oldWineBody.Select(x => x.ID).ToList();
            if (addList.Count > 0) { customConfigRep.InsertBatch(addList); }
            if (delList.Count > 0)
            {
                customConfigRep.UpdateOne(x => delList.Contains(x.ID),
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        #endregion

        /// <summary>
        /// 获取单个活动信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<GetCustomActivityDto> GetInfo(long mallId, long id)
        {
            var result = new Result<GetCustomActivityDto>();
            result.Data = new GetCustomActivityDto();
            var act = customActivityRep.Get(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ID == id);
            if (act == null)
            {
                result.SetError("活动不存在，请刷新列表后重试");
                return result;
            }
            result.Data = ModelConverter.ConvertObject<CustomActivity, GetCustomActivityDto>(act);
            List<ProductPropertyValue> productPropertyValues = new List<ProductPropertyValue>();
            List<ProductProperty> productPropertys = new List<ProductProperty>();
            using (UnitOfWork work = new UnitOfWork())
            {
                productPropertys = work.PropertyRep.GetList(x => x.ProductID == act.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                productPropertyValues = work.PropertyValueRep.GetList(x => x.ProductID == act.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            }
            var items = customConfigRep.GetList(x => x.ActID == id && x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            result.Data.ConfigList = ModelConverter.ConvertObject<List<CustomConfig>, List<CustomConfigDto>>(items);
            InitCustomConfigs(result.Data.ConfigList, productPropertys, productPropertyValues);
            result.Data.CustomWishConfigList = GetCustomWishConfig(act.ID);
            return result;
        }

        /// <summary>
        ///获取寄语配置
        /// </summary>
        /// <param name="actId"></param>
        /// <returns></returns>
        private List<CustomWishConfigDto> GetCustomWishConfig(long actId)
        {
            var list = customWishConfigRep.GetList(x => x.ActID == actId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (list.Count == 0)
            {
                return new List<CustomWishConfigDto>();
            }
            return list.OrderBy(x => x.ID).Select(x => new CustomWishConfigDto
            {
                ID = x.ID,
                Content = x.Content
            }).ToList();
        }

        private void InitCustomConfigs(List<CustomConfigDto> configList,  List<ProductProperty> productPropertys, List<ProductPropertyValue> productPropertyValues)
        {
            var wineBody = productPropertys[0];
            var relish = productPropertys.Count>1? productPropertys[1]:new ProductProperty();
            foreach (var item in productPropertyValues)
            {
                if (configList.Exists(x => x.PropertyValueID == item.ID))
                {
                    continue;
                }
                configList.Add(new CustomConfigDto
                {
                    PropertyValueID = item.ID,
                    ProductID = item.ProductID,
                    Type = item.ProductPropertyID == wineBody.ID ? CustomConfigType.WineBody : CustomConfigType.Relish
                });
            }
        }

        /// <summary>
        /// 获取定制商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<PageResult<List<GetCustomActListDto>>> GetPageList(GetCustomActListRequest request)
        {
            var result = new Result<PageResult<List<GetCustomActListDto>>>();
            result.Data = new PageResult<List<GetCustomActListDto>>();
            result.Data.Data = new List<GetCustomActListDto>();
            var tuple = customStatisticsRep.GetPageList(request.MallID, request.ProductName, request.IsOnline, request.PageIndex, request.PageSize);
            if (tuple.Item1 == 0) { return result; }
            var actIds = tuple.Item2.Select(x => x.ActID).ToList();
            var acts = customActivityRep.GetList(x => actIds.Contains(x.ID));
            result.Data.Data = ModelConverter.ConvertObject<List<CustomActivityStatistics>, List<GetCustomActListDto>>(tuple.Item2);
            foreach (var item in result.Data.Data)
            {
                item.WorkShopType = acts.FirstOrDefault(x => x.ID == item.ActID).WorkShopType;
            }
            result.Data.Count = (int)tuple.Item1;
            return result;
        }

        /// <summary>
        /// 更新上下架状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isOnline"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdateOnline(UpdCustomActRequest request, bool isOnline, CMSUserSModel user)
        {
            var result = new Result();
            var act = customActivityRep.Get(x => x.ID == request.ActID && x.MallID == request.MallID);
            if (act == null)
            {
                result.SetError("参数错误");
                return result;
            }
            if (isOnline&&act.WorkShopType == 0) {
                result.SetError("请先配置车间");
                return result;
            }
            //只能有一个上线(创世版可以上线多个活动)
            if (isOnline && act.ActType != ActTypeEnum.Creation)
            {
                var info = customActivityRep.Get(x => x.ID != request.ActID && x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline && x.ActType == act.ActType);
                if (info != null)
                {
                    result.SetError("当前已有定制商品上线,请勿上线多个商品");
                    return result;
                }
            }
            customActivityRep.UpdateOne(x => x.ID == request.ActID && x.MallID == request.MallID && x.IsOnline != isOnline, x => x.Set(t => t.IsOnline, isOnline)
                 .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            customStatisticsRep.UpdateOne(x => x.ActID == request.ActID && x.MallID == request.MallID, x => x.Set(t => t.IsOnline, isOnline)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            return result;
        }

        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result DelActivity(UpdCustomActRequest request, CMSUserSModel user)
        {
            var result = new Result();
            customActivityRep.UpdateOne(x => x.ID == request.ActID && x.MallID == request.MallID && x.Status != Mallcoo.Lib.Enum.Status.Deleted, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            customStatisticsRep.UpdateOne(x => x.ActID == request.ActID && x.MallID == request.MallID, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            customConfigRep.UpdateMany(x => x.ActID == request.ActID && x.MallID == request.MallID && x.Status != Mallcoo.Lib.Enum.Status.Deleted
            , x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            return result;
        }

        /// <summary>
        /// 获取活动下拉列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<List<GetActListForSelectDto>> GetActListForSelect(long mallID, bool isOnline = false, List<ActTypeEnum> actTypes = null)
        {
            var result = new Result<List<GetActListForSelectDto>>();
            result.Data = new List<GetActListForSelectDto>();
            var list = customActivityRep.GetListForSelect(mallID, isOnline, actTypes);
            var productIds = list.Select(x => x.ProductID).ToList();
            Dictionary<long, string> productDict = new Dictionary<long, string>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = work.ProductRep.GetList(x => x.MallID == mallID && productIds.Contains(x.ID)).Select(x => new
                {
                    x.ID,
                    x.Name
                }).Distinct().ToList();
                productDict = query.ToDictionary(x => x.ID, x => x.Name);
            }

            foreach (var item in list)
            {
                result.Data.Add(new GetActListForSelectDto
                {
                    ActID = item.ID,
                    ProductID = item.ProductID,
                    ProductName = productDict.ContainsKey(item.ProductID) ? productDict[item.ProductID] : "",
                    ActType = item.ActType,
                });
            }
            return result;
        }

        #region 创世版

        public Result SaveCreationAct(SaveCreationActRequest request, CMSUserSModel user)
        {
            var result = new Result();
            // 数据校验
            var res = CheckData(request);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            var entity = new CustomActivity();
            if (request.ID > 0)
            {
                entity = customActivityRep.Get(x => x.MallID == request.MallID && x.ID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    result.SetError("当前活动不存在，请刷新列表后重试");
                    return result;
                }
                if (entity.IsOnline)
                {
                    result.SetError("当前活动上线状态不可修改，请下线后重试");
                    return result;
                }
                entity.UpdateTime = DateTime.Now;
            }
            else
            {
                entity.Creator = user.Name;
                entity.CreatorID = user.ID;
            }
            entity.MallID = request.MallID;
            entity.ProductID = request.ProductID;
            entity.ShopID = request.ShopID;
            entity.IsDeposit = request.IsDeposit;
            entity.IsGift = request.IsGift;
            entity.Tips = request.Tips;
            entity.AfterSalePolicy = request.AfterSalePolicy;
            entity.EstimateTime = request.EstimateTime;
            entity.WineBodyDesc = request.WineBodyDesc;
            entity.Updator = user.Name;
            entity.UpdatorID = user.ID;
            entity.ActType = request.ActType;
            if (entity.ID == 0)
            {
                customActivityRep.Insert(entity);
                AddCustomStatistics(entity, user, res.Data);
            }
            else
            {
                customActivityRep.UpdateOne(x => x.ID == entity.ID, entity);
                customStatisticsRep.UpdateOne(x => x.ActID == entity.ID, x => x.Set(t => t.ProductName, res.Data));
            }
            if (request.ActType == ActTypeEnum.Creation)
            {
                SaveConfigs(entity.ID, request, user, request.ID > 0);
            }
            return result;
        }

        private void SaveConfigs(long actId, SaveCreationActRequest request, CMSUserSModel user, bool isEdit)
        {
            var configList = new List<CustomConfig>();
            if (isEdit) { configList = customConfigRep.GetList(x => x.MallID == request.MallID && x.ProductID == request.ProductID && x.ActID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal); }
            SaveWineBody(actId, request.MallID, request.ProductID, request.WineBody, configList.Where(x => x.Type == Enum.Custom.CustomConfigType.WineBody).ToList(), user);
            SaveWineLabel(actId, request.MallID, request.ProductID, request.WineLabel, configList.Where(x => x.Type == Enum.Custom.CustomConfigType.WineLabel).ToList(), user);
            SaveWineLabelBack(actId, request.MallID, request.ProductID, request.WineLabelBack, configList.Where(x => x.Type == Enum.Custom.CustomConfigType.WineLabelBack).ToList(), user);
            SaveWishes(actId, request.MallID, request.ProductID, request.WineWish, configList.Where(x => x.Type == Enum.Custom.CustomConfigType.Wishes).ToList(), user);
        }

        private void SaveWishes(long actId, long mallId, long productId, List<WineWishCreationModel> wineWishs, List<CustomConfig> oldWineWishs, CMSUserSModel user)
        {
            foreach (var wineWish in wineWishs)
            {
                var m = oldWineWishs.FirstOrDefault(x => x.ID == wineWish.ID);

                if (m != null)
                {
                    var colorAttr = new List<ColorAttribute> {
                        new ColorAttribute{ Type=Enum.Custom.ColorTypeEnum.Wishes,Font=wineWish.SubTitleFont,Size=wineWish.FontSize},
                        new ColorAttribute{ Type=Enum.Custom.ColorTypeEnum.MainTitle,Font=wineWish.TitleFont}
                    };
                    customConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                      .Set(t => t.Property1, wineWish.Title).Set(t => t.Property2, wineWish.SubTitle)
                      .Set(t => t.Photo1, wineWish.Photo1).Set(t => t.Photo2, wineWish.Photo2)
                      .Set(t => t.ProductID, productId).Set(t => t.ColorAttr, colorAttr)
                      .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                    continue;
                }
                else
                {
                    m = new CustomConfig(Enum.Custom.CustomConfigType.Wishes);
                }
                m.CreatorID = user.ID;
                m.Creator = user.Name;
                m.Updator = user.Name;
                m.UpdatorID = user.ID;
                m.MallID = mallId;
                m.SkuID = wineWish.SkuID;
                m.ActID = actId;
                m.ProductID = productId;
                m.Property1 = wineWish.Title;
                m.Property2 = wineWish.SubTitle;
                m.Photo1 = wineWish.Photo1;
                m.Photo2 = wineWish.Photo2;
                m.ColorAttr = new List<ColorAttribute> {
                new ColorAttribute{ Type=Enum.Custom.ColorTypeEnum.Wishes,Font=wineWish.SubTitleFont,Size=wineWish.FontSize},
                new ColorAttribute{ Type=Enum.Custom.ColorTypeEnum.MainTitle,Font=wineWish.TitleFont}
                };
                customConfigRep.Insert(m);

            }

        }

        private void SaveWineLabelBack(long actId, long mallId, long productId, List<WineLabelBackCreationModel> wineLabelBack, List<CustomConfig> oldWineLabelBack, CMSUserSModel user)
        {
            var addList = new List<CustomConfig>();
            var delList = new List<long>();
            foreach (var item in wineLabelBack)
            {
                var m = oldWineLabelBack.FirstOrDefault(x => x.ID == item.ID);
                if (m == null)
                {
                    addList.Add(new CustomConfig(Enum.Custom.CustomConfigType.WineLabelBack)
                    {
                        MallID = mallId,
                        ActID = actId,
                        ProductID = productId,
                        Property1 = item.Property1,
                        Property2 = item.Property2,
                        Photo1 = item.Photo1,
                        SkuID = item.SkuID,
                        Creator = user.Name,
                        CreatorID = user.ID,
                        Updator = user.Name,
                        UpdatorID = user.ID,
                        Sort = item.Sort
                    });
                }
                else
                {
                    customConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Property1, item.Property1).Set(t => t.Property2, item.Property2).Set(t => t.Photo1, item.Photo1)
                    .Set(t => t.ProductID, productId).Set(t => t.Sort, item.Sort)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                    oldWineLabelBack.Remove(m);
                }
            }

            delList = oldWineLabelBack.Select(x => x.ID).ToList();
            if (addList.Count > 0) { customConfigRep.InsertBatch(addList); }
            if (delList.Count > 0)
            {
                customConfigRep.UpdateMany(x => delList.Contains(x.ID),
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        private void SaveWineLabel(long actId, long mallId, long productId, List<WineLabelCreationModel> wineLabel, List<CustomConfig> oldWineLabel, CMSUserSModel user)
        {
            var addList = new List<CustomConfig>();
            var delList = new List<long>();
            foreach (var item in wineLabel)
            {
                var m = oldWineLabel.FirstOrDefault(x => x.ID == item.ID);
                if (m == null)
                {
                    addList.Add(new CustomConfig(Enum.Custom.CustomConfigType.WineLabel)
                    {
                        MallID = mallId,
                        ActID = actId,
                        ProductID = productId,
                        Property1 = item.Property1,
                        Property2 = item.Property2,
                        Photo1 = item.Photo1,
                        SkuID = item.SkuID,
                        Creator = user.Name,
                        CreatorID = user.ID,
                        Updator = user.Name,
                        UpdatorID = user.ID,
                        Sort = item.Sort
                    });
                }
                else
                {
                    customConfigRep.UpdateOne(x => x.ID == m.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Property1, item.Property1).Set(t => t.Property2, item.Property2).Set(t => t.Photo1, item.Photo1)
                    .Set(t => t.ProductID, productId).Set(t => t.Sort, item.Sort)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
                    oldWineLabel.Remove(m);
                }
            }

            delList = oldWineLabel.Select(x => x.ID).ToList();
            if (addList.Count > 0) { customConfigRep.InsertBatch(addList); }
            if (delList.Count > 0)
            {
                customConfigRep.UpdateMany(x => delList.Contains(x.ID),
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        private Result<string> CheckData(SaveCreationActRequest request)
        {
            var result = new Result<string>();
            if (request.ProductID == 0)
            {
                result.SetError("请选择商品");
                return result;
            }
            if (request.ActType == 0 || request.ActType == ActTypeEnum.Normal)
            {
                result.SetError("参数错误，商品类型错误");
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var entity = work.ProductRep.Get(x => x.ID == request.ProductID && x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OnSaleStatus == Enum.OnSaleStatus.OnSale);
                if (entity == null)
                {
                    result.SetError("商品不存在，请重新选择");
                    return result;
                }
                result.Data = entity.Name;
            }
            var act = customActivityRep.Get(x => x.MallID == request.MallID && x.ID != request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ProductID == request.ProductID);
            if (act != null)
            {
                result.SetError("该商品已参加定制，请重新选择商品");
                return result;
            }
            if (request.EstimateTime <= 0)
            {
                result.SetError("定制预计总耗时不能小于等于0");
                return result;
            }

            var res = new Result();
            if (request.ActType == ActTypeEnum.Creation)
            {
                res = CheckDataWineBody(request.WineBody);
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }
                res = CheckDataWineLable(request.WineLabel);
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }

                res = CheckDataWineLableBack(request.WineLabelBack);
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }
                res = CheckDataWineWish(request.WineWish);
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }
            }

            return result;
        }

        private Result CheckDataWineBody(List<WineBodyModel> wineBodys)
        {
            var res = new Result();

            if (wineBodys == null || wineBodys.Count == 0)
            {
                res.SetError("酒体配置信息不能为空");
                return res;
            }
            foreach (var wineBody in wineBodys)
            {
                if (string.IsNullOrWhiteSpace(wineBody.Property2))
                {
                    res.SetError("酒体配置信息不全");
                    return res;
                }
            }
            return res;
        }

        private Result CheckDataWineWish(List<WineWishCreationModel> wineWishs)
        {
            var res = new Result();

            if (wineWishs == null || wineWishs.Count == 0)
            {
                res.SetError("定制文字信息不能为空");
                return res;
            }
            foreach (var wineWish in wineWishs)
            {
                if (string.IsNullOrWhiteSpace(wineWish.FontSize) || string.IsNullOrWhiteSpace(wineWish.SubTitle) || string.IsNullOrWhiteSpace(wineWish.SubTitleFont) || string.IsNullOrWhiteSpace(wineWish.Title) || string.IsNullOrWhiteSpace(wineWish.TitleFont))
                {
                    res.SetError("定制文字信息不全");
                    return res;
                }

                if (string.IsNullOrWhiteSpace(wineWish.Photo1) || string.IsNullOrWhiteSpace(wineWish.Photo2))
                {
                    res.SetError("寄语合成图缺失");
                    return res;
                }
            }

            return res;
        }

        private Result CheckDataWineLableBack(List<WineLabelBackCreationModel> wineLabelBack)
        {
            var res = new Result();
            if (wineLabelBack == null || wineLabelBack.Count == 0)
            {
                res.SetError("酒标背景信息不能为空");
                return res;
            }
            foreach (var item in wineLabelBack)
            {
                if (string.IsNullOrWhiteSpace(item.Property1) || string.IsNullOrWhiteSpace(item.Property2) || string.IsNullOrWhiteSpace(item.SkuID) || string.IsNullOrWhiteSpace(item.Photo1))
                {
                    res.SetError("酒标背景信息不全");
                    return res;
                }
            }

            return res;
        }

        private Result CheckDataWineLable(List<WineLabelCreationModel> wineLabel)
        {
            var res = new Result();
            if (wineLabel == null || wineLabel.Count == 0)
            {
                res.SetError("酒标信息不能为空");
                return res;
            }
            foreach (var item in wineLabel)
            {
                if (string.IsNullOrWhiteSpace(item.Property1) || string.IsNullOrWhiteSpace(item.Property2) || string.IsNullOrWhiteSpace(item.SkuID) || string.IsNullOrWhiteSpace(item.Photo1))
                {
                    res.SetError("酒标背景信息不全");
                    return res;
                }
            }

            return res;

        }

        #endregion

        public void DeleteConfig(long id)
        {
            customConfigRep.DeleteOne(x => x.ID == id && x.Status == Mallcoo.Lib.Enum.Status.Deleted);
        }

        /// <summary>
        /// 更新配置
        /// </summary>
        /// <param name="id"></param>
        /// <param name="p2"></param>
        public void UpdateConfig(long id, string p2)
        {
            customConfigRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.Property2, p2));
        }

        /// <summary>
        /// 获取私定商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<List<GetCustomProductModel>> GetCustomProducts(long mallID)
        {
            var result = new Result<List<GetCustomProductModel>>();
            result.Data = new List<GetCustomProductModel>();
            var acts = customActivityRep.GetList(x => x.MallID == mallID && x.ActType == ActTypeEnum.Normal && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var shopIDs = acts.Select(x => x.ShopID).Distinct().ToList();
            var shops = ShopShowConfigBusiness.GetInstance.GetShopListByIds(mallID, shopIDs);
            var productIds = acts.Select(x => x.ProductID).Distinct().ToList();
            var products = ProductBusiness.GetInstance.GetInfoByIDs(mallID, productIds);
            foreach (var item in acts)
            {
                var shop = shops.FirstOrDefault(x => x.ShopID == item.ShopID) ?? new Entity.Other.ShopShowConfig();
                var product = products.FirstOrDefault(x => x.ProductId == item.ProductID) ?? new ProductInfoByIDDomain();
                result.Data.Add(new GetCustomProductModel
                {
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    ProductID = item.ProductID,
                    ProductName = product.Name
                });
            }
            return result;
        }


        /// <summary>
        /// 获取酒标配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="configType"></param>
        /// <returns></returns>
        public Result<List<GetLabelConfigModel>> GetLabelConfigs(long mallID, CustomConfigType configType)
        {
            var result = new Result<List<GetLabelConfigModel>>();
            result.Data = new List<GetLabelConfigModel>();
            var excludeActIds = CustomActivityBusiness.GetInstance.GetExcludeIds(mallID);
            var labelConfigs = customConfigRep.GetList(x => x.MallID == mallID && !excludeActIds.Contains(x.ActID) && x.Type == configType && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            foreach (var config in labelConfigs)
            {
                result.Data.Add(new GetLabelConfigModel
                {
                    ID = config.ID,
                    Name = config.Property2,
                    ImgUrl = config.Photo1
                });
            }
            return result;
        }

        /// <summary>
        /// 根据活动类型获取活动Id
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actType"></param>
        /// <returns></returns>
        public List<long> GetExcludeIds(long mallID)
        {
            return customActivityRep.GetExcludeIds(mallID);
        }

        /// <summary>
        /// 标记删除
        /// </summary>
        /// <param name="id"></param>
        public void UpdConfigStatus(long id)
        {
            customConfigRep.UpdateOne(x => x.ID == id && x.Status == Mallcoo.Lib.Enum.Status.Normal, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted));
        }

        /// <summary>
        /// 获取酒体说明
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<string> GetWineBodyDesc(GetWineBodyDescRequest request)
        {
            var result = new Result<string>();
            var act = customActivityRep.Get(x => x.ID == request.ActID && x.ProductID == request.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (act == null)
            {
                result.SetError("参数错误，未查询到指定活动");
                return result;
            }
            if (string.IsNullOrEmpty(request.SkuID))
            {
                result.SetError("参数错误，skuID不能为空");
                return result;
            }
            string pValueId = request.SkuID.Split(',')[0];
            long.TryParse(pValueId, out long propertyValueId);
            var config = customConfigRep.Get(x => x.ActID == request.ActID && x.Type == CustomConfigType.WineBody && x.ProductID == request.ProductID && x.PropertyValueID == propertyValueId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (config == null)
            {
                result.SetError("未获取到酒体说明");
                return result;
            }
            result.Data = config.Property2;
            return result;
        }

        /// <summary>
        /// 修改商品生产车间
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Result UpdateActWorkShop(UpdateActWorkShopRequest request, CMSUserSModel user)
        {
            if (request.WorkShop == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            var entity= customActivityRep.FindOneAndUpdate(x => x.ID == request.ActID && x.MallID == request.MallID, x => x
             .Set(t => t.WorkShopType, request.WorkShop).Set(t=>t.UpdateTime,DateTime.Now).Set(t=>t.Updator, user.NickName).Set(t=>t.UpdatorID,user.ID));
            if (entity == null)
            {
                return Result.Error(CodeEnum.Error, "修改失败，请刷新后重试");
            }
            return Result.Success(); 
        }
    }
}
