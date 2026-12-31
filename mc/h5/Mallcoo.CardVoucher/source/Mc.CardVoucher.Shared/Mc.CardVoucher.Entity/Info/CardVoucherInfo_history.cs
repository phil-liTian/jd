using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.Info
{
    /// <summary>
    /// 卡券信息实体【冷表】
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardVoucherInfo_history : CardVoucherInfo
    {
    }
}
