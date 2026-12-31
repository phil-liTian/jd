package com.jd.mallcoo.custom.core.repository.mongo.hangtiankej;

import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hangtiankej.HangtiankejOfficeCertification;

/**
 * 航天科技-写字楼认证记录Repository
 * @author JoyCode
 * @date 2025-03-11
 */
@Repository
public class HangtiankejOfficeCertificationRepository extends BaseRepository<HangtiankejOfficeCertification> {
    
    
    /**
     * 根据用户ID查询最新的一条写字楼认证记录
     * @param userId 用户ID
     * @param mallId 商场ID
     * @return 最新的写字楼认证记录
     */
    public HangtiankejOfficeCertification findLatestOfficeRecord(Long userId, Long mallId) {
        if (userId == null || mallId == null) {
            throw new IllegalArgumentException("用户ID和商场ID不能为空");
        }
        
        try {
            // 注意字段名大小写：UserID, MallID, Status, IsDel
            Criteria criteria = Criteria.where("UserID").is(userId);
            criteria.and(DBConsts.MAll_ID).is(mallId);
            criteria.and(DBConsts.IS_DEL).ne(true);
            Query query = new Query(criteria);
            // 按创建时间降序排序，确保最新的在前
            query.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
            return mongoTemplate.findOne(query, HangtiankejOfficeCertification.class);
        } catch (Exception e) {
            // 记录详细的错误信息，但不抛出异常，让上层决定如何处理
            String errorMsg = String.format("查询写字楼认证记录失败: userId=%s, mallId=%s", userId, mallId);
            throw new RuntimeException(errorMsg, e);
        }
    }
}