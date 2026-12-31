package com.jd.mallcoo.invoicecenter.host.service.controller;

import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.service.core.mongo.InvoiceOrderRepository;
import com.jd.mallcoo.invoicecenter.service.core.service.FileUploadService;
import com.jd.mallcoo.invoicecenter.service.core.service.InvoiceStatusService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.AbstractMap;

/**
 * @author mallcoo
 */
@RestController
@Api(tags = "示例")
public class TestController {

    @Autowired
    private FileUploadService fileUploadService;

    @GetMapping("test/invoke")
    @ApiOperation("测试接口")
    public String test() {
        return "OK";
    }

    @GetMapping("test/get")
    @ApiOperation("测试接口-返回输入内容")
    public String get(String s){
        return s;
    }

    @GetMapping("test/uploadPdf")
    public String uploadPdf()
    {
        InvoiceOrder invoiceOrder = new InvoiceOrder();
        invoiceOrder.setInvoiceUrl("https://dppt.jiangsu.chinatax.gov.cn:8443/kpfw/fpjfzz/v1/exportDzfpwjEwm?Wjgs=PDF&Jym=371&Fphm=24322000000285526903&Kprq=20240805153710&Czsj=1722843437667");
        try {
            AbstractMap.SimpleEntry<Boolean, String> uploadResult =
                    fileUploadService.uploadPdfToOss(invoiceOrder);
        }
        catch (Exception e){
            var x = e.getMessage();
        }
        return "true";
    }
}
