package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQBonusChangeModel;
import com.jd.mallcoo.custom.contract.base.mq.MQSendCouponRequest;
import com.jd.mallcoo.custom.contract.dto.wushang.GetMemberByMobileOpenRequest;
import com.jd.mallcoo.custom.contract.dto.wushang.BindCardOpenRequest;
import com.jd.mallcoo.custom.core.service.custom.WuShangService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/WuShang")
@Api(tags = "武商服务")
public class WuShangController extends BaseContoller {
    @Autowired
    private WuShangService wuShangService;
    @PostMapping("/sendMISCoupon")
    @ApiOperation("武商发券")
    public BizResult<Boolean> sendMISCoupon(@RequestBody MQSendCouponRequest request) {
        return getResult(x -> wuShangService.sendMISCoupon(x), request);
    }

    @PostMapping("/getBoundCode")
    @ApiOperation("获取武商会员BoundCode")
    public BizResult<Integer> getBoundCode(@RequestBody GetMemberByMobileOpenRequest request) {
        return getResult(x -> wuShangService.getBoundCode(x), request);
    }

    @PostMapping("/bindCardOpen")
    @ApiOperation("武商会员绑定身份证")
    public BizResult<Boolean> getBoundCode(@RequestBody BindCardOpenRequest request) {
        return getResult(x -> wuShangService.bindCardOpen(x), request);
    }

    @PostMapping("/wsMQBonusChange")
    @ApiOperation("武商积分变更")
    public BizResult<Boolean> wsMQBonusChange(@RequestBody MQBonusChangeModel request) {
        return getResultV2(x -> wuShangService.wsMQBonusChange(x), request);
    }

    @PostMapping("/updatePointExchange")
    @ApiOperation("武商积分回流")
    public BizResult<Boolean> updatePointExchange() {
        return getResult(() -> wuShangService.updatePointExchange());
    }

}
