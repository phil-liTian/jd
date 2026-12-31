using Mc.HF.ContractModels;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Entity.Other;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.Task.OrderService
{
    public class ShowShopListAutoUpdateService
    {
        #region GetInstance
        private static Lazy<ShowShopListAutoUpdateService> _lazy = new Lazy<ShowShopListAutoUpdateService>(() => { return new ShowShopListAutoUpdateService(); });
        public static ShowShopListAutoUpdateService GetInstance => _lazy.Value;
        private ShowShopListAutoUpdateService() { }
        #endregion

        #region Init
        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        private ShopShowConfigRepository ShopShowConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ShopShowConfigRepository>();
        #endregion

        string redis_lock_str = "Shopping_ShowShopListAutoUpdate_PageIndex";
        public JobResponse<string> AutoUpdate(int pageSize = 100)
        {
            int pageIndex = 1;
            try
            {
                try
                {
                    var pageIndexStr = RedisService.GetInstance.GetStr(redis_lock_str);
                    int.TryParse(pageIndexStr, out pageIndex);
                    if (pageIndex <= 0)
                    {
                        pageIndex = 1;
                    }
                    Loger.GetInstance.LogInfo($"ShowShopListAutoUpdateService ,message pageIndex：{pageIndex}");
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogError($"ShowShopListAutoUpdateService Error,message 获取缓存出错：{ex.ToString()}");
                    pageIndex = 1;
                }


                List<ShopShowConfig> shopShowConfigList = ShopShowConfigRep.GetPageList(pageIndex, pageSize);
                if (shopShowConfigList.Count < pageSize)
                {
                    pageIndex = 0;
                }
                if (shopShowConfigList.Count == 0)
                {
                    RedisService.GetInstance.SetStr(redis_lock_str, (++pageIndex).ToString());
                    return JobResponse.Ok(pageIndex.ToString());
                }
                var requestList = (from a in shopShowConfigList
                                   group a by a.MallID into gp
                                   select new Mc.MallService.ContractModel.Request.GetShopFlxListRequest
                                   {
                                       MallID = gp.Key,
                                       ShopIDList = gp.Where(o => o.ShopID != WebConfig.VirtulShopID).Select(o => o.ShopID).ToList(),
                                       PageIndex = 1,
                                       PageSize = pageSize
                                   }).Where(x => x.ShopIDList.Count > 0).ToList();

                if (requestList.Count == 0)
                {
                    RedisService.GetInstance.SetStr(redis_lock_str, (++pageIndex).ToString());
                }

                foreach (var request in requestList)
                {
                    var response = Mc.MallService.Client.APIClient.GetInstance.GetShopFlxList(request);
                    Loger.GetInstance.LogInfo($"ShowShopListAutoUpdateService mallservice,message ：{JsonConvert.SerializeObject(response)}");
                    var data = response.Data?.Data?.Data ?? null;
                    if (data == null || data.Count == 0)
                    {
                        continue;
                    }
                    foreach (var item in shopShowConfigList)
                    {
                        if (item.ShopID == WebConfig.VirtulShopID) { continue; }
                        var shop = data.FirstOrDefault(o => o.ID == item.ShopID);
                        if (shop == null)
                        {
                            continue;
                        }
                        //if (item.ShopCode == shop.ShopCode  && item.ShopLogo == shop.Logo && item.ShopName == shop.Name && item.ShopAlias == shop.SecondaryName && shop.Name.ToLower()==item.SearchShopName)
                        //{
                        //    if (shop.ShopFloorList != null && shop.ShopFloorList.Count > 0)
                        //    {
                        //        if (shop.ShopFloorList.FirstOrDefault().DoorNo == item.DoorNo && shop.ShopFloorList.FirstOrDefault().FloorName == item.FloorName
                        //            && floors.All(x=>item.Floors.Contains(x))) { continue; }
                        //    }
                        //    else {
                        //        continue;
                        //    }
                        //}
                        List<string> floors = shop.ShopFloorList?.Where(x => !string.IsNullOrWhiteSpace(x.FloorName))?.Select(x => x.FloorName).ToList() ?? new List<string>();
                        List<Entity.Other.Floor> floorList = shop.ShopFloorList?.Where(x => !string.IsNullOrWhiteSpace(x.FloorName))?.Select(x => new Entity.Other.Floor
                        {
                            FloorID=x.floorId,
                            FloorName = x.FloorName,
                            DoorNo = x.DoorNo
                        }).ToList() ?? new List<Entity.Other.Floor>();
                        string doorNo = shop.ShopFloorList?.FirstOrDefault()?.DoorNo ?? "";
                        string floorName = shop.ShopFloorList?.FirstOrDefault()?.FloorName ?? "";
                        string searchName = shop.Name.ToLower();
                        string searchAlias = string.IsNullOrWhiteSpace(shop.SecondaryName) ? "" : shop.SecondaryName.ToLower();
                        string initial = "";
                        if (!string.IsNullOrWhiteSpace(shop.PinYin))
                        {
                            initial = shop.PinYin.Substring(0, 1).ToUpper();
                        }
                        ShopShowConfigRep.UpdateOne(o => o.ID == item.ID, x => x
                        .Set(t => t.ShopCode, shop.ShopCode)
                        .Set(t => t.ShopLogo, shop.Logo)
                        .Set(t => t.ShopName, shop.Name)
                        .Set(t => t.ShopAlias, shop.SecondaryName)
                        .Set(t => t.SearchShopName, searchName)
                        .Set(t => t.SearchShopAlias, searchAlias)
                        .Set(t => t.DoorNo, doorNo)
                        .Set(t => t.FloorName, floorName)
                        .Set(t => t.Floors, floors)
                        .Set(t => t.FloorList, floorList)
                        .Set(t => t.CommercialTypeId, shop.CommercialTypeId)
                        .Set(t => t.CommercialTypeName, shop.CommercialTypeName)
                        .Set(t => t.SubCommercialTypeId, shop.SubCommercialTypeId)
                        .Set(t => t.SubCommercialTypeName, shop.SubCommercialTypeName)
                        .Set(t => t.PinYin, shop.PinYin)
                        .Set(t => t.Initial, initial)
                        .Set(t => t.AutoUpdateTime, DateTime.Now));
                    }
                }


            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(string.Format("ShowShopListAutoUpdateService Error,message：{0}", ex.ToString()));
            }
            finally
            {
                RedisService.GetInstance.SetStr(redis_lock_str, (++pageIndex).ToString());
            }
            return JobResponse.Ok(pageIndex.ToString());
        }
    }
}
