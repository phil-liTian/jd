using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 商场管理者联系方式
    /// </summary>
    [CheckPermission(PayCenterPermissionList.MallManage)]
    public class ContactController : BaseController
    {
        /// <summary>
        /// 查询SPMall库
        /// </summary>
        private SPMallService spMallBiz = new SPMallService();
        /// <summary>
        /// 联系人
        /// </summary>
        private ContactService contSer = new ContactService();
        /// <summary>
        /// 商场配置
        /// </summary>
        private NotifyConfigService notifyConSer = new NotifyConfigService();

        public async Task<ActionResult> Edit(long? id)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser && Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                //跳转到没权限页面
                return RedirectToAction("Error", "Err");
            }

            //如果是运营管理员查询出他所管理的商场
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                List<Mall.GeneralEntity.Mall> mallList = spMallBiz.GetMallListByIDList(Identity.CMSUser.MallIDList);
                ViewBag.CurrentUserMallList = mallList;
            }
            else
            {
                ViewBag.CurrentUserMallList = spMallBiz.GetAll();
            }


            if (id.HasValue && id.Value > 0)
            {
                var model = await contSer.GetByID_Async(id: id.Value);
                ViewBag.ContactModel = model;
                List<Mall.GeneralEntity.Mall> mallNameList = spMallBiz.GetMallListByIDList(model.MallIDList);
                if (mallNameList != null)
                {
                    var strList = new List<string>();
                    foreach (var itemName in mallNameList)
                    {
                        strList.Add("[" + itemName.ID + "]" + itemName.Name);
                    }
                    ViewBag.SelUserMallName = strList;

                    ViewBag.ContactEn = await notifyConSer.GetByContactID(cid: id.Value);

                }
            }

            //if (Identity.CMSUser.IdentityType== MPUserIdentity.Enum.CMSUserType.OperatingUser)
            //{
            //    List<Mall.GeneralEntity.Mall> mallNameList=spMallBiz.GetMallListByIDList(Identity.CMSUser.MallIDList);
            //    if (mallNameList != null)
            //    {
            //        var strList = new List<string>();
            //        foreach (var itemName in mallNameList)
            //        {
            //            strList.Add("[" + itemName.ID + "]" + itemName.Name);
            //        }
            //        ViewBag.SelUserMallName = strList;
            //        edit.MallIDList = mallNameList.Select(o => o.ID).ToList();
            //    }
            //}

            ViewBag.user = Identity.CMSUser;


            return View();
        }

        /// <summary>
        /// 修改联系人信息
        /// </summary>
        /// <param name="postData"></param>
        /// <param name="formNotifyHour">通知时段</param>
        /// <param name="formNotifyInterval">通知频率</param>
        /// <param name="formTotalCount">通知次数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> PostEdit(string postData,string formNotifyHour,string formNotifyInterval,int formTotalCount)
        {
            bool success = false;
            string err = "";
            postData = ReplaceOnValueToTrue(postData);
            Contact entityCon = JsonConvert.DeserializeObject<Contact>(postData);

            //判断手机号是否已经存在 如果存在
            bool isExists = await contSer.IsExists(id: entityCon.ID, phone: entityCon.Phone);
            if(isExists)
            {
                return Json(new { success = false, err = "手机号已存在,请通过手机号查询,然后在查询记录中修改管理商场" });
            }

            if(entityCon.ID>0)
            {
                //修改 
                bool isUpdateSure = await contSer.Modify_Async(entity: entityCon);
                if(isUpdateSure)
                {
                    //删除之前配置信息
                    await notifyConSer.Delete_Async(cid: entityCon.ID);
                    //新增配置信息
                    await AddNotifyConfig(entityCon: entityCon, formNotifyHour: formNotifyHour, formNotifyInterval: formNotifyInterval, formTotalCount: formTotalCount);
                    success = true;
                }
                else
                {
                    err = "修改联系人信息失败！";
                }
            }
            else
            {
                await contSer.Insert_Async(entity: entityCon);
                if (entityCon.ID > 0)
                {
                    //通知配置
                    await AddNotifyConfig(entityCon: entityCon, formNotifyHour: formNotifyHour, formNotifyInterval: formNotifyInterval, formTotalCount: formTotalCount);
                     success = true;
                }
                else
                {
                    err = "增加联系人信息失败！";
                }
            }
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 新增配置信息
        /// </summary>
        /// <param name="entityCon">联系人信息</param>
        /// <param name="formNotifyHour">通知时段</param>
        /// <param name="formNotifyInterval">通知频率</param>
        /// <param name="formTotalCount">通知次数</param>
        /// <returns></returns>
        private async Task AddNotifyConfig(Contact entityCon, string formNotifyHour, string formNotifyInterval, int formTotalCount)
        {
            List<NotifyConfig> notifyCList = new List<NotifyConfig>();
            for (int i = 0; i < entityCon.NotifyEvents.Count; i++)
            {
                for (int j = 0; j < entityCon.MallIDList.Count; j++)
                {
                    NotifyConfig notifyConfigEn = new NotifyConfig();
                    notifyConfigEn.ID = entityCon.MallIDList[j] + "_" + entityCon.ID + "_" + (int)entityCon.NotifyEvents[i];
                    notifyConfigEn.MallId = entityCon.MallIDList[j];
                    notifyConfigEn.ContactId = entityCon.ID;
                    notifyConfigEn.NotifyEvent = entityCon.NotifyEvents[i];
                    notifyConfigEn.NotifyHour = formNotifyHour;
                    notifyConfigEn.NotifyInterval = formNotifyInterval;
                    notifyConfigEn.TotalCount = formTotalCount;
                    notifyCList.Add(notifyConfigEn);
                }
            }
            if (notifyCList.Count > 0)
            {
                await notifyConSer.Insert_Async(entitys: notifyCList);
            }
        }

        /// <summary>
        /// 将post提交的数据中的on替换为true
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        private string ReplaceOnValueToTrue(string postData)
        {
            if (!string.IsNullOrEmpty(postData))
            {
                return postData.Replace(":\"on\"", ":\"true\"");
            }
            return string.Empty;
        }


        public  ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="phone"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ListView(string phone, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            List<long> searchIDList = new List<long>();
            if(Identity.CMSUser.IdentityType== MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                searchIDList = Identity.CMSUser.MallIDList;
            }
            var turpItem = await contSer.GetList_Async(phone: phone, mallIDList: searchIDList, mallid: 0, pageIndex: pageIndex, pageSize: pageSize);
            if(turpItem.Item1!=null && turpItem.Item1.Count>0)
            {
                List<NotifyConfig> list = new List<NotifyConfig>();
                var idList = turpItem.Item1.Select(o => o.ID).ToList();
                Dictionary<long, string> mallNameStr = new Dictionary<long, string>();
                foreach(var id in idList)
                {
                    var notifyEn = await notifyConSer.GetByContactID(id);
                    list.Add(notifyEn);
                }

                foreach(var item in turpItem.Item1)
                {
                    var strList = new List<string>();
                    var mallList= spMallBiz.GetMallListByIDList(item.MallIDList);
                    if(mallList!=null && mallList.Count>0)
                    {
                        foreach(var itemName in mallList)
                        {
                            strList.Add("[" + itemName.ID + "]" + itemName.Name);
                        }
                    }
                    mallNameStr.Add(item.ID, string.Join(",",strList));
                }

                ViewBag.user = Identity.CMSUser;
                //查询
                ViewBag.MallNameList = mallNameStr;
                ViewBag.NotifyConList = list;
                ViewBag.ContactList = turpItem.Item1;
                ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, turpItem.Item2, jsFunc + "({0})");
            }

            return View();
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> DelByID(long id)
        {
           bool isDel= await contSer.DelByID(id: id);
            if (isDel)
            {
                await notifyConSer.Delete_Async(id);

                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false,err="删除联系人信息失败！" });
            }
        }

    }
}