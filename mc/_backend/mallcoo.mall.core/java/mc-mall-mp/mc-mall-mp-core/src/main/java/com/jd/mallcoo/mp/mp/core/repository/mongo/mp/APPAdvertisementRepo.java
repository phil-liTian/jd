package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.app.APPAdvertisement;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * APP广告 Repository
 * 对应 .NET: APPAdvertisementRepo
 */
@Repository
public class APPAdvertisementRepo extends SPMallBaseRepository<APPAdvertisement, Long> {

    /**
     * 获取广告列表
     */
    public List<APPAdvertisement> getList(Long mallID, List<Long> projectAppIDList,
                                          String advertisementName, LocalDateTime startTime,
                                          LocalDateTime endTime, Integer status,
                                          Integer pageIndex, Integer pageSize) {
        Query query = buildQuery(mallID, projectAppIDList, advertisementName, startTime, endTime, status);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, APPAdvertisement.class);
    }

    /**
     * 获取广告数量
     */
    public long getCount(Long mallID, List<Long> projectAppIDList,
                         String advertisementName, LocalDateTime startTime,
                         LocalDateTime endTime, Integer status) {
        Query query = buildQuery(mallID, projectAppIDList, advertisementName, startTime, endTime, status);
        return getMongoTemplate().count(query, APPAdvertisement.class);
    }

    /**
     * 根据商场ID、广告名称、状态和排除ID查询
     */
    public APPAdvertisement findByMallIDAndAdvertisementNameAndStatusAndIdNot(Long mallID,
                                                                              String advertisementName,
                                                                              Integer status,
                                                                              Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallID));
        query.addCriteria(Criteria.where("advertisementName").is(advertisementName));
        query.addCriteria(Criteria.where("status").is(status));
        query.addCriteria(Criteria.where("_id").ne(id));
        return getMongoTemplate().findOne(query, APPAdvertisement.class);
    }

    /**
     * 查找第一个ID大于指定值的记录
     */
    public APPAdvertisement findFirstByMallIDAndStatusAndIdGreaterThan(Long mallID,
                                                                      Integer status,
                                                                      Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallID));
        query.addCriteria(Criteria.where("status").is(status));
        query.addCriteria(Criteria.where("_id").gt(id));
        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.ASC, "_id"));
        return getMongoTemplate().findOne(query, APPAdvertisement.class);
    }

    /**
     * 查找第一个ID小于指定值的记录
     */
    public APPAdvertisement findFirstByMallIDAndStatusAndIdLessThan(Long mallID,
                                                                    Integer status,
                                                                    Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallID));
        query.addCriteria(Criteria.where("status").is(status));
        query.addCriteria(Criteria.where("_id").lt(id));
        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.DESC, "_id"));
        return getMongoTemplate().findOne(query, APPAdvertisement.class);
    }

    /**
     * 查找第一个ID不等于指定值的记录
     */
    public APPAdvertisement findFirstByMallIDAndStatusAndIdNot(Long mallID,
                                                               Integer status,
                                                               Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallID));
        query.addCriteria(Criteria.where("status").is(status));
        query.addCriteria(Criteria.where("_id").ne(id));
        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.DESC, "_id"));
        return getMongoTemplate().findOne(query, APPAdvertisement.class);
    }

    // ==================== 集团广告相关方法 ====================

    /**
     * 根据项目应用ID大于、广告名称、状态和排除ID查询
     */
    public APPAdvertisement findByProjectAppIDGreaterThanAndAdvertisementNameAndStatusAndIdNot(Long projectAppID,
                                                                                               String advertisementName,
                                                                                               Integer status,
                                                                                               Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("projectAppID").gt(projectAppID));
        query.addCriteria(Criteria.where("advertisementName").is(advertisementName));
        query.addCriteria(Criteria.where("status").is(status));
        query.addCriteria(Criteria.where("_id").ne(id));
        return getMongoTemplate().findOne(query, APPAdvertisement.class);
    }

    /**
     * 查找第一个项目应用ID大于、ID大于指定值的记录
     */
    public APPAdvertisement findFirstByProjectAppIDGreaterThanAndStatusAndIdGreaterThan(Long projectAppID,
                                                                                        Integer status,
                                                                                        Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("projectAppID").gt(projectAppID));
        query.addCriteria(Criteria.where("status").is(status));
        query.addCriteria(Criteria.where("_id").gt(id));
        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.ASC, "_id"));
        return getMongoTemplate().findOne(query, APPAdvertisement.class);
    }

    /**
     * 查找第一个项目应用ID大于、ID小于指定值的记录
     */
    public APPAdvertisement findFirstByProjectAppIDGreaterThanAndStatusAndIdLessThan(Long projectAppID,
                                                                                      Integer status,
                                                                                      Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("projectAppID").gt(projectAppID));
        query.addCriteria(Criteria.where("status").is(status));
        query.addCriteria(Criteria.where("_id").lt(id));
        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.DESC, "_id"));
        return getMongoTemplate().findOne(query, APPAdvertisement.class);
    }

    /**
     * 查找第一个项目应用ID大于、ID不等于指定值的记录
     */
    public APPAdvertisement findFirstByProjectAppIDGreaterThanAndStatusAndIdNot(Long projectAppID,
                                                                                Integer status,
                                                                                Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("projectAppID").gt(projectAppID));
        query.addCriteria(Criteria.where("status").is(status));
        query.addCriteria(Criteria.where("_id").ne(id));
        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.DESC, "_id"));
        return getMongoTemplate().findOne(query, APPAdvertisement.class);
    }

    // ==================== 私有辅助方法 ====================

    private Query buildQuery(Long mallID, List<Long> projectAppIDList,
                             String advertisementName, LocalDateTime startTime,
                             LocalDateTime endTime, Integer status) {
        Query query = new Query();

        if (mallID != null) {
            query.addCriteria(Criteria.where("mallID").is(mallID));
        }

        if (projectAppIDList != null && !projectAppIDList.isEmpty()) {
            query.addCriteria(Criteria.where("projectAppID").in(projectAppIDList));
        }

        if (advertisementName != null && !advertisementName.isEmpty()) {
            query.addCriteria(Criteria.where("advertisementName").regex(advertisementName, "i"));
        }

        if (startTime != null && endTime != null) {
            query.addCriteria(Criteria.where("startTime").gte(startTime).lte(endTime));
        } else if (startTime != null) {
            query.addCriteria(Criteria.where("startTime").gte(startTime));
        } else if (endTime != null) {
            query.addCriteria(Criteria.where("endTime").lte(endTime));
        }

        if (status != null) {
            query.addCriteria(Criteria.where("status").is(status));
        }

        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.DESC, "_id"));

        return query;
    }
}
