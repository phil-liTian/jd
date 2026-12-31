//using Mc.Promotion.Entity;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel
{
    public class TestModel
    {

    }
    public class TestRequest : RequestModel
    {
        public long ID { get; set; }

        public string Name { get; set; }
    }

    public class TestResponse : ResponseModel<object>
    {

    }
}
