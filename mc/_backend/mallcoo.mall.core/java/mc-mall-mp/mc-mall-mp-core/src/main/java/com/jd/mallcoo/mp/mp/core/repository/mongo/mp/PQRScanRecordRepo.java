package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.pqrcode.PQRBusinessType;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScanRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 二维码扫描记录 Repository
 * 对应 .NET: PQRScanRecordRepo
 */
@Repository
public class PQRScanRecordRepo extends SPMallBaseRepository<PQRScanRecord, Long> {

    /**
     * 分页获取扫码记录
     */
    public List<PQRScanRecord> getList(Long mallId, LocalDateTime startTime, LocalDateTime endTime,
                                        String scene, String location, Integer businessType, Integer statisticType,
                                        Integer pageIndex, Integer pageSize) {
        Criteria criteria = buildCriteria(mallId, startTime, endTime, scene, location,
                businessType, statisticType);

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getList(query);
    }

    /**
     * 获取扫码记录总数
     */
    public long getCount(Long mallId, LocalDateTime startTime, LocalDateTime endTime,
                         String scene, String location, Integer businessType, Integer statisticType) {
        Criteria criteria = buildCriteria(mallId, startTime, endTime, scene, location,
                businessType, statisticType);

        return count(new Query(criteria));
    }
    /** 与 C# 列表及导出使用相同的精确筛选条件。 */
    private Criteria buildCriteria(Long mallId, LocalDateTime startTime, LocalDateTime endTime,
                                   String scene, String location, Integer businessType, Integer statisticType) {
        Criteria criteria = Criteria.where("MallID").is(mallId);
        if (startTime != null || endTime != null) {
            Criteria time = criteria.and("CreateTime");
            if (startTime != null) {
                time.gte(startTime);
            }
            if (endTime != null) {
                time.lte(endTime);
            }
        }
        if (scene != null && !scene.trim().isEmpty()) {
            criteria.and("Scene").is(scene);
        }
        if (location != null && !location.trim().isEmpty()) {
            criteria.and("Location").is(location);
        }
        if (businessType != null) {
            criteria.and("BusinessType").is(businessType);
        }
        if (statisticType != null) {
            criteria.and("StatisticType").is(statisticType);
        }
        return criteria;
    }

}
