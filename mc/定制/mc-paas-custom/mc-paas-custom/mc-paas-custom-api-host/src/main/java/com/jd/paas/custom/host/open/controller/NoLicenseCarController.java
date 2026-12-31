package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.api.contract.request.nolicensecar.NoLicenseCarAccessRequest;
import com.jd.paas.custom.api.contract.response.nolicensecar.NoLicenseCarAccessDTO;
import com.jd.paas.custom.api.core.service.NoLicenseCarService;
import com.jd.paas.custom.common.utils.BizResultUtil;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @Author penghaiqing3
 * @Date 2023/7/10
 * @Desc 无牌车管理控制器
 */
@RestController
@RequestMapping("/NoLicenseCar")
@Api(tags = "无牌车管理")
public class NoLicenseCarController {

    @Autowired
    private NoLicenseCarService noLicenseCarService;

    @RequestMapping(value = "/ProcessAccess", method = RequestMethod.POST)
    @ApiOperation("无牌车出入场")
    public ResultVO<NoLicenseCarAccessDTO> processAccess(
            @RequestBody NoLicenseCarAccessRequest request) {
        return new ResultVO<>(noLicenseCarService.processAccess(request));
    }
}
