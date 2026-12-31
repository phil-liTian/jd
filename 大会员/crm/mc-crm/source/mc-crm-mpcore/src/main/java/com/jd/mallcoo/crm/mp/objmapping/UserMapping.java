package com.jd.mallcoo.crm.mp.objmapping;

import com.google.common.collect.Lists;
import com.jd.mallcoo.crm.mp.contract.request.UserPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserWrapper2DTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.es.entity.ESUser;
import com.jd.mallcoo.crm.pojo.User;
import org.apache.commons.lang3.StringUtils;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
@Mapper
public interface UserMapping {
    UserMapping INSTANCE = Mappers.getMapper(UserMapping.class);

    UserDTO toDTO(User user);

    UserWrapperDTO toDTO(UserWrapper user);

    UserWrapperPageParam toPageParam(UserPageQueryRequest request);

    Page<UserWrapperDTO> toPageResponse(Page<UserWrapper> data);

    UserWrapper2 toWrapper2(User user);

    UserWrapper2DTO toWrapper2DTO(UserWrapper2 user);

    List<UserWrapper> toWrapperList(List<UserDataWrapper> users);

    default UserWrapper toUserWrapper(UserDataWrapper data) {
        if (data == null) {
            return null;
        }

        UserWrapper result = new UserWrapper();
        result.setActivedProjects(Lists.newArrayList());
        result.setId(data.getId());
        result.setGroupId(data.getGroupId());
        result.setProjectId(data.getProjectId());
        result.setMobile(data.getMobile());
        result.setNickName(data.getNickName());
        result.setAvatar(data.getAvatar());
        result.setBlackOrWhite(data.getBlackOrWhite());
        result.setDataSource(data.getDataSource());
        result.setBusinessSourceId(data.getBusinessSourceId());
        result.setBusinessSourceData(data.getBusinessSourceData());
        result.setOriginSystem(data.getOriginSystem());
        result.setCreaterId(data.getCreaterId());
        result.setCreater(data.getCreater());
        result.setCreateTime(data.getCreateTime());
        result.setUpdaterId(data.getUpdaterId());
        result.setUpdater(data.getUpdater());
        result.setUpdateTime(data.getUpdateTime());
        result.setBizStatus(data.getBizStatus());
        result.setIsDelete(data.getIsDelete());

        List<ProjectBase> projects = new ArrayList<>();
        if (StringUtils.isNotEmpty(data.getProjectIds()) && StringUtils.isNotEmpty(data.getProjectNames())) {
            String[] projectIds = data.getProjectIds().split(",");
            String[] projectNames = data.getProjectNames().split(",");
            if (projectIds.length - projectNames.length == 0) {
                for (int i = 0; i < projectIds.length; i++) {
                    ProjectBase project = new ProjectBase();
                    project.setId(Long.valueOf(projectIds[i]));
                    project.setName(projectNames[i]);
                    projects.add(project);
                }
                result.setActivedProjects(projects);
            }
        }

        return result;
    }

    UserDataWrapper toUserDataWrapper(ESUser item);
}
