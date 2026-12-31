package com.jdd.mallcoo.crm.risk.control.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.repository.dao.RiskUserRecordMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskUserRecordRepository extends ServiceImpl<RiskUserRecordMapper, RiskUserRecord> {
    @Autowired
    private RiskUserRecordMapper mapper;

    @Autofill
    public boolean insert(@NotNull RiskUserRecord entity) {
        return super.save(entity);
    }

    @Autofill(type = AutofillTypeEnum.UPDATE)
    @Override
    public boolean updateById(@NotNull RiskUserRecord entity) {
        return super.updateById(entity);
    }

    public RiskUserRecord getByUserId(Long groupId, Long userId) {
        return mapper.selectByGroupIdUserId(groupId, userId);
    }

    public RiskUserRecord getByMobile(Long groupId, String mobile) {
        return mapper.selectByGroupIdMobile(groupId, mobile);
    }

    public RiskUserRecord geRiskUserRecord(Long groupId, Long userId, String mobile) {
        if (userId == null) userId = 0L;
        if (userId.longValue() == 0 && StringUtils.isBlank(mobile)) {
            return null;
        }
        RiskUserRecord riskUserRecord = null;
        if (userId.longValue() > 0) {
            riskUserRecord = mapper.selectByGroupIdUserId(groupId, userId);
        }
        if (riskUserRecord == null) {
            riskUserRecord = mapper.selectByGroupIdMobile(groupId, mobile);
        }

        return riskUserRecord;
    }
}
