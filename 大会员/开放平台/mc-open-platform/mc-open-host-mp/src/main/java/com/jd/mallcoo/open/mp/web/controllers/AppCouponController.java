package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.GetAppCouponPageRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.AppCouponListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.AppCouponService;
import com.jd.mallcoo.open.mp.web.PermissionList;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

@Api(tags = "应用券管理")
@RestController
@RequestMapping("/app/coupon")
public class AppCouponController {

    @Autowired
    private AppCouponService appCouponService;

    @ApiOperation("查询分页列表")
    @PostMapping("/getPageList")
    @CheckPermission(value = PermissionList.QUERY_APP)
    public BizResult<Pager<AppCouponListDTO>> getPageList(@RequestBody @Validated GetAppCouponPageRequest request) {

        return appCouponService.getPageList(request);
    }

    @ApiOperation("批量新增")
    @PostMapping("/add")
    @CheckPermission(value = PermissionList.ADD_APP)
    public BizResult<Void> add(@RequestBody @Validated AddAppCouponRequest request) {

        return appCouponService.add(request);
    }

    @ApiOperation("单条编辑")
    @PostMapping("/update")
    @CheckPermission(value = PermissionList.EDIT_APP)
    public BizResult<Void> update(@RequestBody @Validated UpdatePutInInfoApp request) {

        return appCouponService.update(request);
    }

    @ApiOperation("单条删除")
    @PostMapping("/delete")
    @CheckPermission(value = PermissionList.EDIT_APP)
    public BizResult<Void> delete(@RequestBody @Validated DeleteCouponRequest request) {

        return appCouponService.delete(request);
    }
}
