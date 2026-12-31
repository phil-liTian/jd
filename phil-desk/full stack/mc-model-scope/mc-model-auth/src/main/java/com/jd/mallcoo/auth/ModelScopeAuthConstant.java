package com.jd.mallcoo.auth;

import java.util.Locale;

/** ModelScope 权限公共常量。 */
public final class ModelScopeAuthConstant {
    private ModelScopeAuthConstant() {
    }

    public static String normalizeUsername(String username) {
        return username == null ? "" : username.trim().toLowerCase(Locale.ROOT);
    }
}
