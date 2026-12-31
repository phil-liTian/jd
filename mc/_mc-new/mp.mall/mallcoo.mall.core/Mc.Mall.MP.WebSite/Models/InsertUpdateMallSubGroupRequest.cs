using System.Collections.Generic;

namespace Mc.Mall.MP.WebSite.Models
{
    public class InsertUpdateMallSubGroupRequest
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public List<long> MallIDList { get; set; }

        public long ProjectConfigID { get; set; }


    }
}