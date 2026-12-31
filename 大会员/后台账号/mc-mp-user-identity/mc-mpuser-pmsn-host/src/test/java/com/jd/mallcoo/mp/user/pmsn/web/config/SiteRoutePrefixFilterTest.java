package com.jd.mallcoo.mp.user.pmsn.web.config;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;

/**
 * 纯函数校验 SiteRoutePrefixFilter.stripRoutePrefix 的前缀剥离逻辑。
 * 不启动 Spring 上下文，秒级运行。
 */
class SiteRoutePrefixFilterTest {

    private static final String PREFIX = "/api/pmsn";

    @Test
    void exactPrefixBecomesRoot() {
        assertEquals("/", SiteRoutePrefixFilter.stripRoutePrefix("/api/pmsn", PREFIX));
    }

    @Test
    void prefixedPathStripped() {
        assertEquals("/frame/authConfig/current", SiteRoutePrefixFilter.stripRoutePrefix("/api/pmsn/frame/authConfig/current", PREFIX));
        assertEquals("/", SiteRoutePrefixFilter.stripRoutePrefix("/api/pmsn/", PREFIX));
        assertEquals("/account/list", SiteRoutePrefixFilter.stripRoutePrefix("/api/pmsn/account/list", PREFIX));
    }

    @Test
    void nonPrefixedPathPassesThrough() {
        assertNull(SiteRoutePrefixFilter.stripRoutePrefix("/frame", PREFIX));
        assertNull(SiteRoutePrefixFilter.stripRoutePrefix("/error", PREFIX));
    }

    @Test
    void similarButNotPrefixNotStripped() {
        assertNull(SiteRoutePrefixFilter.stripRoutePrefix("/api/pmsn-foo", PREFIX));
        assertNull(SiteRoutePrefixFilter.stripRoutePrefix("/api/pmsnx", PREFIX));
    }

    @Test
    void emptyOrNullInputsReturnNull() {
        assertNull(SiteRoutePrefixFilter.stripRoutePrefix("/api/pmsn", ""));
        assertNull(SiteRoutePrefixFilter.stripRoutePrefix("/api/pmsn", null));
        assertNull(SiteRoutePrefixFilter.stripRoutePrefix(null, PREFIX));
    }
}
