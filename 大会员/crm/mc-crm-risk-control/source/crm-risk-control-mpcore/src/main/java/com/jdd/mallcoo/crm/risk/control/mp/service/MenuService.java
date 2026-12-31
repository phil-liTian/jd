package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.fasterxml.jackson.databind.JsonNode;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.AuthHelper;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.Menu;
import com.jdd.mallcoo.crm.risk.control.mp.domain.MenuData;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.MenuMapping;
import com.jdd.mallcoo.risk.control.mp.contract.request.MenuQueryRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.MenuDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.io.ClassPathResource;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.FileCopyUtils;

import javax.annotation.PostConstruct;
import java.io.IOException;
import java.util.*;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
@Service
public class MenuService {

    @Value("${crmrisk.site.url}")
    private String currentSiteUrl;

    @Value("${crm.site.url}")
    private String crmSiteUrl;

    @Autowired
    private AuthApiClientProxy authApiClientProxy;

    /**
     * 站点id和对应的url映射
     */
    private static final Map<Integer, String> SITE_HOST_MAP = new HashMap<>();

    private static final String MENU_FILE_PATH = "static/menu.json";
    private static final String GROUP_ID = "groupId";
    private static final String PROJECT_ID = "projectId";
    private static final Integer CRM_SITE_ID = 23;

    @PostConstruct
    private void initSiteHostMap() {
        SITE_HOST_MAP.put(1, formatUrl(currentSiteUrl));
        SITE_HOST_MAP.put(CRM_SITE_ID, formatUrl(crmSiteUrl));
    }

    public MenuDTO getMenu(MenuQueryRequest request, String mpSession) throws IOException {
        // 获取菜单
        String json = readMenuJson();
        Menu menu = getMenu(json, request.getSiteId(), request.getAppId());

        // 过滤菜单
        menuFilter(menu, mpSession);

        // 填充菜单
        rebuildMenu(menu, request.getGroupId(), request.getProjectId());

        MenuDTO menuDTO = MenuMapping.INSTANCE.toMenuDTOList(menu);
        return menuDTO;
    }

    private String formatUrl(String url) {
        int index = url.lastIndexOf('/');
        if (index == url.length() - 1) {
            return url;
        }

        return url + "/";
    }

    private void menuFilter(Menu menu, String mpSession) {
        if (menu == null || CollectionUtils.isEmpty(menu.getMenuList())) {
            return;
        }

        List<PermissionSimpleDTO> permissions = getPermissions(mpSession);
        menuFilterCore(menu.getMenuList(), permissions);
    }

    private void menuFilterCore(List<MenuData> menuList, List<PermissionSimpleDTO> permissions) {
        if (CollectionUtils.isEmpty(menuList)) {
            return;
        }

        Iterator<MenuData> iterator = menuList.iterator();
        while (iterator.hasNext()) {
            MenuData menuData = iterator.next();

            // 若配置不显示，则移除
            if (!menuData.isDisplay()) {
                iterator.remove();
                continue;
            }

            if (CollectionUtils.isEmpty(menuData.getChilds())) {
                // 若用户没有当前菜单的权限，则移除
                if (!hasPermission(permissions, menuData)) {
                    iterator.remove();
                }
            } else {
                menuFilterCore(menuData.getChilds(), permissions);
            }
        }
    }

    private List<PermissionSimpleDTO> getPermissions(String mpSession) {
        JsonNode jsonNode = AuthHelper.parseSession(mpSession);
        String token = Optional.ofNullable(jsonNode).map(p -> p.get("Token")).filter(p -> p != null).map(p -> p.asText()).orElse(null);
        if (StringUtils.isBlank(token)) {
            return new ArrayList<>();
        }

        List<PermissionSimpleDTO> permissions = authApiClientProxy.getPermissionByToken(token);
        permissions = Optional.ofNullable(permissions).orElse(new ArrayList<>());

        return permissions;
    }

    private void rebuildMenu(Menu menu, Long groupId, Long projectId) {
        if (menu == null || CollectionUtils.isEmpty(menu.getMenuList())) {
            return;
        }

        Map<String, Object> map = new HashMap<>();
        map.put(GROUP_ID, groupId);
        map.put(PROJECT_ID, projectId);

        rebuildMenuCore(menu.getMenuList(), map);
    }

    private void rebuildMenuCore(List<MenuData> menuList, Map<String, Object> map) {
        if (CollectionUtils.isEmpty(menuList)) {
            return;
        }

        for (MenuData menuData : menuList) {
            if (CollectionUtils.isEmpty(menuData.getChilds())) {
                menuData.setGroupId((Long) map.get(GROUP_ID));
                String url = SITE_HOST_MAP.get(menuData.getSiteId()) + stringFormat(menuData.getUrl(), map);
                menuData.setUrl(url);
            } else {
                menuData.setGroupId((Long) map.get(GROUP_ID));
                rebuildMenuCore(menuData.getChilds(), map);
            }
        }
    }

    /**
     * 判断用户是否有该菜单的权限
     *
     * @param permissions 权限列表
     * @param menuData    菜单
     * @return
     */
    private boolean hasPermission(List<PermissionSimpleDTO> permissions, MenuData menuData) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        boolean innerSupperUser = currentUser.getUserType().equals(CMSUserType.InnerUser.getCode()) && currentUser.getRoleIdList().contains(1L);
        return innerSupperUser ||
                permissions.stream().anyMatch(t -> t.getSiteId() == menuData.getSiteId() && t.getName().equals(menuData.getPermissionName()));
    }

    /**
     * 查询菜单
     *
     * @param json   菜单json字符串
     * @param siteId 站点id
     * @param appId  应用id
     * @return
     */
    private Menu getMenu(String json, Integer siteId, Integer appId) {
        if (StringUtils.isBlank(json)) {
            return null;
        }

        List<Menu> menus = JsonUtil.json2List(json, Menu.class);
        Menu menu = menus.stream()
                .filter(t -> t.getSiteId().equals(siteId) && t.getAppId().equals(appId))
                .findFirst().orElse(null);
        return menu;
    }

    private String readMenuJson() throws IOException {
        ClassPathResource resource = new ClassPathResource(MENU_FILE_PATH);
        byte[] bytes = FileCopyUtils.copyToByteArray(resource.getInputStream());
        return new String(bytes);
    }

    /**
     * 格式化字符串 字符串中使用{key}表示占位符
     *
     * @param sourStr 需要匹配的字符串
     * @param param   参数集
     * @return
     */
    private String stringFormat(String sourStr, Map<String, Object> param) {
        String tagerStr = sourStr;
        if (param == null) {
            return tagerStr;
        }
        try {
            Pattern pattern = Pattern.compile("\\{(.*?)\\}");
            Matcher matcher = pattern.matcher(tagerStr);
            while (matcher.find()) {
                String key = matcher.group();
                String keyclone = key.substring(1, key.length() - 1).trim();
                Object value = param.get(keyclone);
                if (value != null) {
                    tagerStr = tagerStr.replace(key, value.toString());
                }
            }
        } catch (Exception e) {
            return null;
        }
        return tagerStr;
    }
}
