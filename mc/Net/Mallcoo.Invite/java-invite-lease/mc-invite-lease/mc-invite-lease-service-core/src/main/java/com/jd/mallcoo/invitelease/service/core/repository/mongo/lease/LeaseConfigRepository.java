package com.jd.mallcoo.invitelease.service.core.repository.mongo.lease;

import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseConfig;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 物品租借配置仓储
 */
@Repository
public class LeaseConfigRepository extends BaseRepository<LeaseConfig, Long> {


    /**
     * 根据商城ID查找配置
     * 对应 C# 代码：GetAsync(e => e.MallID == request.MallID)
     *
     * @param mallID 商城ID
     * @return 配置信息
     */
    public LeaseConfig GetAsync(Long mallID) {
        Criteria criteria = Criteria.where("MallID").is(mallID);
        return queryOne(criteria);
    }

    /**
     * 更新配置
     * 对应 C# 代码：UpdateOneAsync
     *
     * @param criteria 查询条件
     * @param update 更新内容
     */
    public void UpdateOneAsync(Criteria criteria, Update update) {
        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseConfig.class);
    }

    /**
     * 查找并更新
     * 对应 C# 代码：FindOneAndUpdateAsync
     *
     * @param criteria 查询条件
     * @param update 更新内容
     * @return 更新后的配置
     */
    public LeaseConfig FindOneAndUpdateAsync(Criteria criteria, Update update) {
        return getMongoTemplate().findAndModify(new Query(criteria), update, LeaseConfig.class);
    }

    /**
     * 根据条件查询单个配置
     * 对应 C# 代码：GetAsync
     *
     * @param criteria 查询条件
     * @return 配置信息
     */
    public LeaseConfig GetAsync(Criteria criteria) {
        return queryOne(criteria);
    }

    /**
     * 根据条件查询配置列表
     * 对应 C# 代码：GetListAsync
     *
     * @param criteria 查询条件
     * @return 配置列表
     */
    public List<LeaseConfig> GetListAsync(Criteria criteria) {
        Query query = new Query(criteria);
        return getMongoTemplate().find(query, LeaseConfig.class);
    }
}
