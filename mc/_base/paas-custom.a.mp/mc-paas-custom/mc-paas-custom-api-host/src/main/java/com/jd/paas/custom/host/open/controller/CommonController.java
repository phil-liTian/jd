package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.base.BaseIdRequest;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.GetUserTagsRequest;
import com.jd.paas.custom.api.contract.response.UserExpiredBonusResponse;
import com.jd.paas.custom.api.core.client.biopen.BIOpenService;
import com.jd.paas.custom.api.core.client.biopen.dto.UserTagsRequest;
import com.jd.paas.custom.api.core.client.biopen.dto.UserTagsResponse;
import com.jd.paas.custom.api.core.client.usercenter.dto.UserExpiredBonusModel;
import com.jd.paas.custom.api.core.service.CommonService;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;

import io.swagger.annotations.ApiOperation;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/7/8 15:01
 * @Desc TODO
 */
@RestController
public class CommonController {

    @Autowired
    private BIOpenService biOpenService;
    @Autowired
    private CommonService commonService;

    @RequestMapping(value = "Common/GetUserTags", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<UserTagsResponse.TagItem>> GetUserTags(@RequestBody GetUserTagsRequest request)
    {
        var result = biOpenService.GetUserTags(new UserTagsRequest() {{
            setUid(LoginUtil.getUserId());
            setGroup(request.getGroup());
            setMallID(request.getMallId());
        }});
        return BizResultUtil.success(result.getTags());
    }

    
    /**
     * 获取清零积分
     * @param request
     * @return
     */
    @PostMapping(value = "Common/GetUserExpiredBonus")
    @ApiOperation("获取清零积分")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<UserExpiredBonusResponse> getUserExpiredBonus(@RequestBody BaseMallIdRequest request){
        return  commonService.getUserExpiredBonus(request);
    }

}
