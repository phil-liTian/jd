using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Dict;
using WuYue.BI.Entity;
using WuYue.BI.Repository;
using WuYue.BI.Repository.Mongo;

namespace WuYue.BI.Service
{
    public class DownloadService
    {
        private static DownloadRecordRepo downloadRecordRepo => RepositoryContainer.Resolve<DownloadRecordRepo>();

        public static async Task<long> AddNewOne(string name, CMSUserSModel CMSUser)
        {
            var entity = new DownLoadRecord()
            {
                Title = name,
                CreateTime = DateTime.Now,
                CreatorID = CMSUser.ID,
                Creator = CMSUser.NickName,
                Status = Enum.ExportStatus.Exporting,
            };
            await downloadRecordRepo.InsertAsync(entity);
            return entity.ID;
        }

        public static async Task UpdateOne(long id, string fileName, string filePath, string remark = "")
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                await downloadRecordRepo.UpdateOneAsync(DownloadRecordRepo.Filter.Where(o => o.ID == id), DownloadRecordRepo.Update.Set(o => o.Status, Enum.ExportStatus.ExportFail).Set(o => o.Remark, remark));
            }
            else
            {
                if (!fileName.EndsWith(".zip"))
                {
                    fileName += ".zip";
                }
                await downloadRecordRepo.UpdateOneAsync(DownloadRecordRepo.Filter.Where(o => o.ID == id), DownloadRecordRepo.Update.Set(o => o.FileName, fileName).Set(o => o.FilePath, filePath).Set(o => o.Status, Enum.ExportStatus.ExportSuccess).Set(o => o.FileCreateTime, DateTime.Now).Set(o => o.Remark, remark));
            }
        }

        public static async Task<DownloadListResponse> List(DownloadCenterRequest request, long userid)
        {
            var filter = DownloadRecordRepo.Filter.Where(o => o.CreatorID == userid);
            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                filter = DownloadRecordRepo.Filter.And(filter, DownloadRecordRepo.Filter.Eq(o => o.Title, request.Title));
            }
            if (request.Status.HasValue)
            {
                filter = DownloadRecordRepo.Filter.And(filter, DownloadRecordRepo.Filter.Where(o => o.Status == request.Status.Value));
            }
            if (request.StartTime.HasValue && request.EndTime.HasValue)
            {
                filter = DownloadRecordRepo.Filter.And(filter, DownloadRecordRepo.Filter.Where(o => o.CreateTime >= request.StartTime.Value && o.CreateTime <= request.EndTime.Value));
            }
            var pages = await downloadRecordRepo.GetListPageAsync(filter, sort: DownloadRecordRepo.Sort.Descending(o => o.CreateTime), pageIndex: request.PageIndex, pageSize: request.PageSize);
            return new DownloadListResponse()
            {
                Data = new ContractModel.PageResponseDataModel<DownloadListItemModel>
                {
                    Count = pages.Item1,
                    Items = pages.Item2.Select(o => new DownloadListItemModel
                    {
                        ID = o.ID,
                        Title = o.Title,
                        FileName = o.FileName,
                        Creator = o.Creator,
                        CreateTime = o.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        FileCreateTime = o.FileCreateTime.HasValue ? o.FileCreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                        Status = o.Status.GetDesc()
                    }).ToList()
                }
            };

        }

        public static async Task<Tuple<string, string>> GetDownload(long id, CMSUserSModel CMSUser)
        {
            var entity = await downloadRecordRepo.GetAsync(o => o.ID == id && o.CreatorID == CMSUser.ID && o.Status == Enum.ExportStatus.ExportSuccess);
            if (entity == null)
            {
                return new Tuple<string, string>("", "");
            }
            return new Tuple<string, string>(entity.FileName, entity.FilePath);
        }

        public static async Task<Tuple<string, string>> GetDownload(long id)
        {
            var entity = await downloadRecordRepo.GetAsync(o => o.ID == id && o.Status == Enum.ExportStatus.ExportSuccess);
            if (entity == null)
            {
                return new Tuple<string, string>("", "");
            }
            return new Tuple<string, string>(entity.FileName, entity.FilePath);
        }

        public static async Task<bool> CheckCanDownload(string tableName, long userid)
        {
            return true;
            var entitys = await downloadRecordRepo.GetListPageAsync(o => o.CreatorID == userid && o.Title == tableName && o.Status != Enum.ExportStatus.ExportFail, sortExp: o => o.CreateTime, sortType: SortType.Descending, pageIndex: 1, pageSize: 1);
            if (entitys.Item2.Count > 0 && entitys.Item2[0] != null)
            {
                var entity = entitys.Item2[0];
                if (entity == null || entity.CreateTime < DateTime.Now.AddSeconds(-30))
                {
                    return true;
                }
                return false;
            }
            return true;
        }
    }
}
