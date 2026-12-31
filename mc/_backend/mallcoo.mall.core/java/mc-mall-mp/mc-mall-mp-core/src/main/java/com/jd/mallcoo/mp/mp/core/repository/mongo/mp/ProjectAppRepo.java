package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectApp;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 项目应用 Repository
 * 对应 .NET: ProjectAppRepo
 */
@Repository
public class ProjectAppRepo extends SPMallBaseRepository<ProjectApp, Long> {

    /**
     * 根据商场ID列表获取项目应用列表
     */
    public List<ProjectApp> getList(List<Long> mallIDList) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").in(mallIDList));
        query.addCriteria(Criteria.where("status").is(1)); // Normal status
        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.DESC, "_id"));
        return getMongoTemplate().find(query, ProjectApp.class);
    }

    /**
     * 根据状态查询项目应用列表
     */
    public List<ProjectApp> findByStatus(Integer status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("status").is(status));
        query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.DESC, "_id"));
        return getMongoTemplate().find(query, ProjectApp.class);
    }

    public List<ProjectApp> getList(Long mallId,String name,Integer pageIndex,Integer pageSize) {
        Query query = getFilter(mallId, name);

        // 排序
        Sort sort = Sort.by(Sort.Direction.ASC, "id");
        query.with(sort);
        // 分页
        if (pageSize > 0) {
            int skip = (pageIndex - 1) * pageSize;
            query.skip(skip).limit(pageSize);
        }

        return getList(query);
    }

    public long getCount(Long mallId, String name) {
        return count(getFilter(mallId,name));
    }



    private Query getFilter(Long mallId, String name) {
        List<Criteria> criteriaList = new ArrayList<>();

        // 1. 名称模糊查询
        if (name != null && !name.isEmpty()) {
            criteriaList.add(Criteria.where("name").regex(name));
        }

        // 2. MallIDs 数组包含指定 mallID
        if (mallId != null) {
            criteriaList.add(Criteria.where("MallIDs").in(mallId));
        }

        // 3. 状态 != 已删除
        criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));

        // 组合所有条件 AND
        Query query = new Query();
        query.addCriteria(new Criteria().andOperator(criteriaList));
        return query;
    }
}
