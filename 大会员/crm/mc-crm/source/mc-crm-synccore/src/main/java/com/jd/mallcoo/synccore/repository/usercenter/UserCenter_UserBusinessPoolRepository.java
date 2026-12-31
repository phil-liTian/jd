package com.jd.mallcoo.synccore.repository.usercenter;

import com.jd.mallcoo.synccore.model.mp.spmall.MallCategoryRequest;
import com.jd.mallcoo.synccore.model.mp.usercenter.UserBusinessPoolRequest;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 *商场 仓储
 * @author wangchongfei
 * @date 2021/7/27
 */
@Repository
public class UserCenter_UserBusinessPoolRepository {

    @Autowired
    @Qualifier("userCenterMongoTemplate")
    private MongoTemplate userCenterMongoTemplate;

    /**
     *获取数据
     */
    public UserBusinessPoolRequest getById(Long id){
        Query query = new Query();
        query.addCriteria(Criteria.where("id").is(id));

        return userCenterMongoTemplate.findOne(query, UserBusinessPoolRequest.class);
    }

    /**
     * 根据商场ID查询用户业务池
     * @param mallId
     * @return
     */
    public List<UserBusinessPoolRequest> getByMallId(long mallId){
        Query query = new Query();
        query.addCriteria(Criteria.where("IDList").in(mallId));
        query.addCriteria(Criteria.where("Status").is(1));

        return userCenterMongoTemplate.find(query, UserBusinessPoolRequest.class);
    }

    /**
     * 分页获取数据
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public List<UserBusinessPoolRequest> getPageList(int pageIndex, int pageSize) {
        List<UserBusinessPoolRequest> data=new ArrayList<>();
        Query query = getQuery();

        query.skip((pageIndex - 1) *pageSize);
        query.limit(pageSize);
        query.fields().include("id");

        data = userCenterMongoTemplate.find(query, UserBusinessPoolRequest.class);

        return data;
    }

    /**
     * 获取总数量
     * @return
     */
    public long getTotalCount(){
        Query query = getQuery();
        long count = userCenterMongoTemplate.count(query, UserBusinessPoolRequest.class);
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

}
