package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.receipt.ReceiptActivityPageRequest;
import com.jd.mallcoo.custom.contract.dto.receipt.ReceiptActivityResponse;
import com.jd.mallcoo.custom.core.service.custom.ReceiptService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/receipt")
@Api(tags = "IFS小票活动")
public class ReceiptController extends  BaseContoller {
    @Autowired
    private ReceiptService receiptService;


    /**
     * 分页查询小票活动列表
     * @param request 小票活动分页查询请求
     * @return 分页列表
     */
    @PostMapping("/page")
    @ApiOperation("分页查询小票活动列表")
    public BizResult<Pager<ReceiptActivityResponse>> pageReceiptActivity(@RequestBody ReceiptActivityPageRequest request)
    {
        return getResult((x)->receiptService.pageReceiptActivity(x),request);
    }

}
