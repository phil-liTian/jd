//package com.jd.mallcoo.cardvoucher.ts.service.deleteexpfile;
//
//import com.jd.mallcoo.cardvoucher.ts.service.config.ServiceConfig;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Service;
//
//import java.io.File;
//import java.nio.file.Files;
//import java.nio.file.Path;
//import java.nio.file.Paths;
//import java.time.LocalDateTime;
//import java.time.ZoneId;
//import java.util.stream.Stream;
//
///**
// * 导出文件删除任务
// * <p>
// * 对应 C#: DeleteExpFileService
// * </p>
// */
//@Slf4j
//@Service
//public class DeleteExpFileService {
//
//    @Autowired
//    private ServiceConfig serviceConfig;
//
//    /**
//     * 启动
//     */
//    public void start() {
//        try {
//            String exportPath = serviceConfig.getExportFilePath();
//            int saveDays = serviceConfig.getExportSaveDays();
//            expiredFileDelete(exportPath, saveDays);
//        } catch (Exception ex) {
//            log.error("DeleteExpFileService Error, Message: {}", ex.getMessage(), ex);
//        }
//    }
//
//    /**
//     * 过期文件删除
//     *
//     * @param directoryPath 目录路径
//     * @param saveDays      保存天数
//     */
//    private void expiredFileDelete(String directoryPath, int saveDays) {
//        try {
//            Path path = Paths.get(directoryPath);
//            if (!Files.exists(path)) {
//                log.warn("导出目录不存在: {}", directoryPath);
//                return;
//            }
//
//            LocalDateTime expireTime = LocalDateTime.now().minusDays(saveDays);
//
//            try (Stream<Path> paths = Files.walk(path)) {
//                paths.filter(Files::isRegularFile)
//                        .filter(p -> {
//                            try {
//                                LocalDateTime lastModified = Files.getLastModifiedTime(p)
//                                        .toInstant()
//                                        .atZone(ZoneId.systemDefault())
//                                        .toLocalDateTime();
//                                return lastModified.isBefore(expireTime);
//                            } catch (Exception e) {
//                                log.error("获取文件修改时间失败: {}", p, e);
//                                return false;
//                            }
//                        })
//                        .forEach(p -> {
//                            try {
//                                Files.delete(p);
//                                log.info("已删除过期导出文件: {}", p);
//                            } catch (Exception e) {
//                                log.error("删除文件失败: {}", p, e);
//                            }
//                        });
//            }
//        } catch (Exception ex) {
//            log.error("过期文件删除任务执行失败", ex);
//        }
//    }
//}
