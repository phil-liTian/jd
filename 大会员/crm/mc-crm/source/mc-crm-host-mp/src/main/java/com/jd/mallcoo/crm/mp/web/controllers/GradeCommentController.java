package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeCommentConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.service.GradeCommentConfigService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;


/**
 * @author wangchongfei
 * @date 2023-11-23
 */
@RestController
@Api(tags = "升降级备注配置")
public class GradeCommentController {
    @Autowired
    private GradeCommentConfigService gradeCommentConfigervice;

    @PostMapping("gradecomment/switch")
    @ApiOperation("更新升降级备注配置开关")
    @CheckPermission(PermissionList.BONUS_ADANCED_SETTING)
    public BizResult<?> switchGradeComment(@RequestBody @Validated SwitchGradeCommentRequest request) {
        return gradeCommentConfigervice.switchGradeComment(request);
    }

    @PostMapping("gradecomment/list")
    @ApiOperation("升降级备注配置列表")
    @CheckPermission({PermissionList.BONUS_ADANCED_SETTING,PermissionList.MSD_OP})
    public BizResult<Page<GradeCommentConfigDTO>> getGradeCommentConfigList(@RequestBody @Validated GetGradeCommentConfigListRequest request) {
        return gradeCommentConfigervice.getGradeCommentConfigList(request);
    }

    @PostMapping("gradecomment/save")
    @ApiOperation("新增或者更新升降级备注配置")
    @CheckPermission(PermissionList.BONUS_ADANCED_SETTING)
    public BizResult<?> saveGradeComment(@RequestBody @Validated AddUpdateGradeCommentConfigRequest request) {
        return gradeCommentConfigervice.saveGradeComment(request);
    }

    @PostMapping("gradecomment/remove")
    @ApiOperation("移除升降级备注配置")
    @CheckPermission(PermissionList.BONUS_ADANCED_SETTING)
    public BizResult<?> removeGradeComment(@RequestBody @Validated RemoveGradeCommentConfigRequest request) {
        return gradeCommentConfigervice.removeGradeComment(request);
    }
}
