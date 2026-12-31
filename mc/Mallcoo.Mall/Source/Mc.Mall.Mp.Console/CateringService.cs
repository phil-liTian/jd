using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console
{
    public class CateringService
    {
        private MallQueueConfigRepo mallQueueConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallQueueConfigRepo>();
            }
        }

        private MallCateringConfigRepo mallCateringConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCateringConfigRepo>();
            }
        }
        private MallCategoryRepo mallCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }

        private ShopQueueConfigRepo shopQueueConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopQueueConfigRepo>();
            }
        }


        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private ShopCateringConfigRepo shopCateringConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopCateringConfigRepo>();
            }
        }

        private ThirdPartyShopCodeRepositoryAsync thirdPartyShopCodeRepositoryAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>();
            }
        }

        private BookRepo bookRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BookRepo>();
            }
        }


        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }


        public IEnumerable<long> GetMallIDs()
        {
            var malls = mallRepo.GetListAsync(null, null, Builders<Entity.Mall>.Sort.Ascending(m => m.ID));
            //return malls.Result.Select(m => m.ID);
            return new long[] { 10008 };
        }

        //1.原菜系设置中涉及的菜系对应的二级业态的“业态类型”全部刷为“餐饮”，其下的商户的商户类型全部刷为“餐饮。”
        public void P1()
        {
            var malls = GetMallIDs();
            foreach (var mall in malls)
            {
                try
                {
                    var allConfig = mallQueueConfigRepo.GetAsync(m => m.MallID == mall).Result;
                    if (allConfig == null)
                    {
                        System.Console.WriteLine("商场：" + mall + "，未配置餐饮相关设置");
                        continue;
                    }
                    var subCommercial = allConfig.CuisineList.Select(m => m.SubCommercialTypeID).Distinct();

                    var count = 0;
                    var shopCount = 0;

                    foreach (var item in subCommercial)
                    {
                        count++;
                        var category = mallCategoryRepo.GetAsync(m => m.Code == item && m.MallID == mall).Result;
                        if (category != null)
                        {
                            category.CategoryType = 1;
                            mallCategoryRepo.FindOneAndUpdateAsync(m => m.ID == category.ID, category);

                            //其下的商户
                            var shops = shopRepo.GetListAsync(m => m.MallID == mall && m.SubCommercialTypeID == item).Result;
                            foreach (var shop in shops)
                            {
                                shop.ShopType = Mc.Mall.Enum.ShopType.Restaurant;
                                shopRepo.FindOneAndUpdateAsync(m => m.ID == shop.ID && m.MallID == mall, shop);
                                shopCount++;
                            }
                        }
                    }
                    System.Console.WriteLine("商场：" + mall + "，总共处理二级业态： " + count + "，总共处理商户： " + shopCount);
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine("商场：" + mall + "，出现异常 " + ex.Message);
                }
            }
            System.Console.WriteLine("\r\n\r\n");
        }

        //2.原“商家排号”中的商户，全部刷入商户外部ID管理中，相关字段说明：
        public void P2()
        {
            var malls = GetMallIDs();
            var mw = "meiweibuyongdeng";
            foreach (var mall in malls)
            {
                try
                {
                    var count = 0;
                    var shopQueueConfig = shopQueueConfigRepo.GetListAsync(m => m.MallID == mall).Result;
                    foreach (var config in shopQueueConfig)
                    {
                        var shop = shopRepo.GetAsync(m => m.ID == config.ShopID && m.MallID == mall).Result;

                        count++;
                        if (config.Status != Mc.Mall.Enum.Status.Deleted)
                        {
                            if (string.IsNullOrWhiteSpace(config.ThirdPartyShopID)) continue;

                            //刷外部商户ID
                            var thirdShopCode = thirdPartyShopCodeRepositoryAsync.GetAsync(m => m.TPSTID == mw && m.MallID == mall && m.ShopID == config.ShopID && !m.IsInline).Result;
                            if (thirdShopCode == null)
                            {
                                thirdShopCode = new ThirdPartyShopCode() { MallID = mall, IsInline = false, DevID = 0, TPSTID = mw, ShopID = config.ShopID, ThirdPartyCode = config.ThirdPartyShopID, CreateID = 0, CreateName = "Sys_Insert", CreateTime = DateTime.Now };
                            }
                            else
                            {
                                thirdShopCode.ThirdPartyCode = config.ThirdPartyShopID;
                            }
                            thirdPartyShopCodeRepositoryAsync.FindOneAndUpdateAsync(m => m.TPSTID == mw && m.MallID == mall && m.ShopID == config.ShopID && !m.IsInline, thirdShopCode, true);


                            //刷数据进ShopCateringConfig表
                            var shopCateringConfig = shopCateringConfigRepo.GetAsync(m => m.MallID == mall && m.ShopID == config.ShopID).Result;
                            if (shopCateringConfig == null)
                            {
                                shopCateringConfig = new ShopCateringConfig
                                {
                                    MallID = mall,
                                    ShopID = config.ShopID,
                                    ShopName = config.ShopName,
                                    Status = Mc.Mall.Enum.Status.Normal,
                                    IsQueueUp = config.Status == Mc.Mall.Enum.Status.Normal ? true : false,
                                    CreateTime = DateTime.Now,
                                    Creator = "Sys_Insert",
                                    ThirdPartyName = "其他_美味不用等",
                                    ThirdPartyShopID = config.ThirdPartyShopID,
                                    CategoryName = shop.CommercialTypeName + "_" + shop.SubCommercialTypeName
                                };
                            }
                            else
                            {
                                shopCateringConfig.IsQueueUp = config.Status == Mc.Mall.Enum.Status.Normal ? true : false;
                            }
                            shopCateringConfigRepo.FindOneAndUpdateAsync(m => m.MallID == mall && m.ShopID == config.ShopID, shopCateringConfig, true);
                        }
                    }
                    System.Console.WriteLine("商场：" + mall + "，总共处理： " + count);
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine("商场：" + mall + "，出现异常： " + ex.Message);
                }
            }

            System.Console.WriteLine("\r\n处理完成");
        }

        public Task P3()
        {
            return Task.Run(() =>
            {
                System.Console.WriteLine(Thread.CurrentThread.ManagedThreadId);
                Task.Delay(4000);
            });
        }

        public void P4()
        {
            //    List<OrderItem> defaultOrderRules = new List<OrderItem>() {
            //    new OrderItem {  Key=1, Name ="默认排序", IsDefault=true },
            //    new OrderItem {  Key=7, Name ="排号优先" },
            //    new OrderItem {  Key=8, Name ="订座优先" },
            //    new OrderItem {  Key=10, Name ="点菜优先" },
            //    new OrderItem {  Key=2, Name ="点赞最多"},
            //    new OrderItem {  Key=3, Name ="优惠优先" },
            //    new OrderItem {  Key=4, Name ="团购优先" },
            //    new OrderItem {  Key=9, Name ="活动优先" },
            //    new OrderItem {  Key=5, Name ="名称A~Z" },
            //    new OrderItem {  Key=6, Name ="名称Z~A" }
            //};

            var config = mallQueueConfigRepo.GetListAsync(null).Result;
            foreach (var item in config)
            {
                var mallid = item.MallID;
                if (item.OrderRules != null)
                {
                    item.OrderRules.Insert(item.OrderRules.IndexOf(item.OrderRules.FirstOrDefault(m => m.Key == 8)) + 1, new OrderItem { Key = 10, Name = "点菜优先", IsDefault = false, IsSelected = false });
                    mallQueueConfigRepo.FindOneAndUpdateAsync(m => m.MallID == mallid, item);
                }
            }
        }
    }
}
