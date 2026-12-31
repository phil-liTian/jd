package com.jd.mallcoo.invoicecenter.host.open.controller;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.request.InvoiceOpenBackRequest;
import com.jd.mallcoo.invoicecenter.api.contract.request.SendEmailRequest;
import com.jd.mallcoo.invoicecenter.api.contract.response.OPlusBackResponse;
import com.jd.mallcoo.invoicecenter.api.core.service.EmailService;
import com.jd.mallcoo.invoicecenter.api.core.service.InvoiceOpenService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:07
 * @desc : 文件描述
 */
@RestController
@Api(tags = "开票回调")
@RequestMapping("/InvoiceOpen")
public class InvoiceOpenController {

    @Autowired
    private InvoiceOpenService invoiceOpenService;

    /**
     * 简单模式发票回传接口
     * @param request
     * @return
     */
    @PostMapping("InvoiceOpenBack")
    public OPlusBackResponse InvoiceOpenBack(@RequestBody List<InvoiceOpenBackRequest> request){
        return invoiceOpenService.invoiceOpenBack(request);
    }
}
