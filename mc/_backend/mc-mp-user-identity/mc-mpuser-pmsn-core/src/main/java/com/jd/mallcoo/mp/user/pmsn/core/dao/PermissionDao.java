package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionSimple;
import com.jd.mallcoo.mp.user.pojo.Permission;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Component;

import javax.validation.constraints.NotEmpty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 权限仓储
 *
 * @author damon
 * @date 2020-08-18
 */
@Component
public class PermissionDao {

    private static final String ID = "id";
    private static final String SITE_ID = "SiteID";
    private static final String PARENT_ID = "ParentID";
    private static final String NAME = "Name";
    private static final String DESC = "Desc";

    private static final Sort DEFAULT_SORT = Sort.by(Sort.Order.desc(ID));

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 查询权限信息
     *
     * @param id 权限id
     * @return
     */
    public Permission getPermission(long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.findOne(query, Permission.class);
    }

    /**
     * 通过站点id查询当前站点下的权限集合
     *
     * @param siteId 站点id
     * @return
     */
    public List<Permission> listPermissions(int siteId) {
        Query query = new Query(Criteria.where(SITE_ID).is(siteId));
        query.with(DEFAULT_SORT);

        return mongoTemplate.find(query, Permission.class);
    }

    /**
     * 查询权限集合，返回必要字段
     *
     * @param siteIds 站点id列表
     * @return
     */
    public List<PermissionSimple> listSimplePermissions(List<Integer> siteIds) {
        Query query = new Query(Criteria.where(SITE_ID).in(siteIds));
        query.with(DEFAULT_SORT);
        query.fields().include(ID).include(PARENT_ID).include(NAME).include(DESC).include(SITE_ID);

        List<Permission> permissions = mongoTemplate.find(query, Permission.class);
        List<PermissionSimple> simplePermissions = ModelConverter.toVos(permissions, PermissionSimple.class);

        return simplePermissions;
    }

    /**
     * 站点下的权限名称是否存在
     *
     * @param siteId              站点id
     * @param name                权限名称
     * @param excludePermissionId 权限id，判断是否存在时，排除此权限id对应的数据
     * @return
     */
    public boolean isExistName(int siteId, @NonNull String name, @Nullable Long excludePermissionId) {
        Query query = new Query(Criteria.where(SITE_ID).is(siteId).and(NAME).is(name));
        if (excludePermissionId != null && excludePermissionId > 0) {
            query.addCriteria(Criteria.where(ID).ne(excludePermissionId));
        }
        return mongoTemplate.exists(query, Permission.class);
    }

    /**
     * 新增权限
     *
     * @param siteId   站点id
     * @param parentId 父权限id，若是新增权限组，该字段为 null
     * @param name     权限名称
     * @param desc     权限描述
     */
    public void insertPermission(int siteId, Long parentId, @NonNull String name, @NonNull String desc) {
        Permission permission = new Permission();
        permission.setSiteId(siteId);
        permission.setParentId(parentId);
        permission.setName(name);
        permission.setDesc(desc);
        permission.setCreateTime(LocalDateTime.now());
        permission.setUpdateTime(LocalDateTime.now());
        // TODO creator creatorId updator updatorId

        mongoTemplate.insert(permission);
    }

    /**
     * 更新权限名称和描述
     *
     * @param id       权限id
     * @param parentId 父级权限id
     * @param name     权限名称
     * @param desc     权限描述
     * @throws BizException
     */
    public void updatePermission(long id, Long parentId, @NonNull String name, @NonNull String desc) throws BizException {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update().set(NAME, name).set(DESC, desc);
        if (parentId != null) {
            update.set(PARENT_ID, parentId);
        }

        Permission updated = mongoTemplate.findAndModify(query, update, Permission.class);
        if (updated == null) {
            throw new BizException(ExceptionEnum.PERMISSION_NOT_EXIST);
        }
    }

    /**
     * 删除权限
     *
     * @param id 权限id
     * @throws BizException
     */
    public void deletePermission(long id) throws BizException {
        Query query = new Query(Criteria.where(ID).is(id));
        Permission permission = mongoTemplate.findAndRemove(query, Permission.class);
        if (permission == null) {
            throw new BizException(ExceptionEnum.PERMISSION_NOT_EXIST);
        }
        Query childQuery = new Query(Criteria.where(PARENT_ID).is(id));
        mongoTemplate.findAndRemove(childQuery, Permission.class);
    }

    /**
     * 查询
     *
     * @param permissionIdList 权限ID集合
     * @param siteId           站点ID
     * @return
     */
    public List<Permission> getPermissionList(@NotEmpty List<Long> permissionIdList, Integer siteId) {
        Criteria criteria = new Criteria();
        if (siteId != null && siteId > 0) {
            criteria = criteria.and(SITE_ID).is(siteId);
        }
        if (permissionIdList != null && permissionIdList.size() > 0) {
            criteria.and(ID).in(permissionIdList);
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Permission.class);
    }

    /**
     * 查询
     *
     * @param pIds 权限ID集合
     */
    public List<Permission> getPermissionList(@NotEmpty List<Long> pIds) {
        Criteria criteria = Criteria.where(ID).in(pIds);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Permission.class);
    }

    /**
     * 查询权限点列表
     */
    public List<Permission> getPermissions(List<Long> permissionIds, List<Long> siteIds) {
        Criteria criteria = new Criteria();
        if (permissionIds != null && permissionIds.size() > 0) {
            if (permissionIds.size() > 1) {
                criteria.and(ID).in(permissionIds);
            } else {
                criteria.and(ID).is(permissionIds.get(0));
            }
        }
        if (siteIds != null && siteIds.size() > 0) {
            if (siteIds.size() > 1) {
                criteria.and(SITE_ID).in(siteIds);
            } else {
                criteria.and(SITE_ID).is(siteIds.get(0));
            }
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Permission.class);
    }
}
