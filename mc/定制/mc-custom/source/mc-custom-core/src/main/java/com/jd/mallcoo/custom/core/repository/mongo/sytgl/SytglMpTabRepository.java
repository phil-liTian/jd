package com.jd.mallcoo.custom.core.repository.mongo.sytgl;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.sytgl.SytglMpTab;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 三亚太古里 Tab 配置 Repository（C 端只读）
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
}
