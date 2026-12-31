package com.jd.mallcoo.invoicecenter.mp.core.service;

import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.invoicecenter.common.exception.BizException;
import com.jd.mallcoo.invoicecenter.common.utils.FileUtil;
import com.jd.mallcoo.invoicecenter.common.utils.async.AsyncService;
import com.jd.mallcoo.mall.contract.client.MPServiceClient;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.io.File;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/8/16 11:20
 * @desc : 猫酷导出服务
 */
@Service
public class MallcooExportService {

    @Autowired
    private MPServiceClient exportClient;

    @Value("${upload.service.url}")
    private String uploadServiceUrl;
    @Value("${oss.visitUrl}")
    private String ossVisitUrl;

    @Autowired
    private AsyncService asyncService;

    public <T> void exportExcel(List<T> list, AddExportRequest request,
                                String fileName, Class<T> clazz)
    {
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(request.getExportType());
        ResultVO<BizResult<ExportDTO>> export = exportClient.getExport(getExportRequest);
        long downloadId  = 0;
        if(export.code == 1 && export.data.bizCode == 1 && export.data.getData()!=null)
        {
            downloadId = export.data.getData().getId();
        }
        else{
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = exportClient.addExport(request);
            if(bizResultResultVO.code == 0 || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null){
                throw new BizException(0, bizResultResultVO.data.getMsg());
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if(downloadId == 0)
            {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }
        long finalDownloadId = downloadId;
        asyncService.asyncDo(()->{
            try {
                var localFilePath = "/tmp/plate/" + fileName ;

                File file = new File(localFilePath);
                if(!file.getParentFile().exists()){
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
                        var downLoadUrl = ossVisitUrl+"public/"+fileRes.getFilePath().replaceAll("/","")
                                + "?alias=" + new File(localFilePath).getName();
                        // var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                        updateExportRequest.setId(finalDownloadId);
                        updateExportRequest.setStatus(3);
                        updateExportRequest.setDownloadUrl(downLoadUrl);
                    }
                } catch (Exception ex) {
                    updateExportRequest.setId(finalDownloadId);
                    updateExportRequest.setStatus(4);
                    updateExportRequest.setDesc("生成文件失败-上传失败：" + ex.getMessage());
                } finally {
                    exportClient.updateExport(updateExportRequest);
                    FileUtil.deleteDir(new File(localFilePath));
                }
            }catch (Exception ex){
                ex.getMessage();
            }
        });
    }
}
