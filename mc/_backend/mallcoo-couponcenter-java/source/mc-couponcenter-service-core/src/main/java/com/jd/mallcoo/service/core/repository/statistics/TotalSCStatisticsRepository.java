package com.jd.mallcoo.service.core.repository.statistics;

import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.statistics.StatisticsType;
import com.jd.mallcoo.pojo.statistics.TotalSendCouponStatistics;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import com.mongodb.WriteConcern;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 发券统计（累计）- 仓储
 */
@Repository
public class TotalSCStatisticsRepository extends CouponExtBaseRepository<TotalSendCouponStatistics, String> {

    /**
     * 统计
     *
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @param operatingID    操作人ID
     * @param operatingName  操作人名称
     * @param sType          统计类别
     * @param platformType   券模块类别
     * @param statisticCount 统计数量（默认+1）
     * @return
     */
    public TotalSendCouponStatistics statistics(long mallID, long shopID, long cvrID, long operatingID, String operatingName,
                                                StatisticsType sType, PlatformType platformType, int statisticCount) {
        TotalSendCouponStatistics tvs = null;

        String only = String.format("%d_%d_%d_%d", mallID, shopID, cvrID, sType.getCode());
        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("CVRID").is(cvrID)
                .and("StatisticsType").is(sType.getCode())
                .and("Only").is(only));

        Update update = new Update()
                .inc("Count", statisticCount)
                .set("UpdateTime", LocalDateTime.now());

        try {
            tvs = super.findOneAndUpdate(query, update, true, WriteConcern.ACKNOWLEDGED);
        } catch (Exception e) {
            // 多线程时会导致重复报错，报错后表示有数据了，所以直接修改一次就行
            try {
                tvs = super.findOneAndUpdate(query, update);
            } catch (Exception ignored) {
            }

        }

        return tvs;
    }

    /**
     * 根据条件查询发券统计列表（分页）
     *
     * @param statisticsType 统计类型
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrIDs         券模板ID集合（可选）
     * @param pageSize       每页条数
     * @param skipCount      跳过条数
     * @return 发券统计列表
     */
    public List<TotalSendCouponStatistics> getSendStatisticsList(int statisticsType, long mallID, long shopID, List<Long> cvrIDs, int pageSize, int skipCount) {
        Criteria criteria = Criteria.where("StatisticsType").is(statisticsType)
                .and("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("CVRID").gt(0);

        if (cvrIDs != null && !cvrIDs.isEmpty()) {
            criteria = criteria.and("CVRID").in(cvrIDs);
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "UpdateTime"));
        query.skip(skipCount).limit(pageSize);

        return super.getList(query);
    }

    /**
     * 根据条件获取发券总统计
     *
     * @param statisticsType 统计类型
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @return 发券总统计
     */
    public TotalSendCouponStatistics getTotalSendStatistics(int statisticsType, long mallID, long shopID, long cvrID) {
        Criteria criteria = Criteria.where("StatisticsType").is(statisticsType)
                .and("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("CVRID").is(cvrID);

        Query query = new Query(criteria);
        return super.get(query);
    }
}
