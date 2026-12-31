package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.repository.dao.ConsumePayMapper;
import com.jd.mallcoo.crm.pojo.ConsumePay;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class ConsumePayRepository extends ServiceImpl<ConsumePayMapper, ConsumePay> {

    @Resource
    private ConsumePayMapper mapper;

    public List<ConsumePay> selectByProjectIdTradeId(Long groupId, Long projectId, String tradeId) {
        return mapper.selectByProjectIdTradeId(groupId, projectId, tradeId);
    }
}
