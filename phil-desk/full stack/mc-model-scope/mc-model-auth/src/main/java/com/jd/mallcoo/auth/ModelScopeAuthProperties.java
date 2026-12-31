package com.jd.mallcoo.auth;

import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

/** ModelScope 权限配置。 */
@Component
@ConfigurationProperties(prefix = "model.scope.auth")
public class ModelScopeAuthProperties {
    private List<String> superAdminUsernames = new ArrayList<>();

    public List<String> getSuperAdminUsernames() {
        return superAdminUsernames;
    }

    public void setSuperAdminUsernames(List<String> superAdminUsernames) {
        this.superAdminUsernames = superAdminUsernames == null
                ? new ArrayList<>() : new ArrayList<>(superAdminUsernames);
    }

    public boolean isSuperAdmin(String username) {
        String normalizedUsername = ModelScopeAuthConstant.normalizeUsername(username);
        if (normalizedUsername.isEmpty()) {
            return false;
        }
        return superAdminUsernames.stream()
                .map(ModelScopeAuthConstant::normalizeUsername)
                .anyMatch(normalizedUsername::equals);
    }
}
