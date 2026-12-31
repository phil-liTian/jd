package com.jd.mallcoo.crm.cache;

import com.github.benmanes.caffeine.cache.Cache;
import com.github.benmanes.caffeine.cache.Caffeine;
import com.jd.mallcoo.crm.domain.GradeChangeRuleEntity;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;

import java.util.List;
import java.util.concurrent.TimeUnit;

/**
 * @author wangchongfei
 * @date 2025/9/12 10:56
 */
public class CacheManagerCRM {

    /**
     * 会员池配置缓存
     */
    public static final Cache<Long, MemberPoolConfig> memberPoolConfigCache =
            Caffeine.newBuilder()
                    .maximumSize(1000)
                    .expireAfterWrite(5, TimeUnit.MINUTES)
                    .recordStats()// 开启统计
                    .build();

    public static final Cache<Long, List<GradeChangeRuleEntity>> gradeChangeRuleEntityCache =
            Caffeine.newBuilder()
                    .maximumSize(1000)
                    .expireAfterWrite(1, TimeUnit.MINUTES)
                    .recordStats()// 开启统计
                    .build();

    public static final Cache<Long, List<MemberCardConfig>> memberCardConfigCache =
            Caffeine.newBuilder()
                    .maximumSize(1000)
                    .expireAfterWrite(1, TimeUnit.MINUTES)
                    .recordStats()// 开启统计
                    .build();

    // 提供统一访问入口
    public static Cache<Long, MemberPoolConfig> getMemberPoolCache() {
        return memberPoolConfigCache;
    }

    public static Cache<Long, List<GradeChangeRuleEntity>> getGradeChangeRuleEntityCache() {
        return gradeChangeRuleEntityCache;
    }

    public static Cache<Long, List<MemberCardConfig>> getMemberCardConfigCache() {
        return memberCardConfigCache;
    }
}
