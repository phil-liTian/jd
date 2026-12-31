package com.jd.mallcoo.mp.user.pmsn;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.GetSysMenuFrameRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jd.mallcoo.mp.user.pmsn.core.dao.PermissionDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysAppDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuDao;
import com.jd.mallcoo.mp.user.pmsn.core.service.SysMenuFrameService;
import com.jd.mallcoo.mp.user.pmsn.core.service.PermissionService;
import com.jd.mallcoo.mp.user.pmsn.web.advices.ResponseControllerAdvice;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.pojo.SysApp;
import com.jd.mallcoo.mp.user.pojo.SysMenu;
import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;

import java.lang.reflect.Field;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashSet;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.Mockito.*;

class SysMenuFrameTest {
    private SysMenuFrameService service;
    private SysAppDao apps;
    private SysMenuDao menus;
    private PermissionDao permissions;
    private PermissionService permissionService;
    private GetSysMenuFrameRequest request;
    private CMSUserDTO user;

    @BeforeEach
    void setUp() throws Exception {
        service = new SysMenuFrameService();
        menus = mock(SysMenuDao.class);
        permissions = mock(PermissionDao.class);
        permissionService = mock(PermissionService.class);
        apps = mock(SysAppDao.class);
        inject("sysMenuDao", menus);
        inject("sysAppDao", apps);
        inject("permissionDao", permissions);
        inject("permissionService", permissionService);
        var app = new SysApp();
        app.setStatus(1);
        app.setAppName("标准版商场层");
        when(apps.getSysAppByAppId(5)).thenReturn(app);
        when(permissions.getPermissionList(anyList())).thenReturn(Collections.emptyList());
        when(permissionService.getCurrentPermission()).thenReturn(Collections.emptyList());
        request = new GetSysMenuFrameRequest();
        request.setAppId(5);
        request.setSiteId(1);
        request.setGroupId(456L);
        user = new CMSUserDTO();
        user.setId(10L);
        user.setUserType(2);
        user.setRoleIdList(Collections.singletonList(2L));
        var context = new AuthContext();
        context.CMSUser = user;
        AuthContextUtil.setContext(context);
    }

    @AfterEach
    void clearContext() {
        AuthContextUtil.remove();
    }

    @Test
    void usesEachMenusOwnLegacyGroupAndFirstVisibleGrandchild() {
        var root = menu(100L, 0L, 1, "");
        root.setLegacyGroupId(4);
        var folder = menu(200L, 100L, 1, "");
        var denied = menu(300L, 200L, 1, "https://example/Denied");
        denied.setPermissionIdList(Collections.singletonList(99L));
        var hidden = menu(301L, 200L, 2, "https://example/Edit");
        hidden.setHide(1);
        var page = menu(302L, 200L, 3, "https://example/List?mgroupID={mgroupID}&groupID=9#tab");
        page.setLegacyGroupId(9);
        var source = Arrays.asList(page, denied, root, hidden, folder);
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(source);
        var response = service.getSysMenuFrame(request);
        var top = response.getMenuList().get(0);
        assertEquals(3, response.getLevel());
        assertEquals("https://example/List?mgroupID=456&groupID=9#tab", top.getUrl());
        var children = top.getChildMenuList().get(0).getChildMenuList();
        assertEquals(1, children.size());
        assertTrue(children.get(0).getDisplay());
        assertEquals(3, children.get(0).getId());
        assertEquals("https://example/List?mgroupID=456&groupID=9#tab", children.get(0).getUrl());
        assertEquals("4", top.getGroupId());
        assertEquals("", top.getChildMenuList().get(0).getGroupId());
        assertEquals("9", children.get(0).getGroupId());
        assertNull(children.get(0).getChildMenuList());
        assertEquals("https://example/List?mgroupID={mgroupID}&groupID=9#tab", page.getUrl());
    }

    @Test
    void excludesHiddenRootsAndHiddenDirectoriesWithVisibleChildren() {
        var hiddenRoot = menu(100L, 0L, 1, "");
        hiddenRoot.setHide(1);
        var hiddenRootChild = menu(101L, 100L, 1, "https://example/RootChild");
        var visibleRoot = menu(200L, 0L, 2, "");
        var hiddenFolder = menu(201L, 200L, 1, "");
        hiddenFolder.setHide(1);
        var hiddenFolderChild = menu(202L, 201L, 1, "https://example/FolderChild");
        var visiblePage = menu(203L, 200L, 2, "https://example/Visible");
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Arrays.asList(
                hiddenRoot, hiddenRootChild, visibleRoot, hiddenFolder, hiddenFolderChild, visiblePage));
        var roots = service.getSysMenuFrame(request).getMenuList();
        assertEquals(1, roots.size());
        assertEquals("Menu200", roots.get(0).getTitle());
        assertEquals(1, roots.get(0).getChildMenuList().size());
        assertEquals("Menu203", roots.get(0).getChildMenuList().get(0).getTitle());
    }

    @Test
    void cSharpEntryAppendsLiteralGroupOnlyToRootWithoutNormalizingUrl() {
        var urls = Arrays.asList("https://example/List", "https://example/List?groupID=9",
                "https://example/List?x=1&groupID=9", "https://example/List?x=1&GroupID=9#tab",
                "https://example/List?x=1&%67roupID=9#tab", "#tab", "javascript:void(0)", "");
        var expected = Arrays.asList("https://example/List&groupID=0",
                "https://example/List?groupID=9&groupID=0", "https://example/List?x=1&groupID=9",
                "https://example/List?x=1&GroupID=9#tab&groupID=0",
                "https://example/List?x=1&%67roupID=9#tab&groupID=0",
                "#tab&groupID=0", "javascript:void(0)&groupID=0", "&groupID=0");
        for (int i = 0; i < urls.size(); i++) {
            var root = menu(100L, 0L, 1, "https://example/Home");
            root.setLegacyGroupId(0);
            var child = menu(200L, 100L, 1, "");
            var page = menu(300L, 200L, 1, urls.get(i));
            when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Arrays.asList(root, child, page));
            var dto = service.getSysMenuFrame(request).getMenuList().get(0);
            assertEquals(expected.get(i), dto.getUrl());
            assertEquals(urls.get(i), dto.getChildMenuList().get(0).getChildMenuList().get(0).getUrl());
        }
    }

    @Test
    void legacyGroupUsesTheSameRulesForEveryApp() {
        for (int appId : Arrays.asList(5, 8)) {
            request.setAppId(appId);
            var app = new SysApp();
            app.setStatus(1);
            when(apps.getSysAppByAppId(appId)).thenReturn(app);
            var root = menu(100L, 0L, 1, "https://example/List");
            when(menus.getSysMenuListByAppId((long) appId, false))
                    .thenReturn(Collections.singletonList(root));
            var dto = service.getSysMenuFrame(request).getMenuList().get(0);
            assertEquals("", dto.getGroupId());
            assertEquals("https://example/List", dto.getUrl());
            root.setLegacyGroupId(4);
            dto = service.getSysMenuFrame(request).getMenuList().get(0);
            assertEquals("4", dto.getGroupId());
            assertEquals("https://example/List", dto.getUrl());
        }
    }

    @Test
    void deniedParentDoesNotPromoteAnAllowedChild() {
        var root = menu(100L, 0L, 1, "");
        root.setPermissionIdList(Collections.singletonList(99L));
        var page = menu(200L, 100L, 1, "https://example/List");
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Arrays.asList(root, page));
        assertTrue(service.getSysMenuFrame(request).getMenuList().isEmpty());
    }

    @Test
    void matchesPermissionByNameAndRemapsSite57() {
        var root = menu(100L, 0L, 1, "https://example/List");
        root.setLegacyGroupId(4);
        root.setSiteIdList(Collections.singletonList(57L));
        root.setPermissionIdList(Collections.singletonList(99L));
        var permission = new Permission();
        permission.setId(99L);
        permission.setName("ConfigManage");
        permission.setSiteId(1);
        var granted = new PermissionSimpleDTO();
        granted.setId(88L);
        granted.setName("ConfigManage");
        granted.setSiteId(1);
        when(permissions.getPermissionList(anyList())).thenReturn(Collections.singletonList(permission));
        when(permissionService.getCurrentPermission()).thenReturn(Collections.singletonList(granted));
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));
        var node = service.getSysMenuFrame(request).getMenuList().get(0);
        assertEquals("1", node.getSiteId());
        assertEquals("ConfigManage", node.getPermissionName());
        assertEquals("4", node.getGroupId());
        JsonNode json = new ObjectMapper().valueToTree(node);
        assertEquals("ConfigManage", json.get("PermissionName").asText());
        assertEquals("4", json.get("GroupID").asText());
    }

    @Test
    void innerSuperUserBypassesPermissionButNotRangeOrCrmRestrictions() {
        user.setUserType(1);
        user.setRoleIdList(Collections.singletonList(1L));
        var root = menu(100L, 0L, 1, "https://example/List");
        root.setLegacyGroupId(4);
        root.setPermissionIdList(Collections.singletonList(99L));
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));
        assertEquals(1, service.getSysMenuFrame(request).getMenuList().size());
        root.setRangeType(2);
        root.setMallIdList(Collections.singletonList(123L));
        assertTrue(service.getSysMenuFrame(request).getMenuList().isEmpty());
        root.setRangeType(0);
        root.setCrmType(Collections.singletonList(1));
        assertTrue(service.getSysMenuFrame(request).getMenuList().isEmpty());
        verify(permissionService, times(3)).getCurrentPermission();
    }

    @Test
    void preservesCSharpJsonFieldsAndNullLeafChildren() throws Exception {
        var root = menu(100L, 0L, 1, "https://example/List");
        root.setLegacyGroupId(0);
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));
        JsonNode json = new ObjectMapper().valueToTree(service.getSysMenuFrame(request));
        assertEquals(new HashSet<>(Arrays.asList("AppID", "SiteID", "PlatFromName", "MenuList", "Level")), keys(json));
        var node = json.get("MenuList").get(0);
        assertEquals(new HashSet<>(Arrays.asList("ID", "Title", "Icon", "PermissionName", "Url", "SiteID",
                "IsDisPlay", "Target", "GroupID", "NetChildUrlList", "ChildMenuList")), keys(node));
        assertEquals("", node.get("Icon").asText());
        assertFalse(node.has("icon"));
        assertTrue(node.get("NetChildUrlList").isNull());
        assertFalse(node.has("ChildUrl"));
        assertFalse(node.has("childUrl"));
        assertFalse(node.has("netChildUrlList"));
        assertTrue(node.get("ChildMenuList").isNull());
        assertEquals(2, json.get("Level").asInt());
    }

    @Test
    void returnsEachMenusOwnChildUrlUsingMenu2SplittingRules() {
        var root = menu(100L, 0L, 1, "");
        root.setChildUrl("/root/detail,/root/edit");
        var child = menu(200L, 100L, 1, "");
        child.setChildUrl("/folder/detail");
        var page = menu(300L, 200L, 1, "https://example/List");
        page.setChildUrl("/page/detail?mallID={mallID},\n/page/edit");
        var unconfigured = menu(301L, 200L, 2, "https://example/Other");
        when(menus.getSysMenuListByAppId(5L, false))
                .thenReturn(Arrays.asList(root, child, page, unconfigured));

        JsonNode json = new ObjectMapper().valueToTree(service.getSysMenuFrame(request));
        var rootJson = json.get("MenuList").get(0);
        var childJson = rootJson.get("ChildMenuList").get(0);
        var pages = childJson.get("ChildMenuList");
        var mapper = new ObjectMapper();
        assertEquals(mapper.valueToTree(Arrays.asList("/root/detail", "/root/edit")), rootJson.get("NetChildUrlList"));
        assertEquals(mapper.valueToTree(Collections.singletonList("/folder/detail")), childJson.get("NetChildUrlList"));
        assertEquals(mapper.valueToTree(Arrays.asList("/page/detail?mallID={mallID}", "/page/edit")),
                pages.get(0).get("NetChildUrlList"));
        assertTrue(pages.get(1).get("NetChildUrlList").isNull());
    }

    @Test
    void childUrlPreservesMenu2WhitespaceAndEmptyEntryBehavior() {
        var root = menu(100L, 0L, 1, "https://example/List");
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));
        root.setChildUrl(" /detail,,/edit,\n");
        assertEquals(Arrays.asList(" /detail", "", "/edit"),
                service.getSysMenuFrame(request).getMenuList().get(0).getNetChildUrlList());
        for (String value : Arrays.asList(null, "", " \n")) {
            root.setChildUrl(value);
            assertNull(service.getSysMenuFrame(request).getMenuList().get(0).getNetChildUrlList());
        }
    }

    @Test
    void returnsEachMenusOwnIconAtEveryLevel() {
        var root = menu(100L, 0L, 1, "");
        root.setIcon("icon-home");
        var child = menu(200L, 100L, 1, "");
        child.setIcon("icon-folder");
        var page = menu(300L, 200L, 1, "https://example/List");
        page.setIcon("icon-page");
        var unconfigured = menu(301L, 200L, 2, "https://example/Other");
        when(menus.getSysMenuListByAppId(5L, false))
                .thenReturn(Arrays.asList(root, child, page, unconfigured));

        JsonNode json = new ObjectMapper().valueToTree(service.getSysMenuFrame(request));
        var top = json.get("MenuList").get(0);
        var folder = top.get("ChildMenuList").get(0);
        var pages = folder.get("ChildMenuList");
        assertEquals("icon-home", top.get("Icon").asText());
        assertEquals("icon-folder", folder.get("Icon").asText());
        assertEquals("icon-page", pages.get(0).get("Icon").asText());
        assertEquals("", pages.get(1).get("Icon").asText());
    }

    @Test
    void blankTargetDefaultsToSelfAndExplicitBlankLinkKeepsItsEntry() {
        var root = menu(100L, 0L, 1, "https://example/Home");
        root.setLegacyGroupId(4);
        root.setTarget(2);
        var child = menu(200L, 100L, 1, "https://example/List");
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Arrays.asList(root, child));
        var node = service.getSysMenuFrame(request).getMenuList().get(0);
        assertEquals("_blank", node.getTarget());
        assertEquals("https://example/Home", node.getUrl());
        assertEquals("_self", node.getChildMenuList().get(0).getTarget());
    }

    @Test
    void successEnvelopeUsesCSharpMDEWithoutDoubleWrapping() {
        var root = menu(100L, 0L, 1, "https://example/List");
        root.setLegacyGroupId(0);
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));
        var payload = service.getSysMenuFrame(request);
        var envelope = new ResponseControllerAdvice().beforeBodyWrite(payload, null, null, null, null, null);
        JsonNode json = new ObjectMapper().valueToTree(envelope);
        assertEquals(new HashSet<>(Arrays.asList("m", "d", "e")), keys(json));
        assertEquals(1, json.get("m").asInt());
        assertEquals("成功", json.get("e").asText());
        assertEquals("0", json.get("d").get("MenuList").get(0).get("GroupID").asText());
    }

    @Test
    void sortsEachParentGroupByRankWithStableTiesAndNullsLast() {
        var laterRoot = menu(100L, 0L, 20, "");
        laterRoot.setLegacyGroupId(4);
        var firstRoot = menu(200L, 0L, 10, "https://example/Root");
        firstRoot.setLegacyGroupId(5);
        firstRoot.setParentId(null);
        var nullRank = menu(300L, 100L, 0, "https://example/Null");
        nullRank.setRank(null);
        var tiedLater = menu(302L, 100L, 2, "https://example/TiedLater");
        var tiedFirst = menu(301L, 100L, 2, "https://example/TiedFirst");
        var folder = menu(400L, 100L, 1, "");
        var laterPage = menu(500L, 400L, 9, "https://example/Later");
        var firstPage = menu(501L, 400L, 3, "https://example/First");
        var source = Arrays.asList(nullRank, laterPage, laterRoot, tiedLater,
                firstPage, firstRoot, tiedFirst, folder);
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(source);

        var roots = service.getSysMenuFrame(request).getMenuList();

        assertEquals(Arrays.asList("Menu200", "Menu100"), roots.stream()
                .map(item -> item.getTitle()).collect(java.util.stream.Collectors.toList()));
        var siblings = roots.get(1).getChildMenuList();
        assertEquals(Arrays.asList("Menu400", "Menu301", "Menu302", "Menu300"), siblings.stream()
                .map(item -> item.getTitle()).collect(java.util.stream.Collectors.toList()));
        assertEquals("Menu501", siblings.get(0).getChildMenuList().get(0).getTitle());
        assertEquals("Menu500", siblings.get(0).getChildMenuList().get(1).getTitle());
        assertEquals("https://example/First&groupID=4", roots.get(1).getUrl());
        assertEquals(nullRank, source.get(0));
        verify(menus).getSysMenuListByAppId(5L, false);
        verify(menus, never()).getSysMenuListByAppId(5L);
    }

    @Test
    void cSharpEntryKeepsRootWhenOnlySecondChildHasGrandchildren() {
        var root = menu(100L, 0L, 1, "https://example/Home");
        root.setLegacyGroupId(4);
        var first = menu(200L, 100L, 1, "https://example/First");
        var second = menu(201L, 100L, 2, "");
        var grandchild = menu(300L, 201L, 1, "https://example/Grandchild");
        when(menus.getSysMenuListByAppId(5L, false))
                .thenReturn(Arrays.asList(root, first, second, grandchild));

        var response = service.getSysMenuFrame(request);

        assertEquals(2, response.getLevel());
        assertEquals("https://example/Home", response.getMenuList().get(0).getUrl());
    }

    @Test
    void cSharpEntryOverridesBlankTargetWithFirstGrandchildWithoutSearchingDeeper() {
        var root = menu(100L, 0L, 1, "https://example/Home");
        root.setLegacyGroupId(4);
        root.setTarget(2);
        var child = menu(200L, 100L, 1, "");
        var grandchild = menu(300L, 200L, 1, "https://example/Grandchild");
        var deeper = menu(400L, 300L, 1, "https://example/Deeper");
        when(menus.getSysMenuListByAppId(5L, false))
                .thenReturn(Arrays.asList(root, child, grandchild, deeper));

        var response = service.getSysMenuFrame(request);
        var dto = response.getMenuList().get(0);

        assertEquals(3, response.getLevel());
        assertEquals("_blank", dto.getTarget());
        assertEquals("https://example/Grandchild&groupID=4", dto.getUrl());
    }

    @Test
    void frameMenuIgnoresMaintenanceConfiguration() {
        var root = menu(100L, 0L, 1, "https://example/List");
        root.setLegacyGroupId(4);
        root.setMaintControl(1);
        root.setProdCode("CRM");
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));

        var response = service.getSysMenuFrame(request);

        assertEquals(1, response.getMenuList().size());
    }

    @Test
    void cSharpPermissionRequiresNameAndMenuSiteEvenWhenIdsMatch() {
        var root = menu(100L, 0L, 1, "https://example/List");
        root.setPermissionIdList(Collections.singletonList(99L));
        root.setSiteIdList(Collections.singletonList(1L));
        var configured = new Permission();
        configured.setId(99L);
        configured.setName("ConfigManage");
        var granted = new PermissionSimpleDTO();
        granted.setId(99L);
        granted.setName("OtherPermission");
        granted.setSiteId(1);
        when(permissions.getPermissionList(anyList())).thenReturn(Collections.singletonList(configured));
        when(permissionService.getCurrentPermission()).thenReturn(Collections.singletonList(granted));
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));
        assertTrue(service.getSysMenuFrame(request).getMenuList().isEmpty());
        granted.setName("ConfigManage");
        granted.setSiteId(2);
        assertTrue(service.getSysMenuFrame(request).getMenuList().isEmpty());
        root.setSiteIdList(Collections.emptyList());
        assertEquals(1, service.getSysMenuFrame(request).getMenuList().size());
    }

    @Test
    void cSharpIdsKeepPermissionAndEmptyDirectoryGapsButNotVersionOrRangeGaps() {
        var denied = menu(100L, 0L, 1, "https://example/Denied");
        denied.setPermissionIdList(Collections.singletonList(99L));
        var versionFiltered = menu(200L, 0L, 2, "https://example/Version");
        versionFiltered.setCrmType(Collections.singletonList(1));
        var rangeFiltered = menu(300L, 0L, 3, "https://example/Range");
        rangeFiltered.setRangeType(2);
        rangeFiltered.setMallIdList(Collections.singletonList(123L));
        var folder = menu(400L, 0L, 4, "");
        var hidden = menu(401L, 400L, 1, "https://example/Hidden");
        hidden.setHide(1);
        var visible = menu(500L, 0L, 5, "https://example/Visible");
        when(menus.getSysMenuListByAppId(5L, false))
                .thenReturn(Arrays.asList(denied, versionFiltered, rangeFiltered, folder, hidden, visible));
        var roots = service.getSysMenuFrame(request).getMenuList();
        assertEquals(1, roots.size());
        assertEquals(3, roots.get(0).getId());
    }

    @Test
    void cSharpVersionUsesSpecialVersionForBlankRequestAndExactVersionOtherwise() {
        var special = menu(100L, 0L, 1, "https://example/Special");
        special.setCrmType(Collections.singletonList(0));
        var standard = menu(200L, 0L, 2, "https://example/Standard");
        standard.setCrmType(Collections.singletonList(1));
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Arrays.asList(special, standard));
        request.setVersion(" ");
        assertEquals("Menu100", service.getSysMenuFrame(request).getMenuList().get(0).getTitle());
        request.setVersion("101");
        assertEquals("Menu200", service.getSysMenuFrame(request).getMenuList().get(0).getTitle());
    }

    @Test
    void cSharpConversionPreservesConfiguredUrlAndNullPlaceholders() {
        var root = menu(100L, 0L, 1,
                "https://mp.mallcoo.cn/List?mall={mallID}&shop={shopID}&group={mgroupID}&sub={subgroupID}&amp;x=1");
        root.setLegacyGroupId(4);
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));
        request.setMallId(null);
        request.setShopId(null);
        request.setGroupId(null);
        request.setSubGroupId(null);
        assertEquals(root.getUrl(), service.getSysMenuFrame(request).getMenuList().get(0).getUrl());
        request.setGroupId(456L);
        assertEquals(root.getUrl().replace("{mgroupID}", "456"),
                service.getSysMenuFrame(request).getMenuList().get(0).getUrl());
    }

    @Test
    void cSharpRequestDefaultsNumericFieldsToZeroAndAllowsSiteZero() throws Exception {
        var defaults = new ObjectMapper().readValue("{}", GetSysMenuFrameRequest.class);
        assertEquals(0, defaults.getAppId());
        assertEquals(0, defaults.getSiteId());
        assertEquals(0L, defaults.getGroupId());
        assertEquals(0L, defaults.getSubGroupId());
        assertEquals(0L, defaults.getMallId());
        assertEquals(0L, defaults.getShopId());
        defaults.setAppId(5);
        var root = menu(100L, 0L, 1, "https://example/List?group={mgroupID}");
        when(menus.getSysMenuListByAppId(5L, false)).thenReturn(Collections.singletonList(root));
        var response = service.getSysMenuFrame(defaults);
        assertEquals(0, response.getSiteId());
        assertEquals("https://example/List?group=0", response.getMenuList().get(0).getUrl());
    }

    private SysMenu menu(long id, long parent, int rank, String url) {
        var result = new SysMenu();
        result.setId(id);
        result.setParentId(parent);
        result.setRank(rank);
        result.setName("Menu" + id);
        result.setUrl(url);
        return result;
    }

    private HashSet<String> keys(JsonNode node) {
        var keys = new HashSet<String>();
        node.fieldNames().forEachRemaining(keys::add);
        return keys;
    }

    private void inject(String name, Object value) throws Exception {
        Field field = SysMenuFrameService.class.getDeclaredField(name);
        field.setAccessible(true);
        field.set(service, value);
    }
}
