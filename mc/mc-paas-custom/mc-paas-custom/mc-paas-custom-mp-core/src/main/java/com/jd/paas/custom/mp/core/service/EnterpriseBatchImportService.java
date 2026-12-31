package com.jd.paas.custom.mp.core.service;

import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.EnterpriseArchiveStatusEnum;
import com.jd.paas.custom.common.enums.EnterpriseBatchImportBizTypeEnum;
import com.jd.paas.custom.common.enums.EnterpriseImportOperateTypeEnum;
import com.jd.paas.custom.common.enums.EnterpriseImportStatusEnum;
import com.jd.paas.custom.common.enums.EnterpriseLevelEnum;
import com.jd.paas.custom.common.enums.EnterpriseSignStatusEnum;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.EmployeeRelationStatusEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.ExcelUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseBatchImportRecordListRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseBatchImportRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseBatchImportRecordOperateRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseEmployeeBatchImportRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseMallOptionsRequest;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseBatchImportRecordDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseMallOptionDTO;
import com.jd.paas.custom.mp.core.repository.mongo.enterprise.EnterpriseBatchImportRecordRepository;
import com.jd.paas.custom.mp.core.repository.mongo.enterprise.EnterpriseEmployeeRelationRepository;
import com.jd.paas.custom.mp.core.repository.mongo.enterprise.EnterpriseRepository;
import com.jd.paas.custom.mp.core.service.dto.enterprise.EnterpriseBatchImportRecordExportDto;
import com.jd.paas.custom.mp.core.service.dto.enterprise.EnterpriseEmployeeImportRowDto;
import com.jd.paas.custom.mp.core.service.dto.enterprise.EnterpriseImportRowDto;
import com.jd.paas.custom.pojo.mongo.enterprise.Enterprise;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseBatchImportRecord;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseEmployeeRelation;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;
import java.util.regex.Pattern;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc B端企业批量导入服务
 */
@Service
@Slf4j
public class EnterpriseBatchImportService {

    private static final DateTimeFormatter DATETIME_FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    private static final DateTimeFormatter STAMP_FMT = DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS");
    private static final Pattern MOBILE_PATTERN = Pattern.compile("^1[3-9]\\d{9}$");
    private static final Pattern CREDIT_CODE_PATTERN = Pattern.compile("^[0-9A-HJ-NPQRTUWXY]{18}$");

    @Autowired
    private EnterpriseBatchImportRecordRepository importRecordRepository;

    @Autowired
    private EnterpriseRepository enterpriseRepository;

    @Autowired
    private EnterpriseEmployeeRelationRepository employeeRelationRepository;

    @Autowired
    private EnterpriseService enterpriseService;

    @Autowired
    private ExecutorService threadPoolExecutor;

    @Value("${upload.service.url}")
    private String uploadServiceUrl;

    @Value("${oss.domain.url}")
    private String ossDomainUrl;

    /**
     * 提交批量导入
     */
    public BizResult<Long> submitImport(EnterpriseBatchImportRequest request) {
        Long groupId = enterpriseService.resolveGroupId(request.getMallId(), request.getGroupId());
        CMSUserDTO currentUser = ServiceUtil.currentUser();

        EnterpriseBatchImportRecord record = new EnterpriseBatchImportRecord();
        record.setGroupId(groupId);
        record.setBizType(EnterpriseBatchImportBizTypeEnum.ENTERPRISE.getCode());
        record.setEnterpriseId(null);
        record.setOperateType(EnterpriseImportOperateTypeEnum.ADD.getCode());
        record.setFileName(request.getFileName());
        record.setFileUrl(request.getFileUrl());
        record.setStatus(EnterpriseImportStatusEnum.QUEUED.getCode());
        record.setTotalCount(0);
        record.setExecutedCount(0);
        record.setSuccessCount(0);
        record.setFailCount(0);
        ServiceUtil.defaultVal(record);
        EnterpriseBatchImportRecord saved = importRecordRepository.saveEntity(record);
        if (saved == null) {
            throw new BizException("创建导入记录失败");
        }

        long recordId = saved.getId();
        long operatorId = currentUser.getId();
        String operatorName = currentUser.getName();
        CompletableFuture.runAsync(() -> processImport(recordId, operatorId, operatorName), threadPoolExecutor);
        return BizResultUtil.success(recordId);
    }

    /**
     * 异步处理导入（操作人由调用方传入，避免异步线程丢失登录态上下文）
     */
    private void processImport(long recordId, long operatorId, String operatorName) {

        EnterpriseBatchImportRecord record = importRecordRepository.findById(recordId);
        if (record == null) {
            log.error("导入记录不存在: {}", recordId);
            return;
        }
        // 取消校验
        if (record.getStatus() != null
                && record.getStatus() == EnterpriseImportStatusEnum.CANCELLED.getCode()) {
            return;
        }
        importRecordRepository.updateStatus(recordId, EnterpriseImportStatusEnum.PROCESSING.getCode(),
                operatorId, operatorName);

        try {
            // 解析Excel
            List<EnterpriseImportRowDto> rows = ExcelUtil.readExcelFromUrl(record.getFileUrl(), EnterpriseImportRowDto.class);
            if (CollectionUtils.isEmpty(rows)) {
                importRecordRepository.updateProgress(recordId,
                        EnterpriseImportStatusEnum.FAILED.getCode(), 0, 0, 0, 0,
                        "文件内容解析为空", operatorId, operatorName);
                return;
            }
            int total = rows.size();
            importRecordRepository.updateProgress(recordId, null, total, 0, 0, 0, null, operatorId, operatorName);

            Long groupId = record.getGroupId();
            // 关联项目名称->ID映射（集团层）
            Map<String, Long> mallNameIdMap = buildMallNameIdMap(groupId);

            int successCount = 0;
            int failCount = 0;
            List<EnterpriseImportRowDto> failRows = new ArrayList<>();
            int executed = 0;

            for (EnterpriseImportRowDto row : rows) {
                // 取消校验
                EnterpriseBatchImportRecord latest = importRecordRepository.findById(recordId);
                if (latest != null && latest.getStatus() != null
                        && latest.getStatus() == EnterpriseImportStatusEnum.CANCELLED.getCode()) {
                    return;
                }
                executed++;
                String errMsg = validateAndEnrichRow(row, groupId, mallNameIdMap);
                if (errMsg != null) {
                    failCount++;
                    row.setRowIndex(executed);
                    row.setFailReason(errMsg);
                    log.warn("批量导入第{}行校验失败: {}", executed, errMsg);
                    failRows.add(row);
                    importRecordRepository.updateProgress(recordId, null, null, executed, successCount, failCount,
                            null, operatorId, operatorName);
                    continue;
                }
                try {
                    createEnterpriseFromImport(row, groupId, operatorId, operatorName);
                    successCount++;
                } catch (Exception e) {
                    failCount++;
                    String reason = "落库失败：" + e.getMessage();
                    row.setRowIndex(executed);
                    row.setFailReason(reason);
                    log.error("批量导入第{}行落库失败: {}", executed, e.getMessage(), e);
                    failRows.add(row);
                }
                importRecordRepository.updateProgress(recordId, null, null, executed, successCount, failCount,
                        null, operatorId, operatorName);
            }

            // 异常文件
            String failFileUrl = null;
            String failFileName = null;
            if (!failRows.isEmpty()) {
                failFileName = "企业导入异常数据-" + LocalDateTime.now().format(STAMP_FMT) + ".xlsx";
                failFileUrl = uploadFailRowsExcel(failRows, EnterpriseImportRowDto.class, failFileName);
            }

            int finalStatus = failCount == 0
                    ? EnterpriseImportStatusEnum.COMPLETED.getCode()
                    : (successCount == 0
                        ? EnterpriseImportStatusEnum.FAILED.getCode()
                        : EnterpriseImportStatusEnum.COMPLETED.getCode());
            String errorMsg = failCount > 0
                    ? "共" + total + "条，成功" + successCount + "条，失败" + failCount + "条"
                    : "共" + total + "条，全部成功";
            importRecordRepository.updateProgress(recordId, finalStatus, null, executed, successCount, failCount,
                    errorMsg, operatorId, operatorName);
            if (StringUtils.isNotBlank(failFileUrl)) {
                importRecordRepository.updateFailFile(recordId, failFileUrl, failFileName, operatorId, operatorName);
            }
        } catch (Exception e) {
            log.error("批量导入处理异常 recordId={}", recordId, e);
            importRecordRepository.updateProgress(recordId,
                    EnterpriseImportStatusEnum.FAILED.getCode(), null, null, null, null,
                    "处理异常：" + e.getMessage(), operatorId, operatorName);
        }
    }

    /**
     * 行级校验与字段填充（返回非空表示校验失败原因）
     */
    private String validateAndEnrichRow(EnterpriseImportRowDto row, Long groupId, Map<String, Long> mallNameIdMap) {
        if (StringUtils.isBlank(row.getEnterpriseName())) {
            return "企业名称不能为空";
        }
        if (row.getEnterpriseName().length() > 100) {
            return "企业名称超过100字符";
        }
        if (StringUtils.isBlank(row.getCreditCode())) {
            return "统一社会信用代码不能为空";
        }
        if (!CREDIT_CODE_PATTERN.matcher(row.getCreditCode()).matches()) {
            return "统一社会信用代码格式不正确（需18位）";
        }
        Enterprise exists = enterpriseRepository.findByCreditCode(groupId, row.getCreditCode(), 0L);
        if (exists != null) {
            return "统一社会信用代码已存在";
        }
        if (StringUtils.isNotBlank(row.getContactName()) && row.getContactName().length() > 50) {
            return "联系人姓名超过50字符";
        }
        if (StringUtils.isNotBlank(row.getContactPhone())
                && !MOBILE_PATTERN.matcher(row.getContactPhone()).matches()) {
            return "联系电话手机号格式不正确";
        }
        Integer signStatus = parseSignStatus(row.getSignStatusDesc());
        if (signStatus == null) {
            return "签约状态不合法（合作中/待签约/已终止）";
        }
        Integer enterpriseLevel = parseEnterpriseLevel(row.getEnterpriseLevelDesc());
        if (enterpriseLevel == null) {
            return "企业等级不合法（注册企业会员/高级企业会员）";
        }
        // 合同有效期
        LocalDateTime contractStart = parseDateTime(row.getContractStartTimeStr());
        LocalDateTime contractEnd = parseDateTime(row.getContractEndTimeStr());
        if (StringUtils.isNotBlank(row.getContractStartTimeStr()) && contractStart == null) {
            return "合同有效期-开始格式不正确";
        }
        if (StringUtils.isNotBlank(row.getContractEndTimeStr()) && contractEnd == null) {
            return "合同有效期-结束格式不正确";
        }
        // 关联项目
        List<Long> relatedMallIds = parseRelatedMallIds(row.getRelatedMallNames(), mallNameIdMap);
        row.setRelatedMallIds(relatedMallIds);
        return null;
    }

    /**
     * 落库单条企业（复用 Enterprise 逻辑）
     */
    private void createEnterpriseFromImport(EnterpriseImportRowDto row, Long groupId, long operatorId, String operatorName) {
        Integer signStatus = parseSignStatus(row.getSignStatusDesc());
        Integer enterpriseLevel = parseEnterpriseLevel(row.getEnterpriseLevelDesc());

        Enterprise enterprise = new Enterprise();
        enterprise.setGroupId(groupId);
        enterprise.setEnterpriseName(row.getEnterpriseName());
        enterprise.setCreditCode(row.getCreditCode());
        enterprise.setIndustryType(row.getIndustryType());
        enterprise.setContactName(row.getContactName());
        enterprise.setContactPhone(row.getContactPhone());
        enterprise.setSignStatus(signStatus);
        enterprise.setContractStartTime(parseDateTime(row.getContractStartTimeStr()));
        enterprise.setContractEndTime(parseDateTime(row.getContractEndTimeStr()));
        enterprise.setEnterpriseLevel(enterpriseLevel);
        enterprise.setRelatedMallIds(CollectionUtils.isNotEmpty(row.getRelatedMallIds()) ? row.getRelatedMallIds() : null);
        enterprise.setArchiveStatus(EnterpriseArchiveStatusEnum.ACTIVE.getCode());
        // 异步上下文可能无登录态，手动填充审计字段
        enterprise.setCreateTime(LocalDateTime.now());
        enterprise.setCreatorId(operatorId);
        enterprise.setCreator(operatorName);
        enterprise.setUpdateTime(LocalDateTime.now());
        enterprise.setUpdatorId(operatorId);
        enterprise.setUpdator(operatorName);
        enterprise.setDel(false);
        Enterprise saved = enterpriseRepository.saveEntity(enterprise);
        if (saved == null) {
            throw new BizException("新增企业失败");
        }
    }

    private Integer parseSignStatus(String desc) {
        if (StringUtils.isBlank(desc)) {
            return null;
        }
        for (EnterpriseSignStatusEnum e : EnterpriseSignStatusEnum.values()) {
            if (e.getDesc().equals(desc.trim())) {
                return e.getCode();
            }
        }
        return null;
    }

    private Integer parseEnterpriseLevel(String desc) {
        if (StringUtils.isBlank(desc)) {
            return null;
        }
        for (EnterpriseLevelEnum e : EnterpriseLevelEnum.values()) {
            if (e.getDesc().equals(desc.trim())) {
                return e.getCode();
            }
        }
        return null;
    }

    private LocalDateTime parseDateTime(String str) {
        if (StringUtils.isBlank(str)) {
            return null;
        }
        try {
            if (str.length() > 10) {
                return LocalDateTime.parse(str, DATETIME_FMT);
            }
            return LocalDateTime.parse(str + " 00:00:00", DATETIME_FMT);
        } catch (Exception e) {
            return null;
        }
    }

    private List<Long> parseRelatedMallIds(String namesStr, Map<String, Long> mallNameIdMap) {
        if (StringUtils.isBlank(namesStr) || mallNameIdMap.isEmpty()) {
            return Collections.emptyList();
        }
        List<Long> ids = new ArrayList<>();
        for (String name : namesStr.split("[;；,，]")) {
            String trimmed = name.trim();
            if (StringUtils.isBlank(trimmed)) {
                continue;
            }
            Long id = mallNameIdMap.get(trimmed);
            if (id != null) {
                ids.add(id);
            }
        }
        return ids;
    }

    /**
     * 构建集团下项目 名称->ID 映射
     */
    private Map<String, Long> buildMallNameIdMap(Long groupId) {
        Map<String, Long> map = new HashMap<>();
        try {
            EnterpriseMallOptionsRequest req = new EnterpriseMallOptionsRequest();
            req.setMallId(0L);
            req.setGroupId(groupId);
            BizResult<List<EnterpriseMallOptionDTO>> res = enterpriseService.mallOptions(req);
            if (res != null && res.getData() != null) {
                for (EnterpriseMallOptionDTO o : res.getData()) {
                    map.put(o.getName(), o.getId());
                }
            }
        } catch (Exception e) {
            log.warn("构建项目名称映射失败: {}", e.getMessage());
        }
        return map;
    }

    /**
     * 异常行Excel上传文件中心，返回下载URL（泛化，支持不同行DTO类型）
     */
    private <T> String uploadFailRowsExcel(List<T> failRows, Class<T> clazz, String fileName) {
        java.io.File tmpFile = null;
        try {
            // 先写到本地临时文件
            String localFilePath = "/tmp/enterprise/" + fileName;
            tmpFile = new java.io.File(localFilePath);
            if (!tmpFile.getParentFile().exists()) {
                tmpFile.getParentFile().mkdirs();
            }
            EasyExcel.write(localFilePath, clazz).sheet("sheet1").doWrite(failRows);

            // 上传文件中心（沿用 DownloadService 的 UploadUtil 模式）
            UploadUtil uploadUtil = new UploadUtil();
            FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
            if (fileRes != null && StringUtils.isBlank(fileRes.getErr())) {
                // 文件中心返回的域名（如 http://oss）替换为对外的 oss.domain.url 域名后落库
                return replaceOssDomain(fileRes.getFullPath());
            }
            log.error("上传异常文件失败: {}", fileRes != null ? fileRes.getErr() : "null");
        } catch (Exception e) {
            log.error("上传异常文件异常: {}", e.getMessage(), e);
        } finally {
            if (tmpFile != null && tmpFile.exists()) {
                try {
                    tmpFile.delete();
                } catch (Exception ignored) {
                }
            }
        }
        return null;
    }

    /**
     * 将文件中心返回的完整路径（如 http://oss/public/xxx.xlsx）中的域名替换为 oss.domain.url 配置的域名
     * 例：http://oss/public/xxx.xlsx -> https://oss-t.mallcoo.cn/public/xxx.xlsx
     */
    private String replaceOssDomain(String fullPath) {
        if (StringUtils.isBlank(fullPath) || StringUtils.isBlank(ossDomainUrl)) {
            log.warn("oss.domain.url 未配置或为空，异常文件URL不做域名替换，fullPath={}, ossDomainUrl=[{}]", fullPath, ossDomainUrl);
            return fullPath;
        }
        int schemeIdx = fullPath.indexOf("//");
        if (schemeIdx < 0) {
            return fullPath;
        }
        int pathIdx = fullPath.indexOf('/', schemeIdx + 2);
        if (pathIdx < 0) {
            return fullPath;
        }
        String path = fullPath.substring(pathIdx);
        String replaced = StringUtils.removeEnd(ossDomainUrl, "/") + path;
        log.info("异常文件URL域名替换: {} -> {}", fullPath, replaced);
        return replaced;
    }

    /**
     * 导入记录列表
     */
    public BizResult<Pager<EnterpriseBatchImportRecordDTO>> listRecords(EnterpriseBatchImportRecordListRequest request) {
        Long groupId = enterpriseService.resolveGroupId(request.getMallId(), request.getGroupId());
        Pager<EnterpriseBatchImportRecord> page = importRecordRepository.findPage(request, groupId);
        List<EnterpriseBatchImportRecordDTO> dtoList = ModelConverterUtil.toVos(page.getData(), EnterpriseBatchImportRecordDTO.class);
        if (CollectionUtils.isNotEmpty(dtoList)) {
            for (EnterpriseBatchImportRecordDTO dto : dtoList) {
                dto.setBizTypeDesc(bizTypeDesc(dto.getBizType()));
                dto.setOperateTypeDesc(operateTypeDesc(dto.getOperateType()));
                dto.setStatusDesc(statusDesc(dto.getStatus()));
            }
        }
        Pager<EnterpriseBatchImportRecordDTO> result = new Pager<>(page.getPageIndex(), page.getPageSize(), page.getTotalCount(), dtoList);
        return BizResultUtil.success(result);
    }

    /**
     * 取消导入（仅未开始/排队中/处理中可取消）
     */
    public BizResult cancelImport(EnterpriseBatchImportRecordOperateRequest request) {
        EnterpriseBatchImportRecord record = importRecordRepository.findById(request.getId());
        if (record == null) {
            throw new BizException("导入记录不存在");
        }
        Integer status = record.getStatus();
        if (status != null
                && (status == EnterpriseImportStatusEnum.NOT_STARTED.getCode()
                || status == EnterpriseImportStatusEnum.QUEUED.getCode()
                || status == EnterpriseImportStatusEnum.PROCESSING.getCode())) {
            CMSUserDTO currentUser = ServiceUtil.currentUser();
            importRecordRepository.updateStatus(request.getId(),
                    EnterpriseImportStatusEnum.CANCELLED.getCode(),
                    currentUser.getId(), currentUser.getName());
            return BizResultUtil.success();
        }
        throw new BizException("当前状态不可取消");
    }

    /**
     * 导入记录导出数据（供 Controller 调用）
     */
    public List<EnterpriseBatchImportRecordExportDto> buildExportList(EnterpriseBatchImportRecordListRequest request) {
        request.setUsePage(false);
        Pager<EnterpriseBatchImportRecord> page = importRecordRepository.findPage(request,
                enterpriseService.resolveGroupId(request.getMallId(), request.getGroupId()));
        List<EnterpriseBatchImportRecord> list = page.getData();
        if (CollectionUtils.isEmpty(list)) {
            return Collections.emptyList();
        }
        List<EnterpriseBatchImportRecordExportDto> result = new ArrayList<>();
        for (EnterpriseBatchImportRecord r : list) {
            EnterpriseBatchImportRecordExportDto e = new EnterpriseBatchImportRecordExportDto();
            e.setCreateTimeStr(formatDateTime(r.getCreateTime()));
            e.setOperateTypeDesc(operateTypeDesc(r.getOperateType()));
            e.setFileName(r.getFileName());
            e.setStatusDesc(statusDesc(r.getStatus()));
            e.setExecutedCount(r.getExecutedCount());
            e.setTotalCount(r.getTotalCount());
            e.setExecutedTotal((r.getExecutedCount() == null ? 0 : r.getExecutedCount())
                    + "/" + (r.getTotalCount() == null ? 0 : r.getTotalCount()));
            e.setErrorMsg(r.getErrorMsg());
            e.setFailFileName(r.getFailFileName());
            e.setCreator(r.getCreator());
            e.setUpdator(r.getUpdator());
            e.setUpdateTimeStr(formatDateTime(r.getUpdateTime()));
            result.add(e);
        }
        return result;
    }

    private String operateTypeDesc(Integer code) {
        if (code == null) {
            return "";
        }
        EnterpriseImportOperateTypeEnum e = CommonEnum.getEnumNoThrow(code, EnterpriseImportOperateTypeEnum.class);
        return e != null ? e.getDesc() : String.valueOf(code);
    }

    private String bizTypeDesc(Integer code) {
        if (code == null) {
            return "";
        }
        EnterpriseBatchImportBizTypeEnum e = CommonEnum.getEnumNoThrow(code, EnterpriseBatchImportBizTypeEnum.class);
        return e != null ? e.getDesc() : String.valueOf(code);
    }

    private String statusDesc(Integer code) {
        if (code == null) {
            return "";
        }
        EnterpriseImportStatusEnum e = CommonEnum.getEnumNoThrow(code, EnterpriseImportStatusEnum.class);
        return e != null ? e.getDesc() : String.valueOf(code);
    }

    private String formatDateTime(LocalDateTime time) {
        return time == null ? "" : time.format(DATETIME_FMT);
    }

    // ==================== 企业员工关系批量导入 ====================

    /**
     * 提交员工关系批量导入
     */
    public BizResult<Long> submitEmployeeImport(EnterpriseEmployeeBatchImportRequest request) {
        Enterprise enterprise = enterpriseRepository.findById(request.getEnterpriseId());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        if (enterprise.getArchiveStatus() != null
                && enterprise.getArchiveStatus() == EnterpriseArchiveStatusEnum.INACTIVE.getCode()) {
            throw new BizException("企业档案已失效，不可导入员工关系");
        }
        Long groupId = enterpriseService.resolveGroupId(request.getMallId(), request.getGroupId());
        CMSUserDTO currentUser = ServiceUtil.currentUser();

        EnterpriseBatchImportRecord record = new EnterpriseBatchImportRecord();
        record.setGroupId(groupId);
        record.setBizType(EnterpriseBatchImportBizTypeEnum.EMPLOYEE.getCode());
        record.setEnterpriseId(enterprise.getId());
        record.setOperateType(EnterpriseImportOperateTypeEnum.ADD.getCode());
        record.setFileName(request.getFileName());
        record.setFileUrl(request.getFileUrl());
        record.setStatus(EnterpriseImportStatusEnum.QUEUED.getCode());
        record.setTotalCount(0);
        record.setExecutedCount(0);
        record.setSuccessCount(0);
        record.setFailCount(0);
        ServiceUtil.defaultVal(record);
        EnterpriseBatchImportRecord saved = importRecordRepository.saveEntity(record);
        if (saved == null) {
            throw new BizException("创建导入记录失败");
        }

        long recordId = saved.getId();
        long operatorId = currentUser.getId();
        String operatorName = currentUser.getName();
        CompletableFuture.runAsync(
                () -> processEmployeeImport(recordId, enterprise.getId(), groupId, operatorId, operatorName),
                threadPoolExecutor);
        return BizResultUtil.success(recordId);
    }

    /**
     * 异步处理员工关系导入
     */
    private void processEmployeeImport(long recordId, long enterpriseId, Long groupId,
                                      long operatorId, String operatorName) {
        EnterpriseBatchImportRecord record = importRecordRepository.findById(recordId);
        if (record == null) {
            log.error("员工导入记录不存在: {}", recordId);
            return;
        }
        if (record.getStatus() != null
                && record.getStatus() == EnterpriseImportStatusEnum.CANCELLED.getCode()) {
            return;
        }
        importRecordRepository.updateStatus(recordId, EnterpriseImportStatusEnum.PROCESSING.getCode(),
                operatorId, operatorName);

        try {
            List<EnterpriseEmployeeImportRowDto> rows = ExcelUtil.readExcelFromUrl(
                    record.getFileUrl(), EnterpriseEmployeeImportRowDto.class);
            if (CollectionUtils.isEmpty(rows)) {
                importRecordRepository.updateProgress(recordId,
                        EnterpriseImportStatusEnum.FAILED.getCode(), 0, 0, 0, 0,
                        "文件内容解析为空", operatorId, operatorName);
                return;
            }
            int total = rows.size();
            importRecordRepository.updateProgress(recordId, null, total, 0, 0, 0, null, operatorId, operatorName);

            int successCount = 0;
            int failCount = 0;
            List<EnterpriseEmployeeImportRowDto> failRows = new ArrayList<>();
            int executed = 0;

            for (EnterpriseEmployeeImportRowDto row : rows) {
                EnterpriseBatchImportRecord latest = importRecordRepository.findById(recordId);
                if (latest != null && latest.getStatus() != null
                        && latest.getStatus() == EnterpriseImportStatusEnum.CANCELLED.getCode()) {
                    return;
                }
                executed++;
                String errMsg = validateEmployeeRow(row, enterpriseId);
                if (errMsg != null) {
                    failCount++;
                    row.setRowIndex(executed);
                    row.setFailReason(errMsg);
                    log.warn("员工导入第{}行校验失败: {}", executed, errMsg);
                    failRows.add(row);
                    importRecordRepository.updateProgress(recordId, null, null, executed, successCount, failCount,
                            null, operatorId, operatorName);
                    continue;
                }
                try {
                    createEmployeeRelationFromImport(row, enterpriseId, groupId, operatorId, operatorName);
                    successCount++;
                } catch (Exception e) {
                    failCount++;
                    String reason = "落库失败：" + e.getMessage();
                    row.setRowIndex(executed);
                    row.setFailReason(reason);
                    log.error("员工导入第{}行落库失败: {}", executed, e.getMessage(), e);
                    failRows.add(row);
                }
                importRecordRepository.updateProgress(recordId, null, null, executed, successCount, failCount,
                        null, operatorId, operatorName);
            }

            String failFileUrl = null;
            String failFileName = null;
            if (!failRows.isEmpty()) {
                failFileName = "员工导入异常数据-" + LocalDateTime.now().format(STAMP_FMT) + ".xlsx";
                failFileUrl = uploadFailRowsExcel(failRows, EnterpriseEmployeeImportRowDto.class, failFileName);
            }

            int finalStatus = failCount == 0
                    ? EnterpriseImportStatusEnum.COMPLETED.getCode()
                    : (successCount == 0
                        ? EnterpriseImportStatusEnum.FAILED.getCode()
                        : EnterpriseImportStatusEnum.COMPLETED.getCode());
            String errorMsg = failCount > 0
                    ? "共" + total + "条，成功" + successCount + "条，失败" + failCount + "条"
                    : "共" + total + "条，全部成功";
            importRecordRepository.updateProgress(recordId, finalStatus, null, executed, successCount, failCount,
                    errorMsg, operatorId, operatorName);
            if (StringUtils.isNotBlank(failFileUrl)) {
                importRecordRepository.updateFailFile(recordId, failFileUrl, failFileName, operatorId, operatorName);
            }
        } catch (Exception e) {
            log.error("员工导入处理异常 recordId={}", recordId, e);
            importRecordRepository.updateProgress(recordId,
                    EnterpriseImportStatusEnum.FAILED.getCode(), null, null, null, null,
                    "处理异常：" + e.getMessage(), operatorId, operatorName);
        }
    }

    /**
     * 员工行级校验（返回非空表示校验失败原因）
     */
    private String validateEmployeeRow(EnterpriseEmployeeImportRowDto row, long enterpriseId) {
        if (StringUtils.isBlank(row.getMobile())) {
            return "用户手机号不能为空";
        }
        if (!MOBILE_PATTERN.matcher(row.getMobile()).matches()) {
            return "用户手机号格式不正确";
        }
        if (StringUtils.isNotBlank(row.getUserName()) && row.getUserName().length() > 50) {
            return "用户姓名超过50字符";
        }
        if (StringUtils.isNotBlank(row.getEmployeeNo()) && row.getEmployeeNo().length() > 50) {
            return "员工工号超过50字符";
        }
        if (StringUtils.isNotBlank(row.getPosition()) && row.getPosition().length() > 100) {
            return "岗位信息超过100字符";
        }
        if (StringUtils.isNotBlank(row.getEntryTimeStr()) && parseDateTime(row.getEntryTimeStr()) == null) {
            return "入职时间格式不正确";
        }
        // 同企业同手机号在职查重
        EnterpriseEmployeeRelation dup = employeeRelationRepository.findActiveByEnterpriseAndMobile(enterpriseId, row.getMobile());
        if (dup != null) {
            return "该用户已为本企业在职员工";
        }
        return null;
    }

    /**
     * 落库单条员工关系
     */
    private void createEmployeeRelationFromImport(EnterpriseEmployeeImportRowDto row, long enterpriseId,
                                                  Long groupId, long operatorId, String operatorName) {
        EnterpriseEmployeeRelation relation = new EnterpriseEmployeeRelation();
        relation.setGroupId(groupId);
        relation.setEnterpriseId(enterpriseId);
        relation.setMobile(row.getMobile());
        relation.setUserName(row.getUserName());
        relation.setEmployeeNo(row.getEmployeeNo());
        relation.setPosition(row.getPosition());
        LocalDateTime entryDateTime = parseDateTime(row.getEntryTimeStr());
        relation.setEntryTime(entryDateTime == null ? null : entryDateTime.toLocalDate());
        relation.setRelationStatus(EmployeeRelationStatusEnum.ACTIVE.getCode());
        // 异步上下文可能无登录态，手动填充审计字段
        relation.setCreateTime(LocalDateTime.now());
        relation.setCreatorId(operatorId);
        relation.setCreator(operatorName);
        relation.setUpdateTime(LocalDateTime.now());
        relation.setUpdatorId(operatorId);
        relation.setUpdator(operatorName);
        relation.setDel(false);
        EnterpriseEmployeeRelation saved = employeeRelationRepository.saveEntity(relation);
        if (saved == null) {
            throw new BizException("新增员工关系失败");
        }
    }
}
