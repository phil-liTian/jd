package com.jd.mallcoo.crm.service;

import java.text.MessageFormat;
import java.time.LocalDateTime;

import com.jd.mallcoo.crm.client.CrmRiskApi;
import com.jd.mallcoo.crm.client.vo.RiskSettingResult;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.ResultVOUtil;
import com.jd.mallcoo.crm.contract.request.ExportTaskSaveRequest;
import com.jd.mallcoo.crm.contract.response.dto.GroupDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.ExportTaskRepository;
import com.jd.mallcoo.crm.repository.GroupRepository;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.swing.text.StyledEditorKit;
import java.util.ArrayList;
import java.util.List;

/**
 * @author zzc
 */
@Service
public class GroupService {
    @Autowired
    private ProjectRepository projectRepo;
    @Autowired
    private GroupRepository groupRepo;
    @Autowired
    private CrmRiskApi crmRiskApi;
    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private ExportTaskRepository exportTaskRepository;

    public List<GroupDTO> getGroupList() {
        List<Long> groupIds = projectRepo.getGroupIds();
        List<Organize> groups = groupRepo.getByIds(groupIds);
        List<GroupDTO> dtoList = new ArrayList<>();
        for (Organize o : groups) {
            GroupDTO dto = new GroupDTO();
            dto.setGroupId(o.getId());
            dto.setGroupName(o.getName());
            dtoList.add(dto);
        }
        return dtoList;
    }

    /**
     * 查询风控基础设置-集团层
     *
     * @param groupId
     * @return
     */
    public RiskSettingResult getRiskSetting(Long groupId) {
        ResultVO<BizResult<RiskSettingResult>> riskCheckRes = crmRiskApi.getRiskSetting(groupId);
        return ResultVOUtil.getData(riskCheckRes);
    }

    public Boolean exportTaskInsert(ExportTaskSaveRequest request) {
        Organize organize = groupRepo.getById(request.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        Project project = new Project();
        if (request.getProjectId() != null && request.getProjectId() != 0L) {
            project = projectRepository.selectById(request.getProjectId());
            if (project == null) {
                throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
            }
            request.setGroupId(project.getGroupId());
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(request.getSqlWhere().toString());
        task.setGroupId(request.getGroupId());
        task.setProjectId(request.getProjectId());
        task.setTaskType(request.getTaskType());
        task.setTaskName(request.getTaskName());
        if (request.getProjectId() != null && request.getProjectId() != 0L) {
            task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        } else {
            task.setExportDataSource(organize.getName());
        }
        task.setPageSize(request.getPageSize());
        task.setExportCount(request.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(request.getDataControl());
        task.setCreater(request.getCreater());
        task.setDownloadDesc(request.getDownloadDesc());
        task.setCreaterId(request.getCreaterId());
        task.setExportDataSource(request.getExportDataSource());
        exportTaskRepository.insert(task);
        return true;

    }

}
