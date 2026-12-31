package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.contract.response.dto.GroupProjectDTO;
import com.jd.mallcoo.crm.domain.GetMallListByQueryParam;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.dao.ProjectMapper;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author zzc
 */
@Repository
public class ProjectRepository extends ServiceImpl<ProjectMapper, Project> {
    @Resource
    private ProjectMapper projectMapper;

    public Project selectById(Long projectId) {
        return projectMapper.selectById(projectId);
    }

    public List<Project> getProjectList(Long memberPoolId, List<Long> ids) {
        QueryWrapper<Project> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(Project::getMemberPoolId, memberPoolId)
                .in(Project::getId, ids);
        return projectMapper.selectList(queryWrapper);
    }

    public void update(Project project) {
        projectMapper.updateById(project);
    }

    public List<Project> getProjectList(long bonusPoolId) {
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        queryWrapper.eq(Project::getBonusPoolId, bonusPoolId);
        List<Project> list = projectMapper.selectList(queryWrapper);
        return list;
    }

    public List<Project> getProjectGroupIdListNormal(long groupId) {
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        queryWrapper.eq(Project::getGroupId, groupId)
                .eq(Project::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<Project> list = projectMapper.selectList(queryWrapper);
        return list;
    }

    public List<Project> getProjectListNormal(long bonusPoolId) {
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        queryWrapper.eq(Project::getBonusPoolId, bonusPoolId)
                .eq(Project::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<Project> list = projectMapper.selectList(queryWrapper);
        return list;
    }

    public List<Project> getProjectNORMALList(long bonusPoolId) {
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        queryWrapper.eq(Project::getBonusPoolId, bonusPoolId)
                .eq(Project::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<Project> list = projectMapper.selectList(queryWrapper);
        return list;
    }


    public List<Long> getGroupIds() {
        return projectMapper.getGroupIds();
    }

    public List<Project> getByGroupIds(List<Long> groupIds) {
        if (CollectionUtils.isEmpty(groupIds)) {
            return new ArrayList<>();
        }
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        queryWrapper.in(Project::getGroupId, groupIds);
        return projectMapper.selectList(queryWrapper);
    }

    public List<Project> getSingleProjectList() {
        return projectMapper.getSingleProjectList();
    }

    public List<Project> getAllProjectList() {
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        return projectMapper.selectList(queryWrapper);
    }

    public List<Project> getMallListByIds(List<Long> mallIds) {
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        queryWrapper.ne(Project::getBizStatus, BizStatusEnum.DELETED.getCode());
        queryWrapper.in(Project::getId, mallIds);
        return projectMapper.selectList(queryWrapper);
    }

    public Project getMallById(Long mallId) {
        LambdaQueryWrapper<Project> queryWrapper = new QueryWrapper<Project>().lambda();
        queryWrapper.eq(Project::getId, mallId).last("limit 1");
        return projectMapper.selectOne(queryWrapper);
    }

    public List<GroupProjectDTO> getMallListByQuery(GetMallListByQueryParam param) {
        return projectMapper.getMallListByQuery(param);
    }

    public Long getMallCountByQuery(GetMallListByQueryParam param) {
        return projectMapper.getMallCountByQuery(param);
    }

    public List<Project> getProjectsByGroupId(Long groupId) {
        LambdaQueryWrapper<Project> queryWrapper = new LambdaQueryWrapper<Project>()
                .eq(Project::getGroupId, groupId)
                .in(Project::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return projectMapper.selectList(queryWrapper);
    }
}
