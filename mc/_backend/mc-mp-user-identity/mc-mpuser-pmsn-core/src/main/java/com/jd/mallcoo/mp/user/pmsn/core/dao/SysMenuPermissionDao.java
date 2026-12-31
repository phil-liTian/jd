package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.SysMenuPermission;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.List;

@Component
public class SysMenuPermissionDao {

    private static final String MENU_ID = "MenuID";
    private static final String PERMISSION_ID = "PermissionID";
    private static final Class<SysMenuPermission> CLASS = SysMenuPermission.class;

    @Autowired
    private MongoTemplate mongoTemplate;

    public void save(SysMenuPermission entity) {
        mongoTemplate.insert(entity);
    }

    public void saveAll(List<SysMenuPermission> entities) {
        if (entities == null || entities.isEmpty()) {
            return;
        }
        mongoTemplate.insert(entities, CLASS);
    }

    public List<SysMenuPermission> getByMenuId(Long menuId) {
        Query query = new Query(Criteria.where(MENU_ID).is(menuId));
        return mongoTemplate.find(query, CLASS);
    }

    public List<SysMenuPermission> getByMenuIds(List<Long> menuIds) {
        if (menuIds == null || menuIds.isEmpty()) {
            return List.of();
        }
        Query query = new Query(Criteria.where(MENU_ID).in(menuIds));
        return mongoTemplate.find(query, CLASS);
    }

    public void deleteByMenuId(Long menuId) {
        Query query = new Query(Criteria.where(MENU_ID).is(menuId));
        mongoTemplate.remove(query, CLASS);
    }
}
