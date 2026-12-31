package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinArticleTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 微信素材模板 Repository
 * 对应 .NET: WeixinArticleTemplateRepo
 */
@Repository
public class WeixinArticleTemplateRepo extends SPMallBaseRepository<WeixinArticleTemplate, Long> {

    /**
     * 列表页面分页查询
     */
    public List<WeixinArticleTemplate> getList(Long mallID, int pageIndex, int pageSize) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        Criteria criteria = new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    public WeixinArticleTemplate get(Long id) {
        return findById(id);
    }

    /**
     * 根据商场ID统计数量
     */
    public long countByMallID(Long mallID) {
        return getCount(mallID);
    }

    /**
     * 根据商场ID分页查询
     */
    public List<WeixinArticleTemplate> findByMallID(Long mallID, int pageIndex, int pageSize) {
        return getList(mallID, pageIndex, pageSize);
    }
}
