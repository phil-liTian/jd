package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.Region;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class RegionRepo extends SPMallBaseRepository<Region, Long> {

    public List<Region> getRegionList() {
        Query query = new Query();
        query.addCriteria(Criteria.where("Depth").is(2));
        query.with(Sort.by(Sort.Direction.ASC, "Name"));
        return getMongoTemplate().find(query, getEntityClass());
    }

    public List<Region> getProvincialCity(int depTh) {
        Query query = new Query();
        query.addCriteria(Criteria.where("Depth").is(depTh));
        query.with(Sort.by(Sort.Direction.ASC, "Name"));
        return getMongoTemplate().find(query, getEntityClass());
    }

    public Region getByName(String name) {
        Query query = new Query(Criteria.where("Name").is(name));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public List<Region> getRegionListBySubsetID(Long subsetID) {
        Query query = new Query(Criteria.where("SubsetID").is(subsetID));
        return getMongoTemplate().find(query, getEntityClass());
    }

    public List<Region> findByDepthAndStatus(Integer depth, Integer status, int sortType) {
        Query query = new Query();
        if (depth != null) {
            query.addCriteria(Criteria.where("Depth").is(depth));
        }
        if (status != null) {
            query.addCriteria(Criteria.where("Status").is(status));
        }
        Sort.Direction direction = sortType == 1 ? Sort.Direction.ASC : Sort.Direction.DESC;
        query.with(Sort.by(direction, "Name"));
        return getMongoTemplate().find(query, getEntityClass());
    }

    public Region getByID(Long id) {
        return findById(id);
    }

    public List<Region> getList(String name, Integer depth, Integer status, int pageIndex, int pageSize) {
        Query query = new Query();
        if (name != null && !name.isEmpty()) {
            query.addCriteria(Criteria.where("Name").regex(name, "i"));
        }
        if (depth != null) {
            query.addCriteria(Criteria.where("Depth").is(depth));
        }
        if (status != null) {
            query.addCriteria(Criteria.where("Status").is(status));
        }
        query.with(Sort.by(Sort.Direction.ASC, "Name"));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(String name, Integer depth, Integer status) {
        Query query = new Query();
        if (name != null && !name.isEmpty()) {
            query.addCriteria(Criteria.where("Name").regex(name, "i"));
        }
        if (depth != null) {
            query.addCriteria(Criteria.where("Depth").is(depth));
        }
        if (status != null) {
            query.addCriteria(Criteria.where("Status").is(status));
        }
        return getMongoTemplate().count(query, getEntityClass());
    }

    public void modifyRegionStatus(Integer regionId, Integer status) {
        Query query = new Query(Criteria.where("_id").is(regionId));
        Update update = new Update()
                .set("Status", status)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void modifyRegionDevelop(Integer id, Boolean hasDeveloped) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("HasDeveloped", hasDeveloped)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void modifyRegionCityLevel(Integer id, Integer cityLevel) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("CityLevel", cityLevel)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public void insert(Region region) {
        super.insert(region);
    }

    public void modifyRegion(Region entity) {
        Query query = new Query(Criteria.where("_id").is(entity.getId()));
        Update update = new Update()
                .set("Name", entity.getName())
                .set("ParentID", entity.getParentID())
                .set("Depth", entity.getDepth())
                .set("SubsetID", entity.getSubsetID())
                .set("Status", entity.getStatus())
                .set("HasDeveloped", entity.getHasDeveloped())
                .set("CityLevel", entity.getCityLevel())
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public List<Region> getAll() {
        return getMongoTemplate().findAll(getEntityClass());
    }

    public void save(Region region) {
        getMongoTemplate().save(region);
    }

    public List<Region> getListByParentId(Integer parentId) {
        Query query = new Query(Criteria.where("ParentID").is(parentId));
        query.with(Sort.by(Sort.Direction.ASC, "Name"));
        return getMongoTemplate().find(query, getEntityClass());
    }
}
