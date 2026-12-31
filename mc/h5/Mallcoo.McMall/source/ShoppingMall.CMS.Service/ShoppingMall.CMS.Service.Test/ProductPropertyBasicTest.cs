//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using ShoppingMall.CMS.Repository.MongoDB;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using ShoppingMall.CMS.Business;
//using ShoppingMall.CMS.Repository;
//using ShoppingMall.Repository;
//using System.Data.Entity;

//namespace ShoppingMall.CMS.Service.Test
//{
//    public class ProductPropertyBasicTest
//    {
//        public void ProductPropertyBasicTestIsOK()
//        {   
//            try
//            {
//                UnitOfWork unitOfWork = new UnitOfWork();
//                var all = unitOfWork.ProductRep.GetList(r => r.ID > 0).ToList();
//                Console.WriteLine(all.Count);
//            }
//            catch (Exception)
//            {

//                throw;
//            }


//        }
//    }
//}
