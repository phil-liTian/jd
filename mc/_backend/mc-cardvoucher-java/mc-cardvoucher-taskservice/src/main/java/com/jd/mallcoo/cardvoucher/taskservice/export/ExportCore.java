package com.jd.mallcoo.cardvoucher.taskservice.export;

import cn.hutool.core.io.FileUtil;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.entity.tools.YaSuoJieYa;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.mp.repository.task.UserExportTaskRepository;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.io.File;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.stream.Stream;

/**
 * 导出数据的通用类
 * 对应 C#: Mc.CardVoucher.TaskService.ExportCore
 */
@Slf4j
@Service
public class ExportCore {

    @Autowired
    private UserExportTaskRepository exportTaskRepository;

    @Autowired
    private UploadUtil uploadUtil;

    @Value("${site_upload}")
    private String site_Upload;

    /**
     * 把任务状态改为失败
     *
     * @param uet 用户导出任务表
     */
    public void failure(UserExportTask uet) {
        exportTaskRepository.failure(uet);
    }

    /**
     * 把任务状态改为成功
     *
     * @param uet 用户导出任务表
     */
    public void success(UserExportTask uet) {
        exportTaskRepository.success(uet);
    }

    /**
     * 把任务状态改为导出中
     *
     * @param uet 用户导出任务表
     */
    public void exportIn(UserExportTask uet) {
        exportTaskRepository.exportIn(uet);
    }

    /**
     * 检查此导出任务是否已经执行
     *
     * @param id 任务ID
     * @return false: 尚未执行, true: 已经执行过
     */
    public boolean checkExportIn(Long id) {
        UserExportTask data = exportTaskRepository.get(new QueryWrapper<UserExportTask>().eq("id", id));
//        if (data == null) {
//            return true; // 任务不存在视为已执行
//        }
        return data.getStatus() != ExportTaskStatus.Queue.getCode();
    }

    /**
     * 记录导出数据量
     *
     * @param id    任务ID
     * @param count 数据量
     */
    public void recordDataCount(Long id, Long count) {
        exportTaskRepository.recordDataCount(id, count);
    }

    /**
     * 判断当前导出的文件是否存在
     *
     * @param tempPath 当前导出文件路径
     * @return 是否存在
     */
    public boolean isFileExits(String tempPath) {
        Path path = Paths.get(tempPath);
        if (!Files.exists(path) || !Files.isDirectory(path)) {
            return false;
        }
        try (Stream<Path> paths = Files.list(path)) {
//            return paths.anyMatch(p -> p.toString().endsWith(".xls") || p.toString().endsWith(".xlsx"));
            return paths.anyMatch(p -> p.toString().endsWith(".xls"));
        } catch (Exception e) {
            log.error("检查文件是否存在时出错", e);
            return false;
        }
    }

    /**
     * 导出文件上传到阿里云OSS
     *
     * @param fileKey          文件Key
     * @param tempPath         临时路径
     * @param saveAbsolutePath 保存绝对路径
     * @param zipNamePrefix    压缩文件名前缀
     * @param exportTask       导出任务
     */
    public void uploadFile(String fileKey, String tempPath, String saveAbsolutePath,
                           String zipNamePrefix, UserExportTask exportTask) {
        if (!isFileExits(tempPath)) {
            exportTask.setDesc("生成失败，异常原因：【服务器异常】");
            failure(exportTask);
            return;
        }

        // 对生成的Excel进行压缩，并取得压缩后的文件名称
        String fileName = YaSuoJieYa.yaSuoFiles(zipNamePrefix, saveAbsolutePath, tempPath);
        log.info("压缩文件名前缀: {}, 保存路径: {}", zipNamePrefix, saveAbsolutePath);

        File file = new File(saveAbsolutePath + fileName);
        if (file.exists()) {
            exportTask.setDesc(".");
            // 删除临时导出目录
            deleteDirectory(tempPath);
        } else {
            exportTask.setDesc("..");
            //  重新压缩
            fileName = YaSuoJieYa.yaSuoFiles(zipNamePrefix, saveAbsolutePath, tempPath);
        }

        //  将压缩包上传到阿里云OSS
        // 原 C# 代码：
        var fileRes = uploadUtil.uploadFile(site_Upload, fileKey, saveAbsolutePath + fileName, AuthTypeEnum.SECRET);
        log.info("准备上传文件到OSS, fileKey: {}, fileName: {}", fileKey, fileName);

        //  处理上传结果
        if (!StringUtils.isEmpty(fileRes.getErr())) {
            FileUtil.del(saveAbsolutePath);
            exportTask.setDesc("生成失败，异常原因：【" + fileRes.getErr() + "】");
            failure(exportTask);
            return;
        }

        // 记录导出成功信息
        exportTask.setDesc("导出成功" + exportTask.getDesc());
        exportTask.setDownloadUrl(fileRes.getFullPath() + "?alias=" + fileName);
        success(exportTask);

        // 删除压缩文件
        try {
            deleteDirectory(saveAbsolutePath);
        } catch (Exception e) {
            log.error("删除压缩文件失败", e);
        }
    }

    /**
     * 递归删除目录
     *
     * @param directoryPath 目录路径
     */
    private void deleteDirectory(String directoryPath) {
        FileUtil.del(directoryPath);
    }
}
