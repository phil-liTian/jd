using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MiniProgram
{
    public class MiniProgramGetAddCardResponse : ResponseModel<AddCardModel>
    {
    }
    public class AddCardModel
    {
        public string cardId { get; set; }
        public string cardExt { get; set; }
    }
}
