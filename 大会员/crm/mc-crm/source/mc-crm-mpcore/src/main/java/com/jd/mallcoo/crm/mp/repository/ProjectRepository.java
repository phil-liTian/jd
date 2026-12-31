package com.jd.mallcoo.crm.mp.repository;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.contract.response.dto.GroupProjectDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.repository.dao.ProjectMapper;
import com.jd.mallcoo.crm.pojo.Project;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@Repository
public class ProjectRepository extends ServiceImpl<ProjectMapper, Project> {

    @Resource
    private ProjectMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(Project project) {
        return super.save(project);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(Project project) {
        return super.updateById(project);
    }

    /**
     * 查询有效的项目
     *
     * @param id 项目id
     * @return
     */
    public Project selectById(@NotNull Long id) {
        return mapper.selectById(id);
    }

    /**
     * 查询集团下的项目集合（项目无对应的业务池）
     *
     * @param groupId             集团id
     * @param businessPoolType    业务池类型，项目必须无对应的业务池
     * @param availableProjectIds 有效的项目id列表
     * @return
     */
    public List<ProjectBase> selectBaseProjects(@NotNull Long groupId, Integer businessPoolType, List<Long> availableProjectIds) {
        return mapper.selectBaseProjects(groupId, businessPoolType, availableProjectIds);
    }

    /**
     * 查询所有项目
     *
     * @return
     */
    public List<ProjectBase> selectAllSimpleProjects(List<Long> availableProjectIds) {
        return mapper.selectAllSimpleProjects(availableProjectIds);
    }

    public List<ProjectBase> selectSimpleProjectByBusinessPoolId(Long businessPoolId) {
        return mapper.selectSimpleProjectByBusinessPoolId(businessPoolId);
    }

    /**
     * 分页查询项目集合
     *
     * @param param 查询参数
     * @return
     */
    public List<ProjectSimple> selectSimpleProjects(@NotNull ProjectSimplePageParam param) {
        return mapper.selectSimpleProjects(param);
    }

    /**
     * 统计项目数量
     *
     * @param param 统计条件
     * @return
     */
    public long countSimpleProject(@NotNull ProjectSimplePageParam param) {
        return mapper.countSimpleProject(param);
    }

    public int updateBusinessPoolIdForeach(@NotNull List<ProjectPoolInfo> projectPoolInfos) {
        return mapper.updateBusinessPoolIdForeach(projectPoolInfos);
    }

    /**
     * 判断集团下的项目名称是否存在
     *
     * @param groupId 集团id
     * @param name    项目名称
     * @return
     */
    public boolean isExistByNameUnderGroupId(@NotNull Long groupId, String name) {
        return mapper.isExistByNameUnderGroupId(groupId, name);
    }

    /**
     * 判断项目名称是否存在
     *
     * @param name 项目名称
     * @return
     */
    public boolean isExistByName(String name) {
        return mapper.isExistByName(name);
    }

    /**
     * 通过项目id集合查询项目名称
     *
     * @param projectIds 项目id集合
     * @return
     */
    public List<ProjectBase> selectProjectNamesById(List<Long> projectIds) {
        if (CollUtil.isEmpty(projectIds)) {
            return new ArrayList<>();
        }
        return mapper.selectProjectNamesById(projectIds);
    }

    /**
     * 查询业务池下的项目id列表
     *
     * @param businessPoolId 业务池id
     * @return
     */
    public List<Long> selectIdsByBusinessPoolId(Long businessPoolId) {
        return mapper.selectIdsByBusinessPoolId(businessPoolId);
    }

    /**
     * 批量查询项目
     *
     * @param projectIds 项目id列表
     * @return
     */
    public List<Project> selectByGroupIdAndIds(Long groupId, List<Long> projectIds) {
        return mapper.selectByGroupIdAndIds(groupId, projectIds);
    }

    public List<GroupProjectDTO> getMallListByQuery(GetMallListByQueryParam param) {
        return mapper.getMallListByQuery(param);
    }

    public Long getMallCountByQuery(GetMallListByQueryParam param) {
        return mapper.getMallCountByQuery(param);
    }

    public Long selectBonusPoolIdByProjectId(Long projectId) {
        return mapper.selectBonusPoolIdByProjectId(projectId);
    }

    public List<ProjectBase> getListByBonusPoolIds(Long groupId, List<Long> poolIds) {
        return mapper.getListByBonusPoolIds(groupId, poolIds);
    }

    public List<Project> queryListByGroupId(Long groupId) {
        //return mapper.selectListByGroupId(groupId);
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        queryWrapper.eq(Project::getGroupId, groupId)
                .ne(Project::getBizStatus, BizStatusEnum.DELETED.getCode());
        List<Project> projectList = mapper.selectList(queryWrapper);
        return projectList;
    }

}
