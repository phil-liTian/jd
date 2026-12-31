package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.auth.ModelScopeAuthConstant;
import com.jd.mallcoo.auth.ModelScopeAuthEntity;
import com.jd.mallcoo.auth.ModelScopeAuthOperation;
import com.jd.mallcoo.auth.ModelScopeAuthProperties;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.ModelScopeAuthChangeLogPageRequest;
import com.jd.mallcoo.mp.contract.vo.ModelScopeAuthChangeLogVo;
import com.jd.mallcoo.mp.objmapping.ModelScopeAuthChangeLogMapping;
import com.jd.mallcoo.mp.repository.ModelScopeAuthChangeLogRepository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import com.jd.mallcoo.pojo.mongo.auth.ModelScopeAuthChangeLog;
import com.jd.mallcoo.pojo.mongo.auth.ModelScopeAuthSnapshot;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/** ModelScope 权限变更历史服务。 */
@Service
public class ModelScopeAuthChangeLogService {
    @Autowired
    private ModelScopeAuthChangeLogRepository repository;
    @Autowired
    private ModelScopeAuthProperties authProperties;

    /** 超级管理员分页查看权限历史。 */
    public Pager<ModelScopeAuthChangeLogVo> getPageList(ModelScopeAuthChangeLogPageRequest request) {
        requireSuperAdmin();
        Pager<ModelScopeAuthChangeLog> pager = repository.getPageList(
                request.getUsername(), request.getPageIndex(), request.getPageSize());
        Pager<ModelScopeAuthChangeLogVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            voPager.setData(ModelScopeAuthChangeLogMapping.INSTANCE.toVoList(pager.getData()));
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }

    /** DB 变更成功后写入一条不可修改的审计记录。 */
    public void record(String targetUsername, ModelScopeAuthOperation operation,
                       ModelScopeAuthEntity before, ModelScopeAuthEntity after) {
        ModelScopeAuthChangeLog log = AuthRepUtil.initializeCreate(ModelScopeAuthChangeLog::new);
        log.setTargetUsername(targetUsername);
        log.setOperationType(operation.getCode());
        log.setOperatorUsername(ModelScopeAuthConstant.normalizeUsername(AuthContextUtil.getCurrentUser().getName()));
        log.setBeforeSnapshot(snapshot(before));
        log.setAfterSnapshot(snapshot(after));
        repository.insert(log);
    }

    private ModelScopeAuthSnapshot snapshot(ModelScopeAuthEntity auth) {
        if (auth == null) {
            return null;
        }
        ModelScopeAuthSnapshot snapshot = new ModelScopeAuthSnapshot();
        snapshot.setPermissions(auth.getPermissions() == null ? java.util.List.of()
                : auth.getPermissions().stream().map(ModelScopePermission::name).toList());
        return snapshot;
    }

    private void requireSuperAdmin() {
        var user = AuthContextUtil.getCurrentUser();
        String username = user == null ? "" : user.getName();
        if (!authProperties.isSuperAdmin(username)) {
            throw new BizException(CodeEnum.MODEL_SCOPE_SUPER_ADMIN_REQUIRED);
        }
    }
}
