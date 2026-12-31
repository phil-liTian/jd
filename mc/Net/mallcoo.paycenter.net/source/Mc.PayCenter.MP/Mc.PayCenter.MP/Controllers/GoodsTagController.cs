using CsvHelper;
using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.MP.Service;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// GoodsTag相关配置
    /// 此处功能影响面大，修改的时候需要加倍注意
    /// </summary>
    public class GoodsTagController : BaseController
    {
        static readonly GoodsTagConfigService _Service = new GoodsTagConfigService();
        static readonly SPMallService MallService = new SPMallService();
        static readonly AppAccountService AppService = AppAccountService.Instance;

        readonly IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();


        Log _log = new Log("GoodsTagController");

        /// <summary>
        /// GoodsTag配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.GoodsTagQuery)]
        public ActionResult List()
        {
            return View();
        }
        [CheckPermission(PayCenterPermissionList.GoodsTagQuery)]
        public async Task<ActionResult> ListView(GoodsTagConfigSearchModel model, string jsFunc, int pageIndex = 1, int pageSize = 10)
       {
            var tupleItem = await _Service.GetPage(model.GoodsTag, model.Name, model.Status, model.BeginTime, model.EndTime, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.GoodsTagList = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 保存GoodsTag
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.GoodsTagEdit)]
        public async Task<ActionResult> DoEdit(GoodsTagConfig formData)
        {
            try
            {
                if (formData.ID <= 0)
                {
                    formData.CreateTime = DateTime.Now;
                    formData.Creator = Identity.CMSUser.Name;

                }
                formData.PayPlatformType = PayPlatformType.WeChat;
                formData.Status = BaseConfigStatus.Disable;
                formData.UpdateTime = DateTime.Now;
                formData.Updator = Identity.CMSUser.Name;
                formData.UpdateID = Identity.CMSUser.ID;
                await _Service.InserOrUpdateAccount(formData);
                return Json(new { Code = 1, Id = formData.ID, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Id = 0, Message = ex.Message }); 
            }
        }

        /// <summary>
        /// GoodsTag配置编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.GoodsTagEdit)]
        public async Task<ActionResult> Add(long id = 0)
        {

            ViewBag.MallList = MallService.GetAll();
            ViewBag.AppList = await AppService.GetAll();
            if (id > 0)
            {
                ViewBag.GoodsTagConfig = await _Service.GetById(id);
                ViewBag.Title = "编辑GoodsTag";
            }
            else
            {
                ViewBag.GoodsTagConfig = null;
                ViewBag.Title = "新增GoodsTag";
            }
            return View();
        }


        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.GoodsTagEdit)]
        public async Task<ActionResult> ChangeStatus(long id, BaseConfigStatus status)
        {
            var flag = false;

            try
            {
                flag = await _Service.ChangeStatus(id, status, Identity.CMSUser.ID, Identity.CMSUser.Name);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        [HttpPost]
        [CheckPermission(PayCenterPermissionList.GoodsTagEdit)]
        public async Task<JsonResult> UploadUserId(long configId)
        {
            if (configId <= 0)
                return Json(new { Code = 0, Message = "未找到GoodsTag记录" });

            var config = await _Service.GetById(configId);

            if (config == null)
            {
                return Json(new { Code = 0, Message = "GoodsTag记录不存在" });
            }
            var key = $"goodstag_uploaduserid_csv";

            using (var lockItem = distributedCache.DistributedLock(key, 1000 * 600))
            {
                //实际总数
                int totalRealCount = 0;
                try
                {
                    //如果未竞争到锁，跳出本次任务
                    if (!lockItem.GetLockResult())
                        return Json(new { Code = 0, Message = "已存在上传任务，请十分钟后再上传" });

                    var upLoadFile = Request.Form.Files["Filedata"];
                    if (upLoadFile == null)
                        return Json(new { Code = 0, Message = "未找到文件" });
                    var user = Identity.CMSUser;
                    string fileName = upLoadFile.FileName;
                    using (StreamReader sr = new StreamReader(upLoadFile.OpenReadStream(), Encoding.UTF8))
                    {
                        using (CsvReader csvReader = new CsvReader(sr, CultureInfo.InvariantCulture))
                        {
                            var records = csvReader.GetRecords<long>().ToList();

                            if (records.Count() <= 0)
                                return Json(new { Code = 0, Message = "文件不存在有效数据" });
                            if (records.Count() > 2000000)
                                return Json(new { Code = 0, Message = "超过最大导入上限" });

                            totalRealCount= await _Service.BatchInsertGoodsTagBindUserInfo(records, config, Identity.CMSUser.ID, Identity.CMSUser.Name);

                            return Json(new { Code = 1, Message = "Ok",ImportCount= totalRealCount });
                        }
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { Code = 0, Message = $"上传文件有问题:{ex.Message}", ImportCount=0 });
                }
            }
        }
    }
}