package com.jd.mallcoo.invoicecenter.api.core.service;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.api.contract.request.PTRegisterNotifyRequest;
import com.jd.mallcoo.invoicecenter.api.contract.request.TaxCompanyListRequest;
import com.jd.mallcoo.invoicecenter.api.contract.response.PTRegisterNotifyResult;
import com.jd.mallcoo.invoicecenter.api.contract.response.RegisterNotifyModel;
import com.jd.mallcoo.invoicecenter.api.contract.response.TaxCompanyModel;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.TrdMallcardClient;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.AnyRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.AnyResponse;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.InvoiceConfigRepository;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 17:51
 * @desc : 文件描述
 */
@Service
public class TaxCompanyService {
    @Autowired
    private TrdMallcardClient trdMallcardClient;
    @Autowired
    private InvoiceConfigRepository invoiceConfigRepository;

    public BaseResult<List<TaxCompanyModel>> queryTaxCompanyList(TaxCompanyListRequest request) {
        AnyResponse ret = trdMallcardClient.AnyMallCard(new AnyRequest("SearchTaxCompany", new ArrayList<>() {{
            add(request.TName);
        }}, 700));
        List<TaxCompanyModel> formatDataList = new ArrayList<>();
        if (ret.getCode() == 1 && StringUtils.isNotBlank(ret.getData())) {
            formatDataList = ret.getFormatDataList(TaxCompanyModel.class);
        }
        return BaseResultUtil.success(formatDataList);
    }

    public PTRegisterNotifyResult registerNotify(PTRegisterNotifyRequest request) {
        AnyResponse ret = trdMallcardClient.AnyMallCard(new AnyRequest("RegisterNotify",
                new ArrayList<>() {{
                    add(JsonUtil.obj2String(request));
                }}, 701));
        if (ret.getCode() != 1) {
            return new PTRegisterNotifyResult("9999", "系统内部异常");
        }
        var notifyModel = ret.getFormatData(RegisterNotifyModel.class);
        Query query = new Query(Criteria.where("Status").ne(-1).and("Platform").is(2)
                .and("SalesTaxNo").is(notifyModel.content.taxpayerNum));
        Update update = Update.update("IsValidate", notifyModel.issuccess).update("Reason", notifyModel.msg)
                .update("Status", 1).update("Account", notifyModel.content.registrationCode)
                .update("Secret", notifyModel.content.authorizationCode)
                .update("PlatformCode", notifyModel.content.platformCode);
        invoiceConfigRepository.updateOne(query,update);
        return notifyModel.res;
    }
}
