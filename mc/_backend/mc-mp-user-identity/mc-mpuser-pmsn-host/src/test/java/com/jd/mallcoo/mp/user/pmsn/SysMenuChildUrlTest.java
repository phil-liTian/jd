package com.jd.mallcoo.mp.user.pmsn;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.contract.pmsn.SaveSysMenuRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SysMenuDTO;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysMenuPermissionDao;
import com.jd.mallcoo.mp.user.pojo.SysMenu;
import org.bson.Document;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.core.convert.MongoCustomConversions;
import java.util.Collections;
import org.springframework.data.mongodb.core.convert.NoOpDbRefResolver;
import org.springframework.data.mongodb.core.mapping.MongoMappingContext;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.test.util.ReflectionTestUtils;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

class SysMenuChildUrlTest {
    @Test
    void saveRequestAndManagementResponseMapChildUrl() throws Exception {
        var request = new ObjectMapper().readValue(
                "{\"childUrl\":\"/menu2/detail\"}",
                SaveSysMenuRequest.class);
        var entity = ModelConverter.toVo(request, SysMenu.class);
        assertEquals("/menu2/detail", entity.getChildUrl());
        var response = ModelConverter.toVo(entity, SysMenuDTO.class);
        var json = new ObjectMapper().valueToTree(response);
        assertFalse(json.has("netChildUrl"));
        assertEquals(entity.getChildUrl(), json.get("childUrl").asText());
    }

    @Test
    void insertMapsChildUrlToMongoField() {
        var context = new MongoMappingContext();
        var conversions = new MongoCustomConversions(Collections.emptyList());
        context.setSimpleTypeHolder(conversions.getSimpleTypeHolder());
        var converter = new MappingMongoConverter(NoOpDbRefResolver.INSTANCE, context);
        converter.setCustomConversions(conversions);
        converter.afterPropertiesSet();
        var entity = new SysMenu();
        entity.setChildUrl("/menu2/detail");
        var document = new Document();
        converter.write(entity, document);
        assertFalse(document.containsKey("NetChildUrl"));
        assertEquals("/menu2/detail", document.getString("ChildUrl"));
        assertEquals("/menu2/detail", converter.read(SysMenu.class, document).getChildUrl());

        var mongo = mock(MongoTemplate.class);
        var dao = dao(mongo);
        dao.saveSysMenu(entity);
        verify(mongo).insert(entity);
    }

    @Test
    void updatePersistsAndCanClearChildUrl() {
        var mongo = mock(MongoTemplate.class);
        var dao = dao(mongo);
        var entity = new SysMenu();
        entity.setId(100L);
        entity.setChildUrl("/menu2/detail");
        dao.saveSysMenu(entity);
        entity.setChildUrl(null);
        dao.saveSysMenu(entity);
        var updates = ArgumentCaptor.forClass(Update.class);
        verify(mongo, times(2)).updateFirst(any(Query.class), updates.capture(), eq(SysMenu.class));
        var first = (Document) updates.getAllValues().get(0).getUpdateObject().get("$set");
        assertFalse(first.containsKey("NetChildUrl"));
        assertEquals("/menu2/detail", first.get("ChildUrl"));
        var second = (Document) updates.getAllValues().get(1).getUpdateObject().get("$set");
        assertTrue(second.containsKey("ChildUrl"));
        assertNull(second.get("ChildUrl"));
    }

    private SysMenuDao dao(MongoTemplate mongo) {
        var dao = new SysMenuDao();
        ReflectionTestUtils.setField(dao, "mongoTemplate", mongo);
        ReflectionTestUtils.setField(dao, "sysMenuPermissionDao", mock(SysMenuPermissionDao.class));
        return dao;
    }
}
