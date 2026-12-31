package com.jd.mallcoo.invoicecenter.api.core.service;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.api.contract.request.UserWxAuthRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.base.BaseWXAPIResponse;
import com.jd.mallcoo.invoicecenter.api.core.client.op.OpServiceClient;
import com.jd.mallcoo.invoicecenter.api.core.client.op.dto.AccessTokenRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.op.dto.CardSignModel;
import com.jd.mallcoo.invoicecenter.api.core.client.op.dto.CardSignPostRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.TrdAnyClient;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.*;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.InvoiceConfigRepository;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.InvoiceOrderRepository;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.WxInvoiceConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.text.Format;
import java.text.MessageFormat;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 10:45
 * @desc : 文件描述
 */
@Service
public class WeixinService {

    @Autowired
    private InvoiceOrderRepository invoiceOrderRepository;

    @Autowired
    private OpServiceClient opServiceClient;

    @Autowired
    private InvoiceConfigRepository invoiceConfigRepository;

    @Autowired
    private TrdAnyClient trdAnyClient;

    public BaseResult<String> getWxAuthUrl(UserWxAuthRequest request) {
        Criteria criteria = Criteria.where("InvoiceOrderNo").is(request.invoiceOrderNo);
        if (request.getMallID() != 10000) {
            criteria = criteria.and("MallID").is(request.getMallID());
        }
        var order = invoiceOrderRepository.get(criteria);
        if (order == null) {
            return BaseResultUtil.fail(1001, "无效的订单");
        }
        BaseWXAPIResponse<String> accessTokenRes = opServiceClient.GetAccessToken(new AccessTokenRequest(request.getMallID()));
        if (accessTokenRes.getCode() != 1) {
            return BaseResultUtil.fail(accessTokenRes.getCode(), accessTokenRes.getMessage());
        }
        var accessToken = accessTokenRes.getData();
        BaseWXAPIResponse<CardSignModel> ticketRes = opServiceClient.GetCardSign(new CardSignPostRequest(request.getMallID()));
        if (ticketRes.getCode() != 1) {
            return BaseResultUtil.fail(ticketRes.getCode(), ticketRes.getMessage());
        }

        Criteria cnfCri = Criteria.where("MallID").is(order.getMallID())
                .and("BusinessType").is(order.getBusinessType());
        if (StringUtils.isNotBlank(order.getBusinessNumber())) {
            cnfCri = cnfCri.and("BusinessNumber").is(order.getBusinessNumber());
        }
        var invoiceConfig = invoiceConfigRepository.get(cnfCri);
        if (invoiceConfig == null) {
            return BaseResultUtil.fail(1005, "无效的开票配置");
        }

        if (invoiceConfig.getWxInvoiceConfig() == null || !invoiceConfig.getWxInvoiceConfig().getAppID().equals(ticketRes.getData().appid)) {
            WxInvoiceConfig wxInvoiceConfig = new WxInvoiceConfig();
            wxInvoiceConfig.setAppID(ticketRes.getData().appid);
            invoiceConfig.setWxInvoiceConfig(wxInvoiceConfig);
        }

        // 判断微信开票平台标识
        if(StringUtils.isBlank(invoiceConfig.getWxInvoiceConfig().getS_pappid())){
            ApiResult getS_pappid = trdAnyClient.Any(new AnyHttpRequest(888L,
                    "GetS_pappid", new ArrayList<>(){{add(accessToken);}}));
            if(getS_pappid.getCode()!=1)
            {
                return BaseResultUtil.fail(getS_pappid.getMessage());
            }
            var s_pappidRes= JsonUtil.string2Obj(getS_pappid.getFormatData(AnyInvokeBaseModel.class).getResponse(),S_pappidResModel.class);
            if(s_pappidRes.errcode!=0)
            {
                return BaseResultUtil.fail(s_pappidRes.errmsg);
            }
            invoiceConfig.getWxInvoiceConfig().setS_pappid(s_pappidRes.invoice_url.substring(s_pappidRes.invoice_url.indexOf("s_pappid=") + 9));
        }
        if(!invoiceConfig.getWxInvoiceConfig().isSetContract()){
            var ips = "{\"contact\":{\"time_out\":3600,\"phone\":\""+invoiceConfig.getSalesTaxPhone()+"\"}}";
            ApiResult getS_pappid = trdAnyClient.Any(new AnyHttpRequest(888L,
                    "SetBizattr", new ArrayList<>(){{add(accessToken);add(ips);}}));
            if(getS_pappid.getCode()!=1)
            {
                return BaseResultUtil.fail(getS_pappid.getMessage());
            }
            invoiceConfig.getWxInvoiceConfig().setSetContract(true);
        }
        // 更新发票配置
        invoiceConfigRepository.updateFieldsById(invoiceConfig.getId(), new HashMap<>() {{
            put("WxInvoiceConfig",invoiceConfig.getWxInvoiceConfig());
        }});
        // 生成授权url
        String inputStr="";
        if(request.source.equals("wxa")){
            var input="{\"s_pappid\":\"%s\",\"order_id\":\"%s\",\"money\":%s,\"timestamp\":%s,\"source\":\"%s\",\"ticket\":\"%s\",\"type\":0}";
            inputStr = String.format(input,invoiceConfig.getWxInvoiceConfig().getS_pappid(),order.getInvoiceOrderNo(),order.getInvoiceAmount(),
                    System.currentTimeMillis() / 1000,request.source,ticketRes.getData().ticket);
        }
        else{
            var input="{\"s_pappid\":\"%s\",\"order_id\":\"%s\",\"money\":%s,\"timestamp\":%s,\"source\":\"%s\",\"redirect_url\":\"%s\",\"ticket\":\"%s\",\"type\":0}";
            inputStr = String.format(input,invoiceConfig.getWxInvoiceConfig().getS_pappid(),order.getInvoiceOrderNo(),order.getInvoiceAmount()+"",
                    System.currentTimeMillis() / 1000,request.source,request.returnUrl,ticketRes.getData().ticket);
        }

        String finalInputStr = inputStr;
        ApiResult authUrl_res = trdAnyClient.Any(new AnyHttpRequest(888L,
                "GetAuthUrl", new ArrayList<>(){{add(accessToken);add(finalInputStr);}}));
        if(authUrl_res.getCode()!=1)
        {
            return BaseResultUtil.fail(authUrl_res.getMessage());
        }
        var authModel = JsonUtil.string2Obj(authUrl_res.getFormatData(AnyInvokeBaseModel.class).getResponse(),WxAuthUrlResModel.class);
        if(authModel.errcode !=0){
            return BaseResultUtil.fail(authModel.errmsg);
        }
        if(request.source.equals("wxa")){
            return BaseResultUtil.success(authModel.appid + "@"+authModel.auth_url);
        }
        return BaseResultUtil.success(authModel.auth_url);
    }

    public BaseResult<String> getWxAccessToken(AccessTokenRequest request)
    {
        BaseWXAPIResponse<String> accessTokenRes = opServiceClient.GetAccessToken(request);
        if (accessTokenRes.getCode() != 1) {
            return BaseResultUtil.fail(accessTokenRes.getCode(), accessTokenRes.getMessage());
        }
        return BaseResultUtil.fail(accessTokenRes.getData());
    }
}
