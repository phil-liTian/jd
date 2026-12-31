using Gma.QrCodeNet.Encoding;
using ICSharpCode.SharpZipLib.Zip;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.MP.WebSite.AiTag;
using Mc.Mall.ViewModel;
using Mc.Web.Util;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MongoDB.Bson;
using Mc.Mall.MP.WebSite.Filters;
using System.Xml;
using System.Web.Helpers;
using Mc.Mall.MP.WebSite.Models;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class ServiceController : BaseController
    {
        #region 仓储
        private SPRegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPRegionRepo>();
            }
        }

        private ProductModuleRepo productModuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProductModuleRepo>();
            }
        }

        //CMSUserRepo cmsUserRepo = MongoDB.Repository.RepositoryContainer.Resolve<CMSUserRepo>();
        private SharedRepository.MallFloorPlanRepo mallFloorPlanRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SharedRepository.MallFloorPlanRepo>();
            }
        }
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private MallCategoryRepo mallCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }

        private SharedRepository.ShopRepo shopRepoBLL
        {
            get
            {
                return RepositoryContainer.Resolve<SharedRepository.ShopRepo>();
            }
        }

        private IconRepo iconRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IconRepo>();
            }
        }

        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private ShopConfigRepo shopConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopConfigRepo>();
            }
        }

        private PromotionCategoryRepo cgRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionCategoryRepo>();
            }
        }

        private MallApplyRepo mallApplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallApplyRepo>();
            }
        }

        private MallCategoryRepo cateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }

        private AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 跨域
        /// </summary>
        /// <param name="filterContext"></param>
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 解决跨域问题

            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            XmlNodeList NodeList = CommonBLL.GetCrossDomainHosts();

            for (int i = 0; i < NodeList.Count; i++)
            {
                if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(NodeList[i].InnerText))
                {
                    string originUrl = string.Format("{0}://{1}", request.UrlReferrer.Scheme, request.UrlReferrer.Host);
                    response.Headers.Add("Access-Control-Allow-Origin", originUrl);
                    response.Headers.Add("Access-Control-Allow-Credentials", "true");
                    break;
                }
            }

            #endregion
            base.OnActionExecuting(filterContext);
        }

        #region QR生成二维码图片

        /// <summary>
        /// 生成二维码图片
        /// </summary>
        /// <param name="qr"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="l"></param>
        /// <returns></returns>
        public FileContentResult QrCode(string qr, int w, int h, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            MemoryStream strem = QRCode.CreateQrStream(qr, new System.Drawing.Point(w, h), l);

            return File(strem.ToArray(), "image/png");
        }
        #endregion

        /// <summary>
        /// 根据上一级获取指定的区域列表
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetRegionListByParentId(int? parentId)
        {
            List<Region> list = new List<Region>();
            if (parentId.HasValue && parentId > 0)
            {
                list = await regionRepo.GetListAsync(x => x.ParentID == parentId.Value && x.Status == 1);
                //list = slist.ToList();
            }
            return Json(new { total = list.Count(), List = list });
        }

        #region 获取小程序二维码
        /// <summary>
        /// 获取小程序Base64码
        /// </summary>
        /// <param name="appId">appID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="pageId">页面ID</param>
        /// <returns></returns>
        public JsonResult GetQrCodeBase64(string appId, long mallId, long pageId)
        {
            string base64Data = string.Empty;
            try
            {
                var path = string.Format(WebConfig.Site_AppletsUrl, mallId, pageId);
                var codeResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPathWxaCode(new Mallcoo.LiteApp.Service.ContractModel.DTO.GetWxMiniAppWxaCodePathRequest
                {
                    MiniAppId = appId,
                    CodeWidth = 300,
                    Path = path,
                    MallId = mallId
                });
                if (codeResult == null || codeResult.Code != Mallcoo.LiteApp.Code.ApiReponseCode.Success || codeResult.Data == null)
                {
                    return Json(new { success = false });
                }
                base64Data = codeResult.Data.ImageBASE64Data;
                return Json(new { success = true, base64String = "data:image//png;base64," + base64Data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false });
            }
        }
        #endregion


        public async Task<ActionResult> InitProductModule(long mallID)
        {
            //已使用
            //ProductModule pm10 = new ProductModule();
            //pm10.ModuleCode = "Map";
            //pm10.ModuleName = "地图模块";
            //await productModuleRepo.InsertAsync(pm10);
            //ProductModule pm101 = new ProductModule();
            //pm101.ModuleCode = "BaseMap";
            //pm101.ParentID = pm10.ID;
            //pm101.ModuleName = "地图";
            //pm101.VersionName = "基础版";
            //await productModuleRepo.InsertAsync(pm101);

            //ProductModule pm20 = new ProductModule();
            //pm20.ModuleCode = "Restaurant";
            //pm20.ModuleName = "餐饮模块";
            //await productModuleRepo.InsertAsync(pm20);
            //ProductModule pm201 = new ProductModule();
            //pm201.ModuleCode = "BaseRestaurant";
            //pm201.ParentID = pm20.ID;
            //pm201.ModuleName = "餐饮";
            //pm201.VersionName = "基础版";
            //await productModuleRepo.InsertAsync(pm201);

            //ProductModule pm30 = new ProductModule();
            //pm30.ModuleCode = "Location";
            //pm30.ModuleName = "定位模块";
            //await productModuleRepo.InsertAsync(pm30);
            //ProductModule pm301 = new ProductModule();
            //pm301.ModuleCode = "BlueteethLocation";
            //pm301.ParentID = pm30.ID;
            //pm301.ModuleName = "定位";
            //pm301.VersionName = "蓝牙版";
            //await productModuleRepo.InsertAsync(pm301);
            //ProductModule pm302 = new ProductModule();
            //pm302.ModuleCode = "WifiLocation";
            //pm302.ParentID = pm30.ID;
            //pm302.ModuleName = "定位";
            //pm302.VersionName = "Wifi版";
            //await productModuleRepo.InsertAsync(pm302);

            //ProductModule pm40 = new ProductModule();
            //pm40.ModuleCode = "Navigate";
            //pm40.ModuleName = "导航模块";
            //await productModuleRepo.InsertAsync(pm40);
            //ProductModule pm401 = new ProductModule();
            //pm401.ModuleCode = "BaseNavigate";
            //pm401.ParentID = pm40.ID;
            //pm401.ModuleName = "导航";
            //pm401.VersionName = "基础版";
            //await productModuleRepo.InsertAsync(pm401);

            //ProductModule pm102 = new ProductModule();
            //pm102.ModuleCode = "ChuangHu3D";
            //pm102.ParentID = 29;
            //pm102.ModuleName = "地图";
            //pm102.VersionName = "创互3D版";
            //await productModuleRepo.InsertAsync(pm102);

            ProductModule pm103 = new ProductModule();
            pm103.ModuleCode = "FengNiao3D";
            pm103.ParentID = 29;
            pm103.ModuleName = "地图";
            pm103.VersionName = "蜂鸟3D版";
            await productModuleRepo.InsertAsync(pm103);

            return null;
        }

        public JsonResult BoolCMSUserExist(string name)
        {
            bool b = false;
            //TO DO 调用账号接口
            // await cmsUserRepo.BoolCMSUserExist(name);
            return Json(new { success = true, exist = b, err = "" });
        }

        #region 获取汉字拼音
        /// <summary>
        /// 获取汉字拼音
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public string GetPinYin(string name)
        {
            bool isContainsChineseLetter = Mc.Web.Util.Common.IsContainsChineseLetter(name);
            string py = Mc.Web.Util.Common.ConvertChineseToPinyin(name, false, isContainsChineseLetter);
            return py.ToLower();
        }
        #endregion

        #region 获取商场的商店
        [Obsolete("不要再使用", true)]
        public JsonResult GetShopList(long mallId)
        {
            try
            {
                //var result = await shopRepo.GetShopListAsync(mallId);
                var result = shopRepoBLL.GetList(mallId, Status.Normal);

                var commercialTypeList = result.GroupBy(d => d.CommercialTypeID).Select(t => new
                {

                    ID = t.ToList()[0].CommercialTypeID,
                    Name = t.ToList()[0].CommercialTypeName == null ? "其它" : t.ToList()[0].CommercialTypeName

                }).ToList();

                var shopList = result.Select(shop => new
                {
                    ID = shop.ID,
                    Name = shop.Name,
                    MCT = new
                    {

                        ID = shop.CommercialTypeID,
                        Name = shop.CommercialTypeName == null ? "其它" : shop.CommercialTypeName

                    }
                }).ToList();

                var shopId = result.Any() ? result.Select(t => t.ID).ToList().ConvertAll(t => t.ToString()).Aggregate((current, next) => string.Format("{0},{1}", current, next)) : string.Empty;

                return Json(new { success = true, ShopList = shopList, CommercialTypeList = commercialTypeList, ShopId = shopId });
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = e.Message });
            }
        }

        /// <summary>
        /// 获取店铺信息
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="groupBy">数据分类类型[业态：commercialType, 楼层：floor]</param>
        /// <returns></returns>
        public JsonResult GetShopListV2(long mallId, string groupBy)
        {
            try
            {
                var result = shopRepoBLL.GetList(mallId, Status.Normal);

                if (string.IsNullOrWhiteSpace(groupBy) || groupBy.Equals("commercialType", StringComparison.OrdinalIgnoreCase))
                {
                    var data = result.GroupBy(d => d.CommercialTypeID).Select(t =>
                    {
                        var temp = t.ToList();
                        return new { ID = temp[0].CommercialTypeID, Name = temp[0].CommercialTypeName, Shops = temp.Select(d => new { ShopId = d.ID, ShopName = d.Name }).ToList() };
                    }).ToList();

                    return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //var data = result.Where(t => t.ShopFloorList.Any()).
                    //    Select(t => new { FloorId = t.ShopFloorList.First().FloorID, FloorName = t.ShopFloorList.First().FloorName, ShopId = t.ID, ShopName = t.Name }).
                    //    GroupBy(t => t.FloorId).Select(t =>
                    //   {
                    //       var temp = t.ToList();
                    //       return new { ID = temp[0].FloorId, Name = temp[0].FloorName, Shops = temp.Select(d => new { ShopId = d.ShopId, ShopName = d.ShopName }).ToList() };
                    //   }).ToList();


                    var data = result.Where(t => t.ShopFloorList != null).
                        Select(t =>
                        {
                            var floor = t.ShopFloorList.FirstOrDefault();
                            return new
                            {
                                FloorId = floor != null ? floor.FloorID : -100,
                                FloorName = floor != null ? floor.FloorName : "无",
                                ShopId = t.ID,
                                ShopName = t.Name
                            };
                        }).
                        GroupBy(t => t.FloorId).Select(t =>
                        {
                            var temp = t.ToList();
                            return new { ID = temp[0].FloorId, Name = temp[0].FloorName, Shops = temp.Select(d => new { ShopId = d.ShopId, ShopName = d.ShopName }).ToList() };
                        }).OrderBy(d => d.ID).ToList();


                    return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, data = new object(), message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region 获取楼层平面图
        /// <summary>
        /// 获取楼层平面图
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="floorid"></param>
        /// <returns></returns>
        public string GetFloorPlanSVG(long mallid, int floorid)
        {
            GeneralEntity.MallFloorPlan fp = mallFloorPlanRepo.Get(x => x.MallID == mallid && x.FloorID == floorid);
            if (fp != null)
            {
                return fp.SVG;
            }
            return "";
        }
        #endregion

        #region 获取图片上传配置路径
        /// <summary>
        /// 获取图片上传配置路径
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPicUploadConfig()
        {
            //2015-04图片上传地址整合
            string UploadBasePath = Mc.Mall.MP.WebSite.Util.CommonBLL.UploadBasePath;
            string DynamicImagePath = Mc.Mall.MP.WebSite.Util.CommonBLL.DynamicImagePath;

            return Json(new { UploadBasePath = UploadBasePath, DynamicImagePath = DynamicImagePath });
        }
        #endregion


        /// <summary>
        /// 获取商家列表数据（Suggest Metronic）
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopList(long? mallId, string name)
        {
            List<object> dataList = new List<object>();
            var shopList = await shopRepo.GetShopListAsync(mallId.Value, name);
            if (shopList != null)
            {
                foreach (var shop in shopList)
                {
                    dataList.Add(new
                    {
                        ID = shop.ID,
                        Name = shop.Name,
                        //Floor = shop.FloorName,
                        Logo = shop.Logo ?? "",
                    });
                }
            }
            return Json(new { total = shopList.Count(), shops = dataList });
        }

        #region 根据商场ID获取对应的商家集合
        /// <summary>
        /// 根据商场ID获得对应的商家集合
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetShopListByMall(long mallId)
        {
            List<Shop> dataList = new List<Shop>();

            dataList = await shopRepo.GetListAsync(t => t.MallID == mallId);

            return Json(new { total = dataList != null && dataList.Count > 0 ? dataList.Count() : 0, shopList = dataList });
        }

        #endregion

        #region 批量导入商户LogoOrPhoto
        /// <summary>
        /// 导入商户Logo或者Photo
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="uploadImgType">0:ShopLogo 1:SHopPhoto</param>
        /// <returns></returns>
        #region 内存监控和清理辅助方法
        private bool CheckMemoryUsage()
        {
            try
            {
                var currentProcess = System.Diagnostics.Process.GetCurrentProcess();
                long workingSet = currentProcess.WorkingSet64;
                long maxMemory = 1200 * 1024 * 1024; // 1200MB警告阈值
                
                if (workingSet > maxMemory)
                {
                    // 强制垃圾回收
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    
                    workingSet = currentProcess.WorkingSet64;
                    if (workingSet > maxMemory)
                    {
                        return false; // 内存仍然过高
                    }
                }
                return true;
            }
            catch
            {
                return true; // 监控失败时不影响主流程
            }
        }

        private void ForceGarbageCollection()
        {
            try
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            catch
            {
                // 忽略GC异常
            }
        }

        private void CleanUpFiles(string filePath, string unFilePath)
        {
            try
            {
                // 清理文件
                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                
                // 清理解压文件夹
                if (!string.IsNullOrEmpty(unFilePath) && System.IO.Directory.Exists(unFilePath))
                {
                    DeleteDir(unFilePath);
                }
                
                // 强制垃圾回收，释放文件句柄
                ForceGarbageCollection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("清理文件时发生错误: " + ex.Message);
            }
        }
        #endregion

        [HttpPost]
        public async Task<ActionResult> UploadShopLogoOrPhoto(long mallID, long userID, int uploadImgType)
        {
            string filePath = null;
            string unFilePath = null;
            
            try
            {
                // 内存预检查
                if (!CheckMemoryUsage())
                {
                    return Json(new { IsSuccess = false, err = "系统内存不足，请稍后再试" });
                }

                var user = CheckLoginUtil.GetUserByID(userId: userID);
                var mall = await mallRepo.GetAsync(x => x.ID == mallID);
                if (mall == null && mall.Status != Status.Normal)
                {
                    return Json(new { IsSuccess = false, err = "商场已被冻结无法进行此操作" }, JsonRequestBehavior.AllowGet);
                }

                HttpPostedFileBase upLoadFile = Request.Files["Filedata"];
                if (upLoadFile != null)
                {
                    string strFileName = upLoadFile.FileName;

                    // 文件大小预检查
                    if (upLoadFile.ContentLength > 50 * 1024 * 1024) // 50MB限制
                    {
                        return Json(new { IsSuccess = false, err = "上传文件过大，请控制在50MB以内" });
                    }

                    filePath = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));

                    // 保存文件前再次检查内存
                    if (!CheckMemoryUsage())
                    {
                        return Json(new { IsSuccess = false, err = "系统内存不足，无法处理上传文件" });
                    }

                    upLoadFile.SaveAs(filePath);

                    // 保存文件后强制GC，释放上传过程中的临时内存
                    ForceGarbageCollection();

                    if (uploadImgType == 0)//ShopLogo
                    {
                        unFilePath = Path.GetDirectoryName(filePath) + string.Format("\\{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), "ShopLogos");
                    }
                    else if (uploadImgType == 1)//ShopPhoto
                    {
                        unFilePath = Path.GetDirectoryName(filePath) + string.Format("\\{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), "ShopPhoto");
                    }

                    //解压zip文件前检查内存
                    if (!CheckMemoryUsage())
                    {
                        CleanUpFiles(filePath, unFilePath);
                        return Json(new { IsSuccess = false, err = "系统内存不足，无法解压文件" });
                    }

                    //解压zip文件
                    bool unzipResult;
                    try
                    {
                        unzipResult = UnZipFile(filePath, unFilePath);
                    }
                    catch (Exception ex)
                    {
                        CleanUpFiles(filePath, unFilePath);
                        return Json(new { IsSuccess = false, err = "解压文件失败：" + ex.Message });
                    }
                    
                    if (!unzipResult)
                    {
                        CleanUpFiles(filePath, unFilePath);
                        return Json(new { IsSuccess = false, err = "没有找到这个压缩文件：" + filePath });
                    }

                    // 处理图片列表前检查内存
                    if (!CheckMemoryUsage())
                    {
                        CleanUpFiles(filePath, unFilePath);
                        return Json(new { IsSuccess = false, err = "系统内存不足，无法处理图片" });
                    }

                    Dictionary<int, List<string>> dty;
                    try
                    {
                        dty = await GetPicList(unFilePath, uploadImgType, mallID);
                    }
                    catch (OutOfMemoryException)
                    {
                        CleanUpFiles(filePath, unFilePath);
                        return Json(new { IsSuccess = false, err = "处理图片时内存不足，请减少压缩包中的图片数量或分批上传" });
                    }
                    catch (Exception ex)
                    {
                        CleanUpFiles(filePath, unFilePath);
                        return Json(new { IsSuccess = false, err = "处理图片时发生错误：" + ex.Message });
                    }

                    //解压后的文件夹不存在
                    if (dty.ContainsKey(-1))
                    {
                        CleanUpFiles(filePath, unFilePath);
                        return Json(new { IsSuccess = false, err = "没有找到这个解压文件：" + unFilePath });
                    }

                    //图片大小不合适
                    if (dty.ContainsKey(-3))
                    {
                        CleanUpFiles(filePath, unFilePath);

                        if (uploadImgType == 0)
                        {
                            return Json(new { IsSuccess = false, err = String.Join(",", dty.GetValue(-3).ToArray()) + "这些Logo图片尺寸不符合200像素*200像素" });
                        }
                        else if (uploadImgType == 1)
                        {
                            return Json(new { IsSuccess = false, err = String.Join(",", dty.GetValue(-3).ToArray()) + "这些Photo图片尺寸不符合750像素*564像素" });
                        }
                    }

                    //图片无法完全匹配商场
                    if (dty.ContainsKey(-2))
                    {
                        CleanUpFiles(filePath, unFilePath);
                        return Json(new { IsSuccess = false, err = String.Join(",", dty.GetValue(-2).ToArray()) + "这些图片无法匹配商场编号" });
                    }

                    List<string> imgList = dty.GetValue(1);
                    if (imgList.Count > 0 && imgList != null)
                    {
                        // 分批上传图片，避免同时处理过多图片
                        const int UPLOAD_BATCH_SIZE = 20; // 每批上传20张
                        int successCount = 0;
                        
                        for (int i = 0; i < imgList.Count; i += UPLOAD_BATCH_SIZE)
                        {
                            int batchEnd = Math.Min(i + UPLOAD_BATCH_SIZE, imgList.Count);
                            var currentBatch = imgList.Skip(i).Take(batchEnd - i).ToList();
                            
                            // 每批上传前检查内存
                            if (!CheckMemoryUsage())
                            {
                                // 内存不足时，先清理已处理的文件，然后返回错误
                                foreach (var processedItem in imgList.Take(i))
                                {
                                    if (System.IO.File.Exists(processedItem))
                                    {
                                        System.IO.File.Delete(processedItem);
                                    }
                                }
                                CleanUpFiles(filePath, unFilePath);
                                return Json(new { IsSuccess = false, err = "系统内存不足，上传过程中止，已上传" + successCount + "张图片" });
                            }
                            
                            foreach (var item in currentBatch)
                            {
                                try
                                {
                                    // 上传图片到图片服务器
                                    var uploadUrl = WebConfig.Site_Upload;
                                    var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "sp_mall", item);
                                    
                                    // 无论上传成功与否，都删除本地文件
                                    if (System.IO.File.Exists(item))
                                    {
                                        System.IO.File.Delete(item);
                                    }
                                    
                                    if (uploadResult.Item1 == "")
                                    {
                                        var imgUrl = "sp_mall/" + uploadResult.Item3;
                                        long shopId = long.Parse(System.IO.Path.GetFileNameWithoutExtension(item));
                                        var shop = await shopRepo.GetAsync(t => t.ID == shopId && t.MallID == mallID);

                                        if (shop != null)
                                        {
                                            var oldomcc = shop.ToBsonDocument();
                                            if (uploadImgType == 0)
                                            {
                                                shop.Logo = imgUrl;
                                            }
                                            else if (uploadImgType == 1)
                                            {
                                                shop.Photo = imgUrl;
                                            }
                                            shop.UpdateTime = DateTime.Now;
                                            try
                                            {
                                                shop.Updator = Identity.CMSUser.Name;
                                                shop.UpdatorID = Identity.CMSUser.ID;
                                            }
                                            catch
                                            {
                                                // 忽略身份获取错误
                                            }
                                            await shopRepo.UpdateAsync(t => t.ID == shop.ID, shop, oldomcc);
                                            successCount++;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // 单张图片处理失败时记录错误但不中断整个流程
                                    Console.WriteLine("处理图片 {0} 时发生错误: {1}", item, ex.Message);
                                    if (System.IO.File.Exists(item))
                                    {
                                        System.IO.File.Delete(item);
                                    }
                                }
                            }
                            
                            // 每批处理后强制GC
                            if (i % 60 == 0) // 每60张图片强制GC一次
                            {
                                ForceGarbageCollection();
                            }
                        }

                        // 最终清理
                        CleanUpFiles(filePath, unFilePath);
                        
                        // 返回成功信息
                        return Json(new { IsSuccess = true, err = "", successCount = successCount, totalCount = imgList.Count });
                    }
                    else
                    {
                        // 没有需要处理的图片，直接清理
                        CleanUpFiles(filePath, unFilePath);
                    }
                }
                else
                {
                    // 没有上传文件
                    return Json(new { IsSuccess = false, err = "没有检测到上传的文件" });
                }

                return Json(new { IsSuccess = true, err = "" });
            }
            catch (OutOfMemoryException)
            {
                // 内存不足的特殊处理
                CleanUpFiles(filePath, unFilePath);
                return Json(new { IsSuccess = false, err = "系统内存不足，建议分批上传或减少压缩包中的图片数量" });
            }
            catch (Exception ex)
            {
                // 一般异常处理
                CleanUpFiles(filePath, unFilePath);
                return Json(new { IsSuccess = false, err = "处理上传文件时发生错误：" + ex.Message });
            }
        }

        #endregion

        #region 解压zip

        private static bool UnZipFile(string zipFilePath, string zipedFolder)
        {
            if (!System.IO.File.Exists(zipFilePath))
            {
                Console.WriteLine("没有找到这个文件'{0}'", zipFilePath);
                return false;
            }

            // 获取文件大小，动态调整缓冲区
            FileInfo zipFileInfo = new FileInfo(zipFilePath);
            long fileSize = zipFileInfo.Length;
            
            // 动态缓冲区大小：根据文件大小调整，最大64KB，最小4KB
            int bufferSize = Math.Min(65536, Math.Max(4096, (int)Math.Min(fileSize / 100, 65536)));
            
            // 内存保护：监控可用内存
            var currentProcess = System.Diagnostics.Process.GetCurrentProcess();
            long availableMemory = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64;
            long maxMemory = 500 * 1024 * 1024; // 500MB内存保护阈值
            
            if (availableMemory > maxMemory)
            {
                Console.WriteLine("内存使用过高，当前：{0}MB，建议清理后再解压", availableMemory / (1024 * 1024));
                // 触发垃圾回收
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }

            using (ZipInputStream s = new ZipInputStream(System.IO.File.OpenRead(zipFilePath)))
            {
                ZipEntry theEntry;
                while ((theEntry = s.GetNextEntry()) != null)
                {
                    Console.WriteLine(theEntry.Name);

                    string directoryName = Path.GetDirectoryName(theEntry.Name);
                    string fileName = Path.GetFileName(theEntry.Name);

                    // create directory
                    if (!System.IO.Directory.Exists(zipedFolder))
                    {
                        Directory.CreateDirectory(zipedFolder);
                    }

                    if (fileName != String.Empty)
                    {
                        string outputPath = Path.Combine(zipedFolder, fileName);
                        
                        // 确保输出路径在安全范围内
                        string fullOutputPath = Path.GetFullPath(outputPath);
                        string fullZipFolder = Path.GetFullPath(zipedFolder);
                        if (!fullOutputPath.StartsWith(fullZipFolder, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new IOException("检测到路径遍历攻击，跳过文件：" + fileName);
                        }

                        using (FileStream streamWriter = System.IO.File.Create(outputPath))
                        {
                            byte[] data = new byte[bufferSize];
                            int size;
                            while ((size = s.Read(data, 0, data.Length)) > 0)
                            {
                                streamWriter.Write(data, 0, size);
                                
                                // 定期释放内存，防止大文件解压时内存累积
                                if (streamWriter.Position % (10 * 1024 * 1024) == 0) // 每10MB检查一次
                                {
                                    streamWriter.Flush();
                                    if (GC.GetTotalMemory(false) > 200 * 1024 * 1024) // 超过200MB时强制GC
                                    {
                                        GC.Collect();
                                        GC.WaitForPendingFinalizers();
                                        GC.Collect();
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }
        #endregion

        #region 获取文件夹下的图片
        public async Task<Dictionary<int, List<string>>> GetPicList(string filePath, int uploadImgType, long mallid)
        {
            Dictionary<int, List<string>> dtyResult = new Dictionary<int, List<string>>();
            List<string> imgList = new List<string>();

            //判断解压后的文件夹是否存在
            if (!Directory.Exists(filePath))
            {
                //找不到解压后的文件夹
                dtyResult.Add(-1, imgList);
                return dtyResult;
            }

            imgList = Directory.GetFiles(filePath).Where(x => x.ToLower().EndsWith(".jpg") || x.ToLower().EndsWith(".png") || x.ToLower().EndsWith("jpeg")).ToList();

            //验证上传的图片是否跟商场完全匹配
            int noExistSum = 0;
            //验证上传的图片是否是160*160 或者750*564
            int imgSizeValidate = 0;
            List<string> noExistPic = new List<string>();
            List<string> imgSizeList = new List<string>();
            
            // 内存保护：限制同时处理的图片数量
            const int BATCH_SIZE = 10; // 每批处理10张图片
            const int MAX_MEMORY_USAGE = 100 * 1024 * 1024; // 100MB内存限制
            
            if (imgList.Count > 0 && imgList != null)
            {
                // 分批处理图片，避免同时加载过多图片到内存
                for (int batchStart = 0; batchStart < imgList.Count; batchStart += BATCH_SIZE)
                {
                    int batchEnd = Math.Min(batchStart + BATCH_SIZE, imgList.Count);
                    var currentBatch = imgList.Skip(batchStart).Take(batchEnd - batchStart).ToList();
                    
                    // 检查当前内存使用情况
                    long currentMemory = GC.GetTotalMemory(false);
                    if (currentMemory > MAX_MEMORY_USAGE)
                    {
                        // 强制垃圾回收，释放内存
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        GC.Collect();
                        
                        // 等待一段时间让系统回收内存
                        await Task.Delay(100);
                    }
                    
                    // 处理当前批次
                    foreach (var item in currentBatch)
                    {
                        System.Drawing.Image img = null;
                        try
                        {
                            // 使用文件流方式加载图片，减少内存占用
                            using (var stream = new FileStream(item, FileMode.Open, FileAccess.Read))
                            {
                                img = System.Drawing.Image.FromStream(stream);
                                
                                //图片尺寸验证
                                if (uploadImgType == 0)
                                {
                                    if (img.Width != 200 || img.Height != 200)
                                    {
                                        imgSizeList.Add(System.IO.Path.GetFileName(item));
                                        imgSizeValidate++;
                                    }
                                }
                                else if (uploadImgType == 1)
                                {
                                    if (img.Width != 750 || img.Height != 564)
                                    {
                                        imgSizeList.Add(System.IO.Path.GetFileName(item));
                                        imgSizeValidate++;
                                    }
                                }
                                else if (uploadImgType == 2)//业态icon
                                {
                                    if (img.Width != 60 || img.Height != 60)
                                    {
                                        imgSizeList.Add(System.IO.Path.GetFileName(item));
                                        imgSizeValidate++;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            // 记录图片处理异常，但不中断整个处理流程
                            Console.WriteLine("处理图片 {0} 时发生错误: {1}", item, ex.Message);
                            continue;
                        }
                        finally
                        {
                            // 确保图片资源被释放
                            if (img != null)
                            {
                                img.Dispose();
                                img = null;
                            }
                        }

                        try
                        {
                            long shopId = long.Parse(System.IO.Path.GetFileNameWithoutExtension(item));
                            if (uploadImgType == 2)//业态icon
                            {
                                var mallcategory = await cateRepo.GetAsync(t => t.ID == shopId && t.MallID == mallid && t.Status != Status.Deleted);

                                if (mallcategory == null)
                                {
                                    noExistPic.Add(System.IO.Path.GetFileName(item));
                                    noExistSum++;
                                }
                            }
                            else
                            {
                                var shop = await shopRepo.GetAsync(t => t.ID == shopId && t.MallID == mallid && t.Status != Status.Deleted);

                                if (shop == null)
                                {
                                    noExistPic.Add(System.IO.Path.GetFileName(item));
                                    noExistSum++;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            // 处理文件名解析错误或数据库查询错误
                            Console.WriteLine("验证图片 {0} 时发生错误: {1}", item, ex.Message);
                            noExistPic.Add(System.IO.Path.GetFileName(item));
                            noExistSum++;
                        }
                    }
                    
                    // 每批处理完后，建议垃圾回收
                    if (batchEnd % 50 == 0) // 每50张图片强制GC一次
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        GC.Collect();
                    }
                }
            }

            //上传图片的大小不是160*160
            if (imgSizeValidate > 0)
            {
                dtyResult.Add(-3, imgSizeList);
            }

            //图片无法完全匹配商场编号
            if (noExistSum > 0)
            {
                dtyResult.Add(-2, noExistPic);
                return dtyResult;
            }

            dtyResult.Add(1, imgList);
            return dtyResult;
        }
        #endregion

        #region 清空文件夹
        public void DeleteDir(string path)
        {
            //判断文件夹是否存在
            if (System.IO.Directory.Exists(path))
            {
                //获取文件夹数组
                string[] dirs = System.IO.Directory.GetDirectories(path);
                //获取文件数组
                string[] files = System.IO.Directory.GetFiles(path);
                //遍历所有文件
                foreach (var item in files)
                {
                    //删除文件
                    System.IO.File.Delete(item);
                }

                //遍历所有文件夹
                foreach (var item in dirs)
                {
                    System.IO.Directory.Delete(item, true);
                }
            }
        }

        #endregion


        /// <summary>
        /// 上传excel并导入数据(商家信息 按列名取)
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> UploadExcelShop(long mallID, long userID)
        {
            //var user = CMSUserBLL.GetUser(userID);

            var user = CheckLoginUtil.GetUserByID(userId: userID);
            var mall = await mallRepo.GetAsync(mallID);
            if (mall == null && mall.Status != Mc.Mall.Enum.Status.Normal)
            {
                return Json(new { IsSuccess = false, err = "商场已被冻结无法进行此操作" }, JsonRequestBehavior.AllowGet);
            }
            HttpPostedFileBase upLoadFile = Request.Files["Filedata"];
            string strFileName = upLoadFile.FileName;
            string file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            upLoadFile.SaveAs(file);


            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "商户", true);

            StringBuilder sb = null;
            StringBuilder sbError = new StringBuilder();
            Shop shop = null;
            string strShopType = string.Empty;
            string strOpStatus = string.Empty;
            int PerCost = 0;
            double Area = 0;
            int PraiseSum = 0;
            int Rank = 0;
            List<Shop> shopList = new List<Shop>();
            int nI = 2;
            var mallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == mallID && x.ParentID == 0 && x.Status == Status.Normal);
            var submallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == mallID && x.ParentID != 0 && x.Status == Status.Normal);
            //定义shopfloorlist集合
            List<ShopFloor> shopfloorList;
            if (dt != null)
            {
                //try
                //{
                //    shopList = Mc.Web.Util.ModelConvertHelper<Shop>.ConvertToModel(dt);
                //}
                //catch (Exception ex)
                //{

                //    throw;
                //}
                foreach (DataRow row in dt.Rows)
                {
                    if (nI == 2)
                    {
                        nI++;
                        continue;
                    }
                    sb = new StringBuilder();
                    shop = new Shop();
                    shopfloorList = new List<ShopFloor>();
                    shop.MallID = mall.ID;
                    shop.AiTagStatus = AiTagStatus.None;
                    shop.BusinessHours = row["BusinessHours"] == null ? "" : row["BusinessHours"].ToString();
                    if (string.IsNullOrEmpty(row["ShopType"].ToString()) && string.IsNullOrEmpty(row["Name"].ToString()))
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(row["ShopType"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的商户类型没填</br>", nI);
                    }





                    strShopType = row["ShopType"].ToString();
                    if (!DataDict.ShopTypeDict.ContainsValue(strShopType))
                    {
                        sb.AppendFormat("第{0}行的商户类型填的内容不能识别，请按下拉框的内容填写或者直接选择下拉框的内容</br>", nI);
                    }
                    else
                    {
                        shop.ShopType = DataDict.ShopTypeDict.First(p => p.Value == strShopType).Key;
                    }
                    if (string.IsNullOrEmpty(row["Name"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的商户名称没填</br>", nI);
                    }
                    else
                    {
                        var shopname = row["Name"].ToString().Trim();
                        if (shopname.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的商户名称长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            shop.Name = shopname;
                        }
                    }

                    if (string.IsNullOrEmpty(row["SecondaryName"].ToString()))
                    {
                        //sb.AppendFormat("第{0}行的商户补充名称没填</br>", nI);
                    }
                    else
                    {
                        var secondaryname = row["SecondaryName"].ToString();
                        if (secondaryname.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的商户别名长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            shop.SecondaryName = secondaryname;
                        }
                    }

                    try
                    {
                        if (Mc.Web.Util.Common.IsContainsChineseLetter(shop.Name))
                        {
                            shop.PinYin = Mc.Web.Util.Common.ConvertChineseToPinyin(shop.Name, false, true).ToLower().Trim();
                        }
                        else
                        {
                            shop.PinYin = Mc.Web.Util.Common.ConvertChineseToPinyin(shop.Name, false, false).ToLower().Trim();
                        }
                    }
                    catch (Exception)
                    {
                        shop.PinYin = "";
                    }

                    Block block = null;
                    //有街区
                    string blockName = row["BlockName"].ToString();

                    if (string.IsNullOrEmpty(blockName))
                    {
                        //sb.AppendFormat("第{0}行的所在街区没填</br>", nI);
                    }
                    else
                    {
                        if (mall.BlockList != null && mall.BlockList.Exists(c => c.Name == blockName))
                        {
                            block = mall.BlockList.Find(c => c.Name == blockName);
                            shop.BlockID = block.ID;
                            shop.BlockName = block.Name;
                        }
                        else
                        {
                            sb.AppendFormat("第{0}行的所在街区不存在</br>", nI);
                        }
                    }
                    string floordoorno = row["FloorDoorNo"].ToString();
                    if (string.IsNullOrEmpty(floordoorno))
                    {
                        sb.AppendFormat("第{0}行的所在楼层没填</br>", nI);
                    }
                    else
                    {
                        // 针对上传的FloorName信息进行去重复操作，可以默认帮助用户把重复的进行过滤
                        string[] floordoornos = floordoorno.Split(';', '；');
                        ArrayList aList = RemoveRepeat(floordoornos);
                        if (aList != null)
                        {
                            //定义一个shopfloor对象
                            ShopFloor shopFloor = null;
                            foreach (string strFloorDoorNo in aList)
                            {
                                string[] itemfloordoorno = strFloorDoorNo.Split(',', '，');
                                string strFloorName = itemfloordoorno != null && itemfloordoorno.Count() > 0 ? itemfloordoorno[0] : "";
                                string strDoorNo = itemfloordoorno != null && itemfloordoorno.Count() > 1 ? itemfloordoorno[1] : "";
                                if (string.IsNullOrEmpty(strFloorName))
                                {
                                    sb.AppendFormat("第{0}行的所在楼层没填</br>", nI);
                                    continue;
                                }

                                shopFloor = new ShopFloor();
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
                                        sb.AppendFormat("第{0}行的填的楼层无法与街区关联,请先去商场页面<a href='" + Url.Action("BlockFloorConfig", "Mall", new { mallid = mall.ID, groupID = 8 }) + "' target='blank'>关联楼层</a></br>", nI);
                                        //sb.AppendFormat("第{0}行的填的所在楼层无法再数据库中找到对应的楼层,请先去商场页面添加楼层</br>", nI);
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
                                        sb.AppendFormat("第{0}行的填的所在楼层无法在数据库中找到对应的楼层,请先去商场页面<a href='" + Url.Action("BlockFloorConfig", "Mall", new { mallid = mall.ID, groupID = 8 }) + "' target='blank'>添加楼层</a></br>", nI);
                                        //sb.AppendFormat("第{0}行的填的所在楼层无法再数据库中找到对应的楼层,请先去商场页面添加楼层</br>", nI);
                                    }
                                }
                                //if (shopList.Exists(c => c.BlockID == shop.BlockID && c.ShopFloorList.Exists(d => d.FloorID == shopFloor.FloorID) && c.Name == shop.Name))
                                if (shopList.Exists(c => c.Name == shop.Name))

                                {
                                    sb.AppendFormat("第{0}行的所在街区和楼层下已经存在商户 {1}</br>", nI, shop.Name);
                                }
                                //将新的shopFloor对象添加的list<shopfloor>集合中
                                //if (!shopfloorList.Exists(sf => sf.FloorID == shopFloor.FloorID))
                                //{
                                shopfloorList.Add(shopFloor);
                                //}
                            }
                        }
                    }

                    //TODO 关于商铺号信息的保存以后进行优化时操作，目前不做任何变更，还是保存在之前的shop.DoorNo字段中，具体的维护到新的楼层对应商铺信息中维护到shopfloorlist
                    //维护好对应的楼层和商铺多对多的对应关系后讲shopfloorlist集合付给shop对象集合
                    shop.ShopFloorList = shopfloorList;

                    shop.DoorNo = shopfloorList != null && shopfloorList.Count > 0 ? shopfloorList[0].DoorNo : "";

                    string commercialTypeName = row["CommercialTypeName"].ToString();

                    if (string.IsNullOrEmpty(commercialTypeName))
                    {
                        sb.AppendFormat("第{0}行的商家一级业态没填</br>", nI);
                    }
                    if (string.IsNullOrEmpty(row["SubCommercialTypeName"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的商家二级业态没填</br>", nI);
                    }
                    CommercialTypeFormat(ref commercialTypeName);
                    shop.CommercialTypeName = commercialTypeName;
                    shop.SubCommercialTypeName = row["SubCommercialTypeName"].ToString();

                    #region 读取业态数据（数据库）
                    if (mallcategorylist != null && mallcategorylist.Count != 0)
                    {
                        var commercialType = mallcategorylist.FirstOrDefault(p => p.Name == shop.CommercialTypeName);
                        if (commercialType == null)
                        {
                            sb.AppendFormat("第{0}行的填的商家一级业态无法在数据库中找到对应的业态</br>", nI);
                        }
                        else
                        {
                            shop.CommercialTypeID = commercialType.Code;
                            //shop.CommercialTagID = DataDict.GetCommercialTagID(shop.CommercialTypeID);
                            if (submallcategorylist != null || submallcategorylist.Count == 0)
                            {
                                var subCommercialType = submallcategorylist.FirstOrDefault(p => p.Name == shop.SubCommercialTypeName && p.ParentID == commercialType.Code);
                                if (subCommercialType == null)
                                {
                                    sb.AppendFormat("第{0}行的填的商家二级业态无法在数据库中找到对应的业态</br>", nI);
                                }
                                else
                                {
                                    shop.SubCommercialTypeID = subCommercialType.Code;
                                }
                            }
                            else
                            {
                                sb.AppendFormat("请先添加二级业态</br>", nI);
                            }

                        }
                    }
                    else
                    {
                        sb.AppendFormat("请先添加一级业态</br>", nI);
                    }

                    #endregion


                    if (!string.IsNullOrEmpty(row["PerCost"].ToString()))
                    {
                        if (!int.TryParse(row["PerCost"].ToString(), out PerCost))
                        {
                            sb.AppendFormat("第{0}行的填的人均消费不是数字格式,请修改后重试</br>", nI);
                        }
                        else
                        {
                            shop.PerCost = PerCost;
                        }
                    }
                    if (string.IsNullOrEmpty(row["OpStatus"].ToString()))
                    {
                        sb.AppendFormat("第{0}行的营业状态没填或没选</br>", nI);
                    }
                    strOpStatus = row["OpStatus"].ToString();
                    if (!DataDict.OperatingStatusDict.ContainsValue(strOpStatus))
                    {
                        sb.AppendFormat("第{0}行的营业状态填的内容不能识别，请按下拉框的内容填写或者直接选择下拉框的内容</br>", nI);
                    }
                    else
                    {
                        shop.OpStatus = DataDict.OperatingStatusDict.First(p => p.Value == strOpStatus).Key;
                    }
                    //shop.Telphone = row["Telphone"].ToString();
                    if (!string.IsNullOrEmpty(row["BusinessHours"].ToString()))
                    {
                        var businessHours = row["BusinessHours"].ToString();
                        if (businessHours.Length > 100)
                        {
                            sb.AppendFormat("第{0}行的营业时间字符串不能超过100</br>", nI);
                        }
                        else
                        {
                            shop.BusinessHours = businessHours;
                        }
                    }
                    var desc = row["Desc"].ToString();
                    //if (!string.IsNullOrEmpty(desc) && desc.Length > 1000)
                    //{
                    //    sb.AppendFormat("第{0}行的商户简介长度不能超过1000个字符</br>", nI);
                    //    shop.Desc = "";
                    //}
                    //else
                    //{
                    //    shop.Desc = desc;
                    //}
                    shop.Desc = desc;
                    if (!string.IsNullOrEmpty(row["TelphoneList"].ToString()))
                    {
                        List<TelPhone> TelphoneList = new List<TelPhone>();
                        var telphonelist = row["TelphoneList"].ToString();
                        string[] telarr = telphonelist.Split('/');
                        for (int m = 0; m < telarr.Length; m++)
                        {
                            TelPhone telmodel = new TelPhone();
                            var temp = telarr[m];
                            if (!temp.Contains("：") && !temp.Contains(":"))
                            {
                                telmodel.Phone = temp;
                            }
                            else
                            {
                                if (temp.Contains("："))
                                {
                                    string[] temparr = temp.Split('：');
                                    telmodel.PhoneRemark = temparr[0];
                                    telmodel.Phone = temparr[1];
                                }
                                else if (temp.Contains(":"))
                                {
                                    string[] temparr = temp.Split(':');
                                    telmodel.PhoneRemark = temparr[0];
                                    telmodel.Phone = temparr[1];
                                }
                            }
                            TelphoneList.Add(telmodel);
                        }
                        shop.TelphoneList = TelphoneList;
                    }

                    if (!string.IsNullOrEmpty(row["PromotionInfo"].ToString()))
                    {
                        var promotioninfo = row["PromotionInfo"].ToString();
                        if (promotioninfo.Length > 200)
                        {
                            sb.AppendFormat("第{0}行的商户卡优惠长度不能超过200个字符</br>", nI);
                        }
                        else
                        {
                            shop.PromotionInfo = promotioninfo;
                        }
                    }

                    if (!string.IsNullOrEmpty(row["ShopCode"].ToString()))
                    {
                        var shopcode = row["ShopCode"].ToString();
                        if (shopcode.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的自定义编号长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            shop.ShopCode = shopcode;
                        }
                    }
                    if (!string.IsNullOrEmpty(row["Address"].ToString()))
                    {
                        var address = row["Address"].ToString();
                        if (address.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的地址长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            shop.Address = address;
                        }
                    }
                    if (!string.IsNullOrEmpty(row["SearchNum"].ToString()))
                    {
                        var searchnum = row["SearchNum"].ToString();
                        if (searchnum.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的快速查询号长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            shop.SearchNum = searchnum;
                        }
                    }

                    if (!string.IsNullOrEmpty(row["Area"].ToString()))
                    {
                        if (!double.TryParse(row["Area"].ToString(), out Area))
                        {
                            sb.AppendFormat("第{0}行的填的营业面积不是数字格式,请修改后重试</br>", nI);
                        }
                        else
                        {
                            shop.Area = Area;
                        }
                    }

                    if (!string.IsNullOrEmpty(row["TagList"].ToString()))
                    {
                        var taglist = row["TagList"].ToString();
                        List<string> TagList = taglist.Split('/').ToList();
                        shop.TagList = TagList;
                    }

                    if (!string.IsNullOrEmpty(row["Corner"].ToString()))
                    {
                        var corner = row["Corner"].ToString();
                        if (corner.Length > 3)
                        {
                            sb.AppendFormat("第{0}行的角标长度不能超过3个字符</br>", nI);
                        }
                        else
                        {
                            shop.Corner = corner;
                        }
                    }
                    if (!string.IsNullOrEmpty(row["ConerColor"].ToString()))
                    {
                        var conercolor = row["ConerColor"].ToString();
                        if (conercolor.Length != 7)
                        {
                            sb.AppendFormat("第{0}行的角标颜色格式不正确</br>", nI);
                        }
                        else
                        {
                            shop.ConerColor = conercolor;
                        }
                    }
                    if (!string.IsNullOrEmpty(row["PraiseSum"].ToString()))
                    {
                        if (!int.TryParse(row["PraiseSum"].ToString(), out PraiseSum))
                        {
                            sb.AppendFormat("第{0}行的填的点赞数不是数字格式,请修改后重试</br>", nI);
                        }
                        else
                        {
                            shop.PraiseSum = PraiseSum;
                        }
                    }
                    if (!string.IsNullOrEmpty(row["Rank"].ToString()))
                    {
                        if (!int.TryParse(row["Rank"].ToString(), out Rank))
                        {
                            sb.AppendFormat("第{0}行的填的排序权重不是数字格式,请修改后重试</br>", nI);
                        }
                        else
                        {
                            shop.Rank = Rank;
                        }
                    }
                    if (!string.IsNullOrEmpty(row["MainID"].ToString()))
                    {
                        var strMainID = row["MainID"].ToString().Trim();
                        shop.MainID = strMainID;
                    }
                    if (!string.IsNullOrEmpty(row["AiChannelType"].ToString()))
                    {
                        var strAiChannelType = row["AiChannelType"].ToString().Trim();
                        int aiChannelType;
                        if (int.TryParse(strAiChannelType, out aiChannelType))
                        {
                            if (shop.AiAssistantConfig == null) shop.AiAssistantConfig = new AiAssistantConfig();
                            shop.AiAssistantConfig.ChannelType = aiChannelType;
                        }
                    }
                    if (!string.IsNullOrEmpty(row["AiAppID"].ToString()))
                    {
                        var strAiAppID = row["AiAppID"].ToString().Trim();
                        if (shop.AiAssistantConfig == null) shop.AiAssistantConfig = new AiAssistantConfig();
                        shop.AiAssistantConfig.AppID = strAiAppID;
                    }
                    if (!string.IsNullOrEmpty(row["AiUrl"].ToString()))
                    {
                        var strAiUrl = row["AiUrl"].ToString().Trim();
                        if (shop.AiAssistantConfig == null) shop.AiAssistantConfig = new AiAssistantConfig();
                        shop.AiAssistantConfig.Url = strAiUrl;
                    }
                    if (dt.Columns.Contains("AiTagList"))
                    {
                        List<string> aiTags;
                        var aiTagError = ExcelAiTagParser.Parse(row["AiTagList"].ToString(), out aiTags);
                        if (aiTagError != null)
                        {
                            sb.AppendFormat("第{0}行的{1}</br>", nI, aiTagError);
                        }
                        else if (aiTags.Count > 0)
                        {
                            shop.AiTagList = aiTags;
                            shop.AiTagStatus = AiTagStatus.NotUpdated;
                        }
                        // 空单元格保留默认无标签状态，不触发 AIGC 或 Embedding 更新。
                    }
                    if (!string.IsNullOrEmpty(row["PasswordForVerify"].ToString()))
                    {
                        var passwordforverify = row["PasswordForVerify"].ToString();
                        if (passwordforverify.Length > 12)
                        {
                            sb.AppendFormat("第{0}行的核销口令长度不能超过12个字符</br>", nI);
                        }
                        else
                        {
                            shop.Logo = passwordforverify;//用logo字段暂存一下，后面删了
                        }

                    }

                    double promotiontime;
                    if (!string.IsNullOrEmpty(row["PromotionEndTime"].ToString()))
                    {
                        if (double.TryParse(row["PromotionEndTime"].ToString(), out promotiontime))
                        {
                            var birthdayDate = DateTime.FromOADate(Convert.ToDouble(promotiontime));
                            shop.PromotionEndTime = birthdayDate;
                        }
                        else
                        {
                            DateTime promotionendtime;
                            if (DateTime.TryParse(row["PromotionEndTime"].ToString(), out promotionendtime))
                            {
                                shop.PromotionEndTime = promotionendtime;
                            }
                            else
                            {
                                sb.AppendFormat("第{0}行的填的卡优惠结束时间格式不正确,请修改后重试</br>", nI);
                            }
                        }
                    }


                    if (sb.Length == 0)
                    {
                        shopList.Add(shop);
                    }
                    sbError.Append(sb);

                    nI++;
                }
            }
            else
            {
                //清除临时文件
                if (System.IO.File.Exists(file))
                {
                    System.IO.File.Delete(file);
                }
                return Json(new { IsSuccess = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });
            }

            //清除临时文件
            if (System.IO.File.Exists(file))
            {
                System.IO.File.Delete(file);
            }
            //return Json(new { IsSuccess = true, err = sbError.ToString() });
            int savedCount = 0;
            foreach (var item in shopList)
            {
                sb = new StringBuilder();
                Shop nShop = null;
                nShop = await shopRepo.GetAsync(x => x.MallID == item.MallID && x.Name == item.Name && x.Status != Status.Deleted);
                //if (item.BlockID>0)
                //{
                //    nShop = await shopRepo.GetAsync(x => x.BlockID == item.BlockID && x.MallID == item.MallID && x.Name == item.Name && x.Status != Status.Deleted);
                //}
                //else
                //{
                //    nShop = await shopRepo.GetAsync(x => x.MallID == item.MallID && x.Name == item.Name && x.Status != Status.Deleted);
                //}
                if (nShop == null)
                {
                    //if (!string.IsNullOrEmpty(item.ShopCode))
                    //{
                    //    var sp = await shopRepo.GetAsync(x => x.MallID == item.MallID && x.Status != Enum.Status.Deleted && x.ShopCode == item.ShopCode);
                    //    if (sp != null)
                    //    {
                    //        sb.AppendFormat("商户\""+item.Name+"\"的自定义编号已存在,请修改后重试</br>");
                    //        sbError.Append(sb);
                    //        break;
                    //    }
                    //}
                    if (!string.IsNullOrEmpty(item.SearchNum))
                    {
                        var sp = await shopRepo.GetAsync(x => x.MallID == item.MallID && x.Status != Enum.Status.Deleted && x.SearchNum == item.SearchNum);
                        if (sp != null)
                        {
                            sb.AppendFormat("商户\"" + item.Name + "\"的快速查询号已存在,请修改后重试</br>");
                            sbError.Append(sb);
                            break;
                        }
                    }
                    if (!string.IsNullOrEmpty(item.Logo))//口令
                    {
                        var sp = await shopConfigRepo.GetAsync(x => x.MallID == item.MallID && x.Status != Enum.Status.Deleted && x.PasswordForVerify == item.Logo);
                        if (sp != null)
                        {
                            sb.AppendFormat("商户\"" + item.Name + "\"的核销口令已存在,请修改后重试</br>");
                            sbError.Append(sb);
                            break;
                        }
                    }

                    var PasswordForVerify = item.Logo;
                    item.Logo = null;
                    item.Status = Status.Normal;
                    item.CreateTime = DateTime.Now;
                    item.Creator = user.Name;
                    item.CreatorID = user.ID;
                    item.UpdateTime = DateTime.Now;
                    item.Updator = user.Name;
                    item.UpdatorID = user.ID;
                    await shopRepo.InsertAsync(item);
                    savedCount++;
                    if (!string.IsNullOrEmpty(PasswordForVerify))
                    {
                        ShopConfig shopConfig = new ShopConfig();
                        shopConfig.PasswordForVerify = PasswordForVerify;
                        shopConfig.ShopID = item.ID;
                        shopConfig.MallID = item.MallID;
                        shopConfig.CreateTime = DateTime.Now;
                        shopConfig.Creator = user.Name;
                        shopConfig.CreatorID = user.ID;
                        shopConfig.UpdateTime = DateTime.Now;
                        shopConfig.Updator = user.Name;
                        shopConfig.UpdatorID = user.ID;
                        await shopConfigRepo.InsertAsync(shopConfig);
                    }

                }
                else
                {
                    //if (!string.IsNullOrEmpty(item.ShopCode) && item.ShopCode!=nShop.ShopCode)
                    //{
                    //    var sp = await shopRepo.GetAsync(x => x.MallID == item.MallID && x.Status != Enum.Status.Deleted && x.ShopCode == item.ShopCode);
                    //    if (sp != null)
                    //    {
                    //        sb.AppendFormat("商户\"" + item.Name + "\"的自定义编号已存在,请修改后重试</br>");
                    //        sbError.Append(sb);
                    //        break;
                    //    }
                    //}
                    if (!string.IsNullOrEmpty(item.SearchNum) && item.SearchNum != nShop.SearchNum)
                    {
                        var sp = await shopRepo.GetAsync(x => x.MallID == item.MallID && x.Status != Enum.Status.Deleted && x.SearchNum == item.SearchNum);
                        if (sp != null)
                        {
                            sb.AppendFormat("商户\"" + item.Name + "\"的快速查询号已存在,请修改后重试</br>");
                            sbError.Append(sb);
                            break;
                        }
                    }
                    if (!string.IsNullOrEmpty(item.Logo))//口令
                    {
                        var sp = await shopConfigRepo.GetAsync(x => x.MallID == item.MallID && x.ShopID != nShop.ID && x.Status != Enum.Status.Deleted && x.PasswordForVerify == item.Logo);
                        if (sp != null)
                        {
                            sb.AppendFormat("商户\"" + item.Name + "\"的核销口令已存在,请修改后重试</br>");
                            sbError.Append(sb);
                            break;
                        }
                    }

                    var oldomcc = nShop.ToBsonDocument();

                    var PasswordForVerify = item.Logo;

                    nShop.Name = item.Name;
                    nShop.ShopType = item.ShopType;
                    nShop.PinYin = item.PinYin;
                    nShop.SecondaryName = item.SecondaryName;
                    nShop.BlockName = item.BlockName;
                    nShop.BlockID = item.BlockID;
                    nShop.DoorNo = item.DoorNo;
                    nShop.CommercialTypeName = item.CommercialTypeName;
                    nShop.CommercialTypeID = item.CommercialTypeID;
                    nShop.SubCommercialTypeName = item.SubCommercialTypeName;
                    nShop.SubCommercialTypeID = item.SubCommercialTypeID;
                    nShop.OpStatus = item.OpStatus;
                    nShop.PerCost = item.PerCost;
                    //nShop.Telphone = item.Telphone;
                    nShop.TelphoneList = item.TelphoneList;
                    nShop.Desc = string.IsNullOrEmpty(nShop.Desc) ? item.Desc : nShop.Desc;
                    //nShop.Desc = item.Desc;
                    nShop.UpdateTime = DateTime.Now;
                    nShop.Updator = user.Name;
                    nShop.UpdatorID = user.ID;

                    nShop.ShopCode = item.ShopCode;
                    nShop.SearchNum = item.SearchNum;
                    nShop.Address = item.Address;
                    nShop.Area = item.Area;
                    nShop.TagList = item.TagList;
                    nShop.Corner = item.Corner;
                    nShop.ConerColor = item.ConerColor;
                    nShop.PraiseSum = item.PraiseSum;
                    nShop.Rank = item.Rank;
                    nShop.MainID = item.MainID;
                    nShop.AiAssistantConfig = item.AiAssistantConfig;
                    // 新增导入遇到同名商户时会更新现有商户；空标签仍表示不修改。
                    if (item.AiTagList != null && item.AiTagList.Count > 0)
                    {
                        // Excel 有值即覆盖并标记未更新，即使标签内容与原值相同。
                        nShop.AiTagList = item.AiTagList;
                        nShop.AiTagStatus = AiTagStatus.NotUpdated;
                    }
                    nShop.PromotionInfo = item.PromotionInfo;
                    nShop.PromotionEndTime = item.PromotionEndTime;
                    nShop.BusinessHours = item.BusinessHours;
                    #region // 增加最新的shopfloorlist信息
                    if (item.ShopFloorList.Count > 0 && nShop.ShopFloorList != null)
                    {
                        foreach (var sf in item.ShopFloorList)
                        {
                            var nsf = nShop.ShopFloorList.FirstOrDefault(o => o.FloorID == sf.FloorID);
                            if (nsf != null)
                            {
                                sf.InnerLocationX = nsf.InnerLocationX;
                                sf.InnerLocationY = nsf.InnerLocationY;
                                sf.MapAreaID = nsf.MapAreaID;
                                sf.DelLoc = nsf.DelLoc;
                            }
                        }
                    }
                    nShop.ShopFloorList = item.ShopFloorList;//避免落位数据被覆盖
                    #endregion

                    await shopRepo.UpdateAsync(x => x.ID == nShop.ID, nShop, oldomcc);
                    savedCount++;
                    //ShopBLL.UpdateShopCompact(new ShopCompact(nShop));

                    if (!string.IsNullOrEmpty(PasswordForVerify))
                    {
                        var spconfig = await shopConfigRepo.GetAsync(t => t.MallID == nShop.MallID && t.ShopID == nShop.ID);
                        if (spconfig == null)
                        {
                            ShopConfig shopConfig = new ShopConfig();
                            shopConfig.PasswordForVerify = PasswordForVerify;
                            shopConfig.ShopID = nShop.ID;
                            shopConfig.MallID = nShop.MallID;
                            shopConfig.CreateTime = DateTime.Now;
                            shopConfig.Creator = user.Name;
                            shopConfig.CreatorID = user.ID;
                            shopConfig.UpdateTime = DateTime.Now;
                            shopConfig.Updator = user.Name;
                            shopConfig.UpdatorID = user.ID;
                            await shopConfigRepo.InsertAsync(shopConfig);
                        }
                        else
                        {
                            spconfig.PasswordForVerify = PasswordForVerify;
                            spconfig.UpdateTime = DateTime.Now;
                            spconfig.Updator = user.Name;
                            spconfig.UpdatorID = user.ID;
                            await shopConfigRepo.UpdateOneAsync(t => t.ID == spconfig.ID, spconfig);
                        }
                    }


                }
            }

            return Json(new { IsSuccess = savedCount > 0, err = sbError.ToString() });
        }

        /// <summary>
        /// 去除重复项
        /// </summary>
        /// <param name="strRepeat"></param>
        /// <returns></returns>
        public static ArrayList RemoveRepeat(string[] strRepeat)
        {
            ArrayList list = new ArrayList();//定义一个泛型用来装数组的元素
            foreach (string str in strRepeat)//foreach循环出 数组的元素
            {
                if (list.Contains(str) == false && !string.IsNullOrEmpty(str))//list.Contains(str)判断list中是否有相同的元素，list.Contains(str) == false当不同时为true
                    list.Add(str);//把数组中的不相同元素添加到list中
            }
            return list;//返回list，list中的值就是所要得到的结果
        }

        /// <summary>
        /// 导入商户excel特殊处理
        /// </summary>
        /// <param name="commercialType">因为excel 公式-名称管理器的名称不能有'/'所以换成'_'，这里替换回'_'</param>
        private void CommercialTypeFormat(ref string commercialType)
        {
            if (!string.IsNullOrEmpty(commercialType))
            {
                commercialType = commercialType.Replace("_", "/");
                if (commercialType.EndsWith("/"))
                {
                    commercialType = commercialType.Remove(commercialType.Length - 1);
                }
            }
        }


        #region 图片管理的图片上传
        #region 上传图标
        /// <summary>
        /// 上传图标
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> UploadIcon(long mallID)
        {
            int width = 97;
            int height = 97;

            //保存图片
            HttpPostedFileBase upLoadFile = Request.Files["Filedata"];
            string strFileName = upLoadFile.FileName;
            string filePath = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            upLoadFile.SaveAs(filePath);

            //图片尺寸验证
            if (IsImgSizeMatched(filePath, width, height) == false)
            {
                return Json(new { IsSuccess = true, err = string.Format("图片尺寸不符合{0}像素*{1}像素", width, height) });
            }

            //上传图片到服务器
            //WebConfig.DynamicImgFolder;
            var uploadUrl = WebConfig.Site_Upload;
            var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "sp_mall", filePath);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            if (uploadResult.Item1 == "")
            {
                var imgUrl = "sp_mall/" + uploadResult.Item3;
                var icon = new Icon()
                {
                    MallID = mallID,
                    Name = strFileName,
                    IconURL = imgUrl,
                    Width = width,
                    Height = height,
                    //Creator = Identity.CMSUser.Name,
                    //Updator = Identity.CMSUser.Name,
                    //UpdatorID = Identity.CMSUser.ID
                };

                await iconRepo.InsertAsync(icon);
            }

            //保存图标实体

            return Json(new { IsSuccess = true, err = "" });
        }
        #endregion

        /// <summary>
        /// 图片尺寸验证
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        private bool IsImgSizeMatched(string filePath, int width, int height)
        {
            bool isOK = false;
            //图片尺寸验证
            var img = System.Drawing.Image.FromFile(filePath);
            isOK = (img.Width == width && img.Height == height);
            //释放Image使用资源
            img.Dispose();

            return isOK;
        }

        #endregion


        /// <summary>
        /// 获取团购分类列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetTuanCategoryList(long mallID)
        {
            try
            {
                var result = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new Mc.Tuan.API.ContractModel.TuanList.GetCategoryList() { MallID = mallID });
                if (result.Code == 1)
                {
                    return Json(new { success = true, err = "", data = result.Data });
                }
                else
                {
                    return Json(new { success = true, err = "", data = "" });
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        /// <summary>
        /// appinfo上传IOS证书
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetUploadFileContent()
        {
            try
            {
                HttpPostedFileBase upLoadFile = Request.Files["Filedata"];                      //文件流
                if (upLoadFile == null)
                {
                    upLoadFile = Request.Files[0];
                }
                int length = upLoadFile.ContentLength;
                byte[] b = new byte[length];
                upLoadFile.InputStream.Read(b, 0, length);

                return Json(new { IsSuccess = true, fileContent = b });
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message });
            }
        }

        #region 导入业态excel
        public async Task<ActionResult> UploadExcelCategory(long mallID, long userID, int level)
        {
            var user = CheckLoginUtil.GetUserByID(userId: userID);
            var mall = await mallRepo.GetAsync(mallID);
            if (mall == null && mall.Status != Mc.Mall.Enum.Status.Normal)
            {
                return Json(new { IsSuccess = false, err = "商场已被冻结无法进行此操作" }, JsonRequestBehavior.AllowGet);
            }
            HttpPostedFileBase upLoadFile = Request.Files["Filedata"];
            string strFileName = upLoadFile.FileName;
            string file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            upLoadFile.SaveAs(file);

            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "业态", true);

            StringBuilder sb = null;
            StringBuilder sbError = new StringBuilder();
            MallCategory mallcategory = null;
            int order = 0;
            int parentid = 0;
            List<MallCategory> mallCategoryList = new List<MallCategory>();
            int nI = 2;

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (nI == 2)
                    {
                        nI++;
                        continue;
                    }
                    if (level == 1)
                    {
                        if (string.IsNullOrEmpty(row["Name"].ToString().Trim()) && string.IsNullOrEmpty(row["Color"].ToString().Trim()) && string.IsNullOrEmpty(row["Order"].ToString().Trim()))
                        {
                            nI++;
                            continue;
                        }
                    }
                    else if (level == 2)
                    {
                        if (string.IsNullOrEmpty(row["Name"].ToString().Trim()) && string.IsNullOrEmpty(row["Order"].ToString().Trim()) && string.IsNullOrEmpty(row["ParentID"].ToString().Trim()))
                        {
                            nI++;
                            continue;
                        }
                    }
                    sb = new StringBuilder();
                    mallcategory = new MallCategory();
                    mallcategory.MallID = mall.ID;
                    if (string.IsNullOrEmpty(row["Name"].ToString().Trim()))
                    {
                        sb.AppendFormat("第{0}行的业态名称没填</br>", nI);
                    }
                    else
                    {
                        var mallcategoryName = row["Name"].ToString().Trim();
                        if (mallcategoryName.Length > 20)
                        {
                            sb.AppendFormat("第{0}行的业态名称长度不能超过20个字符</br>", nI);
                        }
                        else
                        {
                            mallcategory.Name = mallcategoryName;
                        }
                    }
                    if (level == 1 && !string.IsNullOrEmpty(row["Color"].ToString()))
                    {
                        var conercolor = row["Color"].ToString();
                        if (conercolor.Length != 7)
                        {
                            sb.AppendFormat("第{0}行的地图显示颜色格式不正确</br>", nI);
                        }
                        else
                        {
                            mallcategory.Color = conercolor;
                        }
                    }
                    if (!string.IsNullOrEmpty(row["Order"].ToString()))
                    {
                        if (row["Order"].ToString().Trim().Length > 9)
                        {
                            sb.AppendFormat("第{0}行的填的排序权重最多支持9位数字格式,请修改后重试</br>", nI);
                        }
                        else
                        {
                            if (!int.TryParse(row["Order"].ToString(), out order))
                            {
                                sb.AppendFormat("第{0}行的填的排序权重最多支持9位数字格式,请修改后重试</br>", nI);
                            }
                            else
                            {
                                int temporder = int.Parse(row["Order"].ToString());
                                if (temporder < 0)
                                {
                                    sb.AppendFormat("第{0}行的填的排序权重不能小于0,请修改后重试</br>", nI);
                                }
                                else
                                {
                                    mallcategory.Order = order;
                                }
                            }
                        }
                    }
                    if (level == 2)
                    {
                        var parentidstr = row["ParentID"].ToString().Trim();
                        if (string.IsNullOrEmpty(parentidstr))
                        {
                            sb.AppendFormat("第{0}行的父业态名称没填</br>", nI);
                        }
                        else
                        {
                            mallcategory.MallName = parentidstr;//用MallName暂存
                        }
                        //else
                        //{
                        //    if (!int.TryParse(parentidstr, out parentid))
                        //    {
                        //        sb.AppendFormat("第{0}行的填的父业态代码格式不正确,请修改后重试</br>", nI);
                        //    }
                        //    else
                        //    {
                        //        int tempparentid = int.Parse(parentidstr);
                        //        mallcategory.ParentID = tempparentid;
                        //    }
                        //}
                    }

                    if (sb.Length == 0)
                    {
                        mallCategoryList.Add(mallcategory);
                    }
                    sbError.Append(sb);

                    nI++;
                }
            }
            else
            {
                //清除临时文件
                if (System.IO.File.Exists(file))
                {
                    System.IO.File.Delete(file);
                }
                return Json(new { IsSuccess = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });
            }

            //清除临时文件
            if (System.IO.File.Exists(file))
            {
                System.IO.File.Delete(file);
            }
            int lastCode = 0;
            long def = 0;
            if (mallCategoryList.Count > 0)//创建autoIncremented
            {
                var maxCate = await cateRepo.GetAsync(t => t.MallID == mallID && t.Status != Enum.Status.Deleted, sortExp: t => t.Code, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.Primary);
                if (maxCate != null)
                {
                    def = maxCate.Code + (level == 1 ? 20 : 1);
                }
                else
                {
                    def = level == 1 ? 100 : 10001;
                }

            }
            foreach (var item in mallCategoryList)
            {
                sb = new StringBuilder();
                MallCategory nMallCategory = null;
                if (level == 1)
                {
                    nMallCategory = await cateRepo.GetAsync(x => x.MallID == item.MallID && x.Name == item.Name && x.Level == 1 && x.Status != Status.Deleted);
                }
                else if (level == 2)
                {
                    MallCategory P_MallCategory = await cateRepo.GetAsync(x => x.MallID == item.MallID && x.Name == item.MallName && x.Level == 1 && x.Status != Status.Deleted);//父业态
                    if (P_MallCategory == null)
                    {
                        sb.AppendFormat("父业态\"" + item.MallName + "\"不存在,请修改后重试</br>");
                        sbError.Append(sb);
                        //break;
                        continue;
                    }
                    item.ParentID = P_MallCategory.Code;
                    item.MallName = "";
                    nMallCategory = await cateRepo.GetAsync(x => x.MallID == item.MallID && x.ParentID == P_MallCategory.Code && x.Name == item.Name && x.Level == 2 && x.Status != Status.Deleted);
                }
                if (nMallCategory == null)
                {
                    long maxcode = 0;
                    if (level == 1)
                    {
                        maxcode = await autoIncrementedRepo.GetIncValue(mallID, "MallCategory", "ParentCode", 20, def);
                        item.Level = 1;
                    }
                    else
                    {
                        maxcode = await autoIncrementedRepo.GetIncValue(mallID, "MallCategory", "ChildCode", 1, def);
                        item.Level = 2;
                    }
                    item.Code = Convert.ToInt32(maxcode);
                    item.Status = Status.Normal;
                    item.CreateTime = DateTime.Now;
                    item.Creator = user.Name;
                    item.CreatorID = user.ID;
                    item.UpdateTime = DateTime.Now;
                    item.Updator = user.Name;
                    item.UpdatorID = user.ID;
                    await cateRepo.InsertAsync(item, true);
                }
                else
                {
                    var oldomcc = nMallCategory.ToBsonDocument();

                    nMallCategory.Name = item.Name;
                    nMallCategory.Color = item.Color;
                    nMallCategory.Order = item.Order;
                    nMallCategory.ParentID = item.ParentID;

                    nMallCategory.UpdateTime = DateTime.Now;
                    nMallCategory.Updator = user.Name;
                    nMallCategory.UpdatorID = user.ID;
                    await cateRepo.UpdateAsync(x => x.ID == nMallCategory.ID, nMallCategory, oldomcc, true);
                }
            }

            return Json(new { IsSuccess = true, err = sbError.ToString() });
        }

        /// <summary>
        /// 导入业态icon
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<ActionResult> UploadMallCategoryIcon(long mallID, long userID)
        {
            try
            {
                var user = CheckLoginUtil.GetUserByID(userId: userID);
                var mall = await mallRepo.GetAsync(x => x.ID == mallID);
                if (mall == null && mall.Status != Status.Normal)
                {
                    return Json(new { IsSuccess = false, err = "商场已被冻结无法进行此操作" }, JsonRequestBehavior.AllowGet);
                }

                HttpPostedFileBase upLoadFile = Request.Files["Filedata"];
                int count = 0;
                if (upLoadFile != null)
                {
                    string[] file;
                    string strFileName = upLoadFile.FileName;

                    string filePath = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
                    upLoadFile.SaveAs(filePath);

                    System.Threading.Thread.Sleep(1000);

                    string unFilePath = Path.GetDirectoryName(filePath) + string.Format("\\{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), "MallCategoryIcon");


                    //解压zip文件
                    if (!UnZipFile(filePath, unFilePath))
                    {
                        return Json(new { IsSuccess = false, err = "没有找到这个压缩文件：" + filePath });
                    }

                    Dictionary<int, List<string>> dty = await GetPicList(unFilePath, 2, mallID);

                    //解压后的文件夹不存在
                    if (dty.ContainsKey(-1))
                    {
                        //删除文件
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                        else
                        {
                            return Json(new { IsSuccess = false, err = "没有找到这个解压文件：" + unFilePath });
                        }
                    }

                    //图片大小不合适
                    if (dty.ContainsKey(-3))
                    {
                        //清空文件夹
                        DeleteDir(unFilePath);

                        if (System.IO.File.Exists(filePath))
                        {
                            //删除文件
                            System.IO.File.Delete(filePath);
                        }

                        if (System.IO.Directory.Exists(unFilePath))
                        {
                            //删除文件夹
                            System.IO.Directory.Delete(unFilePath);
                        }

                        return Json(new { IsSuccess = false, err = String.Join(",", dty.GetValue(-3).ToArray()) + "这些图片尺寸不符合60像素*60像素" });


                    }

                    //图片无法完全匹配商场
                    if (dty.ContainsKey(-2))
                    {
                        //清空文件夹
                        DeleteDir(unFilePath);

                        if (System.IO.File.Exists(filePath))
                        {
                            //删除文件
                            System.IO.File.Delete(filePath);
                        }

                        if (System.IO.Directory.Exists(unFilePath))
                        {
                            //删除文件夹
                            System.IO.Directory.Delete(unFilePath);
                        }

                        return Json(new { IsSuccess = false, err = String.Join(",", dty.GetValue(-2).ToArray()) + "这些图片无法匹配一级业态ID" });
                    }

                    List<string> imgList = dty.GetValue(1);
                    if (imgList.Count > 0 && imgList != null)
                    {
                        foreach (var item in imgList)
                        {
                            //WebConfig.DynamicImgFolder;
                            var uploadUrl = WebConfig.Site_Upload;
                            var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "sp_mall", item);
                            if (System.IO.File.Exists(item))
                            {
                                System.IO.File.Delete(item);
                            }
                            if (uploadResult.Item1 == "")
                            {
                                var imgUrl = "sp_mall/" + uploadResult.Item3;
                                long shopId = long.Parse(System.IO.Path.GetFileNameWithoutExtension(item));
                                var mallcategory = await cateRepo.GetAsync(t => t.ID == shopId && t.MallID == mallID && t.Status != Status.Deleted);

                                if (mallcategory != null)
                                {
                                    var oldomcc = mallcategory.ToBsonDocument();

                                    mallcategory.Icon = imgUrl;

                                    mallcategory.UpdateTime = DateTime.Now;
                                    //mallcategory.UpdatorID = Identity.CMSUser.ID;
                                    await cateRepo.UpdateAsync(t => t.ID == mallcategory.ID, mallcategory, oldomcc);
                                    count++;
                                }
                            }
                        }

                        //清空文件夹
                        DeleteDir(unFilePath);

                        if (System.IO.File.Exists(filePath))
                        {
                            //删除文件
                            System.IO.File.Delete(filePath);
                        }

                        if (System.IO.Directory.Exists(unFilePath))
                        {
                            //删除文件夹
                            System.IO.Directory.Delete(unFilePath);
                        }

                    }
                }

                return Json(new { IsSuccess = true, err = "上传成功" + count + "张图标" });
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message });
            }
        }

        #endregion

        #region 刷数据
        //是否开启评论 刷数据
        //public async Task<JsonResult> RepairMallConfig()
        //{
        //    try
        //    {
        //        var malllist = await mallRepo.GetListAsync();
        //        var mallidlist = malllist.Select(x => x.ID).ToList();

        //        for (int j = 0; j < mallidlist.Count; j++)
        //        {
        //            long mid = mallidlist[j];

        //            var mcs = await mallConfigRepo.GetAsync(x => x.MallID == mid);
        //            if (mcs != null)
        //            {
        //                mcs.IsComment = true;
        //                await mallConfigRepo.UpdateOneAsync(x => x.ID == mcs.ID, mcs);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { IsSuccess = true, err = ex.ToString() }, JsonRequestBehavior.AllowGet);
        //    }

        //    return Json(new { IsSuccess = true, err = "" }, JsonRequestBehavior.AllowGet);
        //}

        ////设置集团商场
        //public async Task<JsonResult> RepairIsGroup(long? mallid)
        //{
        //    List<long> mallidlist = new List<long>();
        //    if (mallid.HasValue)
        //    {
        //        mallidlist.Add(mallid.Value);
        //    }
        //    else
        //    {
        //        var malllist = await mallRepo.GetListAsync();
        //        mallidlist = malllist.Select(x => x.ID).ToList();
        //    }


        //    for (int j = 0; j < mallidlist.Count; j++)
        //    {
        //        long mid = mallidlist[j];
        //        var entity=await projectConfigRepo.GetAsync(x => x.IDList.Contains(mid));

        //        if (entity != null && entity.IDList != null && entity.IDList.Count > 1)//集团商场
        //        {
        //            await mallConfigRepo.UpdateOneAsync(x => x.MallID == mid, t => t.Set(x => x.IsGroup, true));
        //            await mallCardSettingRepo.UpdateOneAsync(x => x.MallID == mid, t => t.Set(x => x.IsWXCreatUser, false));
        //            var cacheET = new CacheEntity.MallCardSetting_CE()
        //            {
        //                MallID = mid,
        //                IsWXCreatUser = false
        //            };
        //            Cache.MallCardSettingCache.Instance.Set(cacheET);
        //        }
        //        else
        //        {
        //            await mallConfigRepo.UpdateOneAsync(x => x.MallID == mid, t => t.Set(x => x.IsGroup, false));
        //        }
        //    }


        //    return Json(new { IsSuccess = true, err = "" }, JsonRequestBehavior.AllowGet);
        //}

        ////优惠活动分类
        //public async Task<JsonResult> RepairPromotion(long? mallid)
        //{
        //    List<long> mallidlist = new List<long>();
        //    if (mallid.HasValue)
        //    {
        //        mallidlist.Add(mallid.Value);
        //    }
        //    else
        //    {
        //        var malllist = await mallRepo.GetListAsync();
        //        mallidlist = malllist.Select(x => x.ID).ToList();
        //    }


        //    for (int j = 0; j < mallidlist.Count; j++)
        //    {
        //        long mid = mallidlist[j];
        //        var list = await cgRepo.GetListAsync(x => x.MallID == mid);
        //        if (list != null && list.Count>0)
        //        {
        //            foreach (var item in list)
        //            {
        //                if (item.IsSmallType)
        //                {
        //                    await cgRepo.UpdateOneAsync(x => x.ID == item.ID, t => t.Set(x => x.PromotionDisplayStyle, PromotionDisplayStyle.SmallGraphic));
        //                }
        //                else
        //                {
        //                    await cgRepo.UpdateOneAsync(x => x.ID == item.ID, t => t.Set(x => x.PromotionDisplayStyle, PromotionDisplayStyle.BigGraphicVerlay));
        //                }
        //            }

        //        }
        //    }
        //    return Json(new { IsSuccess = true, err = "" }, JsonRequestBehavior.AllowGet);
        //}

        /// <summary>
        /// 修改Mall和MallApply 商场类型
        /// </summary>
        /// <returns></returns>
        //public async Task<JsonResult> RepairMallAndMallApply()
        //{
        //    await mallRepo.UpdateManyAsync(x=> x.Status!=Status.Deleted, t => t.Set(x => x.MallType, 1));
        //    await mallRepo.UpdateManyAsync(x =>x.Status!=Status.Deleted && x.Name.Contains("测试"),t=>t.Set(x=>x.MallType,2));

        //    await mallApplyRepo.UpdateManyAsync(x => true, t => t.Set(x => x.MallType, 1));
        //    await mallApplyRepo.UpdateManyAsync(x => x.MallName.Contains("测试"), t => t.Set(x => x.MallType, 2));


        //    return Json(new { IsSuccess = true}, JsonRequestBehavior.AllowGet);
        //}

        public async Task<JsonResult> RepairMallOnlineStatus()
        {
            await mallRepo.UpdateManyAsync(x => x.ID > 0, t => t.Set(x => x.IsOnline, true));
            return Json(new { IsSuccess = true }, JsonRequestBehavior.AllowGet);
        }
        #endregion


        #region Testing 
        public async Task<JsonResult> Delay(int ms = 500)
        {
            var begin = DateTime.Now;
            var err = "";
            try
            {
                await Task.Delay(ms);
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
            var end = DateTime.Now;
            var resultMs = System.Math.Floor((end - begin).TotalMilliseconds);
            return Json(new { err = err, ms = ms, resultMs = resultMs });
        }
        #endregion


        #region  查询省市县数据

        #region 根据子集ID查询所属父类
        /// <summary>
        /// 根据子集ID查询所属父类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<Service.ContractModel.RegionModel>> GetRegionListBySubsetID(long id)
        {
            if (id < 1)
            {
                return new List<Service.ContractModel.RegionModel>();
            }
            var reqeust = new Service.ContractModel.RegionRequest();
            reqeust.ID = id;
            var result = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListBySubsetID(request: reqeust);
            if (result.Code == 1)
            {
                return result.Data;
            }
            else
            {
                return new List<Service.ContractModel.RegionModel>();
            }

        }
        #endregion

        #region 根据父类ID查询子类信息
        /// <summary>
        /// 根据父类ID查询子类信息
        /// </summary>
        /// <param name="parentId">父类ID</param>
        /// <returns></returns>
        public async Task<JsonResult> GetRegionListByParent(long parentId)
        {
            var list = new List<Service.ContractModel.RegionModel>();
            if (parentId < 0)
            {
                return Json(new { count = 0, mess = "传入父类ID错误" });
            }
            var reqeust = new Service.ContractModel.GetRegionSubSetRequest();
            reqeust.ParentID = parentId;
            var result = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListByParentID(request: reqeust);
            if (result.Code == 1)
            {
                list = result.Data;
                return Json(new { mess = "", count = list.Count, data = list });
            }
            else
            {
                return Json(new { mess = "", count = 0 });
            }
        }

        #endregion

        #endregion


        public async Task<JsonResult> GetMallListGroupByGoupID()
        {
            var model = new GetMallListByGroupIDModel();
            var data = new List<MallBaseInfoModel>();
            var data2 = new List<GroupBaseInfoModel>();
            //获取所有有效商场
            var mallList = await mallRepo.GetListMall();
            if (mallList != null && mallList.Count > 0)
            {
                GroupBaseInfoModel groupModel;
                var groupMallList = mallList.GroupBy(x => x.GroupID);
                foreach (var groupItem in groupMallList)
                {
                    groupModel = new GroupBaseInfoModel();
                    groupModel.ID = groupItem.Key.HasValue ? groupItem.Key.Value : 0;
                    MallBaseInfoModel mallBaseInfoModel;
                    foreach (var item in groupItem)
                    {
                        mallBaseInfoModel = new MallBaseInfoModel();
                        groupModel.Name = groupModel.ID == 0 ? "未分组" : item.GroupName;
                        mallBaseInfoModel.ID = item.ID;
                        mallBaseInfoModel.Name = item.Name;
                        mallBaseInfoModel.GroupID = groupModel.ID;
                        data.Add(mallBaseInfoModel);
                    }
                    if (data2.Find(x => x.ID == groupModel.ID) == null)
                    {
                        data2.Add(groupModel);
                    }
                }
            }
            model.data = data;
            model.data2 = data2;
            return Json(new { data = model });
        }

    }
}
