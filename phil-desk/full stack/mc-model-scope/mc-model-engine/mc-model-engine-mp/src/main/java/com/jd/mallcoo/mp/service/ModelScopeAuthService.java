package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.auth.ModelScopeAuthConstant;
import com.jd.mallcoo.auth.ModelScopeAuthEntity;
import com.jd.mallcoo.auth.ModelScopeAuthOperation;
import com.jd.mallcoo.auth.ModelScopeAuthProperties;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.ModelScopeAuthDeleteRequest;
import com.jd.mallcoo.mp.contract.ModelScopeAuthPageListRequest;
import com.jd.mallcoo.mp.contract.ModelScopeAuthSaveRequest;
import com.jd.mallcoo.mp.contract.vo.CurrentModelScopeAuthVo;
import com.jd.mallcoo.mp.contract.vo.ModelScopeAuthVo;
import com.jd.mallcoo.mp.objmapping.ModelScopeAuthMapping;
import com.jd.mallcoo.mp.repository.ModelScopeAuthRepository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Arrays;
import java.util.List;

/** ModelScope 权限管理服务。 */
@Service
public class ModelScopeAuthService {
    @Autowired
    private ModelScopeAuthRepository modelScopeAuthRepository;
    @Autowired
    private ModelScopeAuthChangeLogService changeLogService;
    @Autowired
    private ModelScopeAuthProperties authProperties;

    /** 查询当前登录用户精确生效的权限。 */
    public CurrentModelScopeAuthVo current() {
        String username = currentUsername();
        boolean superAdmin = authProperties.isSuperAdmin(username);
        CurrentModelScopeAuthVo vo = new CurrentModelScopeAuthVo();
        vo.setUsername(username);
        vo.setSuperAdmin(superAdmin);
        if (superAdmin) {
            vo.setPermissions(Arrays.asList(ModelScopePermission.values()));
            return vo;
        }
        ModelScopeAuthEntity auth = modelScopeAuthRepository.getByUsername(username);
        vo.setPermissions(auth == null || auth.getPermissions() == null
                ? List.of() : List.copyOf(auth.getPermissions()));
        return vo;
    }

    /** 超级管理员分页查询权限用户。 */
    public Pager<ModelScopeAuthVo> getPageList(ModelScopeAuthPageListRequest request) {
        requireSuperAdmin();
        Pager<ModelScopeAuthEntity> pager = modelScopeAuthRepository.getPageList(
                request.getUsername(), request.getPageIndex(), request.getPageSize());
        Pager<ModelScopeAuthVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            voPager.setData(ModelScopeAuthMapping.INSTANCE.toVoList(pager.getData()));
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }

    /** 超级管理员批量创建或覆盖用户权限。 */
    public void save(ModelScopeAuthSaveRequest request) {
        requireSuperAdmin();
        List<String> usernames = request.getUsernames().stream()
                .map(ModelScopeAuthConstant::normalizeUsername)
                .distinct()
                .toList();
        List<ModelScopePermission> permissions = request.getPermissions().stream()
                .distinct()
                .sorted()
                .toList();
        for (String username : usernames) {
            saveOne(username, permissions);
        }
    }

    /** 超级管理员批量撤销用户权限。 */
    public void delete(ModelScopeAuthDeleteRequest request) {
        requireSuperAdmin();
        List<String> usernames = request.getUsernames().stream()
                .map(ModelScopeAuthConstant::normalizeUsername)
                .distinct()
                .toList();
        for (String username : usernames) {
            ModelScopeAuthEntity before = modelScopeAuthRepository.getByUsername(username);
            if (before == null) {
                continue;
            }
            modelScopeAuthRepository.deleteByUsername(username);
            changeLogService.record(username, ModelScopeAuthOperation.DELETE, before, null);
        }
    }

    private void saveOne(String username, List<ModelScopePermission> permissions) {
        ModelScopeAuthEntity existing = modelScopeAuthRepository.getAnyByUsername(username);
        if (existing != null) {
            boolean active = BizStatusEnum.NORMAL.getCode().equals(existing.getBizStatus());
            ModelScopeAuthEntity before = active ? copyForAudit(existing) : null;
            modelScopeAuthRepository.updatePermissions(existing.getId(), permissions);
            ModelScopeAuthEntity after = modelScopeAuthRepository.getByUsername(username);
            changeLogService.record(username, active
                    ? ModelScopeAuthOperation.UPDATE : ModelScopeAuthOperation.CREATE, before, after);
            return;
        }
        ModelScopeAuthEntity entity = initializeCreate(new ModelScopeAuthEntity());
        entity.setUsername(username);
        entity.setPermissions(permissions);
        modelScopeAuthRepository.insert(entity);
        changeLogService.record(username, ModelScopeAuthOperation.CREATE, null, entity);
    }

    private void requireSuperAdmin() {
        if (!authProperties.isSuperAdmin(currentUsername())) {
            throw new BizException(CodeEnum.MODEL_SCOPE_SUPER_ADMIN_REQUIRED);
        }
    }

    private String currentUsername() {
        var user = AuthContextUtil.getCurrentUser();
        String username = user == null ? "" : ModelScopeAuthConstant.normalizeUsername(user.getName());
        if (username.isEmpty()) {
            throw new BizException(CodeEnum.MODEL_SCOPE_USER_INVALID);
        }
        return username;
    }

    private ModelScopeAuthEntity copyForAudit(ModelScopeAuthEntity auth) {
        ModelScopeAuthEntity copy = new ModelScopeAuthEntity();
        copy.setPermissions(auth.getPermissions() == null ? List.of() : List.copyOf(auth.getPermissions()));
        return copy;
    }

    private ModelScopeAuthEntity initializeCreate(ModelScopeAuthEntity entity) {
        var user = AuthContextUtil.getCurrentUser();
        entity.setCreatorId(user.getId());
        entity.setCreator(user.getName());
        entity.setUpdatorId(user.getId());
        entity.setUpdator(user.getName());
        return entity;
    }
}
