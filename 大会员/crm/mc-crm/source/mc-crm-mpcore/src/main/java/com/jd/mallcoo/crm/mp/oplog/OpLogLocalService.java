package com.jd.mallcoo.crm.mp.service.oplog;

import cn.hutool.core.collection.CollectionUtil;
import com.jd.mallcoo.crm.mp.contract.request.OpLogCustomDiffRequest;
import com.jd.mallcoo.crm.mp.contract.request.OpLogDefaultDiffRequest;
import com.jd.mallcoo.crm.mp.contract.request.OpLogPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpLogDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OrganizeBase;
import com.jd.mallcoo.crm.mp.domain.ProjectBase;
import com.jd.mallcoo.crm.mp.objmapping.OpLogMapping;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.mp.repository.mongo.dao.OpLogDao;
import com.jd.mallcoo.crm.mp.service.OpLogService;
import com.jd.mallcoo.crm.pojo.OpLog;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * 操作日志
 *
 * @author yuanchengman
 * @date 2021-04-07
 */
@Service
public class OpLogLocalService implements OpLogService {

    @Autowired
    private OpLogDao opLogDao;

    @Autowired
    private OrganizeRepository organizeRepository;

    @Autowired
    private ProjectRepository projectRepository;

    @Override
    public boolean isCloudDeploy() {
        return false;
    }

    /**
     * 查询操作日志详情
     *
     * @param id 操作日志id
     * @return
     */
    public OpLogDTO getDetail(@NotBlank @NotNull String id) {
        OpLog opLog = opLogDao.getDetail(id);
        if (opLog == null) {
            return null;
        }

        OpLogDTO dto = OpLogMapping.INSTANCE.toDTO(opLog);

        buildGroupName(dto);
        buildProjectName(dto);

        return dto;
    }

    /**
     * 分页查询操作日志列表
     *
     * @param request
     * @return
     */
    public Page<OpLogDTO> getPageList(@NotNull OpLogPageRequest request) {
        Page<OpLog> pageList = opLogDao.getPageList(OpLogMapping.INSTANCE.toPageParam(request));
        Page<OpLogDTO> pageDto = OpLogMapping.INSTANCE.toPageDTO(pageList);

        buildGroupNames(pageDto.getList());
        buildProjectNames(pageDto.getList());

        return pageDto;
    }

    /**
     * 查询指定的日志详情及前一条日志详情
     *
     * @param request
     * @return
     */
    public List<OpLogDTO> getDefaultDiff(@NotNull OpLogDefaultDiffRequest request) {
        List<OpLog> list = opLogDao.getList(request.getId(), request.getBizRefId(), request.getTableName(), request.getOperateTime());
        List<OpLogDTO> dtos = OpLogMapping.INSTANCE.toListDTO(list);

        buildGroupNames(dtos);
        buildProjectNames(dtos);

        return dtos;
    }

    /**
     * 查询指定的两条日志详情
     *
     * @param request
     * @return
     */
    public List<OpLogDTO> getCustomDiff(OpLogCustomDiffRequest request) {
        List<OpLog> list = opLogDao.getList(request.getFirstId(), request.getSecondId());
        List<OpLogDTO> dtos = OpLogMapping.INSTANCE.toListDTO(list);

        buildGroupNames(dtos);
        buildProjectNames(dtos);

        return dtos;
    }

    private void buildProjectName(OpLogDTO opLog) {
        if (opLog.getProjectId() != null && StringUtils.isEmpty(opLog.getProjectName())) {
            Project project = projectRepository.getById(opLog.getProjectId());
            opLog.setProjectName(project == null ? null : project.getPjName());
        }
    }

    private void buildGroupName(OpLogDTO opLog) {
        if (opLog.getGroupId() != null && StringUtils.isEmpty(opLog.getGroupName())) {
            Organize organize = organizeRepository.getById(opLog.getGroupId());
            opLog.setGroupName(organize == null ? null : organize.getName());
        }
    }

    private void buildGroupNames(List<OpLogDTO> opLogs) {
        if (CollectionUtil.isEmpty(opLogs)) {
            return;
        }
        List<Long> groupIds = opLogs.stream()
                .map(OpLogDTO::getGroupId)
                .filter(Objects::nonNull).distinct().collect(Collectors.toList());
        List<OrganizeBase> groups = organizeRepository.listAllOrganizes(groupIds);
        if (CollectionUtil.isEmpty(groups)) {
            return;
        }

        opLogs.forEach(t -> {
            OrganizeBase group = groups.stream().filter(g -> g.getId().equals(t.getGroupId()))
                    .findFirst().orElse(new OrganizeBase());
            t.setGroupName(group.getName());
        });
    }

    private void buildProjectNames(List<OpLogDTO> opLogs) {
        if (CollectionUtil.isEmpty(opLogs)) {
            return;
        }
        List<Long> projectIds = opLogs.stream()
                .map(OpLogDTO::getProjectId)
                .filter(Objects::nonNull).distinct().collect(Collectors.toList());
        List<ProjectBase> projects = projectRepository.selectAllSimpleProjects(projectIds);
        if (CollectionUtil.isEmpty(projects)) {
            return;
        }

        opLogs.forEach(t -> {
            ProjectBase project = projects.stream().filter(g -> g.getId().equals(t.getProjectId()))
                    .findFirst().orElse(new ProjectBase());
            t.setProjectName(project.getName());
        });
    }
}
