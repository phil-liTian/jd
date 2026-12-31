package com.jd.mallcoo.service.core.repository.statistics;

import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.statistics.StatisticsType;
import com.jd.mallcoo.pojo.statistics.DailyVerifyStatisticsV2;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import com.mongodb.WriteConcern;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 核销统计（每日） - 仓储
 */
@Repository
public class DailyVerifyStatisticsV2Repository extends CouponExtBaseRepository<DailyVerifyStatisticsV2, String> {

    /**
     * 核销统计
     *
     * @param mallID          商场ID
     * @param shopID          商户ID
     * @param cvrID           券模板ID
     * @param createTimeCount 日期的天数
     * @param operatingID     操作人ID
     * @param operatingName   操作人名称
     * @param sType           统计类别
     * @param platformType    券模块类别
     * @param statisticCount  统计数量（默认+1）
     * @return
     */
    public DailyVerifyStatisticsV2 statistics(long mallID, long shopID, long cvrID, long createTimeCount, long operatingID,
                                              String operatingName, StatisticsType sType, PlatformType platformType, int statisticCount) {
        DailyVerifyStatisticsV2 dvs = null;

        String only = String.format("%d_%d_%d_%d_%d", mallID, shopID, cvrID, sType.getCode(), createTimeCount);
        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("CVRID").is(cvrID)
                .and("StatisticsType").is(sType.getCode())
                .and("CreateTimeCount").is(createTimeCount)
                .and("Only").is(only));

        Update update = new Update()
                .inc("Count", statisticCount)
                .set("CreateTime", LocalDateTime.now());

        try {
            dvs = super.findOneAndUpdate(query, update, true, true, WriteConcern.ACKNOWLEDGED);
        } catch (Exception e) {
            // 多线程时会导致重复报错，报错后表示有数据了，所以直接修改一次就行
            try {
                dvs = super.findOneAndUpdate(query, update);
            } catch (Exception ignored) {
            }
        }

        return dvs;
    }

    /**
     * 撤销核销统计
     *
     * @param mallID          商场ID
     * @param shopID          商户ID
     * @param cvrID           券模板ID
     * @param createTimeCount 日期的天数
     * @param operatingID     操作人ID
     * @param operatingName   操作人名称
     * @param sType           统计类别
     * @param platformType    券模块类别
     * @param statisticCount  统计数量（默认+1）
     * @return
     */
    public DailyVerifyStatisticsV2 cancelStatistics(long mallID, long shopID, long cvrID, long createTimeCount, long operatingID,
                                                    String operatingName, StatisticsType sType, PlatformType platformType, int statisticCount) {
        DailyVerifyStatisticsV2 dvs = null;
        try {
            Query query = new Query(Criteria.where("MallID").is(mallID)
                    .and("ShopID").is(shopID)
                    .and("CVRID").is(cvrID)
                    .and("StatisticsType").is(sType.getCode())
                    .and("CreateTimeCount").is(createTimeCount));

            Update update = new Update().inc("CancelCount", 1);

            dvs = super.findOneAndUpdate(query, update);
        } catch (Exception ignored) {
        }

        return dvs;
    }

    /**
     * 根据条件查询每日核销统计列表
     *
     * @param statisticsType 统计类型
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param startTime      开始时间
     * @param endTime        结束时间
     * @return 每日核销统计列表
     */
    public List<DailyVerifyStatisticsV2> getDailyVerifyStatisticsList(int statisticsType, long mallID, long shopID, long cvrID,
                                                                      java.time.LocalDateTime startTime, java.time.LocalDateTime endTime) {
        Criteria criteria = Criteria.where("StatisticsType").is(statisticsType)
                .and("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("CVRID").is(cvrID)
                .and("CreateTime").gte(startTime).lte(endTime);

        Query query = new Query(criteria);
        query.with(org.springframework.data.domain.Sort.by(org.springframework.data.domain.Sort.Direction.DESC, "CreateTimeCount"));

        return super.getList(query);
    }
}
