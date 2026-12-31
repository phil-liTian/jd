using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Entity.TaskModel;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IExportTaskRepository
    {
        Task<List<ExportTask>> GetPreTasks(int limit);
        Task UpdateTask(ExportTask task);
    }
}
