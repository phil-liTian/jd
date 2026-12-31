using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    /// <summary>
    ///查询新天地的商户信息
    /// </summary>
    public class XTD_ShopDataJob : IJob
    {
        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo($"新天地商户列表获取-{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
            // 获取配置的商场
            var config_mallids = new List<long>() { };
            var config_mallid_res = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigByKeyAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = 10008,
                ConfigKey = "CustomService_XTDShopDataMallIDS"
            });
            Mc.Util.LocalLog.GetInstance.LogInfo($"新天地商户列表获取-CustomService_XTDShopDataMallIDS-{config_mallid_res.Code}");
            if (config_mallid_res.Code != 0)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"新天地商户列表获取-CustomService_XTDShopDataMallIDS-{config_mallid_res.Data.ConfigValue}");
                config_mallid_res.Data.ConfigValue.Split(',').ToList().ForEach(e =>
                {
                    config_mallids.Add(Convert.ToInt64(e));
                });
            }
            foreach (var item in config_mallids)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"新天地商户列表获取-获取数据-{item}");
                var pageIndex = 1;
                var iswhile = true;
                var shopList = new List<object>();
                do
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"新天地商户列表获取-获取数据-{item}-{pageIndex}");
                    var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopPageListAsync(new Mall.Service.ContractModel.GetShopPageListRequest()
                    {
                        MallID = item,
                        PageIndex = pageIndex,
                        PageSize = 20
                    });
                    Mc.Util.LocalLog.GetInstance.LogInfo($"新天地商户列表获取-获取数据-{item}-{pageIndex}-{shopListRes.Code}");
                    if (shopListRes.Code != 0)
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"新天地商户列表获取-获取数据-{item}-{pageIndex}-{shopListRes.Data.Count}");
                        var list = shopListRes.Data;
                        foreach (var shopItem in list)
                        {
                            var ActListRes = await Mc.Custom.Client.APIClient.GetInstance.GetActList(new ClientApp.Service.ContractModel.Shop.GetActListRequest() {
                                ShopID = shopItem.ShopID,
                                MallID = shopItem.MallID
                            });
                            if (ActListRes.Code == 1)
                            {
                                #region 
                                var floorNameExt = shopItem.ShopFloorList != null && shopItem.ShopFloorList.Count > 0 ? string.Join(",", shopItem.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.FloorName).Distinct().ToArray()) : "";
                                var doorNoExt = shopItem.ShopFloorList != null && shopItem.ShopFloorList.Count > 0 ? string.Join(",", shopItem.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.DoorNo).Distinct().ToArray()) : "";
                                var address = (!string.IsNullOrWhiteSpace(shopItem.BlockName) ? shopItem.BlockName + "/" : "");
                                if (shopItem.ShopFloorList != null && shopItem.ShopFloorList.Count > 0)
                                {
                                    if (shopItem.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.FloorName).Distinct().ToArray().Length == 1 || shopItem.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.DoorNo).Distinct().ToArray().Length == 1)
                                    {
                                        address += (!string.IsNullOrWhiteSpace(floorNameExt) ? floorNameExt + " " : "") + " " + (!string.IsNullOrWhiteSpace(doorNoExt) ? doorNoExt + "/" : "");
                                    }
                                    else
                                    {
                                        foreach (var f in shopItem.ShopFloorList)
                                        {
                                            address += (!string.IsNullOrWhiteSpace(f.FloorName) ? f.FloorName + " " : "") + " " + (!string.IsNullOrWhiteSpace(f.DoorNo) ? f.DoorNo + "/" : "");
                                        }
                                    }
                                }

                                //以/结尾时，则去掉/
                                address = address.Trim();
                                if (address.Length > 0 && address[address.Length - 1] == '/')
                                {
                                    address = address.Substring(0, address.Length - 1);
                                }
                                #endregion
                                var ActList = new List<object>();
                                if (ActListRes.Data.SGModelList != null && ActListRes.Data.SGModelList.Count > 0)
                                {
                                    foreach (var sGItem in ActListRes.Data.SGModelList)
                                    {
                                        ActList.Add(new
                                        {
                                            name = sGItem.Name,
                                            photo = sGItem.Photo,
                                            id= sGItem.GrouponID,
                                            type=1,//团购
                                        });
                                        if (ActList.Count >= 2)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (ActList.Count < 2 && ActListRes.Data.SAModelList != null && ActListRes.Data.SAModelList.Count > 0)
                                {
                                    foreach (var sAItem in ActListRes.Data.SAModelList)
                                    {
                                        ActList.Add(new
                                        {
                                            name = sAItem.Name,
                                            photo = sAItem.Photo,
                                            id = sAItem.ActivityID,
                                            type = 2,//活动
                                        });
                                        if (ActList.Count >= 2)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (ActList.Count < 2 && ActListRes.Data.SPModelList != null && ActListRes.Data.SPModelList.Count > 0)
                                {
                                    foreach (var sPItem in ActListRes.Data.SPModelList)
                                    {
                                        ActList.Add(new
                                        {
                                            name = sPItem.Name,
                                            photo = sPItem.Photo,
                                            id = sPItem.PromotionID,
                                            type = 3,//优惠
                                        });
                                        if (ActList.Count >= 2)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (ActList.Count >= 2)
                                {

                                    shopList.Add(new
                                    {
                                        name = shopItem.ShopName,
                                        addressExt = address,
                                        logo = shopItem.Logo,
                                        id=shopItem.ShopID,
                                        actList = ActList,
                                    });
                                }
                            }
                            else
                            {
                                iswhile = false;
                            }
                            if (shopList.Count >= 6)
                            {
                                break;
                            }
                        }
                        if (shopList.Count >= 6)
                        {
                            iswhile = false;
                        }
                        if (list.Count<20)
                        {
                            iswhile = false;
                        }
                    }
                    else//如果失败就终止循环
                    {
                        iswhile = false;
                    }
                    pageIndex = pageIndex + 1;
                } while (iswhile);
                if (shopList.Count >= 2)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"新天地商户列表获取-获取数据-{item}-{JsonConvert.SerializeObject(shopList)}");
                    var redisRes = await Mc.Custom.Client.APIClient.GetInstance.SetRedisData(new ClientApp.Service.ContractModel.RedisRequest()
                    {
                        Key = $"XTDShopData:{item}",
                        Value = JsonConvert.SerializeObject(shopList),
                        Minutes = 60 * 4+5
                    });
                }
            }
        }
    }
}
