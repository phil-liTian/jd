using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Util
{
    public class BIResponse
    {
        public int code { get; set; }
        public string msg { get; set; }
    }
    public class BIResponse<TData> : BIResponse
    {
        public BITable<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }
    public class BIAttributeResponse<TData> : BIResponse
    {
        public List<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }
    public class BITable<TData>
    {
        public Current<TData> current { get; set; }
    }

    public class Current<TData>
    {
        public List<TData> Result { get; set; }
    }
    public class BIColumnModel
    {
        public string code { get; set; }
        public string text { get; set; }
    }
}
