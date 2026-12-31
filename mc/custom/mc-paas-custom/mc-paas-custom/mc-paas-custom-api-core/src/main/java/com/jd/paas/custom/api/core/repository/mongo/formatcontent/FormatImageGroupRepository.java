package com.jd.paas.custom.api.core.repository.mongo.formatcontent;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.formatcontent.FormatImageGroup;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 组图模块数据访问层
 */
@Repository
public class FormatImageGroupRepository extends GrandJoyBaseRepository<FormatImageGroup, Long> {

    /**
     * 根据业态内容ID查询组图模块
     */
    public List<FormatImageGroup> findByFormatContentId(Long formatContentId) {
        Criteria criteria = Criteria.where("FormatContentId").is(formatContentId)
                .and("IsDel").is(false)
                .and("Status").is(1);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        return this.query(query);
    }
}
