package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.mp.repository.task.UserExportTaskRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.File;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.time.LocalDateTime;
import java.util.stream.Stream;

/**
 * 导出文件定期删除服务
 * 对应 C#: DelExpFileService
 */
@Slf4j
@Service
public class DelExpFileService {

    @Autowired
    private UserExportTaskRepository userExportTaskRepository;

    /**
     * 导出文件定期删除
     *
     * @param delPath        删除目录
     * @param exportSaveDays 保留天数
     */
    public void expiredFileDelete(String delPath, int exportSaveDays) {
        LocalDateTime dt = LocalDateTime.now().minusDays(exportSaveDays);

        Path path = Paths.get(delPath);
        if (!Files.exists(path) || !Files.isDirectory(path)) {
            return;
        }

        try (Stream<Path> paths = Files.list(path)) {
            paths.filter(Files::isDirectory)
                    .forEach(item -> {
                        try {
                            int year = Integer.parseInt(item.getFileName().toString());
                            if (year < dt.getYear()) {
                                deleteDirectory(item.toFile(), true);
                            }
                        } catch (NumberFormatException e) {
                            // 忽略非数字命名的目录
                        }
                    });
        } catch (IOException e) {
            log.error("遍历目录失败", e);
        }

        Path yearPath = Paths.get(delPath, String.valueOf(dt.getYear()));
        if (!Files.exists(yearPath) || !Files.isDirectory(yearPath)) {
            return;
        }

        try (Stream<Path> paths = Files.list(yearPath)) {
            paths.filter(Files::isDirectory)
                    .forEach(item -> {
                        try {
                            int month = Integer.parseInt(item.getFileName().toString());
                            if (month < dt.getMonthValue()) {
                                deleteDirectory(item.toFile(), true);
                            }
                        } catch (NumberFormatException e) {
                            // 忽略非数字命名的目录
                        }
                    });
        } catch (IOException e) {
            log.error("遍历月份目录失败", e);
        }

        Path monthPath = Paths.get(delPath, String.valueOf(dt.getYear()), String.valueOf(dt.getMonthValue()));
        if (!Files.exists(monthPath) || !Files.isDirectory(monthPath)) {
            return;
        }

        try (Stream<Path> paths = Files.list(monthPath)) {
            paths.filter(Files::isDirectory)
                    .forEach(item -> {
                        try {
                            int day = Integer.parseInt(item.getFileName().toString());
                            if (day <= dt.getDayOfMonth()) {
                                deleteDirectory(item.toFile(), true);
                            }
                        } catch (NumberFormatException e) {
                            // 忽略非数字命名的目录
                        }
                    });
        } catch (IOException e) {
            log.error("遍历日期目录失败", e);
        }

        fileExpiredUpdate(exportSaveDays);
    }

    /**
     * 过期删除 - 更新数据库状态
     *
     * @param exportSaveDays 保留时间
     */
    private void fileExpiredUpdate(int exportSaveDays) {
        LocalDateTime dt = LocalDateTime.now().minusDays(exportSaveDays)
                .withHour(23).withMinute(59).withSecond(59).withNano(997000000);
        
        userExportTaskRepository.updateExpiredStatus(
                ExportTaskStatus.ExportSuccess, 
                dt, 
                ExportTaskStatus.Expired,
                String.format("服务器只保留%d天，文件已删除", exportSaveDays)
        );
    }

    /**
     * 删除目录
     *
     * @param path      目录路径
     * @param recursive 是否递归删除
     */
    public static void deleteDirectory(File path, boolean recursive) {
        if (!path.exists()) {
            return;
        }

        if (recursive) {
            File[] files = path.listFiles();
            if (files != null) {
                for (File file : files) {
                    if (file.isDirectory()) {
                        deleteDirectory(file, true);
                    } else {
                        deleteFile(file);
                    }
                }
            }
        }

        path.delete();
    }

    /**
     * 删除文件
     *
     * @param file 文件
     */
    private static void deleteFile(File file) {
        if (!file.exists()) {
            return;
        }

        // 如果文件是只读的，先移除只读属性
        if (!file.canWrite()) {
            file.setWritable(true);
        }

        file.delete();
    }
}
