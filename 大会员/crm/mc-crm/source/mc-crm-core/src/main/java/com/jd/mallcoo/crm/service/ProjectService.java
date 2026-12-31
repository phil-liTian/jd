package com.jd.mallcoo.crm.service;

import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.domain.GetMallListByQueryParam;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.objmapping.ProjectMapping;
import com.jd.mallcoo.crm.objmapping.ShopMapping;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.crm.repository.ShopRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

@Service
public class ProjectService {
    @Autowired
    ProjectRepository projectRepo;
    @Autowired
    ShopRepository shopRepo;

    public BizResult<List<ProjectDTO>> getByGroupIds(List<Long> groupIds) {
        BizResult<List<ProjectDTO>> res = new BizResult<>();
        List<Project> projects = projectRepo.getByGroupIds(groupIds);
        res.data = ProjectMapping.INSTANCE.toDTO(projects);
        return res;
    }

    public BizResult<List<ProjectDTO>> getSingleProjectList() {
        BizResult<List<ProjectDTO>> res = new BizResult<>();
        List<Project> projects = projectRepo.getSingleProjectList();
        res.data = ProjectMapping.INSTANCE.toDTO(projects);
        return res;
    }

    public BizResult<List<ResProjectDTO>> getAllMallList() {
        BizResult<List<ResProjectDTO>> res = new BizResult<>();
        List<Project> projects = projectRepo.getAllProjectList();
        res.data = ProjectMapping.INSTANCE.toResDTO(projects);
        return res;
    }

    public BizResult<List<ResProjectDTO>> getMallListByIds(List<Long> mallIds) {
        BizResult<List<ResProjectDTO>> res = new BizResult<>();
        List<Project> projects = projectRepo.getMallListByIds(mallIds);
        res.data = ProjectMapping.INSTANCE.toResDTO(projects);
        return res;
    }

    public Page<GroupProjectDTO> getMallListByQuery(GetMallListByQueryParam param) {
        long totalCount = projectRepo.getMallCountByQuery(param);
        if (totalCount == 0) {
            return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, new ArrayList<>());
        }
        List<GroupProjectDTO> list = projectRepo.getMallListByQuery(param);
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    public BizResult<ResProjectDTO> getMallById(Long mallId) {
        BizResult<ResProjectDTO> res = new BizResult<>();
        Project project = projectRepo.getMallById(mallId);
        res.data = ProjectMapping.INSTANCE.toResDTO(project);
        return res;
    }

    public BizResult<ShopDTO> getShopById(Long shopId) {
        BizResult<ShopDTO> res = new BizResult<>();
        Shop shop = shopRepo.getShopById(shopId);
        res.data = ShopMapping.INSTANCE.toDTO(shop);
        return res;
    }

    public BizResult<List<ShopDTO>> getShopListByIds(List<Long> ids) {
        BizResult<List<ShopDTO>> res = new BizResult<>();
        List<Shop> shops = shopRepo.getShopListByIds(ids);
        res.data = ShopMapping.INSTANCE.toDTO(shops);
        return res;
    }

    public BizResult<List<ShopDTO>> getShopListByMallIds(List<Long> mallIds, List<Long> shopIds) {
        BizResult<List<ShopDTO>> res = new BizResult<>();
        List<Shop> shops = shopRepo.getShopListByMallIds(mallIds, shopIds);
        res.data = ShopMapping.INSTANCE.toDTO(shops);
        return res;
    }

    public List<Project> getProjectsByGroupId(Long groupId) {
        return projectRepo.getProjectsByGroupId(groupId);
    }

    public BizResult<ProjectDTO> getProjectById(Long projectId) {
        Project project = projectRepo.selectById(projectId);
        if (project == null || BizStatusEnum.DELETED.getCode() == project.getBizStatus()) {
            return new BizResult<>();
        }

        return new BizResult<>(ProjectMapping.INSTANCE.toDTO(project));
    }
}
