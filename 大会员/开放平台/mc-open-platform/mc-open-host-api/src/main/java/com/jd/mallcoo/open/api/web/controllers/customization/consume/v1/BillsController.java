package com.jd.mallcoo.open.api.web.controllers.customization.consume.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import io.swagger.annotations.Api;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 消费-单据数据
 * 注意:所有接口都已被注释,今年都没有访问量
 */
@Api(tags = "消费-单据数据")
@RestController
@RequestMapping("Customization/Consume/Bills/V1")
public class BillsController extends BaseController {

    // 获取优惠信息
    // 今年都没有访问量,所以先不翻,by wulefu 2023-11-03
    // @ApiOperation("获取优惠信息")
    // @PostMapping("/Data/Get")
    // public APIResponse<Boolean> dataGet(@RequestBody GetForJoinParam request) {
    //     if (request == null || request.getTradeSerialNo() == null || request.getTradeSerialNo().isEmpty()) {
    //         return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
    //     }
    //     // TODO: return customService.getThirdPartyDiscount(request);
    //     return ResponseBuilder.success();
    // }

    // 核销优惠
    // @ApiOperation("核销优惠")
    // @PostMapping("/Data/Verify")
    // public APIResponse<Boolean> dataVerify(@RequestBody UploadConsumeParam request) {
    //     if (request == null || request.getTradeSerialNo() == null || request.getTradeSerialNo().isEmpty()) {
    //         return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
    //     }
    //     // TODO: return customService.verifyThirdPartyDiscount(request);
    //     return ResponseBuilder.success();
    // }
}
