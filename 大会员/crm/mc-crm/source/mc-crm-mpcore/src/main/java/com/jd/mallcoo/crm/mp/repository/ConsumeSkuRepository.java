package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.repository.dao.ConsumeSkuMapper;
import com.jd.mallcoo.crm.pojo.ConsumeSku;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class ConsumeSkuRepository extends ServiceImpl<ConsumeSkuMapper, ConsumeSku> {

    @Resource
    private ConsumeSkuMapper mapper;

    public List<ConsumeSku> selectByProjectIdTradeId(Long groupId, Long projectId, String tradeId) {
        return mapper.selectByProjectIdTradeId(groupId, projectId, tradeId);
    }
}
