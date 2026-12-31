package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUserLogin;
import com.jd.mallcoo.custom.core.service.custom.JDTianDiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 京东天地控制器
 *
 * @author qianbingshun
 * @date 2026-06-22
 */
@RestController
@RequestMapping("/JDTianDi")
@Api(tags = "京东天地服务")
public class JDTianDiController extends BaseContoller {

    @Autowired
    private JDTianDiService jdTianDiService;

    /**
     * 开绑卡事件推送
     * 新会员注册成功后查询是否为京东Plus会员，如果是则调整等级为PLUS会员
     *
     * @param request 开绑卡消息请求
     * @return 处理结果
     */
    @PostMapping("/MQOpenOrBindingMallCard")
    @ApiOperation("开绑卡事件推送")
    public BizResult mqOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return jdTianDiService.handleOpenOrBindingMallCard(request);
    }

    /**
     * 用户登录事件推送
     * 订阅用户登录成功事件查询当前是否是Plus会员，根据规则处理卡级
     *
     * @param request 用户登录消息请求
     * @return 处理结果
     */
    @PostMapping("/userLogin")
    @ApiOperation("用户登录事件推送")
    public BizResult userLogin(@RequestBody MQUserLogin request) {
        return jdTianDiService.handleUserLoginAsync(request);
    }
}
