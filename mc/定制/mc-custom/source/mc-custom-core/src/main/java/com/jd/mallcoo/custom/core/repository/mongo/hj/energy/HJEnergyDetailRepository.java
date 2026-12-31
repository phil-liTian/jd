package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetEnergyRankListRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetUserEnergyResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJGreenEnergyDetail;
import org.bson.Document;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationResults;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;


@Repository
public class HJEnergyDetailRepository extends BaseIDRepository<HJGreenEnergyDetail> {


    public Pager<GetUserEnergyResponse.UserEnergyModel> qryUserEnergyListPage(GetEnergyRankListRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("UserId").is(req.getUserId());
        if(req.getType() == 1){
            //能量收入
            criteria.and("EnergyValue").gt(0);
        }else if(req.getType() == 2){
            //能量支持
            criteria.and("EnergyValue").lt(0);
        }
        if(req.getExchangeType() != null && req.getExchangeType() > 0){
            criteria.and("ExchangeType").is(req.getExchangeType());
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetUserEnergyResponse.UserEnergyModel.class, sortFunction, null);
    }

    /**
     * 库端聚合：统计指定用户在截止时刻(含)之前、指定方向的绿能总和。
     * <p>
     * 相比「拉取全部明细回 JVM 再 stream().sum()」，本方法把求和下沉到 MongoDB($match + $group + $sum)，
     * 只返回一个数字，消除大结果集的 BSON 序列化、网络传输与 JVM 对象/GC 开销；
     * 索引扫描工作量与原方案一致，故对数据库是净减负而非增压。
     * <p>
     * 读偏好沿用 MongoTemplate 的基线设置(secondaryPreferred)，与原 query() 口径一致，压力仍落在从库。
     * <p>
     * 【索引要求-需 DBA 创建】否则 $match 退化为全表扫描：
     * <pre>
     * db.HJGreenEnergyDetail.createIndex(
     *     {MallID: 1, UserId: 1, EnergyValue: 1, CreateTime: 1, IsDel: 1},
     *     {name: "ix_mall_user_value_time"}
     * )
     * </pre>
     *
     * @param mallId  商场ID
     * @param userId  用户ID
     * @param endTime 统计截止时刻(CreateTime ≤ endTime，含)
     * @param income  true=统计收入(EnergyValue>0)；false=统计支出(EnergyValue<0，返回值为负数)
     * @return 绿能总和；无匹配明细时返回 0
     */
    public long sumEnergyValue(Long mallId, Long userId, LocalDateTime endTime, boolean income) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and("EnergyValue").gt(0)
                .and(DBConsts.CREATE_TIME).lte(endTime)
                .and(DBConsts.IS_DEL).is(false);
        if (!income) {
            criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("UserId").is(userId)
                    .and("EnergyValue").lt(0)
                    .and(DBConsts.CREATE_TIME).lte(endTime)
                    .and(DBConsts.IS_DEL).is(false);
        }
        Aggregation aggregation = Aggregation.newAggregation(
                Aggregation.match(criteria),
                // group(): 不指定分组键即全量归并为一组；结果只有 0 或 1 条
                Aggregation.group().sum("EnergyValue").as("total"));
        AggregationResults<Document> results =
                mongoTemplate.aggregate(aggregation, getClassT(), Document.class);
        Document doc = results.getUniqueMappedResult();
        if (doc == null) {
            return 0L;
        }
        Object total = doc.get("total");
        // $sum 对 int 字段累加后可能返回 Integer/Long/Double，统一用 Number 兜底转换，避免类型强转异常
        return total instanceof Number ? ((Number) total).longValue() : 0L;
    }

}
