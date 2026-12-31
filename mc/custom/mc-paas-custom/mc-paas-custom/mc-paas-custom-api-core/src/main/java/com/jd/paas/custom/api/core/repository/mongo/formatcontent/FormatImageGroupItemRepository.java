package com.jd.paas.custom.api.core.repository.mongo.formatcontent;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.formatcontent.FormatImageGroupItem;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 组图项数据访问层
 */
@Repository
public class FormatImageGroupItemRepository extends GrandJoyBaseRepository<FormatImageGroupItem, Long> {

    /**
     * 根据组图模块ID列表查询所有组图项
     */
    public List<FormatImageGroupItem> findByImageGroupIds(List<Long> imageGroupIds) {
        Criteria criteria = Criteria.where("ImageGroupId").in(imageGroupIds)
                .and("IsDel").is(false)
                .and("Status").is(1);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        return this.query(query);
    }

    /**
     * 根据单个组图模块ID查询组图项
     */
    public List<FormatImageGroupItem> findByImageGroupId(Long imageGroupId) {
        Criteria criteria = Criteria.where("ImageGroupId").is(imageGroupId)
                .and("IsDel").is(false)
                .and("Status").is(1);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        return this.query(query);
    }
}
