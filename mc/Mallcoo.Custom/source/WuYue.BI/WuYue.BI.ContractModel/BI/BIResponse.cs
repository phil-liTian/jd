using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace WuYue.BI.ContractModel.BI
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

    public class BIEventResponse<TData> : BIResponse
    {
        public BIEventTable<TData> table { get; set; }
    }
    public class BIEventTable<TData>
    {
        public BIEventTableCurrent<TData> current { get; set; }
    }
    public class BIEventTableCurrent<TData>
    {
        public List<TData> Result { get; set; }
    }

    public class BITableModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string day_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        /// <returns></returns>
        public DateTime? GetDateTime()
        {
            DateTime result;
            if (DateTime.TryParse(day_dim, out result))
            {
                return result;
            }
            return null;
        }
    }

    public class BIColumnModel
    {
        public string code { get; set; }
        public string text { get; set; }
    }
}
