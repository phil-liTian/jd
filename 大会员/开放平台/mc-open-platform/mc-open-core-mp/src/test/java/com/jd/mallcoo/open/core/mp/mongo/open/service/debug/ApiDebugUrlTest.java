package com.jd.mallcoo.open.core.mp.mongo.open.service.debug;

import org.junit.jupiter.api.Test;
import static org.junit.jupiter.api.Assertions.*;

class ApiDebugUrlTest {
    @Test void replacesOriginAndPreservesRawPathAndQuery() {
        assertEquals("http://openapi/api/v1/member%2Fdetail?a=1&next=%2Fhome",
                ApiDebugUrl.buildDebugUrl("https://public.example:8443/api/v1/member%2Fdetail?a=1&next=%2Fhome"));
        assertEquals("http://openapi/api/v1/member", ApiDebugUrl.buildDebugUrl("/api/v1/member"));
        assertEquals("http://openapi/api/v1/member", ApiDebugUrl.buildDebugUrl("api/v1/member"));
        assertEquals("http://openapi/", ApiDebugUrl.buildDebugUrl("https://public.example"));
        assertThrows(IllegalArgumentException.class, () -> ApiDebugUrl.buildDebugUrl("file:///tmp/test"));
    }

}
