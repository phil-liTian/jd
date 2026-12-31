package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.AppSetting;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectConfig;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 项目配置 Repository
 * 对应 .NET: ProjectConfigRepo
 */
@Repository
public class ProjectConfigRepo extends SPMallBaseRepository<ProjectConfig, Long> {

    public List<ProjectConfig> getList(Long mallID, String name, int pageIndex, int pageSize) {
        Criteria criteria = getFilter(mallID, name);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.asc("ID")));
        if (pageSize > 0) {
            query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        }
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, String name) {
        Criteria criteria = getFilter(mallID, name);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilter(Long mallID, String name) {
        List<Criteria> criteriaList = new ArrayList<>();
        if (name != null && !name.isEmpty()) {
            criteriaList.add(Criteria.where("Name").regex(name));
        }
        if (mallID != null) {
            criteriaList.add(Criteria.where("IDList").in(mallID));
        }
        criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    public boolean existsById(Long id) {
        return get(id)!=null;
    }

    /**
     * 项目版仓储 - AppSetting仓储（内部类）
     */
    private final AppSettingRepo appSettingRepo = new AppSettingRepo();

    /**
     * 根据商场ID获取项目配置ID
     *
     * @param mallID 商场ID
     * @return 项目配置ID
     */
    public Long getProjectConfigID(Long mallID) {
        if (isSPMall(mallID)) {
            Query query = new Query();
            query.addCriteria(Criteria.where("IDList").in(mallID));
            ProjectConfig entity = getMongoTemplate().findOne(query, getEntityClass());
            return (entity != null ? entity.getId() : 0L);
        } else {
            return appSettingRepo.getAppSettingID(mallID);
        }
    }

    /**
     * 根据集团ID获取集团名称
     *
     * @param groupID 集团ID
     * @return 集团名称
     */
    public String getPPGroupName(Long groupID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("ProjectType").is(groupID.intValue()));
        AppSetting entity = appSettingRepo.get(query);
        return entity != null ? entity.getName() : null;
    }

    /**
     * 判断是否标准版商场
     *
     * @param mallID 商场ID
     * @return 是否标准版
     */
    private boolean isSPMall(Long mallID) {
        return mallID >= 10000;
    }

    /**
     * 项目版仓储 - AppSetting仓储（内部类）
     * 对应 .NET: ProjectConfigRepo.AppSettingRepo
     */
    private class AppSettingRepo extends SPMallBaseRepository<AppSetting, String> {

        /**
         * 根据商场ID获取AppSettingID
         *
         * @param mallID 商场ID
         * @return AppSettingID（即ProjectType）
         */
        public Long getAppSettingID(Long mallID) {
            Query query = new Query();
            query.addCriteria(Criteria.where("Product_Ver").is(2));
            query.addCriteria(Criteria.where("IDList").in(mallID));
            AppSetting entity = getMongoTemplate().findOne(query, getEntityClass());
            return (entity != null ? entity.getProjectType().longValue() : 0L);
        }
    }

    /**
     * 根据商场ID列表查询项目配置
     */
    public ProjectConfig findByMallIdIn(List<Long> mallIds) {
        if (mallIds == null || mallIds.isEmpty()) {
            return null;
        }
        Query query = new Query(Criteria.where("IDList").in(mallIds));
        return get(query);
    }

    /**
     * 获取项目配置列表（分页）
     */
    public List<ProjectConfig> getList(Long mallID, Long groupID, int pageIndex, int pageSize) {
        Query query = new Query();
        if (mallID != null) {
            query.addCriteria(Criteria.where("IDList").in(mallID));
        }
        if (groupID != null) {
            query.addCriteria(Criteria.where("GroupID").is(groupID));
        }
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public List<ProjectConfig> getList() {
        return getList(new Query());
    }
}
