package com.jd.mallcoo.crm.business.ladder.center;

import com.jd.mallcoo.crm.pojo.GradeRecord;
import com.jd.mallcoo.crm.repository.GradeRecordRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2021-05-24
 */
@Service
public class GradeRecordBiz {
    @Autowired
    private GradeRecordRepository gradeRecordRepository;

    /**
     * 获取消费之前的卡级Id
     *
     * @param memberPoolId 会员池Id
     * @param userId       用户Id
     * @param createTime   创建时间
     * @return
     */
    public Long getPreCardTypeId(Long memberPoolId, Long userId, LocalDateTime createTime) {
        if(createTime == null){
            createTime = LocalDateTime.now();
        }

        GradeRecord gradeRecord = gradeRecordRepository.getRecentlyGradeRecordDesc(memberPoolId, userId, createTime);
        if (gradeRecord != null) {
            return gradeRecord.getCardTypeAfterId();
        }

        gradeRecord = gradeRecordRepository.getRecentlyGradeRecordAsc(memberPoolId, userId, createTime);
        if (gradeRecord != null) {
            return gradeRecord.getCardTypeBeforeId();
        }

        return null;
    }
}
