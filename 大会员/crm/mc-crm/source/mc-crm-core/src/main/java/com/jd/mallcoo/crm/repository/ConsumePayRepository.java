package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.ConsumePay;
import com.jd.mallcoo.crm.repository.dao.ConsumePayMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class ConsumePayRepository {
    @Resource
    private ConsumePayMapper consumePayMapper;

    public boolean insertBatch(List<ConsumePay> listInsertConsumePay) {
        if(!listInsertConsumePay.isEmpty()){
            for (var cs :listInsertConsumePay){
                consumePayMapper.insert(cs);
            }
        }
        return true;
    }
}
