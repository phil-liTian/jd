using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MultiMedia.Upload.Client.Core.Enum;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.Repository;
using Mc.OpenPlatform.MP.Repository.Shared;
using Mc.OpenPlatform.MP.Repository.ThirdParty;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.MP.TaskService
{
    public class ThirdPartyShopCodeService
    {
        #region 初始化

        /// <summary>
        /// 导出 异步仓储
        /// </summary>
        private ExportTaskRepository uetRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ExportTaskRepository>();
            }
        }
        /// <summary>
        /// 第三方编号 异步仓储
        /// </summary>
        private ThirdPartyShopCodeRepositoryAsync tsRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>();
            }
        }

        /// <summary>
        /// 第三方系统类型-异步仓储
        /// </summary>
        private ThirdPartySysTypeRepositoryAsync tpRepAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartySysTypeRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者-异步仓储
        /// </summary>
        private DeveloperInfoRepositoryAsync drRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryAsync shopRepAsync
        {
            get { return RepositoryContainer.Resolve<ShopRepositoryAsync>(); }
        }


        /// <summary>
        /// 存储目录(相对路径)
        /// </summary>
        private static string SaveRelativePath = string.Empty;

        /// <summary>
        /// 存储目录(绝对路径)
        /// </summary>
        private static string SaveAbsolutePath = string.Empty;

        private static string YaSuoFileName = string.Empty;

        #endregion

        /// <summary>
        /// 导出到云空间
        /// </summary>
        /// <returns></returns>
        internal async Task ExportToOss()
        {
            //查询出排队中的记录导出任务
            var uetList = await uetRepAsync.GetListAsync(p => p.ExportExcelStatus == ExportExcelStatus.Queue && p.ExportExcelType == ExportExcelType.ThirdPartyShopCodeList);

            foreach (var item in uetList)
            {
                //判断查询条件是否存在
                if (string.IsNullOrEmpty(item.FilterExp))
                {
                    item.Desc = "未检测到查询条件";
                    await Failure(item).ConfigureAwait(false);
                    continue;
                }

                //检查此任务是否已经执行过
                if (await CheckExportIn(item.ID))
                {
                    continue;
                }

                //把当前任务状态改为导出中
                await ExportIn(item).ConfigureAwait(false);

                #region 第三方编号导出

                //取得查询条件                        
                var filter1 = new BsonDocumentFilterDefinition<Entity.ThirdPartyShopCode>(QueryDocument.Parse(item.FilterExp));
                //通过查询条件取得数据的总数量
                long count1 = await tsRepAsync.CountAsync(filter: filter1).ConfigureAwait(false);
                //判断是否存在数据
                if (count1 == 0)
                {
                    item.Desc = "当前查询条件下无任何数据";
                    await Failure(item).ConfigureAwait(false);
                    continue;
                }
                //判断数据是否超过啦上限
                if (count1 > ConfigHelper.MaxExportCount)
                {
                    item.Desc = "当前查询条件下得到的数据数量为：[" + count1 + "],已经超出导出数据最大值上限!";
                    await Failure(item).ConfigureAwait(false);
                    continue;
                }
                //取得获取数据的次数
                int PageSize1 = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count1) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

                DateTime nowTime = DateTime.Now;
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,nowTime.Year.ToString(), nowTime.Month.ToString(), nowTime.Day.ToString());
                string pathFile = Path.Combine(path, "TempFile");
                if (!Directory.Exists(pathFile)) Directory.CreateDirectory(pathFile);
                try
                {
                    #region 循环获取并生成Excel

                    for (int i = 0; i < PageSize1; i++)
                    {
                        //获取记录
                        List<Entity.ThirdPartyShopCode> lrList = await tsRepAsync.GetListAsync(filter: filter1, limit: ConfigHelper.SingleQueryCount, skip: i, sort: ThirdPartyShopCodeRepositoryAsync.Sort.Descending(nameof(Entity.ThirdPartyShopCode.UpdateTime))).ConfigureAwait(false);
                        //判断是否存在记录
                        if (lrList == null || lrList.Count == 0)
                        {
                            item.Desc = "当前查询条件下无任何数据";
                            await Failure(item).ConfigureAwait(false);
                            break;
                        }

                        //Excel文件名称
                        var   fileName = "/" + "thirdpartycode"+DateTime.Now.ToString("yyyyMMddHHmmss") + "[" + i + "].xls";

                        //生成DataTable
                        var dataTable =await CardInfoDataTable(lrList);
                        //导出Excel
                        Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, pathFile, fileName);

                    }

                    #endregion


                    #region 上传文件到OSS
                    var uploadUrl = ConfigHelper.UploadBasePath;
                    string fileKey = "ThirdPartyCodeExport/" + item.MallID;
                    var zipFile = YasuoFiles(path, pathFile);
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ConfigHelper.UploadBasePath, fileKey, zipFile, AuthType.Secret);

                    if (uploadResult != null)
                    {
                        item.ExportExcelStatus = ExportExcelStatus.ExportSuccess;
                        item.Desc = string.Empty;
                        item.DownloadUrl = uploadResult.Item2;
                    }
                    else
                    {
                        item.ExportExcelStatus = ExportExcelStatus.Failure;
                    }
                    //删除临时目录
                    Directory.Delete(path, true);
                    if (!string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        throw new Exception(uploadResult.Item1);
                    }
                    #endregion
                    await Success(item);
                }
                catch (Exception ex)
                {
                    item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                    await Failure(item).ConfigureAwait(false);
                }

                #endregion
            }
        }
        private string YasuoFiles(string pathFile, string zipFileDir)
        {
            string zipFile = string.Concat(pathFile, "/", DateTime.Now.ToString("yyyyMMddHHmmssffffff"), ".zip");

            FastZip fz = new FastZip();
            fz.CreateEmptyDirectories = true;
            fz.CreateZip(zipFile, zipFileDir, true, "");
            return zipFile;
        }

        #region 生成记录表DataTable

        /// <summary>
        /// 生成奖券详细记录表DataTable
        /// </summary>
        /// <param name="lrList">导出任务类型</param>
        /// <returns></returns>
        private async Task<DataTable> CardInfoDataTable(List<Entity.ThirdPartyShopCode> infoList)
        {
            DataTable table = new DataTable();

            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("第三方类型", typeof(string));
            table.Columns.Add("第三方ID", typeof(string));
            table.Columns.Add("第三方名称", typeof(string));
            table.Columns.Add("外部ID", typeof(string));
            table.Columns.Add("最后修改", typeof(string));

            //获取第三方系统类型
            var tpList =await tpRepAsync.GetAll();

            //获取开发者
            var drerpList =await drRepAsync.GetDeveloperInfoList();

            foreach (var item in infoList)
            {
                //获取商户集合
                var shopList = shopRepAsync.GetAll(item.MallID).Result.Where(a => a.ID == item.ShopID);

                DataRow row = table.NewRow();
                row["商户ID"] = item.ShopID;
                row["商户名称"] = shopList.Count() > 0 ? shopList.First().Name : "";
                row["第三方类型"] = item.IsInline ? "开发者" : "平台";
                row["第三方ID"] = item.IsInline ? item.DevID.ToString() : item.TPSTID;
                if (item.IsInline)
                {
                    var drpList = drerpList.Where(a => a.ID == item.DevID);
                    row["第三方名称"] = drpList.Count() > 0 ? drpList.First().Name : "";
                }
                else
                {
                    var tList = tpList.Where(a => a.ID == item.TPSTID);
                    row["第三方名称"] = tList.Count() > 0 ? tList.First().Name : "";
                }
                row["外部ID"] = item.ThirdPartyCode;
                row["最后修改"] = item.UpdateTime + "，" + item.UpdateName;
                table.Rows.Add(row);
            }

            return table;
        }

        #endregion


        #region 把任务状态改为失败

        /// <summary>
        /// 把任务状态改为失败
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        private async Task Failure(ExportExcel uet)
        {
            var update = ExportTaskRepository.Update.Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Failure).Set(nameof(ExportExcel.Desc), uet.Desc);
            await uetRepAsync.UpdateOneAsync(p => p.ID == uet.ID, update: update);
        }

        #endregion

        #region 把任务状态改为成功

        /// <summary>
        /// 把任务状态改为成功
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        private async Task Success(ExportExcel uet)
        {
            var update = ExportTaskRepository.Update
                .Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportSuccess)
                .Set(nameof(ExportExcel.Desc), uet.Desc)
                .Set(nameof(ExportExcel.DownloadUrl), uet.DownloadUrl);
            await uetRepAsync.UpdateOneAsync(p => p.ID == uet.ID, update: update);
        }

        #endregion

        #region 把任务状态改为导出中

        /// <summary>
        /// 把任务状态改为导出中
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        private async Task ExportIn(ExportExcel uet)
        {
            var update = ExportTaskRepository.Update
                .Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn)
                .Set(nameof(ExportExcel.ExportInTime), DateTime.Now);
            await uetRepAsync.FindOneAndUpdateAsync(p => p.ID == uet.ID, update: update);
        }

        #endregion

        #region 检查此导出任务是否已经执行

        /// <summary>
        /// 检查此导出任务是否已经执行
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <returns>false :尚未执行 true :已经执行过</returns>
        private async Task<bool> CheckExportIn(long id)
        {
            var data = await uetRepAsync.GetAsync(p => p.ID == id);
            if (data.ExportExcelStatus == ExportExcelStatus.Queue)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        #endregion
    }
}
