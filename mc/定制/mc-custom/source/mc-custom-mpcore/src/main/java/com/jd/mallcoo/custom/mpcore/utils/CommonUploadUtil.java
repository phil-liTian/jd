package com.jd.mallcoo.custom.mpcore.utils;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.write.builder.ExcelWriterBuilder;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.mpcore.client.mpMallClient.MpServiceClient;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.io.File;
import java.util.List;
import java.util.function.BiFunction;

/**
 * @author : penghaiqing3
 * @date : 2022/12/7 17:22
 * @desc : 文件上传
 */
@Service
public class CommonUploadUtil {
    @Autowired
    private MpServiceClient mpServiceClient;

    @Value("${upload.service.url}")
    private String uploadServiceUrl;

    @Autowired
    private AsyncService asyncService;

    public <T> void exportExcel(List<T> list, AddExportRequest request,
                                String fileName, String fileType, Class<T> clazz) {
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(request.getExportType());
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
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
        asyncService.asyncDo(() -> {
            try {
                var localFilePath = "/tmp/plate/" + fileName;
//            var stream = ExcelUtil.Export(list,clazz,fileType);
//            ExcelUtil.createFile(localFilePath, stream);

                File file = new File(localFilePath);
                if (!file.getParentFile().exists()) {
                    file.getParentFile().mkdirs();
                }

                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                try {
                    EasyExcel.write(localFilePath, clazz).sheet("sheet1").doWrite(list);
                    com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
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
                    FileUtil.deleteDir(new File(localFilePath));
                }

            } catch (Exception ex) {

                ex.getMessage();


            }
        });
    }

    /**
     * 导出指定字段
     *
     * @param list
     * @param request
     * @param exportField
     * @param fileName
     * @param clazz
     * @param <T>
     */
    public <T> void exportExcel(List<T> list, AddExportRequest request, List<String> exportField,
                                String fileName, Class<T> clazz) {
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(request.getExportType());
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        if (export.code != 1) {
            throw new BizException(export.code, export.msg);
        }
        if (export.data.bizCode != 1) {
            throw new BizException(export.data.bizCode, export.data.msg);
        }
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
        asyncService.asyncDo(() -> {
            try {
                var localFilePath = "/tmp/export/" + fileName;
//            var stream = ExcelUtil.Export(list,clazz,fileType);
//            ExcelUtil.createFile(localFilePath, stream);

                File file = new File(localFilePath);
                if (!file.getParentFile().exists()) {
                    file.getParentFile().mkdirs();
                }
                if (!CollectionUtils.isEmpty(exportField)) {
                    EasyExcel.write(localFilePath, clazz).includeColumnFiledNames(exportField).registerWriteHandler(new CustomCellWriteHandler()).sheet("sheet1").doWrite(list);
                } else {
                    EasyExcel.write(localFilePath, clazz).registerWriteHandler(new CustomCellWriteHandler()).sheet("sheet1").doWrite(list);
                }
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                try {
                    com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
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
                    var updateExport = mpServiceClient.updateExport(updateExportRequest);
                    if (updateExport.code != 1) {
                        throw new BizException(updateExport.code, updateExport.msg);
                    }
                    if (updateExport.data.bizCode != 1) {
                        throw new BizException(updateExport.data.bizCode, updateExport.data.msg);
                    }
                    FileUtil.deleteDir(new File(localFilePath));
                }
            } catch (Exception ex) {
                throw new BizException(0, ex.getMessage());
            }
        });
    }


    /**
     * 排除指定字段导出
     *
     * @param list
     * @param request
     * @param excludeFields
     * @param fileName
     * @param clazz
     * @param <T>
     */
    public <T> void exportExcludeFieldsExcel(List<T> list, AddExportRequest request, List<String> excludeFields,
                                             String fileName, Class<T> clazz) {
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(request.getExportType());
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        if (export.code != 1) {
            throw new BizException(export.code, export.msg);
        }
        if (export.data.bizCode != 1) {
            throw new BizException(export.data.bizCode, export.data.msg);
        }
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
        asyncService.asyncDo(() -> {
            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            var localFilePath = "/tmp/export/" + fileName;
            try {
                File file = new File(localFilePath);
                if (!file.getParentFile().exists()) {
                    file.getParentFile().mkdirs();
                }
                if (!CollectionUtils.isEmpty(excludeFields)) {
                    EasyExcel.write(localFilePath, clazz).excludeColumnFiledNames(excludeFields).registerWriteHandler(new CustomCellWriteHandler()).sheet("sheet1").doWrite(list);
                } else {
                    EasyExcel.write(localFilePath, clazz).registerWriteHandler(new CustomCellWriteHandler()).sheet("sheet1").doWrite(list);
                }

                com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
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
                var updateExport = mpServiceClient.updateExport(updateExportRequest);
                if (updateExport.code != 1) {
                    throw new BizException(updateExport.code, updateExport.msg);
                }
                if (updateExport.data.bizCode != 1) {
                    throw new BizException(updateExport.data.bizCode, updateExport.data.msg);
                }
                FileUtil.deleteDir(new File(localFilePath));
            }
        });
    }


    /**
     * 导出指定字段
     *
     * @param list
     * @param finalDownloadId 导出id
     * @param exportField
     * @param fileName
     * @param clazz
     * @param <T>
     */
    public <T> void exportExcel(List<T> list, long finalDownloadId, List<String> exportField,
                                String fileName, Class<T> clazz) {
        try {
            var localFilePath = "/tmp/export/" + fileName;
            File file = new File(localFilePath);
            if (!file.getParentFile().exists()) {
                file.getParentFile().mkdirs();
            }
            if (!CollectionUtils.isEmpty(exportField)) {
                EasyExcel.write(localFilePath, clazz).includeColumnFiledNames(exportField).registerWriteHandler(new CustomCellWriteHandler()).sheet("sheet1").doWrite(list);
            } else {
                EasyExcel.write(localFilePath, clazz).registerWriteHandler(new CustomCellWriteHandler()).sheet("sheet1").doWrite(list);
            }
            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            try {
                com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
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
                var updateExport = mpServiceClient.updateExport(updateExportRequest);
                if (updateExport.code != 1) {
                    throw new BizException(updateExport.code, updateExport.msg);
                }
                if (updateExport.data.bizCode != 1) {
                    throw new BizException(updateExport.data.bizCode, updateExport.data.msg);
                }
                FileUtil.deleteDir(new File(localFilePath));
            }
        } catch (Exception ex) {
            throw new BizException(0, ex.getMessage());
        }
    }


    /**
     * 大数据导出
     */
    public <T> void exportBigDataExcel(String fileName, long totalDataCount, int pageSize, AddExportRequest request, Class<T> clazz, BiFunction<Integer, Integer, List<T>> fetchData) {

        int totalPages = (int) ((totalDataCount + pageSize - 1) / pageSize); // 计算总页数

        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(request.getExportType());
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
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
        asyncService.asyncDo(() -> {
            try {
                var localFilePath = "/tmp/plate/" + fileName;

                File file = new File(localFilePath);
                if (!file.getParentFile().exists()) {
                    file.getParentFile().mkdirs();
                }
                // 创建ExcelWriterBuilder
                ExcelWriterBuilder writerBuilder = EasyExcel.write(file, clazz);

                ExcelWriter excelWriter = writerBuilder.build();
                // 创建WriteSheet
                WriteSheet writeSheet = EasyExcel.writerSheet("sheet1").build();

                // 创建ExcelWriter
                try {
                    for (int i = 0; i < totalPages; i++) {
                        int pageNumber = i + 1;
                        List<T> dataList = fetchData.apply(pageNumber, pageSize);
                        // 写入数据
                        excelWriter.write(dataList, writeSheet);
                    }
                } finally {
                    // 确保ExcelWriter在使用完毕后关闭
                    if (excelWriter != null) {
                        excelWriter.finish();
                    }
                }

//                EasyExcel.write(localFilePath, clazz).sheet("sheet1").doWrite(list);

                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                try {
                    com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
                    FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
                    if (!StringUtils.isEmpty(fileRes.getErr())) {
                        updateExportRequest.setId(finalDownloadId);
                        updateExportRequest.setStatus(4);
                        updateExportRequest.setDesc("生成文件失败-上传失败：" + fileRes.getErr());
                    } else {
                        var downLoadUrl = fileRes.getFullPath() + "?alias=" + file.getName();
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
                    FileUtil.deleteDir(file);
                }

            } catch (Exception ex) {

                ex.getMessage();


            }
        });
    }


    /**
     * 生成表格文件上传oss
     * @param list
     * @param fileName
     * @param clazz
     * @return
     * @param <T>
     */
    public <T> String upload(List<T> list, String fileName, Class<T> clazz){

        try {
            var localFilePath = "/tmp/plate/" + fileName;

            File file = new File(localFilePath);
            if (!file.getParentFile().exists()) {
                file.getParentFile().mkdirs();
            }
            EasyExcel.write(localFilePath, clazz).sheet("sheet1").doWrite(list);
            try {
                com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
                FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
                if (!StringUtils.isEmpty(fileRes.getErr())) {
                    throw new  BizException(0,"上传失败：" + fileRes.getErr());
                } else {
                    return  fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                }
            } catch (Exception ex) {
                throw new  BizException(0,"上传失败：" + ex.getMessage());
            } finally {
                FileUtil.deleteDir(new File(localFilePath));
            }

        }catch (BizException ex){
            throw ex;
        }
        catch (Exception ex) {
            throw new  BizException(0,"生成文件失败：" + ex.getMessage());
        }
    }
}
