package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.SysMenu;
import com.jd.mallcoo.mp.user.pojo.SysMenuPermission;
import com.jd.mallcoo.mp.user.pojo.Permission;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 系统菜单仓储
 *
 * @author xingyuyang
 * @date 2022-03-30
 */
@Component
public class SysMenuDao {

    private static final String ID = "_id";
    private static final String Name = "Name";
    private static final String Desc = "Desc";
    private static final String MenuType = "MenuType";
    private static final String Target = "Target";
    private static final String Icon = "Icon";
    private static final String Url = "Url";
    private static final String ChildUrl = "ChildUrl";
    private static final String PermissionIdList = "PermissionIdList";
    private static final String RelatedPermissionIdList = "RelatedPermissionIdList";
    private static final String MenuSiteIdList = "MenuSiteIdList";
    private static final String SiteIDList = "SiteIDList";
    private static final String Rank = "Rank";
    private static final String RangeType = "RangeType";
    private static final String MallIDList = "MallIDList";
    private static final String CRMType = "CRMType";
    private static final String MaintControl = "MaintControl";
    private static final String ProdCode = "ProdCode";
    private static final String Hide = "Hide";
    private static final String ParentID = "ParentID";
    private static final String LegacyGroupID = "LegacyGroupID";
    private static final String APPID = "APPID";
    private static final String APPName = "APPName";
    private static final String SysID = "SysID";
    private static final String UpdatorID = "UpdatorID";
    private static final String Updator = "Updator";
    private static final String UpdateTime = "UpdateTime";
    private static final String Status = "Status";
    private static final Class<SysMenu> SYSMENU_CLASS = SysMenu.class;

    /**
     * 默认排序
     */
    private final static Sort DEFAULT_SORT = Sort.by(Sort.Order.desc(ID));

    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired
    private SysMenuPermissionDao sysMenuPermissionDao;

    @Autowired
    private PermissionDao permissionDao;

    /**
     * 保存系统菜单，同步维护 SysMenuPermission 集合
     */
    public long saveSysMenu(SysMenu entity) {

        if (entity.getId() > 0) {
            Query query = new Query(Criteria.where(ID).is(entity.getId()));
            Update update = new Update()
                    .set(Name, entity.getName())
                    .set(Desc, entity.getDesc())
                    .set(MenuType, entity.getMenuType())
                    .set(Target, entity.getTarget())
                    .set(Icon, entity.getIcon())
                    .set(Url, entity.getUrl())
                    .set(ChildUrl, entity.getChildUrl())
                    .set(PermissionIdList, entity.getPermissionIdList())
                    .set(RelatedPermissionIdList,entity.getRelatedPermissionIdList())
                    .set(MenuSiteIdList,entity.getMenuSiteIdList())
                    .set(SiteIDList, entity.getSiteIdList())
                    .set(Rank, entity.getRank())
                    .set(RangeType, entity.getRangeType())
                    .set(MallIDList, entity.getMallIdList())
                    .set(CRMType, entity.getCrmType())
                    .set(MaintControl, entity.getMaintControl())
                    .set(ProdCode, entity.getProdCode())
                    .set(Hide, entity.getHide())
                    .set(Updator, entity.getUpdator())
                    .set(UpdatorID, entity.getUpdatorId())
                    .set(UpdateTime, LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, SYSMENU_CLASS);

        } else {
            mongoTemplate.insert(entity);
        }

        savePermissionRelations(entity);

        return entity.getId();
    }

    /**
     * 单独更新旧版菜单分组，不覆盖其他菜单配置。
     */
    public boolean updateLegacyGroupId(long id, int legacyGroupId, String userName, Long userId) {
        Query query = new Query(Criteria.where(ID).is(id).and(Status).is(1));
        Update update = new Update()
                .set(LegacyGroupID, legacyGroupId)
                .set(Updator, userName)
                .set(UpdatorID, userId)
                .set(UpdateTime, LocalDateTime.now());
        var result = mongoTemplate.updateFirst(query, update, SYSMENU_CLASS);
        return result.getMatchedCount() > 0;
    }

    /**
     * 通过ID查询系统菜单（状态正常）
     */
    public SysMenu getSysMenuById(long id) {
        Query query = new Query(Criteria.where(ID).is(id).and(Status).is(1));
        return mongoTemplate.findOne(query, SYSMENU_CLASS);
    }

    /**
     * 通过ID删除系统菜单，同步清理 SysMenuPermission 集合
     */
    public Boolean deleteSysMenuById(long id, String userName, Long userId) {

        sysMenuPermissionDao.deleteByMenuId(id);

        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
                .set(Status, -1)
                .set(Updator, userName)
                .set(UpdatorID, userId)
                .set(UpdateTime, LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, SYSMENU_CLASS);

        return true;
    }

    /**
     * 根据AppID查询菜单列表
     */
    public List<SysMenu> getSysMenuListByAppId(long appId) {
        return getSysMenuListByAppId(appId, true);
    }

    /**
     * 根据AppID查询菜单列表，可由调用方自行对兄弟菜单排序。
     */
    public List<SysMenu> getSysMenuListByAppId(long appId, boolean sortByRank) {
        Query query = new Query(Criteria.where(APPID).is(appId).and(Status).is(1));
        if (sortByRank) {
            query.with(Sort.by(Sort.Direction.ASC,"Rank"));
        }
        return mongoTemplate.find(query, SYSMENU_CLASS);
    }

    /**
     * 根据多个AppID批量查询菜单列表
     */
    public List<SysMenu> getSysMenuListByAppIds(List<Integer> appIds) {
        if (appIds == null || appIds.isEmpty()) {
            return List.of();
        }
        Query query = new Query(Criteria.where(APPID).in(appIds).and(Status).is(1));
        query.with(Sort.by(Sort.Direction.ASC,"Rank"));
        return mongoTemplate.find(query, SYSMENU_CLASS);
    }

    /**
     * 同步写入 SysMenuPermission 集合：先删后插，并填充 isGroup/permissionName/parentId
     */
    private void savePermissionRelations(SysMenu entity) {
        sysMenuPermissionDao.deleteByMenuId(entity.getId());

        if (CollectionUtils.isEmpty(entity.getRelatedPermissionIdList())) {
            return;
        }

        // 批量查询权限点，避免循环内逐条查询
        Map<Long, Permission> permissionMap = permissionDao
                .getPermissionList(entity.getRelatedPermissionIdList()).stream()
                .collect(Collectors.toMap(Permission::getId, p -> p, (a, b) -> a));

        // 菜单选中的权限点中，若其父组不在勾选列表里，则该权限点为"无分组归属"，
        // 直接作为顶层权限点挂到菜单上（parentId 置空，避免产生指向不存在分组的悬空引用）。
        Set<Long> selectedIds = new HashSet<>(entity.getRelatedPermissionIdList());

        List<SysMenuPermission> relations = new ArrayList<>();
        for (Long permissionId : entity.getRelatedPermissionIdList()) {
            Permission permission = permissionMap.get(permissionId);
            if (permission == null) {
                continue;
            }

            SysMenuPermission rel = new SysMenuPermission();
            rel.setMenuId(entity.getId());
            rel.setRelatedPermissionId(permissionId);
            rel.setPermissionName(permission.getDesc());
            // 没有父级的是分组，有父级的是权限点
            Long parentId = permission.getParentId();
            boolean hasParent = parentId != null && parentId != 0L;
            rel.setIsGroup(hasParent ? 0 : 1);
            // 父组不在勾选列表内的，置空作为顶层权限点
            boolean parentMissing = !hasParent || !selectedIds.contains(parentId);
            rel.setParentId(parentMissing ? null : parentId);
            rel.setSiteId(permission.getSiteId());
            relations.add(rel);
        }

        sysMenuPermissionDao.saveAll(relations);
    }
}
