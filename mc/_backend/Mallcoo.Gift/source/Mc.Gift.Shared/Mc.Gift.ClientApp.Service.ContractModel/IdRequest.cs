using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 根据id查询
    /// </summary>
    public  class IdRequest:BaseMallIDRequest
    {
        public long ID { get; set; }
    }
}
