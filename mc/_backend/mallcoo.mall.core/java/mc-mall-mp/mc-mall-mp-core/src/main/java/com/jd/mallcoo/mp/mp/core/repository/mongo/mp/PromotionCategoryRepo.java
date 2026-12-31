package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionCategory;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionUsedForType;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 活动分类 Repository
 * 对应 .NET: PromotionCategoryRepo
 */
@Repository
public class PromotionCategoryRepo extends SPMallBaseRepository<PromotionCategory, Long> {

    /**
     * 获取列表
     */
    public List<PromotionCategory> getList(Long mallID, PromotionUsedForType usedForType, boolean hasRoot) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("UsedForType").is(usedForType.getValue()));
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        if (!hasRoot) {
            criteriaList.add(Criteria.where("ParentID").ne(-1));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc("ParentID"), Sort.Order.asc("ID")));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 是否为父分类
     */
    public boolean isParent(Long mallID, Long id) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("ParentID").is(id));
        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().exists(query, getEntityClass());
    }

    /**
     * 获取子分类数量
     */
    public long getChildrenCount(Long mallID, PromotionUsedForType usedForType, Long parentID) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("UsedForType").is(usedForType.getValue()));
        criteriaList.add(Criteria.where("ParentID").is(parentID));
        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 名称在商场内判重
     */
    public boolean isExistsName(PromotionCategory model) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("UsedForType").is(model.getUsedForType()));
        criteriaList.add(Criteria.where("MallID").is(model.getMallID()));
        criteriaList.add(Criteria.where("Name").is(model.getName()));
        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));
        if (model.getId() != null && model.getId() > 0) {
            criteriaList.add(Criteria.where("ID").ne(model.getId()));
        }
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().exists(query, getEntityClass());
    }

    /**
     * 同级排序大于等于指定值的往后递增
     */
    public void forwardRank(Long mallID, PromotionUsedForType usedForType, Long parentID, Integer rank) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("UsedForType").is(usedForType.getValue())
                .and("ParentID").is(parentID)
                .and("Rank").gte(rank);
        Query query = Query.query(criteria);
        Update update = new Update();
        update.inc("Rank", 1);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 获取同级最大排序值
     */
    public int getNewMaxRank(Long mallID, PromotionUsedForType usedForType, Long parentID) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("UsedForType").is(usedForType.getValue())
                .and("ParentID").is(parentID);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("Rank")));
        PromotionCategory model = getMongoTemplate().findOne(query, getEntityClass());
        if (model == null) {
            return 0;
        } else {
            return model.getRank() + 1;
        }
    }

    /**
     * 获取活动父级分类
     */
    public PromotionCategory getParentCategory(Long mallid) {
        Criteria criteria = Criteria.where("MallID").is(mallid)
                .and("UsedForType").is(PromotionUsedForType.Activity.getCode())
                .and("Status").is(Status.Normal.getCode())
                .and("ParentID").is(-1);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 获取优惠父级分类
     */
    public PromotionCategory getPromotionParentCategory(Long mallid) {
        Criteria criteria = Criteria.where("MallID").is(mallid)
                .and("UsedForType").is(PromotionUsedForType.Promotion.getValue())
                .and("Status").is(Status.Normal.getCode())
                .and("ParentID").is(-1);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }
}
