package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.Region;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 标准版地区 Repository
 * 对应 .NET: SPRegionRepo
 */
@Repository
public class SPRegionRepo extends SPMallBaseRepository<Region, Long> {

    /**
     * 字段常量定义
     */
    private static final String ID = "_id";
    private static final String REGION_ID = "_id";
    private static final String NAME = "Name";
    private static final String PARENT_ID = "ParentID";
    private static final String DEPTH = "Depth";
    private static final String STATUS = "Status";
    private static final String HAS_DEVELOPED = "HasDeveloped";
    private static final String CITY_LEVEL = "CityLevel";
    private static final String ZIP_CODE = "ZipCode";
    private static final String VERSION = "Version";
    private static final String UPDATE_TIME = "UpdateTime";

    /**
     * 获取所有数据
     */
    public List<Region> listAll() {
        Criteria criteria = Criteria.where(STATUS).is(1);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取城市列表
     */
    public List<Region> findListByDepth(Integer depth, Integer status) {
        Criteria criteria = Criteria.where(DEPTH).is(depth).and(STATUS).is(status);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc(NAME)));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据父类ID查询
     */
    public List<Region> findListByParentId(Long parentId, Integer status) {
        Criteria criteria = Criteria.where(PARENT_ID).is(parentId).and(STATUS).is(status);
        Query query = Query.query(criteria);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据ID查询
     */
    public Region getById(Long id) {
        Criteria criteria = Criteria.where(REGION_ID).is(id);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 兼容老数据 通过名称查询
     */
    public Region getByName(String name) {
        Criteria criteria = Criteria.where(NAME).is(name);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 查询列表数据
     */
    public List<Region> findListByCondition(Long province, Long city, String keyword, Integer status, Integer depth, int pageIndex, int pageSize) {
        Criteria criteria = getListCriteria(province, city, keyword, status, depth);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc(DEPTH), Sort.Order.asc(REGION_ID)));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long countByCondition(Long province, Long city, String keyword, Integer status, Integer depth) {
        Criteria criteria = getListCriteria(province, city, keyword, status, depth);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getListCriteria(Long province, Long city, String keyword, Integer status, Integer depth) {
        Criteria criteria = Criteria.where(STATUS).is(status);
        if (province != null && province > 0) {
            if (city != null && city > 0) {
                criteria = criteria.and("$or").is(List.of(
                        Criteria.where(REGION_ID).is(city),
                        Criteria.where(PARENT_ID).is(city)
                ));
            } else {
                List<Region> regionList = findListByParentId(province, status);
                if (regionList != null && !regionList.isEmpty()) {
                    List<Long> idList = new ArrayList<>();
                    for (Region region : regionList) {
                        idList.add(region.getId());
                    }
                    criteria = criteria.and("$or").is(List.of(
                            Criteria.where(PARENT_ID).in(idList),
                            Criteria.where(REGION_ID).in(idList)
                    ));
                } else {
                    criteria = criteria.and(REGION_ID).lt(0);
                }
            }
        }
        if (depth != null && depth > 0) {
            criteria = criteria.and(DEPTH).is(depth);
        }
        if (keyword != null && !keyword.isEmpty()) {
            try {
                Long tryId = Long.parseLong(keyword);
                criteria = criteria.and("$or").is(List.of(
                        Criteria.where(NAME).regex(keyword),
                        Criteria.where(REGION_ID).is(tryId)
                ));
            } catch (NumberFormatException e) {
                criteria = criteria.and(NAME).regex(keyword);
            }
        }
        return criteria;
    }

    /**
     * 修改是否已开发状态
     */
    public Region updateDevelopStatus(Long id, Boolean hasDeveloped) {
        Criteria criteria = Criteria.where(REGION_ID).is(id);
        Query query = Query.query(criteria);
        Update update = new Update()
                .set(HAS_DEVELOPED, hasDeveloped)
                .set(UPDATE_TIME, LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 修改城市等级
     */
    public Region updateCityLevel(Long id, Integer cityLevel) {
        Criteria criteria = Criteria.where(REGION_ID).is(id);
        Query query = Query.query(criteria);
        Update update = new Update()
                .set(CITY_LEVEL, cityLevel)
                .set(UPDATE_TIME, LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 更改状态
     */
    public Region updateStatus(Long id, Integer status) {
        Criteria criteria = Criteria.where(REGION_ID).is(id);
        Query query = Query.query(criteria);
        Update update = new Update()
                .set(STATUS, status)
                .set(UPDATE_TIME, LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 修改数据
     */
    public Region updateRegion(Region entity) {
        Criteria criteria = Criteria.where(REGION_ID).is(entity.getId());
        Query query = Query.query(criteria);
        Update update = new Update()
                .set(NAME, entity.getName())
                .set(PARENT_ID, entity.getParentID())
                .set(DEPTH, entity.getDepth())
                .set(ZIP_CODE, entity.getZipCode())
                .set(UPDATE_TIME, LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    /**
     * 批量插入数据
     */
    public void insertBatch(List<Region> entityList) {
        LocalDateTime now = LocalDateTime.now();
        for (Region region : entityList) {
            region.setCreateTime(now);
            region.setUpdateTime(now);
        }
        super.insertBatch(entityList);
    }

    /**
     * 修改所有数据的状态和版本（初始化时使用）
     */
    public void updateAllStatusAndVersion() {
        Criteria criteria = new Criteria();
        Query query = Query.query(criteria);
        Update update = new Update()
                .set(STATUS, 1)
                .set(VERSION, 1)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 根据ID列表批量修改状态为删除
     */
    public void updateStatusByIdList(List<Long> idList, int version) {
        Criteria criteria = Criteria.where(REGION_ID).in(idList);
        Query query = Query.query(criteria);
        Update update = new Update()
                .set(STATUS, 0)
                .set(VERSION, version)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }
}
