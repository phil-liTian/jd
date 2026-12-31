package com.jd.paas.custom.api.core.repository.mongo.formatcontent;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.formatcontent.FormatContent;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 业态内容数据访问层
 */
@Repository
public class FormatContentRepository extends GrandJoyBaseRepository<FormatContent, Long> {

    /**
     * 查询所有有效的业态内容
     */
    public List<FormatContent> findAllValid() {
        Criteria criteria = Criteria.where("IsDel").is(false).and("Status").is(1);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "Id"));
        return this.query(query);
    }

    /**
     * 根据ID查询业态内容
     */
    public FormatContent findById(Long id) {
        Criteria criteria = Criteria.where("Id").is(id).and("IsDel").is(false);
        Query query = new Query(criteria);
        return this.get(query);
    }
}
