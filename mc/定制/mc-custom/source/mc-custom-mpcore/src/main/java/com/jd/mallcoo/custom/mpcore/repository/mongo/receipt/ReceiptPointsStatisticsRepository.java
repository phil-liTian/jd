package com.jd.mallcoo.custom.mpcore.repository.mongo.receipt;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptPointsStatistics;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.util.List;

/**
 * 小票积分统计Repository
 */
@Repository
public class ReceiptPointsStatisticsRepository extends BaseRepository<ReceiptPointsStatistics> {

    /**
     * 根据条件查找统计记录
     */
    public ReceiptPointsStatistics findByConditions(Long mallId, Long storeId, Long activityId, 
                                                   LocalDate statisticsDate) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("StoreId").is(storeId)
                .and("ActivityId").is(activityId)
                .and("StatisticsDate").is(statisticsDate);
//                .and("StatisticsScope").is(statisticsScope);
        
        return queryOne(criteria, true);
    }

    /**
     * 增加统计计数
     */
    public boolean incrementStatistics(Long mallId, Long storeId, Long activityId, 
                                     LocalDate statisticsDate,
                                     long pointsIncrement) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("StoreId").is(storeId)
                    .and("ActivityId").is(activityId)
                    .and("StatisticsDate").is(statisticsDate);
//                    .and("StatisticsScope").is(statisticsScope);
            
            Query query = new Query(criteria);
            Update update = new Update()
                    .inc("Counts", pointsIncrement);

            try {
                mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
                var result = mongoTemplate.updateFirst(query, update, ReceiptPointsStatistics.class);
                return result.getModifiedCount() > 0;
            }
            finally {
                mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
            }


        } catch (Exception e) {
            throw new RuntimeException("增加统计计数失败，mallId: " + mallId + ", StoreId: " + storeId +
                ", ActivityId: " + activityId + ", 错误: " + e.getMessage(), e);
        }
    }

    /**
     * 批量查询统计记录
     */
    public List<ReceiptPointsStatistics> findByStoreAndDateRange(Long mallId, Long storeId, 
                                                               LocalDate startDate, LocalDate endDate,
                                                               Long activityId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("StoreId").is(storeId)
                .and("StatisticsDate").gte(startDate).lte(endDate);
//                .and("statisticsScope").is(statisticsScope);
        if(activityId != null) {
            criteria.and("ActivityId").is(activityId);
        }

        return query(criteria, true);
    }

    /**
     * 根据活动ID查询统计记录
     */
    public List<ReceiptPointsStatistics> findByActivity(Long mallId, Long activityId, Long storeId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("StoreId").is(storeId)
                .and("ActivityId").is(activityId);
//                .and("StatisticsDate").gte(startDate).lte(endDate);
        
        return query(criteria, true);
    }
}