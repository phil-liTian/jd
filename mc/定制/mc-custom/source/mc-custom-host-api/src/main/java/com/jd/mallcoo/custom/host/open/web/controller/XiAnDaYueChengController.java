package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.xadyc.GetFreeSpaceNumByMallIDListResponse;
import com.jd.mallcoo.custom.contract.dto.xadyc.MemberDiscountRequest;
import com.jd.mallcoo.custom.contract.dto.xadyc.MemberDiscountResponse;
import com.jd.mallcoo.custom.core.client.park.dto.GetFreeSpaceNumByMallIDResponse;
import com.jd.mallcoo.custom.core.service.custom.XiAnDaYueChengService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("XADYC")
public class XiAnDaYueChengController extends BaseController {
    @Autowired
    private XiAnDaYueChengService xiAnDaYueChengService;

    @PostMapping("getMemberDiscount")
    public BizResult<Pager<MemberDiscountResponse>> getMemberDiscount(@RequestBody BasePageRequest<MemberDiscountRequest> request) {
        return getResult(x -> xiAnDaYueChengService.getMemberDiscount(x), request);
    }

    /**
     * 查询线下卡等级，更新线上卡等级
     *
     * @param request
     * @return
     */
    @PostMapping("updateMemberCardLevel")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> updateMemberCardLevel(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xiAnDaYueChengService.updateMemberCardLevel(x), request);
    }


    @PostMapping("bindMiniOpenId")
    public BizResult<Boolean> bindMiniOpenId(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xiAnDaYueChengService.bindMiniOpenId(x), request);
    }

    @PostMapping("freeSpaceNum")
    public BizResult<GetFreeSpaceNumByMallIDListResponse<GetFreeSpaceNumByMallIDResponse>> freeSpaceNum(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xiAnDaYueChengService.GetFreeSpaceNumByMallID(x), request);
    }


}
