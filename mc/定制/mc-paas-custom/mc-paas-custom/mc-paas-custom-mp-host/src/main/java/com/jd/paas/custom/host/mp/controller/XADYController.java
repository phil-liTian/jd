package com.jd.paas.custom.host.mp.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.host.mp.config.FileType;
import com.jd.paas.custom.mp.contract.request.xadyc.IdRequest;
import com.jd.paas.custom.mp.contract.request.xadyc.*;
import com.jd.paas.custom.mp.core.service.XiAnDaYueChengService;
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
        return export(x -> xiAnDaYueChengService.getMemberDiscountList(x), request, "西安大悦城会员优惠");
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


//    @PostMapping("getTSShopIds")
//    @CheckPermission(Permission.DYC_TSSH)
//    public BizResult<TSShopIdResponse> getTSShopIds(@RequestBody BaseMallIDRequest request) {
//        return getResult(x -> xiAnDaYueChengService.getTSShopIds(x), request);
//    }
//
//    @PostMapping("saveTSShopIds")
//    @CheckPermission(Permission.DYC_TSSH)
//    public BizResult<Boolean> saveTSShopIds(@RequestBody SaveTSShopIdsRequest request) {
//        return getResult(x -> xiAnDaYueChengService.saveTSShopIds(x), request);
//    }

}
