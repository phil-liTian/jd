package com.jd.paas.custom.mp.core.repository.mongo.xadyc;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.student.StudentVerifyRecord;
import com.jd.paas.custom.pojo.mongo.xadyc.XADYCMemberDiscount;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class XADYCMemberDiscountRepository extends GrandJoyBaseRepository<XADYCMemberDiscount, Long> {

    public Long count(Criteria where) {
        return count(new Query(where));
    }
}
