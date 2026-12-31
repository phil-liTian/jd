package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.utils.AsyncUtil;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.common.utils.Opt;
import com.jd.mallcoo.common.utils.TryUtil;
import com.jd.mallcoo.mp.contract.ChangeLogPageListRequest;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.objmapping.ChangeLogMapping;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineChangeLog;
import com.jd.mallcoo.mp.repository.ChangeLogRepository;
import com.jd.mallcoo.mp.contract.vo.ChangeLogVo;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 变更日志服务
 *
 * @author mallcoo
 */
@Service
public class ChangeLogService {
    private static final Logger logger = LoggerFactory.getLogger(ChangeLogService.class);

    @Autowired
    private ChangeLogRepository changeLogRepository;

    /**
     * 异步记录变更日志
     *
     * @param entityType    实体类型 EntityTypeEnum.code
     * @param entityId      实体ID
     * @param changeType    操作类型 ChangeTypeEnum.code
     * @param beforeObj     变更前对象（可为null）
     * @param afterObj      变更后对象（可为null）
     * @param changedFields 变更字段列表（可为null）
     */
    public void record(Integer entityType, Long entityId, Integer changeType,
                       Object beforeObj, Object afterObj, List<String> changedFields) {
        AsyncUtil.run(() -> TryUtil.runQuietly(() -> {
            ModelEngineChangeLog log = AuthRepUtil.initializeCreate(ModelEngineChangeLog::new);
            log.setEntityType(entityType);
            log.setEntityId(entityId);
            log.setChangeType(changeType);
            log.setBeforeSnapshot(beforeObj != null ? JsonUtil.obj2String(beforeObj) : null);
            log.setAfterSnapshot(afterObj != null ? JsonUtil.obj2String(afterObj) : null);
            log.setChangedFields(changedFields);
            log.setOperator(Opt.ofNullable(AuthContextUtil.getCurrentUser())
                    .map(u -> u.getName()).orElse("system"));
            changeLogRepository.insert(log);
        }));
    }

    /**
     * 分页查询变更日志列表
     *
     * @param request 分页查询请求
     * @return 变更日志分页结果
     */
    public Pager<ChangeLogVo> getPageList(ChangeLogPageListRequest request) {
        Pager<ChangeLogVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        Pager<ModelEngineChangeLog> pager = changeLogRepository.getPageList(
                request.getEntityType(), request.getEntityId(), request.getChangeType(),
                request.getStartTime(), request.getEndTime(),
                request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            List<ChangeLogVo> voList = ChangeLogMapping.INSTANCE.toVoList(pager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }
}
