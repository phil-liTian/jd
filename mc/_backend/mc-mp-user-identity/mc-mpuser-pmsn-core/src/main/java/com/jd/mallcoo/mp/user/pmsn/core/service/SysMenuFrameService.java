package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.client.ClientUserApi;
import com.jd.mallcoo.mp.user.contract.clientUser.GetMallCardSettingRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetSysMenuFrameRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetSysMenuFrameResponse;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MenuDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jd.mallcoo.mp.user.pmsn.core.dao.PermissionDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysAppDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuDao;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.pojo.SysMenu;
import org.apache.commons.collections4.ListUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.function.Predicate;
import java.util.stream.Collectors;

/**
 * 从SysMenu生成兼容旧站点返回格式的Frame菜单。
 */
@Service
public class SysMenuFrameService {

    @Autowired
    private SysAppDao sysAppDao;

    @Autowired
    private SysMenuDao sysMenuDao;

    @Autowired
    private PermissionService permissionService;

    @Autowired
    private PermissionDao permissionDao;

    @Resource
    private ClientUserApi clientUserApi;

    /**
     * 从SysMenu生成与C# GetMenu一致的菜单数据。
     * 请求GroupID是业务集团ID，响应GroupID来自各菜单自身的LegacyGroupID。
     */
    public GetSysMenuFrameResponse getSysMenuFrame(GetSysMenuFrameRequest request) {
        var currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser == null || currentUser.getId() <= 0) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        var app = sysAppDao.getSysAppByAppId(request.getAppId());
        if (app == null || app.getStatus() != 1) {
            throw new BizException(ExceptionEnum.MENU_DATA_IS_NULL.getCode(), "APPID不存在或已停用");
        }
        // 第一步：读取当前应用下已启用的SysMenu。
        var source = sysMenuDao.getSysMenuListByAppId(request.getAppId(), false);
        if (source == null || source.isEmpty()) {
            throw new BizException(ExceptionEnum.MENU_DATA_IS_NULL);
        }
        var menus = source;
        // 第二步：按ParentID分组，再对每组兄弟菜单按Rank排序。
        Map<Long, List<SysMenu>> children = menus.stream()
                .collect(Collectors.groupingBy(
                        menu -> menu.getParentId() == null ? 0L : menu.getParentId()
                ));
        // 先按父菜单分组，再对每组兄弟菜单排序；不修改仓储返回列表。
        Comparator<SysMenu> siblingOrder = Comparator.comparing(SysMenu::getRank,
                Comparator.nullsLast(Integer::compareTo)).thenComparingLong(SysMenu::getId);
        children.values().forEach(siblings -> siblings.sort(siblingOrder));

        // 第三步：判断超级管理员，读取用户权限及菜单关联的权限配置。
        boolean superUser = Integer.valueOf(CMSUserType.InnerUser.getCode()).equals(currentUser.getUserType())
                && currentUser.getRoleIdList() != null && currentUser.getRoleIdList().contains(1L);
        var userPermissions = ListUtils.emptyIfNull(permissionService.getCurrentPermission());
        var configuredIds = menus.stream().flatMap(menu ->
                ListUtils.emptyIfNull(menu.getPermissionIdList()).stream())
                .filter(Objects::nonNull).distinct().collect(Collectors.toList());
        Map<Long, Permission> permissions = new HashMap<>();
        if (!configuredIds.isEmpty()) {
            for (var permission : ListUtils.emptyIfNull(permissionDao.getPermissionList(configuredIds))) {
                permissions.put(permission.getId(), permission);
            }
        }
        // 第四步：确定CRM版本，组合范围、版本及权限过滤条件。
        String version = request.getVersion();
        if (request.getMallId() != null && request.getMallId() > 0) {
            // 与C#一致：有商场上下文时覆盖调用方版本，获取失败默认100。
            version = frameCrmVersion(getCrmType(request.getMallId()));
        }
        final String effectiveVersion = version;
        Predicate<SysMenu> allowed = menu -> frameMenuInRange(menu, request)
                && (menu.getCrmType() == null || menu.getCrmType().isEmpty()
                    || menu.getCrmType().stream().anyMatch(type -> StringUtils.isBlank(effectiveVersion)
                        ? frameCrmVersion(type).endsWith("00")
                        : effectiveVersion.equals(frameCrmVersion(type))));
        Predicate<SysMenu> hasPermission = menu -> superUser
                || menu.getPermissionIdList() == null || menu.getPermissionIdList().isEmpty()
                || !getFrameMenuPermissions(menu, permissions, userPermissions, superUser).isEmpty();

        // 第五步：按排序后的一级菜单递归生成菜单树，各菜单按自身LegacyGroupID设置GroupID，不继承父节点。
        List<MenuDTO> roots = new ArrayList<>();
        int level = 2;
        int rootId = 0;
        for (var root : children.getOrDefault(0L, Collections.emptyList())) {
            if (!allowed.test(root)) {
                continue;
            }
            // 与C#一致：范围和版本通过后分配ID，权限不通过或目录被移除时仍占用该ID。
            rootId++;
            String groupId = root.getLegacyGroupId() == null ? "" : root.getLegacyGroupId().toString();
            var rootList = buildFrameMenuList(Collections.singletonList(root), children, allowed, hasPermission,
                    request, groupId, permissions, userPermissions, superUser);
            if (rootList.isEmpty()) {
                continue;
            }
            var dto = rootList.get(0);
            // 第六步：与C#一致，仅取第一个子菜单下的第一个孙菜单作为一级菜单入口。
            // 不检查Target、显示状态或URL有效性；不满足该结构时保留一级菜单原URL。
            if (dto.getChildMenuList() != null && !dto.getChildMenuList().isEmpty()) {
                var firstChild = dto.getChildMenuList().get(0);
                if (firstChild.getChildMenuList() != null && !firstChild.getChildMenuList().isEmpty()) {
                    level = 3;
                    String url = firstChild.getChildMenuList().get(0).getUrl();
                    // 与C#一致：只检查字面量&groupID=，不存在时直接追加，不改写已有参数。
                    if (!url.contains("&groupID=")) {
                        url += "&groupID=" + dto.getGroupId();
                    }
                    dto.setUrl(url);
                }
            }
            dto.setId(rootId);
            roots.add(dto);
        }
        // 第七步：组装响应；Level默认2，存在上述孙菜单入口时为3。
        var response = new GetSysMenuFrameResponse();
        response.setAppId(request.getAppId());
        response.setSiteId(request.getSiteId());
        response.setPlatformName(app.getAppName());
        response.setMenuList(roots);
        response.setLevel(level);
        return response;
    }

    private List<MenuDTO> buildFrameMenuList(List<SysMenu> siblings, Map<Long, List<SysMenu>> children,
                                            Predicate<SysMenu> allowed, Predicate<SysMenu> hasPermission,
                                            GetSysMenuFrameRequest request, String groupId,
                                            Map<Long, Permission> permissions,
                                            List<PermissionSimpleDTO> userPermissions, boolean superUser) {
        List<MenuDTO> result = new ArrayList<>();
        int id = 1;
        for (var source : siblings) {
            if (!allowed.test(source)) {
                continue;
            }
            int menuId = id++;
            // 隐藏菜单不进入Frame响应，其子菜单也不再递归处理。
            if (Integer.valueOf(1).equals(source.getHide())) {
                continue;
            }
            if (!hasPermission.test(source)) {
                continue; // 父级权限不通过时，不返回其子菜单。
            }
            var childSources = children.getOrDefault(source.getId(), Collections.emptyList());
            var childDtos = buildFrameMenuList(childSources, children, allowed, hasPermission,
                    request, "", permissions, userPermissions, superUser);
            // 与C#一致：原来有子节点的目录必须还有可见子节点才返回。
            if (!childSources.isEmpty() && childDtos.stream().noneMatch(dto -> Boolean.TRUE.equals(dto.getDisplay()))) {
                continue;
            }
            var dto = toFrameMenu(source, request, groupId, permissions, userPermissions, superUser);
            dto.setId(menuId);
            dto.setChildMenuList(childSources.isEmpty() ? null : childDtos);
            result.add(dto);
        }
        return result;
    }

    private boolean frameMenuInRange(SysMenu menu, GetSysMenuFrameRequest request) {
        if (menu.getRangeType() == null || menu.getRangeType() == 0
                || menu.getMallIdList() == null || menu.getMallIdList().isEmpty()) {
            return true;
        }
        long mallId = request.getMallId() == null ? 0L : request.getMallId();
        boolean contains = menu.getMallIdList().contains(mallId);
        return menu.getRangeType() == 1 ? !contains : menu.getRangeType() == 2 && contains;
    }

    /**
     * 统一匹配用户可用的菜单权限，供菜单过滤和PermissionName返回共用。
     */
    private List<Permission> getFrameMenuPermissions(SysMenu menu, Map<Long, Permission> permissions,
                                                    List<PermissionSimpleDTO> userPermissions, boolean superUser) {
        var siteIds = ListUtils.emptyIfNull(menu.getSiteIdList()).stream()
                .filter(Objects::nonNull).distinct().collect(Collectors.toList());
        Long siteId = siteIds.size() == 1 ? siteIds.get(0) : null;
        return ListUtils.emptyIfNull(menu.getPermissionIdList()).stream()
                .map(permissions::get)
                .filter(Objects::nonNull)
                // SysMenu使用权限ID关联配置；实际验权按C#的权限Name和菜单SiteID匹配。
                .filter(permission -> superUser || StringUtils.isBlank(permission.getName())
                        || userPermissions.stream().anyMatch(userPermission ->
                            Objects.equals(userPermission.getName(), permission.getName())
                            && (siteId == null || (siteId == 57L ? 1L : siteId) == userPermission.getSiteId())))
                .collect(Collectors.toList());
    }

    private String frameCrmVersion(Integer type) {
        if (Integer.valueOf(1).equals(type)) return "101";
        if (Integer.valueOf(3).equals(type)) return "102";
        if (Integer.valueOf(6).equals(type)) return "103";
        return "100";
    }

    /**
     * 统一转换返回字段和URL占位符；高亮参数仅在一级菜单入口赋值后追加。
     */
    private MenuDTO toFrameMenu(SysMenu source, GetSysMenuFrameRequest request,
                               String groupId, Map<Long, Permission> permissions, List<PermissionSimpleDTO> userPermissions,
                               boolean superUser) {
        var dto = new MenuDTO();
        dto.setTitle(StringUtils.defaultString(source.getName()));
        dto.setIcon(StringUtils.defaultString(source.getIcon()));
        if (StringUtils.isNotBlank(source.getChildUrl())) {
            dto.setNetChildUrlList(Arrays.asList(source.getChildUrl().replace("\n", "").split(",")));
        }
        dto.setDisplay(!Integer.valueOf(1).equals(source.getHide()));
        dto.setTarget(Integer.valueOf(2).equals(source.getTarget()) ? "_blank" : "_self");
        dto.setGroupId(source.getLegacyGroupId() == null ? "" : source.getLegacyGroupId().toString());
        var siteIds = ListUtils.emptyIfNull(source.getSiteIdList()).stream()
                .filter(Objects::nonNull).distinct().collect(Collectors.toList());
        Long siteId = siteIds.size() == 1 ? siteIds.get(0) : null;
        dto.setSiteId(siteId == null ? "" : String.valueOf(siteId == 57L ? 1L : siteId));
        dto.setPermissionName(getFrameMenuPermissions(source, permissions, userPermissions, superUser).stream()
                .map(Permission::getName).filter(StringUtils::isNotBlank).findFirst().orElse(""));
        String url = StringUtils.defaultString(source.getUrl());
        if (request.getMallId() != null) {
            url = url.replace("{mallID}", request.getMallId().toString());
        }
        if (request.getShopId() != null) {
            url = url.replace("{shopID}", request.getShopId().toString());
        }
        if (request.getGroupId() != null) {
            url = url.replace("{mgroupID}", request.getGroupId().toString());
        }
        if (request.getSubGroupId() != null) {
            url = url.replace("{subgroupID}", request.getSubGroupId().toString());
        }
        dto.setUrl(url);
        return dto;
    }

    /**
     * 获取商场crm类型
     */
    private Integer getCrmType(long mallId) {
        Integer crmType = null;
        try {
            var req = new GetMallCardSettingRequest();
            req.setMallId(mallId);
            var result = clientUserApi.getMallCardSetting(req);
            if (result.code == 1) {
                return result.data.getCrmType();
            }

        } catch (Exception ignored) {
        }
        return crmType;
    }

}
