package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.AddUserTagRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.BonusListRequest;
import com.jd.mallcoo.custom.contract.response.BonusListResult;
import com.jd.mallcoo.custom.core.client.thirdapi.response.MemberInfoModel;
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberTagByUserIDResponse;
import com.jd.mallcoo.custom.core.client.user.dto.GetNewMallCardPreDeConditionResponse;
import com.jd.mallcoo.custom.core.service.comm.SharedService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@ApiOperation("共用接口")
@RequestMapping("Shared")
public class SharedController extends BaseController  {
    @Autowired
    private SharedService sharedService;

    @PostMapping("BonusList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<BonusListResult> BonusList(@RequestBody BonusListRequest request) {
        return getResult(x -> sharedService.BonusList(x), request);
    }
    @PostMapping("getMember")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<MemberInfoModel> getMember(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> sharedService.getMember(x), request);
    }

    @PostMapping(value = "/GetNewMallCardPreDeCondition")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetNewMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(@RequestBody BaseUserIdRequest request) {
        return getResult(x->sharedService.GetNewMallCardPreDeCondition(x), request);
    }
    @PostMapping(value = "/GetMemberTagByUserID")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetMemberTagByUserIDResponse> GetMemberTagByUserID(@RequestBody BaseUserIdRequest request) {
        return getResult(x->sharedService.GetMemberTagByUserID(x), request);
    }

    @PostMapping(value = "/addUserTag")
    public BizResult<Boolean> addUserTag(@RequestBody AddUserTagRequest request) {
        return getResult(x->sharedService.addUserTag(x), request);
    }
    @PostMapping(value = "/removeUserTag")
    public BizResult<Boolean> removeUserTag(@RequestBody AddUserTagRequest request) {
        return getResult(x->sharedService.removeUserTag(x), request);
    }


}
