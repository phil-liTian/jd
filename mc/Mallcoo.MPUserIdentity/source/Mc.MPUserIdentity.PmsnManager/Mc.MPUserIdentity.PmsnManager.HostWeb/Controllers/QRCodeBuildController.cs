using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    public class QRCodeBuildController : BaseController
    {
        /// <summary>
        /// 生成二维码信息
        /// </summary>
        private OpenUserQrCodeBiz codeBiz = new OpenUserQrCodeBiz();

        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserEdit)]
        public ActionResult Edit()
        {
            //获取二维码信息
            ViewBag.QrCodeEn = codeBiz.Get();
            return View();
        }


        [CheckPermission(PermissionList.CMSUserEdit)]
        public JsonResult GenterQrCode()
        {
            var isSuccess = false;
            var mess = "保存成功";
            var findEn = codeBiz.Get();
            //if(findEn!=null && findEn.ID>0)
            //{
            //    return Json(new { isSuccess = true, mess = "信息已存在不能修改" });
            //}
            var request = new Mc.OPService.ContractModel.WxQrRequest
            {
                MallID = WebConfig.CodeMallID,
                isTemp = false,
                num = 1,
                //ExpireSeconds = expireSeconds,
                qbt = OPService.Enum.QrBusinessType.OpenMPUser
            };
            var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 30000);
            if(res.Code== OPService.Code.CodeEnum.Success && res.Data!=null && res.Data.Count>0)
            {
                var opItem = res.Data.FirstOrDefault();
                if (findEn!=null && findEn.ID>0)
                {
                    findEn.MallID = opItem.MallID;
                    findEn.QrID = opItem.QrID;
                    findEn.QrString = opItem.QrString;
                    isSuccess = codeBiz.ModifyQrCode(entity: findEn);
                }
                else
                {
                    OpenUserQrCode entity = new OpenUserQrCode();
                    entity.MallID = opItem.MallID;
                    entity.QrID = opItem.QrID;
                    entity.QrString = opItem.QrString;
                    isSuccess = codeBiz.CodeInsert(entity: entity);
                }
                if(!isSuccess)
                {
                    mess = "保存失败";
                }
            }
            else
            {
                mess = res.Message;
            }
            return Json(new { isSuccess = isSuccess, mess = mess });
        }


    }
}