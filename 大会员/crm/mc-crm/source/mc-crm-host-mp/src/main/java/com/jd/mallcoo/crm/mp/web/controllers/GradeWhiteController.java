package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeWhiteExDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeWhiteOpLogExDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.service.GradeWhiteListService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.mp.web.interceptor.FileType;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.multipart.MultipartFile;

import javax.swing.text.StyledEditorKit;
import java.io.IOException;

/**
 * @author yuanchengman
 * @date 2023-02-13
 */
@RestController
@Api(tags = "降级白名单")
public class GradeWhiteController {
    @Autowired
    private GradeWhiteListService gradeWhiteListService;

    @PostMapping("gradewhite/switch")
    @ApiOperation("更新降级白名单配置开关")
    @CheckPermission(PermissionList.GRADE_WHITE_LIST_EDIT)
    public BizResult<?> switchGradeWhite(@RequestBody @Validated SwitchGradeWhiteRequest request) {
        return gradeWhiteListService.switchGradeWhite(request);
    }

    @PostMapping("gradewhite/list")
    @ApiOperation("降级白名单列表")
    @CheckPermission(PermissionList.GRADE_WHITE_LIST)
    public BizResult<Page<GradeWhiteExDTO>> getGradeWhiteList(@RequestBody @Validated GetGradeWhiteListPageRequest request) {
        return gradeWhiteListService.getGradeWhiteList(request);
    }

    @PostMapping("gradewhite/export")
    @ApiOperation("降级白名单导出")
    @CheckPermission(PermissionList.GRADE_WHITE_EXPORT)
    public BizResult<Boolean> export(@RequestBody @Validated GetGradeWhiteListPageRequest request) {
        Boolean export = gradeWhiteListService.export(request);
        return new BizResult<>(export);
    }

    @PostMapping("gradewhite/oplog/list")
    @ApiOperation("降级白名单移除记录列表")
    @CheckPermission(PermissionList.GRADE_WHITE_LIST)
    public BizResult<Page<GradeWhiteOpLogExDTO>> getGradeWhiteOpLogList(@RequestBody @Validated GetGradeWhiteOpLogListRequest request) {
        return gradeWhiteListService.getGradeWhiteOpLogList(request);
    }

    @PostMapping("gradewhite/add")
    @ApiOperation("新增降级白名单")
    @CheckPermission(PermissionList.GRADE_WHITE_LIST_EDIT)
    public BizResult<?> addGradeWhite(@RequestBody @Validated AddGradeWhiteRequest request) {
        return gradeWhiteListService.addGradeWhite(request);
    }

    @PostMapping("gradewhite/remove")
    @ApiOperation("移除降级白名单")
    @CheckPermission(PermissionList.GRADE_WHITE_LIST_EDIT)
    public BizResult<?> removeGradeWhite(@RequestBody @Validated RemoveGradeWhiteRequest request) {
        return gradeWhiteListService.removeGradeWhite(request);
    }

    @PostMapping("gradewhite/upload")
    @ApiOperation("上传降级白名单")
    @CheckPermission(PermissionList.GRADE_WHITE_LIST_EDIT)
    @FileType({"xlsx", "xls"})
    public BizResult<?> uploadGradeWhite(MultipartFile file, @RequestParam("memberPoolId") long memberPoolId) throws IOException {
        return gradeWhiteListService.uploadGradeWhite(memberPoolId, file.getInputStream());
    }

    @PostMapping("gradewhite/removelist")
    @ApiOperation("上传文件移除降级白名单")
    @CheckPermission(PermissionList.GRADE_WHITE_LIST_EDIT)
    @FileType({"xlsx", "xls"})
    public BizResult<?> logDeleteGradeWhite(MultipartFile file, @RequestParam("memberPoolId") long memberPoolId) throws IOException {
        return gradeWhiteListService.removeGradeWhite(memberPoolId, file.getInputStream());
    }
}
