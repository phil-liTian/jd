package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.common.utils.GUDIHelper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportDetailState;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportDetailRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportTaskRepository;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.File;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * 券码导出任务（对应 ExportTaskType.CouponCodeExport）。
 * <p>
 * 由 {@link CouponCodeExportTaskRepository#getByUserExportTaskID(long)} 从 UserExportTask 反查
 * 券码导出任务，按 {@link CouponCodeExportDetailRepository} 分页读取明细逐页写 .xls，最终经
 * {@link ExportCore#uploadFile} 压缩上传并置 UserExportTask 状态成功/失败。
 */
@Service
public class CouponCodeExportExcelService implements IExportService {

    /**
     * 每页写入独立 .xls 文件，故单个 sheet 行数恒为 pageSize，不会溢出。
     * 该封顶仅在配置的 single-query-count 超过 6 万时才生效，静默缩小每个文件的体积；
     * single-query-count 应保持 ≤ 65535（HSSF 单 sheet 行数上限），此 min() 只是安全钳制。
     */
    private static final int XLS_MAX_ROWS = 60000;

    private static final DateTimeFormatter DATE_TIME_FORMATTER =
            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private CouponCodeExportTaskRepository taskRepository;

    @Autowired
    private CouponCodeExportDetailRepository detailRepository;

    @Autowired
    private ExportCore exportCore;

    @Autowired
    private ConfigHelper configHelper;

    @Override
    public void export(UserExportTask item) {
        if (item.getExportTaskType() != ExportTaskType.CouponCodeExport.getCode()) {
            return;
        }

        // 并发正确性依赖调度器的 Redis jobLock（ExportUnificationService 中的 couponCodeExportServiceTaskLock）串行执行；
        // checkExportIn 本身是 check-then-act，此处真正作用是崩溃恢复——跳过已过 Queue 阶段的任务。
        if (exportCore.checkExportIn(item.getId())) {
            return;
        }

        exportCore.exportIn(item);

        CouponCodeExportTask task = taskRepository.getByUserExportTaskID(item.getId());
        if (task == null) {
            item.setDesc("未找到对应券码导出任务");
            exportCore.failure(item);
            return;
        }

        long count = detailRepository.countByTaskId(task.getId());
        if (count == 0) {
            item.setDesc("当前任务无券码明细");
            exportCore.failure(item);
            return;
        }

        try {
            // 设置目录（镜像 TPVCodeService）
            LocalDateTime dt = LocalDateTime.now();
            String saveAbsolutePath = System.getProperty("user.dir") + "/";
            String saveRelativePath = "CouponExport/" + dt.getYear() + "/" +
                    dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/CouponCodeExport/";
            String yaSuoFileName = GUDIHelper.getBy16();
            saveRelativePath += "Release/" + yaSuoFileName + "/";
            saveAbsolutePath += saveRelativePath;
            String tempPath = System.getProperty("user.dir") + File.separator +
                    "CouponExport/" + dt.getYear() + "/" + dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" +
                    item.getUid() + "/CouponCodeExport/" + yaSuoFileName + "/";

            int singleCount = Integer.parseInt(configHelper.getSingleQueryCount());
            int pageSize = Math.min(singleCount, XLS_MAX_ROWS);
            int maxPageSize = (int) Math.ceil((double) count / pageSize);

            for (int i = 0; i < maxPageSize; i++) {
                List<CouponCodeExportDetail> details =
                        detailRepository.getPageByTaskId(task.getId(), i * pageSize, pageSize);
                if (details == null || details.isEmpty()) {
                    break;
                }

                String fileName = "券码列表 " + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + "-[" + i + "].xls";
                List<Map<String, Object>> dataTable = createDataTable(task, details);
                ExcelHelper.exportExcel(dataTable, tempPath, fileName);
            }

            String fileKey = configHelper.getUploadBaseKey() + "/CouponCodeExport/" + item.getUid();
            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "券码列表", item);
        } catch (Exception ex) {
            item.setDesc("生成失败，异常原因：【" + ex.getMessage() + "】");
            exportCore.failure(item);
        }
    }

    List<Map<String, Object>> createDataTable(CouponCodeExportTask task, List<CouponCodeExportDetail> details) {
        List<Map<String, Object>> table = new ArrayList<>();
        for (CouponCodeExportDetail detail : details) {
            Map<String, Object> row = new LinkedHashMap<>();
            row.put("券模板编号", task.getRuleNo());
            row.put("节点ID", task.getNodeID());
            row.put("一级渠道ID", task.getId());
            row.put("二级渠道ID", detail.getId());
            row.put("三级渠道ID", detail.getBusinessID());
            row.put("四级渠道ID", detail.getTraceID());
            row.put("券码", detail.getVCode());
            row.put("导出时间", detail.getCreateTime() != null ? detail.getCreateTime().format(DATE_TIME_FORMATTER) : "");
            CommonEnum stateEnum = CommonEnum.getEnum(detail.getSendState(), CouponCodeExportDetailState.class);
            row.put("发券状态", stateEnum != null ? stateEnum.getDesc() : "");
            table.add(row);
        }
        return table;
    }
}
