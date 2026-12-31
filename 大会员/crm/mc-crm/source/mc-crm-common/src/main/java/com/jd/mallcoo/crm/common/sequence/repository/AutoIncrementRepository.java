package com.jd.mallcoo.crm.common.sequence.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.common.sequence.repository.dao.AutoIncrementMapper;
import com.jd.mallcoo.crm.pojo.AutoIncrement;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.HashMap;
import java.util.Map;

/**
 * @author zzc
 */
@Repository
public class AutoIncrementRepository {
    @Resource
    private AutoIncrementMapper mapper;

    public AutoIncrement getMaxId(String tableName, String fieldName, Long bizId, Integer bizType) {
        LambdaQueryWrapper<AutoIncrement> queryWrapper = new QueryWrapper<AutoIncrement>().lambda();
        queryWrapper.eq(AutoIncrement::getCollectionName, tableName)
                .eq(AutoIncrement::getFieldName, fieldName)
                .eq(AutoIncrement::getBusinessId, bizId).eq(AutoIncrement::getBusinessType, bizType)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public int insert(AutoIncrement entity) {
        return mapper.insert(entity);
    }

    public int updateMaxId(Map<String, Object> map) {
        return mapper.updateMaxId(map);
    }
}
