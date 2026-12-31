package com.jd.mallcoo.mp.user.pmsn;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.UpdateSysMenuLegacyGroupIdRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SysMenuDTO;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuDao;
import com.jd.mallcoo.mp.user.pmsn.core.service.SysMenuLegacyGroupService;
import com.jd.mallcoo.mp.user.pojo.SysMenu;
import com.mongodb.client.result.UpdateResult;
import org.bson.Document;
import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;

import java.lang.reflect.Field;
import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.HashSet;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

class SysMenuLegacyGroupTest {

    @AfterEach
    void tearDown() {
        AuthContextUtil.remove();
    }

    @Test
    void updatesOnlyLegacyGroupAndAuditFieldsForActiveMenuAndAcceptsUnchangedValue() throws Exception {
        var mongo = mock(MongoTemplate.class);
        var dao = new SysMenuDao();
        inject(dao, "mongoTemplate", mongo);
        when(mongo.updateFirst(any(Query.class), any(Update.class), eq(SysMenu.class)))
                .thenReturn(UpdateResult.acknowledged(1, 0L, null));

        assertTrue(dao.updateLegacyGroupId(1001L, 0, "管理员", 7L));

        var query = ArgumentCaptor.forClass(Query.class);
        var update = ArgumentCaptor.forClass(Update.class);
        verify(mongo).updateFirst(query.capture(), update.capture(), eq(SysMenu.class));
        assertEquals(new Document("_id", 1001L).append("Status", 1), query.getValue().getQueryObject());
        Document changes = update.getValue().getUpdateObject();
        assertEquals(new HashSet<>(Arrays.asList("$set")), changes.keySet());
        Document fields = (Document) changes.get("$set");
        assertEquals(new HashSet<>(Arrays.asList("LegacyGroupID", "Updator", "UpdatorID", "UpdateTime")),
                fields.keySet());
        assertEquals(0, fields.get("LegacyGroupID"));
        assertEquals("管理员", fields.get("Updator"));
        assertEquals(7L, fields.get("UpdatorID"));
        assertTrue(fields.get("UpdateTime") instanceof LocalDateTime);
        verifyNoMoreInteractions(mongo);
    }

    @Test
    void reportsMissingOrDeletedMenuWithoutInserting() throws Exception {
        var mongo = mock(MongoTemplate.class);
        var dao = new SysMenuDao();
        inject(dao, "mongoTemplate", mongo);
        when(mongo.updateFirst(any(Query.class), any(Update.class), eq(SysMenu.class)))
                .thenReturn(UpdateResult.acknowledged(0, 0L, null));

        assertFalse(dao.updateLegacyGroupId(1001L, 4, "管理员", 7L));
        verify(mongo).updateFirst(any(Query.class), any(Update.class), eq(SysMenu.class));
        verifyNoMoreInteractions(mongo);
    }

    @Test
    void savesZeroGroupWithCurrentUserAudit() throws Exception {
        var menus = mock(SysMenuDao.class);
        var service = service(menus);
        when(menus.updateLegacyGroupId(1001L, 0, "管理员", 7L)).thenReturn(true);

        assertTrue(service.updateLegacyGroupId(request(0)));
        verify(menus).updateLegacyGroupId(1001L, 0, "管理员", 7L);
        verifyNoMoreInteractions(menus);
    }

    @Test
    void serviceDoesNotReportSuccessForMissingMenu() throws Exception {
        var menus = mock(SysMenuDao.class);
        var service = service(menus);

        var error = assertThrows(BizException.class, () -> service.updateLegacyGroupId(request(4)));
        assertEquals("菜单不存在或已删除", error.getMessage());
    }

    @Test
    void requestAndMenuDetailExposeLegacyGroupAsNumber() throws Exception {
        var mapper = new ObjectMapper();
        var request = mapper.readValue("{\"id\":1001,\"legacyGroupId\":0}", UpdateSysMenuLegacyGroupIdRequest.class);
        assertEquals(1001L, request.getId());
        assertEquals(0, request.getLegacyGroupId());
        var dto = new SysMenuDTO();
        dto.setLegacyGroupId(request.getLegacyGroupId());
        assertEquals(0, mapper.valueToTree(dto).get("legacyGroupId").intValue());
    }

    private SysMenuLegacyGroupService service(SysMenuDao menus) throws Exception {
        var user = new CMSUserDTO();
        user.setId(7L);
        user.setName("管理员");
        var context = new AuthContext();
        context.CMSUser = user;
        AuthContextUtil.setContext(context);
        var service = new SysMenuLegacyGroupService();
        inject(service, "sysMenuDao", menus);
        return service;
    }

    private UpdateSysMenuLegacyGroupIdRequest request(int groupId) {
        var request = new UpdateSysMenuLegacyGroupIdRequest();
        request.setId(1001L);
        request.setLegacyGroupId(groupId);
        return request;
    }

    private void inject(Object target, String name, Object value) throws Exception {
        Field field = target.getClass().getDeclaredField(name);
        field.setAccessible(true);
        field.set(target, value);
    }
}
