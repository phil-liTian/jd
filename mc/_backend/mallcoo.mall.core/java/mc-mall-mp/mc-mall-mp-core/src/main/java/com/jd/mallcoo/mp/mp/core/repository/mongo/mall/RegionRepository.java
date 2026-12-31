package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;

import com.jd.mallcoo.mp.pojo.entity.Region;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.Date;
import java.util.List;

/**
 * 省市区 Repository
 * 原 C#: SPRegionRepo
 * 标准版
 */
@Repository
public class RegionRepository extends SPMallBaseRepository<Region, Long> {

    /**
     * 获取区域列表
     *
     * @return 区域列表
     */
    public List<Region> getRegionList() {
        return getList(new Query());
    }

    /**
     * 修改所有状态及版本
     */
    public void modifyAllStatusVersion() {
        Query query = new Query(Criteria.where("_id").gt(0L));
        Update update = new Update()
                .set("status", 1)
                .set("verson", 1);
        updateMany(query, update);
    }

    /**
     * 根据ID列表删除数据【状态更新】
     *
     * @param idList ID列表
     * @param verson 版本号
     */
    public void modifyStatusByIdList(List<Long> idList, int verson) {
        Query query = new Query(Criteria.where("_id").in(idList));
        Update update = new Update()
                .set("status", -1)
                .set("verson", verson)
                .set("updatorID", 1L)
                .set("updator", "定时任务")
                .set("updateTime", new Date());
        updateMany(query, update);
    }

    /**
     * 修改名称
     *
     * @param id     ID
     * @param name   名称
     * @param verson 版本号
     */
    public void modifyName(Long id, String name, int verson) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("name", name)
                .set("verson", verson)
                .set("updatorID", 1L)
                .set("updator", "定时任务")
                .set("updateTime", new Date());
        findOneAndUpdate(query, update);
    }

    /**
     * 更新版本号及名称
     *
     * @param id     ID
     * @param name   名称
     * @param status 状态
     * @param verson 版本号
     */
    public void modifyRegionVersionById(Long id, String name, int status, int verson) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("name", name)
                .set("status", status)
                .set("verson", verson)
                .set("updatorID", 1L)
                .set("updator", "定时任务")
                .set("updateTime", new Date());
        updateOne(query, update);
    }

    /**
     * 更新状态
     *
     * @param id     ID
     * @param status 状态
     */
    public void updateStatus(Long id, int status) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("status", status)
                .set("updatorID", 1L)
                .set("updator", "定时任务")
                .set("updateTime", new Date());
        findOneAndUpdate(query, update);
    }

    /**
     * 根据父ID获取区域列表
     *
     * @param parentId 父ID
     * @return 区域列表
     */
    public List<Region> getListByParentId(Integer parentId) {
        Query query = new Query(Criteria.where("ParentID").is(parentId).and("Status").is(1));
        return getList(query);
    }
}
