package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskUserHistoryService;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskUserRecordService;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.common.annotations.Desensitized;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserHistoryPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserRecordInsertRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserRecordPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserRecordUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserHistoryDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserRecordDTO;
import com.jdd.mallcoo.risk.control.mp.web.core.Permission;
import com.jdd.mallcoo.risk.control.mp.web.interceptor.FileType;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
@Api(tags = "特殊名单用户")
@RestController
public class RiskUserRecordController {

    @Autowired
    private RiskUserRecordService riskUserRecordService;

    @Autowired
    private RiskUserHistoryService riskUserHistoryService;

    @PostMapping("/riskuserrecord/page")
    @ApiOperation("分页查询特殊名单用户列表")
    @CheckPermission(Permission.RISK_USER_RECORD_LIST)
    @Desensitized
    public BizResult<Page<RiskUserRecordDTO>> getPage(@RequestBody @Validated RiskUserRecordPageRequest request) {
        return new BizResult<>(riskUserRecordService.getPage(request));
    }

    @PostMapping("/riskuserrecord/export")
    @ApiOperation("分页查询特殊名单用户列表-导出")
    @CheckPermission(Permission.RISK_USER_RECORD_EXPORT)
    @Desensitized
    public BizResult export(@RequestBody @Validated RiskUserRecordPageRequest request) {
        var res = riskUserRecordService.export(request);
        return new BizResult<>(res);
    }


    @PostMapping("/riskuserrecord/insert")
    @ApiOperation("添加用户到黑白名单")
    @CheckPermission(Permission.RISK_USER_RECORD_EDIT)
    public BizResult insertRiskUserRecord(@RequestBody @Validated RiskUserRecordInsertRequest request) {
        riskUserRecordService.insert(request);
        return new BizResult();
    }

    @PostMapping("/riskuserrecord/update")
    @ApiOperation("调整黑白名单")
    @CheckPermission(Permission.RISK_USER_RECORD_EDIT)
    public BizResult updateBlackWhite(@RequestBody @Validated RiskUserRecordUpdateRequest request) {
        riskUserRecordService.updateBlackWhite(request);
        return new BizResult();
    }

    @PostMapping("/riskuserrecord/upload")
    @CheckPermission(Permission.RISK_BLACKLIST_RULE_IMPORT)
    @FileType({"xlsx", "xls"})
    @ApiOperation("导入特殊名单")
    public BizResult uploadRiskuserrecord(MultipartFile file, @RequestHeader(required = false) Long groupId, @RequestHeader(required = false) Long projectId) throws IOException {
        if (file == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "请使用“下载模板”提供的excel文件作为模板导入");
        }
//        String extension = file.getOriginalFilename();
//        if (extension != null && !extension.toLowerCase().endsWith(".xlsx") && !extension.toLowerCase().endsWith(".xls")) {
//            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "请使用“下载模板”提供的excel文件作为模板导入");
//        }
        if (groupId == null && projectId == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "groupId 和 projectId 至少传一个");
        }

        InputStream inputStream = file.getInputStream();
        if (projectId == null) {
            projectId = 0L;
        }
        riskUserRecordService.uploadRiskUserRecords(groupId, projectId, inputStream);
        return new BizResult();
    }

    @PostMapping("/riskuserrecord/uploadRemove")
    @CheckPermission(Permission.RISK_BLACKLIST_RULE_IMPORT)
    @FileType({"xlsx", "xls"})
    @ApiOperation("批量异常特殊名单")
    public BizResult uploadRemoveRiskUserRecords(MultipartFile file, @RequestHeader(required = false) Long groupId, @RequestHeader(required = false) Long projectId) throws IOException {
        if (file == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "请使用“下载模板”提供的excel文件作为模板导入");
        }
//        String extension = file.getOriginalFilename();
//        if (extension != null && !extension.toLowerCase().endsWith(".xlsx") && !extension.toLowerCase().endsWith(".xls")) {
//            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "请使用“下载模板”提供的excel文件作为模板导入");
//        }
        if (groupId == null && projectId == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "groupId 和 projectId 至少传一个");
        }
        if (projectId == null) {
            projectId = 0L;
        }


        InputStream inputStream = file.getInputStream();
        riskUserRecordService.uploadRemoveRiskUserRecords(groupId, projectId, inputStream);
        return new BizResult();
    }

    @PostMapping("/riskuserhistory/page")
    @ApiOperation("分页查询特殊名单用户标记历史列表")
    @CheckPermission(Permission.RISK_USER_RECORD_LIST)
    public BizResult<Page<RiskUserHistoryDTO>> getRiskUserHistoryPage(@RequestBody @Validated RiskUserHistoryPageRequest request) {
        return new BizResult<>(riskUserHistoryService.getPage(request));
    }
}
