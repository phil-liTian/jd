using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 券明细列表查询实体【支持无页码分页】
    /// </summary>
    public class VoucherDetailsListViewNoNumber : VoucherDetailsListViewBase
    {
        /// <summary>
        /// 分页ID【主键ID】
        /// </summary>
        public long PageID { get; set; }

        /// <summary>
        /// 分页类别
        /// </summary>
        public PageType PageType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public VoucherDetailsListViewNoNumber()
        {
            PageSize = 10;
            PageType = PageType.HomePage;
        }
    }
}
