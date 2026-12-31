package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.util.URLUtil;
import com.google.common.base.Joiner;
import com.google.common.base.Splitter;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.BizStatusUtil;
import com.jd.mallcoo.crm.common.utils.PinyinUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.OpenApi;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopSimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectShopDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectShopSimpleDTO;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.ShopPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ShopWrapper;
import com.jd.mallcoo.crm.mp.objmapping.ShopMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.mp.upload.EasyExcelUtils;
import com.jd.mallcoo.crm.mp.upload.ShopUploadData;
import com.jd.mallcoo.crm.openapi.contract.OpenApiResult;
import com.jd.mallcoo.crm.openapi.contract.UpdateShopRequest;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.collections4.ListUtils;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.io.InputStream;
import java.nio.charset.StandardCharsets;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * 商户Service
 *
 * @author gelian
 * @date 2020/9/18 20:22
 */
@Service
public class ShopService {

    private static final String MOBILE_FORMAT_REGEX_STRING = "^(0\\d{2,3}-)?\\d{7,8}(#\\d{1,6})?$|^1[0-9]\\d{9}$";
    private static final String MOBILE_400_FORMAT_REGEX_STRING = "^400-[016789]\\\\d{2}-\\\\d{4}$";

    private static final Logger LOGGER = LoggerFactory.getLogger(ShopService.class);

    @Resource
    private ShopRepository shopRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private CategoryRepository categoryRepository;

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;

    @Autowired
    private OpenApi openApi;

    /**
     * 根据项目获取所有可用商户基础信息列表
     *
     * @param request
     * @return
     */
    public BizResult<List<ShopSimple>> getList(GetShopListRequest request) {
        List<Shop> shops = shopRepository.getList(request.getGroupId(), request.getProjectId());
        List<ShopSimple> shopSimples = ShopMapping.INSTANCE.toShopSimples(shops);

        return new BizResult<>(shopSimples);
    }

    /**
     * 根据项目获取所有可用商户基础信息列表
     *
     * @param request
     * @return
     */
    public BizResult<List<ProjectShopSimpleDTO>> getGroupShopList(GetGroupShopListRequest request) {
        List<Project> projects = projectRepository.queryListByGroupId(request.getGroupId());
        if (CollUtil.isEmpty(projects)) {
            return new BizResult<>(new ArrayList<>());
        }

        List<Shop> shops = shopRepository.getList(request.getGroupId(), null);
        List<ProjectShopSimpleDTO> list = shops.stream().collect(Collectors.groupingBy(Shop::getProjectId))
                .entrySet().stream()
                .map(item -> {
                    ProjectShopSimpleDTO dto = new ProjectShopSimpleDTO();
                    String pjName = projects.stream().filter(t -> t.getId().equals(item.getKey())).findFirst().orElse(new Project()).getPjName();
                    dto.setProjectName(pjName);
                    dto.setProjectId(item.getKey());
                    dto.setShops(ShopMapping.INSTANCE.toShopSimples(item.getValue()));
                    return dto;
                })
                .collect(Collectors.toList());

        return new BizResult<>(list);
    }

    /**
     * 分页查询商户列表
     *
     * @param request 查询参数
     * @return
     */
    public Page<Shop> getPage(ShopPageQueryRequest request) {
        ShopPageQueryParam param = ShopMapping.INSTANCE.toPageParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }

        long totalCount = shopRepository.selectPageCount(param);
        List<Shop> list = new ArrayList<>();
        if (totalCount > 0) {
            list = shopRepository.selectPageList(param);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    public boolean updateBizStatus(Long id, Integer bizStatus) {
        Shop shop = shopRepository.getById(id);
        if (shop == null || shop.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(MpBizCodeEnum.SHOP_NOT_EXISTS);
        }

        shop.setBizStatus(bizStatus);
        return shopRepository.update(shop);
    }

    public boolean insertOrUpdate(ShopInsertOrUpdateRequest request) {
        // 校验电话号码格式
        checkTelPhoneFormat(request.getTelPhoneList());

        // 校验商户名称
        checkShopName(request.getGroupId(), request.getProjectId(), request.getName(), request.getId());

        // 判断快速查询号是否存在
        if (StringUtils.isNotEmpty(request.getSearchNum())) {
            Shop shopBySearchNum = shopRepository.selectBySearchNum(request.getGroupId(), request.getProjectId(), request.getSearchNum());
            if (shopBySearchNum != null && !shopBySearchNum.getId().equals(request.getId())) {
                throw new BizException(MpBizCodeEnum.SHOP_WITH_SEARCH_NUM_EXISTS);
            }
        }

        // 判断外部系统商户ID是否存在
        if (StringUtils.isNotEmpty(request.getThirdShopId())) {
            Shop shopByThirdShopId = shopRepository.selectByThirdShopId(request.getGroupId(), request.getProjectId(), request.getThirdShopId());
            if (shopByThirdShopId != null && !shopByThirdShopId.getId().equals(request.getId())) {
                throw new BizException(MpBizCodeEnum.SHOP_WITH_THIRD_SHOP_ID_EXISTS);
            }
        }

        // 更新
        if (request.getId() != null && request.getId() > 0) {
            Shop shop = shopRepository.getById(request.getId());
            if (shop == null || shop.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
                throw new BizException(MpBizCodeEnum.SHOP_NOT_EXISTS);
            }

            Shop updateShop = ShopMapping.INSTANCE.toShop(request);
            updateShop.setGroupId(null);
            updateShop.setProjectId(null);
            shopRepository.update(updateShop);

            return true;
        }

        // 新增

        // 校验集团id、项目id
        Project project = projectRepository.selectById(request.getProjectId());
        if (project == null || project.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }
        if (!project.getGroupId().equals(request.getGroupId())) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS);
        }

        Shop insertShop = ShopMapping.INSTANCE.toShop(request);
        shopRepository.insert(insertShop);

        return true;
    }

    private void checkShopName(Long groupId, Long projectId, String shopName, Long shopId) {
        Shop shop = shopRepository.selectByName(groupId, projectId, shopName);
        if (shop != null && !shop.getId().equals(shopId)) {
            throw new BizException(MpBizCodeEnum.SHOP_WITH_NAME_EXISTS);
        }
    }

    public void checkTelPhoneFormat(List<TelPhone> telPhoneList) {
        if (telPhoneList == null || telPhoneList.isEmpty()) {
            return;
        }

        boolean invalid = telPhoneList.stream().anyMatch(t -> !isPhone(t.getPhone()));
        if (invalid) {
            throw new BizException(MpBizCodeEnum.PHONE_FORMAT_INVALID);
        }
    }

    private boolean isPhone(String phone) {
        return phone.matches(MOBILE_FORMAT_REGEX_STRING) || phone.matches(MOBILE_400_FORMAT_REGEX_STRING);
    }

    public Shop getShopById(Long id) {
        return shopRepository.getById(id);
    }

    public List<Shop> getShopByShopNameOrSearchNum(Long groupId, Long projectId, String shopNameOrSearchNum) {
        return shopRepository.getShopByShopNameOrSearchNum(groupId, projectId, shopNameOrSearchNum);
    }

    /**
     * 导入商户
     *
     * @param groupId     集团id
     * @param projectId   项目id
     * @param inputStream 文件流
     * @return
     */
    public boolean uploadShops(@NotNull Long groupId, @NotNull Long projectId, @NotNull InputStream inputStream) {
        EasyExcelUtils.handle(inputStream, 0, 2, saveShop(groupId, projectId), checkShop(groupId, projectId), ShopUploadData.class);
        return true;
    }

    private Consumer<List<ShopUploadData>> saveShop(Long groupId, Long projectId) {
        return list -> {
            try {
                List<Shop> insertList = new ArrayList<>();
                List<Shop> updateList = new ArrayList<>();

                for (ShopUploadData shopData : list) {
                    List<String> pinyin = PinyinUtil.getFullAndFirstSpell(shopData.getName());

                    Shop originShop = shopRepository.selectByName(groupId, projectId, shopData.getName());
                    if (originShop != null) {
                        buildUpdateShop(shopData, pinyin, originShop);
                        updateList.add(originShop);
                        continue;
                    }

                    Shop shop = buidInsertShop(groupId, projectId, shopData, pinyin);
                    insertList.add(shop);
                }

                if (!CollectionUtils.isEmpty(insertList)) {
                    shopRepository.insertBatch(insertList);
                }
                if (!CollectionUtils.isEmpty(updateList)) {
                    shopRepository.batchUpdateById(updateList);
                }
            } catch (Exception e) {
                LOGGER.error("上传商户异常", e);
            }
        };
    }

    private Function<List<ShopUploadData>, Boolean> checkShop(Long groupId, Long projectId) {
        return list -> {
            if (CollectionUtils.isEmpty(list)) {
                return true;
            }

            // 错误信息列表
            ArrayList<String> errorMsgs = new ArrayList<>();

            for (int i = 0; i < list.size(); i++) {
                ShopUploadData currentShop = list.get(i);
                int rowIndex = currentShop.getRowIndex();

                if (currentShop.getShopType() == null) {
                    errorMsgs.add("第" + rowIndex + "行商户类型未填写或填写有误");
                }
                if (StringUtils.isBlank(currentShop.getName())) {
                    errorMsgs.add("第" + rowIndex + "行商户名称不能为空");
                } else {
                    if (currentShop.getName().length() > 50) {
                        errorMsgs.add("第" + rowIndex + "行商户名称长度不能超过50个字符");
                    }
                    if (list.stream().filter(t -> t.getName() != null && t.getName().equals(currentShop.getName())).count() > 1) {
                        errorMsgs.add("第" + rowIndex + "行商户名称已重复出现");
                    }
                }
                if (!StringUtils.isBlank(currentShop.getSecondaryName()) && currentShop.getSecondaryName().length() > 50) {
                    errorMsgs.add("第" + rowIndex + "行商户别名长度不能超过50个字符");
                }

                if (StringUtils.isBlank(currentShop.getCommercialTypeName())) {
                    errorMsgs.add("第" + rowIndex + "行商户一级业态不能为空");
                } else {
                    if (currentShop.getCommercialTypeName().length() > 20) {
                        errorMsgs.add("第" + rowIndex + "行商户一级业态长度不能超过20个字符");
                    } else {
                        Category topCategory = categoryRepository.selectByName(groupId, projectId, 0, currentShop.getCommercialTypeName());
                        if (topCategory == null) {
                            errorMsgs.add("第" + rowIndex + "行填写的商户一级业态无法在数据库中找到对应的业态");
                        } else {
                            currentShop.setCommercialTypeId(topCategory.getCode());

                            if (StringUtils.isBlank(currentShop.getSubCommercialTypeName())) {
                                errorMsgs.add("第" + rowIndex + "行商户二级业态不能为空");
                            } else {
                                if (currentShop.getSubCommercialTypeName().length() > 20) {
                                    errorMsgs.add("第" + rowIndex + "行商户二级业态长度不能超过20个字符");
                                } else {
                                    // 查询数据库中业态是否存在
                                    Category secondCategory = categoryRepository.selectByName(groupId, projectId, topCategory.getCode(), currentShop.getSubCommercialTypeName());
                                    if (secondCategory == null) {
                                        errorMsgs.add("第" + rowIndex + "行填写的商户二级业态无法在数据库中找到对应的业态");
                                    } else {
                                        currentShop.setSubCommercialTypeId(secondCategory.getCode());
                                    }
                                }
                            }
                        }
                    }
                }

                if (!StringUtils.isBlank(currentShop.getBizDesc()) && currentShop.getBizDesc().length() > 2000) {
                    errorMsgs.add("第" + rowIndex + "行简介长度不能超过2000个字符");
                }
                if (!StringUtils.isBlank(currentShop.getAddress()) && currentShop.getAddress().length() > 200) {
                    errorMsgs.add("第" + rowIndex + "行地址长度不能超过200个字符");
                }
                if (!StringUtils.isBlank(currentShop.getSearchNum())) {
                    if (currentShop.getSearchNum().length() > 50) {
                        errorMsgs.add("第" + rowIndex + "行快速查询号长度不能超过50个字符");
                    } else {
                        // 判断快速查询号是否存在
                        Shop shopBySearchNum = shopRepository.selectBySearchNum(groupId, projectId, currentShop.getSearchNum());
                        if (shopBySearchNum != null && !shopBySearchNum.getName().equals(currentShop.getName())) {
                            errorMsgs.add("第" + rowIndex + "行快速查询号" + currentShop.getSearchNum() + "已存在，请修改后重试");
                        }
                    }
                }
                if (!StringUtils.isBlank(currentShop.getThirdShopId())) {
                    if (currentShop.getThirdShopId().length() > 32) {
                        errorMsgs.add("第" + rowIndex + "行第三方商户ID长度不能超过32个字符");
                    } else {
                        // 判断第三方商户ID是否存在
                        Shop shopByThirdShopId = shopRepository.selectByThirdShopId(groupId, projectId, currentShop.getThirdShopId());
                        if (shopByThirdShopId != null && !shopByThirdShopId.getName().equals(currentShop.getName())) {
                            errorMsgs.add("第" + rowIndex + "行第三方商户ID" + currentShop.getThirdShopId() + "已存在，请修改后重试");
                        }
                    }
                }

                List<com.jd.mallcoo.crm.pojo.json.TelPhone> telPhones = new ArrayList<>();
                if (!StringUtils.isBlank(currentShop.getTelPhoneString())) {
                    List<String> tels = Splitter.on("/").trimResults().splitToList(currentShop.getTelPhoneString());
                    if (!CollectionUtils.isEmpty(tels)) {
                        for (String tel : tels) {
                            List<String> telComplex = Splitter.on("：").omitEmptyStrings().trimResults().splitToList(tel);
                            if (CollectionUtils.isEmpty(telComplex) || telComplex.size() != 2) {
                                errorMsgs.add("第" + rowIndex + "行电话格式错误，请修改后重试");
                                telPhones = new ArrayList<>();
                                break;
                            }

                            if (!this.isPhone(telComplex.get(1))) {
                                errorMsgs.add("第" + rowIndex + "行电话格式错误，请修改后重试");
                                telPhones = new ArrayList<>();
                                break;
                            }

                            com.jd.mallcoo.crm.pojo.json.TelPhone telPhone = new com.jd.mallcoo.crm.pojo.json.TelPhone();
                            telPhone.phoneRemark = telComplex.get(0);
                            telPhone.phone = telComplex.get(1);
                            telPhones.add(telPhone);
                        }

                    }
                }
                currentShop.setTelPhoneList(telPhones);
            }

            if (!errorMsgs.isEmpty()) {
                throw new BizException(0, Joiner.on(",").join(errorMsgs));
            }

            return true;
        };
    }

    private Shop buidInsertShop(Long groupId, Long projectId, ShopUploadData shopData, List<String> pinyin) {
        Shop shop = new Shop();
        shop.setGroupId(groupId);
        shop.setProjectId(projectId);
        shop.setName(shopData.getName());
        shop.setSecondaryName(shopData.getSecondaryName());
        shop.setSearchNum(shopData.getSearchNum());
        shop.setPinyin(Joiner.on(",").join(pinyin));
        shop.setCommercialTypeId(shopData.getCommercialTypeId());
        shop.setCommercialTypeName(shopData.getCommercialTypeName());
        shop.setSubCommercialTypeId(shopData.getSubCommercialTypeId());
        shop.setSubCommercialTypeName(shopData.getSubCommercialTypeName());
        shop.setShopType(shopData.getShopType());
        shop.setBizDesc(shopData.getBizDesc());
        shop.setAddress(shopData.getAddress());
        shop.setThirdShopId(shopData.getThirdShopId());
        shop.setTelPhoneList(shopData.getTelPhoneList());
        return shop;
    }

    private void buildUpdateShop(ShopUploadData shopData, List<String> pinyin, Shop originShop) {
        originShop.setShopType(shopData.getShopType());
        originShop.setSecondaryName(shopData.getSecondaryName());
        originShop.setBizDesc(shopData.getBizDesc());
        originShop.setAddress(shopData.getAddress());
        originShop.setSearchNum(shopData.getSearchNum());
        originShop.setPinyin(Joiner.on(",").join(pinyin));
        originShop.setCommercialTypeId(shopData.getCommercialTypeId());
        originShop.setCommercialTypeName(shopData.getCommercialTypeName());
        originShop.setSubCommercialTypeId(shopData.getSubCommercialTypeId());
        originShop.setSubCommercialTypeName(shopData.getSubCommercialTypeName());
        originShop.setTelPhoneList(shopData.getTelPhoneList());
        originShop.setThirdShopId(shopData.getThirdShopId());
    }

    /**
     * 导出商户列表
     *
     * @param request 查询参数
     * @return
     */
    public boolean ExportShopList(ShopPageQueryRequest request) {
        ShopPageQueryParam param = ShopMapping.INSTANCE.toPageParam(request);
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
            sqlBuilder.append(MessageFormat.format(" and project_id={0}", param.getProjectId().toString()));
        }
        if (StringUtils.isNotEmpty(param.getName())) {
            sqlBuilder.append(MessageFormat.format(" and name like ''%{0}%''", param.getName()));
        }
        if (param.getShopType() != null) {
            sqlBuilder.append(MessageFormat.format(" and shop_type={0}", param.getShopType().toString()));
        }
        if (param.getBizStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and biz_status={0}", param.getBizStatus().toString()));
        }
        if (param.getCommercialTypeId() != null) {
            sqlBuilder.append(MessageFormat.format(" and commercial_type_id={0}", param.getCommercialTypeId().toString()));
        }
        if (param.getSubCommercialTypeId() != null) {
            sqlBuilder.append(MessageFormat.format(" and sub_commercial_type_id={0}", param.getSubCommercialTypeId().toString()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and create_time<=''{0}''", param.getCreateTimeEnd()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        task.setTaskType(ExportTaskTypeEnum.SHOPLIST.getCode());
        task.setTaskName(ExportTaskTypeEnum.SHOPLIST.getDesc());
        task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }

    /**
     * 同步商户
     *
     * @param request
     * @return
     */
    public BizResult sync(SyncShopRequest request) {
        Project project = projectRepository.getById(request.getProjectId());
        if (project == null || project.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_NORMAL);
        }

        List<UpdateShopRequest> paramList = new ArrayList<>();
        StringBuilder errorMsgs = new StringBuilder();

        // 查询项目下的所有商户
        List<Shop> shops = shopRepository.getList(project.getId());
        // 查询项目下的所有业态
        List<Category> categories = categoryRepository.selectByGroupIdProjectId(project.getGroupId(), project.getId());

        for (Shop shop : shops) {
            Optional<Category> categoryOptional = categories.stream()
                    .filter(t -> t.getLevel() == 1 && t.getCode() != null && t.getCode().equals(shop.getCommercialTypeId()))
                    .findFirst();
            Optional<Category> subCategoryOptional = categories.stream()
                    .filter(t -> t.getLevel() == 2 && t.getCode() != null && t.getCode().equals(shop.getSubCommercialTypeId()))
                    .findFirst();
            if (categoryOptional.isEmpty() || subCategoryOptional.isEmpty()) {
                errorMsgs.append(MessageFormat.format("{0}-业态数据不完整；", shop.getName()));
                continue;
            }

            UpdateShopRequest param = new UpdateShopRequest();
            param.setId(shop.getId());
            param.setName(URLUtil.encodeAll(shop.getName(), StandardCharsets.UTF_8));
            param.setSecondaryName(URLUtil.encodeAll(shop.getSecondaryName(), StandardCharsets.UTF_8));
            param.setPinyin(URLUtil.encodeAll(shop.getPinyin(), StandardCharsets.UTF_8));
            param.setShopType(shop.getShopType());
            param.setCommercialTypeId(categoryOptional.get().getId());
            param.setSubCommercialTypeId(subCategoryOptional.get().getId());
            param.setBizDesc(URLUtil.encodeAll(shop.getBizDesc(), StandardCharsets.UTF_8));
            param.setAddress(URLUtil.encodeAll(shop.getAddress(), StandardCharsets.UTF_8));
            param.setBizStatus(BizStatusUtil.toMpStatus(shop.getBizStatus()));
            param.setTelPhoneList(shop.getTelPhoneList());
            param.setSearchNum(URLUtil.encodeAll(shop.getSearchNum(), StandardCharsets.UTF_8));
            paramList.add(param);
        }

        LOGGER.error("sync shop error, source data invalid: " + errorMsgs.toString());

        BizResult result = new BizResult();

        // list按每组20条进行分割
        List<List<UpdateShopRequest>> partition = ListUtils.partition(paramList, 20);
        for (List<UpdateShopRequest> innerList : partition) {
            OpenApiResult openApiResult = openApi.batchUpdateShop(project.getGroupId(), project.getId(), innerList);
            if (!openApiResult.success()) {
                LOGGER.error("batchUpdateShop failed: " + openApiResult.getMessage());
                result.setBizCode(openApiResult.getCode());
                result.setMsg(openApiResult.getMessage());
                break;
            }
        }

        return result;
    }

    public BizResult<List<ProjectShopDTO>> getMemberPoolShops(Long memberPoolId) {
        BizResult<List<ProjectShopDTO>> result = new BizResult<>();
        result.data = new ArrayList<>();
        if (memberPoolId == null) {
            return result;
        }
        List<ShopWrapper> shops = shopRepository.getWrapperShopsByMemberPoolId(memberPoolId);
        if (CollUtil.isEmpty(shops)) {
            return result;
        }

        Map<Long, List<ShopWrapper>> shopMap = shops.stream().collect(Collectors.groupingBy(ShopWrapper::getProjectId));
        for (Map.Entry<Long, List<ShopWrapper>> entry : shopMap.entrySet()) {
            ProjectShopDTO projectShopDTO = new ProjectShopDTO();
            projectShopDTO.setProjectId(entry.getKey());
            projectShopDTO.setProjectName(entry.getValue().get(0).getProjectName());
            projectShopDTO.setShops(ShopMapping.INSTANCE.toListDTO2(entry.getValue()));

            result.data.add(projectShopDTO);
        }

        return result;
    }

    public BizResult<List<ProjectShopDTO>> getBonusPoolShops(Long bonusPoolId) {
        BizResult<List<ProjectShopDTO>> result = new BizResult<>();
        result.data = new ArrayList<>();
        if (bonusPoolId == null) {
            return result;
        }
        List<ShopWrapper> shops = shopRepository.getWrapperShopsByBonusPoolId(bonusPoolId);
        if (CollUtil.isEmpty(shops)) {
            return result;
        }

        Map<Long, List<ShopWrapper>> shopMap = shops.stream().collect(Collectors.groupingBy(ShopWrapper::getProjectId));
        for (Map.Entry<Long, List<ShopWrapper>> entry : shopMap.entrySet()) {
            ProjectShopDTO projectShopDTO = new ProjectShopDTO();
            projectShopDTO.setProjectId(entry.getKey());
            projectShopDTO.setProjectName(entry.getValue().get(0).getProjectName());
            projectShopDTO.setShops(ShopMapping.INSTANCE.toListDTO2(entry.getValue()));

            result.data.add(projectShopDTO);
        }

        return result;
    }
}