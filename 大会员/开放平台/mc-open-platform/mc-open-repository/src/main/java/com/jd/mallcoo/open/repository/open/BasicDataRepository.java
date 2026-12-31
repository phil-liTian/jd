package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.BasicData;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

@Repository
public class BasicDataRepository extends OpenBaseMongoRepository<BasicData, Long> {

    /**
    * 根据id查询数据字典
    */
    public BasicData getById(Long id) {
        Query query = new Query(Criteria.where("_id").is(id).and("Status").ne(StatusEnum.Deleted.getCode()));
        return get(query);
    }

    /**
    * 根据 parentId 查询数据字典
    * parentId必输
    * status 非必输
    */
    public List<BasicData> findListByParentId(Long parentId, Integer status) {
        Criteria criteria = Criteria.where("ParentID").is(parentId);
        if (status != null) {
            criteria.and("Status").is(status);
        } else {
            criteria.and("Status").ne(StatusEnum.Deleted.getCode());
        }
        return getList(new Query(criteria));
    }

    /**
    * 根据Code查询基础数据
    */
    public List<BasicData> findListFirstByCode(String code) {
        Query query = new Query(Criteria.where("Code").is(code).and("Status").ne(StatusEnum.Deleted.getCode()).and("ParentID").is(0));
        BasicData parentBasicData = get(query);
        if (parentBasicData != null) {
            return findListByParentId(parentBasicData.getId(), 1);
        }
        return null;
    }

    /**
    * 新增基础数据字典
    */
    public BasicData addBasicData(BasicData basicData) {
        basicData.setCreateTime(LocalDateTime.now());
        basicData.setCreator(AuthContextUtil.getCurrentUser().getName());
        basicData.setCreatorId(AuthContextUtil.getCurrentUser().getId());
        return insertAndReturn(basicData);
    }

    /**
    * 编辑基础数据字典
    */
    public void updateBasicData(BasicData basicData) {
        Query query = new Query(Criteria.where("_id").is(basicData.getId()));
        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Desc", basicData.getDesc());
        update.set("Name", basicData.getName());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 更新状态
    */
    public void updateBasicDataStatus(BasicData basicData) {
        Query query = new Query(Criteria.where("_id").is(basicData.getId()));
        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Status", basicData.getStatus());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 删除数据字典
    */
    public void deleteById(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update();
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Status", StatusEnum.Deleted.getCode());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 判断同一层级下是否有相同的code或者name
    */
    public boolean existsByNameOrCode(BasicData basicData) {
        Criteria parentIdCriteria = Criteria.where("ParentID").is(basicData.getParentId()).and("Status").ne(StatusEnum.Deleted.getCode());
        Criteria criteria = new Criteria();
        Criteria nameCriteria = Criteria.where("Name").is(basicData.getName());
        Criteria codeCriteria = Criteria.where("Code").is(basicData.getCode());
        criteria.orOperator(nameCriteria, codeCriteria);
        Query query = new Query(parentIdCriteria.andOperator(criteria));
        List<BasicData> result = getList(query);
        return CollectionUtils.isEmpty(result);
    }

}
