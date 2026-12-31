using Mc.Settlement.Entity;
using Mc.Settlement.MQ.Model;
using Mc.Settlement.MQ;
using Mc.Settlement.Repository.Implements;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Business.MQPub
{
    public class SaleManage_BusinessUsePub : Base_BusinessUsePub
    {
        private MQClient _client;
        private readonly BusinessUseDetailRepository _businessUseDetailRepository;
        private readonly SaleManageProductRepository _saleManageProductRepository;
        private readonly SaleManageProductSubRepository _saleManageProductSubRepository;
        public SaleManage_BusinessUsePub(MQClient client, BusinessUseDetailRepository businessUseDetailRepository, SaleManageProductRepository saleManageProductRepository, SaleManageProductSubRepository saleManageProductSubRepository)
        {
            _client = client;
            _businessUseDetailRepository = businessUseDetailRepository;
            _saleManageProductRepository = saleManageProductRepository;
            _saleManageProductSubRepository = saleManageProductSubRepository;
        }
        //todo 接入消息总线
        protected override async void Pub(Occupy_ONS onsmodel, BusinessUseDetail businessUseDetail)
        {
            var saleManageProduct = await _saleManageProductRepository.GetAsync(t => t.CashBusinessID == businessUseDetail.CashBusinessID && t.Status == Enum.Status.Normal);
            var saleManageProductSub = await _saleManageProductSubRepository.GetAsync(t => t.ProdSubID == onsmodel.ProdSubID && t.Status == Enum.Status.Normal);
            if (saleManageProduct != null && saleManageProductSub != null)
            {
                MQ_Pub_BusinessUseDetail_SaleManage model = new MQ_Pub_BusinessUseDetail_SaleManage();
                model.CashBusinessID = businessUseDetail.CashBusinessID;
                model.CashPlatformID = businessUseDetail.CashPlatformID;
                model.CashPoolingID = businessUseDetail.CashPoolingID;

                model.ProdSubID = saleManageProductSub.ProdSubID;
                model.ProdID = saleManageProductSub.ProdID;
                model.ProdCode = saleManageProduct.ProdCode;
                model.OneBusRefID = businessUseDetail.OneBusRefID;
                model.OneBusRefNO = businessUseDetail.OneBusRefNO;
                model.TwoBusRefID = businessUseDetail.TwoBusRefID;
                model.TwoBusRefNO = businessUseDetail.TwoBusRefNO;
                model.RefID = businessUseDetail.RefID;
                model.Amount = businessUseDetail.Amount;
                model.UseType = businessUseDetail.UseType;
                model.MallCashNo = businessUseDetail.MallCashNo;
                model.No = businessUseDetail.No;
                model.OptionTime = businessUseDetail.OptionTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.MallID = businessUseDetail.MallID;
                model.Unit = businessUseDetail.Unit;
                model.Count = businessUseDetail.Count;

                string routeKey = "Settlement.BusinessUse_SaleManage";
                if (businessUseDetail.DeductSource == Enum.DeductSourceType.PmsPostBill)
                {
                    routeKey = "Settlement.BusinessUse_SaleManage_PostBill";
                }
                bool result = _client.mqclient.Publish<MQ_Pub_BusinessUseDetail_SaleManage>(model, routeKey, "Settlement");
                if (result)
                {
                    businessUseDetail.PushTime = DateTime.Now;
                    businessUseDetail.UpdateTime = DateTime.Now;
                    businessUseDetail.PushStatus= Enum.PushStatus.Success;
                    await _businessUseDetailRepository.FillPushStatus(businessUseDetail);
                }
            }
        }
    }
}
