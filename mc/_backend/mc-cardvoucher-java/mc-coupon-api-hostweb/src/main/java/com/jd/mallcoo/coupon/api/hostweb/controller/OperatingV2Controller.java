package com.jd.mallcoo.coupon.api.hostweb.controller;

import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.service.operating.FreezeAndThawService;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.FreezeAndThawV2Param;
import com.jd.mallcoo.cardvoucher.dto.v2.operatingcoupon.model.FreezeAndThawV2Model;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券操作相关接口 V2
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Coupon/Operating/v2")
@Tag(name = "券操作相关接口 V2", description = "券操作相关接口 V2")
public class OperatingV2Controller extends BaseController {

    @Autowired
    private FreezeAndThawService freezeAndThawService;

    /**
     * 券冻结与解冻(恢复正常)【支持部分成功 或 全部成功】
     *
     * @param param 请求参数
     * @return 可能会返回的Code有：1、2、3、6、649、677
     */
    @PostMapping("FreezeAndThaw")
    @Operation(summary = "券冻结与解冻(恢复正常)", description = "券冻结与解冻(恢复正常)【支持部分成功 或 全部成功】，可能会返回的Code有：1、2、3、6、649、677")
    public APIResponse<FreezeAndThawV2Model> freezeAndThaw(@RequestBody FreezeAndThawV2Param param) {
        return freezeAndThawService.freezeAndThaw(param);
    }
}
