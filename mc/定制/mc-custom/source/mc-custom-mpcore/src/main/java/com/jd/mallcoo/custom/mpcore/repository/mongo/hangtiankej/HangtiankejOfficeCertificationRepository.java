package com.jd.mallcoo.custom.mpcore.repository.mongo.hangtiankej;

import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hangtiankej.HangtiankejOfficeCertification;

/**
 * 航天科技-写字楼认证记录Repository
 * @author JoyCode
 * @date 2025-03-10
 */
@Repository
public class HangtiankejOfficeCertificationRepository extends BaseRepository<HangtiankejOfficeCertification> {
    
    /**
     * 根据用户ID查询写字楼认证记录
     * @param userId 用户ID
     * @param mallId 商场ID
     * @return 写字楼认证记录
     */
    public HangtiankejOfficeCertification findByUserId(Long userId, Long mallId) {
        Criteria criteria = Criteria.where("UserID").is(userId);
        criteria.and(DBConsts.MAll_ID).is(mallId);
        return queryOne(criteria);
    }
}