package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryRequest;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.core.service.custom.PJService;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 磐基-函云：销售数据同步
 *
 * @author liupeng
 */
@RestController
@ApiOperation("磐基")
@RequestMapping("PJ")
public class PJController extends BaseContoller {

    @Autowired
    private PJService pjService;

    /**
     * 消费积分事件，上报销售数据给第三方
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/MQConsumeBonus")
    @ApiOperation("消费积分事件推送-销售数据上报")
    @IgnoreResponseBodyAdvice
    public ResultVO<Boolean> MQConsumeBonus(@RequestBody MQConsumeBonus request) {
        return pjService.MQConsumeBonus(request);
    }

    /**
     * 退货退积分事件，上报退货数据给第三方
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/MQReturnBonus")
    @ApiOperation("退货退积分事件推送-退货数据上报")
    @IgnoreResponseBodyAdvice
    public ResultVO<Boolean> MQReturnBonus(@RequestBody MQReturnBonusHistoryRequest request) {
        return pjService.MQReturnBonus(request);
    }
}
