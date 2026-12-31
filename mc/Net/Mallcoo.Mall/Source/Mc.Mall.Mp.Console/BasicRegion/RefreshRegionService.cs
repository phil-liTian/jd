using Mc.Mall.Entity;
using Mc.Mall.Mp.Console.PQR;
using Mc.Mall.MP.Repository;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console
{
    /// <summary>
    /// 同步省市区信息
    /// </summary>
    public class RefreshRegionService
    {
        #region 仓储
        private static SPRegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPRegionRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        #endregion

        #region 读取Url返回数据

        public async static Task GetUrlData()
        {
            var url = "https://apis.map.qq.com/ws/district/v1/list?key=BJ6BZ-JIH64-6MBUK-D4X56-73EK2-5TFCS";
            var str = string.Empty;
            try
            {
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
                webRequest.Method = "GET";
                var webResponse = (WebResponse)webRequest.GetResponse();
                var streamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8);
                str = streamReader.ReadToEnd();

                var list = JsonConvert.DeserializeObject<WebLoadResult>(str);

                //查询转换数据
                var totalRegionList = new List<WebRegion>();
                if (list.result.Count > 0)
                {
                    foreach (var item in list.result)
                    {
                        totalRegionList.AddRange(item);
                    }
                }

                var mongoRegionData = await regionRepo.GetListAsync();

                //把所有的数据先都置为有效状态且版本变为第一版本 再次操作数据时需把此更新语句屏蔽
                await regionRepo.Modify_All_Status_Verson();

                #region 处理通过url拉过来的数据
                //var firstRegionList = new List<Region>();
                //var secondRegionList = new List<Region>();
                //var thirdRegionList = new List<Region>();
                //#region 第一层
                //var model = new Region();
                //foreach(var item in list.result[0])
                //{
                //    model = new Region();
                //    model.CreateTime = DateTime.Now;
                //    model.Depth = 1;
                //    //model.HasDeveloped = false;
                //    model.ID = item.id;
                //    //model.IsHot = false;
                //    //在total里面找下一级，若存在使用fullname，不存在使用name
                //    var findId = item.id + 100;
                //    var findEn = totalRegionList.Find(x => x.id == findId);
                //    if(findEn!=null)
                //    {
                //        model.Name = item.fullname;
                //    }
                //    else
                //    {
                //        model.Name = item.name;
                //    }
                //    model.ParentID = 0;
                //    //model.ZipCode = "";
                //    firstRegionList.Add(model);
                //}
                //#endregion

                //#region 循环第一层找第二层

                //foreach (var item in firstRegionList)
                //{
                //    model = new Region();
                //    model.CreateTime = DateTime.Now;
                //    var findId = item.ID + 100;
                //    var findEn = totalRegionList.Find(x => x.id == findId);
                //    if(findEn==null)
                //    {
                //        #region 找不到则以自己命名一个下一级
                //        var searchEn = totalRegionList.Find(x => x.id == item.ID);
                //        model.Name = searchEn.fullname;
                //        model.ParentID = item.ID;
                //        secondRegionList.Add(model);
                //        #endregion
                //    }
                //    else
                //    {
                //        #region 找到了说明有下一级 找到所有以ID开始两位开头的所有 然后除以100 余数为
                //        var strFindId = item.ID.ToString().Substring(0,2);

                //        #endregion
                //    }
                //}

                //#endregion

                #endregion


                #region 库有腾讯没有
                var mongoRegionList = new List<Region>();

                var keyList = new List<Region>();

                var end100List = new List<Region>();

                //查询数据库中有而url数据中没有的【以数据库中为准】
                foreach (var item in mongoRegionData)
                {
                    var findEn = totalRegionList.Find(x => x.id == item.ID && (x.fullname == item.Name || x.name == item.Name));
                    if (findEn == null)
                    {
                        mongoRegionList.Add(item);
                    }
                    var findEntity = totalRegionList.Find(x => x.id == item.ID);
                    if (findEntity == null)
                    {
                        if (!item.ID.ToString().EndsWith("100"))
                        {
                            keyList.Add(item);
                        }
                        else
                        {
                            end100List.Add(item);
                        }
                    }
                }

                #region 去除几个特定的数据后 把库中有而腾讯没有的数据设置为删除状态 北京市、上海市、天京市等
                if (keyList != null && keyList.Count > 0)
                {
                    var idList = keyList.Select(o => o.ID).ToList();

                    await regionRepo.Modify_Status_ByIDList(idList: idList, verson: 2);
                }
                #endregion

                #endregion

                #region  腾讯有库没有
                var webRegionList = new List<WebRegion>();
                // 查询url数据中存在而数据库中不存在的数据
                foreach (var item in totalRegionList)
                {
                    var findEn = mongoRegionData.Find(x => x.ID == item.id);
                    if (findEn == null)
                    {
                        webRegionList.Add(item);
                    }
                }

                //需要插入到数据库中 如何分组呢
                //共同点：id长度都是固定的6位
                //第一类：id以0000结尾 父类ParentID 等于0  为一级菜单 
                //第二类：id以00结尾 父类ParentID 等于 此id的前两位加上四个0  为二级菜单 
                //其他类：父类ParentID 等于此id前4位加上两个0 为三级菜单

                var depth1RegionList = new List<Region>();
                var depth2RegionList = new List<Region>();
                var depth3RegionList = new List<Region>();
                var regionEntity = new Region();
                bool isAdd = true;
                var regionParentId = string.Empty;
                foreach (var item in webRegionList)
                {
                    isAdd = true;
                    regionEntity = new Region();
                    regionEntity.CreateTime = DateTime.Now;
                    regionEntity.Status = 1;
                    regionEntity.Verson = 2;//此次版本号
                    if (isAdd && item.id.ToString().EndsWith("0000"))
                    {
                        regionEntity.Depth = 1;
                        regionEntity.ID = item.id;
                        regionEntity.Name = item.fullname;
                        regionEntity.ParentID = 0;
                        depth1RegionList.Add(regionEntity);
                        isAdd = false;
                    }
                    else if (isAdd && item.id.ToString().EndsWith("00"))
                    {
                        regionEntity.Depth = 2;
                        regionEntity.ID = item.id;
                        regionEntity.Name = item.fullname;
                        regionParentId = item.id.ToString().Substring(0, 2) + "0000";
                        regionEntity.ParentID = Convert.ToInt64(regionParentId);
                        depth2RegionList.Add(regionEntity);
                        isAdd = false;
                    }
                    else
                    {
                        regionEntity.Depth = 3;
                        regionEntity.ID = item.id;
                        regionEntity.Name = item.fullname;
                        regionParentId = item.id.ToString().Substring(0, 4) + "00";
                        regionEntity.ParentID = Convert.ToInt64(regionParentId);
                        depth3RegionList.Add(regionEntity);

                        isAdd = false;
                    }
                }

                //需插入的数据
                if (depth1RegionList != null && depth1RegionList.Count > 0)
                {
                    await regionRepo.InsertBatchAsync(entitys: depth1RegionList);
                }
                if (depth2RegionList != null && depth2RegionList.Count > 0)
                {
                    await regionRepo.InsertBatchAsync(entitys: depth2RegionList);
                }
                if (depth3RegionList != null && depth3RegionList.Count > 0)
                {
                    await regionRepo.InsertBatchAsync(entitys: depth3RegionList);
                }
                #endregion


                ;
                ;
                ;
                ; ;
                ;
                ;
                ;
                ; ;


            }
            catch (Exception ex)
            {
                ;
            }
        }

        #endregion


        public async static Task RefreshProvince() {
            System.Console.WriteLine("更新省市区数据程序启动...");

            var mallList = await mallRepo.GetListAsync(t=>t.ProvinceID<1 && !string.IsNullOrEmpty(t.District));
            System.Console.WriteLine($"共{mallList.Count}条数据");
            var regionList = await regionRepo.GetListAsync(t=>t.Status == 1);

            foreach (var item in mallList)
            {
                var district = regionList.Find(t => t.Name.Contains(item.District) && t.Depth == 3);
                if (district != null)
                {
                    var districtID = district.ID;
                    var cityID = district.ParentID;
                    var city = regionList.Find(t => t.ID == cityID);
                    if (city != null && city.ID > 0)
                    {
                        var province = regionList.Find(t => t.ID == city.ParentID);
                        if (province != null)
                        {
                            var filter = MallRepo.Update.Set(t => t.ProvinceID ,province.ID)
                                                        .Set(t => t.Province , province.Name)
                                                        .Set(t => t.CityID, city.ID)
                                                        .Set(t => t.City, city.Name)
                                                        .Set(t => t.DistrictID, district.ID)
                                                        .Set(t => t.District, district.Name);
                            await mallRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, filter);

                            System.Console.WriteLine($"商场{item.ID}更新省市区信息成功");
                        }
                        else {
                            System.Console.WriteLine($"未找到MallID:{item.ID}的市{city.Name}的省信息");
                            continue;
                        }


                    }
                    else {
                        System.Console.WriteLine($"未找到MallID:{item.ID}的区{item.District}的城市信息");
                        continue;
                    }

                }
                else{
                    System.Console.WriteLine($"未找到MallID:{item.ID}的区{item.District}信息");
                    continue;
                }

            }
            System.Console.WriteLine("更新省市区数据程序结束...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("————————————————————————————————————————————");

            await MallService.UpdateMainTenance();
        }



    }

    public class WebLoadResult
{
    public int status { get; set; }
    public string message { get; set; }
    public string data_version { get; set; }
    public List<List<WebRegion>> result { get; set; }
}

public class WebRegion
{
    public long id { get; set; }
    public string name { get; set; }
    public string fullname { get; set; }
    public List<string> pinyin { get; set; }
    public WebLocation location { get; set; }
}

public class WebLocation
{
    public string lat { get; set; }

    public string lng { get; set; }
}

}
