using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Service.ContractModel
{
    /// <summary>
    /// mall返回数据
    /// </summary>
    public class MallResponse
    {
        public int Status { get; set; }
        public int m { get; set; }
        public string e { get; set; }
        public List<ResMallInfo> d { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class ResMallInfo
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
    }
}
