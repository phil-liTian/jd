using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Custom.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class DownloadRecordRepo : CustomBaseRepository_Mongo<DownLoadRecord, long>
    {
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="fileName">完整文件名</param>
        /// <param name="fileOssUrl">下载地址-URL</param>
        /// <param name="fileCreateTime">文件创建时间</param>
        /// <returns></returns>
        public async Task UpdateOneAsync(long id, string fileName, string fileOssUrl, DateTime fileCreateTime)
        {
            await UpdateOneAsync(Filter.Eq(o => o.ID, id), Update.Set(o => o.FileName, fileName).Set(o => o.FilePath, fileOssUrl).Set(o => o.FileCreateTime, fileCreateTime).Set(o => o.Status, ExportStatus.ExportSuccess));
        }

        public async Task SetErrorRecord(long id, string exMessage)
        {
            await UpdateOneAsync(Filter.Eq(o => o.ID, id), Update.Set(o => o.Remark, exMessage).Set(o => o.Status, ExportStatus.ExportFail));
        }
    }
}
