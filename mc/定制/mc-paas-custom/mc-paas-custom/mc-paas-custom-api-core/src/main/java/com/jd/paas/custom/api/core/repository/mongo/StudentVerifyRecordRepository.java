package com.jd.paas.custom.api.core.repository.mongo;

import com.jd.paas.custom.pojo.mongo.student.StudentVerifyRecord;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 14:43
 * @Desc 学生认证记录
 */
@Repository
public class StudentVerifyRecordRepository extends GrandJoyBaseRepository<StudentVerifyRecord, Long> {

    public StudentVerifyRecord findValidVerifyRecord(long mallId,long userId) {
        if(userId <=0 )
            return null;
        Criteria criteria = Criteria.where("mallId").is(mallId)
                .and("verifyStatus").is(1)
                .and("userId").is(userId)
                .and("startTime").lte(LocalDateTime.now())
                .and("endTime").gt(LocalDateTime.now());
        return get(new Query(criteria), ReadPreference.primaryPreferred());
    }
}




