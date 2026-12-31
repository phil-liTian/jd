using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShoppingMall.Inventory;
using ShoppingMall.Inventory.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Test
{
    [TestClass]
    public class ItemInventoryTest
    {
        /// <summary>
        /// 获取商品信息
        /// </summary>
        [TestMethod]
        public void GetItemTest()
        {
            //try
            //{
            //    var mallCard = Business.MemberBusiness.GetInstance.GetMallCard(1004642, 10034);
            //}
            //catch (Exception ex)
            //{
            //    ;
            //}

            long mid = 10034;
            //测试环境有两个店铺号可用  000002B11602   000002ZS0001
            string strStoreCode = "000002B11602";
            string strItemCode = "150003";
            ItemInventory inventory = new ItemInventory();
            //var result = inventory.GetItemListByGroupCode(mid, strStoreCode, "");
            var result = inventory.GetItem(mid, strStoreCode, strItemCode);
            ;
            ;
            ;
        }

        /// <summary>
        /// 锁定库存
        /// </summary>
        [TestMethod]
        public void ReservationTest()
        {
            long mid = 10034;
            string strStoreCode = "000002B11602";
            DateTime orderTime = DateTime.Now;
            string strreservationdocno = "smo133A19E1003410153277";
            string strVipCode = "201610000001";
            var saleList = GetSalesList();
            ItemInventory inventory = new ItemInventory();
            inventory.Reservation(mid, saleList, strStoreCode, orderTime, strreservationdocno, strVipCode);
        }

        /// <summary>
        /// 取消锁定库存
        /// </summary>
        [TestMethod]
        public void CancelReservationTest()
        {
            long mid = 10034;
            string strStoreCode = "000002B11602";
            DateTime orderTime = DateTime.Now;
            string strreservationdocno = "smo133A19E1003410153277";
            ItemInventory inventory = new ItemInventory();
            inventory.CancelReservation(mid, strStoreCode, orderTime, strreservationdocno);
        }

        /// <summary>
        /// 上传/撤销 销售单
        /// </summary>
        [TestMethod]
        public void PostSales()
        {
            long mid = 10034;
            string strStoreCode = "000002B11602";
            ItemInventory inventory = new ItemInventory();
            DateTime orderTime = DateTime.Now;
            string strSalesDocNo = "smo133A19E1003410153277";
            string strreservationdocno = "smo133A19E1003410153277";
            string strVipCode = "201610000001";
            Tender t = new Tender()
            {
                ChangeAmount = 0,
                ExcessAmount = 0,
                PayAmount = 15,
                TenderCode = TenderEnum.ZF
            };
            var saleList = GetSalesList();
            SaleType saleType = SaleType.SA;
            inventory.PostSales(mid, strStoreCode, saleType, orderTime, strSalesDocNo, strreservationdocno, strVipCode, t, "", saleList);
        }

        private List<Sales> GetSalesList()
        {
            List<Sales> saleList = new List<Sales>();
            Sales sale1 = new Sales()
            {
                SkuCode = "150001",
                Quantity = 1,
                Price = 15
            };
            saleList.Add(sale1);
            return saleList;
        }
    }
}
