package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 基础数据 Repository (MP 管理后台)
 * 原 C#: BasicDataRepo
 * 继承: MallBase_OPLog_Repository_Mongo<BasicData, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * Code, Name, Icon, ParentID, SortNum, Status, Desc, CreateTime, CreatorID, Creator, UpdateTime, UpdatorID, Updator
 */
@Repository
public class BasicDataRepo extends SPMallBaseRepository<BasicData, Long> {

    /**
     * 获取字典列表
     */
    public java.util.Map.Entry<List<BasicData>, Long> getList(Long parentId, int pageIndex, int pageSize, boolean isNormal) {
        Query query = new Query();
        
        if (parentId != null && parentId > 0) {
            query.addCriteria(Criteria.where("ParentID").is(parentId));
        } else {
            query.addCriteria(Criteria.where("ParentID").is(0L));
        }
        
        if (isNormal) {
            query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        }
        
        long count = count(query);
        
        query.with(Sort.by(Sort.Direction.ASC, "SortNum"));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);
        
        List<BasicData> dataList = getList(query);
        return new java.util.AbstractMap.SimpleEntry<>(dataList, count);
    }

    /**
     * 新增
     */
    public boolean insertBasicData(BasicData entity) {
        super.insert(entity);
        return entity.getId() != null && entity.getId() > 0;
    }

    /**
     * 修改
     */
    public boolean modifyBasicData(BasicData entity) {
        Query query = new Query(Criteria.where("_id").is(entity.getId()));
        Update update = new Update()
                .set("Name", entity.getName())
                .set("UpdateTime", entity.getUpdateTime())
                .set("UpdatorID", entity.getUpdatorID())
                .set("Updator", entity.getUpdator())
                .set("Desc", entity.getDesc());
        
        BasicData updated = getMongoTemplate().findAndModify(query, update, BasicData.class);
        return updated != null;
    }

    /**
     * 删除（更新状态为Deleted）
     */
    public boolean updateStatus(Long id, Long updateId, String updateName) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("Status", Status.Deleted.getCode())
                .set("UpdatorID", updateId)
                .set("Updator", updateName)
                .set("UpdateTime", LocalDateTime.now());
        
        BasicData updated = getMongoTemplate().findAndModify(query, update, BasicData.class);
        return updated != null;
    }

    /**
     * 更新排序
     */
    public boolean updateSort(List<BasicData> modelList) {
        boolean bRet = true;
        if (modelList != null && !modelList.isEmpty()) {
            for (BasicData dict : modelList) {
                Query query = new Query(Criteria.where("_id").is(dict.getId()));
                Update update = new Update().set("SortNum", dict.getSortNum());
                getMongoTemplate().findAndModify(query, update, BasicData.class);
            }
        }
        return bRet;
    }

    /**
     * 字典列表分类
     */
    public List<BasicData> getList() {
        Query query = new Query();
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        query.with(Sort.by(Sort.Direction.ASC, "SortNum"));
        return getList(query);
    }

    /**
     * 根据Code查询是否存在
     */
    public boolean isExistsCode(Long parentID, String code) {
        Query query = new Query();
        if (parentID != null) {
            query.addCriteria(Criteria.where("ParentID").is(parentID));
        }
        if (code != null && !code.isEmpty()) {
            query.addCriteria(Criteria.where("Code").is(code));
        }
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        
        return count(query) > 0;
    }

    /**
     * 根据Name查询是否存在
     */
    public boolean isExistsName(Long parentID, String name) {
        Query query = new Query();
        if (parentID != null) {
            query.addCriteria(Criteria.where("ParentID").is(parentID));
        }
        if (name != null && !name.isEmpty()) {
            query.addCriteria(Criteria.where("Name").is(name));
        }
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        
        return count(query) > 0;
    }

    /**
     * 根据Code查询所有子项信息
     */


    // ==================== 获取字典列表 ====================

    /**
     * 获取字典列表
     *
     * @param parentId 父级ID
     * @param pageIndex 页数
     * @param pageSize 数量
     * @param isNormal 是否取状态为Normal数据
     * @return 字典列表和总数
     */

    // ==================== 更新排序 ====================

    // ==================== 根据Name查询 ====================


    // ==================== 根据Code查询所有子项信息 ====================

    /**
     * 根据Code查询所有子项信息
     *
     * @param code Code
     * @return 子项列表
     */
    public List<BasicData> getBasicDataList(String code) {
        // 查询父类数据
        Query query = new Query();
        query.addCriteria(Criteria.where("Code").is(code));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        query.addCriteria(Criteria.where("ParentID").is(0L));

        BasicData entity = getMongoTemplate().findOne(query, getEntityClass());

        if (entity != null) {
            // 再根据父类查询子类
            Query childQuery = new Query();
            childQuery.addCriteria(Criteria.where("ParentID").is(entity.getId()));
            childQuery.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));

            List<BasicData> list = getMongoTemplate().find(childQuery, getEntityClass());
            if (list != null && !list.isEmpty()) {
                return list;
            }
        }

        return new ArrayList<>();
    }

    /**
     * 根据 code 查询单条 Bzlog 字典项
     * 对应 .NET: Mallcoo.BzLog.MP.Repository.BasicDataRepo.GetBasicData(code)
     * <p>
     * 先查询 Bzlog 父级（ParentID=0、Code="3"、Status=Normal），
     * 再在该父级下查询 Code 等于指定 code 的子项。
     * Bzlog 的父级编码为 "3"（对应 BasicDataType.Bzlog = 3）。
     *
     * @param childCode 子级编码（业务类型ID 字符串）
     * @return 字典项，未找到时返回 null
     */
    public BasicData getBasicData(String childCode) {
        // 查询 Bzlog 父级（Code="3"）
        Query parentQuery = new Query();
        parentQuery.addCriteria(Criteria.where("Code").is("3"));
        parentQuery.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        parentQuery.addCriteria(Criteria.where("ParentID").is(0L));

        BasicData parent = getMongoTemplate().findOne(parentQuery, getEntityClass());
        if (parent == null) {
            return null;
        }

        // 在父级下查询子项
        Query childQuery = new Query();
        childQuery.addCriteria(Criteria.where("ParentID").is(parent.getId()));
        childQuery.addCriteria(Criteria.where("Code").is(childCode));
        childQuery.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));

        return getMongoTemplate().findOne(childQuery, getEntityClass());
    }
}
