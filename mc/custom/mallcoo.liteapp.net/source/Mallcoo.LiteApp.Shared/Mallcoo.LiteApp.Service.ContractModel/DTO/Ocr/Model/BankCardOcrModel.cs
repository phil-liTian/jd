using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{ 
    public class BankCardOcrModel
    {
        public string Number { get; set; }

        public int ImageWidth { get; set; }

        public int ImageHeight { get; set; }
    }
}
