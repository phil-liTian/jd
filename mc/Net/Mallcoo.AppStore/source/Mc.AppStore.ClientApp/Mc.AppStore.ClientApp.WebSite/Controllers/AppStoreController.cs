using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Threading.Tasks;
using Mc.AppStore.ClientApp.WebSite.Filters;
using Mc.AppStore.Client;
using Mc.AppStore.ClientApp.Service.ContractModel;
using Mc.AppStore.ClientApp.WebSite.Util;
using Mc.Web.Util;
using Gma.QrCodeNet.Encoding;

namespace Mc.AppStore.ClientApp.WebSite.Controllers
{
    public class AppStoreController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Index()
        {
            // 查询轮播图
            var scrollPics = await APIClient.GetInstance.GetScrollPictureAsync(new ScrollPictureRequest { });
            // 查询所有插件
            PluginListResponse pluginList = await APIClient.GetInstance.GetPluginListAsyncV2(new QueryPluginRequest { });

            BasicConfigResponse basicConfigList = await APIClient.GetInstance.GetBasicConfigAsync(new BasicConfigRequest { });

            ViewBag.PluginList = pluginList.Data ?? new List<PluginTypeModel>();
            if (basicConfigList.Code==1 && basicConfigList.Data!=null && basicConfigList.Data.PluginTypeList.Count>0) 
            {
                ViewBag.PluginTypeList = basicConfigList.Data.PluginTypeList.Where(t => t.ParentID == null).OrderBy(x => x.Sort).ToList();
            }

            var list = await APIClient.GetInstance.GetPluginV2ListAsync(new PluginListModelRequest()
            {
                pageIndex = 1,
                pageSize = 9,
                IsHotPlugin = true,
            });
            bool HideHotPlugin = false;
            if (list.Code == 1 && list.Data!=null&& list.Data.Count<=0) 
            {
                HideHotPlugin = true;
            }
            ViewBag.HideHotPlugin = HideHotPlugin;

            return View(scrollPics.Data ?? new List<ScrollPictureModel>());
        }

        /// <summary>
        /// 我的应用
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [CheckPermission(PermissionList.MallPlugInList)]
        public async Task<ActionResult> MyApp()
        {
            var myPluginList = await APIClient.GetInstance.GetMyPluginListAsync(new QueryMyPluginRequest {  MallIDList = CurrentUser.MallIDList });//
            return View(myPluginList.Data??new List<MyPluginModel>());
        }

        /// <summary>
        /// 我的订单
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [CheckPermission(PermissionList.PluginOrderList)]
        public ActionResult MyOrder()
        {
            return View();
        }

        public async Task<ActionResult> OrderView(int pageIndex,int pageSize,string jsFunc)
        {
            var pluginOrderList = await APIClient.GetInstance.GetMyPluginOrderListAsync(new QueryMyPluginRequest
            {
                MallIDList = CurrentUser.MallIDList,
                PageIndex = pageIndex,
                PageSize = pageSize
            });
            
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)pluginOrderList.Count, jsFunc + "({0})");
            return View(pluginOrderList.Data ?? new List<PluginOrderModel>());
        }

        /// <summary>
        /// 更多
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> MoreApp(string typeId,string typeName="")
        {
            //var pluginList = await APIClient.GetInstance.GetPluginListAsyncV2(new QueryPluginRequest {PluginTypeID = typeId });
            //return View(pluginList.Data?.FirstOrDefault() ?? new PluginTypeModel());

            var pluginList = await APIClient.GetInstance.GetPluginListAsyncV2(new QueryPluginRequest { PluginTypeID = typeId });

            ViewBag.typeName = typeName;
            return View(pluginList.Data);
        }

        /// <summary>
        /// 应用详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AppDetail(long? pid,string serialNo)
        {
            var pluginDetail = await APIClient.GetInstance.GetPluginDetailAsync(new QueryPluginRequest { ID = pid,SerialNo= serialNo });
            if (pluginDetail.Code == 1 && pluginDetail.Data != null)
            {
                // 服务商其他应用
               var developerPlugins = await APIClient.GetInstance.GetPluginListByDeveloperAsync(new QueryDeveloperRequest { PID = pluginDetail.Data.ID });
                if (developerPlugins.Code == 1 && developerPlugins.Data != null)
                {
                    if (developerPlugins.Data.PluginList != null)
                    {
                        developerPlugins.Data.PluginList = developerPlugins.Data.PluginList.Where(e => e.ID != pid).Take(5).ToList();
                    }
                    ViewBag.DeveloperPlugin = developerPlugins.Data;
                }
            }

            return View(pluginDetail.Data??new PluginModel());
        }

        /// <summary>
        /// 服务商入驻
        /// </summary>
        /// <returns></returns>
        public ActionResult ApplyEnter()
        {
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> Apply(ApplyEnterRequest model)
        {
            #region 基础校验
            if (string.IsNullOrEmpty(model.Contactor))
            {
                return JsonResult(new { success = false, message = "请填写联系人！" });
            }
            if (string.IsNullOrEmpty(model.Mobile) || !Mc.Util.Verifyer.IsMobile(model.Mobile.Trim()))
            {
                return JsonResult(new { success = false, message = "手机号未填写或填写有误！" });
            }
            if (!string.IsNullOrEmpty(model.Email) && !Mc.Util.Verifyer.IsEmail(model.Email.Trim()))
            {
                return JsonResult(new { success = false, message = "邮箱填写有误！" });
            } 
            #endregion

            var result = await APIClient.GetInstance.ApplyEnterAsync(model);
            if(result.Data)
            {
                return JsonResult(new { success = true });
            }
            return JsonResult(new { success = false,message="申请失败,请重试" });
        }

        public ActionResult ServiceTerm()
        {
            return View();
        }

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="pluginTypeID"></param>
        /// <param name="subPluginTypeID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetPluginList(string pluginName,string pluginTypeID, string subPluginTypeID,bool isHotPlugin =false, int pageIndex=1, int pageSize = 10)
        {
            var code = 1;
            var mes = "";
            var result = new GetPluginModel();
            try 
            {
                var list = await APIClient.GetInstance.GetPluginV2ListAsync(new PluginListModelRequest()
                {
                    pluginName = pluginName,
                    pluginTypeID = pluginTypeID,
                    SubPluginTypeID = subPluginTypeID,
                    pageIndex = pageIndex,
                    pageSize = pageSize,
                    IsHotPlugin = isHotPlugin,
                });
                code = list.Code;
                result = list.Data;
            } catch (Exception e) 
            {
                code = -1;
                mes = e.Message;
            }
            return Json(new { result = result, Code = code, Message = mes });

        }

        /// <summary>
        /// 获取所有二级分类列表
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> GetAllSubPluginTypeList()
        {
            var code = 1;
            var mes = "";
            var list = new List<PluginTypeResponseModel>();
            try
            {
                BasicConfigResponse basicConfigist = await APIClient.GetInstance.GetBasicConfigAsync(new BasicConfigRequest { });
                list =basicConfigist.Data.PluginTypeList.Where(t => t.ParentID != null).ToList();
                
            }
            catch (Exception e)
            {
                code = -1;
                mes = e.Message;
            }
            return Json(new { result = list, Code = code, Message = mes });

        }

        /// <summary>
        /// 新增联系人
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> AddContactInfo(string name,string mobile)
        {
            var success = false;
            var mes = "";
            var res = new Mc.AppStore.ClientApp.Service.ContractModel.ResponseModel<bool>();
            try
            {
                res = await APIClient.GetInstance.AddContactInfoAsync(new ContactInfoRequest { Name= name, Mobile= mobile });
                success = res.Data;
                mes = res.Message;
            }
            catch (Exception e)
            {
                mes = e.Message;
            }
            return Json(new { success = success, Message = mes });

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
            System.IO.MemoryStream strem = QRCode.CreateQrStream(qr, new System.Drawing.Point(w, h), l);

            return File(strem.ToArray(), "image/png");
        }
        #endregion
    }
}