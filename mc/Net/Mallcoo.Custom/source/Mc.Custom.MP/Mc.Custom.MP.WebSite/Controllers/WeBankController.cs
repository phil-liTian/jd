using Mc.Custom.Entity;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.WeBank;
using Mc.Custom.MP.WebSite.Models.Common;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class WeBankController : BaseController<WeBankBusiness>
    {
        /// <summary>
        /// 文件列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> EncryptFileList(long MallID=0) 
        {
            // 运营账户可以查看
            if(!(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser
                || Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.OperatingUser))
            {
                CommonBLL.GotoError();
            }
            ViewBag.MallID = MallID;
            var mallRes = await Mc.Mall.Client.APIClient.GetInstance.GetAllMallListAsync(new Mall.Service.ContractModel.GetAllMallListRequest());
            if (mallRes.Code == 1)
            {
                ViewBag.malllist = mallRes.Data;
            }
            else
            {
                ViewBag.malllist = new List<AllMallListModel>();
            }
            return View();
        }
        /// <summary>
        /// 文件列表视图
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> EncryptFileView(string jsFunc,long? mallid, DateTime? StartNotifyTime, DateTime? EndNotifyTime, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetEncryptFileList(mallid, StartNotifyTime, EndNotifyTime, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        /// <summary>
        /// 导入用户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ExportUser(List<long> mallIdList) 
        {
            var exportUserRes = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "ExportUID",
                Args = new List<string> { string.Join(",", mallIdList) }
            });
            if (!exportUserRes.Data.IsSuccess)
            {
                return JsonResult(new { success = false, message = exportUserRes.Data.ExceptionMessage});
            }
            return JsonResult(new { success = true });
        }
        /// <summary>
        /// 添加单个config   默认：WeBankRegisterRelateUrl
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AddExtentionConfig(string key = "WeBankRegisterRelateUrl",string url="")
        {
            // 运营账户可以查看
            if (!(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser
                || Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.OperatingUser))
            {
                CommonBLL.GotoError();
            }
            var mallRes = await Mc.Mall.Client.APIClient.GetInstance.GetAllMallListAsync(new Mall.Service.ContractModel.GetAllMallListRequest());
            if (mallRes.Code == 1)
            {
                ViewBag.malllist = mallRes.Data;
            }
            else
            {
                ViewBag.malllist = new List<AllMallListModel>();
            }
            if (string.IsNullOrEmpty(key))
            {
                key = "WeBankRegisterRelateUrl";
            }
            ViewBag.Key = key;
            if (string.IsNullOrEmpty(url)) {
                ViewBag.Description = WebConfig.SiteDomain_CustomM  + "{mid}/other/webank";
            }
            else 
            {
                ViewBag.Description = HttpUtility.UrlDecode(url);
            }
            ViewBag.ConfigList = await MallExtentionConfigBusiness.GetListByKey(key);
            return View();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> DoExtentionConfig(List<MallExtentionConfig> config) 
        {
            if (config == null || config.Count <= 0)
            {
                return JsonResult(new { success = false, message = "参数错误" });
            }
            // 校验Key是否已存在
            var selectMallIDs = config.Select(e => e.MallID).ToList().Distinct();
            if (selectMallIDs.Count() != config.Count())
            {
                return JsonResult(new { success = false, message = "同一商场存在相同的配置项名称,请检查" });
            }
            // 删除
            var existIDs = config.Where(e => !string.IsNullOrEmpty(e.ID)).Select(e => e.ID).ToList();
            var deleteConfigs = await MallExtentionConfigBusiness.GetListByKey(config.First().ConfigKey, existIDs);
            foreach (var extConfig in deleteConfigs)
            {
                extConfig.Status = Mall.Enum.Status.Deleted;
                extConfig.UpdatorID = Identity.CMSUser.ID;
                extConfig.Updator = Identity.CMSUser.Name;
                extConfig.UpdateTime = DateTime.Now;
                await MallExtentionConfigBusiness.UpdateConfig(extConfig);
            }

            // 编辑
            foreach (var extConfig in config)
            {
                // 新增
                extConfig.Status = Mall.Enum.Status.Normal;
                extConfig.UpdatorID = Identity.CMSUser.ID;
                extConfig.Updator = Identity.CMSUser.Name;
                extConfig.UpdateTime = DateTime.Now;
                if (string.IsNullOrEmpty(extConfig.ID))
                {
                    extConfig.CreatorID = Identity.CMSUser.ID;
                    extConfig.Creator = Identity.CMSUser.Name;
                    extConfig.CreateTime = DateTime.Now;
                    await MallExtentionConfigBusiness.AddConfig(extConfig);
                }
                else
                {
                    // 编辑
                    await MallExtentionConfigBusiness.UpdateConfig(extConfig);
                }
            }
            return JsonResult(new { success = true });
        }
    }

}