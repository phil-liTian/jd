package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.io.InputStream;
import java.net.URL;
import java.net.URLConnection;
import java.time.LocalDateTime;

/**
 * 文件下载控制器
 *
 * @author mallcoo
 */
@Slf4j
@RestController
@RequestMapping("/Download/")
@Tag(name = "文件下载管理")
@Deprecated
public class DownloadController {

    @Autowired
    private UserExportTaskService userExportTaskService;

    /**
     * 文件下载
     *
     * @param uniqueID 唯一标识
     * @param response HTTP响应
     * @throws IOException IO异常
     */
    @GetMapping("{uniqueID}")
    @Operation(summary = "文件下载")
    public void downloadFile(@PathVariable String uniqueID, HttpServletResponse response) throws IOException {
        UserExportTask data = userExportTaskService.getByUniqueID(uniqueID);
        if (data == null) {
            response.setContentType("text/plain; charset=utf-8");
            response.setStatus(200);
            response.getWriter().write("参数错误,未获取到指定数据");
            return;
        }

        // 超过30天不可下载
        if (data.getExportEndTime().plusDays(30).isBefore(LocalDateTime.now())) {
            response.setContentType("text/plain; charset=utf-8");
            response.setStatus(200);
            response.getWriter().write("文件已过期");
            return;
        }

        // 下载文件
        downloadFileFromUrl(data.getDownloadUrl(), response);
    }

    /**
     * 从URL下载文件
     *
     * @param fileUrl  文件URL
     * @param response HTTP响应
     */
    private void downloadFileFromUrl(String fileUrl, HttpServletResponse response) {
        try {
            URL url = new URL(fileUrl);
            URLConnection connection = url.openConnection();
            connection.setConnectTimeout(30000);
            connection.setReadTimeout(30000);

            String contentType = connection.getContentType();
            if (contentType == null) {
                contentType = "application/octet-stream";
            }

            response.setContentType(contentType);
            response.setHeader("Content-Disposition", "attachment; filename=\"download\"");

            try (InputStream in = connection.getInputStream()) {
                byte[] buffer = new byte[8192];
                int bytesRead;
                while ((bytesRead = in.read(buffer)) != -1) {
                    response.getOutputStream().write(buffer, 0, bytesRead);
                }
                response.getOutputStream().flush();
            }
        } catch (IOException e) {
            log.error("下载文件失败: {}", fileUrl, e);
            try {
                response.setContentType("text/plain; charset=utf-8");
                response.setStatus(500);
                response.getWriter().write("文件下载失败: " + e.getMessage());
            } catch (IOException ex) {
                log.error("写入错误响应失败", ex);
            }
        }
    }
}
