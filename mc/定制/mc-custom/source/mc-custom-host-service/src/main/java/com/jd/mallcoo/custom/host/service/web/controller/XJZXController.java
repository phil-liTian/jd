package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.service.custom.XJZXService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 新嘉中心 - 内部服务接口
 * 提供开/绑卡 MQ 事件处理等定制功能
 */
@RestController
@RequestMapping("/XJZX")
@Api(tags = "新嘉中心内部服务接口")
public class XJZXController extends BaseContoller {

    @Autowired
    private XJZXService xjzxService;

    /**
     * 开/绑卡事件 MQ 推送：
     * 根据消息中的用户信息回查【待升级】扫码记录，对仍满足升级条件的记录调用升级接口补升级。
     *
     * @param request MQ 消息内容（开/绑卡事件模型）
     * @return true 表示处理完成（业务侧无失败抛出），框架据此 ACK
     */
    @PostMapping("/MQOpenOrBindingMallCard")
    @ApiOperation("开/绑卡事件推送（补升级）")
    public BizResult<Boolean> MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardModel request) {
        return getResult(x -> xjzxService.handleOpenOrBindingMallCard(x), request);
    }
}