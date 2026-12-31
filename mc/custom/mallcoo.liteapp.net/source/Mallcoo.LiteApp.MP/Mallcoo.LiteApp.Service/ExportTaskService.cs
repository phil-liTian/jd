using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity.Export;
using Mallcoo.LiteApp.Mp.Repository.lite;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver.Builders;

namespace Mallcoo.LiteApp.Service;

public class ExportTaskService
{
    private ExportTaskRepository exportTaskRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ExportTaskRepository>();
    
    /// <summary>
    /// 创建下载任务
    /// </summary>
    /// <returns></returns>
    public async Task<ExportTask> CreateExportTask(ExportTask task)
    {
        return await exportTaskRepository.CreateExportTask(task);
    }

    /// <summary>
    /// 获取exportTask
    /// </summary>
    /// <param name="task"></param>
    /// <returns></returns>
    public async Task<ExportTask> GetExportTask(ExportTask task)
    {
        return await exportTaskRepository.GetExportTask(task);
    } 
}