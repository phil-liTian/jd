using Mc.CatCoupon.Entity;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Job
{
    /// <summary>
    /// Excel导出
    /// </summary>
    public interface IExportService
    {
        Task Export(ExportExcel task);
    }
}
