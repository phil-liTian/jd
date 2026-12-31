package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.RoleVersion;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.regex.Pattern;

/**
 * 角色版本仓储
 *
 * @Date: 2026/10/08
 */
@Component
public class RoleVersionDao {

    private static final String ID = "id";
    private static final String ROLE_ID = "RoleID";
    private static final String VERSION = "Version";
    private static final String SNAPSHOT = "Snapshot";
    private static final String OPERATOR_NAME = "OperatorName";
    private static final String OPERATOR_REAL_NAME = "OperatorRealName";

    private static final Class<RoleVersion> CLASS = RoleVersion.class;

    /**
     * 默认排序：版本号倒序
     */
    private static final Sort DEFAULT_SORT = Sort.by(Sort.Order.desc(VERSION), Sort.Order.desc(ID));

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 新增一条角色版本记录
     *
     * @param roleVersion 版本记录
     */
    public void insert(RoleVersion roleVersion) {
        mongoTemplate.insert(roleVersion);
    }

    /**
     * 指定版本的记录是否存在
     *
     * @param roleId  角色id
     * @param version 版本号
     * @return
     */
    public boolean exists(long roleId, int version) {
        return mongoTemplate.exists(versionQuery(roleId, version), CLASS);
    }

    /**
     * 查询指定版本的记录
     *
     * @param roleId  角色id
     * @param version 版本号
     * @return
     */
    public RoleVersion get(long roleId, int version) {
        return mongoTemplate.findOne(versionQuery(roleId, version), CLASS);
    }

    /**
     * 查询角色的版本记录总数
     *
     * @param roleId 角色id
     * @return
     */
    public long count(long roleId) {
        return mongoTemplate.count(roleQuery(roleId, null), CLASS);
    }

    /**
     * 统计符合条件的版本记录数
     *
     * @param roleId  角色id
     * @param keyword 操作人账号/真实姓名关键字
     * @return
     */
    public long count(long roleId, String keyword) {
        return mongoTemplate.count(roleQuery(roleId, keyword), CLASS);
    }

    /**
     * 分页查询版本记录，不返回快照字段
     *
     * @param roleId    角色id
     * @param keyword   操作人账号/真实姓名关键字
     * @param pageIndex 页索引，从1开始
     * @param pageSize  页大小
     * @return
     */
    public List<RoleVersion> page(long roleId, String keyword, int pageIndex, int pageSize) {
        Query query = roleQuery(roleId, keyword);
        query.fields().exclude(SNAPSHOT);
        query.with(DEFAULT_SORT).limit(pageSize).skip((long) (pageIndex - 1) * pageSize);

        return mongoTemplate.find(query, CLASS);
    }

    /**
     * 删除角色的全部版本记录
     *
     * @param roleId 角色id
     */
    public void deleteByRoleId(long roleId) {
        mongoTemplate.remove(new Query(Criteria.where(ROLE_ID).is(roleId)), CLASS);
    }

    private Query versionQuery(long roleId, int version) {
        return new Query(Criteria.where(ROLE_ID).is(roleId).and(VERSION).is(version));
    }

    private Query roleQuery(long roleId, String keyword) {
        Criteria criteria = Criteria.where(ROLE_ID).is(roleId);
        if (keyword != null && !keyword.trim().isEmpty()) {
            Pattern pattern = Pattern.compile("^.*" + Pattern.quote(keyword.trim()) + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.orOperator(Criteria.where(OPERATOR_NAME).regex(pattern), Criteria.where(OPERATOR_REAL_NAME).regex(pattern));
        }

        return new Query(criteria);
    }
}
