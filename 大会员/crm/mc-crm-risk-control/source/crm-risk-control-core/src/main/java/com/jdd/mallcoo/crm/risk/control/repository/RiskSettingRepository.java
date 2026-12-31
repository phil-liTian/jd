package com.jdd.mallcoo.crm.risk.control.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.repository.dao.RiskSettingMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskSettingRepository extends ServiceImpl<RiskSettingMapper, RiskSetting> {
    @Autowired
    private RiskSettingMapper mapper;



    public RiskSetting getByGroupId(Long groupId, Long projectId) {
        if (projectId == null) {
            projectId = 0L;
        }
        LambdaQueryWrapper<RiskSetting> query = new LambdaQueryWrapper<RiskSetting>()
                .eq(RiskSetting::getGroupId, groupId)
                .eq(RiskSetting::getProjectId, projectId)
                .eq(RiskSetting::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");

        return mapper.selectOne(query);
    }


}
