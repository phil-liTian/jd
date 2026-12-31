using Mc.Park.Service.ContractModel;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.CacheUtil
{
    public class CacheEntry<TData>
    {
        public readonly TData Value;
        public readonly DateTime ExpirationTime;

        public CacheEntry(TData value, DateTime expirationTime)
        {
            Value = value;
            ExpirationTime = expirationTime;
        }

    }
}
