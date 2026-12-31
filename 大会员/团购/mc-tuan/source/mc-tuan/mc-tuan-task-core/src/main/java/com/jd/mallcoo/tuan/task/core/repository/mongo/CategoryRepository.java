package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class CategoryRepository extends TuanBaseRepository<Category, Long> {

    public List<Category> getByIds(List<Long> cids) {
        Criteria criteria = Criteria.where(ID).in(cids);
        Query query = new Query(criteria);
        query.fields().include("Name").include(ID);
        return getList(query);
    }
}
