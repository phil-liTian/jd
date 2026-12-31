using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel.DTO.Import;
using Mc.OpenPlatform.MP.ContractModel.DTO.ThirdParty;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.Service.Shared;
using Mc.OpenPlatform.MP.Service.ThirdParty;
using Mc.Web.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SharpCompress.Common;
using Microsoft.AspNetCore.Hosting;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    public class ImportController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 第三方商户编号服务
        /// </summary>
        private static ThirdPartyShopCodeService tscService = new ThirdPartyShopCodeService();

        /// <summary>
        /// 标准版公共查询服务
        /// </summary>
        private SPService spService = new SPService();

        /// <summary>
        /// 开发者服务
        /// </summary>
        private DeveloperService deveService = new DeveloperService();
        /// <summary>
        /// 第三方系统类型服务
        /// </summary>
        private ThirdPartySysTypeService tpsysService = new ThirdPartySysTypeService();

        /// <summary>
        /// 文件存储根目录
        /// </summary>
        private string path = "upload";

        #endregion

        #region 把文件流转换为DataTable

        /// <summary>
        /// 把文件流转换为DataTable
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        private async Task<DataTable> ConvertDataTable(IFormFile file)
        {
            string localPath = AppDomain.CurrentDomain.BaseDirectory + path;
            if (Directory.Exists(localPath) == false)
            {
                Directory.CreateDirectory(localPath);
            }
            //生成文件名称
            string fileName = Guid.NewGuid().ToString("N");
            //文件后缀
            string type = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
            //文件存储路径
            string fileSrc = localPath + "/" + fileName + "." + type;
            //保存文件
            using (var stream = new FileStream(fileSrc, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var  _hostingEnvironment=RepositoryContainer.Resolve<IWebHostEnvironment>();
            //读取文件并转换成DataTable
            return Mc.Web.Util.ExcelHelper.ExcelToDataTable(Path.Combine(_hostingEnvironment.ContentRootPath, path, fileName + "." + type), isFirstRowColumn: true);
        }

        #endregion

        #region DataTable替换列名
        private DataTable ColumnsReplace(DataTable dt)
        {
            dt.Columns["商户ID"].ColumnName = "ShopID";
            dt.Columns["商户名称"].ColumnName = "ShopName";
            dt.Columns["第三方类型"].ColumnName = "Type";
            dt.Columns["第三方ID"].ColumnName = "ThirdPartyCode";
            dt.Columns["第三方名称"].ColumnName = "ThirdPartyName";
            dt.Columns["外部ID"].ColumnName = "ExternalID";

            return dt;
        }
        #endregion

        #region 导入第三方商户编号关联

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ImportThirdPartyShopCode(long mallID)
        {
            var file = Request.Form.Files["FileData"];

            path += "/ThirdCode";
            DataTable dt =await ConvertDataTable(file);

            if (dt == null)
            {
                return Json(new { Code = 614, Message = "上传的文件没有数据" });

            }

            var SCodeList = ModelConvertHelper<ThirdPartyShopCodeImport>.ConvertToModel(ColumnsReplace(dt));

            //原始数据数量
            int OriginalCount = SCodeList.Count;
            //文件内【三方ID+外部ID】重复改为报错（计入 errCount），不再静默去重
            int DRQCount = 0;
            //更新数据数量
            int UpdateCount = 0;

            #region 把导入的数据新增到数据库

            //存储错误数据的集合
            List<ThirdPartyShopCodeImport> repeatList = new List<ThirdPartyShopCodeImport>();
            ThirdPartyShopCode tpsc;
            DateTime InsertTime = DateTime.Now;

            //文件内【三方ID+外部ID】判重集合：保留首条，其余报错
            var seenKeys = new HashSet<string>(StringComparer.Ordinal);

            #region 生成批次编号

            Random random = new Random(unchecked((int)DateTime.Now.Ticks));
            string batchNumber = currentUser.ID + InsertTime.ToString("yyyyMMdd") + random.Next();

            #endregion

            foreach (var item in SCodeList)
            {
                item.ExternalID = item.ExternalID.Trim();
                item.ErrorReason = string.Empty;
                if (mallID < 0)
                {
                    item.ErrorReason = "MallID为空,";
                }
                if (string.IsNullOrWhiteSpace(item.ShopID) || !Regex.IsMatch(item.ShopID, "^[0-9]{1,20}$"))
                {
                    item.ErrorReason += "商户ID不合法,";
                }
                else
                {
                    var shopList = await spService.GetShopAll(mallID);
                    var list = shopList.Data.Where(s => s.ID == Convert.ToInt32(item.ShopID));
                    if (list.Count() <= 0)
                    {
                        item.ErrorReason += "当前库中不存在此商户ID,";
                    }
                }
                if (item.Type != "开发者" && item.Type != "平台")
                {
                    item.ErrorReason += "第三方类型不合法,";
                }

                if (string.IsNullOrWhiteSpace(item.ThirdPartyCode))
                {
                    item.ErrorReason += "第三方ID不合法,";
                }
                else
                {
                    if (item.Type == "开发者")
                    {
                        var developerInfoList = await deveService.GetDeveloperInfoPList(mallID);
                        var list = developerInfoList.Data.Where(d => d.ID == Convert.ToInt32(item.ThirdPartyCode));
                        if (list.Count() <= 0)
                        {
                            item.ErrorReason += "当前库中不存在此第三方ID,";
                        }
                    }
                    else
                    {
                        var thirdPartySysTypeList = await tpsysService.GetThirdPartySysTypeAll();
                        var list = thirdPartySysTypeList.Data.Where(d => d.ID == item.ThirdPartyCode);
                        if (list.Count() <= 0)
                        {
                            item.ErrorReason += "当前库中不存在此第三方ID,";
                        }
                    }
                }
                if (string.IsNullOrWhiteSpace(item.ExternalID))
                {
                    item.ErrorReason += "外部ID不合法,";
                }

                if (item.ErrorReason.Length > 0)
                {
                    repeatList.Add(item);
                    continue;
                }

                //文件内【三方ID+外部ID】判重：保留首条，其余报错
                var dedupKey = item.ThirdPartyCode + "|" + item.ExternalID;
                if (seenKeys.Contains(dedupKey))
                {
                    item.ErrorReason = "三方 id+外部 id 重复，请重新导入";
                    repeatList.Add(item);
                    continue;
                }
                seenKeys.Add(dedupKey);

                try
                {
                    tpsc = new ThirdPartyShopCode();
                    tpsc.CreateID = currentUser.ID;
                    tpsc.CreateName = currentUser.Name;
                    tpsc.CreateTime = InsertTime;
                    tpsc.MallID = mallID;
                    tpsc.IsInline = item.Type == "开发者" ? true : false;

                    var existList = new List<GetThirdPartyShopCodeListModel>();

                    if (tpsc.IsInline)
                    {
                        tpsc.DevID = Convert.ToInt32(item.ThirdPartyCode);
                        existList = await tscService.GetListExist(new ContractModel.DTO.ThirdParty.GetThirdPartyShopCodeListParam() { IsInline = "1", DevID = tpsc.DevID, MallID = tpsc.MallID });
                    }
                    else
                    {
                        tpsc.TPSTID = item.ThirdPartyCode;
                        existList = await tscService.GetListExist(new ContractModel.DTO.ThirdParty.GetThirdPartyShopCodeListParam() { IsInline = "2", TPSTID = tpsc.TPSTID, MallID = tpsc.MallID });
                    }

                    tpsc.ShopID = Convert.ToInt32(item.ShopID);
                    tpsc.ThirdPartyCode = item.ExternalID;
                    #region  外部商户ID允许多个
                    #region
                    //if (existList.Where(a => a.ShopID == tpsc.ShopID).Count() > 0)
                    //{
                    //    if (existList.Where(a => a.ShopID == tpsc.ShopID && a.ThirdPartyCode == tpsc.ThirdPartyCode).Count() > 0)
                    //    {
                    //        await tscService.UpdateAllThirdPartyShopCode(new ContractModel.DTO.ThirdParty.GetThirdPartyShopCodeListParam()
                    //        {
                    //            ShopID = tpsc.ShopID,
                    //            IsInline = tpsc.IsInline ? "1" : "2",
                    //            DevID = tpsc.DevID,
                    //            TPSTID = tpsc.TPSTID,
                    //            MallID = tpsc.MallID,
                    //            ThirdPartyCode = tpsc.ThirdPartyCode,
                    //            UpdateID = currentUser.ID,
                    //            UpdateName = currentUser.Name,
                    //            UpdateTime = DateTime.Now
                    //        });
                    //        UpdateCount++;
                    //    }
                    //    else
                    //    {
                    //        if (existList.Where(a => a.ThirdPartyCode == tpsc.ThirdPartyCode).Count() > 0)
                    //        {
                    //            item.ErrorReason = "此开发者的外部ID已关联其他商户。";
                    //            repeatList.Add(item);
                    //            continue;
                    //        }
                    //        else
                    //        {
                    //            await tscService.UpdateAllThirdPartyShopCode(new ContractModel.DTO.ThirdParty.GetThirdPartyShopCodeListParam()
                    //            {
                    //                ShopID = tpsc.ShopID,
                    //                IsInline = tpsc.IsInline ? "1" : "2",
                    //                DevID = tpsc.DevID,
                    //                TPSTID = tpsc.TPSTID,
                    //                MallID = tpsc.MallID,
                    //                ThirdPartyCode = tpsc.ThirdPartyCode,
                    //                UpdateID = currentUser.ID,
                    //                UpdateName = currentUser.Name,
                    //                UpdateTime = DateTime.Now
                    //            });
                    //            UpdateCount++;
                    //        }
                    //    }
                    //}
                    //else if (existList.Where(a => a.ThirdPartyCode == tpsc.ThirdPartyCode).Count() > 0)
                    //{
                    //    item.ErrorReason = "此开发者的外部ID已关联其他商户。";
                    //    repeatList.Add(item);
                    //    continue;
                    //}
                    //else
                    //{
                    //    await tscService.AddThirdPartyShopCode(tpsc);
                    //}
                    #endregion
                    if (existList.Where(a => a.ThirdPartyCode == tpsc.ThirdPartyCode && a.ShopID != tpsc.ShopID).Count() > 0)
                    {
                        item.ErrorReason = "此开发者的外部ID已关联其他商户。";
                        repeatList.Add(item);
                        continue;
                    }
                   
                    if (existList.Where(a => a.ShopID == tpsc.ShopID && a.ThirdPartyCode == tpsc.ThirdPartyCode).Count() > 0)
                    {
                        //await tscService.UpdateAllThirdPartyShopCode(new ContractModel.DTO.ThirdParty.GetThirdPartyShopCodeListParam()
                        //{
                        //    ShopID = tpsc.ShopID,
                        //    IsInline = tpsc.IsInline ? "1" : "2",
                        //    DevID = tpsc.DevID,
                        //    TPSTID = tpsc.TPSTID,
                        //    MallID = tpsc.MallID,
                        //    ThirdPartyCode = tpsc.ThirdPartyCode,
                        //    UpdateID = currentUser.ID,
                        //    UpdateName = currentUser.Name,
                        //    UpdateTime = DateTime.Now
                        //});
                        UpdateCount++;
                    }
                    else
                    {
                        await tscService.AddThirdPartyShopCode(tpsc);
                    }
                    #endregion 

                }
                catch (Exception ex)
                {
                    repeatList.Add(item);
                }
            }
            var storeCount = SCodeList.Count - repeatList.Count;

            var addCount = storeCount - UpdateCount;

            return Json(new { Code = 1, Message = "成功", data = repeatList, ocount = OriginalCount, rpeatCount = DRQCount, errCount = repeatList.Count, suCount = storeCount, addCount = addCount, updateCount = UpdateCount });

            #endregion
        }
        #endregion
    }
}