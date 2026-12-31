package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.host.mp.web.advice.FileType;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xadyc.*;
import com.jd.mallcoo.custom.mpcore.service.custom.XiAnDaYueChengService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;

@RestController
@RequestMapping("XADYC")
public class XADYController extends BaseController {
    @Autowired
    private XiAnDaYueChengService xiAnDaYueChengService;

    @PostMapping("saveXADYCMemberDiscount")
    public BizResult<Boolean> saveXADYCMemberDiscount(@RequestBody SaveXADYCMemberDiscountRequest request) {
        return getResult(x -> xiAnDaYueChengService.saveXADYCMemberDiscount(x, false), request);
    }

    @PostMapping("delXADYCMemberDiscount")
    public BizResult<Boolean> delXADYCMemberDiscount(@RequestBody IdRequest request) {
        return getResult(x -> xiAnDaYueChengService.delXADYCMemberDiscount(x), request);
    }

    @PostMapping("getMemberDiscountList")
    public BizResult<Pager<MemberDiscountResponse>> getMemberDiscountList(@RequestBody MemberDiscountListRequest request) {
        return getResult(x -> xiAnDaYueChengService.getMemberDiscountList(x), request);
    }

    @GetMapping("exportMemberDiscountList")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportMemberDiscountList(MemberDiscountListRequest request) throws Exception {
//        request.setPageIndex(0);
//       var data= xiAnDaYueChengService.getMemberDiscountList(request);
        return export(x -> xiAnDaYueChengService.getMemberDiscountList(x), request, "西安大悦城会员优惠");
//        return exportV2(data.getData(),MemberDiscountResponse.class,"西安大悦城会员优惠");
    }

    @PostMapping("importXADYCMemberDiscount")
    @FileType({"xlsx", "xls"})
    public BizResult<Boolean> importXADYCMemberDiscount(MultipartFile file, @RequestParam Long mallID) throws IOException {
        if (file == null) {
            throw new BizException(0, "请上传文件");
        }
        InputStream inputStream = file.getInputStream();
        var val = xiAnDaYueChengService.importXADYCMemberDiscount(inputStream, mallID);
        return new BizResult<>(val);
    }


    @PostMapping("getTSShopIds")
    @CheckPermission(PermissionList.DYC_TSSH)
    public BizResult<TSShopIdResponse> getTSShopIds(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xiAnDaYueChengService.getTSShopIds(x), request);
    }

    @PostMapping("saveTSShopIds")
    @CheckPermission(PermissionList.DYC_TSSH)
    public BizResult<Boolean> saveTSShopIds(@RequestBody SaveTSShopIdsRequest request) {
        return getResult(x -> xiAnDaYueChengService.saveTSShopIds(x), request);
    }

}
