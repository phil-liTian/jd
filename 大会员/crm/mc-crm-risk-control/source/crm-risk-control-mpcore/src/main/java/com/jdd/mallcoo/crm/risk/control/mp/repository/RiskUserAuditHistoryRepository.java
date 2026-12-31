package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRuleBusiness;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserAuditHistory;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.enums.ProcessStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserAuditHistoryPageParam;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.RiskUserAuditHistoryMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskUserAuditHistoryRepository extends ServiceImpl<RiskUserAuditHistoryMapper, RiskUserAuditHistory> {
    @Autowired
    private RiskUserAuditHistoryMapper mapper;

    @Autofill
    public boolean insert(@NotNull RiskUserAuditHistory entity) {
        return super.save(entity);
    }

    @Autofill(type = AutofillTypeEnum.UPDATE)
    @Override
    public boolean updateById(@NotNull RiskUserAuditHistory entity) {
        return super.updateById(entity);
    }

    public boolean updateByUserId(Long userId, Long projectId, int processResult, String processRemark, Long processorId, String processor, Integer processStatus, LocalDateTime processTime) {

        LambdaUpdateWrapper<RiskUserAuditHistory> updateWrapper = new LambdaUpdateWrapper<RiskUserAuditHistory>()
                .eq(RiskUserAuditHistory::getUserId, userId)
                .eq(RiskUserAuditHistory::getProcessStatus, ProcessStatusEnum.UN_PROCESS.getCode())
                .eq(RiskUserAuditHistory::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (projectId != null) {
            updateWrapper.eq(RiskUserAuditHistory::getProjectId, projectId);
        }

        updateWrapper.set(RiskUserAuditHistory::getProcessStatus, processStatus)
                .set(RiskUserAuditHistory::getProcessResult, processResult)
                .set(RiskUserAuditHistory::getProcessRemark, processRemark)
                .set(RiskUserAuditHistory::getProcessor, processor)
                .set(RiskUserAuditHistory::getUpdaterId, processorId)
                .set(RiskUserAuditHistory::getUpdater, processor)
                .set(RiskUserAuditHistory::getProcessorId, processorId)
                .set(RiskUserAuditHistory::getProcessTime, processTime);
        mapper.update(null, updateWrapper);
        return true ;
    }

    public long countData(RiskUserAuditHistoryPageParam param) {
        return mapper.countData(param);
    }

    public List<RiskUserAuditHistory> listData(RiskUserAuditHistoryPageParam param) {
        return mapper.listData(param);
    }

    public long getAuditCount(Long groupId, Long projectId) {
        return mapper.getAuditCount(groupId, projectId);
    }
}
