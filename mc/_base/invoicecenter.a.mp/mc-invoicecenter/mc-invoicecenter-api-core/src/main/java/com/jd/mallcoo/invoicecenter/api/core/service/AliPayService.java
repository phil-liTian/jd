package com.jd.mallcoo.invoicecenter.api.core.service;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.api.contract.request.AliInvoiceSyncRequest;
import com.jd.mallcoo.invoicecenter.api.contract.request.QueryAliInvoiceTitleRequest;
import com.jd.mallcoo.invoicecenter.api.contract.response.AliInvoiceTitleModel;
import com.jd.mallcoo.invoicecenter.api.core.client.base.BaseWXAPIResponse;
import com.jd.mallcoo.invoicecenter.api.core.client.op.OpServiceClient;
import com.jd.mallcoo.invoicecenter.api.core.client.op.dto.InvoiceTitleDynamicDto;
import com.jd.mallcoo.invoicecenter.api.core.client.op.dto.InvoiceTitleDynamicGetRequest;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.InvoiceOrderRepository;
import com.jd.mallcoo.invoicecenter.common.enums.AliCardStatusEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.AliCardDetailModel;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 14:35
 * @desc : 文件描述
 */
@Service
public class AliPayService {

    @Autowired
    private InvoiceOrderRepository invoiceOrderRepository;
    @Autowired
    private OpServiceClient opServiceClient;

    public BaseResult<AliInvoiceTitleModel> QueryInvoiceTitle(QueryAliInvoiceTitleRequest request) {
        var bar_code="{\"bar_code\":\""+request.getDynamic()+"\"}";
        InvoiceTitleDynamicGetRequest invoiceTitleDynamicGetRequest = new InvoiceTitleDynamicGetRequest();
        invoiceTitleDynamicGetRequest.setBizContent(bar_code);
        invoiceTitleDynamicGetRequest.setAppId(request.getAppID());
        invoiceTitleDynamicGetRequest.setMallID(request.getMallID());
        invoiceTitleDynamicGetRequest.setPlatForm(2);

        BaseWXAPIResponse<InvoiceTitleDynamicDto> response = opServiceClient.InvoiceTitleDynamicGet(invoiceTitleDynamicGetRequest);
        if(response.getCode() == 1 && response.getData()!=null){
            AliInvoiceTitleModel aliInvoiceTitleModel = new AliInvoiceTitleModel();
            aliInvoiceTitleModel.setDefault(response.getData().getIsdefault());
            aliInvoiceTitleModel.setLogonId(response.getData().getLogonid());
            aliInvoiceTitleModel.setOpenBankAccount(response.getData().getOpenbankaccount());
            aliInvoiceTitleModel.setOpenBankName(response.getData().getOpenbankname());
            aliInvoiceTitleModel.setTaxRegisterNo(response.getData().getTaxregisterno());
            aliInvoiceTitleModel.setTitleName(response.getData().getTitlename());
            aliInvoiceTitleModel.setTitleType(response.getData().getTitletype());
            aliInvoiceTitleModel.setUserAddress(response.getData().getUseraddress());
            aliInvoiceTitleModel.setUserEmail(response.getData().getUseremail());
            aliInvoiceTitleModel.setUserId(response.getData().getUserid());
            aliInvoiceTitleModel.setUserMobile(response.getData().getUsermobile());
            return BaseResultUtil.success(aliInvoiceTitleModel);
        }
        return BaseResultUtil.fail(response.getMessage());
    }

    public BaseResult InvoiceSync(AliInvoiceSyncRequest request) {
        InvoiceOrder invoiceOrder = invoiceOrderRepository.get(Criteria.where("MallID").is(request.getMallID())
                .and("InvoiceOrderNo").is(request.getInvoiceOrderNo()));
        if(invoiceOrder == null)
        {
            return BaseResultUtil.fail(1007,"开票订单无效");
        }
        invoiceOrder = invoiceOrder.ProxyClass();
        var aliCardStatus = AliCardStatusEnum.InsertingCard;
        if (invoiceOrder.getAliCardDetail() == null)
        {
            var aliCardDetail = new AliCardDetailModel(){{
                setUserID(request.getUserID());
            }};
            invoiceOrder.setAliCardDetail(aliCardDetail);
        }
        else
        {
            AliCardDetailModel aliCardDetail = invoiceOrder.getAliCardDetail();
            aliCardDetail.setUserID(request.getUserID());
            invoiceOrder.setAliCardDetail(aliCardDetail);
        }
        if (StringUtils.isBlank(request.getUserID()))
        {
            aliCardStatus = AliCardStatusEnum.UnAuth;
        }
        invoiceOrder.setAliCardStatus(aliCardStatus);
        invoiceOrderRepository.updateFieldsById(invoiceOrder.getId(),invoiceOrder.getChangeMap());
        return BaseResultUtil.success();
    }
}
