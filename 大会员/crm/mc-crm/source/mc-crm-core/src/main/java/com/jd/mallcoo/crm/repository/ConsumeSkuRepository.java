package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.ConsumeSku;
import com.jd.mallcoo.crm.repository.dao.ConsumeSkuMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class ConsumeSkuRepository {
    @Resource
    private ConsumeSkuMapper consumeSkuMapper;

    public List<ConsumeSku> getListByTradeIDs(Long pid, List<String> consumerefidlist) {
        QueryWrapper<ConsumeSku> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ConsumeSku::getProjectId, pid)
                .in(ConsumeSku::getTradeId, consumerefidlist)
                .eq(ConsumeSku::getBizStatus, BizStatusEnum.NORMAL.getCode());

        return consumeSkuMapper.selectList(queryWrapper);
    }

    public boolean insertBatch(List<ConsumeSku> listInsertConsumeSkus) {
        if(!listInsertConsumeSkus.isEmpty()){
            for (var cs :listInsertConsumeSkus){
                consumeSkuMapper.insert(cs);
            }
        }
        return true;

    }
}
