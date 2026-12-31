package com.jd.mallcoo.auth;

import org.springframework.stereotype.Service;

/** 集中实现所有子系统的扁平权限校验。 */
@Service
public class ModelScopePermissionService {
    private final ModelScopePermissionRepository repository;
    private final ModelScopeAuthProperties authProperties;

    public ModelScopePermissionService(ModelScopePermissionRepository repository,
                                       ModelScopeAuthProperties authProperties) {
        this.repository = repository;
        this.authProperties = authProperties;
    }

    public boolean hasPermission(String username, ModelScopePermission permission) {
        String normalizedUsername = ModelScopeAuthConstant.normalizeUsername(username);
        if (normalizedUsername.isEmpty() || permission == null) {
            return false;
        }
        if (authProperties.isSuperAdmin(normalizedUsername)) {
            return true;
        }
        ModelScopeAuthEntity auth = repository.getByUsername(normalizedUsername);
        return auth != null && auth.getPermissions() != null && auth.getPermissions().contains(permission);
    }
}
