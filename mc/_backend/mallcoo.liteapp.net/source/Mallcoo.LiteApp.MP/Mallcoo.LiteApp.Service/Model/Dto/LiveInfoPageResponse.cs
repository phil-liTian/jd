using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Business;
namespace Mallcoo.LiteApp.Service.Model.Dto
{
    public class LiveInfoPageResponse
    {
        public string AppId { get; set; }
        public long MallId { get; set; }
        public long RoomId { get; set; }
        public string RoomName { get; set; }
        public string CoverImg { get; set; }
        public string AnchorName { get; set; }
        public string AnchorWechat { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public LiveStatus? LiveStatus { get; set; }
        public string LiveSatusTxt => LiveStatus?.Description() ?? string.Empty;
    }
}
