package com.jd.mallcoo.custom.mpcore.repository.mongo.sytgl;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.dto.sytgl.SytglParkingAggConfigDto;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.sytgl.SytglParkingAggConfig;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

/**
 * 三亚太古里 车场聚合页配置 Repository（MP 读写）
 */
@Repository
public class SytglParkingAggConfigRepository extends BaseRepository<SytglParkingAggConfig> {

    /**
     * 查询商场下全部有效配置，按 SortWeight asc, _id asc 排序
     */
    public List<SytglParkingAggConfig> listByMallId(long mallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Order.asc("SortWeight"), Sort.Order.asc(DBConsts.ID)));
        return mongoTemplate.find(query, SytglParkingAggConfig.class);
    }

    public List<SytglParkingAggConfigDto> listDtoByMallId(long mallId) {
        List<SytglParkingAggConfig> list = listByMallId(mallId);
        return ModelConverterUtil.toVos(list, SytglParkingAggConfigDto.class);
    }

    public SytglParkingAggConfig getByIdAndMallId(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(criteria), SytglParkingAggConfig.class);
    }

    public List<SytglParkingAggConfig> listByIdsAndMallId(List<Long> ids, long mallId) {
        if (ids == null || ids.isEmpty()) {
            return Collections.emptyList();
        }
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.find(new Query(criteria), SytglParkingAggConfig.class);
    }

    public boolean updateConfig(SytglParkingAggConfig config) {
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(config.getMallid()).and(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("ImageUrl", config.getImageUrl());
        update.set("Link", config.getLink());
        update.set("SortWeight", config.getSortWeight());
        update.set(DBConsts.UPDATOR_ID, config.getUpdatorId());
        update.set(DBConsts.UPDATOR, config.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.findAndModify(new Query(where), update, SytglParkingAggConfig.class);
        return result != null;
    }

    public boolean logicalDelete(long id, long mallId, long updatorId, String updator) {
        Criteria where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set(DBConsts.IS_DEL, true);
        update.set(DBConsts.BIZSTATUS, 3);
        update.set(DBConsts.UPDATOR_ID, updatorId);
        update.set(DBConsts.UPDATOR, updator);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.findAndModify(new Query(where), update, SytglParkingAggConfig.class);
        return result != null;
    }

    public void logicalDeleteBatch(List<Long> ids, long mallId, long updatorId, String updator) {
        if (ids == null || ids.isEmpty()) {
            return;
        }
        Criteria where = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set(DBConsts.IS_DEL, true);
        update.set(DBConsts.BIZSTATUS, 3);
        update.set(DBConsts.UPDATOR_ID, updatorId);
        update.set(DBConsts.UPDATOR, updator);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateMulti(new Query(where), update, SytglParkingAggConfig.class);
    }
}
