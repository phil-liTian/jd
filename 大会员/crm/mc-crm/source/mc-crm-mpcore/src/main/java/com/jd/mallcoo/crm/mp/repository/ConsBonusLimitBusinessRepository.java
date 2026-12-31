package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.StatisticRuleTypeEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.ConsBonusLimitBusinessMapper;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class ConsBonusLimitBusinessRepository extends ServiceImpl<ConsBonusLimitBusinessMapper, ConsBonusLimitBusiness> {
    @Resource
    private ConsBonusLimitBusinessMapper consBonusLimitBusinessMapper;
    @Resource
    private ConsBonusLimitRuleRepository consBonusLimitRuleRepository;


    public List<ConsBonusLimitBusiness> getConsBonusLimitBusinessByList(Long projectId, List<Long> ids, Long ruleId, StatisticRuleTypeEnum ruleType) {
        List<ConsBonusLimitRule> consBonusLimitRuleList = consBonusLimitRuleRepository.getConsBonusLimitRuleList(projectId, ruleType);
        if (CollectionUtils.isEmpty(consBonusLimitRuleList)) {
            return new ArrayList<>();
        }
        var ruleIds = consBonusLimitRuleList.stream().map(m -> m.getId()).collect(Collectors.toList());
        QueryWrapper<ConsBonusLimitBusiness> query = new QueryWrapper<>();
        query.eq("project_id", projectId)
                .in("rule_id", ruleIds)
                .eq("biz_status", BizStatusEnum.NORMAL.getCode())
                .in("biz_id", ids);
        if (ruleId != null && ruleId > 0) {
            query.ne("rule_id", ruleId);
        }
        return consBonusLimitBusinessMapper.selectList(query);
    }

    public List<ConsBonusLimitBusiness> getConsBonusLimitBusinessByList(Long projectId, Long ruleId, StatisticRuleTypeEnum ruleType) {
        List<ConsBonusLimitRule> consBonusLimitRuleList = consBonusLimitRuleRepository.getConsBonusLimitRuleList(projectId, ruleType);
        if (CollectionUtils.isEmpty(consBonusLimitRuleList)) {
            return new ArrayList<>();
        }
        var ruleIds = consBonusLimitRuleList.stream().map(m -> m.getId()).collect(Collectors.toList());
        LambdaQueryWrapper<ConsBonusLimitBusiness> query = new LambdaQueryWrapper<>();
        query.eq(ConsBonusLimitBusiness::getProjectId, projectId)
                .in(ConsBonusLimitBusiness::getRuleId, ruleIds)
                .eq(ConsBonusLimitBusiness::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (ruleId != null && ruleId > 0) {
            query.ne(ConsBonusLimitBusiness::getRuleId, ruleId);
        }
        query.select(ConsBonusLimitBusiness::getBizId, ConsBonusLimitBusiness::getId);
        return consBonusLimitBusinessMapper.selectList(query);
    }

    public List<ConsBonusLimitBusiness> getConsBonusLimitBusinessList(Long projectId, Long ruleId) {
        LambdaQueryWrapper<ConsBonusLimitBusiness> query = new LambdaQueryWrapper<>();
        query.eq(ConsBonusLimitBusiness::getProjectId, projectId)
                .eq(ConsBonusLimitBusiness::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusLimitBusiness::getRuleId, ruleId);
        return consBonusLimitBusinessMapper.selectList(query);
    }

    public boolean updateDelete(Long projectId, long ruleId, List<Long> noDeleteIds) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        LambdaUpdateWrapper<ConsBonusLimitBusiness> updateWrapper = new LambdaUpdateWrapper<ConsBonusLimitBusiness>()
                .eq(ConsBonusLimitBusiness::getProjectId, projectId)
                .eq(ConsBonusLimitBusiness::getRuleId, ruleId)
                .notIn(ConsBonusLimitBusiness::getBizId, noDeleteIds)
                .eq(ConsBonusLimitBusiness::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .set(ConsBonusLimitBusiness::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(ConsBonusLimitBusiness::getUpdater, user.getName())
                .set(ConsBonusLimitBusiness::getUpdaterId, user.getId())
                .set(ConsBonusLimitBusiness::getUpdateTime, LocalDateTime.now());
        return consBonusLimitBusinessMapper.update(null, updateWrapper) > 0;
    }

    public ConsBonusLimitBusiness getConsBonusLimitBusiness(Long projectId, Long bizId, Long ruleId) {
        LambdaQueryWrapper<ConsBonusLimitBusiness> query = new LambdaQueryWrapper<>();
        query.eq(ConsBonusLimitBusiness::getProjectId, projectId)
                //.eq(ConsBonusLimitBusiness::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusLimitBusiness::getBizId, bizId)
                .eq(ConsBonusLimitBusiness::getRuleId, ruleId)
                .orderByAsc(ConsBonusLimitBusiness::getBizStatus)
                .last("limit 1");

        return consBonusLimitBusinessMapper.selectOne(query);
    }


    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(ConsBonusLimitBusiness obj) {
        return consBonusLimitBusinessMapper.insert(obj) > 0;
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean update(ConsBonusLimitBusiness obj) {
        return consBonusLimitBusinessMapper.updateById(obj) > 0;
    }
}
