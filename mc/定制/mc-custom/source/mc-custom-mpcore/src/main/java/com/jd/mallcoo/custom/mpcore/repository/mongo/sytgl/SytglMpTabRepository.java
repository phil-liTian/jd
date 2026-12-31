package com.jd.mallcoo.custom.mpcore.repository.mongo.sytgl;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.dto.sytgl.SytglTabConfigDto;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.sytgl.SytglMpTab;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

/**
 * 三亚太古里 Tab 配置 Repository（MP 读写）
 */
@Repository
public class SytglMpTabRepository extends BaseRepository<SytglMpTab> {

    /**
     * 查询商场下全部有效 Tab，按 SortWeight asc, _id asc 排序
     */
    public List<SytglMpTab> listByMallId(long mallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Order.asc("SortWeight"), Sort.Order.asc(DBConsts.ID)));
        return mongoTemplate.find(query, SytglMpTab.class);
    }

    /**
     * 查询商场下全部有效 Tab（转 Dto）
     */
    public List<SytglTabConfigDto> listDtoByMallId(long mallId) {
        List<SytglMpTab> list = listByMallId(mallId);
        return ModelConverterUtil.toVos(list, SytglTabConfigDto.class);
    }

    /**
     * 按 id + mallId 查单条
     */
    public SytglMpTab getByIdAndMallId(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(criteria), SytglMpTab.class);
    }

    /**
     * 按 id 集合 + mallId 批量查（含 IsDel 过滤，供存在性校验使用）
     */
    public List<SytglMpTab> listByIdsAndMallId(List<Long> ids, long mallId) {
        if (ids == null || ids.isEmpty()) {
            return Collections.emptyList();
        }
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.find(new Query(criteria), SytglMpTab.class);
    }

    /**
     * 全量更新 Tab（编辑）
     */
    public boolean updateTab(SytglMpTab tab) {
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(tab.getMallid()).and(DBConsts.ID).is(tab.getId());
        Update update = new Update();
        update.set("TabName", tab.getTabName());
        update.set("SortWeight", tab.getSortWeight());
        update.set("ItemList", tab.getItemList());
        update.set(DBConsts.UPDATOR_ID, tab.getUpdatorId());
        update.set(DBConsts.UPDATOR, tab.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.findAndModify(new Query(where), update, SytglMpTab.class);
        return result != null;
    }

    /**
     * 逻辑删除（IsDel=true, BizStatus=3）
     */
    public boolean logicalDelete(long id, long mallId, long updatorId, String updator) {
        Criteria where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set(DBConsts.IS_DEL, true);
        update.set(DBConsts.BIZSTATUS, 3);
        update.set(DBConsts.UPDATOR_ID, updatorId);
        update.set(DBConsts.UPDATOR, updator);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.findAndModify(new Query(where), update, SytglMpTab.class);
        return result != null;
    }

    /**
     * 批量逻辑删除
     */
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
        mongoTemplate.updateMulti(new Query(where), update, SytglMpTab.class);
    }
}
