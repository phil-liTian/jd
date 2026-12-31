using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.DataEncodation;
using Mc.Custom.Entity.YXCMEGA;
using Mc.Custom.Enum;
using Mc.Custom.Enum.YXC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Models.XTD;
using Mc.Custom.MP.WebSite.Models.YXC;
using Mc.Custom.MP.WebSite.Util;
using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 印象城【漕河泾印象城】
    /// </summary>
    public class YXCController : BaseController<YXCBusiness>
    {

        #region 收集信息

        public async Task<ActionResult> AncillaryInfoList(long mallid)
        {
            ViewBag.MallID = mallid;
            //var setting = await YXCBusiness.GetInfoSetting(mallid);
            //ViewBag.ancillaryInfoSetting = setting;
             return View();
        } 
        /// <summary>
        /// 数据
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AncillaryInfoListView(string jsFunc, long mallid, string cardNo, long? uid, string title, DateTime? TimeStart, DateTime? TimeEnd, int? Status, string Name, string Gender, string Birthday, string Age, string IDNum, string Email, string Education, string Occupation, string Mobile, string CorporateName, string Remark1, string Remark2, string Remark3, string Remark4, string Remark5, int pageIndex = 1, int pageSize = 10)
        {
            var res = await YXCBusiness.GetAncillaryInfoList(mallid, pageIndex, pageSize, cardNo, uid, title, TimeStart, TimeEnd, Status, Name, Gender, Birthday, Age, IDNum, Email, Education, Occupation, Mobile, CorporateName, Remark1, Remark2, Remark3, Remark4, Remark5);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            var setting = await YXCBusiness.GetInfoSetting(mallid);
            ViewBag.ancillaryInfoSetting = setting;
            ViewBag.pager = pager;
            return View(res.Item1);
        }

        /// <summary>
        ///编辑
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AncillaryInfoSettingEdit(long mallID)
        {
            ViewBag.mallcardsetting = new List<InfoFieldsSetting>()
            {
                new InfoFieldsSetting(){
                   Name="Name",
                   ShowName="姓名",
                   Type=InfoFieldsType.Text,
                   PlaceHolder="请输入姓名"
                },
                 new InfoFieldsSetting(){
                   Name="Gender",
                   ShowName="性别",
                   PlaceHolder="请选择性别"
                },
                new InfoFieldsSetting(){
                   Name="Birthday",
                   ShowName="生日",
                   PlaceHolder="请输入生日",
                   Type=InfoFieldsType.Datepicker
                },
                new InfoFieldsSetting(){
                   Name="Age",
                   PlaceHolder="请输入年龄",
                   ShowName="年龄",
                },
                new InfoFieldsSetting(){
                   Name="IDNum",
                   ShowName="身份证",
                   Type=InfoFieldsType.Text,
                   PlaceHolder="请输入身份证号",
                },
                new InfoFieldsSetting(){
                   Name="Email",
                   ShowName="邮箱",
                   Type=InfoFieldsType.Text,
                   PlaceHolder="请输入邮箱",
                },
                new InfoFieldsSetting(){
                   Name="Education",
                   ShowName="学历",
                   Type=InfoFieldsType.Text,
                   PlaceHolder="请输入学历",
                },
                  new InfoFieldsSetting(){
                   Name="Occupation",
                   ShowName="职业",
                   Type=InfoFieldsType.Text,
                   PlaceHolder="请输入职业",
                },
                  new InfoFieldsSetting(){
                   Name="Mobile",
                   ShowName="手机号码",
                    Type=InfoFieldsType.Text,
                   PlaceHolder="请输入手机号码",
                },
                  new InfoFieldsSetting(){
                   Name="CorporateName",
                   ShowName="公司名称",
                   Type=InfoFieldsType.Text,
                   PlaceHolder="请输入公司名称",
                } ,
                new InfoFieldsSetting(){
                   Name="Remark1",
                   ShowName="备用字段1",
                   PlaceHolder="请输入备用字段1",
                },new InfoFieldsSetting(){
                   Name="Remark2",
                   ShowName="备用字段2",
                   PlaceHolder="请输入备用字段2",
                },new InfoFieldsSetting(){
                   Name="Remark3",
                   ShowName="备用字段3",
                    PlaceHolder="请输入备用字段3",
                },new InfoFieldsSetting(){
                   Name="Remark4",
                   ShowName="备用字段4",
                   PlaceHolder="请输入备用字段4",
                },new InfoFieldsSetting(){
                   Name="Remark5",
                   ShowName="备用字段5",
                   PlaceHolder="请输入备用字段5",
                }
            };
            var setting = await YXCBusiness.GetInfoSetting(mallID);
            if (setting != null && setting.IsAddTag && setting.MemberTagID > 0)
            {
                var mallMemberTags = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagListAsync(new ClientUser.Service.ContractModel.GetMemberTagListRequest
                {
                    MallID = mallID,
                });

                if (mallMemberTags.Code == 1 && mallMemberTags.Data != null && mallMemberTags.Data.Count > 0)
                {
                    var selectMemberTag = mallMemberTags.Data.Where(x => x.ID == setting.MemberTagID)?.FirstOrDefault();
                    if (selectMemberTag != null)
                    {

                        setting.MemberTagName = selectMemberTag.TagName;
                    }
                }
            }
            else
            {
                setting = new YXCAncillaryInfoSetting();
            }
            return View(setting);
        }

        /// <summary>
        /// 保存编辑
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> doAncillaryInfoSettingEdit(YXCAncillaryInfoSetting model)
        {
            var setting = await YXCBusiness.GetInfoSetting(model.MallID);
            if (setting == null)
            { //新增

                model.UpdateTime = DateTime.Now;
                model.Updator = Identity.CMSUser.Name;
                model.UpdatorID = Identity.CMSUser.ID;
                model.CreateTime = DateTime.Now;
                model.Creator = Identity.CMSUser.Name;
                model.CreatorID = Identity.CMSUser.ID;
            }
            else
            {
                model.CreateTime = setting.CreateTime;
                model.Creator = setting.Creator;
                model.CreatorID = setting.CreatorID;
                model.UpdateTime = DateTime.Now;
                model.Updator = Identity.CMSUser.Name;
                model.UpdatorID = Identity.CMSUser.ID;
                model.IsDel = setting.IsDel;
            }
            await YXCBusiness.EditInfoSetting(model);
            return Json(new { success = true, err = "操作成功" });
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="jsFunc"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExportAncillaryInfoList(long MallID, string CardNo, string Title, long? UID, DateTime? TimeStart, DateTime? TimeEnd, int? Status, string Name, string Gender, string Birthday, string Age, string IDNum, string Email, string Education, string Occupation, string Mobile, string CorporateName, string Remark1, string Remark2, string Remark3, string Remark4, string Remark5)
        {
            #region 直接下载
            try
            {
                var listRes = await YXCBusiness.GetAncillaryInfoList(MallID, 0, 0, CardNo, UID, Title, TimeStart, TimeEnd, Status, Name, Gender, Birthday, Age, IDNum, Email, Education, Occupation, Mobile, CorporateName, Remark1, Remark2, Remark3, Remark4, Remark5);

                using (var stream = new ExportUtil().Export(GetAncillaryInfoDataTable(listRes.Item1)))
                {
                    var fileName = string.Format("用户信息收集记录{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        public DataTable GetAncillaryInfoDataTable(List<YXCAncillaryInfo> list)
        {

            DataTable dt = new DataTable();

            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("是否打标签", typeof(string));
            dt.Columns.Add("标签ID", typeof(string));
            dt.Columns.Add("标签名称", typeof(string));
            dt.Columns.Add("标签状态", typeof(string));
            dt.Columns.Add("CRM卡属性", typeof(string));
            dt.Columns.Add("卡属性状态", typeof(string));
            dt.Columns.Add("页面标题", typeof(string));
            dt.Columns.Add("提交时间", typeof(string));
            dt.Columns.Add("姓名", typeof(string));
            dt.Columns.Add("性别", typeof(string));
            dt.Columns.Add("生日", typeof(string));
            dt.Columns.Add("年龄", typeof(string));
            dt.Columns.Add("身份证", typeof(string));
            dt.Columns.Add("邮箱", typeof(string));
            dt.Columns.Add("学历", typeof(string));
            dt.Columns.Add("职业", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("公司名称", typeof(string));
            dt.Columns.Add("备用字段1", typeof(string));
            dt.Columns.Add("备用字段2", typeof(string));
            dt.Columns.Add("备用字段3", typeof(string));
            dt.Columns.Add("备用字段4", typeof(string));
            dt.Columns.Add("备用字段5", typeof(string));
            if (list != null)
            {
                foreach (var item in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["用户ID"] = item.UID;
                    dr["会员卡号"] = item.CardNo;
                    dr["是否打标签"] = item.IsAddTag ? "是" : "否";
                    dr["标签ID"] = item.MemberTagID.HasValue ? item.MemberTagID.Value.ToString() : "";
                    dr["标签名称"] = item.MemberTagName;
                    dr["标签状态"] = item.IsAddTag ? (item.MemberTagState == 1 ? "会员打标签成功" : (item.MemberTagState == -1 ? "标签已删除" : "会员打标签失败")) : "";
                    dr["CRM卡属性"] = item.CRMTagID.HasValue ? item.CRMTagID.Value.ToString() : "";
                    dr["卡属性状态"] = item.IsAddTag ? (item.CRMTagState == 1 ? "CRM卡属性修改成功" : (item.MemberTagState == -1 ? "已取消" : "CRM卡属性修改失败")) : "";
                    dr["页面标题"] = item.Title;
                    dr["提交时间"] = item.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    dr["姓名"] = item.Name;
                    dr["性别"] = item.Gender;
                    dr["生日"] = item.Birthday;
                    dr["年龄"] = item.Age;
                    dr["身份证"] = item.IDNum;
                    dr["邮箱"] = item.Email;
                    dr["学历"] = item.Education;
                    dr["职业"] = item.Occupation;
                    dr["手机号"] = item.Mobile;
                    dr["公司名称"] = item.CorporateName;
                    dr["备用字段1"] = item.Remark1;
                    dr["备用字段2"] = item.Remark2;
                    dr["备用字段3"] = item.Remark3;
                    dr["备用字段4"] = item.Remark4;
                    dr["备用字段5"] = item.Remark5;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        /// <summary>
        /// log
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetAncillaryInfoLog(long mallId, long id)
        {
            var order = await YXCBusiness.GetAncillaryInfo(mallId, id);
            var result = JsonConvert.SerializeObject(new { success = true, data = order.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }

        public async Task<ActionResult> ChangeAncillaryInfoTagState(long id, int state)
        {
            var result = await baseBusiness.ChangeAncillaryInfoTagState(id, state);
            return Json(new { success = result.Item1, err = result.Item2 });


        }

        #endregion


        #region 业主认证
        /// <summary>
        /// 业主会员列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult OwnerMemberList(long mallId)
        {
            return View();
        }
        /// <summary>
        /// 业主会员列表视图
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> OwnerMemberListView(long mallId, string Mobile, string FullName, string CompanyName, string TagName, string CRMTagName, string jsFunc, DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10
          )
        {
            var tuple = await baseBusiness.GetYXCOwnerMemberList(mallId, Mobile, FullName, CompanyName, TagName, CRMTagName, pageIndex, pageSize
            , StartTime, EndTime);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }
        /// <summary>
        /// 导入业主
        /// </summary>
        /// <param name="file"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> ImportOwnerMember(HttpPostedFileBase file, long mallid)
        {
            string UploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
            #region 上传文件到oss并插入到导入记录表
            if (Request.Files.Count == 0)
            {
                return Json(new { success = false, Message = "请先选择文件" });
            }
            var fileName = file.FileName;
            var basePath = Server.MapPath("~/Temp/YXCOwnerMemberFile/");
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }
            var path = basePath + "//" + fileName;
            using (MemoryStream stream = new MemoryStream(StreamToBytes(file.InputStream)))
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    stream.WriteTo(fileStream);
                }
            }
            var Upload = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadUrl, "public", path);
            if (!string.IsNullOrWhiteSpace(Upload.Item1))
            {
                Directory.Delete(basePath, true);  //删除临时文件
                return Json(new { success = false, Message = "上传文件失败" + Upload.Item1 });
            }
            Directory.Delete(basePath, true);  //删除临时文件
            var url = Upload.Item2 + "?alias=" + HttpUtility.UrlEncode(fileName);
            var recordId = await baseBusiness.InsertYXCOwnerImportRecord(mallid, url);
            if (recordId <= 0)
            {
                return Json(new { success = false, Message = "保存文件失败" });
            }
            #endregion
            #region 处理表格
            DataTable dt = ExcelUtil.ExcelToDataTable(file.InputStream, "Sheet1", true);
            var result = await baseBusiness.ImportOwnerMember(mallid, dt, recordId);
            new Task(async () =>
            {

                if (result.Item1)
                {
                    try
                    {
                        basePath = Server.MapPath("~/Temp/YXCOwnerMemberFileResult/");
                        if (!Directory.Exists(basePath))
                        {
                            Directory.CreateDirectory(basePath);
                        }
                        path = basePath + "//" + $"{fileName}";
                        using (MemoryStream stream = new ExportUtil().Export(result.Item2))
                        {

                            using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                            {
                                var arry = stream.ToArray();
                                fileStream.Write(arry, 0, arry.Length);
                            }
                        }

                        Upload = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadUrl, "public", path);
                        if (string.IsNullOrWhiteSpace(Upload.Item1))
                        {
                            url = Upload.Item2 + "?alias=" + HttpUtility.UrlEncode(fileName);

                        }
                        Directory.Delete(basePath, true);  //删除临时文件
                        await baseBusiness.UploadYXCOwnerImportRecord(new YXCOwnerImportRecord()
                        {
                            ID = recordId,
                            Status = OwnerImportStatus.Finish,
                            ResultFileUrl = url,
                            Remarks = ""
                        });
                    }
                    catch (Exception ex)
                    {

                        await baseBusiness.UploadYXCOwnerImportRecord(new YXCOwnerImportRecord()
                        {
                            ID = recordId,
                            Status = OwnerImportStatus.Finish,
                            ResultFileUrl = "",
                            Remarks = $"处理返回文件失败：{ex.Message}"
                        });
                    }

                }
            }).Start();
            if (result.Item3.Count > 0)
            {
                using (var stream = ExportUtil.Export(result.Item3))
                {
                    var resultfileName = string.Format("业主会员导入错误{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    var base64Str = Convert.ToBase64String(stream.ToArray());
                    return JsonResult(new { success = false, errData = base64Str, sumCount=result.Item4, failCount=result.Item5, successCount=result.Item6, fileName= resultfileName });
                }
            }
            #endregion
            return Json(new { success = true, Message = "上传文件成功" });
        }

        /// <summary>
        /// StreamToBytes
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        private byte[] StreamToBytes(System.IO.Stream stream)
        {
            byte[] bytes = new byte[stream.Length];
            stream.Read(bytes, 0, bytes.Length);
            // 设置当前流的位置为流的开始
            stream.Seek(0, SeekOrigin.Begin);
            return bytes;
        }

        #region 操作日志
        [HttpPost]
        public async Task<ActionResult> OperationLog(long mallId, long Id = 0)
        {
            var coupon = await baseBusiness.GetOwnerMember(Id);
            if (coupon == null)
            {
                return Json(new { success = false, err = "券投放规则不存在" });
            }

            var result = JsonConvert.SerializeObject(new { success = true, data = coupon.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }
        #endregion
        /// <summary>
        /// 变更标签状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> changeTagState(long mallId,long id) 
        {
            var result = await baseBusiness.changeTagState(mallId, id);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 删除标签
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> deleteTagState(long mallId, long id)
        {
            var result = await baseBusiness.deleteTagState(mallId, id);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 重新创建会员
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> createOwnerMember(long mallId, long id)
        {
            var result = await baseBusiness.createOwnerMember(mallId, id);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        /// <summary>
        /// 导出业主会员
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> exportOwnerMember(long mallId, string Mobile, string FullName, string CompanyName, string TagName, string CRMTagName, DateTime? StartTime, DateTime? EndTime) {
            var list = await baseBusiness.GetYXCOwnerMemberList(mallId, Mobile, FullName, CompanyName, TagName, CRMTagName
            , StartTime, EndTime);
            try
            {
                using (var stream = ExportUtil.Export(list.Select(item => new OwnerMemberModel()
                {
                    Mobile = item.Mobile,
                    FullName = item.FullName,
                    CompanyName = item.CompanyName,
                    TagName = $"{item.TagName}【{item.TagID}】",
                    CRMTagName = $"{item.CRMTagName}【{item.CRMTagID}】",
                    MemberCreateStatusName = item.MemberCreateStatus.GetDesc(),
                    CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Creator = item.Creator,
                    TagStatusName = item.TagStatus.GetDesc(),
                    CRMTagStatusName = item.CRMTagStatus.GetDesc(),
                }).ToList()))
                {
                    var fileName = string.Format("业主会员{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    return File(stream.ToArray(), "application/vnd.ms-excel", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }
        #endregion

        #region 漕河泾 黑卡 
        /// <summary>
        /// 黑卡活动配置 列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult BlackCardConfigList(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }
        /// <summary>
        /// 黑卡活动配置 列表视图
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> BlackCardConfigListView(long mallID, string Name, int? Status, string jsFunc, DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10
          )
        {
            var tuple = await baseBusiness.GetBlackCardConfigList(mallID, pageIndex, pageSize, Name, Status, StartTime, EndTime);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }

        /// <summary>
        /// 黑卡活动二维码 导出记录 列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ActionResult BlackCardRecordList(long mallId, long? configId)
        {
            ViewBag.MallID = mallId;
            ViewBag.ConfigID = configId;
            return View();
        }
        /// <summary>
        /// 黑卡活动二维码 导出记录 列表视图
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> BlackCardRecordListView(long mallID, long? configId, int? isUse, string mobile, string jsFunc, DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10
          )
        {
            var tuple = await baseBusiness.GetBlackCardRecordList(mallID, configId, isUse, pageIndex, pageSize, mobile, StartTime, EndTime);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);
        }
        #region 查看二维码
        public FileContentResult QrCode(string qr, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            qr = HttpUtility.UrlDecode(qr);
            Point? point = new Point(w, h);

            int qrCodeWidth = point.HasValue ? point.Value.X : 110;
            QrEncoder qrEncoder = new QrEncoder(l);
            QrCode qrCode = new QrCode();
            qrEncoder.TryEncode(qr, out qrCode);

            Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
                new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

            MemoryStream strem = new MemoryStream();

            if (point.HasValue)
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem, point.Value);
            }
            else
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem);
            }

            return File(strem.ToArray(), "image/png");
        }
        #endregion

        /// <summary>
        /// 扫黑卡活动配置 列表 - 修改状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> BlackCardConfigChangeStatus(long MallID, long ID, int Status)
        {
            if (!CheckMallPermission(MallID))
            {
                throw new Models.Exceptions.MallPermissionException();
            }
            if (ID > 0)
            {
                var entity = await YXCBusiness.GetBlackCardConfig(MallID, ID);
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                entity.UpdateTime = DateTime.Now;
                entity.Status = (BasicStatus)Status;
                await YXCBusiness.UpdateBlackCardConfig(entity);
                return Json(new { success = true, err = "操作成功" });
            }
            return Json(new { success = false, err = "参数错误" });
        }

        #region 更新 二维码 投放数量
        //[HttpPost]
        public async Task<ActionResult> UpdateExportedNum(long MallID, long ConfigID, int ExportedNum)
        {
            if (MallID > 0 && ConfigID > 0)
            {
                //创建对应名额的空领取记录
                var vCodeDic = await BuildBlackCardRecordByConfig(MallID, ConfigID, ExportedNum);
                if (vCodeDic.Values == null || vCodeDic.Values.Count <= 0 )
                {
                    return File(new byte[0] { }, "text/plan", "导出失败.txt");
                }
                //保存到数据库
                await YXCBusiness.SaveBlackCardRecordListAsync(vCodeDic.Values);

                //修改 导出数量
                var config = await YXCBusiness.GetBlackCardConfig(MallID, ConfigID);
                if (config == null)
                {
                    return File(new byte[0] { }, "text/plan", "导出失败.txt");
                }
                config.ExportedNum += ExportedNum;
                config.UpdateTime = DateTime.Now;
                config.Updator = Identity.CMSUser.Updator;
                config.UpdatorID = Identity.CMSUser.UpdatorID;

                await YXCBusiness.UpdateBlackCardConfig(config);

                if (vCodeDic.Values != null && vCodeDic.Values.Count > 0)
                {
                    var mhost = WebConfig.SiteDomain_CustomM;
                    string tempDir = Server.MapPath("~/Temp/YXC/");
                    string fileName = $"特邀黑卡活动ID_{config.ID}_{DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.zip";

                    var zipResult = ZIPQRCreate.ZipQRCodes(Server, MallID, vCodeDic.Values.Select(x => new ZIPQRCreate.QR()
                    {
                        QrName = $"二维码ID_{x.ID.ToString()}",
                        QrValue = $"{mhost}{MallID}/YXC/QRActivity?QRData={x.VCode}"
                    }).ToList(), fileName, Server.MapPath("~/Temp/YXC/"));

                    if (zipResult.Key == true)
                    {
                        return File(zipResult.Value, "application/x-zip-compressed", fileName);
                    }
                    else
                    {
                        return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                    }

                }


            }
            return File(new byte[0] { }, "text/plan", "导出失败.txt");

        }

        /// <summary>
        /// 生成空领取记录
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private async Task<Dictionary<string, YXCBlackCardRecord>> BuildBlackCardRecordByConfig(long MallID, long ConfigID, int ExportedNum)
        {
            Dictionary<string, YXCBlackCardRecord> vCodeDic = new Dictionary<string, YXCBlackCardRecord>();
            if (ExportedNum > 0)
            {
                var salts = GetSalts(ExportedNum, 8);
                var vcodes = GetSalts(ExportedNum, 8);
                for (int i = 0; i < ExportedNum; i++)
                {
                    var salt = salts[i];
                    var vcode = vcodes[i];

                    var vCodeData = $"{ConfigID}_{vcode}_{salt}";

                    if (vCodeDic.ContainsKey(vcode))
                    {
                        //如果存在重复值则重试
                        i--;
                        continue;
                    }
                    vCodeDic.Add(vcode, new YXCBlackCardRecord()
                    {
                        ConfigID = ConfigID,
                        MallID = MallID,
                        VCode = vcode,
                        Salt1 = salt,
                        CreateTime = DateTime.Now,
                        Creator = Identity.CMSUser.Creator,
                        CreatorID = Identity.CMSUser.CreatorID,
                    });
                }
            }
            return vCodeDic;
        }
        private List<string> GetSalts(int num, int length)
        {
            var results = new List<string>();
            char[] dic = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            StringBuilder sb = new StringBuilder();

            for (int _i = 0; _i < num; _i++)
            {
                byte[] data = new byte[8];
                int max = dic.Length - 1;
                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(data);
                    int rnd = (int)Math.Round(Math.Abs(BitConverter.ToInt64(data, 0)) / (decimal)long.MaxValue * max, 0);
                    sb.Append(dic[rnd]);
                }
                results.Add(sb.ToString());
                sb.Clear();
            }

            return results;
        }

        /// <summary>
        /// 导出二维码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="configId"></param>
        /// <param name="isUse"></param>
        /// <returns></returns>
        public async Task<ActionResult> BlackCardRecordExportZip(long mallID, long? configId, int? useState)
        {
            if (mallID < 1 || configId.HasValue == false || configId.Value < 1)
            {
                return File(new byte[0] { }, "text/plan", "导出失败.txt");
            }
            var config = await YXCBusiness.GetBlackCardConfig(mallID, configId.Value);
            if (config == null)
            {
                return File(new byte[0] { }, "text/plan", "导出失败.txt");
            }
            bool isUse = false; 
            if (useState.HasValue && useState.Value == 1)
            {
                isUse = true;
            }
            //获取二维码数据
            var allRecords = await YXCBusiness.GetBlackCardRecordListAsync(mallID, configId, isUse);
            if (allRecords != null && allRecords.Count > 0)
            {
                var mhost = WebConfig.SiteDomain_CustomM;
                //二维码链接拼接
                var allRecordDic = allRecords.ToDictionary(o => $"{config.Name}_{o.ID.ToString()}", o => $"{mhost}{mallID}/YXC/QRActivity?QRData={o.VCode}");

                string tempDir = Server.MapPath("~/Temp/YXC/");
                string fileName = $"特邀黑卡活动ID_{config.ID}_{DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.zip";

                var zipResult = ZIPQRCreate.ZipQRCodes(Server, mallID, allRecords.Select(x => new ZIPQRCreate.QR()
                {
                    QrName = $"二维码ID_{x.ID.ToString()}",
                    QrValue = $"{mhost}{mallID}/YXC/QRActivity?QRData={x.VCode}"
                }).ToList(), fileName, Server.MapPath("~/Temp/YXC/"));

                if (zipResult.Key == true)
                {
                    return File(zipResult.Value, "application/x-zip-compressed", fileName);
                }
                else
                {
                    return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                }

            }

            return File(new byte[0] { }, "text/plan", "导出失败.txt");
        }

        public async Task<ActionResult> ExportZip(long mallID, long? configId, int? isUse, string mobile, string jsFunc, DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10
          )
        {
            //获取二维码数据
            var tuple = await baseBusiness.GetBlackCardRecordList(mallID, configId, isUse, 0, pageSize, mobile, StartTime, EndTime);
            
            var allRecords = tuple.Item1;
            if (allRecords != null && allRecords.Count > 0)
            {
                var mhost = WebConfig.SiteDomain_CustomM;
                string tempDir = Server.MapPath("~/Temp/YXC/");

                string fileName = $"特邀黑卡活动ID_{(configId.HasValue?configId.Value.ToString():"")}_{DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.zip";

                var zipResult = ZIPQRCreate.ZipQRCodes(Server, mallID, allRecords.Select(x => new ZIPQRCreate.QR()
                {
                    QrName = $"二维码ID_{x.ID.ToString()}",
                    QrValue = $"{mhost}{mallID}/YXC/QRActivity?QRData={x.VCode}"
                }).ToList(), fileName, Server.MapPath("~/Temp/YXC/"));

                if (zipResult.Key == true)
                {
                    return File(zipResult.Value, "application/x-zip-compressed", fileName);
                }
                else
                {
                    return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                }
            }

            return File(new byte[0] { }, "text/plan", "导出失败.txt");
        }



        #endregion

        #region 导出记录表 Excel

        public async Task<ActionResult> ExportBlackCardRecordListtExcel(long mallID, long? configId, int? isUse, string mobile, string jsFunc, DateTime? StartTime, DateTime? EndTime, int pageIndex = 0, int pageSize = 10
          )
        {

            #region 直接下载
            try
            {
                var tuple = await baseBusiness.GetBlackCardRecordList(mallID, configId, isUse, pageIndex, pageSize, mobile, StartTime, EndTime);
                using (var stream = new ExportUtil().Export(GetExchangeBlackCardRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("特邀黑卡活动参与记录 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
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
        /// 导出信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetExchangeBlackCardRecordDataTable(List<YXCBlackCardRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("编号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("是否已领取", typeof(string));
            dt.Columns.Add("领取时间", typeof(string));

            if (list != null)
            {
                foreach (var consume in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["编号"] = consume.ID;
                    dr["手机号"] = consume.Mobile;
                    dr["会员卡号"] = consume.CardNo;
                    dr["是否已领取"] = consume.IsUse?"已领取":"未领取";
                    dr["领取时间"] = consume.RewardTime.HasValue?consume.RewardTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion

        /// <summary>
        /// 黑卡活动配置编辑页
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> BlackCardConfigEdit(long mallID, long? id)
        {
            ViewBag.MallID = mallID;
            if (id.HasValue)
            {
                var setting = await YXCBusiness.GetBlackCardConfig(mallID, id.Value);
                if (setting == null)
                {
                    setting = new YXCBlackCardConfig();
                }
                return View(setting);
            }

            return View(new YXCBlackCardConfig());
        }

        /// <summary>
        /// 保存编辑
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> SaveBlackCardConfig(YXCBlackCardConfig model)
        {
            var setting = await YXCBusiness.GetBlackCardConfig(model.MallID, model.ID);
            if (setting == null)
            { //新增
                model.UpdateTime = DateTime.Now;
                //model.Updator = Identity.CMSUser.Name;
                //model.UpdatorID = Identity.CMSUser.ID;
                model.CreateTime = DateTime.Now;
                model.Creator = Identity.CMSUser.Name;
                model.CreatorID = Identity.CMSUser.ID;
            }
            else
            {
                model.UpdateTime = DateTime.Now;
                model.Updator = Identity.CMSUser.Name;
                model.UpdatorID = Identity.CMSUser.ID;
                model.Status = setting.Status;
                model.ExportedNum = setting.ExportedNum;
            }
            await YXCBusiness.UpdateBlackCardConfig(model);
            return Json(new { success = true, err = "操作成功" });
        }
        #endregion


    }
}