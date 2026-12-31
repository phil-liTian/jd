package com.jd.paas.custom.mp.core.repository.mongo;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.enums.OperatorTypeEnum;
import com.jd.paas.custom.common.enums.VerifySourceEnum;
import com.jd.paas.custom.mp.contract.request.student.UserVerifyRequest;
import com.jd.paas.custom.mp.contract.request.student.VerifyRecordListRequest;
import com.jd.paas.custom.mp.contract.response.dto.student.StudentVerifyRecordDto;
import com.jd.paas.custom.pojo.mongo.student.StudentVerifyRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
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

    public Pager<StudentVerifyRecordDto> verifyRecordList(VerifyRecordListRequest request) {
        return getPageList(buildCriteria(request), request, DBConst.CREATE_TIME, Sort.Direction.DESC, StudentVerifyRecordDto.class,(o1,o2)->{
            VerifySourceEnum verifySourceEnum = CommonEnum.getEnum(o1.getVerifySource(), VerifySourceEnum.class);
            o2.setVerifySourceDesc(verifySourceEnum.getDesc());
            OperatorTypeEnum operatorTypeEnum = CommonEnum.getEnum(o1.getOperatorType(), OperatorTypeEnum.class);
            o2.setOperatorTypeDesc(operatorTypeEnum.getDesc());
        });
    }


    private Criteria buildCriteria(VerifyRecordListRequest request) {
        Criteria criteria = Criteria.where("mallId").is(request.getMallId());
        if (request.getMobile() != null && !request.getMobile().isEmpty()) {
            criteria.and("mobile").is(request.getMobile());
        }

        if (StringUtils.isNotBlank(request.getCardNo())) {
            criteria.and("cardNo").is(request.getCardNo());
        }

        if (request.getVerifySource() != null) {
            criteria.and("verifySource").is(request.getVerifySource());
        }

        if (StringUtils.isNotBlank(request.getCustomParam())) {
            criteria.and("customParam").is(request.getCustomParam());
        }

        if (request.getOperatorType() != null) {
            criteria.and("operatorType").is(request.getOperatorType());
        }

        if (request.getCreateStartTime() != null && request.getCreateEndTime() != null) {
            criteria.and("createTime").gte(request.getCreateStartTime()).lt(request.getCreateEndTime());
        }
        return criteria;
    }

    public StudentVerifyRecord findValidVerifyRecord(UserVerifyRequest request) {
        Criteria criteria = Criteria.where("mallId").is(request.getMallId())
                .and("verifyStatus").is(1)
                .and("startTime").lte(LocalDateTime.now())
                .and("endTime").gt(LocalDateTime.now());
        if(request.getUserId()!=null){
            criteria.and("userId").is(request.getUserId());
        }
        else if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }
        else if (StringUtils.isNotBlank(request.getCardNo())) {
            criteria.and("cardNo").is(request.getCardNo());
        }
        return get(new Query(criteria));
    }

    public StudentVerifyRecord findByIdAndMallId(Long id, Long mallId) {
        Criteria criteria = Criteria.where("mallId").is(mallId)
                .and(DBConst.ID).is(id);
        return get(new Query(criteria));
    }
}




