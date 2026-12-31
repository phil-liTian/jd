using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class GetShopDepositResponse : ResponseModel<GetShopDepositModel>
    {

    }


    public class GetShopDepositModel
    {

        /// <summary>
        /// Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 保证金类型	
        /// </summary>
        public ShopDepositType DepositType { get; set; }

        /// <summary>
        /// 保证金类型	
        /// </summary>
        public decimal DepositAmount { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        public int InitVersion { get; set; }
    }
}