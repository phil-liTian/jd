using Mall.Entity;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UpdateData
{
    class Program
    {
        static void Main(string[] args)
        {
            var rep = new UserRepository();
            using (var work = new OrderUnitOfWork())
            {
                var orders = work.OrderRep.GetList(r => r.DeliverType == ShoppingMall.Enum.DeliverType.StorePickup).ToList();
                Console.WriteLine(orders.Count);
                var index = 1;
                foreach (var order in orders)
                {
                    Console.WriteLine(index);
                    var user = rep.GetByIDs(new List<long>() { order.UID }).FirstOrDefault();
                    if (user != null)
                    {
                        if (string.IsNullOrWhiteSpace(order.Receiver) ||
                            string.IsNullOrWhiteSpace(order.ReceiverPhone))
                        {
                            var historyBusiness = new OrderHistoryBusiness();
                            historyBusiness.AddOld(order.ID, new Mc.MPUserIdentity.ContractModel.CMSUserSModel() { ID = 0, Name = "数据修复" });
                            if (string.IsNullOrWhiteSpace(order.Receiver))
                            {
                                order.Receiver = user.Name;
                            }
                            if (string.IsNullOrWhiteSpace(order.ReceiverPhone))
                            {
                                order.ReceiverPhone = user.Mobile;
                            }
                            work.OrderRep.Update(order);
                            work.Save();
                            historyBusiness.AddNew();
                        }
                    }
                    index = index + 1;
                }

            }
        }
    }
}
