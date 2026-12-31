package com.jd.paas.custom.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.common.enums.EmployeeRelationStatusEnum;
import com.jd.paas.custom.common.enums.EnterpriseArchiveStatusEnum;
import com.jd.paas.custom.common.enums.EnterpriseBlackFlagEnum;
import com.jd.paas.custom.common.enums.EnterpriseLevelChangeSourceEnum;
import com.jd.paas.custom.common.enums.EnterpriseLevelEnum;
import com.jd.paas.custom.common.enums.EnterpriseSignStatusEnum;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.pojo.mongo.enterprise.Enterprise;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseEmployeeRelation;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseLevelChangeLog;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseArchiveSyncRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseBlackQueryRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseEmployeeRelationQueryRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseEmployeeRelationSyncItem;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseEmployeeRelationSyncRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseLevelUpdateRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseQueryRequest;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseArchiveSyncResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseBlackQueryResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseEmployeeRelationQueryItem;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseEmployeeRelationQueryResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseEmployeeRelationSyncFailDetail;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseEmployeeRelationSyncResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseLevelUpdateResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseQueryResponse;
import com.jd.paas.custom.service.core.client.mall.MallServiceApiV2;
import com.jd.paas.custom.service.core.client.mall.dto.GetMallInfoRequest;
import com.jd.paas.custom.service.core.client.mall.dto.MallDTO;
import com.jd.paas.custom.service.core.client.user.ClientUser;
import com.jd.paas.custom.service.core.client.user.dto.GetUserRequest;
import com.jd.paas.custom.service.core.client.user.dto.UserBaseResponse;
import com.jd.paas.custom.service.core.client.user.dto.UserCModel;
import com.jd.paas.custom.service.core.repository.mongo.enterprise.EnterpriseEmployeeRelationSyncRepository;
import com.jd.paas.custom.service.core.repository.mongo.enterprise.EnterpriseLevelChangeLogSyncRepository;
import com.jd.paas.custom.service.core.repository.mongo.enterprise.EnterpriseSyncRepository;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.regex.Pattern;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业员工管理同步服务（service-core 外部同步专用）
 * 对接外部系统定时同步、重试同步场景，3 个核心接口均遵循幂等规则：唯一键存在则更新、不存在则新增。
 * 操作来源统一标记为「接口」；操作人（Updator/Creator）由接口入参 devID/devName 提供，为空时回退「系统」。
 * 全程留痕、不可篡改、不可删除。
 *
 * 业务规则（用户明确声明）：
 *   离职记录不可复用为在职；一员工「已离职/非企业员工」状态不可继续编辑为已在职；只能新增一条员工数据。
 */
@Service
public class EnterpriseSyncService {

    /** 合成操作人回退值：外部同步无登录态时，devID/devName 为空则回退「系统」 */
    private static final long DEFAULT_OPERATOR_ID = 0L;
    private static final String DEFAULT_OPERATOR_NAME = "系统";

    /** 统一社会信用代码：18 位（不含易混淆字母 I O S V Z） */
    private static final Pattern CREDIT_CODE_REGEX = Pattern.compile("^[0-9A-HJ-NPQRTUWXY]{18}$");
    /** 手机号：11 位 */
    private static final Pattern MOBILE_REGEX = Pattern.compile("^1[3-9]\\d{9}$");

    /**
     * 解析操作人ID：devID 为空回退 0
     */
    private long resolveOperatorId(Long devId) {
        return devId != null && devId > 0 ? devId : DEFAULT_OPERATOR_ID;
    }

    /**
     * 解析操作人名称：devName 为空回退「系统」
     */
    private String resolveOperatorName(String devName) {
        return StringUtils.isBlank(devName) ? DEFAULT_OPERATOR_NAME : devName;
    }

    /**
     * 合同日期转换：同步入参为 LocalDate（yyyy-MM-dd），入库字段为 LocalDateTime。
     * 统一取当天 00:00:00，与批量导入路径一致；为空返回 null。
     */
    private LocalDateTime toStartOfDay(LocalDate date) {
        return date != null ? date.atStartOfDay() : null;
    }

    @Autowired
    private EnterpriseSyncRepository enterpriseSyncRepository;

    @Autowired
    private EnterpriseEmployeeRelationSyncRepository employeeRelationSyncRepository;

    @Autowired
    private EnterpriseLevelChangeLogSyncRepository levelChangeLogSyncRepository;

    @Autowired
    private MallServiceApiV2 mallApi;

    @Autowired
    private ClientUser clientUser;

    /**
     * 解析集团ID：集团层直取；项目层由 mallId 反查
     *
     * <p>与 mp-core {@code EnterpriseService.resolveGroupId} 同款客户端（{@code mallv2.service.url}，
     * 与 mp-core {@code mall2.service.url} 同一主机），统一内外两条链路的 groupId 解析口径，
     * 避免同一 mallId 在不同 mall 服务下解析出不同 groupId 导致企业档案按 groupId 分桶后
     * OpenAPI 同步与 B 端管理互相不可见。
     */
    public Long resolveGroupId(Long mallId, Long groupId) {
        if (groupId != null && groupId > 0) {
            return groupId;
        }
        if (mallId != null && mallId > 0) {
            GetMallInfoRequest req = new GetMallInfoRequest();
            req.setMallId(mallId);
            ResultVO<BizResult<MallDTO>> result = mallApi.getMallInfo(req);
            if (result != null && result.code == 1 && result.data != null
                    && result.data.getBizCode() == 1 && result.data.getData() != null) {
                Long gid = result.data.getData().getGroupID();
                if (gid != null && gid > 0) {
                    return gid;
                }
            }
            throw new BizException("无法获取项目所属集团信息");
        }
        throw new BizException("缺少集团/项目信息");
    }

    // ============================ 企业档案同步 ============================

    /**
     * 企业档案同步：外部系统主动推送，完成企业基础信息新增、全量更新。
     * 唯一键：统一社会信用代码（集团内唯一）。
     * 仅更新基础档案，不更新企业等级字段（enterpriseLevel 入参会被忽略）；
     * 企业等级仅由 /LevelUpdate 接口变更并生成等级变更记录。
     */
    public BizResult<EnterpriseArchiveSyncResponse> syncArchive(EnterpriseArchiveSyncRequest request) {
        // 校验信用代码格式
        validateCreditCode(request.getCreditCode());
        // 校验企业名称
        if (StringUtils.isBlank(request.getEnterpriseName())) {
            throw new BizException("企业名称不可为空");
        }
        // 字典类字段枚举校验：签约状态、企业等级（可空，传值则校验合法性）
        if (request.getSignStatus() != null
                && CommonEnum.getEnumNoThrow(request.getSignStatus(), EnterpriseSignStatusEnum.class) == null) {
            throw new BizException("签约状态非法");
        }
        if (request.getEnterpriseLevel() != null
                && CommonEnum.getEnumNoThrow(request.getEnterpriseLevel(), EnterpriseLevelEnum.class) == null) {
            throw new BizException("企业等级非法");
        }

        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        long operatorId = resolveOperatorId(request.getDevId());
        String operatorName = resolveOperatorName(request.getDevName());

        Enterprise exists = enterpriseSyncRepository.findByCreditCode(groupId, request.getCreditCode());
        if (exists == null) {
            // 新增
            Enterprise enterprise = new Enterprise();
            enterprise.setGroupId(groupId);
            enterprise.setEnterpriseName(request.getEnterpriseName());
            enterprise.setCreditCode(request.getCreditCode());
            enterprise.setIndustryType(request.getIndustryType());
            enterprise.setContactName(request.getContactName());
            enterprise.setContactPhone(request.getContactPhone());
            enterprise.setSignStatus(request.getSignStatus());
            enterprise.setContractStartTime(toStartOfDay(request.getContractStartTime()));
            enterprise.setContractEndTime(toStartOfDay(request.getContractEndTime()));
            enterprise.setEnterpriseLevel(request.getEnterpriseLevel());
            enterprise.setRelatedMallIds(request.getRelatedMallIds());
            enterprise.setArchiveStatus(EnterpriseArchiveStatusEnum.ACTIVE.getCode());
            Enterprise saved = enterpriseSyncRepository.insert(enterprise, operatorId, operatorName);
            if (saved == null || saved.getId() <= 0) {
                throw new BizException("新增企业档案失败");
            }
            return BizResultUtil.success(
                    new EnterpriseArchiveSyncResponse(saved.getId(), saved.getCreditCode(), "CREATE"));
        }

        // 全量覆盖更新基础信息
        Map<String, Object> fields = new HashMap<>();
        fields.put("groupId", groupId);
        fields.put("enterpriseName", request.getEnterpriseName());
        fields.put("creditCode", request.getCreditCode());
        fields.put("industryType", request.getIndustryType());
        fields.put("contactName", request.getContactName());
        fields.put("contactPhone", request.getContactPhone());
        fields.put("signStatus", request.getSignStatus());
        fields.put("contractStartTime", toStartOfDay(request.getContractStartTime()));
        fields.put("contractEndTime", toStartOfDay(request.getContractEndTime()));
        // 档案同步接口不更新企业等级：等级仅由 /LevelUpdate 接口变更并生成变更记录
        fields.put("relatedMallIds", request.getRelatedMallIds());
        enterpriseSyncRepository.updateFields(exists.getId(), fields, operatorId, operatorName);

        return BizResultUtil.success(
                new EnterpriseArchiveSyncResponse(exists.getId(), exists.getCreditCode(), "UPDATE"));
    }

    // ============================ 企业等级更新 ============================

    /**
     * 企业等级更新：外部系统单独更新企业会员等级，实现等级自动升级、降级。
     * 定位主键：统一社会信用代码。
     * 校验等级合法性；更新当前等级；强制生成等级变更记录；
     * 变更来源固定「接口」，操作人展示「系统」，备注读取接口传入内容。
     */
    public BizResult<EnterpriseLevelUpdateResponse> updateLevel(EnterpriseLevelUpdateRequest request) {
        validateCreditCode(request.getCreditCode());
        Integer targetLevel = request.getEnterpriseLevel();
        if (targetLevel == null
                || CommonEnum.getEnumNoThrow(targetLevel, EnterpriseLevelEnum.class) == null) {
            throw new BizException("企业等级非法");
        }

        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        long operatorId = resolveOperatorId(request.getDevId());
        String operatorName = resolveOperatorName(request.getDevName());
        Enterprise enterprise = enterpriseSyncRepository.findByCreditCode(groupId, request.getCreditCode());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }

        Integer fromLevel = enterprise.getEnterpriseLevel();
        // 更新企业当前等级
        enterpriseSyncRepository.updateLevel(enterprise.getId(), targetLevel, operatorId, operatorName);

        // 强制生成等级变更记录（来源=接口，操作人=系统，备注读取接口传入内容）
        EnterpriseLevelChangeLog log = new EnterpriseLevelChangeLog();
        log.setGroupId(groupId);
        log.setEnterpriseId(enterprise.getId());
        log.setFromLevel(fromLevel);
        log.setToLevel(targetLevel);
        log.setChangeSource(EnterpriseLevelChangeSourceEnum.API.getCode());
        log.setOperator(DEFAULT_OPERATOR_NAME);
        log.setRemark(request.getRemark());
        levelChangeLogSyncRepository.insert(log, operatorId, operatorName);

        boolean levelChanged = !Objects.equals(fromLevel, targetLevel);
        return BizResultUtil.success(new EnterpriseLevelUpdateResponse(
                enterprise.getId(), enterprise.getCreditCode(), fromLevel, targetLevel, levelChanged));
    }

    /**
     * 企业黑名单查询：外部系统按统一社会信用代码查询当前企业是否为黑名单。
     * 企业不存在时抛业务异常；历史数据未存 blackFlag 字段时按非黑名单（0）处理。
     */
    public BizResult<EnterpriseBlackQueryResponse> queryBlack(EnterpriseBlackQueryRequest request) {
        validateCreditCode(request.getCreditCode());
        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        Enterprise enterprise = enterpriseSyncRepository.findByCreditCode(groupId, request.getCreditCode());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        // 历史数据未存 blackFlag 字段：基础类型默认 0（非黑名单）
        int blackFlag = enterprise.getBlackFlag() == EnterpriseBlackFlagEnum.BLACK.getCode()
                ? EnterpriseBlackFlagEnum.BLACK.getCode() : EnterpriseBlackFlagEnum.NOT_BLACK.getCode();
        EnterpriseBlackQueryResponse response = new EnterpriseBlackQueryResponse();
        response.setEnterpriseId(enterprise.getId());
        response.setCreditCode(enterprise.getCreditCode());
        response.setEnterpriseName(enterprise.getEnterpriseName());
        response.setBlackFlag(blackFlag);
        response.setBlack(blackFlag == EnterpriseBlackFlagEnum.BLACK.getCode());
        return BizResultUtil.success(response);
    }

    // ============================ 企业员工关系同步 ============================

    /**
     * 企业员工关系同步：外部系统批量/单条同步企业与员工绑定关系、在职状态。
     * 联合唯一键：统一社会信用代码 + 用户手机号。
     *
     * 业务规则（用户明确声明）：
     *   离职记录不可复用为在职；一员工「已离职/非企业员工」状态不可继续编辑为已在职；只能新增一条员工数据。
     * 四象限逻辑（按 是否存在 ACTIVE 记录 × 输入关系状态）：
     *   在职 + ACTIVE存在 → 更新岗位/工号/入职时间等字段（保持 ACTIVE）
     *   在职 + 无ACTIVE   → 新增一条 ACTIVE 记录（重新入职只新增，不复用离职历史）
     *   离职 + ACTIVE存在 → 标记该 ACTIVE 记录为 RESIGNED（非企业员工）
     *   离职 + 无ACTIVE   → 无操作（已离职，不可复用）
     */
    public BizResult<EnterpriseEmployeeRelationSyncResponse> syncEmployeeRelations(
            EnterpriseEmployeeRelationSyncRequest request) {
        validateCreditCode(request.getCreditCode());
        if (CollectionUtils.isEmpty(request.getItems())) {
            throw new BizException("员工关系同步条目不可为空");
        }

        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        long operatorId = resolveOperatorId(request.getDevId());
        String operatorName = resolveOperatorName(request.getDevName());
        Enterprise enterprise = enterpriseSyncRepository.findByCreditCode(groupId, request.getCreditCode());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }

        List<EnterpriseEmployeeRelationSyncFailDetail> failDetails = new ArrayList<>();
        int successCount = 0;

        for (EnterpriseEmployeeRelationSyncItem item : request.getItems()) {
            String failReason = validateRelationItem(item);
            if (failReason != null) {
                failDetails.add(new EnterpriseEmployeeRelationSyncFailDetail(item.getMobile(), failReason));
                continue;
            }
            try {
                applyRelationSync(groupId, enterprise.getId(), item, operatorId, operatorName);
                successCount++;
            } catch (Exception e) {
                failDetails.add(new EnterpriseEmployeeRelationSyncFailDetail(
                        item.getMobile(), e.getMessage() != null ? e.getMessage() : "同步失败"));
            }
        }

        EnterpriseEmployeeRelationSyncResponse response = new EnterpriseEmployeeRelationSyncResponse();
        response.setEnterpriseId(enterprise.getId());
        response.setCreditCode(enterprise.getCreditCode());
        response.setTotalCount(request.getItems().size());
        response.setSuccessCount(successCount);
        response.setFailCount(failDetails.size());
        response.setFailDetails(failDetails);
        return BizResultUtil.success(response);
    }

    /**
     * 单条员工关系同步四象限执行
     */
    private void applyRelationSync(Long groupId, Long enterpriseId,
                                   EnterpriseEmployeeRelationSyncItem item,
                                   long operatorId, String operatorName) {
        EmployeeRelationStatusEnum inputStatus =
                CommonEnum.getEnum(item.getRelationStatus(), EmployeeRelationStatusEnum.class);
        EnterpriseEmployeeRelation active = employeeRelationSyncRepository
                .findActiveByEnterpriseAndMobile(enterpriseId, item.getMobile());

        if (inputStatus == EmployeeRelationStatusEnum.ACTIVE) {
            if (active != null) {
                // 在职 + ACTIVE存在 → 更新字段
                Map<String, Object> fields = new HashMap<>();
                fields.put("userName", item.getUserName());
                fields.put("employeeNo", item.getEmployeeNo());
                fields.put("position", item.getPosition());
                fields.put("entryTime", item.getEntryTime());
                employeeRelationSyncRepository.updateRelationFields(
                        active.getId(), fields, operatorId, operatorName);
            } else {
                // 在职 + 无ACTIVE → 新增 ACTIVE 记录（重新入职只新增，不复用离职历史）
                EnterpriseEmployeeRelation relation = new EnterpriseEmployeeRelation();
                relation.setGroupId(groupId);
                relation.setEnterpriseId(enterpriseId);
                relation.setMobile(item.getMobile());
                relation.setUserName(item.getUserName());
                relation.setEmployeeNo(item.getEmployeeNo());
                relation.setPosition(item.getPosition());
                relation.setEntryTime(item.getEntryTime());
                relation.setRelationStatus(EmployeeRelationStatusEnum.ACTIVE.getCode());
                employeeRelationSyncRepository.insert(relation, operatorId, operatorName);
            }
            return;
        }

        // 离职
        if (active != null) {
            // 离职 + ACTIVE存在 → 标记为非企业员工
            employeeRelationSyncRepository.markResigned(active.getId(), operatorId, operatorName);
        }
        // 离职 + 无ACTIVE → 无操作（已离职历史不可复用）
    }

    /**
     * 校验单条员工关系同步条目，返回失败原因（null 表示通过）
     */
    private String validateRelationItem(EnterpriseEmployeeRelationSyncItem item) {
        if (item == null) {
            return "同步条目为空";
        }
        if (StringUtils.isBlank(item.getMobile()) || !MOBILE_REGEX.matcher(item.getMobile()).matches()) {
            return "手机号格式非法";
        }
        if (item.getRelationStatus() == null
                || CommonEnum.getEnumNoThrow(item.getRelationStatus(), EmployeeRelationStatusEnum.class) == null) {
            return "关系状态非法";
        }
        return null;
    }

    /**
     * 统一社会信用代码 18 位格式校验
     */
    private void validateCreditCode(String creditCode) {
        if (StringUtils.isBlank(creditCode) || !CREDIT_CODE_REGEX.matcher(creditCode).matches()) {
            throw new BizException("统一社会信用代码格式非法");
        }
    }

    // ============================ 数据查询接口 ============================

    /**
     * 员工关系查询：按手机号或 UserID 查询集团下所有企业的员工关系列表（含在职/离职历史，过滤已删除）
     *
     * <p>UserID 入参时需同时传 mallId，先调用户中心查询 MP 用户信息获取手机号，再按手机号查询；
     * 返回条目回填所属企业名称与统一社会信用代码。
     */
    public BizResult<EnterpriseEmployeeRelationQueryResponse> queryEmployeeRelations(EnterpriseEmployeeRelationQueryRequest request) {
        String mobile = request.getMobile();
        Long userId = request.getUserId();
        boolean byMobile = StringUtils.isNotBlank(mobile);
        boolean byUserId = userId != null && userId > 0;
        if (byMobile == byUserId) {
            throw new BizException("手机号与UserID必须二选一传入");
        }
        if (byUserId) {
            if (request.getMallId() == null || request.getMallId() <= 0) {
                throw new BizException("UserID查询必须传入项目mallId");
            }
            UserBaseResponse<UserCModel> userRes = clientUser.getUser(new GetUserRequest(request.getMallId(), userId));
            if (userRes == null || userRes.getCode() != 1
                    || userRes.getData() == null || StringUtils.isBlank(userRes.getData().getMobile())) {
                throw new BizException("未查询到该UserID对应的MP用户信息");
            }
            mobile = userRes.getData().getMobile();
        } else if (!MOBILE_REGEX.matcher(mobile).matches()) {
            throw new BizException("手机号格式非法");
        }

        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        List<EnterpriseEmployeeRelation> relations =
                employeeRelationSyncRepository.findByGroupIdAndMobile(groupId, mobile);

        // 批量回填企业名称与统一社会信用代码
        List<Long> enterpriseIds = new ArrayList<>();
        for (EnterpriseEmployeeRelation relation : relations) {
            if (relation.getEnterpriseId() != null && !enterpriseIds.contains(relation.getEnterpriseId())) {
                enterpriseIds.add(relation.getEnterpriseId());
            }
        }
        Map<Long, Enterprise> enterpriseMap = new HashMap<>();
        if (!enterpriseIds.isEmpty()) {
            for (Enterprise enterprise : enterpriseSyncRepository.findByIds(enterpriseIds)) {
                enterpriseMap.put(enterprise.getId(), enterprise);
            }
        }

        List<EnterpriseEmployeeRelationQueryItem> items = new ArrayList<>(relations.size());
        for (EnterpriseEmployeeRelation relation : relations) {
            EnterpriseEmployeeRelationQueryItem item = new EnterpriseEmployeeRelationQueryItem();
            item.setEnterpriseId(relation.getEnterpriseId());
            Enterprise enterprise = relation.getEnterpriseId() != null ? enterpriseMap.get(relation.getEnterpriseId()) : null;
            if (enterprise != null) {
                item.setCreditCode(enterprise.getCreditCode());
                item.setEnterpriseName(enterprise.getEnterpriseName());
            }
            item.setMobile(relation.getMobile());
            item.setUserName(relation.getUserName());
            item.setEmployeeNo(relation.getEmployeeNo());
            item.setPosition(relation.getPosition());
            item.setEntryTime(relation.getEntryTime());
            item.setRelationStatus(relation.getRelationStatus());
            items.add(item);
        }

        EnterpriseEmployeeRelationQueryResponse response = new EnterpriseEmployeeRelationQueryResponse();
        response.setMobile(mobile);
        response.setUserId(byUserId ? userId : null);
        response.setTotalCount(items.size());
        response.setItems(items);
        return BizResultUtil.success(response);
    }

    /**
     * 企业档案查询：按统一社会信用代码查询集团下企业档案详情
     */
    public BizResult<EnterpriseQueryResponse> queryEnterprise(EnterpriseQueryRequest request) {
        validateCreditCode(request.getCreditCode());
        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        Enterprise enterprise = enterpriseSyncRepository.findByCreditCode(groupId, request.getCreditCode());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        EnterpriseQueryResponse response = new EnterpriseQueryResponse();
        response.setEnterpriseId(enterprise.getId());
        response.setCreditCode(enterprise.getCreditCode());
        response.setEnterpriseName(enterprise.getEnterpriseName());
        response.setIndustryType(enterprise.getIndustryType());
        response.setContactName(enterprise.getContactName());
        response.setContactPhone(enterprise.getContactPhone());
        response.setSignStatus(enterprise.getSignStatus());
        response.setContractStartTime(enterprise.getContractStartTime() != null
                ? enterprise.getContractStartTime().toLocalDate() : null);
        response.setContractEndTime(enterprise.getContractEndTime() != null
                ? enterprise.getContractEndTime().toLocalDate() : null);
        response.setEnterpriseLevel(enterprise.getEnterpriseLevel());
        response.setRelatedMallIds(enterprise.getRelatedMallIds());
        response.setArchiveStatus(enterprise.getArchiveStatus());
        response.setBlackFlag(enterprise.getBlackFlag() == EnterpriseBlackFlagEnum.BLACK.getCode()
                ? EnterpriseBlackFlagEnum.BLACK.getCode() : EnterpriseBlackFlagEnum.NOT_BLACK.getCode());
        return BizResultUtil.success(response);
    }
}
