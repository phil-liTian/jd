package com.jd.mallcoo.tuan.task.core.job;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.utils.ResponseUtil;
import com.jd.mallcoo.tuan.pojo.mongo.ExportTask;
import com.jd.mallcoo.tuan.service.contract.dto.DesensitizationModel;
import com.jd.mallcoo.tuan.task.core.client.MpAuthApiClient;
import com.jd.mallcoo.tuan.task.core.client.response.CMSUserDTO;
import com.jd.mallcoo.tuan.task.core.component.ExportProviderFactory;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import com.jd.mallcoo.tuan.task.core.repository.mongo.ExportTaskRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.List;

@Service
public class ExportTaskJob {

    private static final Logger log = LoggerFactory.getLogger(ExportTaskJob.class);

    @Autowired
    private ExportTaskRepository exportTaskRepository;
    @Autowired
    private ExportProviderFactory exportProviderFactory;
    @Autowired
    private MpAuthApiClient mpAuthApiClient;

    public void execute() {
        List<ExportTask> preTasks = exportTaskRepository.getPreTasks(1);
        if (preTasks !=null && preTasks.size()>0) {
            doWork(preTasks.get(0));
        }
    }

    public void doWork(ExportTask task) {
        try {
            ExportProvider<?> provider = exportProviderFactory.getService(task.getExportType());
            DesensitizationModel desensitizationModel = new DesensitizationModel();
            if (provider.needDesensitization()) {
                ResultVO<CMSUserDTO> resultVO = mpAuthApiClient.getById(task.getCreatorId());
                CMSUserDTO cmsUserDTO = ResponseUtil.getDataOrNull(resultVO);
                if (cmsUserDTO != null) {
                    desensitizationModel = isHasOperatePermission(cmsUserDTO, true);
                }
            }
            String url = provider.export(task.getQueryModel(), desensitizationModel);
            task.success(url);
            exportTaskRepository.updateById(task);
        } catch (Exception ex) {
            log.error("", ex);
            task.failed(ex.getMessage());
            exportTaskRepository.updateById(task);
        }
    }

    public DesensitizationModel isHasOperatePermission(CMSUserDTO cmsUser, boolean isExport) {
        boolean isSName = false;
        boolean isSIdCardNumber = false;
        boolean isSMobile = false;
        boolean isSHomeAddress = false;
        boolean isSEmail = false;
        boolean isSCarNumber = false;
        boolean isNickName = false;

        if (cmsUser.getId() > 0
                && cmsUser.getDataPermission() != null
                && cmsUser.getDataPermission().isSensitiveFieldControl()
                && cmsUser.getDataPermission().getSensitiveFieldNameList() != null && !cmsUser.getDataPermission().getSensitiveFieldNameList().isEmpty()) {
            boolean isDeclare = false;
            if (isExport) {
                if (cmsUser.getDataPermission().isSensitiveFieldExport()) {
                    isDeclare = true;
                }
            } else {
                if (cmsUser.getDataPermission().isSensitiveFieldQuery()) {
                    isDeclare = true;
                }
            }
            if (isDeclare) {
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("Name")) {
                    isSName = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("IdCardNumber")) {
                    isSIdCardNumber = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("Mobile")) {
                    isSMobile = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("HomeAddress")) {
                    isSHomeAddress = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("Email")) {
                    isSEmail = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("CarNumber")) {
                    isSCarNumber = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("NickName")) {
                    isNickName = true;
                }
            }
        }
        return new DesensitizationModel(
                isSName,
                isSIdCardNumber,
                isSMobile,
                isSHomeAddress,
                isSEmail,
                isSCarNumber,
                isNickName
        );
    }
}
