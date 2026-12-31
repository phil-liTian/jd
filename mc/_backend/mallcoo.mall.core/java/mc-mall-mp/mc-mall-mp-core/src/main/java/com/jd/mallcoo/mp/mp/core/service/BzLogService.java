package com.jd.mallcoo.mp.mp.core.service;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.contract.response.BzLogModel;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bzlog.BzLogQueryCondition;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bzlog.BzLogRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.BasicDataRepo;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import com.jd.mallcoo.mp.pojo.entity.BzLog;
import jakarta.annotation.Resource;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * 业务日志 Service
 * 对应 .NET: Mallcoo.BzLog.MP.Service.BzLogService
 * <p>
 * 提供日志列表分页查询、详情解析、对比逻辑，以及基础数据字典查询。
 * Controller-Service-DAO 架构的 Service 层，调用 Repository 完成数据操作。
 *
 * @author mallcoo
 */
@Service
public class BzLogService {

    private static final Logger logger = LoggerFactory.getLogger(BzLogService.class);

    /** 操作时间格式化器（yyyy-MM-dd HH:mm:ss） */
    private static final DateTimeFormatter operateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Resource
    private BzLogRepository bzLogRepository;

    @Resource
    private BasicDataRepo basicDataRepo;

    @Resource
    private BzLogContentResolver bzLogContentResolver;

    /**
     * 分页查询业务日志列表
     * 对应 .NET: BzLogService.GetBzLogList
     *
     * @param condition 查询条件
     * @return 分页结果（含 BzLogModel 列表）
     */
    public Pager<BzLogModel> pageByCondition(BzLogQueryCondition condition) {
        Pager<BzLog> pager = bzLogRepository.findListByPage(condition);
        List<BzLogModel> models = formatData(pager.getData());
        return new Pager<>(pager.getPageIndex(), pager.getPageSize(), pager.getTotalCount(), models);
    }

    /**
     * 分页查询业务日志列表（对比全部视图，mallId 可选）
     * 对应 .NET: BzLogService.GetLogList
     *
     * @param condition 查询条件
     * @return 分页结果（含 BzLogModel 列表）
     */
    public Pager<BzLogModel> pageByConditionForCompare(BzLogQueryCondition condition) {
        Pager<BzLog> pager = bzLogRepository.findListByPageForCompare(condition);
        List<BzLogModel> models = formatData(pager.getData());
        return new Pager<>(pager.getPageIndex(), pager.getPageSize(), pager.getTotalCount(), models);
    }

    /**
     * 获取单条日志详情，并解析内容
     * 对应 .NET: BzLogService.GetLogDetailAsync(id, doReflection)
     * <p>
     * 如果 doReflection 为 true 或 Content 为空，则调用 BzLogContentResolver 重新解析 Content，
     * 并将解析结果持久化到数据库。
     *
     * @param logId        日志ID
     * @param doReflection 是否强制重新解析
     * @return 日志模型
     */
    public BzLogModel getLogDetail(String logId, boolean doReflection) {
        BzLogModel result = new BzLogModel();
        if (!StringUtils.hasText(logId)) {
            return result;
        }
        BzLog bzLog = bzLogRepository.getById(logId);
        if (bzLog == null) {
            return result;
        }
        if (doReflection || !StringUtils.hasText(bzLog.getContent()) || contentEqualsJsonDoc(bzLog)) {
            String content = bzLogContentResolver.resolveContent(bzLog);
            bzLog.setContent(content);
            bzLogRepository.updateContentAndTableNameCn(bzLog.getId(), bzLog.getContent(), bzLog.getTableNameCn());
        }
        return formatData(bzLog);
    }

    /**
     * 获取两条日志详情用于对比
     * 对应 .NET: BzLogService.GetLogDetailsAsync(firstId, secondId)
     *
     * @param firstId  第一条日志ID
     * @param secondId 第二条日志ID
     * @return 日志模型列表
     */
    public List<BzLogModel> getLogDetailsForCompare(String firstId, String secondId) {
        if (!StringUtils.hasText(firstId) || !StringUtils.hasText(secondId)) {
            return new ArrayList<>();
        }
        List<BzLog> bzLogs = bzLogRepository.findListByIds(firstId, secondId);
        if (bzLogs == null || bzLogs.isEmpty()) {
            return new ArrayList<>();
        }
        resolveContentIfNeeded(bzLogs);
        return formatData(bzLogs);
    }

    /**
     * 根据操作时间获取临近的两条日志详情用于对比
     * 对应 .NET: BzLogService.GetLogDetailsAsync(id, refid, tableName, operaTime)
     *
     * @param logId      当前日志ID
     * @param refId      关联业务实体ID
     * @param tableName  表名
     * @param operateTime 当前日志操作时间
     * @return 日志模型列表
     */
    public List<BzLogModel> getLogDetailsByTime(String logId, String refId, String tableName, LocalDateTime operateTime) {
        if (!StringUtils.hasText(tableName)) {
            return new ArrayList<>();
        }
        List<BzLog> bzLogs = bzLogRepository.findListForCompare(logId, refId, tableName, operateTime);
        if (bzLogs == null || bzLogs.isEmpty()) {
            return new ArrayList<>();
        }
        resolveContentIfNeeded(bzLogs);
        return formatData(bzLogs);
    }

    /**
     * 获取 Bzlog 基础数据字典列表
     * 对应 .NET: BasicDataService.GetBasicDictOptions（返回 HTML 改为返回 List）
     * <p>
     * 查询 Bzlog 父级（Code="3"）下的所有子项，供前端渲染下拉框。
     *
     * @return 基础数据列表
     */
    public List<BasicData> getBasicDataList() {
        return basicDataRepo.getBasicDataList("3");
    }

    // ==================== 私有方法 ====================

    /**
     * 如果日志内容为空，调用解析器解析并持久化
     *
     * @param bzLogs 日志列表
     */
    private void resolveContentIfNeeded(List<BzLog> bzLogs) {
        for (BzLog bzLog : bzLogs) {
            if (!StringUtils.hasText(bzLog.getContent()) || contentEqualsJsonDoc(bzLog)) {
                String content = bzLogContentResolver.resolveContent(bzLog);
                bzLog.setContent(content);
                try {
                    bzLogRepository.updateContentAndTableNameCn(bzLog.getId(), bzLog.getContent(), bzLog.getTableNameCn());
                } catch (Exception e) {
                    logger.error("持久化日志内容失败, logId={}", bzLog.getId(), e);
                }
            }
        }
    }

    /**
     * 判断日志的 Content 是否与 JsonDoc 相同（旧数据兜底场景）。
     * 旧日志入库时 Content 未单独设置，与 JsonDoc 同为 Mongo shell 风格字符串，
     * 此时需要重新解析以还原原始 JSON，使"切换视图"能展示不同内容。
     *
     * @param bzLog 日志实体
     * @return true 表示 Content 与 JsonDoc 相同，需要重新解析
     */
    private boolean contentEqualsJsonDoc(BzLog bzLog) {
        String content = bzLog.getContent();
        String jsonDoc = bzLog.getJsonDoc();
        if (!StringUtils.hasText(content) || !StringUtils.hasText(jsonDoc)) {
            return false;
        }
        return content.equals(jsonDoc);
    }

    /**
     * 批量转换日志实体为展示模型
     * 对应 .NET: BzLogService.FormatData(List<BzLog>)
     *
     * @param bzLogs 日志实体列表
     * @return 展示模型列表
     */
    private List<BzLogModel> formatData(List<BzLog> bzLogs) {
        List<BzLogModel> result = new ArrayList<>();
        if (bzLogs == null || bzLogs.isEmpty()) {
            return result;
        }
        for (BzLog bzLog : bzLogs) {
            result.add(formatData(bzLog));
        }
        return result;
    }

    /**
     * 转换单条日志实体为展示模型
     * 对应 .NET: BzLogService.FormatData(BzLog)
     *
     * @param bzLog 日志实体
     * @return 展示模型
     */
    private BzLogModel formatData(BzLog bzLog) {
        BzLogModel result = new BzLogModel();
        if (bzLog == null) {
            return result;
        }
        result.setId(bzLog.getId());
        result.setTraceId(StringUtils.hasText(bzLog.getTraceId()) ? bzLog.getTraceId() : "");
        result.setSiteId(bzLog.getSiteId());
        result.setMallId(bzLog.getMallId());
        result.setMallName(bzLog.getMallName());
        result.setBzTypeId(bzLog.getBzTypeId());
        result.setBzTypeName(StringUtils.hasText(bzLog.getBzTypeName()) ? bzLog.getBzTypeName() : "");
        result.setEntityName(bzLog.getEntityName());
        result.setDllPath(bzLog.getDllPath());
        result.setTableName(StringUtils.hasText(bzLog.getTableName()) ? bzLog.getTableName() : "");
        result.setTableNameCn(bzLog.getTableNameCn());
        result.setBzRefId(StringUtils.hasText(bzLog.getBzRefId()) ? bzLog.getBzRefId() : "");
        result.setJsonDoc(bzLog.getJsonDoc());
        result.setContent(bzLog.getContent());
        result.setOperatorId(bzLog.getOperatorId());
        result.setOperator(StringUtils.hasText(bzLog.getOperator()) ? bzLog.getOperator() : "");
        result.setOperateTime(bzLog.getOperateTime());
        result.setCreateTime(bzLog.getCreateTime());
        if (bzLog.getOperateTime() != null) {
            result.setStrOperaTime(bzLog.getOperateTime().format(operateTimeFormatter));
        }
        return result;
    }
}
