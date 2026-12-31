package com.jd.paas.custom.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.VerifySourceEnum;
import com.jd.paas.custom.host.mp.Permission;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.contract.request.student.BatchVerifyRequest;
import com.jd.paas.custom.mp.contract.request.student.UserVerifyRequest;
import com.jd.paas.custom.mp.contract.request.student.VerifyConfigSaveRequest;
import com.jd.paas.custom.mp.contract.request.student.VerifyRecordListRequest;
import com.jd.paas.custom.mp.contract.response.dto.student.BatchVerifyResultDto;
import com.jd.paas.custom.mp.contract.response.dto.student.StudentVerifyRecordDto;
import com.jd.paas.custom.mp.contract.response.dto.student.VerifyCheckDto;
import com.jd.paas.custom.mp.contract.response.dto.student.VerifyPageSettingDto;
import com.jd.paas.custom.mp.core.service.StudentService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 11:11
 * @Desc 学生认证
 */
@RestController
@RequestMapping("/student")
@Api(tags = "学生认证")
public class StudentController {

    @Autowired
    private StudentService studentService;

    //region 学生认证记录
    /**
     * 学生认证记录
     * @param request
     * @return
     */
    @ApiOperation("学生认证记录")
    @PostMapping(value = "/verifyRecordList")
    @CheckPermission(Permission.VERIFY_RECORD_LIST)
    public BizResult<Pager<StudentVerifyRecordDto>> verifyRecordList(@RequestBody VerifyRecordListRequest request) {
        return studentService.verifyRecordList(request);
    }

    /**
     * 认证校验
     * @param request
     * @return
     */
    @ApiOperation("认证校验")
    @PostMapping(value = "/verifyCheck")
    @CheckPermission(Permission.VERIFY_RECORD_ADD)
    public BizResult<VerifyCheckDto> verifyCheck(@RequestBody UserVerifyRequest request) {
        return studentService.verifyCheck(request);
    }

    /**
     * 认证
     * @param request
     * @return
     */
    @ApiOperation("认证")
    @PostMapping(value = "/verify")
    @CheckPermission(Permission.VERIFY_RECORD_ADD)
    public BizResult verify(@RequestBody UserVerifyRequest request) {
        return studentService.verify(request, VerifySourceEnum.CUSTOMER);
    }

    /**
     * 删除认证
     * @param request
     * @return
     */
    @ApiOperation(value = "删除认证")
    @PostMapping(value = "/deleteVerify")
    @CheckPermission(Permission.VERIFY_RECORD_ADD)
    public BizResult deleteVerify(@RequestBody UserVerifyRequest request) {
        return studentService.deleteVerify(request);
    }

    /**
     * 批量认证
     * @param request
     * @return
     */
    @ApiOperation("批量认证")
    @PostMapping(value = "/batchVerify")
    @CheckPermission(Permission.BATCH_VERIFY)
    public BizResult<BatchVerifyResultDto> batchVerify(@RequestBody BatchVerifyRequest request) {
        return studentService.batchVerify(request);
    }

    /**
     * 认证导出
     * @param request
     * @return
     */
    @ApiOperation(value = "认证导出")
    @PostMapping(value = "/verifyExport")
    @CheckPermission(Permission.VERIFY_RECORD_EXPORT)
    public BizResult verifyExport(@RequestBody VerifyRecordListRequest request) {
        return studentService.verifyExport(request);
    }
    //endregion

    /**
     * 学生认证页面配置
     * @param request
     * @return
     */
    @ApiOperation(value = "学生认证页面配置")
    @PostMapping(value = "/verifyConfig")
    @CheckPermission(Permission.VERIFY_CONFIG_VIEW)
    public BizResult<VerifyPageSettingDto> verifyConfig(@RequestBody BaseMallIdRequest request) {
        return studentService.verifyConfig(request);
    }

    /**
     * 学生认证页面保存
     * @param request
     * @return
     */
    @ApiOperation(value = "学生认证页面保存")
    @PostMapping(value = "/verifyConfigSave")
    @CheckPermission(Permission.VERIFY_CONFIG_SAVE)
    public BizResult verifyConfigSave(@RequestBody VerifyConfigSaveRequest request) {
        return studentService.verifyConfigSave(request);
    }
}
