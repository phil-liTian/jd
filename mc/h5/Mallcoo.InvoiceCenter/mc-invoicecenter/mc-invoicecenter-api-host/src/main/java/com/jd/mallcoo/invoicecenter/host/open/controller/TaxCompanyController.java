package com.jd.mallcoo.invoicecenter.host.open.controller;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.request.InvoiceOpenBackRequest;
import com.jd.mallcoo.invoicecenter.api.contract.request.PTRegisterNotifyRequest;
import com.jd.mallcoo.invoicecenter.api.contract.request.TaxCompanyListRequest;
import com.jd.mallcoo.invoicecenter.api.contract.response.PTRegisterNotifyResult;
import com.jd.mallcoo.invoicecenter.api.contract.response.TaxCompanyModel;
import com.jd.mallcoo.invoicecenter.api.core.service.InvoiceOpenService;
import com.jd.mallcoo.invoicecenter.api.core.service.TaxCompanyService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 17:43
 * @desc : 文件描述
 */
@RestController
@Api(tags = "开票回调")
@RequestMapping("/TaxCompany")
public class TaxCompanyController {

    @Autowired
    private TaxCompanyService taxCompanyService;

    /**
     * 根据名称查询纳税公司信息
     * @param request
     * @return
     */
    @PostMapping("QueryTaxCompanyList")
    public BaseResult<List<TaxCompanyModel>> QueryTaxCompanyList(@RequestBody TaxCompanyListRequest request){
        return taxCompanyService.queryTaxCompanyList(request);
    }

    /**
     * 注册回调
     * @param request
     * @return
     */
    @PostMapping("RegisterNotify")
    public PTRegisterNotifyResult RegisterNotify(@RequestBody PTRegisterNotifyRequest request){
        return taxCompanyService.registerNotify(request);
    }
}
