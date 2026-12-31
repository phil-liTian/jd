package com.jd.mallcoo.invoicecenter.host.open.controller;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.request.InvoiceOpenBackRequest;
import com.jd.mallcoo.invoicecenter.api.contract.request.XmlParamInvoiceRequest;
import com.jd.mallcoo.invoicecenter.api.core.service.InvoiceOpenService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:07
 * @desc : 文件描述
 */
@RestController
@Api(tags = "开票回调")
@RequestMapping("/InvoiceOrders")
public class InvoiceOrdersController {

    @Autowired
    private InvoiceOpenService invoiceOpenService;

    /**
     * 简单模式发票回传接口
     * @param xmlParam
     * @return
     */
    @PostMapping("Invoice")
    public void Invoice(@RequestParam("xmlParam") String xmlParam,
                        HttpServletResponse response){
        var request = new XmlParamInvoiceRequest();
        request.setXmlParam(xmlParam);

        var ret= invoiceOpenService.taygInvoice(request);
        response.setContentType("text/xml");
        response.setCharacterEncoding("UTF-8");
        try {
            response.getWriter().write(ret.getData());
        } catch (IOException e) {
        }
    }
}
