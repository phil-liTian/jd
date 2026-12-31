package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.service.BonusHistoryUserService;
import com.jd.mallcoo.crm.mp.service.UserService;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.core.io.ClassPathResource;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;
import javax.servlet.http.HttpServletResponse;
import java.io.*;
import java.net.URLEncoder;
import java.util.HashMap;
import java.util.Map;

/**
 * 下载中心
 *
 * @author YUANCHENGMAN
 * @date 2020-09-29
 */
@RestController
@Api(tags = "下载中心")
@CheckMaint("XTCRM3.0")
public class DownloadController {

    private static final Logger LOGGER = LoggerFactory.getLogger(DownloadController.class);

    private static final String ZIP_CONTENT_TYPE = "application/x-zip-compressed";

    private static final Map<String, String> templateFileMaps = new HashMap<>() {
        {
            put("category", "static/业态数据导入模板.xlsx");
            put("shop", "static/商户数据导入模板.xlsx");
            put("gradeWhiteList", "static/降级白名单导入模板.xlsx");
        }
    };

    @Resource
    private UserService userService;

    @Resource
    private BonusHistoryUserService bonusHistoryUserService;

    @GetMapping("/download/template")
    @ApiOperation("下载模板")
    @ApiImplicitParam(dataType = "query", name = "type", value = "模板类型，业态：category，商户：shop，降级白名单：gradeWhiteList", required = true)
    public void downloadTemplate(@RequestParam String type, HttpServletResponse response) throws Exception {
        if (!templateFileMaps.containsKey(type)) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }
        String filePath = templateFileMaps.get(type);
        //File file = ResourceUtils.getFile(ResourceUtils.CLASSPATH_URL_PREFIX + filePath);
        ClassPathResource resource = new ClassPathResource(filePath);
        InputStream inputStream = resource.getInputStream();
        String fileName = filePath.split("/")[1];
        
        writeFile(response, "application/octet-stream", inputStream, fileName);
    }

    private void writeFile(HttpServletResponse response, String contentType, File file) throws IOException {
        // 配置文件下载
        response.setHeader("content-type", contentType);
        response.setContentType(contentType);
        // 下载文件能正常显示中文
        response.setHeader("Content-Disposition", "attachment;filename=" + URLEncoder.encode(file.getName(), "UTF-8"));
        // 实现文件下载
        FileInputStream fis = new FileInputStream(file);
        write(response, fis);
    }

    private void writeFile(HttpServletResponse response, String contentType, InputStream inputStream, String fileName) throws IOException {
        // 配置文件下载
        response.setHeader("content-type", contentType);
        response.setContentType(contentType);
        // 下载文件能正常显示中文
        response.setHeader("Content-Disposition", "attachment;filename=" + URLEncoder.encode(fileName, "UTF-8"));
        // 实现文件下载
        write(response, inputStream);
    }

    private void write(HttpServletResponse response, InputStream fis) {
        byte[] buffer = new byte[1024];
        BufferedInputStream bis = null;
        try {
            bis = new BufferedInputStream(fis);
            OutputStream os = response.getOutputStream();
            int i = bis.read(buffer);
            while (i != -1) {
                os.write(buffer, 0, i);
                i = bis.read(buffer);
            }
        } catch (Exception e) {
            LOGGER.error("downloadTemplateError", e);
            throw new BizException(MpBizCodeEnum.DOWNLOAD_TEMPLATE_FAILED);
        } finally {
            if (bis != null) {
                try {
                    bis.close();
                } catch (IOException e) {
                    e.printStackTrace();
                }
            }
            if (fis != null) {
                try {
                    fis.close();
                } catch (IOException e) {
                    LOGGER.error("downloadTemplateError", e);
                }
            }
        }
    }
}
