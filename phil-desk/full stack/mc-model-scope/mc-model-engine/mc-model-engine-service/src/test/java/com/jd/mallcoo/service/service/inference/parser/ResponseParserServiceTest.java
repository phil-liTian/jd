package com.jd.mallcoo.service.service.inference.parser;

import com.fasterxml.jackson.databind.JsonNode;
import com.jd.mallcoo.common.enums.model.ValueExtractTypeEnum;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import com.jd.mallcoo.service.service.inference.router.VersionSnapshot;
import org.junit.jupiter.api.Test;

import java.lang.reflect.Method;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;

class ResponseParserServiceTest {

    private Object invokeExtractValue(String json, RoutingField field) throws Exception {
        ResponseParserService service = new ResponseParserService();
        Method method = ResponseParserService.class.getDeclaredMethod("extractValue", JsonNode.class, RoutingField.class);
        method.setAccessible(true);
        JsonNode root = json == null ? null : JsonUtil.string2Obj(json, JsonNode.class);
        return method.invoke(service, root, field);
    }

    private RoutingField fieldWith(int extractType, String mappingField) {
        VersionSnapshot snapshot = new VersionSnapshot();
        snapshot.setValueExtractType(extractType);
        RoutingField field = new RoutingField();
        field.setMappingField(mappingField);
        field.setSnapshot(snapshot);
        return field;
    }

    @Test
    void extractValue_json_withMappingField() throws Exception {
        RoutingField field = fieldWith(ValueExtractTypeEnum.JSON.getCode(), "paid");
        Object value = invokeExtractValue("{\"paid\":100}", field);
        assertEquals(100, value);
    }

    @Test
    void extractValue_json_nullMappingField_returnsWholeContent() throws Exception {
        RoutingField field = fieldWith(ValueExtractTypeEnum.JSON.getCode(), null);
        Object value = invokeExtractValue("{\"embedding\":[1,2,3]}", field);
        // 整个 content（JsonNode.toString）
        assertEquals("{\"embedding\":[1,2,3]}", value);
    }

    @Test
    void extractValue_string_ignoresMappingField() throws Exception {
        RoutingField field = fieldWith(ValueExtractTypeEnum.STRING.getCode(), "ignored");
        // STRING 提取：content 整体作为值，忽略 mappingField
        Object value = invokeExtractValue("\"分类名\"", field);
        assertEquals("分类名", value);
    }

    @Test
    void extractValue_nullRoot_returnsNull() throws Exception {
        RoutingField field = fieldWith(ValueExtractTypeEnum.JSON.getCode(), "paid");
        Object value = invokeExtractValue(null, field);
        assertNull(value);
    }
}
