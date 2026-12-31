using Mallcoo.LiteApp.Entity.Export;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.Service;
using Mc.MultiMedia.OSS.Client.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers;

/// <summary>
/// 下载任务
/// </summary>
public class ExportController : BaseController
{
    private readonly IHttpContextAccessor contextAccessor;

    public ExportController(IHttpContextAccessor _contextAccessor)
    {
        contextAccessor = _contextAccessor;
    }

    private ExportTaskService exportTaskService = new ExportTaskService();

    /// <summary>
    /// 下载excel
    /// </summary>
    /// <param name="id"></param>
    [CheckPermission(LiteAppPermissionList.LiteAppList)]
    [HttpGet]
    public async Task ExcelExport(string id)
    {
        ExportTask exportTask = new ExportTask() { ID = id };
        exportTask = await exportTaskService.GetExportTask(exportTask);
        if (exportTask.Creator.Equals(Identity.CMSUser.Name))
        {
            Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(contextAccessor);
            await Mc.MultiMedia.OSS.Client.Core.PubUtil.DownLoad(exportTask.DownloadUrl);
        }
    }
}