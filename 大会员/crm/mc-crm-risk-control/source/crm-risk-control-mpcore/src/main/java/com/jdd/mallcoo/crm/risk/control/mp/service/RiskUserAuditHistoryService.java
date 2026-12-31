package com.jdd.mallcoo.crm.risk.control.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.code.MpBizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserAuditHistory;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserHistory;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.enums.*;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserAuditHistoryPageParam;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.RiskUserAuditHistoryMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.ProjectRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserAuditHistoryRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserHistoryRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserRecordRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.UserDataService;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserAuditHistoryPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserAuditHistoryDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Objects;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 异常用户待审核
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Service
public class RiskUserAuditHistoryService {

    @Autowired
    private RiskUserAuditHistoryService self;

    @Autowired
    private RiskUserAuditHistoryRepository riskUserAuditHistoryRepository;

    @Autowired
    private RiskUserRecordRepository riskUserRecordRepository;

    @Autowired
    private RiskUserHistoryRepository riskUserHistoryRepository;

    @Autowired
    private UserDataService userDataService;

    @Autowired
    private ProjectRepository projectRepository;


    @Value("${crm.version}")
    private String crmVersion;

    /**
     * 分页查询异常用户审核列表
     *
     * @param request
     * @return
     */
    public Page<RiskUserAuditHistoryDTO> getPage(@NotNull RiskUserAuditHistoryPageRequest request) {
        if (request.getGroupId() == null && request.getProjectId() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团id和项目id不能同时为空");
        }
        if (request.getRiskTimeEnd() != null) {
            request.setRiskTimeEnd(request.getRiskTimeEnd().plusSeconds(1));
        }

        RiskUserAuditHistoryPageParam param = RiskUserAuditHistoryMapping.INSTANCE.toPageParam(request);

        long totalCount = riskUserAuditHistoryRepository.countData(param);
        List<RiskUserAuditHistoryDTO> list = null;
        if (totalCount > 0) {
            List<RiskUserAuditHistory> tempList = riskUserAuditHistoryRepository.listData(param);
            list = RiskUserAuditHistoryMapping.INSTANCE.toDTOList(tempList);
            //赋值最新项目名称
            setProjectName(list);
        }

        return new Page<>(request.getPageIndex(), request.getPageSize(), totalCount, list);
    }

    /**
     * 赋值最新项目名称
     *
     * @param list
     */
    private void setProjectName(List<RiskUserAuditHistoryDTO> list) {
        if (crmVersion.equals(BizConstant.CRM_V2)) {
            //2.0私有化暂时不支持项目名称调整
            return;
        }
        List<Long> projectIds = list.stream().map(RiskUserAuditHistoryDTO::getProjectId).distinct().collect(Collectors.toList());
        List<ProjectSimple> projectBases = projectRepository.selectProjectNamesById(projectIds);
        if (CollUtil.isNotEmpty(projectBases)) {
            list.forEach(item -> {
                Optional<ProjectSimple> first = projectBases.stream().filter(t -> Objects.equals(t.getId(), item.getProjectId())).findFirst();
                first.ifPresent(projectBase -> {
                    item.setProjectName(projectBase.getProjectName());
                });
            });
        }
    }

    /**
     * 异常用户审核
     *
     * @param id            记录主键
     * @param processResult 处理结果
     * @param processRemark 处理备注
     * @return
     */
    public boolean audit(long id, int processResult, String processRemark, List<Long> ruleIds, LocalDateTime startTime, LocalDateTime endTime, Integer auditType) {
        self.auditUserCore(id, processResult, processRemark, ruleIds, startTime, endTime, auditType);

        RiskUserAuditHistory riskUserAuditHistory = riskUserAuditHistoryRepository.getById(id);
        if (processResult != 1) {
            // 更新crm 用户黑白名单
            userDataService.updateUserBlackWhite(riskUserAuditHistory.getUserId(), riskUserAuditHistory.getGroupId(), getBlackWhite(processResult));
        }

        return true;
    }

    /**
     * @param id
     * @param processResult
     * @param processRemark
     * @param ruleIds
     * @param startTime
     * @param endTime
     * @param auditType     审核类型：1：仅处理当前记录，2：批量处理(全部)，3：批量处理本项目
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public boolean auditUserCore(long id, int processResult, String processRemark, List<Long> ruleIds, LocalDateTime startTime, LocalDateTime endTime, Integer auditType) {
        RiskUserAuditHistory riskUserAuditHistory = riskUserAuditHistoryRepository.getById(id);
        if (riskUserAuditHistory == null || !riskUserAuditHistory.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.RISK_USER_AUDIT_HISTORY_NOT_EXIST);
        }

        if (riskUserAuditHistory.getProcessStatus().equals(ProcessStatusEnum.PROCESSED.getCode())) {
            throw new BizException(MpBizCodeEnum.RISK_USER_AUDIT_HISTORY_IS_PROCESSED);
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        LocalDateTime now = LocalDateTime.now();
        if (auditType == 2) {
            riskUserAuditHistoryRepository.updateByUserId(riskUserAuditHistory.getUserId(), null, processResult, processRemark, currentUser.getId(), currentUser.getName(), ProcessStatusEnum.PROCESSED.getCode(), now);
        } else if (auditType == 3) {
            riskUserAuditHistoryRepository.updateByUserId(riskUserAuditHistory.getUserId(), riskUserAuditHistory.getProjectId(), processResult, processRemark, currentUser.getId(), currentUser.getName(), ProcessStatusEnum.PROCESSED.getCode(), now);
        } else {
            riskUserAuditHistory.setProcessStatus(ProcessStatusEnum.PROCESSED.getCode());
            riskUserAuditHistory.setProcessResult(processResult);
            riskUserAuditHistory.setProcessRemark(processRemark);
            riskUserAuditHistory.setProcessorId(currentUser.getId());
            riskUserAuditHistory.setProcessor(currentUser.getName());
            riskUserAuditHistory.setProcessTime(now);
            riskUserAuditHistoryRepository.updateById(riskUserAuditHistory);
        }


        // 暂不处理
        if (processResult == 1) {
            return true;
        }

        // 更新用户黑白名单状态
        RiskUserRecord riskUserRecord = riskUserRecordRepository.getByUserId(riskUserAuditHistory.getGroupId(), riskUserAuditHistory.getUserId());
        if (riskUserRecord == null) {
            riskUserRecord = new RiskUserRecord();
            riskUserRecord.setGroupId(riskUserAuditHistory.getGroupId());
            riskUserRecord.setProjectId(riskUserAuditHistory.getProjectId());
            riskUserRecord.setUserId(riskUserAuditHistory.getUserId());
            riskUserRecord.setMobile(riskUserAuditHistory.getMobile());
            riskUserRecord.setBlackWhite(getBlackWhite(processResult));
            riskUserRecord.setMarkId(currentUser.getId());
            riskUserRecord.setMarker(currentUser.getName());
            riskUserRecord.setMarkTime(now);
            riskUserRecord.setRuleIds("[]");
            riskUserRecord.setStartTime(null);
            riskUserRecord.setEndTime(null);
            if (riskUserRecord.getBlackWhite() == 1) {
                if (CollectionUtils.isEmpty(ruleIds)) {
                    riskUserRecord.setRuleIds("[]");
                } else {
                    riskUserRecord.setRuleIds(JSON.toJSONString(ruleIds));
                }
                riskUserRecord.setStartTime(startTime);
                riskUserRecord.setEndTime(endTime);
            } else if (riskUserRecord.getBlackWhite() == 2) {
                riskUserRecord.setStartTime(startTime);
                riskUserRecord.setEndTime(endTime);
            }

            riskUserRecordRepository.insert(riskUserRecord);
        } else {
            riskUserRecord.setBlackWhite(getBlackWhite(processResult));
            riskUserRecord.setMarkId(currentUser.getId());
            riskUserRecord.setMarker(currentUser.getName());
            riskUserRecord.setMarkTime(now);
            riskUserRecord.setStartTime(null);
            riskUserRecord.setRuleIds("[]");
            riskUserRecord.setEndTime(null);
            if (riskUserRecord.getBlackWhite() == 1) {
                if (CollectionUtils.isEmpty(ruleIds)) {
                    riskUserRecord.setRuleIds("[]");
                } else {
                    riskUserRecord.setRuleIds(JSON.toJSONString(ruleIds));
                }
                riskUserRecord.setStartTime(startTime);
                riskUserRecord.setEndTime(endTime);
            } else if (riskUserRecord.getBlackWhite() == 2) {
                riskUserRecord.setStartTime(startTime);
                riskUserRecord.setEndTime(endTime);
            }
            riskUserRecordRepository.updateById(riskUserRecord);
        }

        // 添加历史记录
        RiskUserHistory riskUserHistory = new RiskUserHistory();
        riskUserHistory.setGroupId(riskUserRecord.getGroupId());
        riskUserHistory.setProjectId(riskUserRecord.getProjectId());
        riskUserHistory.setUserId(riskUserRecord.getUserId());
        riskUserHistory.setOperateType(getOperateType(processResult));
        riskUserHistory.setOperateRemark("后台审核");
        riskUserHistory.setRuleIds(riskUserRecord.getRuleIds());
        riskUserHistory.setStartTime(riskUserRecord.getStartTime());
        riskUserHistory.setEndTime(riskUserRecord.getEndTime());
        riskUserHistoryRepository.insert(riskUserHistory);
        return false;
    }

    public long getAuditCount(@NotNull Long groupId, Long projectId) {
        return riskUserAuditHistoryRepository.getAuditCount(groupId, projectId);
    }

    private Integer getBlackWhite(int processResult) {
        if (processResult == ProcessResultEnum.TO_WHITE.getCode()) {
            return UserRiskTypeEnum.WHITE.getCode();
        }
        if (processResult == ProcessResultEnum.TO_BLACK.getCode()) {
            return UserRiskTypeEnum.BLACK.getCode();
        }

        return UserRiskTypeEnum.NONE.getCode();
    }

    private Integer getOperateType(int processResult) {
        if (processResult == ProcessResultEnum.TO_WHITE.getCode()) {
            return BlackWhiteOperateEnum.TO_WHITE.getCode();
        }
        if (processResult == ProcessResultEnum.TO_BLACK.getCode()) {
            return BlackWhiteOperateEnum.TO_BLACK.getCode();
        }

        return BlackWhiteOperateEnum.NONE.getCode();
    }
}
