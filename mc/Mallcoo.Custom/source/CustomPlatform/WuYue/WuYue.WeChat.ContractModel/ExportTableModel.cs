using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel
{
    public class ExportTableModel<T> where T : RequestModel
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public T Request { get; set; }
    }
}
