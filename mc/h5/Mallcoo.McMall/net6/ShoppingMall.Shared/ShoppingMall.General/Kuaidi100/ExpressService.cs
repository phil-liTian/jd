//using ShoppingMall.CMS.BusinessModel;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
//using ShoppingMall.CMS.Repository;

namespace ShoppingMall.General
{
    public class ExpressService
    {
        //private OrderRepository _orderRep;
        //public ExpressService()
        //{
        //    this._orderRep = new OrderRepository(new EFContext(), new List<BaseContext>() { new ReadOnlyContext() });
        //}

        ExpressGeneralRepository ExpressRep
        {
            get { return RepositoryContainer.Resolve<ExpressGeneralRepository>(); }
        }

        ExpressFollowGeneralRepository ExpressFollowRep
        {
            get { return RepositoryContainer.Resolve<ExpressFollowGeneralRepository>(); }
        }

        //ExpressCompanyRepository ExpressCompanyRep
        //{
        //    get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        //}

        //OrderRepository OrderRep
        //{
        //    get { return _orderRep; }
        //}

        public Express AddExpress(Order order, ExpressCompany company, string expressNo, long userID, string uName, long returnOrderID = 0, string refundNo = "")
        {
            #region 基础信息验证
            if (company == null)
            {
                throw new Exception("快递公司不存在");
            }
            if (company.Status != Mc.Mall.Enum.Status.Normal)
            {
                throw new Exception("当前快递公司未被启用");
            }
            var express = this.ExpressRep.Get(r => r.OrderID == order.ID && r.SourceType == Enum.Express.SourceType.Shopping);

            if (order == null)
            {
                throw new Exception("订单不存在");
            }
            #endregion

            express = new Express()
            {
                AddressFrom = order.SendAddress,
                AddressTo = order.Address(),
                CheckStatus = ExpressCheckStatus.NoResults,
                CompanyCode = company.CompanyCode,
                CompanyName = company.CompanyName,
                CreateTime = DateTime.Now,
                CreatorID = userID,
                CreatorName = uName,
                CurrentStatus = ExpressCurrentStatus.OnWay,
                Desc = "",
                ErrorNumber = 0,
                ExpressNumber = expressNo,
                MallID = order.MallID,
                Message = "",
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                ReturnOrderID = returnOrderID,
                RefundNo = refundNo,
                ShopID = order.ShopID,
                SourceType = Enum.Express.SourceType.Shopping,
                UpdateTime = DateTime.Now,
            };

            this.ExpressRep.Insert(express);

            return express;
        }

        //public Express UpdateExpress(long orderID, OrderSend orderSend, CMSUserSModel user)
        //{
        //    var company = this.ExpressCompanyRep.Get(orderSend.ExpressCompanyID);
        //    if (company == null)
        //    {
        //        throw new Exception("快递公司不存在");
        //    }
        //    if (company.Status != Mc.Mall.Enum.Status.Normal)
        //    {
        //        throw new Exception("当前快递公司未被启用");
        //    }
        //    var express = this.ExpressRep.Get(r => r.OrderID == orderID && r.SourceType == Enum.Express.SourceType.Shopping);

        //    if (false)//每次都新增,不更新老记录
        //    {
        //        this.ExpressRep.UpdateMany(r => r.OrderID == orderID, t => t.Set(r => r.ExpressNumber, orderSend.ExpressNo)
        //                                                                        .Set(r => r.CompanyCode, company.CompanyCode)
        //                                                                        .Set(r => r.CompanyName, company.CompanyName)
        //                                                                        .Set(r => r.Updator, user.Name)
        //                                                                        .Set(r => r.UpdatorID, user.ID));
        //    }
        //    else
        //    {
        //        var order = this.OrderRep.Get(orderID);
        //        if (order == null)
        //        {
        //            throw new Exception("订单不存在");
        //        }
        //        express = new Express()
        //        {
        //            AddressFrom = order.SendAddress,
        //            AddressTo = order.Address(),
        //            CheckStatus = ExpressCheckStatus.NoResults,
        //            CompanyCode = company.CompanyCode,
        //            CompanyName = company.CompanyName,
        //            CreateTime = DateTime.Now,
        //            CreatorID = user.ID,
        //            CreatorName = user.Name,
        //            CurrentStatus = ExpressCurrentStatus.OnWay,
        //            Desc = "",
        //            ErrorNumber = 0,
        //            ExpressNumber = orderSend.ExpressNo,
        //            MallID = order.MallID,
        //            Message = "",
        //            OrderID = order.ID,
        //            OrderNo = order.OrderNo,
        //            ShopID = order.ShopID,
        //            UpdateTime = DateTime.Now,
        //            SourceType=Enum.Express.SourceType.Shopping
        //        };
        //        this.ExpressRep.Insert(express);
        //    }
        //    //express = this.ExpressRep.Get(r => r.OrderID == orderID);
        //    return express;
        //}

        /// <summary>
        /// 删除对应的物流信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public void DeleteSpecfiedExpress(long orderID, List<long> expressIDs)
        {
            var expressList = ExpressRep.GetList(x => x.OrderID == orderID && expressIDs.Contains(x.ID) && x.SourceType == Enum.Express.SourceType.Shopping).ToList();

            ExpressRep.DeleteMany(x => x.OrderID == orderID && expressIDs.Contains(x.ID) && x.SourceType == Enum.Express.SourceType.Shopping);

            expressList.ForEach(x =>
            {
                ExpressFollowRep.DeleteMany(d => d.ExpressID == x.ID);
            });
        }

        /// <summary>
        /// 删除对应的物流信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public void DeleteOldExpress(long orderID, long expressID)
        {
            var expressList = ExpressRep.GetList(x => x.OrderID == orderID && x.ID == expressID).ToList();

            ExpressRep.DeleteMany(x => x.OrderID == orderID && x.ID == expressID);

            expressList.ForEach(x =>
            {
                ExpressFollowRep.DeleteMany(d => d.ExpressID == x.ID);
            });
        }

        public void DeleteOldExpress(long expressID)
        {
            var expressList = ExpressRep.GetList(x => x.ID == expressID).ToList();

            ExpressRep.DeleteMany(x => x.ID == expressID);

            expressList.ForEach(x =>
            {
                ExpressFollowRep.DeleteMany(d => d.ExpressID == x.ID);
            });
        }

        /// <summary>
        /// 订阅成功
        /// </summary>
        /// <param name="express"></param>
        public void Success(Express express)
        {
            this.ExpressRep.Success(express);
        }

        /// <summary>
        /// 删除对应的物流信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public void DeleteSpecfiedExpress(long orderID)
        {
            var expressList = ExpressRep.GetList(x => x.OrderID == orderID && x.SourceType == Enum.Express.SourceType.Shopping).ToList();

            ExpressRep.DeleteMany(x => x.OrderID == orderID && x.SourceType == Enum.Express.SourceType.Shopping);

            expressList.ForEach(x =>
            {
                ExpressFollowRep.DeleteMany(d => d.ExpressID == x.ID);
            });
        }
    }
}
