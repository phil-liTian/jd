package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.CmsUserTemporary;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 临时表
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 17:13
 */
@Component
public class CmsUserTemporaryDao {

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 插入数据
     *
     * @param list
     */
    public void inserBatch(List<CmsUserTemporary> list) {
        try {
            mongoTemplate.insert(list,CmsUserTemporary.class);
        } catch (Exception e) {
            throw e;
        }
    }

    /**
     * @return
     */
    public long getListCount() {
        try {
            Criteria criteria = Criteria.where("id").gt(1);
            Query query = new Query(criteria);
            return mongoTemplate.count(query, CmsUserTemporary.class);
        } catch (Exception e) {
            throw e;
        }
    }
}
