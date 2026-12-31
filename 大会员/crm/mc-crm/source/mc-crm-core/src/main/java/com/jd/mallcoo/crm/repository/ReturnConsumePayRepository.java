package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.ReturnConsumePay;
import com.jd.mallcoo.crm.repository.dao.ReturnConsumePayMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class ReturnConsumePayRepository {
    @Resource
    private ReturnConsumePayMapper returnConsumePayMapper;

    public boolean insertBatch(List<ReturnConsumePay> listInsertConsumePay) {
        if(!listInsertConsumePay.isEmpty()){
            for (var cs :listInsertConsumePay){
                returnConsumePayMapper.insert(cs);
            }
        }
        return true;
    }
}
