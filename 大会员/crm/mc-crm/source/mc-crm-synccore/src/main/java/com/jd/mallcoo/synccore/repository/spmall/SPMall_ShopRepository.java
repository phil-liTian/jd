package com.jd.mallcoo.synccore.repository.spmall;

import com.jd.mallcoo.synccore.model.mp.spmall.ShopRequest;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 *商户 仓储
 * @author wangchongfei
 * @date 2021/7/27
 */
@Repository
public class SPMall_ShopRepository {

    @Autowired
    @Qualifier("spmallMongoTemplate")
    private MongoTemplate spmallMongoTemplate;

    /**
     *获取数据
     */
    public ShopRequest getById(Long id){
        Query query = new Query();
        query.addCriteria(Criteria.where("id").is(id));

        return spmallMongoTemplate.findOne(query, ShopRequest.class);
    }

    /**
     * 分页获取数据
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public List<ShopRequest> getPageList(int pageIndex, int pageSize) {
        List<ShopRequest> data=new ArrayList<>();
        Query query = getQuery();

        query.skip((pageIndex - 1) *pageSize);
        query.limit(pageSize);
        query.fields().include("id");

        data = spmallMongoTemplate.find(query, ShopRequest.class);

        return data;
    }


    public List<ShopRequest> getPageListByLastId(long lastId, int pageSize) {
        List<ShopRequest> data=new ArrayList<>();
        Query query = getQuery2(lastId);

        query.limit(pageSize);
        query.fields().include("id");

        data = spmallMongoTemplate.find(query, ShopRequest.class);

        return data;
    }


    /**
     * 获取总数量
     * @return
     */
    public long getTotalCount(){
        Query query = getQuery();
        long count = spmallMongoTemplate.count(query, ShopRequest.class);
        return count;
    }

    /**
     * 获取查询条件
     * @return
     */
    private Query getQuery() {
        Query query = new Query();
        query.addCriteria(Criteria.where("Status").ne(-1));

        return query;
    }

    /**
     * 获取查询条件
     * @return
     */
    private Query getQuery2(long lastId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").gt(lastId));
        query.addCriteria(Criteria.where("Status").ne(-1));

        return query;
    }

}
