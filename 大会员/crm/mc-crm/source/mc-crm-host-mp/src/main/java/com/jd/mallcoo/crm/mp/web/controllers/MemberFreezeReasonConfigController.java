package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.MemberFreezeReasonConfigCreateRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberFreezeReasonConfigUpdateBizStatusRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberFreezeReasonConfigUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberFreezeReasonConfigDTO;
import com.jd.mallcoo.crm.mp.service.MemberFreezeReasonConfigService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@RestController
@Api(tags = "会员冻结原因配置")
@RequestMapping("memberfreezereasonconfig")
@CheckMaint("XTCRM3.0")
public class MemberFreezeReasonConfigController {
    @Autowired
    private MemberFreezeReasonConfigService memberFreezeReasonConfigService;

    @PostMapping("create")
    @CheckPermission(PermissionList.MEMBER_FREEZE_REASON_CONFIG)
    @ApiOperation("新增会员冻结原因配置")
    public BizResult create(@RequestBody @Validated MemberFreezeReasonConfigCreateRequest request) {
        memberFreezeReasonConfigService.insert(request);
        return new BizResult();
    }

    @PostMapping("update")
    @CheckPermission(PermissionList.MEMBER_FREEZE_REASON_CONFIG)
    @ApiOperation("更新会员冻结原因配置")
    public BizResult update(@RequestBody @Validated MemberFreezeReasonConfigUpdateRequest request) {
        memberFreezeReasonConfigService.update(request);
        return new BizResult();
    }

    @PostMapping("update/bizstatus")
    @CheckPermission(PermissionList.MEMBER_FREEZE_REASON_CONFIG)
    @ApiOperation("更新会员冻结原因逻辑状态")
    public BizResult updateBizStatus(@RequestBody @Validated MemberFreezeReasonConfigUpdateBizStatusRequest request){
        memberFreezeReasonConfigService.updateBizStatus(request);
        return new BizResult();
    }

    @GetMapping("getlist")
    @CheckPermission(PermissionList.MEMBER_FREEZE_REASON_CONFIG)
    @ApiOperation("查询会员冻结原因配置列表")
    @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true)
    public BizResult<List<MemberFreezeReasonConfigDTO>> getList(@RequestParam @NotNull Long projectId) {
        return new BizResult<>(memberFreezeReasonConfigService.getList(projectId));
    }
}
