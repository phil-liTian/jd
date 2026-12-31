package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicUserReservationRemark;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/11/17
 * @Desc 太古汇用户预约备注信息Repository
 */
@Repository
public class VicUserReservationRemarkRepository extends BaseRepository<VicUserReservationRemark> {

    /**
     * 根据用户ID查询所有预约备注
     * @param mallId 商场ID
     * @param userId 用户ID
     * @return 预约备注列表
     */
    public List<VicUserReservationRemark> findByUserId(Long mallId, Long userId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("userId").is(userId);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "createTime"));
        return mongoTemplate.find(query, VicUserReservationRemark.class);
    }

    /**
     * 根据预约记录ID查询备注
     * @param mallId 商场ID
     * @param reservationId 预约记录ID
     * @return 预约备注
     */
    public VicUserReservationRemark findByReservationId(Long mallId, String reservationId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("reservationId").is(reservationId);
        return queryOne(criteria);
    }

    /**
     * 根据用户ID和预约记录ID查询备注
     * @param mallId 商场ID
     * @param userId 用户ID
     * @param reservationId 预约记录ID
     * @return 预约备注
     */
    public VicUserReservationRemark findByUserIdAndReservationId(Long mallId, Long userId, String reservationId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("userId").is(userId)
                .and("reservationId").is(reservationId);
        return queryOne(criteria);
    }
}