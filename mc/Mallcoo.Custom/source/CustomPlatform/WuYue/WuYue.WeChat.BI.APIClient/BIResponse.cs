using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.BI.APIClient
{
    public class BIResponse
    {
        public int code { get; set; }
        public string msg { get; set; }
    }
    public class BIResponse<TData> : BIResponse
    {
        public List<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }

    public class BITableModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string day_dim { get; set; }
    }

    public class BIColumnModel
    {
        public string code { get; set; }
        public string text { get; set; }
    }
}
