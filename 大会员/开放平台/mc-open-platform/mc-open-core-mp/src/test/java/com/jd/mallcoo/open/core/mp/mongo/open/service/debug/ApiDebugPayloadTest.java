package com.jd.mallcoo.open.core.mp.mongo.open.service.debug;

import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import org.junit.jupiter.api.Test;
import java.util.Arrays;
import java.util.Collections;
import static org.junit.jupiter.api.Assertions.*;

class ApiDebugPayloadTest {
    @Test void openSignatureUsesExactlyTheSentBodyAndLegacy16CharacterDigest() {
        String body = "{\"id\":9007199254740993,\"text\":\"中文\"}";
        var identity = new ApiDebugPayload.SigningIdentity(false, "app-id", "public", "secret", 0);
        var snapshot = ApiDebugPayload.sign("https://example.test/api", ApiDebugPayload.parse(body), identity, null, "20261017010203");
        assertEquals(body, snapshot.getBodyText());
        assertEquals("523258334D0DB0D2", snapshot.getHeaders().get("Sign"));
        assertEquals("app-id", snapshot.getHeaders().get("AppID"));
        assertFalse(ApiDebugPayload.json(snapshot).contains("secret"));
    }

    @Test void mallcubeUsesExternalAppIdAndReplacesClientSuppliedSignature() {
        for (int type : Arrays.asList(1, 2)) {
            var identity = new ApiDebugPayload.SigningIdentity(true, "external-id", "public", "secret", type);
            var snapshot = ApiDebugPayload.sign("https://example.test/api", ApiDebugPayload.parse("{\"value\":1,\"sign\":\"old\"}"), identity, "member.get", "20261017010203");
            var body = ApiDebugPayload.parse(snapshot.getBodyText());
            assertEquals("external-id", body.path("app_id").asText());
            assertEquals(type == 1 ? "34db303547957c51d9e4154d0236b75a" : "016eac1771fafa362100736d44ee41bf153d1a0eec9222560262dad916df88bc", body.path("sign").asText());
            assertFalse(snapshot.getHeaders().containsKey("AppID"));
            assertFalse(ApiDebugPayload.json(snapshot).contains("secret"));
        }
    }

    @Test void parsesWithoutLosingLongNumbersOrNullAndRejectsAmbiguity() {
        String body = "{\"id\":9223372036854775807,\"value\":null,\"enabled\":false}";
        assertEquals(body, ApiDebugPayload.json(ApiDebugPayload.parse(body)));
        assertThrows(BizException.class, () -> ApiDebugPayload.parse("{\"id\":1,\"id\":2}"));
        assertThrows(BizException.class, () -> ApiDebugPayload.parse("{} {}"));
        assertThrows(BizException.class, () -> ApiDebugPayload.parse("[]"));
    }

    @Test void removesOnlyServerDerivedPublicParameters() {
        Param basic = param("BasicInfo_MallID", "Long", true); basic.setIsPublic(true);
        Param shop = param("Common_ShopID", "Long", true); shop.setIsPublic(true);
        Param user = param("Common_OpenUserID", "String", true); user.setIsPublic(true);
        var external = ApiDebugPayload.externalParameters(Arrays.asList(basic, shop, user));
        assertEquals(4, external.size());
        assertEquals("McShopID", external.get(0).getName());
        assertEquals("OpenUserID", external.get(3).getName());
        assertEquals("Common_OpenUserID", user.getName());
    }

    @Test void requiredNestedValuesAndIntegerBoundsAreValidated() {
        Param child = param("id", "Long", true);
        Param array = param("items", "List", true); array.setChildren(Collections.singletonList(child));
        var schema = Collections.singletonList(array);
        assertDoesNotThrow(() -> ApiDebugPayload.validate(ApiDebugPayload.parse("{\"items\":[{\"id\":9223372036854775807}]}"), schema, ""));
        assertThrows(BizException.class, () -> ApiDebugPayload.validate(ApiDebugPayload.parse("{\"items\":[{\"id\":9223372036854775808}]}"), schema, ""));
        assertThrows(BizException.class, () -> ApiDebugPayload.validate(ApiDebugPayload.parse("{\"items\":[{}]}"), schema, ""));
    }

    private Param param(String name, String type, boolean required) {
        Param param = new Param(); param.setName(name); param.setDataType(type); param.setIsRequire(required); return param;
    }
}
