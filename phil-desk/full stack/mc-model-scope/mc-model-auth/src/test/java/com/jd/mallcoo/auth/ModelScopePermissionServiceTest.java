package com.jd.mallcoo.auth;

import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

/** 共享模块的用户名与扁平权限规则测试。 */
public class ModelScopePermissionServiceTest {
    private StubPermissionRepository repository;
    private ModelScopePermissionService service;

    @BeforeEach
    public void setUp() {
        repository = new StubPermissionRepository();
        ModelScopeAuthProperties properties = new ModelScopeAuthProperties();
        properties.setSuperAdminUsernames(List.of("shenjie", "zhangzhiyang", "muyuehang"));
        service = new ModelScopePermissionService(repository, properties);
    }

    @Test
    public void superAdminShouldHaveEveryPermissionWithoutQueryingDatabase() {
        assertTrue(service.hasPermission("MUYUEHANG", ModelScopePermission.READ));
        assertTrue(service.hasPermission("muyuehang", ModelScopePermission.WRITE));
        assertTrue(service.hasPermission("muyuehang", ModelScopePermission.EXPORT));
        assertEquals(0, repository.getQueryCount());
    }

    @Test
    public void readWriteAndExportShouldBeIndependent() {
        repository.put("evaluator", auth(ModelScopePermission.WRITE));

        assertTrue(service.hasPermission("Evaluator", ModelScopePermission.WRITE));
        assertFalse(service.hasPermission("Evaluator", ModelScopePermission.READ));
        assertFalse(service.hasPermission("Evaluator", ModelScopePermission.EXPORT));
    }

    @Test
    public void multiplePermissionsShouldBeCombinedExplicitly() {
        repository.put("operator", auth(ModelScopePermission.READ, ModelScopePermission.EXPORT));

        assertTrue(service.hasPermission("operator", ModelScopePermission.READ));
        assertTrue(service.hasPermission("operator", ModelScopePermission.EXPORT));
        assertFalse(service.hasPermission("operator", ModelScopePermission.WRITE));
    }

    @Test
    public void missingUserShouldBeDenied() {
        assertFalse(service.hasPermission("unknown", ModelScopePermission.READ));
        assertFalse(service.hasPermission("", ModelScopePermission.READ));
        assertFalse(service.hasPermission("unknown", null));
    }

    private ModelScopeAuthEntity auth(ModelScopePermission... permissions) {
        ModelScopeAuthEntity auth = new ModelScopeAuthEntity();
        auth.setPermissions(List.of(permissions));
        return auth;
    }

    private static class StubPermissionRepository extends ModelScopePermissionRepository {
        private final Map<String, ModelScopeAuthEntity> records = new HashMap<>();
        private int queryCount;

        StubPermissionRepository() {
            super(null);
        }

        @Override
        public ModelScopeAuthEntity getByUsername(String username) {
            queryCount++;
            return records.get(username);
        }

        void put(String username, ModelScopeAuthEntity auth) {
            records.put(username, auth);
        }

        int getQueryCount() {
            return queryCount;
        }
    }
}
