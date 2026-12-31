using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 省市区方法 
    /// </summary>
    public class RegionController : BaseController
    {
        #region 仓储
        private SPRegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPRegionRepo>();
            }
        }
        private RegionSynchronizationRepo regionSyncRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionSynchronizationRepo>();
            }
        }
        #endregion

        [CheckPermission(PermissionList.RegionList)]
        public async Task<ActionResult> RegionList()
        {
            var provinceList =await regionRepo.GetProvincialCity(depTh: 1);

            ViewBag.ProvinceList = provinceList;
            return View();
        }

        /// <summary>
        /// 区域列表视图
        /// </summary>
        /// <returns></returns
        [CheckPermission(PermissionList.RegionList)]
        public async Task<ActionResult> RegionListView(int? province = null, int? city = null,int status=1, string keyword = "", int? depth = null, string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem =await regionRepo.GetList(province: province, city: city, keyword: keyword,status:status, depth: depth, pageIndex: pageIndex, pageSize: pageSize);

            long count = tupleItem.Item2;
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.pager = pager;
            ViewBag.List = tupleItem.Item1;

            return this.View();
        }

        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RegionEdit)]
        public async Task<JsonResult> UpdateMallStatus(long regionid, int status)
        {
            var mall = await regionRepo.GetAsync(x => x.ID == regionid);
            if (mall == null)
            {
                return JsonResult(new { success = false, err = "参数错误，不存在此省市区数据" });
            }

            await regionRepo.Modify_Region_Status(id: regionid, status: status);

            return JsonResult(new { success = true, err = "" });
        }

        /// <summary>
        /// 修改是否已开发城市
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RegionList)]
        public async Task<ActionResult> ChangeHasDeveloped(long id, bool hasDeveloped)
        {
            var flag = false;

            try
            {
                var region =await regionRepo.GetAsync(id);

                if (region.Depth != 2)
                {
                    return Json(new { success = flag, err = "区域级别不是市级，请检查数据" });
                }

                if (region != null)
                {
                    //region.HasDeveloped = hasDeveloped;
                    //RegionBLL.Update(region);
                    await regionRepo.Modify_Region_Develop(id: id, hasDeeloped: hasDeveloped);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            if (!flag)
            {
                return Json(new { success = flag, err = "修改失败,请检查数据" });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改城市等级
        /// </summary>
        /// <param name="id"></param>
        /// <param name="hasDeveloped"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RegionList)]
        public async Task<ActionResult> ChangeCityLevel(long id, int cityLevel)
        {
            var flag = false;

            try
            {
                var region = await regionRepo.GetAsync(id);

                if (region.Depth != 2)
                {
                    return Json(new { success = flag, err = "区域级别不是市级，请检查数据" });
                }

                if (region != null)
                {
                    await regionRepo.Modify_Region_CityLevel(id, cityLevel);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            if (!flag)
            {
                return Json(new { success = flag, err = "修改失败,请检查数据" });
            }

            return Json(new { success = flag });
        }


        #region 编辑or新增区域数据

        /// <summary>
        /// 新增Or编辑省市区数据
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public async Task<ActionResult> RegionEdit(long? regionId)
        {
            ViewBag.Title = "新增区域数据";
            ViewBag.IsAdd = 0;
            
            ViewBag.RegionProvinceID = 0;
            ViewBag.RegionCityID = 0;

            if (regionId.HasValue && regionId.Value>0)
            {
                ViewBag.Title = "编辑区域数据";
                ViewBag.IsAdd = 1;
                var regionEntity = await regionRepo.GetAsync(id: regionId.Value);
                //前端展示时，如果选择了省，父类是不展示的 所以不需要查询
                // 如果选择了市, 则需查询所有的省，且需选中所属的省
                // 如果选择了区，则需要查询所有的省且选择所属的省，所属省下的市并选中所属市
                if(regionEntity.Depth==2)
                {
                    ViewBag.RegionProvinceID = regionEntity.ParentID;
                    //选择了市 获得省得名字
                    var regionParentEn = await regionRepo.GetByID(id: regionEntity.ParentID);
                    if (regionParentEn != null)
                    {
                        ViewBag.RegionProvinceName = regionParentEn.Name;
                    }
                }
                else if(regionEntity.Depth==3)
                {
                    //选择了区
                    var result=await Mc.Mall.Client.APIClient.GetInstance.GetRegionListBySubsetID(new Service.ContractModel.RegionRequest() { ID = regionId.Value });
                    if (result.Code == 1)
                    {
                        var regionList = result.Data;
                        var findCityEn = regionList.Find(x => x.ID == regionEntity.ParentID);
                        if (findCityEn != null)
                        {
                            ViewBag.RegionCityName = findCityEn.Name;
                            ViewBag.RegionCityID = findCityEn.ID;
                            var findProvinceEn = regionList.Find(x => x.ID == findCityEn.ParentID);
                            if (findProvinceEn != null)
                            {
                                ViewBag.RegionProvinceID = findProvinceEn.ID;
                                ViewBag.RegionProvinceName = findProvinceEn.Name;
                            }
                        }
                    }
                }

                ViewBag.RegionEntity = regionEntity;
            }

            return View();
        }

        #endregion

        #region 保存数据
        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="isAdd">是否新增【0：是；1：否；】</param>
        /// <param name="beforRegionID">用于修改时使用,判断是否被修改了</param>
        /// <returns></returns>
        public async Task<JsonResult> RegionSave(Region entity,int isAdd=0,long beforRegionID = 0)
        {
            if(entity.ID<1 || string.IsNullOrEmpty(entity.Name))
            {
                return Json(new {code=0,mess="区域ID与区域名称不能为空" });
            }
            switch (entity.Depth)
            {
                case 1:
                    break;
                case 2:
                case 3:
                    if (entity.ParentID < 1)
                    {
                        return Json(new { code = 0, mess = "请选择所属父类" });
                    }
                    break;
            }

            //首先查询 编号是否存在
            var regionEn = await regionRepo.GetByID(id: entity.ID);

            if (isAdd==0)
            {
                #region 新增
                if (regionEn!=null)
                {
                    return Json(new { code = 0, mess = "区域ID已存在" });
                }

                if(entity.ID<100000 || entity.ID>999999)
                {
                    return Json(new { code = 0, mess = $"区域ID【{entity.ID}】不正确,只能六位数" });
                }
                entity.Status = 1;
                entity.CreateTime = DateTime.Now;
                entity.Verson = 2;

                await regionRepo.InsertAsync(entity: entity);

                #endregion
            }
            else
            {
                #region 修改
                if(entity.ID!= beforRegionID)
                {
                    return Json(new { code = 0, mess = $"区域ID【{beforRegionID}】不能被修改" });
                }
                if (regionEn == null)
                {
                    return Json(new { code = 0, mess = "区域ID不存在" });
                }

                await regionRepo.Modify_Region(entity: entity);

                #endregion
            }
            return Json(new { code = 1 });
        }
        #endregion


        #region 同步数据
        /// <summary>
        /// 获取数据源
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> GetTengXunUrl()
        {
            var syncRegionEn = await regionSyncRepo.GetEntity();
            if (syncRegionEn == null)
                syncRegionEn = new RegionSynchronization();

            return Json(new { data= syncRegionEn });
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<JsonResult> RegionSyncSave(RegionSynchronization entity)
        {
            var syncRegionEn = await regionSyncRepo.GetEntity();
            if(syncRegionEn!=null && syncRegionEn.ID > 0)
            {
                #region 修改
                syncRegionEn.RegionUrl = entity.RegionUrl;
                syncRegionEn.Updator = Identity.CMSUser.Name;
                syncRegionEn.UpdatorID = Identity.CMSUser.ID;
                await regionSyncRepo.Modify_RegionSync(entity: syncRegionEn);
                #endregion
            }
            else
            {
                #region 新增
                entity.CreateTime = DateTime.Now;
                entity.Creator= Identity.CMSUser.Name;
                entity.CreatorID= Identity.CMSUser.ID;
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                entity.UpdateTime = DateTime.Now;

                await regionSyncRepo.InsertAsync(entity: entity);

                #endregion
            }

            return Json(new { });
        }

        /// <summary>
        /// 同步腾讯数据
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> SynchronizationData()
        {
            var syncRegionEn = await regionSyncRepo.GetEntity();
            if(syncRegionEn==null || syncRegionEn.ID<1 || string.IsNullOrEmpty(syncRegionEn.RegionUrl))
            {
                return Json(new { code=0,mess="地址数据不存在" });
            }

            try
            {
                #region 获取地址的json数据
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(syncRegionEn.RegionUrl);
                webRequest.Method = "GET";
                var webResponse = (WebResponse)webRequest.GetResponse();
                var streamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8);
                var str = streamReader.ReadToEnd();

                var list = JsonConvert.DeserializeObject<Models.TengXunRegionModel>(str);

                //查询转换数据
                var totalRegionList = new List<Models.WebRegion>();
                if (list.result.Count > 0)
                {
                    foreach (var item in list.result)
                    {
                        totalRegionList.AddRange(item);
                    }
                }
                #endregion

                //获取现有数据库中的数据【删除、冻结、正常的都查询出来】
                var mongoRegionData = await regionRepo.GetListAsync();

                //判断数据是否初始更新过
                if (mongoRegionData.Find(x => x.Status == 1) == null)
                {
                    await regionRepo.Modify_All_Status_Verson();
                    mongoRegionData = await regionRepo.GetListAsync();
                }

                int verson = mongoRegionData.Find(x => x.Status == 1).Verson;
                // 每次更新版本号增加1
                verson = verson + 1;
                #region 查询数据中存在而腾讯数据源没有的 

                var tengXunNoHaveList = new List<Region>();

                //判断数据库中有腾讯没有时，只管正常的数据
                var mongoRegionData1 = mongoRegionData.FindAll(x => x.Status == 1);

                foreach (var item in mongoRegionData1)
                {
                    var findEn = totalRegionList.Find(x => x.id == item.ID);
                    if (findEn == null)
                    {
                        #region 没找到 说腾讯数据源中没有
                        //去除几个特定的数据后 把库中有而腾讯没有的数据设置为删除状态 北京市、上海市、天京市等已100结尾的二级市数据
                        if (!item.ID.ToString().EndsWith("100"))
                        {
                            tengXunNoHaveList.Add(item);
                        }
                        #endregion
                    }
                }

                #region 把腾讯没有数据中的数据置为删除状态
                if (tengXunNoHaveList.Count>0)
                {
                    //说明有数据更新 把数据置为删除状态
                    var idList = tengXunNoHaveList.Select(o => o.ID).ToList();

                    await regionRepo.Modify_Status_ByIDList(idList: idList, verson: verson);
                }
                #endregion

                #endregion

                #region 查询数据库中没有而数据源有的数据 新增

                #region 查询数据库中没有而数据源有的数据 
                var webRegionList = new List<Models.WebRegion>();
                // 查询url数据中存在而数据库中不存在的数据
                foreach (var item in totalRegionList)
                {
                    var findEn = mongoRegionData1.Find(x => x.ID == item.id);
                    if (findEn == null)
                    {
                        webRegionList.Add(item);
                    }
                }
                #endregion

                #region 分组数据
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
                    regionEntity.Verson = verson;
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
                #endregion

                #region 插入数据
                //需插入的数据
                if (depth1RegionList != null && depth1RegionList.Count > 0)
                {
                    #region 数据在数据库中存在但是是非正常状态  暂时忽略
                    //var idList=depth1RegionList.Select(o => o.ID).ToList();
                    //// 若新增的数据是数据库中非正常的状态数据，则更新状态
                    //var mongoHasDataList= mongoRegionData.FindAll(x => idList.Contains(x.ID));
                    //if (mongoHasDataList != null && mongoHasDataList.Count > 0)
                    //{
                    //    //数据源中取数据
                    //    var urlList= totalRegionList.FindAll(x => idList.Contains(x.id));
                    //    if(urlList!=null && urlList.Count > 0)
                    //    {
                    //        foreach(var item in urlList)
                    //        {
                    //            await regionRepo.Modify_RegionVersion_ByID(id: item.id, name: item.fullname, status: 1, verson: verson);
                    //        }
                    //    }                        
                    //    foreach (var item in mongoHasDataList)
                    //    {
                    //        depth1RegionList.Remove(item);
                    //    }
                    //    if(depth1RegionList!=null && depth1RegionList.Count > 0)
                    //    {
                    //        await regionRepo.InsertBatchAsync(entitys: depth1RegionList);
                    //    }
                    //}
                    //else
                    //{
                    //    await regionRepo.InsertBatchAsync(entitys: depth1RegionList);
                    //}
                    #endregion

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

                #endregion

            }
            catch (Exception ex)
            {

            }
            return Json(new { });
        }

        #endregion


    }
}