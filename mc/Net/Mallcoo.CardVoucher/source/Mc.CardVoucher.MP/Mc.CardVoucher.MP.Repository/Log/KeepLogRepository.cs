using Mc.CardVoucher.Entity.Log;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.Log
{
    /// <summary>
    /// 卡券大数据表切割留存日志-异步仓储
    /// </summary>
    public class KeepLogRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<KeepLog, string>
    {

    }
}
