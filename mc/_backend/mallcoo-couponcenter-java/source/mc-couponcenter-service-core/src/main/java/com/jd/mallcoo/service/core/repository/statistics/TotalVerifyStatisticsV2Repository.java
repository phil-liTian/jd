package com.jd.mallcoo.service.core.repository.statistics;

import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.statistics.StatisticsType;
import com.jd.mallcoo.pojo.statistics.TotalVerifyStatisticsV2;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import com.mongodb.WriteConcern;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 核销统计（累计） - 仓储
 */
@Repository
public class TotalVerifyStatisticsV2Repository extends CouponExtBaseRepository<TotalVerifyStatisticsV2, String> {

    /**
     * 核销统计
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
    public TotalVerifyStatisticsV2 statistics(long mallID, long shopID, long cvrID, long operatingID, String operatingName,
                                              StatisticsType sType, PlatformType platformType, int statisticCount) {
        TotalVerifyStatisticsV2 tvs = null;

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
     * 撤销核销统计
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
    public TotalVerifyStatisticsV2 cancelStatistics(long mallID, long shopID, long cvrID, long operatingID,
                                                    String operatingName, StatisticsType sType, PlatformType platformType, int statisticCount) {
        TotalVerifyStatisticsV2 tvs = null;
        try {
            Query query = new Query(Criteria.where("MallID").is(mallID)
                    .and("ShopID").is(shopID)
                    .and("CVRID").is(cvrID)
                    .and("StatisticsType").is(sType.getCode()));
            Update update = new Update().inc("CancelCount", statisticCount);
            tvs = super.findOneAndUpdate(query, update);
        } catch (Exception ignored) {
        }

        return tvs;
    }

    /**
     * 获取核销总统计列表
     *
     * @param mallID    商场ID
     * @param shopID    商户ID
     * @param sType     统计类型
     * @param cvrIDs    券模板ID集合
     * @param pageSize  每页展示条数
     * @param pageIndex 当前页码
     * @return
     */
    public List<TotalVerifyStatisticsV2> getListByPage(long mallID, long shopID, StatisticsType sType, List<Long> cvrIDs,
                                                       int pageSize, int pageIndex) {
        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("StatisticsType").is(sType.getCode())
                .and("CVRID").gt(0));

        if (cvrIDs != null && !cvrIDs.isEmpty()) {
            query.addCriteria(Criteria.where("CVRID").in(cvrIDs));
        }

        query.with(Sort.by(Sort.Direction.DESC, "UpdateTime"));

        int skipCount = pageSize * (pageIndex - 1);
        query.skip(skipCount).limit(pageSize);

        return super.getList(query);
    }

    /**
     * 根据条件获取核销总统计
     *
     * @param statisticsType 统计类型
     * @param mallID         商场ID
     * @param shopID         商户ID
     * @param cvrID          券模板ID
     * @return 核销总统计
     */
    public TotalVerifyStatisticsV2 getTotalVerifyStatistics(int statisticsType, long mallID, long shopID, long cvrID) {
        Criteria criteria = Criteria.where("StatisticsType").is(statisticsType)
                .and("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("CVRID").is(cvrID);

        Query query = new Query(criteria);
        return super.get(query);
    }
}
