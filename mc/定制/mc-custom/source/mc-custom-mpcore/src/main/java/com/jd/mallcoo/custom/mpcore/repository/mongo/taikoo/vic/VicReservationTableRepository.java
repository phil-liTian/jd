package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationTable;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇预约桌台Repository
 */
@Repository
public class VicReservationTableRepository extends BaseIDRepository<VicReservationTable> {

    /**
     * 获取所有可用桌台
     * @param mallId 商场ID
     * @return 桌台列表
     */
    public List<VicReservationTable> findAllEnabledTables(long mallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("enabled").is(true);//已启用
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "sortOrder"));
        return query(query);
    }

    /**
     * 根据桌台ID查询桌台
     * @param tableId 桌台ID
     * @param mallId 商场ID
     * @return 桌台信息
     */
    public VicReservationTable findByTableId(String tableId, String mallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("tableId").is(tableId);
        return queryOne(criteria);
    }

    /**
     * 更新桌台状态
     * @param tableId 桌台ID
     * @param enabled 状态（false: 禁用, true: 启用）
     * @param mallId 商场ID
     * @return 更新结果
     */
    public void updateTableStatus(String tableId, boolean enabled, String mallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("tableId").is(tableId);
        Update update = new Update().set("enabled", enabled);
        update(new Query(criteria), update);
    }
}