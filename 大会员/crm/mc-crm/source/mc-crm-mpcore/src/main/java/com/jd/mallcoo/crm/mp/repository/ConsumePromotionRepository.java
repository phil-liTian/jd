package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.repository.dao.ConsumePromotionMapper;
import com.jd.mallcoo.crm.pojo.ConsumePromotion;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class ConsumePromotionRepository extends ServiceImpl<ConsumePromotionMapper, ConsumePromotion> {

    @Resource
    private ConsumePromotionMapper mapper;

    public List<ConsumePromotion> selectByProjectIdTradeId(Long groupId, Long projectId, String tradeId) {
        return mapper.selectByProjectIdTradeId(groupId, projectId, tradeId);
    }
}
