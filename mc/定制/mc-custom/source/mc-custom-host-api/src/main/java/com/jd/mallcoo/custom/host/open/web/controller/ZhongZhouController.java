package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.dto.zhongzhou.CheckAndUpdateRequest;
import com.jd.mallcoo.custom.contract.dto.zhongzhou.CheckAndUpdateResponse;
import com.jd.mallcoo.custom.core.service.custom.ZhongZhouService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:03
 */
@RestController
@Api(tags = "中洲湾")
@RequestMapping("ZZW")
public class ZhongZhouController extends BaseController {

    @Autowired
    private ZhongZhouService zhongZhouService;

    @RequestMapping(value = "/CheckAndUpdateMallCard", method = RequestMethod.POST)
    @ApiOperation("校验更新卡等级")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CheckAndUpdateResponse> checkAndUpdateMallCard(
            @RequestBody CheckAndUpdateRequest request) {
        return getResult(x->zhongZhouService.checkAndUpdateMallCard(x), request);
    }

}
