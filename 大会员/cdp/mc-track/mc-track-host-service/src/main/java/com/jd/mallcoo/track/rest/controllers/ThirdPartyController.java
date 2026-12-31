package com.jd.mallcoo.track.rest.controllers;

import com.jd.mallcoo.track.service.sender.ISendMsgService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/third/party")
public class ThirdPartyController {
    private final Logger logger = LoggerFactory.getLogger(ThirdPartyController.class);

    private final ISendMsgService sendMsgService;

    public ThirdPartyController(ISendMsgService sendMsgService) {
        this.sendMsgService = sendMsgService;
    }

    /**
     * 神策SDK埋点数据上报
     * 文档地址：<a href="https://manual.sensorsdata.cn/sa/latest/zh_cn/api-150668120.html#id-.%E6%95%B0%E6%8D%AE%E6%8E%A5%E5%85%A5APIv3.0-%E7%BC%96%E7%A0%81">数据接入API-编码</a>
     *
     * @param body 请求体
     */
    @PostMapping({"sensorsdata", "debug"})
    public void sensorsdata(@RequestBody String body) {
        try {
            sendMsgService.sendThirdPartyLogOrigin(body);
        } catch (Exception e) {
            logger.error("第三方埋点发送队列失败，body：\n{}", body, e);
        }
    }
}
