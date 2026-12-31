package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.core.service.custom.ChongBangService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-06-07
 */
@RestController
@RequestMapping("/ChongBang")
@Api(tags = "崇邦集团")
public class ChongBangController extends BaseContoller {
    @Autowired
    private ChongBangService  chongBangService;

    /**
     *开绑卡事件(获取第三方是否之前注销过）
     * @return
     */
    @PostMapping(value = "/MQOpenOrBindingMallCard")
    @ApiOperation("开绑卡事件(获取第三方是否之前注销过）")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return chongBangService.MQOpenOrBindingMallCard(request);
    }
}
