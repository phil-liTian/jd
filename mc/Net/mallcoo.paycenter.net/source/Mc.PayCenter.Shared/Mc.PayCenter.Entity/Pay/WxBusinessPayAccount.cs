using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 电商收付通账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxBusinessPayAccount: BasePayAccount
    {

    }
}
