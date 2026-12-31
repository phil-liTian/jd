package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.util.URLUtil;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.BizStatusUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.OpenApi;
import com.jd.mallcoo.crm.mp.contract.request.CategoryInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.CategoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.GetCategoryListRequest;
import com.jd.mallcoo.crm.mp.contract.request.SyncCategoryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.CategorySimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.CategoryLevelSimple;
import com.jd.mallcoo.crm.mp.domain.CategoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CategoryWrapper;
import com.jd.mallcoo.crm.mp.objmapping.CategoryMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.mp.upload.EasyExcelUtils;
import com.jd.mallcoo.crm.mp.upload.SecondCategoryUploadData;
import com.jd.mallcoo.crm.mp.upload.TopCategoryUploadData;
import com.jd.mallcoo.crm.openapi.contract.OpenApiResult;
import com.jd.mallcoo.crm.openapi.contract.UpdateCategoryRequest;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.collections4.ListUtils;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.io.ByteArrayInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.StandardCharsets;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.*;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * 业态
 *
 * @author gelian
 * @date 2020/9/18 20:29
 */
@Service
public class CategoryService {

    private static final int CODE_SPACE = 20;
    private static final int SUB_CODE_SPACE = 1;

    private static final Logger LOGGER = LoggerFactory.getLogger(CategoryService.class);

    @Resource
    private CategoryRepository categoryRepository;
    @Resource
    private ShopRepository shopRepository;
    @Resource
    private OrganizeRepository organizeRepository;
    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;
    @Resource
    private ProjectRepository projectRepository;
    @Autowired
    private OpenApi openApi;

    /**
     * 获取项目下所有可用的业态列表
     *
     * @param request
     * @return
     */
    public BizResult<List<CategorySimple>> getList(GetCategoryListRequest request) {
        List<Category> categories = categoryRepository.getMainList(request.getGroupId(), request.getProjectId(), 0L);
        List<CategorySimple> categorySimples = CategoryMapping.INSTANCE.toCategorySimples(categories);

        return new BizResult<>(categorySimples);
    }

    public boolean insert(CategoryInsertRequest request) {
        Category categoryByName = categoryRepository.selectByName(request.getGroupId(), request.getProjectId(), request.getParentId(), request.getName());
        if (categoryByName != null) {
            throw new BizException(MpBizCodeEnum.CATEGORY_WITH_NAME_EXISTS);
        }
        if (StringUtils.isNotEmpty(request.getThirdCategoryId())) {
            Category categoryBy3rd = categoryRepository.selectByThirdCategoryId(request.getGroupId(), request.getProjectId(), request.getThirdCategoryId());
            if (categoryBy3rd != null) {
                throw new BizException(MpBizCodeEnum.CATEGORY_WITH_3RD_ID_EXISTS);
            }
        }

        Category category = new Category();
        category.setGroupId(request.getGroupId());
        category.setProjectId(request.getProjectId());
        category.setParentId(request.getParentId());
        category.setName(request.getName());
        category.setLevel(request.getParentId() == 0 ? 1 : 2);
        category.setThirdCategoryId(request.getThirdCategoryId());

        int code = this.getMaxSubCode(request.getGroupId(), request.getProjectId(), request.getParentId());
        category.setCode(code);

        if (request.getParentId() != null && request.getParentId() > 0) {
            Category parentCategory = categoryRepository.selectByCode(request.getGroupId(), request.getProjectId(), request.getParentId());
            category.setParentThirdCategoryId(parentCategory.getThirdCategoryId());
        }

        return categoryRepository.insert(category);
    }

    public boolean update(Long id, String name, String thirdCategoryId) {
        Category category = categoryRepository.selectById(id);
        if (category == null || category.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.CATEGORY_NOT_EXISTS);
        }

        if (!category.getName().equals(name)) {
            Category categoryByName = categoryRepository.selectByName(category.getGroupId(), category.getProjectId(), category.getParentId(), name);
            if (categoryByName != null) {
                throw new BizException(MpBizCodeEnum.CATEGORY_WITH_NAME_EXISTS);
            }
        }
        if (!category.getThirdCategoryId().equals(thirdCategoryId)) {
            Category categoryBy3rd = categoryRepository.selectByThirdCategoryId(category.getGroupId(), category.getProjectId(), thirdCategoryId);
            if (categoryBy3rd != null) {
                throw new BizException(MpBizCodeEnum.CATEGORY_WITH_3RD_ID_EXISTS);
            }
        }

        Category updateCategory = new Category();
        updateCategory.setId(id);
        updateCategory.setName(name);
        updateCategory.setThirdCategoryId(thirdCategoryId);

        categoryRepository.updateById(updateCategory);

        // 若更新了第三方代码，则子业态也要更新
        if (category.getLevel().equals(1) && !category.getThirdCategoryId().equals(thirdCategoryId)) {
            List<Category> categories = categoryRepository.selectListByParentId(category.getGroupId(), category.getProjectId(), category.getCode());
            categories.forEach(item -> item.setParentThirdCategoryId(thirdCategoryId));
            categoryRepository.batchUpdateById(categories);
        }

        return true;
    }

    public boolean updateBizStatus(Long id, Integer bizStatus) {
        Category category = categoryRepository.selectById(id);
        if (category == null || category.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(MpBizCodeEnum.CATEGORY_NOT_EXISTS);
        }

        if (bizStatus.equals(BizStatusEnum.DELETED.getCode())) {
            if (category.getLevel().equals(1)) {
                Category categoryByParentId = categoryRepository.selectByParentId(category.getGroupId(), category.getProjectId(), category.getCode());
                if (categoryByParentId != null) {
                    throw new BizException(MpBizCodeEnum.CATEGORY_HAS_CHILD);
                }
            } else if (category.getLevel().equals(2)) {
                boolean isExistShop = shopRepository.isExistBySubCategoryCode(category.getGroupId(), category.getProjectId(), category.getCode());
                if (isExistShop) {
                    throw new BizException(MpBizCodeEnum.CATEGORY_HAS_SHOP);
                }
            }
        }

        category.setBizStatus(bizStatus);
        return categoryRepository.updateById(category);
    }

    private int getMaxSubCode(Long groupId, Long projectId, int parentCode) {
        Category category = categoryRepository.selectMaxCodeByGroupIdProjectId(groupId, projectId);
        if (category != null) {
            return category.getCode() + (parentCode == 0 ? CODE_SPACE : SUB_CODE_SPACE);
        }
        return parentCode == 0 ? 100 : Integer.parseInt(String.format("{0}01", parentCode));
    }

    /**
     * 分页查询业态
     *
     * @param request 查询参数
     * @return
     */
    public Page<CategoryWrapper> getPage(CategoryPageQueryRequest request) {
        CategoryPageQueryParam param = CategoryMapping.INSTANCE.toPageParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        List<CategoryWrapper> list = new ArrayList<>();
        long totalCount = categoryRepository.selectPageCount(param);
        if (totalCount > 0) {
            list = categoryRepository.selectPageList(param);
            for (CategoryWrapper category : list) {
                if (category.getLevel() == 2) {
                    Category parentCategory = categoryRepository.selectByCode(category.getGroupId(), category.getProjectId(), category.getParentId());
                    if (parentCategory != null) {
                        category.setParentName(parentCategory.getName());
                    }
                }
            }
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 查询项目下的业态（层级结构）
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    public List<CategoryLevelSimple> getSimpleList(Long groupId, Long projectId) {
        List<Category> categories = categoryRepository.selectByGroupIdProjectId(groupId, projectId);
        categories = categories.stream().filter(t -> t.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())).collect(Collectors.toList());

        List<Category> firstCategories = categories.stream().filter(t -> t.getLevel().equals(1)).collect(Collectors.toList());

        List<CategoryLevelSimple> list = new ArrayList<>();
        for (Category firstCategory : firstCategories) {
            List<Category> secondCategories = categories.stream().filter(t -> t.getParentId().equals(firstCategory.getCode())).collect(Collectors.toList());
            List<CategoryLevelSimple> childs = CategoryMapping.INSTANCE.toLevelSimpleList(secondCategories);
            childs = Optional.ofNullable(childs).orElse(new ArrayList<>());

            CategoryLevelSimple simple = CategoryMapping.INSTANCE.toLevelSimple(firstCategory);
            simple.setChildren(childs);

            list.add(simple);
        }

        return list;
    }

    public CategoryWrapper getCategory(Long id) {
        Category category = categoryRepository.selectById(id);
        if (category == null) {
            return null;
        }

        CategoryWrapper wrapper = CategoryMapping.INSTANCE.toWrapper(category);

        if (category.getLevel().equals(2)) {
            Category parentCategory = categoryRepository.selectByCode(category.getGroupId(), category.getProjectId(), category.getParentId());
            wrapper.setParentName(parentCategory.getName());
        }

        return wrapper;
    }

    public boolean uploadCategories(Long groupId, Long projectId, InputStream inputStream) throws IOException {
        if (inputStream == null) {
            return false;
        }

        // InputStream不可重复读,需要将其转换
        byte[] bytes = inputStream.readAllBytes();
        ByteArrayInputStream stream1 = new ByteArrayInputStream(bytes);
        ByteArrayInputStream stream2 = new ByteArrayInputStream(bytes);

        EasyExcelUtils.handle(stream1, 0, 2, saveTopCategory(groupId, projectId), checkTopCategory(groupId, projectId), TopCategoryUploadData.class);
        EasyExcelUtils.handle(stream2, 1, 2, saveSecondCategory(groupId, projectId), checkSecondCategory(groupId, projectId), SecondCategoryUploadData.class);
        inputStream.close();
        return true;
    }

    /**
     * 保存一级业态数据
     *
     * @param groupId
     * @param projectId
     * @return
     */
    private Consumer<List<TopCategoryUploadData>> saveTopCategory(Long groupId, Long projectId) {
        return list -> {
            // 内部手动开启事务
            try {
                List<Category> insertList = new ArrayList<>();
                List<Category> updateList = new ArrayList<>();

                Category maxCodeCategory = categoryRepository.selectMaxCodeByGroupIdProjectId(groupId, projectId);
                int maxCode = maxCodeCategory == null ? 100 : maxCodeCategory.getCode();
                for (TopCategoryUploadData topCategory : list) {
                    maxCode += CODE_SPACE;
                    Category originCategory = categoryRepository.selectByName(groupId, projectId, 0, topCategory.getName());
                    if (originCategory != null) {
                        originCategory.setThirdCategoryId(topCategory.getThirdCategoryId());
                        updateList.add(originCategory);
                        continue;
                    }

                    Category category = new Category();
                    category.setName(topCategory.getName());
                    category.setThirdCategoryId(topCategory.getThirdCategoryId());
                    category.setParentThirdCategoryId("");
                    category.setGroupId(groupId);
                    category.setProjectId(projectId);
                    category.setParentId(0);
                    category.setCode(maxCode);
                    category.setName(topCategory.getName());
                    category.setLevel(1);
                    category.setThirdCategoryId(topCategory.getThirdCategoryId());
                    category.setParentThirdCategoryId("");

                    insertList.add(category);
                }

                if (!CollectionUtils.isEmpty(insertList)) {
                    categoryRepository.batchInsert(insertList);
                }
                if (!CollectionUtils.isEmpty(updateList)) {
                    categoryRepository.batchUpdateById(updateList);
                }
            } catch (Exception e) {
                LOGGER.error("上传一级业态异常", e);
            }
        };
    }

    private Consumer<List<SecondCategoryUploadData>> saveSecondCategory(Long groupId, Long projectId) {
        return list -> {
            // 内部手动开启事务
            try {
                List<Category> insertList = new ArrayList<>();
                List<Category> updateList = new ArrayList<>();

                Map<Integer, Integer> categoryMap = new HashMap<>();
                for (SecondCategoryUploadData secondCategory : list) {
                    Category parentCategory = categoryRepository.selectByName(groupId, projectId, 0, secondCategory.getParentName());
                    if (parentCategory == null) {
                        continue;
                    }

                    Integer maxCode = categoryMap.get(parentCategory.getCode());
                    if (maxCode == null) {
                        Category maxCodeCategory = categoryRepository.selectMaxCodeByGroupIdProjectIdParentCode(groupId, projectId, parentCategory.getCode());
                        maxCode = maxCodeCategory == null ? Integer.parseInt(String.format("%d01", parentCategory.getCode())) : maxCodeCategory.getCode() + SUB_CODE_SPACE;
                    } else {
                        maxCode += SUB_CODE_SPACE;
                    }
                    categoryMap.put(parentCategory.getCode(), maxCode);

                    Category originCategory = categoryRepository.selectByName(groupId, projectId, parentCategory.getCode(), secondCategory.getName());
                    if (originCategory != null) {
                        originCategory.setThirdCategoryId(secondCategory.getThirdCategoryId());
                        updateList.add(originCategory);
                        continue;
                    }

                    Category category = new Category();
                    category.setName(secondCategory.getName());
                    category.setThirdCategoryId(secondCategory.getThirdCategoryId());
                    category.setParentThirdCategoryId("");
                    category.setGroupId(groupId);
                    category.setProjectId(projectId);
                    category.setParentId(parentCategory.getCode());
                    category.setCode(maxCode.intValue());
                    category.setName(secondCategory.getName());
                    category.setLevel(2);
                    category.setThirdCategoryId(secondCategory.getThirdCategoryId());
                    category.setParentThirdCategoryId(parentCategory.getThirdCategoryId());

                    insertList.add(category);
                }

                if (!CollectionUtils.isEmpty(insertList)) {
                    categoryRepository.batchInsert(insertList);
                }
                if (!CollectionUtils.isEmpty(updateList)) {
                    categoryRepository.batchUpdateById(updateList);
                }
            } catch (Exception e) {
                LOGGER.error("上传二级业态异常", e);
            }
        };
    }

    /**
     * 校验一级业态数据
     *
     * @param groupId
     * @param projectId
     * @return
     */
    private Function<List<TopCategoryUploadData>, Boolean> checkTopCategory(Long groupId, Long projectId) {
        return list -> {
            if (CollectionUtils.isEmpty(list)) {
                return true;
            }

            // 错误信息列表
            ArrayList<String> errorMsgs = new ArrayList<>();
            for (int i = 0; i < list.size(); i++) {
                TopCategoryUploadData currentCategory = list.get(i);
                int rowIndex = currentCategory.getRowIndex();

                if (StringUtils.isBlank(currentCategory.getName())) {
                    errorMsgs.add("一级业态第" + rowIndex + "行业态名称不能为空");
                } else {
                    if (currentCategory.getName().length() > 20) {
                        errorMsgs.add("一级业态第" + rowIndex + "行业态名称不能超过20个字");
                    }
                    if (list.stream().filter(t -> t.getName() != null && t.getName().equals(currentCategory.getName())).count() > 1) {
                        errorMsgs.add("第" + rowIndex + "行业态名称已重复出现");
                    }
                }
                if (StringUtils.isBlank(currentCategory.getThirdCategoryId())) {
                    errorMsgs.add("一级业态第" + rowIndex + "行第三方业态ID不能为空");
                }
            }

            if (!errorMsgs.isEmpty()) {
                throw new BizException(0, errorMsgs.toString());
            }

            return true;
        };
    }

    /**
     * 校验二级业态数据
     *
     * @param groupId
     * @param projectId
     * @return
     */
    private Function<List<SecondCategoryUploadData>, Boolean> checkSecondCategory(Long groupId, Long projectId) {
        return list -> {
            if (CollectionUtils.isEmpty(list)) {
                return true;
            }

            // 错误信息列表
            ArrayList<String> errorMsgs = new ArrayList<>();

            for (int i = 0; i < list.size(); i++) {
                SecondCategoryUploadData currentCategory = list.get(i);
                int rowIndex = currentCategory.getRowIndex();

                // 参数格式校验
                if (StringUtils.isBlank(currentCategory.getParentName())) {
                    errorMsgs.add("二级业态第" + rowIndex + "行父业态名称不能为空");
                } else if (currentCategory.getParentName().length() > 20) {
                    errorMsgs.add("二级业态第" + rowIndex + "行父业态名称能超过20个字");
                }
                if (StringUtils.isBlank(currentCategory.getName())) {
                    errorMsgs.add("第" + rowIndex + "行业态名称不能为空");
                } else {
                    if (currentCategory.getName().length() > 20) {
                        errorMsgs.add("第" + rowIndex + "行业态名称不能超过20个字");
                    }
                    if (list.stream().filter(t -> t.getName() != null && t.getParentName().equals(currentCategory.getParentName())
                            && t.getName().equals(currentCategory.getName())).count() > 1) {
                        errorMsgs.add("第" + rowIndex + "行业态名称已重复出现");
                    }
                }
                if (StringUtils.isBlank(currentCategory.getThirdCategoryId())) {
                    errorMsgs.add("第" + rowIndex + "行第三方业态ID不能为空");
                } else if (currentCategory.getThirdCategoryId().length() > 50) {
                    errorMsgs.add("第" + rowIndex + "行第三方业态ID不能超过50个字");
                }
                if (StringUtils.isNotBlank(currentCategory.getParentThirdCategoryId()) && currentCategory.getParentThirdCategoryId().length() > 50) {
                    errorMsgs.add("第" + rowIndex + "行第三方父业态ID不能超过50个字");
                }

                Category parentCategory = categoryRepository.selectByName(groupId, projectId, 0, currentCategory.getParentName());
                if (parentCategory == null) {
                    errorMsgs.add("第" + rowIndex + "行第三方父业态不存在");
                }
            }

            if (!errorMsgs.isEmpty()) {
                throw new BizException(0, errorMsgs.toString());
            }

            return true;
        };
    }

    /**
     * 导出业态
     *
     * @param request 查询参数
     * @return
     */
    public boolean ExportCategoryList(CategoryPageQueryRequest request) {
        CategoryPageQueryParam param = CategoryMapping.INSTANCE.toPageParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        Project project = new Project();
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            project = projectRepository.selectById(param.getProjectId());
            if (project == null) {
                throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
            }
        }
        StringBuilder sqlBuilder = new StringBuilder();
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            sqlBuilder.append(MessageFormat.format(" and cg.project_id={0}", param.getProjectId().toString()));
        }
        if (param.getParentId() != null) {
            sqlBuilder.append(MessageFormat.format(" and cg.parent_id={0}", param.getParentId().toString()));
        }
        if (param.getLevel() != null) {
            sqlBuilder.append(MessageFormat.format(" and cg.level={0}", param.getLevel().toString()));
        }
        if (StringUtils.isNotEmpty(param.getName())) {
            sqlBuilder.append(MessageFormat.format(" and cg.name like ''%{0}%''", param.getName()));
        }
        if (param.getBizStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and cg.biz_status={0}", param.getBizStatus()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and cg.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and cg.create_time<=''{0}''", param.getCreateTimeEnd()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        task.setTaskType(ExportTaskTypeEnum.CATEGORYLIST.getCode());
        task.setTaskName(ExportTaskTypeEnum.CATEGORYLIST.getDesc());
        task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }

    /**
     * 同步业态
     *
     * @param request
     * @return
     */
    public BizResult sync(SyncCategoryRequest request) {
        Project project = projectRepository.getById(request.getProjectId());
        if (project == null || project.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_NORMAL);
        }

        List<UpdateCategoryRequest> paramList = new ArrayList<>();

        // 查询项目下的所有业态
        List<Category> categories = categoryRepository.selectAllProjectId(project.getId());
        for (Category category : categories) {
            UpdateCategoryRequest param = new UpdateCategoryRequest();
            param.setId(category.getId());
            param.setName(URLUtil.encodeAll(category.getName(), StandardCharsets.UTF_8));
            param.setLevel(category.getLevel());
            param.setBizStatus(BizStatusUtil.toMpStatus(category.getBizStatus()));
            // 二级业态需要填充parentId
            if (category.getLevel() == 2) {
                Optional<Category> categoryOptional = categories.stream()
                        .filter(t -> t.getLevel() == 1 && t.getCode() != null && t.getCode().equals(category.getParentId()))
                        .findFirst();
                if (categoryOptional.isEmpty()) {
                    throw new BizException(BizCodeEnum.FAIL.getCode(), MessageFormat.format("二级业态[{0}]的父业态不存在", category.getName()));
                }
                categoryOptional.ifPresent(value -> param.setParentId(String.valueOf(value.getId())));
            }
            paramList.add(param);
        }

        BizResult result = new BizResult();

        // list按每组20条进行分割
        List<List<UpdateCategoryRequest>> partition = ListUtils.partition(paramList, 20);
        for (List<UpdateCategoryRequest> innerList : partition) {
            OpenApiResult openApiResult = openApi.batchUpdateCategory(project.getGroupId(), project.getId(), innerList);
            if (!openApiResult.success()) {
                LOGGER.error("batchUpdateCategory failed: " + openApiResult.getMessage());
                result.setBizCode(openApiResult.getCode());
                result.setMsg(openApiResult.getMessage());
                break;
            }
        }

        return result;
    }
}
