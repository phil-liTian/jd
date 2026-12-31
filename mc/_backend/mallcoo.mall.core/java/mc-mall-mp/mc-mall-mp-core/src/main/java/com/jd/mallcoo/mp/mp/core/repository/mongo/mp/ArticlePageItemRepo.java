package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ArticlePageItem;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 文章页面项 Repository
 * 对应 .NET: ArticlePageItemRepo
 */
@Repository
public class ArticlePageItemRepo extends BaseETRepo<ArticlePageItem, Long> {

    public List<ArticlePageItem> getList(Long mallID, Integer platForm) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("PlatForm").is(platForm)
                .and("Status").is(Status.Normal.getCode());
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }
}
