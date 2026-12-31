package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.github.benmanes.caffeine.cache.Cache;
import com.jd.mallcoo.crm.cache.CacheManagerCRM;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import com.jd.mallcoo.crm.repository.dao.MemberPoolConfigMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

@Service
public class MemberPoolConfigRepository {
    @Resource
    private MemberPoolConfigMapper mapper;

    public MemberPoolConfig selectByMemberPoolId(Long memberPoolId) {
        LambdaQueryWrapper<MemberPoolConfig> queryWrapper = new QueryWrapper<MemberPoolConfig>().lambda();
        queryWrapper.eq(MemberPoolConfig::getMemberPoolId, memberPoolId)
                .eq(MemberPoolConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public List<MemberPoolConfig> selectByMemberPoolId(List<Long> memberPoolIds) {
        LambdaQueryWrapper<MemberPoolConfig> queryWrapper = new QueryWrapper<MemberPoolConfig>().lambda();
        queryWrapper.in(MemberPoolConfig::getMemberPoolId, memberPoolIds)
                .eq(MemberPoolConfig::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return mapper.selectList(queryWrapper);
    }


    public MemberPoolConfig selectByMemberPoolIdFromCache(Long memberPoolId) {
        if(memberPoolId==null || memberPoolId<=0){
            return null;
        }
        // 统一获取缓存实例
        Cache<Long, MemberPoolConfig> cache = CacheManagerCRM.getMemberPoolCache();

        return cache.get(memberPoolId, k -> {
            // 数据库查询逻辑
            return selectByMemberPoolId(k);
        });
    }
}
