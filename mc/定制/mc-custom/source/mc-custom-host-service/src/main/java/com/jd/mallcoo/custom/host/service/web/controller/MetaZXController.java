package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUserLoginRequest;
import com.jd.mallcoo.custom.core.service.custom.MetaZXService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-11-07
 */
@RestController
@RequestMapping("MetaZX")
public class MetaZXController extends BaseContoller {

    /**
     * 开绑卡事件
     * @return
     */
    @Autowired
    private MetaZXService metaZXService;

    /**
     * 开绑卡事件
     * @param request
     * @return
     */
    @PostMapping("MQOpenOrBindingMallCard")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return metaZXService.MQOpenOrBindingMallCard(request);
    }

    /**
     * 开绑卡事件
     * @param request
     * @return
     */
    @PostMapping("MQUserLogin")
    public BizResult MQUserLogin(@RequestBody MQUserLoginRequest request) {
        return metaZXService.MQUserLogin(request);
    }
}
