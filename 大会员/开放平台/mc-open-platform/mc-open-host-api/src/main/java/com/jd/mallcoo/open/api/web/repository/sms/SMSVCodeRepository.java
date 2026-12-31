package com.jd.mallcoo.open.api.web.repository.sms;

import com.jd.mallcoo.open.api.web.enums.SMSType;
import com.jd.mallcoo.open.api.web.model.sms.entity.SMSVCode;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 短信验证码仓储
 */
@Slf4j
@Repository
public class SMSVCodeRepository extends OpenExtBaseMongoRepository<SMSVCode, String> {

    /**
     * 插入验证码记录
     *
     * @param entity 验证码实体
     */
    public void insert(SMSVCode entity) {
        insertAndReturn(entity);
    }

    /**
     * 根据条件查询最新的验证码
     *
     * @param appID   应用ID
     * @param mallID  商场ID
     * @param mobile  手机号
     * @param smsType 短信类型
     * @return 验证码实体
     */
    public SMSVCode getByAppIdAndMallIdAndMobileAndSmsType(String appID, Long mallID, String mobile, SMSType smsType) {
        Query query = new Query();
        query.addCriteria(Criteria.where("AppID").is(appID)
                .and("MallID").is(mallID)
                .and("Mobile").is(mobile)
                .and("SMSType").is(smsType.getCode()));
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        query.limit(1);
        return get(query);
    }

    /**
     * 校验验证码
     *
     * @param appID   应用ID
     * @param mallID  商场ID
     * @param mobile  手机号
     * @param vCode   验证码
     * @param smsType 短信类型
     * @return 验证码实体（如果存在且未过期）
     */
    public SMSVCode getByAppIdAndMallIdAndMobileAndVCodeAndSmsType(String appID, Long mallID, String mobile, String vCode, SMSType smsType) {
        Query query = new Query();
        query.addCriteria(Criteria.where("AppID").is(appID)
                .and("MallID").is(mallID)
                .and("Mobile").is(mobile)
                .and("VCode").is(vCode)
                .and("SMSType").is(smsType.getCode())
                .and("ExpiredTime").gt(LocalDateTime.now()));
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        query.limit(1);
        return get(query);
    }

    /**
     * 删除验证码记录
     *
     * @param id 验证码ID
     */
    public void deleteById(String id) {
        Query query = new Query(Criteria.where("_id").is(id));
        getMongoTemplate().remove(query, getEntityClass());
    }
}
