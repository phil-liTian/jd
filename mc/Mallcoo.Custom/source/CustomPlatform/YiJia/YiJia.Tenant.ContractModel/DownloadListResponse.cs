using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel
{
    public class DownloadListResponse : PageResponseModel<DownloadListItemModel>
    {

    }
    public class DownloadListItemModel
    {
        public long ID { get; set; }
        public string Title { get; set; }
        public string FileName { get; set; }
        public string CreateTime { get; set; }
        public string Creator { get; set; }
        public string FileCreateTime { get; set; }
        public string Status { get; set; }
    }
}
