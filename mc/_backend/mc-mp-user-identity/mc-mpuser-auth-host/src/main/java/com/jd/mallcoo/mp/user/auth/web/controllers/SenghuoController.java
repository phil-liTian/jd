package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mp.user.service.SenghuoService;
import com.jd.mallcoo.pms.contract.utils.BizResultBuilder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 圣火通知Controller
 */
@Slf4j
@RestController
@RequestMapping("/app/senghuo")
@Api(tags = "圣火通知管理", description = "圣火通知相关API接口")
public class SenghuoController {

    @Autowired
    private SenghuoService senghuoService;

    /**
     * 发送待办通知
     */
    @PostMapping("/send_todo")
    @ApiOperation(value = "发送待办通知", notes = "触发圣火待办通知发送")
    public BizResult<Boolean> sendTodo() {
        log.info("=====> 进入sendTodo方法 <=====");
        try {
            senghuoService.sendTodo();
            log.info("发送待办通知成功");
            return BizResultBuilder.Success(true);
        } catch (Exception e) {
            log.error("发送待办通知失败: {}", e.getMessage(), e);
            return BizResultBuilder.Fail(e.getMessage());
        }
    }
}
