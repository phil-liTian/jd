package com.jd.mallcoo.auth;

import org.junit.jupiter.api.Test;

import java.util.List;

import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

/** 超级管理员配置匹配规则测试。 */
public class ModelScopeAuthPropertiesTest {
    @Test
    public void configuredSuperAdminShouldIgnoreCaseAndWhitespace() {
        ModelScopeAuthProperties properties = new ModelScopeAuthProperties();
        properties.setSuperAdminUsernames(List.of(" shenjie ", "ZHANGZHIYANG", "muyuehang"));

        assertTrue(properties.isSuperAdmin("SHENJIE"));
        assertTrue(properties.isSuperAdmin("zhangzhiyang"));
        assertTrue(properties.isSuperAdmin(" muyuehang "));
        assertFalse(properties.isSuperAdmin("other"));
    }
}
