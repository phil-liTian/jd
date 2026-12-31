package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicDict;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 基础数据字典 Repository (MP 管理后台)
 * 原 C#: BasicDictRepo
 * 继承: MallBase_OPLog_Repository_Mongo<BasicDict, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * MallID, Code, Name, Icon, ParentID, RefID, SortNum, Status, Desc, CreateTime, CreatorID, Creator, UpdateTime, UpdatorID, Updator
 */
@Repository
public class BasicDictRepo extends SPMallBaseRepository<BasicDict, Long> {

    /**
     * 根据ID获取
     */
    public BasicDict get(Long id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        return get(query);
    }

    /**
     * 根据父ID获取最大的子项
     */
    public BasicDict getMaxByParentID(Long pid) {
        Query query = new Query();
        query.addCriteria(Criteria.where("ParentID").is(pid));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        return get(query);
    }

    /**
     * 验证是否存在
     */
    public boolean checkExists(Long id, String name) {
        Query query = new Query();
        if (id != null && id > 0) {
            query.addCriteria(Criteria.where("_id").ne(id));
        }
        query.addCriteria(Criteria.where("Name").is(name));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        return get(query) != null;
    }

    /**
     * 根据父ID获取列表
     */
    public List<BasicDict> getListByPId(Long pid) {
        Query query = new Query();
        query.addCriteria(Criteria.where("ParentID").is(pid));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        return getList(query);
    }

    /**
     * 根据多个父ID获取列表
     */
    public List<BasicDict> getListByPIds(List<Long> pids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("ParentID").in(pids));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        return getList(query);
    }
}
