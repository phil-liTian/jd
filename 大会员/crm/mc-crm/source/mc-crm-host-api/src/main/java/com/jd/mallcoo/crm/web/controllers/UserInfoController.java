package com.jd.mallcoo.crm.web.controllers;

import com.jd.mallcoo.crm.contract.request.GetUserInfoChangeHistoryRequest;
import com.jd.mallcoo.crm.contract.request.GetUserInfoChangeItemRequest;
import com.jd.mallcoo.crm.contract.response.dto.Page;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeHistoryDTO;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeItemDTO;
import com.jd.mallcoo.crm.service.UserInfoService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
@Api(tags = "用户资料")
@RestController
@Validated
public class UserInfoController {

    @Autowired
    private UserInfoService userInfoService;

    @ApiOperation("查询用户资料修改记录")
    @PostMapping("/getUserInfoChangeHistory")
    public BizResult<Page<UserInfoChangeHistoryDTO>> getUserInfoChangeHistory(@RequestBody GetUserInfoChangeHistoryRequest request) {
        return userInfoService.getUserInfoChangeHistory(request);
    }

    @ApiOperation("查询用户资料修改记录明细")
    @PostMapping("/getUserInfoChangeItems")
    public BizResult<Page<UserInfoChangeItemDTO>> getUserInfoChangeItems(@RequestBody GetUserInfoChangeItemRequest request) {
        return userInfoService.getUserInfoChangeItems(request);
    }


}
