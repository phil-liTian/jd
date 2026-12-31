package com.jd.mallcoo.crm.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.contract.request.CategoryRequest;
import com.jd.mallcoo.crm.contract.response.dto.CategorySaveDTO;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.CategoryRepository;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@Service
public class CategoryService {
    private static final int CODE_SPACE = 20;
    private static final int SUB_CODE_SPACE = 1;

    @Autowired
    private CategoryRepository categoryRepository;

    @Autowired
    private ProjectRepository projectRepository;

    public List<Category> listSimpleTopByProjectId(Long projectId) {
        return categoryRepository.getTopByProjectId(projectId);
    }

    //region 业态添加编辑

    private int getMaxSubCode(Long groupId, Long projectId, int parentCode) {
        Category category = categoryRepository.selectMaxCodeByGroupIdProjectId(groupId, projectId);
        if (category != null) {
            return category.getCode() + (parentCode == 0 ? CODE_SPACE : SUB_CODE_SPACE);
        }
        return parentCode == 0 ? 100 : Integer.parseInt(String.format("{0}01", parentCode));
    }


    public BizResult<CategorySaveDTO> CategoryAddModify(CategoryRequest request) {
        if (request.getLevel() == null) {
            request.setLevel(0);
        }
        //region 参数判断

        if (request.getProjectId() <= 0 || request.getLevel() <= 0 || request.getLevel() > 2 || StringUtils.isEmpty(request.getName())
                || StringUtils.isEmpty(request.getThirdMallCategoryId())
                || request.getBizStatus() < 1 || request.getBizStatus() > 2) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }

        if (request.getLevel() == 2 && StringUtils.isEmpty(request.getParentThirdMallCategoryId())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }

        var mallObj = projectRepository.getMallById(request.getProjectId()); //await mallRepo.GetAsync(g = > g.ID == request.MallID && g.Status == Status.Normal);
        if (mallObj == null) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "MallID[" + request.getProjectId() + "]不存在");
        }

        Category categoryParentObj = null;
        if (request.getLevel() == 2) {
            categoryParentObj = categoryRepository.getThirdCategoryID(request.getProjectId(), request.getParentThirdMallCategoryId(), 1);
            //await  mallCategoryRepo.GetAsync(g = > g.ThirdMallCategoryID == request.ParentThirdMallCategoryID && g.Level == 1 && g.MallID == request.MallID && g.Status != Status.Deleted);
            if (categoryParentObj == null) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "MallID[" + request.getProjectId() + "]不存在");
            }
        }
        //endregion

        Category categoryObj = categoryRepository.getThirdCategoryID(request.getProjectId(), request.getThirdMallCategoryId(), request.getLevel());

        if (categoryObj == null) {
            //region 新增
            int maxSubCode = getMaxSubCode(mallObj.getGroupId(), mallObj.getId(), categoryParentObj == null ? 0 : categoryParentObj.getCode());
            categoryObj = new Category();
            categoryObj.setGroupId(mallObj.getGroupId());
            categoryObj.setProjectId(mallObj.getId());
            categoryObj.setParentId(categoryParentObj == null ? 0 : categoryParentObj.getCode());
            categoryObj.setCode(maxSubCode);
            categoryObj.setName(request.getName());
            categoryObj.setLevel(request.getLevel());
            categoryObj.setThirdCategoryId(request.getThirdMallCategoryId());
            categoryObj.setParentThirdCategoryId(categoryParentObj == null ? "" : categoryParentObj.getThirdCategoryId());
            categoryObj.setCreaterId(0L);
            categoryObj.setCreater("接口添加");
            categoryObj.setCreateTime(LocalDateTime.now());
            categoryObj.setUpdaterId(0L);
            categoryObj.setUpdater("接口添加");
            categoryObj.setUpdateTime(LocalDateTime.now());
            categoryObj.setBizStatus(request.getBizStatus());
            categoryObj.setIsDelete(0);
            categoryRepository.insert(categoryObj);

            //endregion
        } else {
            //region 编辑

            categoryObj.setName(request.getName());

            categoryObj.setThirdCategoryId(request.getThirdMallCategoryId());
            categoryObj.setParentThirdCategoryId(categoryParentObj == null ? "" : categoryParentObj.getParentThirdCategoryId());
            categoryObj.setParentId(categoryParentObj == null ? 0 : categoryParentObj.getCode());
            categoryObj.setUpdateTime(LocalDateTime.now());
            categoryObj.setUpdater("接口修改");
            categoryObj.setBizStatus(request.getBizStatus());
            categoryRepository.update(categoryObj);

            //endregion
        }
        BizResult<CategorySaveDTO> res = new BizResult<>();
        CategorySaveDTO dto = new CategorySaveDTO();
        dto.setCategoryId(categoryObj.getId());
        res.setData(dto);
        return res;
    }

    //endregion
}
