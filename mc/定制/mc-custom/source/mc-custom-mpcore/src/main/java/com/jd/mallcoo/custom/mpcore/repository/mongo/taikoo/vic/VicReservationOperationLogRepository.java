package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationOperationLog;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇预约操作日志Repository
 */
@Repository
public class VicReservationOperationLogRepository extends BaseIDRepository<VicReservationOperationLog> {


    /**
     * 查询操作日志
     * @param mallId 商场ID
     * @param reservationRecordId 预约记录ID
     * @return 分页结果
     */
    public List<VicReservationOperationLog> queryList(long mallId, Long reservationRecordId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        criteria.and("reservationRecordId").is(reservationRecordId);
        return query(criteria);
    }
}