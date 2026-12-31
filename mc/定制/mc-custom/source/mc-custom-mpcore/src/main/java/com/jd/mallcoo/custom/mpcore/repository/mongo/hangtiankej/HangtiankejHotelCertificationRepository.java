package com.jd.mallcoo.custom.mpcore.repository.mongo.hangtiankej;

import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hangtiankej.HangtiankejHotelCertification;

/**
 * 航天科技-酒店认证记录Repository
 * @author JoyCode
 * @date 2025-03-06
 */
@Repository
public class HangtiankejHotelCertificationRepository extends BaseRepository<HangtiankejHotelCertification> {
    
    /**
     * 根据用户ID查询酒店认证记录
     * @param userId 用户ID
     * @param mallId 商场ID
     * @return 酒店认证记录
     */
    public HangtiankejHotelCertification findByUserId(Long userId, Long mallId) {
        Criteria criteria = Criteria.where("UserID").is(userId);
        criteria.and(DBConsts.MAll_ID).is(mallId);
        return queryOne(criteria);
    }
    
    /**
     * 根据用户ID查询最新的一条酒店认证记录
     * @param userId 用户ID
     * @param mallId 商场ID
     * @return 最新的酒店认证记录
     */
    public HangtiankejHotelCertification findLatestHotelRecord(Long userId, Long mallId) {
        // 注意字段名大小写：UserID, MallID, Status, IsDel
        Criteria criteria = Criteria.where("UserID").is(userId);
        criteria.and(DBConsts.MAll_ID).is(mallId);
        criteria.and(DBConsts.IS_DEL).ne(true);
        Query query = new Query(criteria);
        // 按创建时间降序排序，确保最新的在前
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return mongoTemplate.findOne(query, HangtiankejHotelCertification.class);
    }
}