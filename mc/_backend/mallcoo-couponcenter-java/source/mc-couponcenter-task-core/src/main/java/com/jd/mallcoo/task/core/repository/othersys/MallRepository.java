package com.jd.mallcoo.task.core.repository.othersys;

import com.jd.mallcoo.pojo.othersys.Mall;
import com.jd.mallcoo.task.core.repository.base.SPMallBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 商场仓储
 */
@Repository
public class MallRepository extends SPMallBaseRepository<Mall, Long> {

    /**
     * 根据ID批量获取对应的商场基本信息集合
     *
     * @param ids 商场ID集合
     * @return 商场基本信息集合
     */
    public List<Mall> getListByIDs(List<Long> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));
        
        return super.getList(query);
    }

    /**
     * 根据ID获取对应的商场基本信息
     *
     * @param id 商场ID
     * @return 商场基本信息
     */
    public Mall getByID(long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));
        
        return super.get(query);
    }
}