package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.BonusPool.GetBonusPoolPageRequest;
import com.jd.mallcoo.crm.mp.contract.request.BusinessPoolListQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.BusinessPoolPageQuery2Request;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusPoolInfoDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.GetBonusPoolPageDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.domain.*;
import org.apache.commons.lang3.StringUtils;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@Mapper
public interface BusinessPoolMapping {

    BusinessPoolMapping INSTANCE = Mappers.getMapper(BusinessPoolMapping.class);

    BusinessPoolWrapperDTO toWrapperDTO(BusinessPoolWrapper wrapper);

    BusinessPoolSimpleDTO toSimpleDTO(BusinessPoolSimple pool);

    BusinessPoolSimple2DTO toSimpleDTO(BusinessPoolSimple2 pool);

    List<BusinessPoolSimpleDTO> toSimpleDTO(List<BusinessPoolSimple> list);

    List<BusinessPoolSimple2DTO> toSimple2DTO(List<BusinessPoolSimple2> list);

    BusinessPoolPageParam toParam(BusinessPoolListQueryRequest request);

    GetBonusPoolPageDTO toBonusPoolPageDTOList(BonusPoolSimple simple);

    List<GetBonusPoolPageDTO> toBonusPoolPageDTOList(List<BonusPoolSimple> list);

    BonusPoolInfoDTO toBonusPollInfoDTO(BonusPoolSimple simple);

    BonusPoolPageParam toBonusPoolPageParam(GetBonusPoolPageRequest request);

    BusinessPoolPageQuery2Param toParam2(BusinessPoolPageQuery2Request request);

    Page<BusinessPoolWrapper2DTO> toPage2(Page<BusinessPoolWrapper2> data);

    BusinessPoolWrapper2DTO toDTO2(BusinessPoolWrapper2 wrapper2);

    List<BusinessPoolSimple> toSimpleList(List<BusinessPoolDataSimple> list);

    default BusinessPoolSimple toSimple(BusinessPoolDataSimple data) {
        if (data == null) {
            return null;
        }

        BusinessPoolSimple simple = new BusinessPoolSimple();
        simple.setId(data.getId());
        simple.setGroupId(data.getGroupId());
        simple.setBusinessType(data.getBusinessType());
        simple.setBizStatus(data.getBizStatus());
        simple.setName(data.getName());
        simple.setGroupName(data.getGroupName());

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

    List<BusinessPoolWrapper2> toWrapper2List(List<BusinessPoolDataWrapper2> tempList);

    default BusinessPoolWrapper2 toSimple(BusinessPoolDataWrapper2 data) {
        if (data == null) {
            return null;
        }

        BusinessPoolWrapper2 simple = new BusinessPoolWrapper2();
        simple.setId(data.getId());
        simple.setGroupId(data.getGroupId());
        simple.setBusinessType(data.getBusinessType());
        simple.setName(data.getName());
        simple.setUserId(data.getUserId());
        simple.setMemberCardConfigId(data.getMemberCardConfigId());
        simple.setCardTitle(data.getCardTitle());
        simple.setCardLevel(data.getCardLevel());
        simple.setCardNo(data.getCardNo());
        simple.setBonus(data.getBonus());
        simple.setCreateTime(data.getCreateTime());
        simple.setRegisterTime(data.getRegisterTime());
        simple.setBizStatus(data.getBizStatus());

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
