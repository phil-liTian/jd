package com.jd.mallcoo.mp.user.pmsn;

import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysAppDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuPermissionDao;
import com.jd.mallcoo.mp.user.pmsn.core.service.FunctionPermissionService;
import com.jd.mallcoo.mp.user.pmsn.core.service.PermissionService;
import com.jd.mallcoo.mp.user.pojo.SysApp;
import com.jd.mallcoo.mp.user.pojo.SysMenu;
import com.jd.mallcoo.mp.user.pojo.SysMenuPermission;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;

import java.util.List;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.Mockito.*;

class FunctionPermissionServiceTest {
    private FunctionPermissionService service;
    private PermissionService permissions;
    private SysAppDao apps;
    private SysMenuDao menus;
    private SysMenuPermissionDao menuPermissions;

    @BeforeEach
    void setUp() throws Exception {
        service = new FunctionPermissionService();
        permissions = mock(PermissionService.class);
        apps = mock(SysAppDao.class);
        menus = mock(SysMenuDao.class);
        menuPermissions = mock(SysMenuPermissionDao.class);
        inject("permissionService", permissions);
        inject("sysAppDao", apps);
        inject("sysMenuDao", menus);
        inject("sysMenuPermissionDao", menuPermissions);
    }

    @Test
    void noPermissionsReturnsEmptyTreeWhenAllMenusRequirePermissions() {
        when(apps.getSysAppList()).thenReturn(List.of(app(1)));
        when(menus.getSysMenuListByAppIds(anyList())).thenReturn(List.of(menu(1L, 0L, 1)));
        when(menuPermissions.getByMenuIds(anyList())).thenReturn(List.of(point(1L, 11L, null)));
        when(permissions.getCurrentPermission()).thenReturn(List.of());
        assertTrue(service.getMenuPermissionTree().isEmpty());
        when(permissions.getCurrentPermission()).thenReturn(null);
        assertTrue(service.getMenuPermissionTree().isEmpty());
    }

    @Test
    void menusWithoutConfiguredPermissionsAreVisibleEvenWithoutUserPermissions() {
        when(apps.getSysAppList()).thenReturn(List.of(app(1), app(2)));
        when(menus.getSysMenuListByAppIds(anyList())).thenReturn(List.of(
                menu(1L, 0L, 1), menu(2L, 1L, 1), menu(3L, 1L, 1), menu(4L, 0L, 2)));
        when(menuPermissions.getByMenuIds(anyList())).thenReturn(List.of(point(3L, 11L, null)));

        when(permissions.getCurrentPermission()).thenReturn(List.of());
        assertDefaultMenusVisible();
        when(permissions.getCurrentPermission()).thenReturn(null);
        assertDefaultMenusVisible();
        grant(99L);
        assertDefaultMenusVisible();
    }

    private void assertDefaultMenusVisible() {
        var tree = service.getMenuPermissionTree();
        assertEquals(2, tree.size());
        var roots = tree.get(0).getMenuList();
        assertEquals(1, roots.size());
        assertEquals("m_1", roots.get(0).getMenuId());
        var children = roots.get(0).getMenuList();
        assertEquals(1, children.size());
        assertEquals("m_2", children.get(0).getMenuId());
        assertNull(children.get(0).getRelatedPermissionIdList());
        assertEquals("m_4", tree.get(1).getMenuList().get(0).getMenuId());
    }

    @Test
    void hiddenMenusWithoutPermissionsRemainHidden() {
        when(permissions.getCurrentPermission()).thenReturn(List.of());
        when(apps.getSysAppList()).thenReturn(List.of(app(1)));
        var hidden = menu(1L, 0L, 1);
        hidden.setHide(1);
        when(menus.getSysMenuListByAppIds(anyList())).thenReturn(List.of(hidden, menu(2L, 1L, 1)));
        when(menuPermissions.getByMenuIds(anyList())).thenReturn(List.of());
        assertTrue(service.getMenuPermissionTree().isEmpty());
    }

    @Test
    void filtersPermissionsAndPrunesEmptyMenusAndAppsWhileKeepingMenuAncestors() {
        grant(11L);
        when(apps.getSysAppList()).thenReturn(List.of(app(1), app(2)));
        when(menus.getSysMenuListByAppIds(anyList())).thenReturn(List.of(
                menu(1L, 0L, 1), menu(2L, 1L, 1), menu(3L, 1L, 1), menu(4L, 0L, 2)));
        when(menuPermissions.getByMenuIds(anyList())).thenReturn(List.of(
                point(2L, 11L, null), point(2L, 12L, null),
                point(3L, 12L, null), point(4L, 12L, null)));

        var tree = service.getMenuPermissionTree();

        assertEquals(1, tree.size());
        assertEquals("app_1", tree.get(0).getAppId());
        var roots = tree.get(0).getMenuList();
        assertEquals(1, roots.size());
        assertEquals("m_1", roots.get(0).getMenuId());
        var children = roots.get(0).getMenuList();
        assertEquals(1, children.size());
        assertEquals("m_2", children.get(0).getMenuId());
        var points = children.get(0).getRelatedPermissionIdList();
        assertEquals(1, points.size());
        assertEquals(11L, points.get(0).getPermissionId());
    }

    @Test
    void keepsGrantedChildWithoutReturningDeniedParentOrItsLinkedPath() {
        grant(11L);
        when(apps.getSysAppList()).thenReturn(List.of(app(1)));
        when(menus.getSysMenuListByAppIds(anyList())).thenReturn(List.of(menu(1L, 0L, 1), menu(2L, 0L, 1)));
        var deniedGroup = point(1L, 10L, null);
        deniedGroup.setIsGroup(1);
        when(menuPermissions.getByMenuIds(anyList())).thenReturn(List.of(
                deniedGroup, point(1L, 11L, 10L), point(2L, 11L, null)));

        var tree = service.getMenuPermissionTree().get(0).getMenuList();

        assertEquals(2, tree.size());
        var first = tree.get(0).getRelatedPermissionIdList();
        assertEquals(1, first.size());
        assertEquals(11L, first.get(0).getPermissionId());
        assertEquals("App1 > Menu2 > Permission11", first.get(0).getMenuPath());
        assertEquals("App1 > Menu1 > Permission11", tree.get(1).getRelatedPermissionIdList().get(0).getMenuPath());
    }

    @Test
    void unrelatedPermissionsDoNotExposeAnyApps() {
        grant(99L);
        when(apps.getSysAppList()).thenReturn(List.of(app(1)));
        when(menus.getSysMenuListByAppIds(anyList())).thenReturn(List.of(menu(1L, 0L, 1)));
        when(menuPermissions.getByMenuIds(anyList())).thenReturn(List.of(point(1L, 11L, null)));
        assertTrue(service.getMenuPermissionTree().isEmpty());
    }

    private void grant(long id) {
        var permission = new PermissionSimpleDTO();
        permission.setId(id);
        when(permissions.getCurrentPermission()).thenReturn(List.of(permission));
    }

    private SysApp app(int id) {
        var app = new SysApp();
        app.setAppId(id);
        app.setAppName("App" + id);
        return app;
    }

    private SysMenu menu(long id, long parentId, int appId) {
        var menu = new SysMenu();
        menu.setId(id);
        menu.setParentId(parentId);
        menu.setAppId(appId);
        menu.setName("Menu" + id);
        return menu;
    }

    private SysMenuPermission point(long menuId, long id, Long parentId) {
        var point = new SysMenuPermission();
        point.setMenuId(menuId);
        point.setRelatedPermissionId(id);
        point.setParentId(parentId);
        point.setPermissionName("Permission" + id);
        return point;
    }

    private void inject(String name, Object value) throws Exception {
        var field = FunctionPermissionService.class.getDeclaredField(name);
        field.setAccessible(true);
        field.set(service, value);
    }
}
