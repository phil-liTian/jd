using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    ///  开卡事件 记录 
    /// </summary>
    public class UserMallCardRecordRepository : ShoppingMallBaseRepository_Mongo<UserMallCardRecord, long>
    {
    }
}
