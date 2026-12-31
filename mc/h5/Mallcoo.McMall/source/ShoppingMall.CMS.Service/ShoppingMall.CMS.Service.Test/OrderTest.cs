using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using Repository.IEntity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.CMS.Business;

namespace ShoppingMall.CMS.Service.Test
{
    public class OrderTest : BaseTest
    {
        //public void AddReturnOrder()
        //{
        //    ReturnOrderBusiness.GetInstance.ApplyReturnOrder(new BusinessModel.OrderReturn()
        //    {
        //        OrderID = 366,
        //        ReturnNote = "申请退款2",
        //        ReturnReason = "买错了2",
        //    }, user);
        //}
    }
}
