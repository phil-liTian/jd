package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.ConsumePromotion;
import com.jd.mallcoo.crm.repository.dao.ConsumePromotionMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class ConsumePromotionRepository {
    @Resource
    private ConsumePromotionMapper consumePromotionMapper;

    public boolean insertBatch(List<ConsumePromotion> listInsertConsumePromotion) {
        if(!listInsertConsumePromotion.isEmpty()){
            for (var cs :listInsertConsumePromotion){
                consumePromotionMapper.insert(cs);
            }
        }
        return true;
    }
}
