package com.jd.mallcoo.crm.mp.objmapping;
import com.google.common.collect.Lists;


import com.jd.mallcoo.crm.mp.contract.request.OrganizePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OrganizeBaseDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.OrganizeDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.OrganizeSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.pojo.Organize;
import org.apache.commons.lang3.StringUtils;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@Mapper
public interface OrganizeMapping {
    OrganizeMapping INSTANCE = Mappers.getMapper(OrganizeMapping.class);

    OrganizeSimpleDTO toDTO(OrganizeSimple organizeSimple);

    OrganizeDTO toDTO(Organize organize);

    Page<OrganizeSimpleDTO> toPageResponse(Page<OrganizeSimple> data);

    OrganizeSimplePageParam toPageParam(OrganizePageQueryRequest request);

    OrganizeBaseDTO toDTO(OrganizeBase base);

    List<OrganizeBaseDTO> toDTO(List<OrganizeBase> list);

    List<OrganizeSimple> toSimpleList(List<OrganizeDataSimple> simples);

    default OrganizeSimple toSimple(OrganizeDataSimple data){
        if (data == null) {
            return null;
        }

        OrganizeSimple simple = new OrganizeSimple();
        simple.setId(data.getId());
        simple.setName(data.getName());
        simple.setBusinessPoolType(data.getBusinessPoolType());
        simple.setOgDesc(data.getOgDesc());

        List<ProjectBase> projects = new ArrayList<>();
        if (StringUtils.isNotEmpty(data.getProjectIds())) {
            String[] projectIds = data.getProjectIds().split(",");
            String[] projectNames = data.getProjectNames().split(",");
            if (projectIds.length - projectNames.length == 0) {
                for (int i = 0; i < projectIds.length; i++) {
                    ProjectBase project = new ProjectBase();
                    project.setId(Long.valueOf(projectIds[i]));
                    project.setName(projectNames[i]);
                    projects.add(project);
                }
                simple.setProjects(projects);
            }
        }

        return simple;
    }
}
