package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.mp.contract.request.GradeRecordSimplePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeRecordSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimple;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimplePageQueryParam;
import com.jd.mallcoo.crm.mp.objmapping.GradeRecordMapping;
import com.jd.mallcoo.crm.mp.service.GradeRecordService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

/**
 * 等级变更记录
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@RestController
@Api(tags = "等级变更记录")
@CheckMaint("XTCRM3.0")
public class GradeRecordController {

    @Resource
    private GradeRecordService gradeRecordService;

    /**
     * 分页查询等级变更记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/graderecord/page")
    @CheckPermission(PermissionList.GRADE_RECORD_LIST)
    @ApiOperation(("分页查询等级变更记录"))
    @Desensitized
    public BizResult<Page<GradeRecordSimpleDTO>> getSimplePage(@RequestBody @Validated GradeRecordSimplePageQueryRequest request) {
        GradeRecordSimplePageQueryParam param = GradeRecordMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        Page<GradeRecordSimple> data = gradeRecordService.getSimplePage(param);

        Page<GradeRecordSimpleDTO> dto = GradeRecordMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询等级变更记录（用户或会员）
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/graderecord/user/page")
    @CheckPermission
    @ApiOperation(("分页查询等级变更记录（用户或会员）"))
    @Desensitized
    public BizResult<Page<GradeRecordSimpleDTO>> getUserMemberPage(@RequestBody @Validated GradeRecordSimplePageQueryRequest request) {
        GradeRecordSimplePageQueryParam param = GradeRecordMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        Page<GradeRecordSimple> data = gradeRecordService.getSimplePage(param);

        Page<GradeRecordSimpleDTO> dto = GradeRecordMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }
    /**
     * 导出升降级记录-集团层
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/graderecord/group/export")
    @CheckPermission(PermissionList.GROUP_GRADE_RECORD_LIST_EXPORT)
    @ApiOperation(("导出升降级记录（用户或会员）-集团层"))
    public BizResult ExportGroupGradeRecord(@RequestBody @Validated GradeRecordSimplePageQueryRequest request) {
        GradeRecordSimplePageQueryParam param = GradeRecordMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        var success= gradeRecordService.ExportGradeRecordList(param);
        return new BizResult(success);
    }
    /**
     * 导出升降级记录-项目层
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/graderecord/project/export")
    @CheckPermission(PermissionList.PROJECT_GRADE_RECORD_LIST_EXPORT)
    @ApiOperation(("导出升降级记录（用户或会员）-项目层"))
    public BizResult ExportProjectGradeRecord(@RequestBody @Validated GradeRecordSimplePageQueryRequest request) {
        GradeRecordSimplePageQueryParam param = GradeRecordMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        var success= gradeRecordService.ExportGradeRecordList(param);
        return new BizResult(success);
    }
}
