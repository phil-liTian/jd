package com.jd.mallcoo.custom.core.repository.mongo.common;

import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.PersonalAuthQuota;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2024/12/27 10:21
 * @Desc
 */
@Repository
public class PersonalAuthQuotaRepository extends BaseStringRepository<PersonalAuthQuota> {

    /**
     * 额度扣减，是否超上限
     * @param appId
     * @return true超过上限
     */
    public boolean decPersonalAuthQuota(String appId) {
        Criteria criteria = Criteria.where("appId").is(appId)
                .and("remainQuota").gt(0);
        Update update = new Update();
        update.inc("remainQuota", -1);
        update.inc("usedQuota", 1);
        update.set("UpdateTime", LocalDateTime.now());

        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(false);
        options.returnNew(true);

        PersonalAuthQuota quota = mongoTemplate.findAndModify(new Query(criteria), update, options, PersonalAuthQuota.class);
        return quota==null;
    }

    /**
     * 额度归还
     * @param appId
     * @return
     */
    public boolean incPersonalAuthQuota(String appId) {
        Criteria criteria = Criteria.where("appId").is(appId)
                .and("usedQuota").gt(0);
        Update update = new Update();
        update.inc("remainQuota", 1);
        update.inc("usedQuota", -1);
        update.set("UpdateTime", LocalDateTime.now());

        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(false);
        options.returnNew(true);

        PersonalAuthQuota quota = mongoTemplate.findAndModify(new Query(criteria), update, options, PersonalAuthQuota.class);
        return quota!=null;
    }


    /**
     * 额度初始化
     */
    public void initPersonalAuthQuota(PersonalAuthQuota quota) {
        mongoTemplate.save(quota);
    }

    /**
     * 查询额度
     * @param appId
     * @return
     */
    public PersonalAuthQuota getPersonalAuthQuota(String appId) {
        return mongoTemplate.findOne(new Query(Criteria.where("appId").is(appId)), PersonalAuthQuota.class);
    }
}
