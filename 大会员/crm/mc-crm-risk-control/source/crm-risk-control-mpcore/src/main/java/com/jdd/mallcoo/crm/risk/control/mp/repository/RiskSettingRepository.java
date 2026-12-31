package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.RiskSettingMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskSettingRepository extends ServiceImpl<RiskSettingMapper, RiskSetting> {
    @Autowired
    private RiskSettingMapper mapper;

    @Autofill
    public boolean insert(@NotNull RiskSetting entity) {
        return super.save(entity);
    }

    @Autofill(type = AutofillTypeEnum.UPDATE)
    @Override
    public boolean updateById(@NotNull RiskSetting entity) {
        return super.updateById(entity);
    }

    public RiskSetting getByGroupId(long groupId,long projectId) {
        LambdaQueryWrapper<RiskSetting> query = new LambdaQueryWrapper<RiskSetting>()
                .eq(RiskSetting::getGroupId, groupId)
                .eq(RiskSetting::getProjectId,projectId)
                .eq(RiskSetting::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");

        return mapper.selectOne(query);
    }
}
