using Mall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.CMS.Repository.MongoDB.SPMall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Enum;
using ShoppingMall.Entity;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using MongoDB.Driver;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.Web.Util;
using SharpCompress.Archives.Zip;
using SharpCompress.Common;

namespace ShoppingMall.CMS.Business.DownLoad
{
    public class DownLoadBusiness
    {
        #region GetInstance
        private static Lazy<DownLoadBusiness> _lazy = new Lazy<DownLoadBusiness>(() => { return new DownLoadBusiness(); });
        public static DownLoadBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private DownLoadBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// Excel导出任务 - MP后台的下载中心
        /// </summary>
        //private static ExportExcelRepositoryAsync ExportExcelRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<ExportExcelRepositoryAsync>(); }
        //}

        /// <summary>
        /// Excel导出任务异步 - 积分商城自己的下载中心
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRepAsync
        {
            get { return RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>(); }
        }

        /// <summary>
        /// Excel导出任务同步 - 积分商城自己的下载中心
        /// </summary>
        private static DownLoadTaskRepository DownLoadTaskRep
        {
            get { return RepositoryContainer.Resolve<DownLoadTaskRepository>(); }
        }

        #endregion

        /// <summary>
        /// 下载中心列表
        /// </summary>
        /// <param name="search"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<DownLoadDomin> Search(DownLoadReqeust search, CMSUserSModel user)
        {
            Result<DownLoadDomin> result = new Result<DownLoadDomin>()
            {
                Data = new DownLoadDomin()
            };

            try
            {
                if (search.GroupID <= 0)
                {
                    if (search.MallID <= 0 && search.ShopID <= 0)
                    {
                        return result;//异常URL来访问
                    }
                }


                var filterList = new List<FilterDefinition<DownLoadTask>>();
                filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.UID == user.ID));
                if (search.GroupID > 0)
                {
                    filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.GroupID == search.GroupID));
                }
                //if (search.ShopID > 0 && search.ShopID < BusinessConfig.VirtulShopID)
                if (search.ShopID > 0 && search.ShopID != BusinessConfig.VirtulShopID)
                {
                    filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.ShopID == search.ShopID));
                }
                if (search.MallID > 0)
                {
                    filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.MallID == search.MallID));
                }

                if (search.CreateTimeBegin.HasValue)
                {
                    filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.CreateTime >= search.CreateTimeBegin.Value));
                }
                if (search.CreateTimeEnd.HasValue)
                {
                    var time = search.CreateTimeEnd.Value.AddDays(1).AddSeconds(-1);
                    filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.CreateTime <= time));
                }
                if (search.DownLoadStatus.HasValue && search.DownLoadStatus != DownLoadStatus.None)
                {
                    filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.DownLoadStatus == search.DownLoadStatus.Value));
                }
                if (search.DownLoadType.HasValue && search.DownLoadType != DownLoadType.None)
                {
                    filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.DownLoadType == search.DownLoadType.Value));
                }

                var filter = DownLoadTaskRepositoryAsync.Filter.And(filterList);
                var sortBy = DownLoadTaskRepositoryAsync.Sort.Descending(r => r.CreateTime);
                int skipCount = (search.PageIndex - 1) * search.PageSize;

                var entities = DownLoadTaskRep.GetList(filter, null, limit: search.PageSize, skip: skipCount, sort: sortBy);
                if (entities.Count == 0)
                {
                    return result;
                }
                var downLoads = ModelConverter.ConvertObject<List<DownLoadTask>, List<DownLoadItem>>(entities);

                #region 获取商场、商户信息

                Dictionary<long, List<long>> groupByMalls = new Dictionary<long, List<long>>();
                entities.GroupBy(A => A.MallID).ForEach(x =>
                {
                    var shopids = x.Select(s => s.ShopID).Distinct().ToList();
                    groupByMalls.Add(x.Key, shopids);
                });
                List<Mc.Mall.Service.ContractModel.ShopInfoModel> shopInfos = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(groupByMalls);

                var mallIds = entities.Select(x => x.MallID).Distinct().ToList();
                var mallInfos = MallShopBusiness.GetInstance.GetMallListByIDs(mallIds);

                #endregion

                foreach (var downLoad in downLoads)
                {
                    var mallInfo = mallInfos.Data.FirstOrDefault(x => x.ID == downLoad.MallID);

                    var shopInfo = shopInfos.FirstOrDefault(x => x.MallID == downLoad.MallID && x.ShopID == downLoad.ShopID);

                    if (mallInfo != null)
                    {
                        downLoad.MallName = mallInfo.Name;
                    }
                    if (shopInfo != null)
                    {
                        downLoad.ShopName = shopInfo.ShopName;
                    }

                }

                result.Data.DownLoads = downLoads;
                result.Data.Count = DownLoadTaskRep.GetList(filter).Count;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }


        #region 导出方法

        ///// <summary>
        ///// 创建一条下载任务 - MP后台的下载中心
        ///// </summary>
        ///// <param name="mallID">shangchangID</param>
        ///// <param name="userID">用户ID</param>
        ///// <param name="exportExcelType">导出类别</param>
        ///// <returns></returns>
        //public async Task<ExportExcel> CreateExportTask(long mallID, long userID, ExportExcelType exportExcelType)
        //{
        //    ExportExcel exportExcel = new ExportExcel()
        //    {
        //        CreateTime = DateTime.Now,
        //        ExportExcelStatus = ExportExcelStatus.ExportIn,
        //        ExportExcelType = exportExcelType,
        //        ExportInTime = DateTime.Now,
        //        MallID = mallID,
        //        UID = userID,
        //    };

        //    await ExportExcelRepAsync.CreateExportTask(exportExcel);

        //    return exportExcel;
        //}



        #region 查询当前用户当前条件是否在限定时间内再次使用

        /// <summary>
        /// 查询当前用户当前条件是否在限定时间内再次使用
        /// </summary>
        /// <param name="userID">用户</param>
        /// <param name="filterExp">条件</param>
        /// <param name="minute">时间</param>
        /// <returns></returns>
        public async Task<bool> GetByTimeSlot(long userID, string filterExp, int minute, DownLoadType downLoadType)
        {
            return await DownLoadTaskRepAsync.SearchByTimeSlot(userID, filterExp, minute, downLoadType);
        }

        #endregion


        /// <summary>
        /// 创建一条下载任务 - 积分商城自己的下载中心
        /// </summary>
        /// <param name="mallID">shangchangID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="exportExcelType">导出类别</param>
        /// <returns></returns>
        public async Task<DownLoadTask> CreateDownLoadTask(long mallID, long shopID, long userID, string uName, DownLoadType downLoadType
            , DownLoadStatus downLoadStatus, object request = null, long groupID = 0)
        {
            string filterExp = GetDownLoadTaskFilterExp(request);

            DownLoadTask downLoadTask = new DownLoadTask()
            {
                CreateTime = DateTime.Now,
                DownLoadStatus = downLoadStatus,
                DownLoadType = downLoadType,
                MallID = mallID,
                ShopID = shopID,
                UID = userID,
                UName = uName,
                FilterExp = filterExp,
                GroupID = groupID,
            };
            if (downLoadStatus != DownLoadStatus.Queue)
            {
                downLoadTask.ExportInTime = DateTime.Now;
            }

            await DownLoadTaskRepAsync.CreateExportTask(downLoadTask);

            return downLoadTask;
        }

        /// <summary>
        /// 获取下载任务的查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public string GetDownLoadTaskFilterExp(object request)
        {
            var filterExp = "";
            if (request == null)
            {
                return filterExp;
            }

            #region 记录查询条件

            try
            {
                JsonSerializerSettings settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                };

                filterExp = JsonConvert.SerializeObject(request, settings);

            }
            catch (Exception)
            {
                filterExp = "";
            }

            #endregion

            return filterExp;
        }

        /// <summary>
        /// 将生成的多个文件打包成一个压缩包并上传到文件服务器上
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="tempFilePath">临时文件存放目录</param>
        /// <param name="uploadUrl">猫酷文件上传Url</param>
        /// <param name="uploadBaseKey">文件服务器Key</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns>完整的文件下载路径</returns>
        public string ZipAndUpload(long userID, string tempFilePath, string uploadUrl, string uploadBaseKey, DateTime nowTime, string fileKeyMiddle)
        {
            #region 将多个文件打成ZIP压缩包
            string zipFileName = nowTime.ToString("yyyyMMddHHmmss") + ".zip";
            string zipFilePath = tempFilePath + "/" + zipFileName;
            string err = string.Empty;
            bool zipResult = ZipFile(tempFilePath, zipFilePath, out err);
            if (!zipResult) { throw new Exception(err); }
            #endregion

            #region 将zip压缩包上传到文件服务器上 
            string fileKey = uploadBaseKey + "/" + fileKeyMiddle + userID;
            //Tuple<string, string> uploadResult = Mallcoo.Web.Upload.Util.PubUtil.UpLoadFiles(uploadUrl, zipFileName, fileKey, zipFilePath);
            Tuple<string, string, string> uploadResult = UploadHelper.UploadFile(uploadUrl, fileKey, zipFilePath);
            if (!string.IsNullOrEmpty(uploadResult.Item1)) { throw new Exception(uploadResult.Item1); }
            #endregion

            return uploadResult.Item2;
        }


        /// <summary>
        /// 将生成的多个文件打包成一个压缩包并上直接上传到OSS上
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="tempFilePath">临时文件存放目录</param>
        /// <param name="uploadBaseKey">文件服务器Key</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns>完整的文件下载路径</returns>
        public string ZipAndUploadNew(string uploadUrl, long userID, string tempFilePath, string uploadBaseKey, DateTime nowTime, string fileKeyMiddle)
        {
            #region 将多个文件打成ZIP压缩包
            string zipFileName = nowTime.ToString("yyyyMMddHHmmss") + ".zip";
            string zipFilePath = tempFilePath + "/" + zipFileName;
            string err = string.Empty;
            bool zipResult = ZipShareCompress(tempFilePath, zipFilePath, out err);
            if (!zipResult) { throw new Exception(err); }
            #endregion

            #region 将zip压缩包上传到文件服务器上 
            string fileKey = uploadBaseKey + "/" + fileKeyMiddle + userID;
            //Tuple<string, string> uploadResult = Mallcoo.Web.Upload.Util.PubUtil.UpLoadFilesToOSS(zipFileName, fileKey, zipFilePath);
            Tuple<string, string, string> uploadResult = UploadHelper.UploadFile(uploadUrl, fileKey, zipFilePath);
            if (!string.IsNullOrEmpty(uploadResult.Item1)) { throw new Exception(uploadResult.Item1); }
            #endregion

            return uploadResult.Item2;
        }

        // <summary>
        /// 功能：压缩文件（暂时只压缩文件夹下一级目录中的文件，文件夹及其子级被忽略）
        /// </summary>
        /// <param name="dirPath">被压缩的文件夹路径</param>
        /// <param name="zipFilePath">生成压缩文件的路径，为空则默认与被压缩文件夹同一级目录，名称为：文件夹名+.zip</param>
        /// <param name="err">出错信息</param>
        /// <returns>是否压缩成功</returns>
        private bool ZipFile(string dirPath, string zipFilePath, out string err)
        {
            err = "";
            if (dirPath == string.Empty)
            {
                err = "要压缩的文件夹不能为空！";
                return false;
            }
            if (!Directory.Exists(dirPath))
            {
                err = "要压缩的文件夹不存在！";
                return false;
            }
            if (zipFilePath == string.Empty)
            {
                if (dirPath.EndsWith("//"))
                {
                    dirPath = dirPath.Substring(0, dirPath.Length - 1);
                }
                zipFilePath = dirPath + ".zip";
            }
            try
            {
                string[] files = Directory.GetFiles(dirPath);
                using (ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(zipFilePath)))
                {
                    zipOutputStream.SetLevel(9);
                    byte[] array = new byte[4096];
                    string[] array2 = files;
                    for (int i = 0; i < array2.Length; i++)
                    {
                        string expr_98 = array2[i];
                        zipOutputStream.PutNextEntry(new ZipEntry(Path.GetFileName(expr_98))
                        {
                            DateTime = DateTime.Now
                        });
                        using (FileStream fileStream = File.OpenRead(expr_98))
                        {
                            int num;
                            do
                            {
                                num = fileStream.Read(array, 0, array.Length);
                                zipOutputStream.Write(array, 0, num);
                            }
                            while (num > 0);
                        }
                    }
                    zipOutputStream.Finish();
                    zipOutputStream.Close();
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// 使用ShareCompress打包组件，提供打包性能
        /// </summary>
        /// <param name="dirPath"></param>
        /// <param name="zipFilePath"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ZipShareCompress(string dirPath, string zipFilePath, out string err)
        {
            err = "";
            if (dirPath == string.Empty)
            {
                err = "要压缩的文件夹不能为空！";
                return false;
            }
            if (!Directory.Exists(dirPath))
            {
                err = "要压缩的文件夹不存在！";
                return false;
            }
            if (zipFilePath == string.Empty)
            {
                if (dirPath.EndsWith("//"))
                {
                    dirPath = dirPath.Substring(0, dirPath.Length - 1);
                }
                zipFilePath = dirPath + ".zip";
            }
            try
            {
                using (var archive = ZipArchive.Create())
                {
                    DirectoryInfo di = new DirectoryInfo(dirPath);
                    foreach (var fi in di.GetFiles())
                    {
                        archive.AddEntry(fi.Name, fi.OpenRead(), true);
                    }
                    FileStream fs_scratchPath = new FileStream(zipFilePath, FileMode.OpenOrCreate, FileAccess.Write);
                    archive.SaveTo(fs_scratchPath, CompressionType.Deflate);
                    fs_scratchPath.Close();
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
                return false;
            }

            return true;
        }

        #endregion


        /// <summary>
        /// 获取文件连接
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<DownLoadItem> GetOne(long id, CMSUserSModel user)
        {
            Result<DownLoadItem> result = new Result<DownLoadItem>()
            {
                Data = new DownLoadItem()
            };
            try
            {
                var filterList = new List<FilterDefinition<DownLoadTask>>();
                filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.UID == user.ID));
                filterList.Add(DownLoadTaskRepositoryAsync.Filter.Where(r => r.ID == id));
                var filter = DownLoadTaskRepositoryAsync.Filter.And(filterList);
                var entity = DownLoadTaskRep.Get(filter);
                var downLoad = ModelConverter.ConvertObject<DownLoadTask, DownLoadItem>(entity);
                result.Data = downLoad;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

    }
}
