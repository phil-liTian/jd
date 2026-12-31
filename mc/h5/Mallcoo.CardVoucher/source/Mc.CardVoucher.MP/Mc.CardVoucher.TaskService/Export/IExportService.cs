using Mc.CardVoucher.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// Excel导出
    /// </summary>
    public interface IExportService
    {
        Task Export(UserExportTask task);
    }
}
