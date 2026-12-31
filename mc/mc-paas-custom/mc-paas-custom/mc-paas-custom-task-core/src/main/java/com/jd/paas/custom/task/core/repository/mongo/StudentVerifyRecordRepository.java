package com.jd.paas.custom.task.core.repository.mongo;

import com.jd.paas.custom.pojo.mongo.student.StudentVerifyRecord;
import com.jd.paas.custom.task.core.dto.OpenCardNotifyDto;
import com.mongodb.WriteConcern;
import com.mongodb.client.result.UpdateResult;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 14:43
 * @Desc 学生认证记录
 */
@Repository
public class StudentVerifyRecordRepository extends GrandJoyBaseRepository<StudentVerifyRecord, Long> {

    /**
     * 批量更新会员的信息
     * @param openCardNotify
     */
    public void updateMembersInfo(OpenCardNotifyDto openCardNotify) {
        Criteria criteria = Criteria.where("mallId").is(openCardNotify.getMallID())
                .and("userId").is(openCardNotify.getUID());
        Update update = new Update();
        update.set("cardNo", openCardNotify.getCardNo());
        update.set("mobile", openCardNotify.getMobile());
        UpdateResult updateResult = updateMany(new Query(criteria), update);
    }
}




