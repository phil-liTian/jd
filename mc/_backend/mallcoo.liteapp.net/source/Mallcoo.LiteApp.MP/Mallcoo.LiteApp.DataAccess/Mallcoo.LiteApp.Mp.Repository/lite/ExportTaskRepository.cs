using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity.Export;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Mp.Repository.lite;

/// <summary>
/// 下载Repository
/// </summary>
[DependencyIoc(typeof(ExportTaskRepository))]
public class ExportTaskRepository : LiteAppBaseRepository_Mongo<ExportTask, string>
{
    /// <summary>
    /// 创建下载任务
    /// </summary>
    /// <returns></returns>
    public async Task<ExportTask> CreateExportTask(ExportTask task)
    {
        task.LastUpdateTime = DateTime.Now;
        task.CreateTime = DateTime.Now;
        await this.InsertAsync(task);
        return task;
    }

    /// <summary>
    /// 更新下载任务
    /// </summary>
    /// <returns></returns>
    public async Task<ExportTask> ExportSuccess(ExportTask task)
    {
        var filter = Filter.Eq(nameof(ExportTask.ID), task.ID);
        var update = Update.Set(nameof(ExportTask.DownloadUrl), task.DownloadUrl)
            .Set(nameof(ExportTask.LastUpdateTime),DateTime.Now);
        await this.UpdateOneAsync(filter, update);
        return task;
    }

    /// <summary>
    /// 获取exportTask
    /// </summary>
    /// <param name="task"></param>
    /// <returns></returns>
    public async Task<ExportTask> GetExportTask(ExportTask task)
    {
        var filter = Filter.Eq(nameof(ExportTask.ID), task.ID);
        return await this.GetAsync(filter);
    }
}