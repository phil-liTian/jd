package com.jd.mallcoo.invoicecenter.host.open.controller;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.request.*;
import com.jd.mallcoo.invoicecenter.api.contract.response.*;
import com.jd.mallcoo.invoicecenter.api.core.client.op.dto.AccessTokenRequest;
import com.jd.mallcoo.invoicecenter.api.core.service.InvoiceOpenService;
import com.jd.mallcoo.invoicecenter.api.core.service.TaxCompanyService;
import com.jd.mallcoo.invoicecenter.api.core.service.WeixinService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 10:42
 * @desc : 文件描述
 */
@RestController
@Api(tags = "微信及回调相关")
@RequestMapping("/Weixin")
public class WeixinController {

    @Autowired
    private WeixinService weixinService;
    @Autowired
    private InvoiceOpenService invoiceOpenService;

    /**
     * 微信授权链接获取
     * @param request
     * @return
     */
    @PostMapping("GetWxAuthUrl")
    public BaseResult<String> GetWxAuthUrl(@RequestBody UserWxAuthRequest request){
        return weixinService.getWxAuthUrl(request);
    }

    /**
     * 获取微信Access_Token
     * @param request
     * @return
     */
    @PostMapping("GetWxAccessToken")
    public BaseResult<String> GetWxAccessToken(@RequestBody AccessTokenRequest request){
        return weixinService.getWxAccessToken(request);
    }

    /**
     * 开票回调
     * @param request
     * @return
     */
    @PostMapping("OpenInvoiceNotify")
    public OpenInvoiceNotifyResponse OpenInvoiceNotify(@RequestBody OpenInvoiceNotifyRequest request){
        return invoiceOpenService.openInvoiceNotify(request);
    }

    /**
     * 用户插卡授权回调
     * @param request
     * @return
     */
    @PostMapping("WxAuth")
    public BaseResult WxAuth(@RequestBody WxAuthRequest request){
        return invoiceOpenService.wxAuth(request);
    }

    /**
     *  开票回调(票通)
     * @param request
     * @return
     */
    @PostMapping("InvoiceNotify")
    public PTRegisterNotifyResult InvoiceNotify(@RequestBody PtCommonRequest request){
        return invoiceOpenService.invoiceNotify(request);
    }

    /**
     *  开票回调(金蝶云)
     * @param request
     * @return
     */
    @PostMapping("InvoiceJDCNotify")
    public JDCInvoiceNotifyResponse InvoiceJDCNotify(@RequestBody JDCInvoiceNotifyRequest request){
        return invoiceOpenService.invoiceJDCNotify(request);
    }

    /**
     *  开票回调(票易通)
     * @param request
     * @return
     */
    @PostMapping("InvoicePYTNotify")
    public InvoicePYTNotifyResponse InvoicePYTNotify(@RequestBody InvoicePYTNotifyRequest request){
        return invoiceOpenService.invoicePYTNotify(request);
    }

    /**
     *  开票作废(票易通)
     * @param request
     * @return
     */
    @PostMapping("InvoicePYTCancel")
    public InvoicePYTNotifyResponse InvoicePYTCancel(@RequestBody InvoicePYTCancelRequest request){
        return invoiceOpenService.invoicePYTCancel(request);
    }

    /**
     *  发票处理
     * @param request
     * @return
     */
    @PostMapping("BWSHOrderDeal")
    public BaseResult BWSHOrderDeal(@RequestBody QueryInvoiceStatusRequest request){
        return invoiceOpenService.invoiceOrderDeal(request);
    }

    /**
     *  特定渠道处理
     * @param request
     * @return
     */
    @PostMapping("OrdersDeal")
    public BaseResult OrdersDeal(@RequestBody OrdersDealRequest request){
        return invoiceOpenService.OrdersDeal(request);
    }

    /**
     *  刷新出票状态
     * @param request
     * @return
     */
    @PostMapping("RefreshInvoiceStatus")
    public BaseResult RefreshInvoiceStatus(@RequestBody OrdersDealRequest request){
        return invoiceOpenService.RefreshInvoiceStatus(request);
    }

    /**
     *  刷新票通PDF文件
     * @return
     */
    @PostMapping("RefreshPTPDFFile")
    public BaseResult RefreshPTPDFFile(){
        return invoiceOpenService.RefreshPTPDFFile();
    }

    /**
     * 初始化日志表mallid
     * @return
     */
    @PostMapping("InitLastUpdateTime")
    public BaseResult InitLastUpdateTime(){
        return invoiceOpenService.InitLastUpdateTime();
    }
}
