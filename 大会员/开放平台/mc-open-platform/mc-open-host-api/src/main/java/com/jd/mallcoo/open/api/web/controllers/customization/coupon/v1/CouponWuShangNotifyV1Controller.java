package com.jd.mallcoo.open.api.web.controllers.customization.coupon.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.customization.coupon.ReceiveUseNotifyParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.service.customization.CouponWuShangNotifyService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 武商券通知接口
 */
@Api(tags = "武商券通知接口")
@RestController
@RequestMapping("CouponWuShang/Notify/V1")
public class CouponWuShangNotifyV1Controller extends BaseController {

    @Autowired
    private CouponWuShangNotifyService couponWuShangNotifyService;

    /**
     * 接收武商券核销通知
     * 每天1100次
     *
     * @param request 核销通知参数
     * @return 处理结果
     */
    @ApiOperation("接收武商券核销通知")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Use")
    public APIResponse<Void> use(@RequestBody ReceiveUseNotifyParam request) {
        return couponWuShangNotifyService.use(request);
    }
}
