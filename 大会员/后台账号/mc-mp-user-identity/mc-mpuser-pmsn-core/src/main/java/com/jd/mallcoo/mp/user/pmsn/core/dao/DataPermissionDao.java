package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.DataPermission;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.security.cert.Certificate;

/**
 * @Author: xyy
 * @Date: 2021/1/18 13:47
 */
@Component
public class DataPermissionDao {
    @Autowired
    private MongoTemplate mongoTemplate;

    private static final String ID = "_id";
    private static final String REFID = "RefID";
    private static final String REFTYPE = "RefType";
    private static final String STATUS = "Status";
    private static final Class<DataPermission> CLASS = DataPermission.class;

    /**
     * 通过用户ID查询有效的用户数据权限信息
     * @param userId 用户ID
     * @return 用户数据权限信息
     */
    public DataPermission getByUserId(long userId) {
        Criteria criteria = Criteria.where(REFID).is(userId).and(REFTYPE).is(1).and(STATUS).is(1);
        Query query = new Query(criteria);
        return this.mongoTemplate.findOne(query, CLASS);
    }

    /**
     * 通过ID查询一个数据权限信息
     * @param id 数据主键
     * @return 数据权限信息
     */
    public DataPermission getById(long id) {
        Criteria criteria = Criteria.where(ID).is(id);
        Query query = new Query(criteria);
        return this.mongoTemplate.findOne(query, CLASS);
    }

    /**
     * 插入一笔数据权限信息
     * @param entity 封装好的实体
     * @return 插入后的数据实体
     */
    public DataPermission addDataPermission(DataPermission entity) {
        this.mongoTemplate.insert(entity);
        return  entity;
    }
    /**
     * 更新一笔数据权限信息
     * @param entity 封装好的实体
     * @return 更新成共状态
     */
    public boolean updateDataPermission(DataPermission entity) {
        Criteria criteria = Criteria.where(ID).is(entity.getId());
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("IsDataControl", entity.isDataControl());
        update.set("DataControlList", entity.getDataControlList());
        update.set("IsControlQuery", entity.isControlQuery());
        update.set("IsControlExport", entity.isControlExport());
        update.set("DataControlByMonth", entity.getDataControlByMonth());
        update.set("IsSensitiveFieldControl", entity.isSensitiveFieldControl());
        update.set("SensitiveFieldList", entity.getSensitiveFieldList());
        update.set("IsSensitiveFieldQuery", entity.isSensitiveFieldQuery());
        update.set("IsSensitiveFieldExport", entity.isSensitiveFieldExport());
        update.set("UpdateTime", entity.getUpdateTime());
        update.set("Updator", entity.getUpdator());
        update.set("UpdatorID", entity.getUpdatorId());
        var result = this.mongoTemplate.updateFirst(query, update, CLASS);
        return result.wasAcknowledged();
    }
}
