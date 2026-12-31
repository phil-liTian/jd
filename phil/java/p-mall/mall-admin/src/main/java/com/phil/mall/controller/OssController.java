package com.phil.mall.controller;

import com.phil.mall.common.api.CommonResult;
import com.phil.mall.dto.MultipartCompleteResult;
import com.phil.mall.dto.MultipartInitResult;
import com.phil.mall.dto.MultipartPart;
import com.phil.mall.dto.OssUploadResult;
import com.phil.mall.service.OssService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.ResponseBody;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;
import java.util.List;

@Controller
@RequestMapping("/oss")
public class OssController {

    private static final Logger LOGGER = LoggerFactory.getLogger(OssController.class);

    @Autowired
    private OssService ossService;

    @PostMapping("/upload")
    @ResponseBody
    public CommonResult<OssUploadResult> upload(@RequestParam("file") MultipartFile file) {
        try {
            OssUploadResult result = ossService.upload(file);
            return CommonResult.success(result);
        } catch (IllegalArgumentException e) {
            LOGGER.warn("OSS 上传参数错误: {}", e.getMessage());
            return CommonResult.validateFailed(e.getMessage());
        } catch (Exception e) {
            LOGGER.error("OSS 上传失败", e);
            return CommonResult.failed(e.getMessage());
        }
    }

    @PostMapping("/multipart/init")
    @ResponseBody
    public CommonResult<MultipartInitResult> initMultipart(@RequestParam("fileName") String fileName) {
        try {
            return CommonResult.success(ossService.initMultipart(fileName));
        } catch (IllegalArgumentException e) {
            LOGGER.warn("OSS 分片初始化参数错误: {}", e.getMessage());
            return CommonResult.validateFailed(e.getMessage());
        } catch (Exception e) {
            LOGGER.error("OSS 分片初始化失败", e);
            return CommonResult.failed(e.getMessage());
        }
    }

    @PostMapping("/multipart/upload")
    @ResponseBody
    public CommonResult<MultipartPart> uploadPart(
            @RequestParam("uploadId") String uploadId,
            @RequestParam("partNum") int partNum,
            @RequestParam("file") MultipartFile file) {
        try (InputStream in = file.getInputStream()) {
            return CommonResult.success(ossService.uploadPart(uploadId, partNum, in, file.getSize()));
        } catch (IllegalArgumentException e) {
            LOGGER.warn("OSS 分片上传参数错误: {}", e.getMessage());
            return CommonResult.validateFailed(e.getMessage());
        } catch (IOException e) {
            LOGGER.error("OSS 分片上传读取流失败", e);
            return CommonResult.failed("读取分片失败: " + e.getMessage());
        } catch (Exception e) {
            LOGGER.error("OSS 分片上传失败", e);
            return CommonResult.failed(e.getMessage());
        }
    }

    @GetMapping("/multipart/parts")
    @ResponseBody
    public CommonResult<List<MultipartPart>> listParts(@RequestParam("uploadId") String uploadId) {
        try {
            return CommonResult.success(ossService.listParts(uploadId));
        } catch (IllegalArgumentException e) {
            LOGGER.warn("OSS 查询分片参数错误: {}", e.getMessage());
            return CommonResult.validateFailed(e.getMessage());
        } catch (Exception e) {
            LOGGER.error("OSS 查询分片失败", e);
            return CommonResult.failed(e.getMessage());
        }
    }

    @PostMapping("/multipart/complete")
    @ResponseBody
    public CommonResult<MultipartCompleteResult> completeMultipart(
            @RequestParam("uploadId") String uploadId,
            @org.springframework.web.bind.annotation.RequestBody List<MultipartPart> parts) {
        try {
            return CommonResult.success(ossService.completeMultipart(uploadId, parts));
        } catch (IllegalArgumentException e) {
            LOGGER.warn("OSS 完成分片参数错误: {}", e.getMessage());
            return CommonResult.validateFailed(e.getMessage());
        } catch (Exception e) {
            LOGGER.error("OSS 完成分片失败", e);
            return CommonResult.failed(e.getMessage());
        }
    }

    @DeleteMapping("/multipart/abort")
    @ResponseBody
    public CommonResult<Void> abortMultipart(@RequestParam("uploadId") String uploadId) {
        try {
            ossService.abortMultipart(uploadId);
            return CommonResult.success(null);
        } catch (Exception e) {
            LOGGER.error("OSS 取消分片失败", e);
            return CommonResult.failed(e.getMessage());
        }
    }
}
