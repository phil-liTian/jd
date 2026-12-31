package com.jd.mallcoo.invoicecenter.host.open.controller;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.request.*;
import com.jd.mallcoo.invoicecenter.api.contract.response.AliInvoiceTitleModel;
import com.jd.mallcoo.invoicecenter.api.core.service.AliPayService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 11:55
 * @desc : 文件描述
 */
@RestController
@Api(tags = "阿里-相关接口")
@RequestMapping("/AliPay")
public class AliPayController {
    @Autowired
    private AliPayService aliPayService;

    /**
     * 查询指定用户所有的有效抬头列表
     * @param request
     * @return
     */
    @PostMapping("QueryInvoiceTitle")
    public BaseResult<AliInvoiceTitleModel> QueryInvoiceTitle(@RequestBody QueryAliInvoiceTitleRequest request){
        return aliPayService.QueryInvoiceTitle(request);
    }

    /**
     * 简单模式发票回传接口
     * @param request
     * @return
     */
    @PostMapping("InvoiceSync")
    public BaseResult InvoiceSync(@RequestBody AliInvoiceSyncRequest request){
        return aliPayService.InvoiceSync(request);
    }
}
