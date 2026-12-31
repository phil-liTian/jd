package com.jd.mallcoo.crm.mp.repository;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.ConsBonusLimitDetailMapper;
import com.jd.mallcoo.crm.pojo.ConsBonusLimitDetail;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.util.List;

@Repository
public class ConsBonusLimitDetailRepository extends ServiceImpl<ConsBonusLimitDetailMapper, ConsBonusLimitDetail> {
    @Resource
    private ConsBonusLimitDetailMapper consBonusLimitDetailMapper;

    public List<ConsBonusLimitDetail> getConsBonusLimitDetailList(Long projectId, Long ruleId) {
        LambdaQueryWrapper<ConsBonusLimitDetail> query = new LambdaQueryWrapper<>();
        query.eq(ConsBonusLimitDetail::getProjectId, projectId)
                .eq(ConsBonusLimitDetail::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusLimitDetail::getRuleId, ruleId);
        return consBonusLimitDetailMapper.selectList(query);
    }

    public ConsBonusLimitDetail getConsBonusLimitDetail(Long projectId, Long memberCardConfigId, Long ruleId) {
        LambdaQueryWrapper<ConsBonusLimitDetail> query = new LambdaQueryWrapper<>();
        query.eq(ConsBonusLimitDetail::getProjectId, projectId)
                .eq(ConsBonusLimitDetail::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusLimitDetail::getMemberCardConfigId, memberCardConfigId)
                .eq(ConsBonusLimitDetail::getRuleId, ruleId)
                .last("limit 1");
        return consBonusLimitDetailMapper.selectOne(query);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(ConsBonusLimitDetail obj) {
        return consBonusLimitDetailMapper.insert(obj) > 0;
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean update(ConsBonusLimitDetail obj) {
        return consBonusLimitDetailMapper.updateById(obj) > 0;
    }

}
