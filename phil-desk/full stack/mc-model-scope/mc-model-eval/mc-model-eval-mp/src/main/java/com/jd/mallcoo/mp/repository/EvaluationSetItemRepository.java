package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.mp.repository.base.BaseRepository;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemListRequest;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 评测集样本 MongoDB 数据访问。
 */
@Repository
public class EvaluationSetItemRepository extends BaseRepository<EvaluationSetItem, Long> {

    /** 清理导入失败时已经写入的批次。 */
    public void deleteBySetId(Long setId) {
        var query = Query.query(Criteria.where("set_id").is(setId));
        mongoTemplate.remove(query, EvaluationSetItem.class);
    }

    /** 按 ID 游标顺序读取不可变评测集样本。 */
    public List<EvaluationSetItem> getBatch(Long setId, Long lastId, int limit) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("set_id").is(setId));
        if (lastId != null && lastId > 0L) {
            query.addCriteria(Criteria.where("_id").gt(lastId));
        }
        query.with(Sort.by(Sort.Direction.ASC, "_id")).limit(limit);
        return super.getList(query, ReadPreference.primaryPreferred());
    }

    public List<EvaluationSetItem> getByIds(List<Long> itemIds) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(itemIds));
        return super.getList(query, ReadPreference.primaryPreferred());
    }

    /**
     * 查询指定评测集下的一条未删除样本。
     */
    public EvaluationSetItem getActiveById(Long setId, Long itemId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(itemId));
        query.addCriteria(Criteria.where("set_id").is(setId));
        return super.get(query, ReadPreference.primaryPreferred());
    }

    /**
     * 按评测集分页查询样本。
     */
    public Pager<EvaluationSetItem> getList(Long setId, EvaluationSetItemListRequest request) {
        var result = new Pager<>(request.getPageIndex(), request.getPageSize(), 0L,
                new ArrayList<EvaluationSetItem>());
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("set_id").is(setId));
        var totalCount = super.count(query);
        if (totalCount == 0L) {
            return result;
        }
        query.with(Sort.by(Sort.Order.asc("_id")))
                .skip((long) (request.getPageIndex() - 1) * request.getPageSize())
                .limit(request.getPageSize());
        result.setData(super.getList(query));
        result.setTotalCount(totalCount);
        return result;
    }
}
