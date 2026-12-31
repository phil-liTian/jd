using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 卡券信息实体DTO【有页码分页】
    /// </summary>
    public class VoucherDetailsListView : VoucherDetailsListViewBase
    {
        /// <summary>
        /// 默认构造函数
        /// </summary>
        public VoucherDetailsListView()
        {
            PageSize = 10;
            PageIndex = 1;
        }
    }
}
