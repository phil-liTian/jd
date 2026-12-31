package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.github.benmanes.caffeine.cache.Cache;
import com.github.benmanes.caffeine.cache.Caffeine;
import com.jd.mallcoo.crm.cache.CacheManagerCRM;
import com.jd.mallcoo.crm.domain.GradeChangeRuleEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.GradeChangeRule;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import com.jd.mallcoo.crm.repository.dao.GradeChangeRuleMapper;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;

@Service
public class GradeChangeRuleRepository {

    @Resource
    private GradeChangeRuleMapper gradeChangeRuleMapper;

    /**
     * 根据会员池ID和类型查询升降级类型
     *
     * @param memberPoolId
     * @param gradeType
     * @return
     */
    public List<GradeChangeRule> getGradeChangeRuleList(Long memberPoolId, int gradeType) {
        LambdaQueryWrapper<GradeChangeRule> queryWrapper = new QueryWrapper<GradeChangeRule>().lambda();
        queryWrapper.eq(GradeChangeRule::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .ne(GradeChangeRule::getGradeType, gradeType)
                .ne(GradeChangeRule::getMemberPoolId, memberPoolId);

        List<GradeChangeRule> list = gradeChangeRuleMapper.selectList(queryWrapper);
        return list;
    }

    public List<GradeChangeRuleEntity> getGradeChangeRules(Long memberPoolId, Long currentMemberCardConfigId) {
        List<GradeChangeRuleEntity> list = gradeChangeRuleMapper.selectGradeChangeRules(memberPoolId, currentMemberCardConfigId);
        return list;
    }

    public List<GradeChangeRuleEntity> selectByBusinessPoolId(Long businessPoolId){
        return gradeChangeRuleMapper.selectByBusinessPoolId(businessPoolId);
    }

    public List<GradeChangeRuleEntity> selectByBusinessPoolIdFromCache(Long businessPoolId){
        if(businessPoolId==null || businessPoolId<=0){
            return new ArrayList<>();
        }

        // 统一获取缓存实例
        Cache<Long, List<GradeChangeRuleEntity>> cache = CacheManagerCRM.getGradeChangeRuleEntityCache();

        return cache.get(businessPoolId, k -> {
            // 数据库查询逻辑
            return selectByBusinessPoolId(k);
        });
    }
}
