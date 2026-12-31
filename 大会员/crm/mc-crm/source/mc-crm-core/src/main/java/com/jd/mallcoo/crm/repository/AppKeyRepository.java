package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.AppKey;
import com.jd.mallcoo.crm.repository.dao.AppKeyMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class AppKeyRepository {
    @Resource
    private AppKeyMapper mapper;

    public AppKey getByPublicKey(String publicKey) {
        LambdaQueryWrapper<AppKey> queryWrapper = new QueryWrapper<AppKey>().lambda();
        queryWrapper.eq(AppKey::getPublicKey, publicKey).eq(AppKey::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }
}
