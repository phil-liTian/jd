package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.SysApp;
import com.jd.mallcoo.mp.user.pojo.SysPermission;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 系统权限仓储
 *
 * @author xingyuyang
 * @date 2022-04-20
 */
@Component
public class SysPermissionDao {

    private static final String ID = "_id";
    private static final String APPID = "APPID";
    private static final String MenuID = "MenuID";
    private static final String PermissionConfigID = "PermissionConfigID";
    private static final String Name = "Name";
    private static final String Desc = "Desc";
    private static final String PermissionIDList = "PermissionIDList";
    private static final String SiteIDList = "SiteIDList";
    private static final String PermissionType = "PermissionType";
    private static final String CreatorID = "CreatorID";
    private static final String Creator = "Creator";
    private static final String CreateTime = "CreateTime";
    private static final String UpdatorID = "UpdatorID";
    private static final String Updator = "Updator";
    private static final String UpdateTime = "UpdateTime";
    private static final String Status = "Status";
    private static final Class<SysPermission> SYSPERMISSION_CLASS = SysPermission.class;

    /**
     * 默认排序
     */
    private final static Sort DEFAULT_SORT = Sort.by(Sort.Order.desc(ID));

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 保存系统权限（支持修改）
     */
    public long saveSysPermission(SysPermission entity) {
        if (entity.getId() > 0) {
            Query query = new Query(Criteria.where(ID).is(entity.getId()));
            Update update = new Update()
                    .set(Name, entity.getName())
                    .set(Desc, entity.getDesc())
                    .set(PermissionIDList, entity.getPermissionIdList())
                    .set(SiteIDList, entity.getSiteIdList())
                    .set(Updator, entity.getUpdator())
                    .set(UpdatorID, entity.getUpdatorId())
                    .set(UpdateTime, LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, SYSPERMISSION_CLASS);

        } else {
            mongoTemplate.insert(entity);
        }
        return entity.getId();
    }

    /**
     * 通过ID查询系统权限（状态正常）
     */
    public SysPermission getSysPermissionById(long id) {
        Query query = new Query(Criteria.where(ID).is(id).and(Status).is(1));
        return mongoTemplate.findOne(query, SYSPERMISSION_CLASS);
    }

    /**
     * 通过菜单ID查询系统权限列表（状态正常）
     */
    public List<SysPermission> getSysPermissionListByMenuId(long menuId) {
        Query query = new Query(Criteria.where(MenuID).is(menuId).and(Status).is(1));
        return mongoTemplate.find(query, SYSPERMISSION_CLASS);
    }


    /**
     * 通过ID删除系统权限
     */
    public Boolean deleteSysPermissionById(long id, String userName, Long userId) {

        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
                .set(Status, -1)
                .set(Updator, userName)
                .set(UpdatorID, userId)
                .set(UpdateTime, LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, SYSPERMISSION_CLASS);

        return true;
    }


    /**
     * 通过菜单ID删除系统权限
     */
    public Boolean deleteSysPermissionByMenuId(long menuId, String userName, Long userId) {

        Query query = new Query(Criteria.where(MenuID).is(menuId));
        Update update = new Update()
                .set(Status, -1)
                .set(Updator, userName)
                .set(UpdatorID, userId)
                .set(UpdateTime, LocalDateTime.now());
        mongoTemplate.updateMulti(query, update, SYSPERMISSION_CLASS);

        return true;
    }

    /**
     * 查询菜单列表
     */
    public List<SysPermission> getSysPermissionList(Integer appId, Integer permissionConfigId) {
        Criteria cert = Criteria
                .where(APPID).is(appId)
                .and(PermissionConfigID).is(permissionConfigId)
                .and(Status).is(1);
        Query query = new Query(cert);
        return mongoTemplate.find(query, SYSPERMISSION_CLASS);
    }
}
