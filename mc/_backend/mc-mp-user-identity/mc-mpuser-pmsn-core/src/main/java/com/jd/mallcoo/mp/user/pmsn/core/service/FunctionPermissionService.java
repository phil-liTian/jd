package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MenuPermissionTreeDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RolePermissionInfoDTO;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.dao.RoleDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysAppDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuPermissionDao;
import com.jd.mallcoo.mp.user.pojo.Role;
import com.jd.mallcoo.mp.user.pojo.SysApp;
import com.jd.mallcoo.mp.user.pojo.SysMenu;
import com.jd.mallcoo.mp.user.pojo.SysMenuPermission;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.Set;
import java.util.stream.Collectors;

@Slf4j
@Service
public class FunctionPermissionService {

    @Autowired
    private SysAppDao sysAppDao;

    @Autowired
    private SysMenuDao sysMenuDao;

    @Autowired
    private SysMenuPermissionDao sysMenuPermissionDao;

    @Autowired
    private RoleDao roleDao;

    @Autowired
    private PermissionService permissionService;

    public RolePermissionInfoDTO getRolePermissionInfo(Long roleId) {
        RolePermissionInfoDTO result = new RolePermissionInfoDTO();

        Role role = roleDao.getRole(roleId);
        if (role == null) {
            log.error("角色不存在，角色ID: {}", roleId);
            return result;
        }

        List<Long> permissionIds = role.getPermissionIdList();
        result.setRelatedPermissionIdList(permissionIds != null ? permissionIds : List.of());

        List<String> menuIds = role.getMenuIdList();
        result.setMenuIds(menuIds != null ? menuIds : List.of());

        List<String> appIds = role.getAppIdList();
        result.setAppIds(appIds != null ? appIds : List.of());

        return result;
    }

    public void saveRolePermission(Long roleId, List<Long> permissionIds,
                                   List<String> menuIds, List<String> appIds) {
        Role role = roleDao.getRole(roleId);
        if (role == null) {
            log.error("角色不存在，角色ID: {}", roleId);
            return;
        }
        roleDao.updateRolePermission(roleId, permissionIds, menuIds, appIds);
    }

    public List<MenuPermissionTreeDTO> getMenuPermissionTree() {
        var currentUser = AuthContextUtil.getCurrentUser();
        boolean isInnerUser = currentUser != null
                && Objects.equals(currentUser.getUserType(), UserTypeEnum.INNER_USER.getCode());
        Set<Long> allowedPermissionIds = Set.of();
        if (!isInnerUser) {
            List<PermissionSimpleDTO> currentPermissions = permissionService.getCurrentPermission();
            allowedPermissionIds = CollectionUtils.isEmpty(currentPermissions) ? Set.of()
                    : currentPermissions.stream().map(PermissionSimpleDTO::getId).collect(Collectors.toSet());
        }

        List<SysApp> appList = sysAppDao.getSysAppList();
        if (CollectionUtils.isEmpty(appList)) {
            return List.of();
        }

        List<SysMenu> allMenuList = sysMenuDao.getSysMenuListByAppIds(
                appList.stream().map(SysApp::getAppId).collect(Collectors.toList()));

        Map<Long, List<SysMenuPermission>> permissionMap = buildPermissionMapByMenuIds(
                allMenuList.stream().map(SysMenu::getId).collect(Collectors.toList()), allowedPermissionIds, isInnerUser);

        // 全局权限点索引：relatedPermissionId -> 该权限点出现的所有记录
        // 用于查找联动勾选（同 relatedPermissionId 的其他权限点位置）
        Map<Long, List<SysMenuPermission>> globalPermissionIdMap = buildGlobalPermissionIdMap(permissionMap);

        // 菜单ID -> 菜单名路径（含 appName），用于联动勾选时反查其他菜单的完整路径
        Map<Long, List<String>> menuIdToPath = buildMenuIdToPath(allMenuList, appList);

        Map<Integer, List<SysMenu>> menuGroupByApp = allMenuList.stream()
                .collect(Collectors.groupingBy(SysMenu::getAppId));

        return appList.stream().map(app -> {
            MenuPermissionTreeDTO node = new MenuPermissionTreeDTO();
            node.setAppId("app_" + app.getAppId());
            node.setAppName(app.getAppName());
            List<SysMenu> menuList = menuGroupByApp.get(app.getAppId());
            if (!CollectionUtils.isEmpty(menuList)) {
                node.setMenuList(buildMenuPermissionTree(menuList, app.getAppName(), permissionMap,
                        globalPermissionIdMap, menuIdToPath));
            }
            return node;
        }).filter(node -> !CollectionUtils.isEmpty(node.getMenuList())).collect(Collectors.toList());
    }

    /**
     * 全局权限点索引：relatedPermissionId -> 所有同ID的 SysMenuPermission 记录
     * 一个权限点可能挂在多个菜单/多个联动勾选下
     */
    private Map<Long, List<SysMenuPermission>> buildGlobalPermissionIdMap(Map<Long, List<SysMenuPermission>> permissionMap) {
        Map<Long, List<SysMenuPermission>> result = new HashMap<>();
        for (List<SysMenuPermission> perms : permissionMap.values()) {
            if (perms == null) continue;
            for (SysMenuPermission p : perms) {
                Long pid = p.getRelatedPermissionId();
                if (pid == null) continue;
                result.computeIfAbsent(pid, k -> new ArrayList<>()).add(p);
            }
        }
        return result;
    }

    /**
     * 菜单ID -> 菜单名路径（含 appName），O(N) DFS 构造
     */
    private Map<Long, List<String>> buildMenuIdToPath(List<SysMenu> allMenuList, List<SysApp> appList) {
        Map<Integer, String> appIdToName = appList.stream()
                .collect(Collectors.toMap(SysApp::getAppId, SysApp::getAppName, (a, b) -> a));
        Map<Long, List<SysMenu>> childrenByParent = allMenuList.stream()
                .collect(Collectors.groupingBy(m -> m.getParentId() == null ? 0L : m.getParentId()));

        Map<Long, List<String>> result = new HashMap<>();
        // 从根节点 DFS
        for (SysMenu root : childrenByParent.getOrDefault(0L, List.of())) {
            String appName = appIdToName.get(root.getAppId());
            List<String> rootPath = new ArrayList<>();
            if (appName != null) rootPath.add(appName);
            rootPath.add(root.getName());
            result.put(root.getId(), rootPath);
            dfsMenuPath(root.getId(), rootPath, childrenByParent, result);
        }
        // 兜底：未挂到根的孤立节点（parentId 不在树中），单独构造路径
        for (SysMenu m : allMenuList) {
            if (!result.containsKey(m.getId())) {
                String appName = appIdToName.get(m.getAppId());
                List<String> path = new ArrayList<>();
                if (appName != null) path.add(appName);
                path.add(m.getName());
                result.put(m.getId(), path);
            }
        }
        return result;
    }

    private void dfsMenuPath(Long parentId, List<String> parentPath,
                              Map<Long, List<SysMenu>> childrenByParent,
                              Map<Long, List<String>> result) {
        List<SysMenu> children = childrenByParent.get(parentId);
        if (children == null) return;
        for (SysMenu child : children) {
            List<String> path = new ArrayList<>(parentPath);
            path.add(child.getName());
            result.put(child.getId(), path);
            dfsMenuPath(child.getId(), path, childrenByParent, result);
        }
    }

    private Map<Long, List<SysMenuPermission>> buildPermissionMapByMenuIds(List<Long> menuIds,
                                                                         Set<Long> allowedPermissionIds,
                                                                         boolean isInnerUser) {
        if (menuIds.isEmpty()) {
            return Map.of();
        }
        Map<Long, List<SysMenuPermission>> permissionMap = sysMenuPermissionDao.getByMenuIds(menuIds).stream()
                .collect(Collectors.groupingBy(SysMenuPermission::getMenuId));
        // 内部用户展示全部菜单关联权限，不查询或过滤角色权限。
        if (isInnerUser) {
            return permissionMap;
        }
        // 保留已配置权限的菜单键，区分“未关联权限”与“关联权限全部被过滤”。
        // 值仅保留当前用户拥有的权限，后续树及联动路径索引都使用过滤后的数据。
        permissionMap.replaceAll((menuId, permissions) -> permissions.stream()
                .filter(permission -> allowedPermissionIds.contains(permission.getRelatedPermissionId()))
                .collect(Collectors.toList()));
        return permissionMap;
    }

    private List<MenuPermissionTreeDTO.MenuDTO> buildMenuPermissionTree(List<SysMenu> menuList, String appName,
                                                                        Map<Long, List<SysMenuPermission>> permissionMap,
                                                                        Map<Long, List<SysMenuPermission>> globalPermissionIdMap,
                                                                        Map<Long, List<String>> menuIdToPath) {
        Map<Long, List<SysMenu>> childrenMap = menuList.stream()
                .filter(m -> !Integer.valueOf(1).equals(m.getHide()))
                .collect(Collectors.groupingBy(m -> m.getParentId() == null ? 0L : m.getParentId()));

        List<MenuPermissionTreeDTO.MenuDTO> result = new ArrayList<>();
        List<String> path = new ArrayList<>(List.of(appName));
        buildMenuTreeRecursive(0L, childrenMap, result, path, permissionMap, globalPermissionIdMap, menuIdToPath);
        return result;
    }

    private void buildMenuTreeRecursive(Long parentId, Map<Long, List<SysMenu>> childrenMap,
                                        List<MenuPermissionTreeDTO.MenuDTO> result, List<String> parentPath,
                                        Map<Long, List<SysMenuPermission>> permissionMap,
                                        Map<Long, List<SysMenuPermission>> globalPermissionIdMap,
                                        Map<Long, List<String>> menuIdToPath) {
        List<SysMenu> menus = childrenMap.get(parentId);
        if (menus == null) return;

        for (SysMenu menu : menus) {
            List<SysMenuPermission> perms = permissionMap.get(menu.getId());
            // null 表示未配置权限；空列表表示配置的权限全部被当前用户权限过滤。
            // 后者整条菜单分支不返回，不因存在子菜单而保留。
            if (perms != null && perms.isEmpty()) {
                continue;
            }
            MenuPermissionTreeDTO.MenuDTO dto = new MenuPermissionTreeDTO.MenuDTO();
            dto.setMenuId("m_" + menu.getId());
            dto.setMenuName(menu.getName());
            dto.setParentId(menu.getParentId() == null ? null : "m_" + menu.getParentId());

            List<String> currentPath = new ArrayList<>(parentPath);
            currentPath.add(menu.getName());

            if (perms != null) {
                dto.setRelatedPermissionIdList(buildPermissionTree(perms, globalPermissionIdMap, menuIdToPath));
            }

            List<MenuPermissionTreeDTO.MenuDTO> children = new ArrayList<>();
            buildMenuTreeRecursive(menu.getId(), childrenMap, children, currentPath, permissionMap, globalPermissionIdMap, menuIdToPath);
            if (!children.isEmpty()) {
                dto.setMenuList(children);
            }
            if (perms == null || !CollectionUtils.isEmpty(dto.getRelatedPermissionIdList()) || !children.isEmpty()) {
                result.add(dto);
            }
        }
    }

    private List<MenuPermissionTreeDTO.PermissionPoint> buildPermissionTree(List<SysMenuPermission> menuPermissions,
                                                                             Map<Long, List<SysMenuPermission>> globalPermissionIdMap,
                                                                             Map<Long, List<String>> menuIdToPath) {
        if (CollectionUtils.isEmpty(menuPermissions)) {
            return List.of();
        }

        Map<Long, List<SysMenuPermission>> groupByParent = menuPermissions.stream()
                .collect(Collectors.groupingBy(mp -> mp.getParentId() == null ? 0L : mp.getParentId()));

        // 本菜单权限点中，可作为父节点被引用的 relatedPermissionId 集合
        Set<Long> validParentIds = menuPermissions.stream()
                .map(SysMenuPermission::getRelatedPermissionId)
                .filter(Objects::nonNull)
                .collect(Collectors.toSet());

        List<MenuPermissionTreeDTO.PermissionPoint> result = new ArrayList<>();
        // parentId 为 null 的权限点（归到 0L）作为顶层节点
        buildPermissionTreeRecursive(0L, groupByParent, result, globalPermissionIdMap, menuIdToPath, new HashSet<>());
        // 兜底：parentId 指向的分组在本菜单权限中不存在的权限点，也作为顶层节点单独挂到菜单上
        for (Long parentId : groupByParent.keySet()) {
            if (parentId != 0L && !validParentIds.contains(parentId)) {
                buildPermissionTreeRecursive(parentId, groupByParent, result, globalPermissionIdMap, menuIdToPath, new HashSet<>());
            }
        }
        // 顶层节点由多次递归拼接而成，最后统一排序：isGroup=1（分组）排在后面
        sortPermissionPoints(result);
        return result;
    }

    /**
     * 按 isGroup 排序：普通权限点（isGroup != 1 或为空）在前，分组（isGroup == 1）在后；
     * 同组内保持原有相对顺序（稳定排序）
     */
    private void sortPermissionPoints(List<MenuPermissionTreeDTO.PermissionPoint> points) {
        if (CollectionUtils.isEmpty(points)) {
            return;
        }
        points.sort(Comparator.comparingInt(p -> isGroupFlag(p.getIsGroup())));
    }

    private int isGroupFlag(Integer isGroup) {
        return (isGroup != null && isGroup == 1) ? 1 : 0;
    }

    private void buildPermissionTreeRecursive(Long parentId, Map<Long, List<SysMenuPermission>> groupByParent,
                                               List<MenuPermissionTreeDTO.PermissionPoint> result,
                                               Map<Long, List<SysMenuPermission>> globalPermissionIdMap,
                                               Map<Long, List<String>> menuIdToPath,
                                               Set<Long> ancestorPermissionIds) {
        List<SysMenuPermission> permissions = groupByParent.get(parentId);
        if (CollectionUtils.isEmpty(permissions)) {
            return;
        }

        for (SysMenuPermission permission : permissions) {
            MenuPermissionTreeDTO.PermissionPoint point = new MenuPermissionTreeDTO.PermissionPoint();
            Long pid = permission.getRelatedPermissionId();
            point.setPermissionId(pid);
            point.setPermissionName(permission.getPermissionName());
            point.setIsGroup(permission.getIsGroup());
            point.setSiteId(permission.getSiteId());
            point.setMenuPath(buildMenuPath(globalPermissionIdMap, pid, ancestorPermissionIds, menuIdToPath, permission));

            // 沿权限点树向下递归时，把当前 pid 加入祖先集合，避免联动勾选形成环导致死循环
            Set<Long> childAncestors = new HashSet<>(ancestorPermissionIds);
            childAncestors.add(pid);

            List<MenuPermissionTreeDTO.PermissionPoint> children = new ArrayList<>();
            buildPermissionTreeRecursive(pid, groupByParent, children, globalPermissionIdMap, menuIdToPath, childAncestors);
            if (!CollectionUtils.isEmpty(children)) {
                // 子级同样按 isGroup 排序，分组排到后面
                sortPermissionPoints(children);
                point.setRelatedPermissionIdList(children);
            }
            result.add(point);
        }
    }

    /**
     * 计算 menuPath：所有联动勾选位置（同 relatedPermissionId 但非自身、非父级）的完整路径，逗号拼接
     * - 自身：当前正在构造的权限点位置（已通过树结构体现，不重复）
     * - 父级：当前权限点的祖先链上的位置（已通过树结构体现，不重复）
     * - 联动勾选：同 relatedPermissionId 出现在其他位置（不同菜单或同菜单不同分支），需展示完整路径
     * 完整路径 = 菜单名路径 + 权限点祖先链 + 该权限点名，用 " > " 连接
     */
    private String buildMenuPath(Map<Long, List<SysMenuPermission>> globalPermissionIdMap, Long permissionId,
                                  Set<Long> ancestorPermissionIds, Map<Long, List<String>> menuIdToPath,
                                  SysMenuPermission current) {
        List<String> paths = new ArrayList<>();
        Set<String> seenPaths = new HashSet<>();

        // 联动勾选：同 relatedPermissionId 的所有位置，过滤掉自身和父级
        List<SysMenuPermission> samePerms = globalPermissionIdMap.get(permissionId);
        if (samePerms != null) {
            for (SysMenuPermission sp : samePerms) {
                // 过滤自身：跳过当前正在构造的 SysMenuPermission 对象（同一引用）
                if (sp == current) {
                    continue;
                }
                // 过滤父级：在 ancestorPermissionIds 集合中的位置跳过
                if (ancestorPermissionIds.contains(sp.getRelatedPermissionId())) {
                    continue;
                }
                // 过滤祖先链上的记录：sp 的 parentId 链能回溯到当前权限点的，说明 sp 是其后代，不应作为联动勾选
                // （后代已通过 relatedPermissionIdList 树结构体现）
                if (isDescendantOf(sp, current, globalPermissionIdMap)) {
                    continue;
                }
                String otherPath = resolvePermissionPath(sp, globalPermissionIdMap, menuIdToPath);
                if (otherPath != null && seenPaths.add(otherPath)) {
                    paths.add(otherPath);
                }
            }
        }

        return String.join(",", paths);
    }

    /**
     * 判断 sp 是否为 current 的后代（沿 parentId 链向上能找到 current 的 relatedPermissionId）
     * 用于过滤树结构已体现的后代位置
     */
    private boolean isDescendantOf(SysMenuPermission sp, SysMenuPermission current,
                                    Map<Long, List<SysMenuPermission>> globalPermissionIdMap) {
        if (sp == null || current == null) return false;
        Long targetPid = current.getRelatedPermissionId();
        if (targetPid == null) return false;

        Long curParent = sp.getParentId();
        Set<Long> visited = new HashSet<>();
        while (curParent != null && curParent != 0L && !visited.contains(curParent)) {
            if (Objects.equals(curParent, targetPid)) {
                return true;
            }
            visited.add(curParent);
            SysMenuPermission parent = findPermissionInMenu(curParent, sp.getMenuId(), globalPermissionIdMap);
            if (parent == null) break;
            curParent = parent.getParentId();
        }
        return false;
    }

    /**
     * 解析某个 SysMenuPermission 的完整路径：菜单名路径 + 权限点祖先链 + 该权限点名
     * - 菜单名路径：通过 menuId 反查 menuIdToPath
     * - 权限点祖先链：通过 parentId 向上回溯本菜单内的权限点
     */
    private String resolvePermissionPath(SysMenuPermission perm,
                                          Map<Long, List<SysMenuPermission>> globalPermissionIdMap,
                                          Map<Long, List<String>> menuIdToPath) {
        // 权限点祖先链（parentId 链向上回溯）
        LinkedList<String> permChain = new LinkedList<>();
        permChain.addFirst(perm.getPermissionName());

        Long curParent = perm.getParentId();
        Set<Long> visited = new HashSet<>();
        while (curParent != null && curParent != 0L && !visited.contains(curParent)) {
            visited.add(curParent);
            // 父权限点：优先在同菜单内查找
            SysMenuPermission parent = findPermissionInMenu(curParent, perm.getMenuId(), globalPermissionIdMap);
            if (parent == null) break;
            permChain.addFirst(parent.getPermissionName());
            curParent = parent.getParentId();
        }

        // 菜单名路径
        List<String> menuPath = menuIdToPath.get(perm.getMenuId());
        List<String> result = new ArrayList<>();
        if (menuPath != null) {
            result.addAll(menuPath);
        } else {
            result.add("menu#" + perm.getMenuId());
        }
        result.addAll(permChain);
        return String.join(" > ", result);
    }

    private SysMenuPermission findPermissionInMenu(Long permissionId, Long menuId,
                                                     Map<Long, List<SysMenuPermission>> globalPermissionIdMap) {
        List<SysMenuPermission> list = globalPermissionIdMap.get(permissionId);
        if (list == null) return null;
        for (SysMenuPermission p : list) {
            if (Objects.equals(p.getMenuId(), menuId)) return p;
        }
        return null;
    }
}
