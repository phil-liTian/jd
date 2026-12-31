using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XH
{
    public class QryBindCardListResponse
    {

        //
        // 摘要:
        //     卡信息列表
        public List<CardExtInfoModel> cardExtInfo { get; set; }

        //
        // 摘要:
        //     总金额
        public string totalAmount { get; set; }

    }
    
    public class CardExtInfoModel
    {

        /**
         * 卡账目
         */
        public string cardBalance { get; set; }


        /**
         * 级别
         */
        public string cardLever { get; set; }

        /**
         * 卡名称
         */
        public string cardName { get; set; }

        /**
         * 卡号
         */
        public string cardNo { get; set; }



    }
}
