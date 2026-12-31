package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.xgll.MemberbindStatusChangeRequest;
import com.jd.mallcoo.custom.core.service.custom.XGLLService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * @author : penghaiqing3
 * @date : 2023/6/5 10:59
 * @desc : 文件描述
 */
@RestController
@RequestMapping("/Xgll")
@Api(tags = "香格里拉定制接口")
public class XGLLController extends  BaseContoller {

    @Autowired
    private XGLLService xgllService;

    @RequestMapping(value = "/MemberbindStatusChange", method = RequestMethod.POST)
    @ApiOperation("香格里拉会员绑定状态变更通知")
    public BizResult memberBindStatusChange(@RequestBody MemberbindStatusChangeRequest request) {
        return getResult(()->xgllService.memberbindStatusChange(request));
    }

    @ApiOperation("香格里拉会员会员开卡绑定事件")
    @PostMapping("CreateMemberNotify")
    public BizResult<Boolean> CreateMemberNotify(@RequestBody MQOpenOrBindingMallCardModel request) {
        return xgllService.registerXGLLUser(request.getMallID(),request.getUID());
    }
}
