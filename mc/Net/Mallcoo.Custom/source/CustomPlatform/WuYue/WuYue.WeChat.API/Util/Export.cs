using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

namespace WuYue.WeChat.API.Util
{
    public static class Export
    {
        ///// <summary>
        ///// 检查是否可以导出，每个表的导出间隔为30分钟
        ///// </summary>
        ///// <param name="action"></param>
        ///// <param name="cmsUserID"></param>
        ///// <returns></returns>
        //public static bool CheckDoownloadTimeSpan(string action, long cmsUserID)
        //{
        //    //// 缓存处理
        //    //string redisKey = WuYue_BI_Download_CE.GetKey(cmsUserID, action);
        //    //var redisModel = await RedisServiceClient.CacheInstance.GetAsync<WeiXinMemberCardActivateUrl_CE>(redisKey);
        //    //if (redisModel == null)// 查数据库
        //    //{
        //    //    result = await weixinService.GetWeiXinMemberCardConfigAsync(mallID, card_id);
        //    //    if (result != null)
        //    //    {
        //    //        // 添加缓存 5分钟
        //    //        RedisServiceClient.CacheInstance.Set<WeiXinMemberCardActivateUrl_CE>(redisKey, Mc.Util.ModelConverter.ConvertObject<WeiXinMemberCardConfigModel, WeiXinMemberCardActivateUrl_CE>(result), TimeSpan.FromMinutes(5));
        //    //    }
        //    //}
        //    //else
        //    //{
        //    //    result = Mc.Util.ModelConverter.ConvertObject<WeiXinMemberCardActivateUrl_CE, WeiXinMemberCardConfigModel>(redisModel);
        //    //}
        //    //return result;

        //    //从数据库获取上一条导出记录
        //    //return Service.DownloadService.CheckCanDownload(cmsUserID, action).Result;
        //    return Service.DownloadService.CheckCanDownload(action, cmsUserID).Result;

        //    //var cacheKey = $"{cmsUserID}_{action}";
        //    //var obj = HttpRuntime.Cache.Get(cacheKey);
        //    //if (obj == null)
        //    //{
        //    //    HttpRuntime.Cache.Insert(cacheKey, true, null, DateTime.Now.AddMinutes(30), System.Web.Caching.Cache.NoSlidingExpiration);
        //    //    return true;
        //    //}
        //    //else
        //    //{
        //    //    return false;
        //    //}
        //}
        public static string ExportExcel(DataTable dt, string zipName, string excelName, long id)
        {
            var result = "";
            var ossKey = "parkbi.api.mallcoo.cn/export/" + id;
            var savePath = System.Web.Hosting.HostingEnvironment.MapPath(Util.ConstData.ExportTempFolder);
            var tempDir = savePath + zipName;
            var tempFileName = tempDir + "/" + excelName + ".xlsx";
            var zipFileName = savePath + zipName + ".zip";
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }
            if (!Directory.Exists(tempDir))
            {
                Directory.CreateDirectory(tempDir);
            }

            using (var stream = new ExportUtil().Export(dt))
            {
                using (var fs = new FileStream(tempFileName, FileMode.OpenOrCreate))
                {
                    var _data = stream.ToArray();
                    fs.Write(_data, 0, _data.Length);
                }
            }

            //zip压缩

            //上传到OSS
            string err = "";
            Mc.Web.Util.Zip.ZipFile(tempDir, zipFileName, out err);
            if (string.IsNullOrEmpty(err))
            {
                var res = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(Config.UploadUrl, ossKey, zipFileName);
                if (string.IsNullOrWhiteSpace(res.Item1))
                {
                    result = res.Item2;
                    try
                    {
                        System.IO.Directory.Delete(tempDir, true);
                        System.IO.File.Delete(zipFileName);
                    }
                    catch
                    {
                        //删除临时文件异常时，不处理
                    }
                }
            }

            return result;
        }

        public static string ExportExcels(List<DataTable> dts, string zipName, string excelName, long id)
        {
            var result = "";
            var ossKey = "parkbi.api.mallcoo.cn/export/" + id;
            var savePath = System.Web.Hosting.HostingEnvironment.MapPath(Util.ConstData.ExportTempFolder);
            var tempDir = savePath + zipName;
            var zipFileName = savePath + zipName + ".zip";
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }
            if (!Directory.Exists(tempDir))
            {
                Directory.CreateDirectory(tempDir);
            }

            for (int i = 0; i < dts.Count; i++)
            {
                var tempFileName = tempDir + "/" + excelName + "_" + (i + 1) + ".xlsx";
                using (var stream = new ExportUtil().Export(dts[i]))
                {
                    using (var fs = new FileStream(tempFileName, FileMode.OpenOrCreate))
                    {
                        var _data = stream.ToArray();
                        fs.Write(_data, 0, _data.Length);
                    }
                }
            }

            //zip压缩

            //上传到OSS
            string err = "";
            Mc.Web.Util.Zip.ZipFile(tempDir, zipFileName, out err);
            if (string.IsNullOrEmpty(err))
            {
                var res = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(Config.UploadUrl, ossKey, zipFileName);
                if (string.IsNullOrWhiteSpace(res.Item1))
                {
                    result = res.Item2;
                    try
                    {
                        System.IO.Directory.Delete(tempDir, true);
                        System.IO.File.Delete(zipFileName);
                    }
                    catch
                    {
                        //删除临时文件异常时，不处理
                    }
                }
            }

            return result;
        }
    }
}