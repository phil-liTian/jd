using Mc.Mall.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.Mall.Enum;
using System.Xml.Linq;
using MongoDB.Repository;

namespace Mc.Mall.MP.Business
{
    public static class ShopBusiness
    {
        private static SharedRepository.MallFloorPlanRepoAsync mallFloorPlanRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SharedRepository.MallFloorPlanRepoAsync>();
            }
        }

        private static SharedRepository.MallFloorPlanBakRepoAsync mallFloorPlanBakRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SharedRepository.MallFloorPlanBakRepoAsync>();
            }
        }

        private static MallCategoryRepo mallCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }

        /// <summary>
        /// 更新商户地图信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floorID"></param>
        /// <param name="mapAreaID"></param>
        /// <param name="svg"></param>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateMallFloorPlan(long mallID, int floorID, string mapAreaID, string svg, long userId, string name)
        {
            var mallfloorplan = await mallFloorPlanRepo.GetAsync(t => t.MallID == mallID && t.FloorID == floorID);
            //备份数据
            if (mallfloorplan != null)
            {
                var mfpl = new GeneralEntity.MallFloorPlanBak()
                {
                    MFP_Id = mallfloorplan.ID,
                    MallID = mallfloorplan.MallID,
                    FloorID = mallfloorplan.FloorID,
                    ShopList = mallfloorplan.ShopList,
                    MapAreaList = mallfloorplan.MapAreaList,
                    ParkingList = mallfloorplan.ParkingList,
                    SVG = mallfloorplan.SVG,
                    UpdateTime = mallfloorplan.UpdateTime,
                    Updator = mallfloorplan.Updator,
                    UpdatorID = mallfloorplan.UpdatorID
                };

                await mallFloorPlanBakRepo.InsertAsync(mfpl);
            }

            //更新数据
            await mallFloorPlanRepo.UpdateOneAsync(t => t.MallID == mallID && t.FloorID == floorID, SharedRepository.MallFloorPlanRepo.Update.AddToSet("SVG", svg).AddToSet("UpdateTime", DateTime.Now).AddToSet("UpdatorID", userId).AddToSet("Updator", name));
            return true;
        }

        /// <summary>
        /// 更新定位信息 
        /// </summary>
        /// <param name="shop">通过basicInfo.ID获取的shop信息</param>
        /// <param name="delLoc">是否删除</param>
        /// <param name="mapAreaID">图层编号</param>
        /// <param name="basicInfo">返回的basicInfo</param>
        public static async Task SetLoctionInfo(string strType, List<ShopFloor> listShopFloors, string username, long userid, Shop shop = null, Shop basicInfo = null)
        {
            switch (strType)
            {
                case "Single":
                    foreach (ShopFloor shopFloor in listShopFloors)
                    {
                        //更新定位信息
                        if (shop.Status == Status.Normal && !shopFloor.DelLoc && !string.IsNullOrWhiteSpace(shopFloor.MapAreaID))
                        {
                            string color = "#FFFFFF";
                            var mallcategory = await mallCategoryRepo.GetAsync(t => t.MallID == shop.MallID && t.Code == shop.CommercialTypeID);
                            if (mallcategory != null)
                            {
                                color = mallcategory.Color;
                            }

                            var floorPlan = await mallFloorPlanRepo.GetAsync(t => t.MallID == shop.MallID && t.FloorID == shopFloor.FloorID);
                            var content = floorPlan.SVG;

                            XNamespace xmlns = "http://www.w3.org/2000/svg";
                            XElement svg = XElement.Parse(content, LoadOptions.PreserveWhitespace);

                            var g = svg.Elements().Where(x => (x.Attribute("id") != null && x.Attribute("id").Value == shopFloor.MapAreaID)).First();
                            g.Elements().First().SetAttributeValue("fill", color);

                            var svgContent = "<!--?xml version=\"1.0\" encoding=\"utf-8\"?-->\n\n" + svg.ToString();

                            await UpdateShop(shop.MallID, shopFloor.FloorID, svgContent, new GeneralEntity.FloorShop() { ID = shop.ID, Name = shop.Name, MapAreaID = shopFloor.MapAreaID }, userid, username, false);
                        }
                    }
                    break;
                default:
                    var TempFloorID = 0;
                    var floorPlans = new GeneralEntity.MallFloorPlan();
                    string colors = string.Empty;
                    XElement svgs = null;
                    foreach (ShopFloor sf in listShopFloors)
                    {
                        //更新定位信息
                        if (shop.Status == Status.Normal && !sf.DelLoc && !string.IsNullOrWhiteSpace(sf.MapAreaID))
                        {
                            if (TempFloorID == sf.FloorID)
                            {
                                var g = svgs.Elements().Where(x => (x.Attribute("id") != null && x.Attribute("id").Value == sf.MapAreaID)).First();
                                g.Elements().First().SetAttributeValue("fill", colors);

                                var svgContent = "<!--?xml version=\"1.0\" encoding=\"utf-8\"?-->\n\n" + svgs.ToString();

                                await UpdateShop(shop.MallID, sf.FloorID, svgContent, new GeneralEntity.FloorShop() { ID = shop.ID, Name = shop.Name, MapAreaID = sf.MapAreaID }, userid, username, false);
                            }
                            else
                            {
                                string color = "#FFFFFF";
                                var mallcategory = await mallCategoryRepo.GetAsync(t => t.MallID == shop.MallID && t.Code == shop.CommercialTypeID);
                                if (mallcategory != null)
                                {
                                    color = mallcategory.Color;
                                }

                                floorPlans = await mallFloorPlanRepo.GetAsync(t => t.MallID == shop.MallID && t.FloorID == sf.FloorID);
                                var content = floorPlans.SVG;

                                XNamespace xmlns = "http://www.w3.org/2000/svg";
                                svgs = XElement.Parse(content, LoadOptions.PreserveWhitespace);

                                var g = svgs.Elements().Where(x => (x.Attribute("id") != null && x.Attribute("id").Value == sf.MapAreaID)).First();
                                g.Elements().First().SetAttributeValue("fill", colors);

                                var svgContent = "<!--?xml version=\"1.0\" encoding=\"utf-8\"?-->\n\n" + svgs.ToString();

                                await UpdateShop(shop.MallID, sf.FloorID, svgContent, new GeneralEntity.FloorShop() { ID = shop.ID, Name = shop.Name, MapAreaID = sf.MapAreaID }, userid, username, false);
                            }
                        }

                        //更新楼层编号信息
                        TempFloorID = sf.FloorID;
                    }
                    break;
            }
        }

        /// <summary>
        /// 更新入驻商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floorID"></param>
        /// <param name="svg"></param>
        /// <param name="floorShop"></param>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        /// <param name="removeOldLoc"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateShop(long mallID, int floorID, string svg, GeneralEntity.FloorShop floorShop, long userId, string name, bool removeOldLoc = true)
        {
            var mallfloorplan = await mallFloorPlanRepo.GetAsync(t => t.MallID == mallID && t.FloorID == floorID);
            //备份数据
            if (mallfloorplan != null)
            {
                var mfpl = new GeneralEntity.MallFloorPlanBak()
                {
                    MFP_Id = mallfloorplan.ID,
                    MallID = mallfloorplan.MallID,
                    FloorID = mallfloorplan.FloorID,
                    ShopList = mallfloorplan.ShopList,
                    MapAreaList = mallfloorplan.MapAreaList,
                    ParkingList = mallfloorplan.ParkingList,
                    SVG = mallfloorplan.SVG,
                    UpdateTime = mallfloorplan.UpdateTime,
                    Updator = mallfloorplan.Updator,
                    UpdatorID = mallfloorplan.UpdatorID
                };

                await mallFloorPlanBakRepo.InsertAsync(mfpl);
            }

            //var query = Query.EQ("MallID", mallID);
            //var update = Update.Pull("ShopList", Query.Or(Query.EQ("ID", floorShop.ID), Query.EQ("MapAreaID", floorShop.MapAreaID)));
            //if (!removeOldLoc)
            //    update = Update.Pull("ShopList", Query.EQ("MapAreaID", floorShop.MapAreaID));
            //mfpDal.Update(query, update, UpdateFlags.Multi);


            await mallFloorPlanRepo.UpdateManyAsync(t => t.MallID == mallID
            , SharedRepository.MallFloorPlanRepo.Update.PullFilter(field: x => x.ShopList, filter: x => x.ID == floorShop.ID || x.MapAreaID == floorShop.MapAreaID));


            //query = Query.And(query, Query.EQ("FloorID", floorID));
            //var update1 = Update.AddToSetWrapped<FloorShop>("ShopList", floorShop)
            //    .Set("SVG", svg)
            //    .Set("UpdateTime", DateTime.Now)
            //    .Set("UpdatorID", userId)
            //    .Set("Updator", name);

            //mfpDal.Update(query, update1);
            await mallFloorPlanRepo.UpdateOneAsync(t => t.FloorID == floorID, SharedRepository.MallFloorPlanRepo.Update.Set("SVG", svg).Set("UpdateTime", DateTime.Now).Set("UpdatorID", userId).Set("Updator", name));
            return true;
        }

        public static Tuple<List<ShopFloor>,string> GetShopFloorList(string ShopFloorString, Mc.Mall.Entity.Mall mall,int? blockID) {
            List<ShopFloor> shopfloorList = new List<ShopFloor>();
            var error = "";
            if (!string.IsNullOrEmpty(ShopFloorString.Trim())) {
                List<string> aList = ShopFloorString.Trim().Split(';', '；').Distinct().ToList();
                if (aList!=null) {
                    //定义一个shopfloor对象
                    ShopFloor shopFloor = null;
                    foreach (string strFloorDoorNo in aList)
                    {
                        string[] itemfloordoorno = strFloorDoorNo.Split(',', '，');
                        string strFloorName = itemfloordoorno != null && itemfloordoorno.Count() > 0 ? itemfloordoorno[0] : "";
                        string strDoorNo = itemfloordoorno != null && itemfloordoorno.Count() > 1 ? itemfloordoorno[1] : "";

                        shopFloor = new ShopFloor();
                        Block block = null;
                        if (blockID.HasValue && blockID.Value>0) {
                            block = mall.BlockList.Find(c => c.ID == blockID);
                        }
                        if (block != null)
                        {
                            // 如果存在街区信息时需要进行特殊处理，因为需要把floor信息放到shopfloorlist对象中
                            if (block.FloorList != null && block.FloorList.Exists(c => c.Name == strFloorName))
                            {
                                shopFloor.FloorID = block.FloorList.Find(c => c.Name == strFloorName).ID;
                                shopFloor.FloorName = block.FloorList.Find(c => c.Name == strFloorName).Name;
                                shopFloor.DoorNo = strDoorNo;
                            }
                            else
                            {
                                error = "楼层"+ strFloorName+ "无法与街区关联,请先去商场页面关联楼层";
                            }
                        }
                        else
                        {
                            if (mall.FloorList != null && mall.FloorList.Exists(c => c.Name == strFloorName))
                            {
                                shopFloor.FloorID = mall.FloorList.Find(c => c.Name == strFloorName).ID;
                                shopFloor.FloorName = mall.FloorList.Find(c => c.Name == strFloorName).Name;
                                shopFloor.DoorNo = strDoorNo;
                            }
                            else
                            {
                                error = "楼层" + strFloorName + "无法在数据库中找到对应的楼层,请先去商场页面添加楼层";
                            }
                        }
                        shopfloorList.Add(shopFloor);
                    }
                }
            }
            return new Tuple<List<ShopFloor>, string>(shopfloorList, error);
        }
    }
}
