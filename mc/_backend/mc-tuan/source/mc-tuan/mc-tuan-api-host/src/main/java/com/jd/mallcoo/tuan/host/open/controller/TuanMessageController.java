package com.jd.mallcoo.tuan.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.request.ApplyTuanMsgRequest;
import com.jd.mallcoo.tuan.api.contract.response.ApplyTuanMsgV2Response;
import com.jd.mallcoo.tuan.api.core.service.ApplyMsgService;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.LoginUtil;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/TuanMessage/")
@Tag(name = "团购提醒")
public class TuanMessageController {

    @Autowired
    private ApplyMsgService msgService;
    ;

    /**
     * 新版本设置开团提醒
     *
     * @param request 开团提醒请求
     * @return 开团提醒响应
     */
    @PostMapping("applyMessageV2")
    @Operation(summary = "新版本设置开团提醒")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<ApplyTuanMsgV2Response> applyMessageV2(@RequestBody ApplyTuanMsgRequest request) {
        ApplyTuanMsgV2Response result;
        if (request.getCanceled()) {
            result = msgService.canceled(LoginUtil.getUserId(), request.getTuanId());
        } else {
            result = msgService.apply(LoginUtil.getUserId(), request.getTuanId());
        }
        return ResultVOUtil.create(result.getApplyResult() ? 1 : -1, result.getApplyResult() ? "成功" : result.getShowLabelMessage(), result);
    }
}
