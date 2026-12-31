package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon.PutInCouponInfo;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon.SaveMPSendCouponParam;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 后台发券 API 控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/MPSendCoupon/")
@Tag(name = "后台发券API管理")
@Deprecated
public class MPSendApiCouponController extends BaseController {

//    /**
//     * 保存后台发券信息
//     *
//     * @param param 入参
//     * @return 操作结果
//     */
//    @PostMapping("SaveMPPutInCoupon")
//    @Operation(summary = "保存后台发券信息")
//    public MPResponse saveMPPutInCoupon(@RequestBody SaveMPSendCouponParam param) {
//        MPResponse result = new MPResponse();
//
//        // 入参判断
//        if (param == null || isEmpty(param.getTitle()) ||
//            param.getUserInfoList() == null || param.getUserInfoList().isEmpty() ||
//            param.getCouponInfoList() == null || param.getCouponInfoList().isEmpty()) {
//            result.setCode(Code.ParameterError.getCode());
//            result.setMessage(Code.ParameterError.getDesc());
//            return result;
//        }
//
//        // 修改或删除的数据中投放ID是否存在
//        List<PutInCouponInfo> modifyOrDelCouponList = param.getCouponInfoList().stream()
//                .filter(x -> !x.getIsNewAdd())
//                .collect(Collectors.toList());
//
//        if (!modifyOrDelCouponList.isEmpty()) {
//            PutInCouponInfo findEn = modifyOrDelCouponList.stream()
//                    .filter(x -> x.getPicmid() < 1)
//                    .findFirst()
//                    .orElse(null);
//
//            if (findEn != null) {
//                result.setCode(Code.ParameterError.getCode());
//                result.setMessage(String.format("修改或删除的投放ID等于0[%s]", findEn.getCvrid()));
//                return result;
//            }
//        }
//
//        return result;
//    }
//
//    private boolean isEmpty(String str) {
//        return str == null || str.trim().isEmpty();
//    }
}
