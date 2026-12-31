package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.github.benmanes.caffeine.cache.Cache;
import com.github.benmanes.caffeine.cache.Caffeine;
import com.jd.mallcoo.crm.cache.CacheManagerCRM;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import com.jd.mallcoo.crm.repository.dao.MemberCardConfigMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;

/**
 * @author zzc
 */
@Repository
public class MemberCardConfigRepository {
    @Resource
    private MemberCardConfigMapper mapper;

    public MemberCardConfig getByIdAndMemberPoolId(Long id, Long memberPoolId) {
        LambdaQueryWrapper<MemberCardConfig> queryWrapper = new QueryWrapper<MemberCardConfig>().lambda();
        queryWrapper.eq(MemberCardConfig::getId, id).eq(MemberCardConfig::getMemberPoolId, memberPoolId)
                .last("limit 1");
        MemberCardConfig entity = mapper.selectOne(queryWrapper);
        return entity;
    }

    public MemberCardConfig getById(Long id) {
        MemberCardConfig entity = mapper.selectById(id);
        return entity;
    }

    /**
     * 根据会员池ID查询列表
     *
     * @param memberPoolId 会员池ID
     * @return
     */
    public List<MemberCardConfig> getMemberCardConfigList(Long memberPoolId) {
        LambdaQueryWrapper<MemberCardConfig> queryWrapper = new QueryWrapper<MemberCardConfig>().lambda();
        queryWrapper.eq(MemberCardConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(MemberCardConfig::getMemberPoolId, memberPoolId);
        List<MemberCardConfig> list = mapper.selectList(queryWrapper);
        return list;
    }

    public List<MemberCardConfig> getNormalList() {
        LambdaQueryWrapper<MemberCardConfig> queryWrapper = new QueryWrapper<MemberCardConfig>().lambda();
        queryWrapper.eq(MemberCardConfig::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<MemberCardConfig> list = mapper.selectList(queryWrapper);
        return list;
    }

    public List<MemberCardConfig> selectByMemberPoolId(Long memberPoolId) {
        LambdaQueryWrapper<MemberCardConfig> queryWrapper = new QueryWrapper<MemberCardConfig>().lambda();
        queryWrapper.eq(MemberCardConfig::getMemberPoolId, memberPoolId);
        return mapper.selectList(queryWrapper);
    }


    public List<MemberCardConfig> selectByMemberPoolIdFromCache(Long memberPoolId) {
        if(memberPoolId==null || memberPoolId<=0){
            return new ArrayList<>();
        }

        // 统一获取缓存实例
        Cache<Long, List<MemberCardConfig>> cache = CacheManagerCRM.getMemberCardConfigCache();

        return cache.get(memberPoolId, k -> {
            // 数据库查询逻辑
            return selectByMemberPoolId(k);
        });
    }
}
