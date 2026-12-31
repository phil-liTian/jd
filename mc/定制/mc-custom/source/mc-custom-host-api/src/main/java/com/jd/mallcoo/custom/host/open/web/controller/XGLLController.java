package com.jd.mallcoo.custom.host.open.web.controller;


import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.dto.xgll.*;
import com.jd.mallcoo.custom.core.service.custom.XGLLService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 香格里拉定制
 */
@RestController
@RequestMapping("XGLL")
public class XGLLController extends BaseController {
    @Autowired
    private XGLLService xgllService;

    /**
     * 会员信息绑定初始化(无需code)
     * @param request
     * @return
     */
    @ApiOperation("会员信息绑定初始化(无需code)")
    @PostMapping("userRegisterInitData")
    private BizResult<Boolean> userRegisterInitData(@RequestBody UserRegisterInitDataRequest request) {
        return getResult(x -> xgllService.userRegisterInitData(x), request);
    }

    /**
     * 会员绑定信息(无需code)
     * @param request
     * @return
     */
    @ApiOperation("会员绑定信息(无需code)")
    @PostMapping("userInitData")
    private BizResult<UserInitDataResponse> userInitData(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xgllService.userInitData(x), request);
    }

    /**
     * 用户状态查询(无需code)
     * @param request
     * @return 0:未激活 1:未绑定 2:已绑定
     */
    @ApiOperation("用户状态查询(无需code) 0:未激活 1:未绑定 2:已绑定")
    @PostMapping("slcUserStatus")
    private BizResult<Integer> slcUserStatus(@RequestBody XGLLUserDataRequest request)
    {
        return getResult(x -> xgllService.slcUserStatus(x), request);
    }

    /**
     * slc会员激活(需code)
     * @param request
     * @return
     */
    @ApiOperation("slc会员激活(需code)")
    @PostMapping("slcUserActivite")
    private BizResult<Boolean> slcUserActivite(@RequestBody XGLLUserDataRequest request) {
        return getResult(x -> xgllService.slcUserActivite(x), request);
    }

    /**
     * slc会员（注册）绑定(需code)
     * @param request
     * @return
     */
    @ApiOperation("slc会员（注册）绑定(需code)")
    @PostMapping("slcUserBind")
    private BizResult<Boolean> slcUserBind(@RequestBody XGLLUserDataRequest request) {
        return getResult(x -> xgllService.slcUserBind(x), request);
    }

    /**
     * slc会员解绑(无需code)
     * @param request
     * @return
     */
    @ApiOperation("slc会员解绑(无需code)")
    @PostMapping("slcUserUnbind")
    private BizResult<Boolean> slcUserUnbind(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xgllService.slcUserUnbind(x), request);
    }

    /**
     * slc会员信息(无需code)
     * @param request
     * @return
     */
    @ApiOperation("slc会员信息(无需code)")
    @PostMapping("slcUserInfo")
    private BizResult<XGLLUserDataResponse> slcUserInfo(@RequestBody XGLLUserDataRequest request) {
        return getResult(x -> xgllService.getXGLLUserData(x), request);
    }

    @ApiOperation("slc会员换绑(无需code)")
    @PostMapping("slcExchangeBind")
    public BizResult<Boolean> slcExchangeBind(@RequestBody XGLLUserDataRequest request){
        return getResult(x -> xgllService.slcExchangeBind(x), request);
    }

    /**
     * 积分兑换规则查询
     * @param request
     * @return
     */
    @ApiOperation("积分兑换规则查询")
    @PostMapping("exChangeRule")
    private BizResult<ExChangeRuleResponse> exChangeRule(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xgllService.exChangeRule(x), request);
    }

    /**
     * 积分兑换
     * @param request
     * @return
     */
    @ApiOperation("积分兑换")
    @PostMapping("doExChange")
    private BizResult<Boolean> doExChange(@RequestBody DoExChangeRequest request) {
        return getResult(x -> xgllService.doExChange(x), request);
    }

    /**
     * 清除历史数据
     * @param request
     * @return
     */
    @ApiOperation("会员信息绑定初始化(无需code)")
    @PostMapping("delInitData")
    private BizResult delInitData(@RequestBody IdRequest request) {
        return  xgllService.delInitData(request);
    }
}
