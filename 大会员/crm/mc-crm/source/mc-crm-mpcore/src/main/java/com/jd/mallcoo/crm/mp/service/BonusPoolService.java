package com.jd.mallcoo.crm.mp.service;


import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.GetBonusPoolDetailByIdRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.GetBonusPoolPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusPoolInfoDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.GetBonusPoolPageDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectBaseDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectDTO;
import com.jd.mallcoo.crm.mp.domain.BonusPoolPageParam;
import com.jd.mallcoo.crm.mp.domain.BonusPoolSimple;
import com.jd.mallcoo.crm.mp.domain.ProjectBase;
import com.jd.mallcoo.crm.mp.objmapping.BusinessPoolMapping;
import com.jd.mallcoo.crm.mp.objmapping.ProjectMapping;
import com.jd.mallcoo.crm.mp.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 积分池service
 *
 * @author gelian
 * @date 2020/9/2 16:21
 */
@Service
public class BonusPoolService {

    @Autowired
    private BusinessPoolRepository businessPoolRepository;

    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private BonusRuleService bonusRuleService;

    /**
     * 获取积分池列表，支持分页
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<Page<GetBonusPoolPageDTO>> getPage(GetBonusPoolPageRequest request) {
        BonusPoolPageParam pageParam = BusinessPoolMapping.INSTANCE.toBonusPoolPageParam(request);
        List<BonusPoolSimple> bonusPoolList = businessPoolRepository.selectBonusPoolPage(pageParam);
        List<GetBonusPoolPageDTO> bonusPoolDTOList = BusinessPoolMapping.INSTANCE.toBonusPoolPageDTOList(bonusPoolList);
        long totalCount = businessPoolRepository.countBonusPoolPage(pageParam);

        //结果集处理
        handlePageDTO(request.getGroupId(),totalCount,bonusPoolDTOList);

        Page<GetBonusPoolPageDTO> page = new Page<GetBonusPoolPageDTO>(pageParam.getPageIndex(), pageParam.getPageSize(), totalCount, bonusPoolDTOList);

        return new BizResult<>(page);
    }

    /**
     * 获取积分池列表接口结果集处理
     * @param groupId
     * @param totalCount
     * @param bonusPoolDTOList
     */
    private void handlePageDTO(Long groupId,long totalCount,List<GetBonusPoolPageDTO> bonusPoolDTOList){
        //获取本批次数据对应的项目集合
        List<ProjectBase> projects = null;
        if(totalCount > 0) {
            List<Long> poolIds = bonusPoolDTOList.stream().map(m -> m.getId()).collect(Collectors.toList());
            projects = projectRepository.getListByBonusPoolIds(groupId,poolIds);
        }

        //结果集拼接
        List<ProjectBase> finalProjects = projects;
        bonusPoolDTOList.forEach(bonusPoolDTO ->{
            bonusPoolDTO.setBizStatusDesc(BizStatusEnum.getEnum(bonusPoolDTO.getBizStatus().intValue()).getDesc());

            bonusPoolDTO.setProjects(new ArrayList<>());
            if(finalProjects != null && finalProjects.size() > 0){
                List<ProjectBase> projectsByPool = finalProjects.stream().filter(x -> bonusPoolDTO.getId().equals(x.getBonusPoolId())).collect(Collectors.toList());
                if(projectsByPool != null && projectsByPool.size() > 0){
                    bonusPoolDTO.setProjects(ProjectMapping.INSTANCE.toDTO(projectsByPool));
                }
            }
        });
    }

    /**
     * 获取指定积分池的详细信息
     * @param request 接口入参
     * @return
     */
    public BizResult<BonusPoolInfoDTO> getDetailById(GetBonusPoolDetailByIdRequest request){
        BizResult checkIdResult = bonusRuleService.checkId(request.getProjectId(), request.getBonusPoolId());
        if(checkIdResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()){
            return checkIdResult;
        }

        BonusPoolSimple bonusPoolSimple = businessPoolRepository.selectBonusPoolById(request.getGroupId(),request.getProjectId(),request.getBonusPoolId());
        if(bonusPoolSimple == null){
            return new BizResult(BizCodeEnum.DATA_IS_NULL.getCode(),BizCodeEnum.DATA_IS_NULL.getDesc());
        }

        return new BizResult<>(BusinessPoolMapping.INSTANCE.toBonusPollInfoDTO(bonusPoolSimple));
    }
}
