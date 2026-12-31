using Mc.Custom.Entity;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 下载中心
    /// </summary>
    public class DownloadCenterBusiness : BaseBusiness
    {
        DownloadRecordRepo downloadRecordRepo => MongoDB.Repository.RepositoryContainer.Resolve<DownloadRecordRepo>();
        public async Task<DownLoadRecord> BeginNewExportTask(long mallId, DownloadBusinessType businessType)
        {
            var entity = new DownLoadRecord()
            {
                MallID = mallId,
                Status = ExportStatus.Exporting,
                BusinessType = businessType.GetDesc(),

            };
            entity.Creator = CurrentUser.UserName;
            entity.CreatorID = CurrentUser.UserId;
            entity.CreateTime = DateTime.Now;
            await downloadRecordRepo.InsertAsync(entity);
            return entity;
        }

        public async Task EndNewExportTask(long id, string fileName, string fileOssUrl, DateTime fileCreateTime)
        {
            await downloadRecordRepo.UpdateOneAsync(id, fileName, fileOssUrl, fileCreateTime);
        }
        public async Task EndExceptionExportTask(long id, Exception ex)
        {
            await downloadRecordRepo.SetErrorRecord(id, ex.Message);
        }

        public async Task<Tuple<List<DownLoadRecord>, long>> GetRecordList(long mallId, DownloadBusinessType type, int pageIndex = 1, int pageSize = 10)
        {
            return await downloadRecordRepo.TupleList(o => o.MallID == mallId && o.BusinessType == type.GetDesc() && o.CreatorID == CurrentUser.UserId, sort: o => o.ID, sortType: MongoDB.Repository.SortType.Descending, pageIndex: pageIndex, pageSize: pageSize);
        }

        public async Task<DownLoadRecord> GetRecord(long mallId, long id)
        {
            return await downloadRecordRepo.GetAsync(o => o.ID == id && o.MallID == mallId && o.CreatorID == CurrentUser.UserId);
        }
    }
}
