using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeiXin
{
    public class WeiXinGetUserCardListResponse : ResponseModel<List<WeiXinUserCardListItemModel>>
    {
    }
    public class WeiXinUserCardListItemModel
    {
        public string code { get; set; }
        public string cardId { get; set; }
        public WeiXinUserCardListItemModel() { }
        public WeiXinUserCardListItemModel(string code, string card_id)
        {
            this.code = code;
            this.cardId = card_id;
        }
    }
}
