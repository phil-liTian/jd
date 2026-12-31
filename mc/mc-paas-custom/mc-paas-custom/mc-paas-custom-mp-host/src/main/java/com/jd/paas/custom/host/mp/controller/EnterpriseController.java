package com.jd.paas.custom.host.mp.controller;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.EmployeeRelationStatusEnum;
import com.jd.paas.custom.common.enums.EnterpriseArchiveStatusEnum;
import com.jd.paas.custom.common.enums.EnterpriseBlackFlagEnum;
import com.jd.paas.custom.common.enums.EnterpriseBatchImportBizTypeEnum;
import com.jd.paas.custom.common.enums.EnterpriseLevelChangeSourceEnum;
import com.jd.paas.custom.common.enums.EnterpriseLevelEnum;
import com.jd.paas.custom.common.enums.EnterpriseSignStatusEnum;
import com.jd.paas.custom.host.mp.Permission;
import com.jd.paas.custom.mp.contract.request.enterprise.AddEnterpriseEmployeeRelationRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EditEnterpriseBlackFlagRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EditEnterpriseEmployeeRelationRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseBatchImportRecordListRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseBatchImportRecordOperateRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseBatchImportRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseEmployeeBatchImportRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseEmployeeRelationListRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseLevelChangeLogListRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseListRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseMallOptionsRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseOperateRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.MarkEmployeeRelationResignRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.SaveEnterpriseRequest;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseBatchImportRecordDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseEmployeeRelationDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseLevelChangeLogDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseListDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseMallOptionDTO;
import com.jd.paas.custom.mp.core.service.EnterpriseBatchImportService;
import com.jd.paas.custom.mp.core.service.EnterpriseEmployeeService;
import com.jd.paas.custom.mp.core.service.EnterpriseService;
import com.jd.paas.custom.mp.core.service.dto.enterprise.EnterpriseBatchImportRecordExportDto;
import com.jd.paas.custom.mp.core.service.dto.enterprise.EnterpriseEmployeeRelationExportDto;
import com.jd.paas.custom.mp.core.service.dto.enterprise.EnterpriseExportDto;
import com.jd.paas.custom.mp.core.service.dto.enterprise.EnterpriseLevelChangeLogExportDto;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.io.ByteArrayOutputStream;
import java.net.URLEncoder;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Collections;
import java.util.List;
import java.util.stream.Collectors;

import javax.validation.Valid;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc B端企业管理后台接口
 */
@RestController
@RequestMapping("/enterprise")
@Api(tags = "B端企业管理")
public class EnterpriseController {

    private static final DateTimeFormatter STAMP_FMT = DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS");
    private static final DateTimeFormatter DATETIME_FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    private static final DateTimeFormatter DATE_FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd");

    @Autowired
    private EnterpriseService enterpriseService;

    @Autowired
    private EnterpriseEmployeeService enterpriseEmployeeService;

    @Autowired
    private EnterpriseBatchImportService enterpriseBatchImportService;

    //region 企业档案
    @ApiOperation("企业列表")
    @PostMapping("/list")
    @CheckPermission(Permission.ENTERPRISE_LIST_VIEW)
    public BizResult<Pager<EnterpriseListDTO>> list(@RequestBody EnterpriseListRequest request) {
        return enterpriseService.list(request);
    }

    @ApiOperation("集团下项目下拉数据")
    @PostMapping("/mallOptions")
    @CheckPermission(Permission.ENTERPRISE_SAVE)
    public BizResult<List<EnterpriseMallOptionDTO>> mallOptions(@RequestBody EnterpriseMallOptionsRequest request) {
        return enterpriseService.mallOptions(request);
    }

    @ApiOperation("企业详情")
    @PostMapping("/detail")
    @CheckPermission(Permission.ENTERPRISE_DETAIL_VIEW)
    public BizResult<EnterpriseDTO> detail(@RequestBody EnterpriseOperateRequest request) {
        return enterpriseService.detail(request);
    }

    @ApiOperation("企业新增/编辑")
    @PostMapping("/save")
    @CheckPermission(Permission.ENTERPRISE_SAVE)
    public BizResult save(@RequestBody SaveEnterpriseRequest request) {
        return enterpriseService.save(request);
    }

    @ApiOperation("企业停用预览（返回在职员工数，用于二次确认）")
    @PostMapping("/disablePreview")
    @CheckPermission(Permission.ENTERPRISE_TOGGLE)
    public BizResult<Integer> disablePreview(@RequestBody EnterpriseOperateRequest request) {
        return enterpriseService.disablePreview(request);
    }

    @ApiOperation("企业停用（联动在职员工关系变更为非企业员工）")
    @PostMapping("/disable")
    @CheckPermission(Permission.ENTERPRISE_TOGGLE)
    public BizResult disable(@RequestBody EnterpriseOperateRequest request) {
        return enterpriseService.disable(request);
    }

    @ApiOperation("企业启用（不自动恢复员工关系）")
    @PostMapping("/enable")
    @CheckPermission(Permission.ENTERPRISE_TOGGLE)
    public BizResult enable(@RequestBody EnterpriseOperateRequest request) {
        return enterpriseService.enable(request);
    }

    @ApiOperation("企业黑名单编辑（将指定企业标记为黑名单/取消黑名单）")
    @PostMapping("/black/edit")
    @CheckPermission(Permission.ENTERPRISE_BLACK_EDIT)
    public BizResult editBlack(@RequestBody @Valid EditEnterpriseBlackFlagRequest request) {
        return enterpriseService.editBlack(request);
    }

    @ApiOperation("企业列表导出")
    @GetMapping("/export")
    @CheckPermission(Permission.ENTERPRISE_EXPORT)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> export(EnterpriseListRequest request) throws Exception {
        request.setUsePage(false);
        BizResult<Pager<EnterpriseListDTO>> res = enterpriseService.list(request);
        List<EnterpriseListDTO> data = (res != null && res.getData() != null && res.getData().getData() != null)
                ? res.getData().getData() : Collections.emptyList();
        List<EnterpriseExportDto> exportList = data.stream().map(this::toExport).collect(Collectors.toList());
        return easyExcelExport(exportList, EnterpriseExportDto.class, "企业档案-" + nowStamp() + ".xlsx");
    }
    //endregion

    //region 企业员工关系
    @ApiOperation("企业员工关系列表")
    @PostMapping("/employee/list")
    @CheckPermission(Permission.ENTERPRISE_EMPLOYEE_MANAGE)
    public BizResult<Pager<EnterpriseEmployeeRelationDTO>> employeeList(@RequestBody EnterpriseEmployeeRelationListRequest request) {
        return enterpriseEmployeeService.list(request);
    }

    @ApiOperation("新增企业员工关系")
    @PostMapping("/employee/add")
    @CheckPermission(Permission.ENTERPRISE_EMPLOYEE_MANAGE)
    public BizResult employeeAdd(@RequestBody AddEnterpriseEmployeeRelationRequest request) {
        return enterpriseEmployeeService.add(request);
    }

    @ApiOperation("编辑企业员工关系")
    @PostMapping("/employee/edit")
    @CheckPermission(Permission.ENTERPRISE_EMPLOYEE_MANAGE)
    public BizResult employeeEdit(@RequestBody EditEnterpriseEmployeeRelationRequest request) {
        return enterpriseEmployeeService.edit(request);
    }

    @ApiOperation("标记员工离职")
    @PostMapping("/employee/markResigned")
    @CheckPermission(Permission.ENTERPRISE_EMPLOYEE_MANAGE)
    public BizResult employeeMarkResigned(@RequestBody MarkEmployeeRelationResignRequest request) {
        return enterpriseEmployeeService.markResigned(request);
    }

    @ApiOperation("企业员工关系导出")
    @GetMapping("/employee/export")
    @CheckPermission(Permission.ENTERPRISE_EMPLOYEE_EXPORT)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> employeeExport(EnterpriseEmployeeRelationListRequest request) throws Exception {
        request.setUsePage(false);
        BizResult<Pager<EnterpriseEmployeeRelationDTO>> res = enterpriseEmployeeService.list(request);
        List<EnterpriseEmployeeRelationDTO> data = (res != null && res.getData() != null && res.getData().getData() != null)
                ? res.getData().getData() : Collections.emptyList();
        List<EnterpriseEmployeeRelationExportDto> exportList = data.stream().map(this::toEmployeeExport).collect(Collectors.toList());
        return easyExcelExport(exportList, EnterpriseEmployeeRelationExportDto.class, "企业员工关系-" + nowStamp() + ".xlsx");
    }

    @ApiOperation("企业员工关系批量导入")
    @PostMapping("/employee/import")
    @CheckPermission(Permission.ENTERPRISE_EMPLOYEE_IMPORT)
    public BizResult<Long> employeeBatchImport(@RequestBody EnterpriseEmployeeBatchImportRequest request) {
        return enterpriseBatchImportService.submitEmployeeImport(request);
    }
    //endregion

    //region 等级变更记录
    @ApiOperation("企业等级变更记录列表")
    @PostMapping("/levelLog/list")
    @CheckPermission(Permission.ENTERPRISE_LEVEL_LOG_VIEW)
    public BizResult<Pager<EnterpriseLevelChangeLogDTO>> levelLogList(@RequestBody EnterpriseLevelChangeLogListRequest request) {
        return enterpriseService.levelChangeLogList(request);
    }

    @ApiOperation("企业等级变更记录导出")
    @GetMapping("/levelLog/export")
    @CheckPermission(Permission.ENTERPRISE_LEVEL_LOG_EXPORT)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> levelLogExport(EnterpriseLevelChangeLogListRequest request) throws Exception {
        request.setUsePage(false);
        BizResult<Pager<EnterpriseLevelChangeLogDTO>> res = enterpriseService.levelChangeLogList(request);
        List<EnterpriseLevelChangeLogDTO> data = (res != null && res.getData() != null && res.getData().getData() != null)
                ? res.getData().getData() : Collections.emptyList();
        List<EnterpriseLevelChangeLogExportDto> exportList = data.stream().map(this::toLevelLogExport).collect(Collectors.toList());
        return easyExcelExport(exportList, EnterpriseLevelChangeLogExportDto.class, "企业等级变更记录-" + nowStamp() + ".xlsx");
    }
    //endregion

    //region 企业/员工 批量导入
    @ApiOperation("企业批量导入")
    @PostMapping("/import")
    @CheckPermission(Permission.ENTERPRISE_IMPORT)
    public BizResult<Long> batchImport(@RequestBody EnterpriseBatchImportRequest request) {
        return enterpriseBatchImportService.submitImport(request);
    }

    @ApiOperation("企业批量导入记录列表")
    @PostMapping("/importRecord/list")
    @CheckPermission(Permission.ENTERPRISE_IMPORT_RECORD_VIEW)
    public BizResult<Pager<EnterpriseBatchImportRecordDTO>> importRecordList(@RequestBody EnterpriseBatchImportRecordListRequest request) {
        return enterpriseBatchImportService.listRecords(request);
    }

    @ApiOperation("企业批量导入记录取消")
    @PostMapping("/importRecord/cancel")
    @CheckPermission(Permission.ENTERPRISE_IMPORT)
    public BizResult importRecordCancel(@RequestBody EnterpriseBatchImportRecordOperateRequest request) {
        return enterpriseBatchImportService.cancelImport(request);
    }

    @ApiOperation("企业批量导入记录导出")
    @GetMapping("/importRecord/export")
    @CheckPermission(Permission.ENTERPRISE_IMPORT_RECORD_EXPORT)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> importRecordExport(EnterpriseBatchImportRecordListRequest request) throws Exception {
        List<EnterpriseBatchImportRecordExportDto> exportList = enterpriseBatchImportService.buildExportList(request);
        String prefix = request.getBizType() != null && request.getBizType() == EnterpriseBatchImportBizTypeEnum.EMPLOYEE.getCode()
                ? "员工批量导入记录" : "企业批量导入记录";
        return easyExcelExport(exportList, EnterpriseBatchImportRecordExportDto.class, prefix + "-" + nowStamp() + ".xlsx");
    }
    //endregion

    //region 导出辅助
    /**
     * EasyExcel 写入内存流并返回浏览器直下载响应
     */
    private <T> ResponseEntity<byte[]> easyExcelExport(List<T> list, Class<T> clazz, String excelName) throws Exception {
        ByteArrayOutputStream outputStream = new ByteArrayOutputStream();
        ExcelWriter excelWriter = EasyExcel.write(outputStream).build();
        WriteSheet writeSheet = EasyExcel.writerSheet("sheet1").head(clazz).build();
        excelWriter.write(list, writeSheet);
        excelWriter.finish();

        byte[] bytes = outputStream.toByteArray();
        HttpHeaders headers = new HttpHeaders();
        headers.add("Content-Type", "application/x-download");
        headers.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(excelName, "UTF-8"));
        headers.add("Content-Length", String.valueOf(bytes.length));
        return new ResponseEntity<>(bytes, headers, HttpStatus.OK);
    }

    private String nowStamp() {
        return LocalDateTime.now().format(STAMP_FMT);
    }

    private EnterpriseExportDto toExport(EnterpriseListDTO dto) {
        EnterpriseExportDto e = new EnterpriseExportDto();
        e.setEnterpriseName(dto.getEnterpriseName());
        e.setCreditCode(dto.getCreditCode());
        e.setIndustryType(dto.getIndustryType());
        e.setEnterpriseLevelDesc(levelDesc(dto.getEnterpriseLevel()));
        e.setSignStatusDesc(signStatusDesc(dto.getSignStatus()));
        e.setActiveEmployeeCount(dto.getActiveEmployeeCount());
        e.setArchiveStatusDesc(archiveStatusDesc(dto.getArchiveStatus()));
        e.setBlackFlagDesc(blackFlagDesc(dto.getBlackFlag()));
        e.setUpdateTime(dto.getUpdateTime());
        e.setUpdateTimeStr(formatDateTime(dto.getUpdateTime()));
        return e;
    }

    private EnterpriseEmployeeRelationExportDto toEmployeeExport(EnterpriseEmployeeRelationDTO dto) {
        EnterpriseEmployeeRelationExportDto e = new EnterpriseEmployeeRelationExportDto();
        e.setMobile(dto.getMobile());
        e.setUserName(dto.getUserName());
        e.setEmployeeNo(dto.getEmployeeNo());
        e.setPosition(dto.getPosition());
        e.setEntryTime(dto.getEntryTime());
        e.setEntryTimeStr(formatDate(dto.getEntryTime()));
        e.setRelationStatusDesc(relationStatusDesc(dto.getRelationStatus()));
        e.setCreateTime(dto.getCreateTime());
        e.setCreateTimeStr(formatDateTime(dto.getCreateTime()));
        return e;
    }

    private EnterpriseLevelChangeLogExportDto toLevelLogExport(EnterpriseLevelChangeLogDTO dto) {
        EnterpriseLevelChangeLogExportDto e = new EnterpriseLevelChangeLogExportDto();
        e.setFromLevelDesc(levelDesc(dto.getFromLevel()));
        e.setToLevelDesc(levelDesc(dto.getToLevel()));
        e.setChangeSourceDesc(changeSourceDesc(dto.getChangeSource()));
        e.setOperator(dto.getOperator());
        e.setCreateTime(dto.getCreateTime());
        e.setCreateTimeStr(formatDateTime(dto.getCreateTime()));
        e.setRemark(dto.getRemark());
        return e;
    }

    private String formatDateTime(LocalDateTime time) {
        return time == null ? "" : time.format(DATETIME_FMT);
    }

    private String formatDate(LocalDate date) {
        return date == null ? "" : date.format(DATE_FMT);
    }

    private String levelDesc(Integer code) {
        if (code == null) {
            return "";
        }
        EnterpriseLevelEnum e = CommonEnum.getEnumNoThrow(code, EnterpriseLevelEnum.class);
        return e != null ? e.getDesc() : String.valueOf(code);
    }

    private String signStatusDesc(Integer code) {
        if (code == null) {
            return "";
        }
        EnterpriseSignStatusEnum e = CommonEnum.getEnumNoThrow(code, EnterpriseSignStatusEnum.class);
        return e != null ? e.getDesc() : String.valueOf(code);
    }

    private String archiveStatusDesc(Integer code) {
        if (code == null) {
            return "";
        }
        EnterpriseArchiveStatusEnum e = CommonEnum.getEnumNoThrow(code, EnterpriseArchiveStatusEnum.class);
        return e != null ? e.getDesc() : String.valueOf(code);
    }

    private String blackFlagDesc(Integer code) {
        // 历史数据未存该字段时视为非黑名单
        Integer flag = code == null ? 0 : code;
        EnterpriseBlackFlagEnum e = CommonEnum.getEnumNoThrow(flag, EnterpriseBlackFlagEnum.class);
        return e != null ? e.getDesc() : String.valueOf(flag);
    }

    private String relationStatusDesc(Integer code) {
        if (code == null) {
            return "";
        }
        EmployeeRelationStatusEnum e = CommonEnum.getEnumNoThrow(code, EmployeeRelationStatusEnum.class);
        return e != null ? e.getDesc() : String.valueOf(code);
    }

    private String changeSourceDesc(Integer code) {
        if (code == null) {
            return "";
        }
        EnterpriseLevelChangeSourceEnum e = CommonEnum.getEnumNoThrow(code, EnterpriseLevelChangeSourceEnum.class);
        return e != null ? e.getDesc() : String.valueOf(code);
    }
    //endregion
}
