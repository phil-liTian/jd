package com.jd.mallcoo.custom.core.repository.mongo.advertise;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseProjectManagementLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @Description 广告投放项目管理修改记录表
 * @Author qianbingshun.1
 * @Date 2026/1/5 20:51
 **/
@Repository
public class AdvertisePMLogRepository extends BaseRepository<AdvertiseProjectManagementLog> {


    public List<AdvertiseProjectManagementLog> findByAdvertiseProjectManagementId(Long id) {
        Criteria criteria = Criteria.where("AdvertiseProjectManagementId").is(id)
                .and("IsDel").ne(true);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        return mongoTemplate.find(query, getClassT());
    }

    /**
     * 根据广告投放项目管理ID和日期查询创建时间小于等于指定日期的第一条记录
     *
     * @param advertiseProjectManagementId 广告投放项目管理ID
     * @param date                         日期
     * @param isSameDay
     * @return 符合条件的记录
     */
    public AdvertiseProjectManagementLog findFirstByPmIdAndDate(Long advertiseProjectManagementId, LocalDate date, boolean isSameDay) {
        Query query = new Query();
        if (isSameDay) {
            // 如果是同一天，取当天第一条数据
            query.with(Sort.by(Sort.Direction.ASC, "CreateTime"));
        } else {
            // 如果不是同一天，取前一天最后一条数据
            date = date.minusDays(1);
            query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        }
        // 将LocalDate转换为LocalDateTime，设置为当天的23:59:59.999
        LocalDateTime endDateTime = date.atTime(23, 59, 59, 999_000_000);
        Criteria criteria = Criteria.where("AdvertiseProjectManagementId").is(advertiseProjectManagementId)
                .and("CreateTime").lte(endDateTime)
                .and("IsDel").ne(true);
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, getClassT());
    }

}
