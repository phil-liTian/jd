using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using Mallcoo.Lib.Enum;
using MongoDB.Bson;
using MongoDB.Driver.Builders;
using MongoDB.Driver;
using ShoppingMall.Entity.Store;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 退单退货地址库
    /// </summary>
    public class ReturnAddressRepository : ShoppingMallBaseRepository_Mongo<ReturnAddress, long>
    {
       
    }
}
