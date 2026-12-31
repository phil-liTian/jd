package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.MemberPreDePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPreDeWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.MemberPreDePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberPreDeWrapper;
import com.jd.mallcoo.crm.mp.objmapping.MemberPreDeMapping;
import com.jd.mallcoo.crm.mp.service.MemberPreDeService;
import com.jd.mallcoo.crm.mp.service.MemberPreDeTaskService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;

/**
 * 会员降级进度
 *
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
@RestController
@Api(tags = "会员降级进度")
@CheckMaint("XTCRM3.0")
public class MemberPreDeController {

    @Resource
    private MemberPreDeService memberPreDeService;

    @Resource
    private MemberPreDeTaskService memberPreDeTaskService;

    /**
     * 分页查询会员降级进度列表
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/memberprede/page")
    @CheckPermission(PermissionList.DEGRADE_PROGRESS_LIST)
    @ApiOperation("分页查询会员降级进度列表")
    public BizResult<Page<MemberPreDeWrapperDTO>> getPage(@RequestBody @Validated MemberPreDePageQueryRequest request) {
        MemberPreDePageQueryParam param = MemberPreDeMapping.INSTANCE.toParam(request);
        if (param.getRunTimeEnd() != null) {
            param.setRunTimeEnd(param.getRunTimeEnd().plusSeconds(1));
        }
        Page<MemberPreDeWrapper> data = memberPreDeService.getMemberPreDePage(param);
        Page<MemberPreDeWrapperDTO> dto = MemberPreDeMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 查询计算任务数量
     *
     * @param groupId 集团id
     * @return
     */
    @GetMapping("/memberprede/taskcount")
    @CheckPermission(PermissionList.DEGRADE_PROGRESS_LIST)
    @ApiOperation("查询计算任务数量")
    @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = true)
    public BizResult getPreDeTaskCount(@RequestParam Long groupId) {
        long count = memberPreDeTaskService.getCountByGroupId(groupId);
        return new BizResult(count);
    }

    /**
     * 导出会员降级进度列表
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/memberprede/export")
    @CheckPermission(PermissionList.DEGRADE_PROGRESS_LIST_EXPORT)
    @ApiOperation("导出会员降级进度列表")
    public BizResult<Boolean> export(@RequestBody @Validated MemberPreDePageQueryRequest request) {
        MemberPreDePageQueryParam param = MemberPreDeMapping.INSTANCE.toParam(request);
        if (param.getRunTimeEnd() != null) {
            param.setRunTimeEnd(param.getRunTimeEnd().plusSeconds(1));
        }
        Boolean success = memberPreDeService.export(param);
        return new BizResult<>(success);
    }
}
