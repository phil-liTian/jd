package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthAuditRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthGetDetailRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthLogQueryRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthQueryPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthRevokeRequest;
import com.jd.mallcoo.custom.mp.contract.response.xtd3auth.Xtd3AuthLogQueryResponse;
import com.jd.mallcoo.custom.mp.contract.response.xtd3auth.Xtd3AuthQueryPageResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.Xtd3IdentityAuthMpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * 新天地V3 社区身份认证 — 管理后台接口
 */
@RestController
@Api(tags = "新天地V3 社区身份认证管理后台接口")
public class Xtd3IdentityAuthMpController extends BaseController {

    @Autowired
    private Xtd3IdentityAuthMpService xtd3IdentityAuthMpService;

    @ApiOperation("认证审核列表分页查询")
    @PostMapping("/Xtd3IdentityAuth/QueryPage")
    @CheckPermission(PermissionList.XTD3_AUTH_AUDIT)
    public BizResult<Xtd3AuthQueryPageResponse> queryPage(@RequestBody Xtd3AuthQueryPageRequest request) {
        return getResult(x -> xtd3IdentityAuthMpService.queryPage(x), request);
    }

    @ApiOperation("审核操作（通过/拒绝）")
    @PostMapping("/Xtd3IdentityAuth/Audit")
    @CheckPermission(PermissionList.XTD3_AUTH_AUDIT)
    public BizResult<Boolean> audit(@RequestBody Xtd3AuthAuditRequest request) {
        return getResult(x -> xtd3IdentityAuthMpService.audit(x), request);
    }

    @ApiOperation("认证详情")
    @PostMapping("/Xtd3IdentityAuth/GetDetail")
    @CheckPermission(PermissionList.XTD3_AUTH_AUDIT)
    public BizResult<Xtd3AuthQueryPageResponse.AuthItem> getDetail(@RequestBody Xtd3AuthGetDetailRequest request) {
        return getResult(x -> xtd3IdentityAuthMpService.getDetail(x), request);
    }

    @ApiOperation("解除认证")
    @PostMapping("/Xtd3IdentityAuth/Revoke")
    @CheckPermission(PermissionList.XTD3_AUTH_AUDIT)
    public BizResult<Boolean> revoke(@RequestBody Xtd3AuthRevokeRequest request) {
        return getResult(x -> xtd3IdentityAuthMpService.revoke(x), request);
    }

    @ApiOperation("操作日志查询")
    @PostMapping("/Xtd3IdentityAuth/QueryLog")
    @CheckPermission(PermissionList.XTD3_AUTH_AUDIT)
    public BizResult<Xtd3AuthLogQueryResponse> queryLog(@RequestBody Xtd3AuthLogQueryRequest request) {
        return getResult(x -> xtd3IdentityAuthMpService.queryLog(x), request);
    }
}
