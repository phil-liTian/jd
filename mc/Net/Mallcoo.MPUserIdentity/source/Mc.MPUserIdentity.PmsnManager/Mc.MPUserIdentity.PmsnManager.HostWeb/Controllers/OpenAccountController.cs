using Gma.QrCodeNet.Encoding;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Helper;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    /// <summary>
    /// 批量开户
    /// </summary>
    public class OpenAccountController : BaseController
    {
        /// <summary>
        /// 生成二维码信息
        /// </summary>
        private OpenUserQrCodeBiz codeBiz = new OpenUserQrCodeBiz();

        /// <summary>
        /// 开户信息
        /// </summary>
        private OpenUserBiz openUseBiz = new OpenUserBiz();

        /// <summary>
        /// 商家开户次数
        /// </summary>
        private OpenShopUserInfoBiz openuserInfoBiz = new OpenShopUserInfoBiz();

        /// <summary>
        /// 读商场数据
        /// </summary>
        private SPMallBiz spMallBiz = new SPMallBiz();

        /// <summary>
        /// 用户数据
        /// </summary>
        private UserBiz userBiz = new UserBiz();

        /// <summary>
        /// 商家
        /// </summary>
        private SPShopBiz shopBiz = new SPShopBiz();

        /// <summary>
        /// 下载中心
        /// </summary>
        private ExportExcelBiz exportBiz = new ExportExcelBiz();


        /// <summary>
        /// 批量开户
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserAdd)]
        public ActionResult Index()
        {
            var findEn = codeBiz.Get();
            if (findEn == null || findEn.ID < 1)
            {
                return Redirect(string.Format("/Other/IndexError?msgId=1"));
            }
            if (currentUser.IdentityType != CMSUserType.OperatingUser && currentUser.IdentityType != CMSUserType.MallUser && currentUser.IdentityType != CMSUserType.MallGroupUser && currentUser.IdentityType != CMSUserType.GroupMallUser)
            {
                return Redirect(string.Format("/Other/IndexError"));
            }
            #region 查询当前用户能管理的商场 
            var mallList = new List<Mall.GeneralEntity.Mall>();
            if (currentUser.MallIDList.Count > 0)
            {
                List<Mall.GeneralEntity.Mall> mallNameList = spMallBiz.GetMallListByIDList(currentUser.MallIDList);
                mallNameList.ForEach(x =>
                {
                    mallList.Add(new Mall.GeneralEntity.Mall() { ID = x.ID, Name = x.Name });
                });
            }
            #endregion

            #region 待选角色列表
            var roleList = new List<RoleModel>();
            List<long?> currentMallList = mallList.Select(x => (long?)x.ID).ToList();
            if (currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                roleList = userBiz.GetOptionUserRole(currentUser.MallIDList, true);
            }
            else if (currentUser.IdentityType == CMSUserType.MallGroupUser)
            {
                roleList = userBiz.GetMallGroupUserRole(currentUser.RoleIDList, currentUser.MallIDList, true);
            }
            else
            {
                roleList = userBiz.GetMallUserRole(currentUser.RoleIDList, currentUser.MallIDList, true);
            }

            #endregion

            ViewBag.roleList = roleList;
            ViewBag.mallList = mallList;
            return View();
        }

        /// <summary>
        /// 通过商场ID查询商家数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserAdd)]
        public JsonResult GetShopItem(long mallId)
        {
            var shopData = shopBiz.GetShopListByMallId(mallId: mallId);
            return Json(new { data = shopData });
        }

        /* 商场变更后查询商场角色 */
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserAdd)]
        public JsonResult GetMallRoleList(long mallId)
        {
            var roleList = userBiz.GetRoleListByMallId(mallId: mallId);
            return Json(new { data = roleList });
        }

        /// <summary>
        /// 确认开户
        /// </summary>
        /// <param name="buildEn"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserAdd)]
        public JsonResult BatchBuildUser(BuildUserModel buildEn)
        {
            var findEn = codeBiz.Get();
            if (findEn == null || findEn.ID < 1)
            {
                return Json(new { isSuccess = false, mess = "请先生成二维码信息" });
            }
            int index = 0;//商家数量
            //存储批量开户信息
            List<OpenUser> openUserList = new List<OpenUser>();
            if (buildEn == null || buildEn.ShopIDList == null || buildEn.ShopIDList.Count < 1 || buildEn.RoleList == null || buildEn.RoleList.Count < 1)
            {
                return Json(new { isSuccess = false, mess = "参数错误" });
            }
            var mall = spMallBiz.GetMallByID(id: buildEn.MallID);
            if (mall == null || mall.ID < 1)
            {
                return Json(new { isSuccess = false, mess = "商场不存在" });
            }
            //批次
            var guid = Mc.Util.GUDIHelper.GetBy32();
            //单商家用户
            if (buildEn.Type == CMSUserType.ShopUser && buildEn.ShopIDList.Count > 0 && buildEn.RoleList.Count > 0)
            {
                #region 增加商家用户
                //查询商家信息 项目版与标准版商家ID是否一样
                var shopList = spMallBiz.GetShopListByIDList(buildEn.ShopIDList);

                if (shopList != null && shopList.Count > 0)
                {
                    OpenUser openUser;
                    Random rad = new Random();
                    index = shopList.Count;
                    foreach (var item in shopList)
                    {
                        openUser = new OpenUser();
                        string password ="S"+ rad.Next(1000, 9999) + "@shop";
                        #region 用户信息
                        var cmsUser = new Mc.MPUserIdentity.Entity.CMSUser();
                        cmsUser.City = mall.City;
                        cmsUser.Company = item.Name;
                        cmsUser.Createtime = DateTime.Now;
                        cmsUser.IdentityType = Mc.MPUserIdentity.Enum.CMSUserType.ShopUser;
                        cmsUser.MallIDList = new List<long>() { mall.ID };
                        cmsUser.GroupIDList = new List<long>() { mall.GroupID ?? 0 };
                        cmsUser.SubGroupIDList = new List<long>() { mall.SubGroupID ?? 0 };
                        cmsUser.MallName = mall.Name;
                        cmsUser.Name = item.ID + "";
                        cmsUser.Password = Mc.MPUserIdentity.PmsnManager.HostWeb.Util.CommomBLL.StrToMd5(password);
                        cmsUser.NickName = item.Name + "管理员";
                        cmsUser.RealName = cmsUser.NickName;
                        cmsUser.ShopIDList = new List<long>() { item.ID };
                        cmsUser.ShopName = item.Name;
                        cmsUser.Status = 1;
                        cmsUser.UpdatorID = Identity.CMSUser.ID;
                        cmsUser.Updator = "[批量新增]" + Identity.CMSUser.Name;
                        cmsUser.RoleIDList = buildEn.RoleList.Select(o => o.ID).ToList();
                        cmsUser.CreatorID = Identity.CMSUser.ID;
                        cmsUser.Creator = "[批量新增]" + Identity.CMSUser.Name;
                        cmsUser.IsActivation = 1;
                        cmsUser.Flag = 2;
                        #endregion

                        #region 开卡信息
                        openUser.GUID = guid;
                        openUser.MallID = buildEn.MallID;
                        openUser.Name = item.Name;
                        openUser.UserName = item.ID + "";
                        openUser.UserPwd = password;
                        #endregion
                        //判断帐号是否已经存在
                        if (!userBiz.UserIsExists(cmsUser.Name))
                        {
                            userBiz.UserAdd(cmsUser);
                            openUser.ID = cmsUser.ID;
                            openUserList.Add(openUser);
                        }
                        else
                        {
                            if (buildEn.IsRepeat)
                            {
                                OpenShopUserInfo openUserInfo = new OpenShopUserInfo();
                                openUserInfo.ID = item.ID;
                                openUserInfo.MallID = item.MallID;
                                openUserInfo.OpenCount = 1;
                                var userInfoEn = openuserInfoBiz.UpdateShopUserInfo(entity: openUserInfo);
                                if (userInfoEn != null && userInfoEn.ID > 0)
                                {
                                    var cmsUserName = Montage(shopId: userInfoEn.ID, count: userInfoEn.OpenCount);
                                    if (!userBiz.UserIsExists(cmsUserName))
                                    {
                                        cmsUser.Name = cmsUserName;
                                        userBiz.UserAdd(cmsUser);
                                        openUser.ID = cmsUser.ID;
                                        openUser.UserName = cmsUserName;
                                        openUserList.Add(openUser);
                                    }
                                    else
                                    {
                                        index--;
                                    }
                                }
                                else
                                {
                                    index--;
                                }
                            }
                            else
                            {
                                index--;
                            }
                        }
                    }
                }
                #endregion 
            }
            else
            {
                return Json(new { isSuccess = false, mess = "暂时只能增加单商家用户,请联系管理员" });
            }

            if (openUserList.Count > 0)
            {
                //插入
                openUseBiz.Insert_Batch(list: openUserList);
                return Json(new { isSuccess = true, mess = string.Format("增加帐号:{0}个", index), guid = guid, addCount = index });
            }
            else
            {
                return Json(new { isSuccess = true, mess = "选择的商家都已经添加帐号", addCount = index });
            }
        }

        /* 通过商户增加次数拼接一个用户Name */
        private string Montage(long shopId, int count)
        {
            if (count < 10)
            {
                return shopId + "0" + count;
            }
            else
            {
                return shopId + "" + count;
            }
        }



        #region 开户二维码

        /// <summary>
        /// 下载图片
        /// </summary>
        /// <param name="guid">批次</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserAdd)]
        public ActionResult DownLoadImg(long mallId, long? userId, string guid)
        {
            var findEn = codeBiz.Get();
            if (findEn != null)
            {
                //查询当前商场下未激活的帐号
                var list = new List<OpenUser>();
                //查询正常的
                if ((!userId.HasValue || userId.Value == 0) && string.IsNullOrEmpty(guid))
                {
                    var userList = userBiz.GetMPUserList(mallid: mallId);
                    if (userList != null && userList.Count > 0)
                    {
                        var userIdList = userList.Select(o => o.ID).ToList();
                        list = openUseBiz.GetOpenUserList(mallId: mallId, userList: userIdList);
                    }
                }
                else
                {
                    list = openUseBiz.GetOpenUserList(mallId: mallId, userId: userId, guid: guid);
                }
                if (list != null && list.Count > 0)
                {
                    Random rad = new Random();
                    int radInt = rad.Next(1000, 9999);
                    var img = GetQrCode(findEn.QrString);
                    var directory = Server.MapPath(string.Format("~/codepic/{0}_{1}_{2}", Identity.CMSUser.ID, mallId, radInt));
                    FileUtil.CreateDirectory(directory);
                    foreach (var item in list)
                    {
                        var showName = string.IsNullOrEmpty(item.Name) ? "a" : item.Name.Replace(":", "").Replace("\\", "").Replace("//", "").Replace("|", "").Replace("/", "").Replace(".", "").Replace("&", "").Replace("·", "").Replace("'", "").Replace(" ", "").Replace("-", "").Replace("\r", "").Replace("\n", "");
                        var picName = string.Format("{0}_{1}", showName, item.UserName);
                        var imgPath = string.Format("{0}/{1}.png", directory, picName.ReplaceIllegalChars());
                        try
                        {
                            //图片地址
                            CombinImage(img: img, userName: item.UserName, pwd: item.UserPwd, shopName: showName, saveImagePath: imgPath);
                        }
                        catch (Exception ex)
                        {
                            string errorLog = "";
                            errorLog += string.Format("ID：{0}\r\n用户名：{1}\r\n商家名：{2}\r\n失败原因：{3}\r\n===========================\r\n", item.ID, item.UserName, showName, ex.Message);
                            FileUtil.WriteErrorLog(directory, "导出失败的账户.txt", errorLog);
                        }

                    }
                    string err = "";
                    var zipFileName = string.Format("{0}\\{1}.zip", directory, radInt);
                    Web.Util.Zip.ZipFile(directory, zipFileName, out err);

                    //删除生成的图片
                    foreach (var file in Directory.GetFileSystemEntries(directory))
                    {
                        var lastFix = file.Substring(file.LastIndexOf(".") + 1, 3);
                        if (!lastFix.Equals("zip"))
                        {
                            System.IO.File.Delete(file);
                        }
                    }
                    return File(zipFileName, "application/x-zip-compressed", string.Format("{0}", radInt) + ".zip");
                }
                else
                {
                    return Redirect(string.Format("/Other/IndexError?msgId=2"));
                }
            }
            else
            {
                return Redirect(string.Format("/Other/IndexError?msgId=1"));
            }
        }
        /// <summary>
        /// 通过二维码参数获取二维码
        /// </summary>
        /// <param name="qrString">qrString</param>
        /// <returns></returns>
        public Image GetQrCode(string qrString)
        {
            MemoryStream strem = Mc.Web.Util.QRCode.CreateQrStream(qrString, new System.Drawing.Point(860, 860), ErrorCorrectionLevel.M);
            return Bitmap.FromStream(strem);
        }

        /// <summary>  
        /// Graphics画图
        /// </summary>  
        /// <param name="qrString">二维码</param>
        /// <param name="userName">用户名称</param>
        /// <param name="pwd">密码</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="saveImagePath">保存图片地址</param>
        public void CombinImage(Image img, string userName, string pwd, string shopName, string saveImagePath)
        {
            var path = AppDomain.CurrentDomain.BaseDirectory + "\\assets\\img\\1606X2126.png";
            Image imgBack = System.Drawing.Image.FromFile(path); //相框图            
            Graphics g = Graphics.FromImage(imgBack);
            var str = "商户帐号激活码";
            SolidBrush drawBrush = new SolidBrush(Color.Black);
            Font drawFont = new Font("PingFangSC-Medium", 80, FontStyle.Bold);
            g.DrawString(s: str, font: drawFont, brush: drawBrush, point: new PointF(360, 140));

            str = "请用微信扫码，关注猫管家公众号";
            drawBrush = new SolidBrush(Color.Black);
            drawFont = new Font("PingFangSC-Regular", 62);
            g.DrawString(s: str, font: drawFont, brush: drawBrush, point: new PointF(105, 390));

            str = "按引导三步激活您的帐号";
            g.DrawString(s: str, font: drawFont, brush: drawBrush, point: new PointF(285, 525));
            //var a = 400;

            str = "商户：" + shopName;
            drawFont = new Font("PingFangSC-Regular", 62);
            g.DrawString(s: str, font: drawFont, brush: drawBrush, point: new PointF(400, 1675));

            str = "帐号：" + userName;
            drawFont = new Font("PingFangSC-Regular", 62);
            g.DrawString(s: str, font: drawFont, brush: drawBrush, point: new PointF(400, 1815));

            str = "初始密码：" + pwd;
            drawFont = new Font("PingFangSC-Regular", 62);
            g.DrawString(s: str, font: drawFont, brush: drawBrush, point: new PointF(400, 1955));

            //var aa = 370;

            g.DrawImage(img, 370, 680, 860, 860);
            GC.Collect();
            //saveImagePath = "D:/img/"+ userName+".png";            
            imgBack.Save(saveImagePath, System.Drawing.Imaging.ImageFormat.Png);
            //return imgBack;
        }

        #endregion

        #region 导出开户二维码
        [CheckPermission(PermissionList.CMSUserAdd)]
        public JsonResult CheckCount(long mallId, long? userId)
        {
            var findEn = codeBiz.Get();

            if (findEn != null)
            {
                //查询当前商场下未激活的帐号
                var list = new List<OpenUser>();
                //查询正常的
                if ((!userId.HasValue || userId.Value == 0))
                {
                    var userList = userBiz.GetMPUserList(mallid: mallId);
                    if (userList != null && userList.Count > 0)
                    {
                        var userIdList = userList.Select(o => o.ID).ToList();
                        list = openUseBiz.GetOpenUserList(mallId: mallId, userList: userIdList);
                        if (list == null || list.Count == 0)
                        {
                            return new JsonResult { Data = new { success = false, message = "数据为0，不能生成" } };
                        }
                        else
                        {
                            return new JsonResult { Data = new { success = true } };
                        }
                    }
                    return new JsonResult { Data = new { success = false, message = "未激活的单商户用户为0" } };
                }
                return new JsonResult { Data = new { success = false, message = "无法获取当前登录用户用户" } };
            }
            return new JsonResult { Data = new { success = false, message = "商场无固定二维码信息" } };

        }
        /// <summary>
        /// 导出开户二维码
        /// </summary>
        /// <param name="guid">批次</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMSUserAdd)]
        public void ExpoerOpenUser(long mallId, long? userId, string guid)
        {
            var findEn = codeBiz.Get();
            if (findEn != null)
            {
                //查询当前商场下未激活的帐号
                var list = new List<OpenUser>();
                //查询正常的
                if ((!userId.HasValue || userId.Value == 0) && string.IsNullOrEmpty(guid))
                {
                    var userList = userBiz.GetMPUserList(mallid: mallId);
                    if (userList != null && userList.Count > 0)
                    {
                        var userIdList = userList.Select(o => o.ID).ToList();
                        list = openUseBiz.GetOpenUserList(mallId: mallId, userList: userIdList);
                    }
                }
                else
                {
                    list = openUseBiz.GetOpenUserList(mallId: mallId, userId: userId, guid: guid);
                }
                if (list != null && list.Count > 0)
                {
                    //新增下载中心数据
                    ExportExcel exportexcel = new ExportExcel();
                    exportexcel.UID = Identity.CMSUser.ID;
                    exportexcel.MallID = mallId;
                    exportexcel.ExportExcelType = ExportExcelType.UserQrCode;
                    exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                    exportexcel.ExportInTime = DateTime.Now;
                    exportBiz.Insert(exportexcel);

                    Random rad = new Random();
                    int radInt = rad.Next(1000, 9999);
                    var img = GetQrCode(findEn.QrString);
                    var directory = Server.MapPath(string.Format("~/codepic/{0}_{1}_{2}", Identity.CMSUser.ID, mallId, radInt));
                    FileUtil.CreateDirectory(directory);
                    foreach (var item in list)
                    {
                        var showName = string.IsNullOrEmpty(item.Name) ? "a" : item.Name.Replace(":", "").Replace("\\", "").Replace("//", "").Replace("|", "").Replace("/", "").Replace(".", "").Replace("&", "").Replace("·", "").Replace("'", "").Replace(" ", "").Replace("-", "").Replace("\r", "").Replace("\n", "");
                        var picName = string.Format("{0}_{1}", showName, item.UserName);
                        var imgPath = string.Format("{0}/{1}.png", directory, picName.ReplaceIllegalChars());
                        try
                        {
                            //图片地址
                            CombinImage(img: img, userName: item.UserName, pwd: item.UserPwd, shopName: showName, saveImagePath: imgPath);
                        }
                        catch (Exception ex)
                        {
                            string errorLog = "";
                            errorLog += string.Format("ID：{0}\r\n用户名：{1}\r\n商家名：{2}\r\n失败原因：{3}\r\n===========================\r\n", item.ID, item.UserName, showName, ex.Message);
                            FileUtil.WriteErrorLog(directory, "导出失败的账户.txt", errorLog);
                        }

                    }
                    string err = "";
                    var zipFileName = string.Format("{0}\\{1}.zip", directory, radInt);
                    Web.Util.Zip.ZipFile(directory, zipFileName, out err);

                    #region 上传文件到OSS
                    var ossKey = "UserQrCode";
                    var ossFileName = mallId + "开户二维码" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = WebConfig.UploadBasePath;
                    //if (!uploadUrl.StartsWith("http"))
                    //{
                    //    uploadUrl = HttpContext.Request.Url.Scheme + ":" + uploadUrl;
                    //}
                    //if (!uploadUrl.EndsWith("/"))
                    //{
                    //    uploadUrl = uploadUrl + "/";
                    //}
                    //var uploadResult = Mallcoo.Web.Upload.Util.PubUtil.UpLoadFiles(uploadUrl: uploadUrl + "UpLoadFiles/UpLoadFile", fileName: ossFileName, fileKey: ossKey, filePath: zipFileName);

                    //直接上传oss  不经过upload站点转发
                    //var uploadResult = Mallcoo.Web.Upload.Util.PubUtil.UpLoadFilesToOSS(fileName: ossFileName, fileKey: ossKey, filePath: zipFileName);

                    var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "public", zipFileName, MultiMedia.Upload.Client.FW.Enum.AuthType.MP);

                    if (uploadResult != null)
                    {
                        exportexcel.ExportExcelStatus = ExportExcelStatus.ExportSuccess;
                        exportexcel.Desc = ossFileName;
                        //exportexcel.DownloadUrl = uploadResult.Item2;
                        exportexcel.DownloadUrl = GetDownLoadUrl(uploadResult.Item2, ossFileName);
                        exportBiz.Update(exportexcel);
                    }
                    else
                    {
                        exportexcel.ExportExcelStatus = ExportExcelStatus.Failure;
                        exportBiz.Update(exportexcel);
                    }
                    //删除压缩文件
                    if (System.IO.File.Exists(zipFileName))
                    {
                        System.IO.File.Delete(zipFileName);
                    }
                    //删除生成的图片
                    foreach (var file in Directory.GetFileSystemEntries(directory))
                    {
                        var lastFix = file.Substring(file.LastIndexOf(".") + 1, 3);
                        if (!lastFix.Equals("zip"))
                        {
                            System.IO.File.Delete(file);
                        }
                    }
                    #endregion
                }
            }
        }

        private string GetDownLoadUrl(string fileKey, string fileName)
        {
            if (!fileKey.StartsWith("hppt"))
            {
                return WebConfig.OssBaseUrl + fileKey + "?alias=" + HttpUtility.UrlEncode(fileName);
            }
            else
            {
                return fileKey;
            }
        }
        #endregion

    }
}