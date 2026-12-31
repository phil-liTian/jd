using Mc.Custom.Entity.ShopComment;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ShopCommentController : BaseController
    {

        //[CheckPermission(PermissionList.QROpenMallCardList)]
        public ActionResult List(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        //[CheckPermission(PermissionList.QROpenMallCardList)]
        public async Task<ActionResult> ListView(long mallID, long? shopID, string shopName, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            var tuple = await ShopCommentBusiness.GetCommentList(mallID, shopID, shopName, pageIndex, pageSize );
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item1, jsFunc + "({0})");
            return View(tuple.Item2);

        }

        public async Task<ActionResult> AddComment(long mallID, long? commentID)
        {
            ViewBag.MallID = mallID;

            var mallShop = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest
            {
                MallID = mallID,
            });
            if (mallShop.Code == 1)
            {
                ViewBag.MallShopList = Mc.Util.ModelConverter.ConvertObject<List<Mall.Service.ContractModel.ShopInfoModel>, List<ShopInfo>>(mallShop.Data);
                //ViewBag.MallShopList = mallShop.Data.ToDictionary(o => o.ShopID, p => p.ShopName);
            }

            if (commentID.HasValue)
            {
                var comment = await ShopCommentBusiness.GetCommentByID(mallID, commentID.Value);

                if (ViewBag.MallShopList != null)
                {
                    foreach (ShopInfo item in ViewBag.MallShopList)
                    {
                        if (comment.ShopName != null && comment.ShopName != "" && comment.ShopID == item.ShopID)
                        {
                            comment.Photo = item.Photo;
                        }
                   }
                }

                return View(comment);
            }
            else
            {
                return View(new ShopComment());
            }
        }


        /// <summary>
        /// 保存内容
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveComment(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.ShopComment.ShopComment>(postData);
                if (sumbited.ID > 0)
                {
                    var comment = await ShopCommentBusiness.GetCommentByID(sumbited.MallID,sumbited.ID);
                    comment.Content = sumbited.Content;
                    comment.ShopID = sumbited.ShopID;
                    comment.ShopName = sumbited.ShopName;
                    comment.UserAvatar = sumbited.UserAvatar;
                    comment.UpdateTime = DateTime.Now;
                    comment.Updator = Identity.CMSUser.Name;
                    comment.UpdatorID = Identity.CMSUser.ID;

                    await ShopCommentBusiness.Update(comment);
                }
                else
                {
                    var comment = await ShopCommentBusiness.GetCommentByShopID(sumbited.MallID, sumbited.ShopID);
                    if (comment != null)
                    {
                        comment.Content = sumbited.Content;
                        comment.ShopName = sumbited.ShopName;
                        comment.UserAvatar = sumbited.UserAvatar;
                        comment.UpdateTime = DateTime.Now;
                        comment.Updator = Identity.CMSUser.Name;
                        comment.UpdatorID = Identity.CMSUser.ID;
                        await ShopCommentBusiness.Update(comment);
                    }
                    else
                    {
                        sumbited.Creator = Identity.CMSUser.Name;
                        sumbited.CreatorID = Identity.CMSUser.ID;
                        sumbited.CreateTime = DateTime.Now;
                        sumbited.UpdateTime = DateTime.Now;
                        await ShopCommentBusiness.Insert(sumbited);
                    }


                }

                return Json(new { success = true, aid = sumbited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        /// <summary>
        /// 删除评论
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [HttpPost]
        public async Task<JsonResult> DeleteComment(long mallID, long commentID)
        {
            var comment = await ShopCommentBusiness.GetCommentByID(mallID, commentID);
            comment.IsDel = true;
            comment.UpdateTime = DateTime.Now;
            comment.Updator = Identity.CMSUser.Name;
            comment.UpdatorID = Identity.CMSUser.ID;
            await ShopCommentBusiness.Update(comment);

            return Json(new { success = true, aid = commentID });

        }

        [HttpPost]
        //[CheckPermission(PermissionList.QROpenMallCardEdit)]
        public async Task<ActionResult> ImportComment(long mallID)
        {

            if (Request.Files.Count == 1)
            {
                var mallShop = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest
                {
                    MallID = mallID,
                });
                if (mallShop.Code != 1)
                {
                    return Json(new { IsSuccess = false, err = "获取商户列表失败" });
                }

                var upLoadFile = Request.Files[0];
                string fileName = upLoadFile.FileName.ToLower();
                if (fileName.EndsWith(".xls") || fileName.EndsWith(".xlsx"))
                {
                    if (!Directory.Exists(Server.MapPath("~/Temp")))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Temp"));
                    }
                    string file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                    upLoadFile.SaveAs(file);

                    StringBuilder sb = null;
                    StringBuilder sbError = new StringBuilder();
                    int nI = 2;

                    var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "Sheet0", true);
                    if (dt != null)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            sb = new StringBuilder();

                            if (string.IsNullOrEmpty(row[1].ToString()) || string.IsNullOrEmpty(row[2].ToString()) || string.IsNullOrEmpty(row[3].ToString()))
                            {
                                if (string.IsNullOrEmpty(row[1].ToString()))
                                {
                                    sb.AppendFormat("第{0}行的商户评论没填</br>", nI);
                                }
                                if (string.IsNullOrEmpty(row[2].ToString()))
                                {
                                    sb.AppendFormat("第{0}行的用户头像地址没填</br>", nI);
                                }
                                if (string.IsNullOrEmpty(row[3].ToString()))
                                {
                                    sb.AppendFormat("第{0}行的商户名称没填</br>", nI);
                                }
                                sbError.Append(sb);
                                continue;
                            }

                            var excelShopName = row[3].ToString();
                            if (string.IsNullOrEmpty(row[0].ToString()))
                            {
                                var isContains = false;
                                foreach (Mall.Service.ContractModel.ShopInfoModel shopModel in mallShop.Data)
                                {
                                    isContains = true;
                                    if (excelShopName.Contains(shopModel.ShopName))
                                    {
                                        var comment = await ShopCommentBusiness.GetCommentByShopID(mallID, shopModel.ShopID);
                                        if (comment != null)
                                        {
                                            comment.Content = row[1].ToString();
                                            comment.UserAvatar = row[2].ToString();
                                            comment.ShopName = shopModel.ShopName;
                                            comment.UpdateTime = DateTime.Now;
                                            comment.Updator = Identity.CMSUser.Name;
                                            comment.UpdatorID = Identity.CMSUser.ID;
                                            await ShopCommentBusiness.Update(comment);
                                        }
                                        else
                                        {
                                            var sumbited = new ShopComment();
                                            sumbited.Content = row[1].ToString();
                                            sumbited.UserAvatar = row[2].ToString();
                                            sumbited.ShopID = shopModel.ShopID;
                                            sumbited.ShopName = shopModel.ShopName;
                                            sumbited.MallID = mallID;
                                            sumbited.Creator = Identity.CMSUser.Name;
                                            sumbited.CreatorID = Identity.CMSUser.ID;
                                            sumbited.CreateTime = DateTime.Now;
                                            await ShopCommentBusiness.Insert(sumbited);
                                        }
                                    }
                                }
                                if (isContains)
                                {
                                    sb.AppendFormat("第{0}行的商户{1},未匹配到对应商户</br>", nI, excelShopName);
                                    sbError.Append(sb);
                                }

                            } else
                            {
                                var shopid = row[0].ToString();
                                //有 商户 id 更新评论
                                var comment = await ShopCommentBusiness.GetCommentByShopID(mallID, long.Parse(shopid));
                                if (comment != null)
                                {
                                    comment.Content = row[1].ToString();
                                    comment.UserAvatar = row[2].ToString();
                                    comment.UpdateTime = DateTime.Now;
                                    comment.Updator = Identity.CMSUser.Name;
                                    comment.UpdatorID = Identity.CMSUser.ID;
                                    await ShopCommentBusiness.Update(comment);
                                }
                                else
                                {
                                    var sumbited = new ShopComment();
                                    sumbited.Content = row[1].ToString();
                                    sumbited.UserAvatar = row[2].ToString();
                                    sumbited.ShopID = long.Parse(shopid);
                                    sumbited.ShopName = excelShopName;
                                    sumbited.MallID = mallID;
                                    sumbited.Creator = Identity.CMSUser.Name;
                                    sumbited.CreatorID = Identity.CMSUser.ID;
                                    sumbited.CreateTime = DateTime.Now;
                                    await ShopCommentBusiness.Insert(sumbited);
                                }

                            }

                            nI++;
                        }

                        if (System.IO.File.Exists(file))
                        {
                            System.IO.File.Delete(file);
                        }
                        return Json(new { IsSuccess = true, err = sbError.ToString() });

                    }
                    if (System.IO.File.Exists(file))
                    {
                        System.IO.File.Delete(file);
                    }
                    return Json(new { IsSuccess = false, err = "请选择正确的文件" });
                }
                else
                {
                    return Json(new { IsSuccess = false, err = "请选择正确的文件" });
                }
            }
            return Json(new { IsSuccess = false, err = "未选择文件" });

        }



        #region 导出商户评论列表

        /// <summary>
        /// 导出商户评论列表
        /// </summary>
        /// <returns></returns>
        //[HttpPost]
        public async Task<ActionResult> ExportShopCommentByCondition(long mallId, long? shopId, string shopName, int pageIndex = 1, int pageSize = 1000000)
        {
            #region 直接下载
            try
            {
                var listRet = await ShopCommentBusiness.GetCommentList(mallId, shopId, shopName, 0, pageSize);

                using (var stream = new ExportUtil().Export(GetExchangeRecordDataTable(listRet.Item2)))
                {
                    var fileName = string.Format("商户评论列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        /// <summary>
        /// 导出商户评论列表
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetExchangeRecordDataTable(List<ShopComment> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("商户ID", typeof(string));
            dt.Columns.Add("商户评论", typeof(string));
            dt.Columns.Add("用户头像", typeof(string));
            dt.Columns.Add("商户名称", typeof(string));

            if (list != null)
            {
                foreach (var account in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["商户ID"] = account.ShopID;
                    dr["商户评论"] = account.Content;
                    dr["用户头像"] = account.UserAvatar;
                    dr["商户名称"] = account.ShopName;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


        #endregion

    }
}