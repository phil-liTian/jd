package com.jd.mallcoo.mp.host.mp.service;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.StatusEnum;
import com.jd.mallcoo.mp.host.mp.contract.request.mallcategory.MallCategoryIconRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallcategory.MallCategoryPageRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallcategory.MallCategorySaveRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.mallcategory.*;
import com.jd.mallcoo.mp.mp.contract.response.shop.MallCategoryDto;
import com.jd.mallcoo.mp.mp.contract.response.shop.ShopMapper;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.AutoIncrementedRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryPageCondition;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryRepo;
import com.jd.mallcoo.mp.mp.core.service.MalllService;
import com.jd.mallcoo.mp.mp.core.service.ShopService;
import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 业态 V2 业务服务。控制器仅处理 HTTP，数据访问由各领域仓储负责。
 */
@Service
public class MallCategoryService {
    private static final int PARENT_CODE_SPACING = 20;
    private static final int CHILD_CODE_SPACING = 1;
    private static final DateTimeFormatter DATE_FORMAT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private MallCategoryRepo categoryRepo;
    @Autowired
    private AutoIncrementedRepo incrementedRepo;
    @Autowired
    private ShopService shopService;
    @Autowired
    private MalllService mallService;

    /** 查询商场的一级业态。 */
    public List<MallCategoryDto> listParents(Long mallId) {
        requireMallId(mallId);
        return ShopMapper.INSTANCE.toMallCategoryDtoList(
                categoryRepo.findListByMallIDAndParentIDAndStatus(mallId, 0, Status.Normal.getCode()));
    }

    /** 使用商场仓储的分页模板查询业态。 */
    public Pager<MallCategoryDto> pageByCondition(MallCategoryPageRequest request) {
        if (request == null) {
            throw new IllegalArgumentException("分页查询条件不能为空");
        }
        requireMallId(request.getMallId());
        Integer pageIndex = request.getPageIndex();
        Integer pageSize = request.getPageSize();
        if (pageIndex == null || pageSize == null || pageIndex < 1 || pageSize < 1) {
            throw new IllegalArgumentException("页码和每页条数必须大于零");
        }
        MallCategoryPageCondition condition = new MallCategoryPageCondition(request.getMallId(),
                request.getName(), request.getParentCode(), request.getLevel(), request.getStatus(),
                pageIndex, pageSize);
        Pager<MallCategory> page = categoryRepo.pageByCondition(condition);
        List<MallCategoryDto> data = page.getData() == null ? List.of()
                : ShopMapper.INSTANCE.toMallCategoryDtoList(page.getData());
        return new Pager<>(page.getPageIndex(), page.getPageSize(), page.getTotalCount(), data);
    }

    /** 读取编辑页数据。 */
    public MallCategoryEditResponse getEditData(Long mallId, Long id) {
        requireMallId(mallId);
        MallCategoryEditResponse response = new MallCategoryEditResponse();
        if (id != null && id > 0) {
            response.setMallCategory(ShopMapper.INSTANCE.toMallCategoryDto(getCategory(id, mallId)));
        }
        response.setParentMallCategoryList(ShopMapper.INSTANCE.toMallCategoryDtoList(
                categoryRepo.findListByMallIDAndParentIDAndStatus(mallId, 0, Status.Normal.getCode())));
        return response;
    }

    /** 创建或编辑业态。 */
    public void save(MallCategorySaveRequest request, Long userId, String userName) {
        if (request == null) {
            throw new IllegalArgumentException("业态数据不能为空");
        }
        MallCategory model = new MallCategory();
        model.setId(request.getId());
        model.setMallID(request.getMallId());
        model.setParentID(request.getParentCode());
        model.setName(request.getName());
        model.setOrder(request.getOrder());
        model.setColor(request.getColor());
        model.setIcon(request.getIcon());
        model.setCategoryType(request.getCategoryType());
        requireMallId(model.getMallID());
        if (model.getName() == null || model.getName().isBlank()) {
            throw new IllegalArgumentException("业态名称不能为空");
        }
        if (model.getParentID() == null || model.getParentID() < 0) {
            throw new IllegalArgumentException("父业态无效");
        }
        if (model.getId() != null && model.getId() > 0) {
            updateCategory(model, userId, userName);
        } else {
            insertCategory(model, userId, userName);
        }
    }

    private void updateCategory(MallCategory model, Long userId, String userName) {
        MallCategory stored = getCategory(model.getId(), model.getMallID());
        if (!stored.getParentID().equals(model.getParentID())) {
            throw new IllegalArgumentException("业态的父级不能修改");
        }
        boolean nameChanged = !stored.getName().equals(model.getName());
        if (nameChanged) {
            checkNameAvailable(model, stored.getId());
        }
        stored.setName(model.getName());
        stored.setOrder(model.getOrder());
        stored.setColor(model.getColor());
        stored.setIcon(model.getIcon());
        stored.setCategoryType(model.getCategoryType() == null ? 0 : model.getCategoryType());
        stored.setUpdateTime(LocalDateTime.now());
        stored.setUpdatorID(userId);
        stored.setUpdator(userName);
        categoryRepo.update(stored);
        if (nameChanged) {
            shopService.syncCategoryName(stored.getMallID(), stored.getCode(), stored.getName(),
                    stored.getParentID() == 0, userId, userName);
        }
    }

    private void insertCategory(MallCategory model, Long userId, String userName) {
        model.setId(null);
        checkNameAvailable(model, null);
        boolean parent = model.getParentID() == 0;
        MallCategory parentCategory = null;
        if (!parent) {
            parentCategory = categoryRepo.getByMallIDAndCode(model.getMallID(), model.getParentID());
            if (parentCategory == null || !Integer.valueOf(Status.Normal.getCode()).equals(parentCategory.getStatus())) {
                throw new IllegalArgumentException("父业态不存在或不可用");
            }
        }
        MallCategory max = categoryRepo.getTopByMallIDAndStatusNotOrderByCodeDesc(
                model.getMallID(), Status.Deleted.getCode());
        long first = max == null ? (parent ? 100 : (long) model.getParentID() * 100 + 1)
                : max.getCode() + (parent ? PARENT_CODE_SPACING : CHILD_CODE_SPACING);
        long code = incrementedRepo.getIncValue(model.getMallID(), "MallCategory",
                parent ? "ParentCode" : "ChildCode", parent ? PARENT_CODE_SPACING : CHILD_CODE_SPACING, first);
        if (code > Integer.MAX_VALUE || categoryRepo.getExists(model.getParentID(), 0L,
                (int) code, model.getMallID(), Status.Deleted.getCode()) != null) {
            throw new IllegalArgumentException("业态代码已存在或超出范围");
        }
        model.setCode((int) code);
        model.setLevel(parent ? 1 : parentCategory.getLevel() + 1);
        model.setStatus(Status.Normal.getCode());
        model.setCategoryType(model.getCategoryType() == null ? 0 : model.getCategoryType());
        LocalDateTime now = LocalDateTime.now();
        model.setCreateTime(now);
        model.setUpdateTime(now);
        model.setCreatorID(userId);
        model.setUpdatorID(userId);
        model.setCreator(userName);
        model.setUpdator(userName);
        categoryRepo.insert(model);
    }

    private void checkNameAvailable(MallCategory model, Long currentId) {
        MallCategory same = model.getParentID() == 0
                ? categoryRepo.getByMallIDAndNameAndLevelAndStatusNot(
                        model.getMallID(), model.getName(), 1, Status.Deleted.getCode())
                : categoryRepo.getByMallIDAndParentIDAndNameAndStatusNot(
                        model.getMallID(), model.getParentID(), model.getName(), Status.Deleted.getCode());
        if (same != null && !same.getId().equals(currentId)) {
            throw new IllegalArgumentException("业态名称已存在");
        }
    }

    /** 获取下一业态代码的预览值。 */
    public GetMaxSubCodeResponse getNextCode(Long mallId, Integer parentCode, Long id) {
        requireMallId(mallId);
        if (id != null && id > 0) {
            return GetMaxSubCodeResponse.success(0);
        }
        if (parentCode == null || parentCode < 0) {
            throw new IllegalArgumentException("父业态代码无效");
        }
        MallCategory max = categoryRepo.getTopByMallIDAndStatusNotOrderByCodeDesc(mallId, Status.Deleted.getCode());
        int next = max == null ? (parentCode == 0 ? 100 : Math.addExact(Math.multiplyExact(parentCode, 100), 1))
                : Math.addExact(max.getCode(), parentCode == 0 ? PARENT_CODE_SPACING : CHILD_CODE_SPACING);
        return GetMaxSubCodeResponse.success(next);
    }

    /** 修改业态状态。 */
    public void changeStatus(Long id, Integer status, Long userId, String userName) {
        if (status == null || (!status.equals(Status.Normal.getCode()) &&
                !status.equals(Status.Freezed.getCode()))) {
            throw new IllegalArgumentException("只能启用或禁用业态");
        }
        MallCategory category = getCategory(id, null);
        categoryRepo.updateStatus(category.getId(), status, userId, userName);
    }

    /** 检查商场是否有业态。 */
    public MallCategoryCheckResponse check(Long mallId) {
        requireMallId(mallId);
        return categoryRepo.findListByMallIDAndStatusNot(mallId, Status.Deleted.getCode()).isEmpty()
                ? MallCategoryCheckResponse.notExists() : MallCategoryCheckResponse.exists();
    }

    /** 读取“全部”业态图标。 */
    public EditAllIconResponse getAllIcon(Long mallId) {
        requireMallId(mallId);
        MallCategory category = categoryRepo.getTheAll(mallId);
        EditAllIconResponse response = new EditAllIconResponse();
        response.setTheAllCategory(category);
        response.setIconUrl(category == null || category.getIcon() == null ? "" : category.getIcon());
        return response;
    }

    /** 保存“全部”业态图标。 */
    public void saveAllIcon(MallCategoryIconRequest request, Long userId, String userName) {
        if (request == null) {
            throw new IllegalArgumentException("图标数据不能为空");
        }
        requireMallId(request.getMallId());
        MallCategory stored = categoryRepo.getTheAll(request.getMallId());
        if (stored != null) {
            stored.setIcon(request.getIcon());
            stored.setUpdateTime(LocalDateTime.now());
            stored.setUpdatorID(userId);
            stored.setUpdator(userName);
            categoryRepo.update(stored);
            return;
        }
        MallCategory category = new MallCategory();
        category.setId(null);
        category.setMallID(request.getMallId());
        category.setIcon(request.getIcon());
        Mall mall = mallService.getById(request.getMallId());
        if (mall != null) {
            category.setMallName(mall.getName());
        }
        category.setParentID(-1);
        category.setCode(0);
        category.setName("全部");
        category.setLevel(0);
        category.setStatus(Status.Normal.getCode());
        category.setCreateTime(LocalDateTime.now());
        category.setUpdateTime(LocalDateTime.now());
        category.setCreatorID(userId);
        category.setUpdatorID(userId);
        category.setCreator(userName);
        category.setUpdator(userName);
        categoryRepo.insert(category);
    }

    /** 获取指定父级的二级业态。 */
    public SubCategoryListResponse findListByParent(Long mallId, Integer parentCode) {
        requireMallId(mallId);
        if (parentCode == null) {
            throw new IllegalArgumentException("父业态代码不能为空");
        }
        SubCategoryListResponse response = new SubCategoryListResponse();
        response.setSubCategoryList(categoryRepo.findListByMallIDAndParentID(mallId, parentCode));
        return response;
    }

    /** 删除业态；只对未被商户使用且无子级的业态执行软删除。 */
    public void deleteById(Long id, Long userId, String userName) {
        MallCategory category = getCategory(id, null);
        if (!categoryRepo.findListByMallIDAndParentID(category.getMallID(), category.getCode()).isEmpty()) {
            throw new IllegalArgumentException("该业态下有子业态，无法删除");
        }
        if (shopService.hasShopUsingCategory(category.getMallID(), category.getCode())) {
            throw new IllegalArgumentException("该业态已被商户使用，无法删除");
        }
        categoryRepo.updateStatus(id, Status.Deleted.getCode(), userId, userName);
    }

    /** 修改业态权重。 */
    public void changeRank(Long id, Integer rank, Long userId, String userName) {
        if (rank == null) {
            throw new IllegalArgumentException("权重不能为空");
        }
        getCategory(id, null);
        categoryRepo.updateOrder(id, rank, userId, userName);
    }

    /** 导出全部匹配项，按批次查询，避免把页大小写死为 99999。 */
    public List<MallCategoryExportRow> exportRows(Long mallId, String name, Integer parentId,
                                                   Integer level, Integer status) {
        requireMallId(mallId);
        long count = categoryRepo.countByCondition(mallId, name, parentId, level, status);
        if (count == 0) {
            return List.of();
        }
        Map<Integer, String> parentNames = new HashMap<>();
        for (MallCategory parent : categoryRepo.findListByMallIDAndParentID(mallId, 0)) {
            parentNames.put(parent.getCode(), parent.getName());
        }
        List<MallCategoryExportRow> rows = new ArrayList<>();
        for (int page = 1; rows.size() < count; page++) {
            List<MallCategory> batch = categoryRepo.findListByPage(mallId, name, parentId, level, status, page, 1000);
            if (batch.isEmpty()) {
                break;
            }
            for (MallCategory category : batch) {
                rows.add(toExportRow(category, parentNames));
            }
        }
        return rows;
    }

    private MallCategoryExportRow toExportRow(MallCategory category, Map<Integer, String> parentNames) {
        MallCategoryExportRow row = new MallCategoryExportRow();
        row.setParentId(category.getParentID().longValue());
        row.setParentName(parentNames.getOrDefault(category.getParentID(), "--"));
        row.setCode(category.getCode().longValue());
        row.setName(category.getName());
        row.setCreateTime(format(category.getCreateTime()));
        row.setLastModify(format(category.getUpdateTime()) + "," +
                (category.getUpdator() == null || category.getUpdator().isEmpty()
                        ? category.getCreator() : category.getUpdator()));
        for (StatusEnum value : StatusEnum.values()) {
            if (value.getCode() == category.getStatus()) {
                row.setStatus(value.getDesc());
                break;
            }
        }
        return row;
    }

    private String format(LocalDateTime time) {
        return time == null ? "" : time.format(DATE_FORMAT);
    }

    private MallCategory getCategory(Long id, Long mallId) {
        if (id == null || id <= 0) {
            throw new IllegalArgumentException("业态ID无效");
        }
        MallCategory category = categoryRepo.findById(id);
        if (category == null || Integer.valueOf(Status.Deleted.getCode()).equals(category.getStatus()) ||
                (mallId != null && !mallId.equals(category.getMallID()))) {
            throw new IllegalArgumentException("业态不存在");
        }
        return category;
    }

    private void requireMallId(Long mallId) {
        if (mallId == null || mallId <= 0) {
            throw new IllegalArgumentException("商场ID无效");
        }
    }
}
