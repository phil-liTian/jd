package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.AddAuthorityClassifyRequest;
import com.jd.mallcoo.open.contract.mpapi.DeleteAuthorityClassifyRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateAuthorityClassifyRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.AuthorityClassifyDTO;
import com.jd.mallcoo.open.core.mp.mongo.open.service.AuthorityClassifyService;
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
@Api(tags = "接口权限分类管理")
@RestController
@RequestMapping("/authorityClassify")
public class AuthorityClassifyController {

    @Autowired
    private AuthorityClassifyService authorityClassifyService;

    @ApiOperation("获取接口权限分类下拉列表")
    @PostMapping("/getDownList")
    public BizResult<List<AuthorityClassifyDTO>> getDownList() {

        return authorityClassifyService.getDownList();
    }

    @ApiOperation("新增接口权限分类配置")
    @PostMapping("/add")
    @CheckPermission(value = PermissionList.ADD_AUTHORITY_CLASSIFY)
    public BizResult add(@RequestBody @Validated AddAuthorityClassifyRequest request) {

        return authorityClassifyService.add(request);
    }

    @ApiOperation("编辑接口权限分类配置")
    @PostMapping("/update")
    @CheckPermission(value = PermissionList.EDIT_AUTHORITY_CLASSIFY)
    public BizResult update(@RequestBody @Validated UpdateAuthorityClassifyRequest request) {

        return authorityClassifyService.update(request);
    }

    @ApiOperation("删除接口权限分类")
    @PostMapping("/delete")
    @CheckPermission(value = PermissionList.DELETE_AUTHORITY_CLASSIFY)
    public BizResult delete(@RequestBody @Validated DeleteAuthorityClassifyRequest request) {

        return authorityClassifyService.delete(request.getId());
    }
}
