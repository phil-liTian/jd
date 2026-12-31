package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.BasicData;
import com.jd.mallcoo.mall.pojo.EntityBase;
import org.apache.commons.collections4.ListUtils;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Collation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @Author: xyy
 * @Date: 2021/1/26 17:58
 */
@Component
public class BasicDataDao {
    @Resource(name = "mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    /**
     * 隐私字段父级Code
     */
    private static final String SENSITIVEFIELDPARENTCODE = "17";
    /**
     * 数据控制父级Code
     */
    private static final String DATACONTROLESYSTEMDPARENTCODE = "18";

    private static final Class<BasicData> CLASS = BasicData.class;
    private static final String ID = "_id";
    private static final String CODE = "Code";
    private static final String PARENTID = "ParentID";
    private static final String STATUS = "Status";

    /**
     * 查询隐私字段列表
     */
    public List<BasicData> getSensitiveFieldList() {
        var parent = mongoTemplate.findOne(new Query(Criteria.where(CODE).is(SENSITIVEFIELDPARENTCODE).and(PARENTID).is(0).and(STATUS).is(1)), CLASS);
        if (parent == null) {
            return new ArrayList<>();
        } else {
            return mongoTemplate.find(new Query(Criteria.where(PARENTID).is(parent.getId()).and(STATUS).is(1)), CLASS);
        }
    }

    /**
     * 查询数据控制系统列表
     */
    public List<BasicData> getDataControlList() {
        var parent = mongoTemplate.findOne(new Query(Criteria.where(CODE).is(DATACONTROLESYSTEMDPARENTCODE).and(PARENTID).is(0).and(STATUS).is(1)), CLASS);
        if (parent == null) {
            return new ArrayList<>();
        }
        var systemData = mongoTemplate.find(new Query(Criteria.where(PARENTID).is(parent.getId()).and(STATUS).is(1)), CLASS);
        if (systemData.size() == 0) {
            return new ArrayList<>();
        }
        var systemIds = systemData.stream().map(BasicData::getId).collect(Collectors.toList());
        var businessData = mongoTemplate.find(new Query(Criteria.where(PARENTID).in(systemIds).and(STATUS).is(1)), CLASS);
        return ListUtils.union(systemData, businessData);
    }
}
