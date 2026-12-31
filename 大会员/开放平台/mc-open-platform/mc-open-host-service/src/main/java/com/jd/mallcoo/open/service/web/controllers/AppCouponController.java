package com.jd.mallcoo.open.service.web.controllers;


import com.jd.mallcoo.open.contract.mpapi.GetAppCouponPageRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mongo.open.service.AppCouponService;
import com.jd.mallcoo.open.model.mongo.open.entity.CouponPutInInfo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@Api(tags = "应用券管理")
@RestController
@RequestMapping("/app/coupon")
public class AppCouponController {

    @Autowired
    private AppCouponService appCouponService;

    @ApiOperation("查询分页列表")
    @PostMapping("/getPageList")
    public BizResult<Pager<CouponPutInInfo>> getPageList(@RequestBody @Validated GetAppCouponPageRequest request) {

        return appCouponService.getPageList(request);
    }
}
