package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.AddAuthorityRequest;
import com.jd.mallcoo.open.contract.mpapi.DeleteAuthorityRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateAuthorityRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.AuthorityClassifyDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.core.mp.mongo.open.service.AuthorityService;
import com.jd.mallcoo.open.mp.web.PermissionList;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
@Api(tags = "接口权限管理")
@RestController
@RequestMapping("/authority")
public class AuthorityController {

    @Autowired
    private AuthorityService authorityService;

    @ApiOperation("查询接口权限列表")
    @PostMapping("/getList")
    @CheckPermission(value = PermissionList.QUERY_AUTHORITY)
    public BizResult<List<AuthorityClassifyDTO>> getList() {

        return BizResultBuilder.Success(authorityService.getList());
    }

    @ApiOperation("新增接口权限")
    @PostMapping("/add")
    @CheckPermission(value = PermissionList.ADD_AUTHORITY)
    public BizResult add(@RequestBody @Validated AddAuthorityRequest request) {

        return authorityService.add(request);
    }

    @ApiOperation("编辑接口权限")
    @PostMapping("/update")
    @CheckPermission(value = PermissionList.EDIT_AUTHORITY)
    public BizResult update(@RequestBody @Validated UpdateAuthorityRequest request) {

        return authorityService.update(request);
    }

    @ApiOperation("删除接口权限")
    @PostMapping("/delete")
    @CheckPermission(value = PermissionList.DELETE_AUTHORITY)
    public BizResult delete(@RequestBody @Validated DeleteAuthorityRequest request) {

        return authorityService.delete(request.getId());
    }
}
