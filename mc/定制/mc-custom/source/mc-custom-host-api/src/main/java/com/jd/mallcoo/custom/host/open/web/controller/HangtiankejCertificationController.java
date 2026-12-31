package com.jd.mallcoo.custom.host.open.web.controller;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import com.jd.mallcoo.custom.contract.dto.hangtiankej.HangtiankejCertStatusResponse;
import com.jd.mallcoo.custom.contract.dto.hangtiankej.HangtiankejHotelCertApplyResponse;
import com.jd.mallcoo.custom.contract.dto.hangtiankej.HangtiankejOfficeCertResponse;
import com.jd.mallcoo.custom.contract.request.hangtiankej.HangtiankejCertStatusRequest;
import com.jd.mallcoo.custom.contract.request.hangtiankej.HangtiankejHotelCertApplyRequest;
import com.jd.mallcoo.custom.contract.request.hangtiankej.HangtiankejOfficeCertRequest;
import com.jd.mallcoo.custom.core.service.custom.HangtiankejCertificationService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;

/**
 * 航天科技认证小程序端Controller（C端API）
 * @author JoyCode
 * @date 2025-03-06
 */
@RestController
@RequestMapping("/HTKJ/Certification")
@Api(tags = "航天科技认证-小程序端")
public class HangtiankejCertificationController extends BaseController {

    @Autowired
    private HangtiankejCertificationService certificationService;

    /**
     * 写字楼自动认证
     * @param request 认证请求
     * @return 认证结果
     */
    @RequestMapping(value = "/OfficeApply", method = RequestMethod.POST)
    @ApiOperation("写字楼自动认证")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<HangtiankejOfficeCertResponse> officeCert(
            @RequestBody HangtiankejOfficeCertRequest request) {
        // 调用服务
        return getResult(r -> certificationService.officeCert(r), request);
    }

    /**
     * 酒店认证申请
     * @param request 认证申请请求
     * @return 申请结果
     */
    @RequestMapping(value = "/HotelApply", method = RequestMethod.POST)
    @ApiOperation("酒店认证申请")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<HangtiankejHotelCertApplyResponse> hotelCertApply(
            @RequestBody HangtiankejHotelCertApplyRequest request) {
        // 调用服务
        return getResult(r -> certificationService.hotelCertApply(r), request);
    }

    /**
     * 查询认证状态（通用）
     * @param request 状态查询请求
     * @return 认证状态
     */
    @RequestMapping(value = "/CertStatus", method = RequestMethod.POST)
    @ApiOperation("查询认证状态")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<HangtiankejCertStatusResponse> certStatus(
            @RequestBody HangtiankejCertStatusRequest request) {
        // 调用服务
        return getResult(r -> certificationService.certStatus(r), request);
    }
}