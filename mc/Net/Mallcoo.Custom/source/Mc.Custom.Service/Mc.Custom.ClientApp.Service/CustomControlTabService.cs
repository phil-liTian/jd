using Mc.Custom.ClientApp.Repository.CustomControl;
using Mc.Custom.ClientApp.Service.ContractModel.CustomControls;
using Mc.Custom.Entity.CustomControl;
using Mc.Mall.Enum;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CustomControlTabService
    {
        public static CustomControlTabSettingRepo customControlTabSettingRepo => RepositoryContainer.Resolve<CustomControlTabSettingRepo>();

        public async static Task<TabHomeControlResponse> TabHomeControl(TabHomeControlRequest request)
        {
            var result = new TabHomeControlResponse();
            var controlSetting = await customControlTabSettingRepo.GetAsync(o => o.MallID == request.MallID);
            if (controlSetting == null)
            {
                result.Code = 0;
                result.Message = "控件内容未配置";
                return result;
            }
            result.Data = new List<TabHomeControlModel>();

            var shoppingResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "GetShoppingList",
                Args = new List<string> { request.MallID.ToString(), "" }
            })).ConfigureAwait(false);
            var shoppingResponse = "";
            if (shoppingResult.Code == 1 && shoppingResult.Data != null && shoppingResult.Data.IsSuccess == true)
            {
                shoppingResponse = shoppingResult.Data.Response;
            }

            try
            {
                foreach (var item in controlSetting.Items)
                {
                    var _item = new TabHomeControlModel()
                    {
                        Title = item.Title,
                        SubTitle = item.SubTitle,
                        DataSource = item.DataSource,
                        ShowType = item.ShowType,
                        Count = item.Count,
                    };
                    switch (item.DataSource)
                    {
                        case Enum.CustomControl.TabControlDataSourceEnum.Tuan:
                            //_item.Items = await WYHomeControlTuan(controlSetting.MallID, item);
                            break;
                        case Enum.CustomControl.TabControlDataSourceEnum.BonusGift:
                            //_item.Items = await WYHomeControlBonusGift(controlSetting.MallID, item);
                            break;
                        case Enum.CustomControl.TabControlDataSourceEnum.Activity:
                            //_item.Items = await WYHomeControlActivityPromotion(controlSetting.MallID, item, PromotionUsedForType.Activity);
                            break;
                        case Enum.CustomControl.TabControlDataSourceEnum.Promotion:
                            //_item.Items = await WYHomeControlActivityPromotion(controlSetting.MallID, item, PromotionUsedForType.Promotion);
                            break;
                        case Enum.CustomControl.TabControlDataSourceEnum.Shopping:
                            _item.Items = await TabHomeControlShopping(controlSetting.MallID, shoppingResponse, item);
                            break;
                    }
                    _item.Count = _item.Items.Count();
                    result.Data.Add(_item);
                }
            }
            catch (CustomControlTabDataException ex)
            {
                result.Code = ex.Code;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }
        /// <summary>
        /// 获取 电商精品聚合 列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="shoppingResponse"></param>
        /// <param name="controlSetting"></param>
        /// <returns></returns>
        public async static Task<IEnumerable<TabHomeControlDataItemModel>> TabHomeControlShopping(long mallid,string shoppingResponse, CustomControlTabModel controlSetting)
        {
            if (string.IsNullOrEmpty(shoppingResponse))
            {
                throw new CustomControlTabDataException(0, "未查询到相关数据");
            }
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<TabHomeControl_Model>(shoppingResponse);
            if (bindResObj != null && bindResObj.m == 1 && bindResObj.d != null && bindResObj.d.ProductCategoryList != null && bindResObj.d.ProductCategoryList.Count > 0)
            {
                if (controlSetting.SubDataID == 0)
                {//全部
                    var allList = new List<Productchosenlist>();

                    foreach (Productcategorylist pList in bindResObj.d.ProductCategoryList)
                    {
                        allList.AddRange(pList.ProductChosenList);
                    }

                    var sList = allList.OrderBy(o => o.Rank).ToList();//升序

                    var shopList = sList.Select(o => new TabHomeControlDataItemModel()
                    {
                        ID = o.ItemID,
                        Title = o.Title,
                        Image = o.Photo,
                        Price = (decimal)o.Price,
                        MarketPrice = (decimal)o.MarketPrice,
                        Type = (int)o.Type,
                        Bonus = o.Point,
                        SaleCount = o.SaleCount,
                    });

                    if (shopList.Count() > controlSetting.Count)
                    {
                        return shopList.Take(controlSetting.Count).ToList();
                    }
                    return shopList;

                }
                else
                {
                    var categoryShopList = bindResObj.d.ProductCategoryList.Where(e => e.ID == controlSetting.SubDataID).FirstOrDefault();
                    if (categoryShopList != null)
                    {
                        var shopList = categoryShopList.ProductChosenList.Select(o => new TabHomeControlDataItemModel()
                        {
                            ID = o.ItemID,
                            Title = o.Title,
                            Image = o.Photo,
                            Price = (decimal)o.Price,
                            MarketPrice = (decimal)o.MarketPrice,
                            Type = (int)o.Type,
                            Bonus = o.Point,
                            SaleCount = o.SaleCount,
                        });
                        if (shopList.Count() > controlSetting.Count)
                        {
                            return shopList.Take(controlSetting.Count).ToList();
                        }
                        return shopList;
                    }
                }
         
            }

            return new List<TabHomeControlDataItemModel>();

        }


        #region 【南翔印象城】【11155】【首页定制组件】
        public async static Task<TabHomeControlResponse> TabModuleConfig(TabHomeControlRequest request)
        {
            var result = new TabHomeControlResponse();
            var controlSetting = await customControlTabSettingRepo.GetAsync(o => o.MallID == request.MallID);
            if (controlSetting == null)
            {
                result.Code = 0;
                result.Message = "控件内容未配置";
                return result;
            }
            result.Data = new List<TabHomeControlModel>();
            try
            {
                foreach (var item in controlSetting.Items)
                {
                    var _item = new TabHomeControlModel()
                    {
                        Title = item.Title,
                        SubTitle = item.SubTitle,
                        DataSource = item.DataSource,
                        ShowType = item.ShowType,
                        Count = item.Count,
                        SubDataID = item.SubDataID,
                        DefaultIcon = item.DefaultIcon,
                        HighlightIcon = item.HighlightIcon
                    };
                    result.Data.Add(_item);
                }
            }
            catch (CustomControlTabDataException ex)
            {
                result.Code = ex.Code;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 聚合分类 电商列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<TabModelShoppingListResponse> GetTabModuleShoppingList(TabModelShoppingListRequest request)
        {
            var result = new TabModelShoppingListResponse();

            var shoppingResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "GetShoppingList",
                Args = new List<string> { request.MallID.ToString(), "" }
            })).ConfigureAwait(false);
            var shoppingResponse = "";
            if (shoppingResult.Code == 1 && shoppingResult.Data != null && shoppingResult.Data.IsSuccess == true)
            {
                shoppingResponse = shoppingResult.Data.Response;

                if (string.IsNullOrEmpty(shoppingResponse))
                {
                    result.Code = 0;
                    result.Message = "未查询到相关数据";
                    return result;
                }

                try
                {
                    var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<TabHomeControl_Model>(shoppingResponse);
                    if (bindResObj != null && bindResObj.m == 1 && bindResObj.d != null && bindResObj.d.ProductCategoryList != null && bindResObj.d.ProductCategoryList.Count > 0)
                    {
                        if (request.SubDataID == 0)
                        {//全部
                            var allList = new List<Productchosenlist>();

                            foreach (Productcategorylist pList in bindResObj.d.ProductCategoryList)
                            {
                                allList.AddRange(pList.ProductChosenList);
                            }

                            var sList = allList.OrderBy(o => o.Rank).ToList();//升序

                            var shopList = sList.Select(o => new TabHomeControlDataItemModel()
                            {
                                ID = o.ItemID,
                                Title = o.Title,
                                Image = o.Photo,
                                Price = (decimal)o.Price,
                                MarketPrice = (decimal)o.MarketPrice,
                                Type = (int)o.Type,
                                Bonus = o.Point,
                                SaleCount = o.SaleCount,
                            }).ToList();

                            //if (shopList.Count() > controlSetting.Count)
                            //{
                            //    return shopList.Take(controlSetting.Count).ToList();
                            //}
                            result.Data = shopList;
                            return result;

                        }
                        else
                        {
                            var categoryShopList = bindResObj.d.ProductCategoryList.Where(e => e.ID == request.SubDataID).FirstOrDefault();
                            if (categoryShopList != null)
                            {
                                var shopList = categoryShopList.ProductChosenList.Select(o => new TabHomeControlDataItemModel()
                                {
                                    ID = o.ItemID,
                                    Title = o.Title,
                                    Image = o.Photo,
                                    Price = (decimal)o.Price,
                                    MarketPrice = (decimal)o.MarketPrice,
                                    Type = (int)o.Type,
                                    Bonus = o.Point,
                                    SaleCount = o.SaleCount,
                                }).ToList();
                                //if (shopList.Count() > controlSetting.Count)
                                //{
                                //    return shopList.Take(controlSetting.Count).ToList();
                                //}
                                result.Data = shopList;
                                return result;
                            }
                        }

                    }
                }
                catch (CustomControlTabDataException ex)
                {
                    result.Code = ex.Code;
                    result.Message = ex.Message;
                }
                catch (Exception ex)
                {
                    result.Code = -1;
                    result.Message = ex.Message;
                }

                return result;

            }

            result.Code = 0;
            result.Message = "未查询到相关数据";
            return result;

            
        }


        #endregion




    }

    public class CustomControlTabDataException : Exception
    {
        public int Code { get; set; }
        public CustomControlTabDataException(int code, string message) : base(message)
        {
            Code = code;
        }
    }
}
