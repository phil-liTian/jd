package com.jd.paas.custom.mp.core.service;

import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.mall.contract.service.*;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.mp.core.client.mp.ExportResultDTO;
import com.jd.paas.custom.mp.core.client.mp.MpServiceClient;
import jodd.io.FileUtil;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.io.File;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;

/**
 * @Author penghaiqing3
 * @Date 2025/2/28 11:47
 * @Desc 下载服务
 */
@Service
@Slf4j
public class DownloadService {
    @Autowired
    private MpServiceClient mpServiceClient;

    @Value("${upload.service.url}")
    private String uploadServiceUrl;

    @Autowired
    private ExecutorService threadPoolExecutor;

    public <T> void exportExcel(List<T> list, AddExportRequest request,
                                String fileName, Class<T> clazz) {
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(request.getExportType());
        ResultVO<BizResult<ExportResultDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        if (export.code == 1 && export.data.bizCode == 1 && export.data.getData() != null) {
            downloadId = export.data.getData().getId();
        } else {
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(request);
            if (bizResultResultVO.code == 0 || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                throw new BizException(0, bizResultResultVO.data.getMsg());
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }
        long finalDownloadId = downloadId;
        CompletableFuture.runAsync(()->{
            syncUploadCenter(list, fileName, clazz, finalDownloadId);
        },threadPoolExecutor);
    }

    private <T> void syncUploadCenter(List<T> list, String fileName, Class<T> clazz, long finalDownloadId) {
        try {
            var localFilePath = "/tmp/students/" + fileName;
            File file = new File(localFilePath);
            if (!file.getParentFile().exists()) {
                file.getParentFile().mkdirs();
            }
            EasyExcel.write(localFilePath, clazz).sheet("sheet1").doWrite(list);

            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            try {
                UploadUtil uploadUtil = new UploadUtil();
                FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
                if (!StringUtils.isEmpty(fileRes.getErr())) {
                    updateExportRequest.setId(finalDownloadId);
                    updateExportRequest.setStatus(4);
                    updateExportRequest.setDesc("生成文件失败-上传失败：" + fileRes.getErr());
                } else {
                    var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                    updateExportRequest.setId(finalDownloadId);
                    updateExportRequest.setStatus(3);
                    updateExportRequest.setDownloadUrl(downLoadUrl);
                }
            } catch (Exception ex) {
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("生成文件失败-上传失败：" + ex.getMessage());
            } finally {
                mpServiceClient.updateExport(updateExportRequest);
                FileUtil.delete(new File(localFilePath));
            }

        } catch (Exception ex) {
            log.error("下载中心:"+ex.getMessage(),ex);
        }
    }
}
