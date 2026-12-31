package com.jd.mallcoo.host.service.controller.v2;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;
import com.jd.mallcoo.service.core.service.coupon.FreezeService;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.param.FreezeAndThawV2Param;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.model.FreezeAndThawV2Model;

/**
 * 券操作相关接口 V2
 */
@RestController
@RequestMapping("Coupon/Operating/v2")
@Api(tags = "券操作相关接口 V2")
public class OperatingV2Controller {

    /**
     * 冻结/解冻 service实例
     */
    @Autowired
    private FreezeService freezeService;

    /**
     * 券冻结与解冻(恢复正常)【支持部分成功 或 全部成功】
     * 可能会返回的Code有：1、2、3、6、649、677
     *
     * @param param 请求参数
     * @return 响应结果
     */
    @PostMapping("FreezeAndThaw")
    @ApiOperation(value = "券冻结与解冻(恢复正常)", notes = "支持部分成功或全部成功；可能返回Code：1、2、3、6、649、677")
    public APIResponse<FreezeAndThawV2Model> freezeAndThaw(@RequestBody FreezeAndThawV2Param param) {
        return freezeService.freezeAndThaw(param);
    }
}