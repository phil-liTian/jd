package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;

import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.enums.ApprovalStatusEnum;
import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.mp.contract.dto.bahq.OwnerVerifyExportDTO;
import com.jd.mallcoo.custom.mp.contract.request.bahq.*;
import com.jd.mallcoo.custom.mp.contract.response.bahq.OwnerVerifyRecordResponse;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMcAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.medal.MedalClient;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.DelUserMedalForOpenRequest;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.grantMedalByMobileForOpenRequest;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.grantMedalByMobileForOpenResponse;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.bahq.CommunityBuildingRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.bahq.OwnerVerifyRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.CommunityBuilding;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.OwnerVerifyRecord;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;
import org.springframework.web.multipart.MultipartFile;

import java.nio.charset.StandardCharsets;

/**
 * @Description 宝安华强广场后台服务层
 * @Author qianbingshun.1
 * @Date 2025/10/16 15:42
 **/
@Service("bahqOwnerService")
public class BAHQOwnerService extends ServiceBase {

    /**
     * 配置key
     */
    private final static String EXT_CONFIG_KEY = "BAHQ_OWNER_CONFIG";

    /**
     * 目标卡级
     */
    public static final String PARAM_KEY_TARGET_LEVEL = "targetLevel";

    /**
     * 勋章ID
     */
    public static final String PARAM_KEY_MEDAL_ID = "medalId";

    /**
     * 附件导出链接模版
     */
    public static final String PARAM_KEY_AFFIX_EXPORT_URL = "affixExportUrl";

    @Autowired
    private CommunityBuildingRepository communityBuildingRepository;

    @Autowired
    private OwnerVerifyRecordRepository ownerVerifyRecordRepository;

    @Autowired
    private RedissonClient redissonClient;

    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private MedalClient medalClient;

    /**
     * 解析数据json文件并对内容进行校验
     *
     * @param request 请求参数
     * @return 解析后的数据
     */
    private List<CommunityBuilding> parseAndValidate(ImportCommunityBuildingRequest request) {
        if (request.getMallID() == null || request.getMallID() <= 0) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "解析失败: mallId不能为空");
        }

        if (request.getFile() == null) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "解析失败: 请正确上传文件");
        }

        // 解析文件数据
        List<CommunityBuilding> communityBuildings = parseJsonFile(request.getFile());
        if (communityBuildings == null || communityBuildings.isEmpty()) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "解析失败: 文件内容为空");
        }

        // 使用lambda表达式设置mallId字段
        communityBuildings.forEach(building -> building.setMallid(request.getMallID()));

        // 验证数据内容
        String validationError = validateCommunityData(communityBuildings);
        if (validationError != null) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), validationError);
        }
        return communityBuildings;
    }

    /**
     * 全量覆盖性数据初始化。即：在入参文件内容不为空时，将删除入参mallID相关的所有数据，按照入参文件内容进行保存
     *
     * @param request 请求参数
     * @return 处理结果
     */
    public String fullInitCommunityBuilding(ImportCommunityBuildingRequest request) {
        try {
            List<CommunityBuilding> communityBuildings = parseAndValidate(request);

            long deleteCount = communityBuildingRepository.deleteByMallId(request.getMallID());
            // 将数据保存到数据库
            communityBuildingRepository.batchSaveEntity(communityBuildings);

            return "成功解析并保存" + communityBuildings.size() + "条记录；共删除" + deleteCount + "条历史数据";
        } catch (Exception e) {
            logger.info("fullInitCommunityBuilding error", e);
            return "解析失败: " + e.getMessage();
        }
    }

    /**
     * 增量覆盖更新或新增数据。即：在入参文件内容不为空时，将按照入参文件内容进行保存，已存在的数据进行覆盖性更新，不存在的数据进行新增
     * 数据唯一条件：communityCode+buildingCode
     *
     * @param request 请求参数
     * @return 处理结果
     */
    public String appendCommunityBuilding(ImportCommunityBuildingRequest request) {
        try {
            List<CommunityBuilding> communityBuildings = parseAndValidate(request);

            List<CommunityBuilding> existedDataList = communityBuildingRepository.findByMallId(request.getMallID());

            // 对比数据库已存在的数据和解析的入参文件数据
            // 以communityCode+buildingCode为唯一条件，数据库中已存在的使用入参数据进行覆盖性更新，不存在的则新增
            List<CommunityBuilding> toUpdateList = new ArrayList<>();
            List<CommunityBuilding> toInsertList = new ArrayList<>();

            // 使用lambda表达式和Stream API处理数据对比和更新
            communityBuildings.forEach(newBuilding -> {
                // 查找匹配的已存在记录
                existedDataList.stream()
                        .filter(existedBuilding ->
                                existedBuilding.getCommunityCode().equals(newBuilding.getCommunityCode()) &&
                                        existedBuilding.getBuildingCode().equals(newBuilding.getBuildingCode()))
                        .findFirst()
                        .ifPresentOrElse(
                                // 找到匹配记录，进行更新
                                existedBuilding -> {
                                    CommunityBuilding update = existedBuilding.CreateEntity();
                                    update.setCommunityName(newBuilding.getCommunityName());
                                    update.setCommunitySort(newBuilding.getCommunitySort());
                                    update.setBuildingName(newBuilding.getBuildingName());
                                    update.setBuildingSort(newBuilding.getBuildingSort());
                                    update.setMinFloor(newBuilding.getMinFloor());
                                    update.setMaxFloor(newBuilding.getMaxFloor());
                                    update.setAvailableSuffixes(newBuilding.getAvailableSuffixes());
                                    update.setMallid(newBuilding.getMallid());
                                    toUpdateList.add(update);
                                },
                                // 未找到匹配记录，添加到新增列表
                                () -> toInsertList.add(newBuilding)
                        );
            });

            // 使用lambda表达式批量更新数据
            toUpdateList.forEach(communityBuildingRepository::saveEntity);

            // 批量插入新数据
            if (!toInsertList.isEmpty()) {
                communityBuildingRepository.batchSaveEntity(toInsertList);
            }

            return "成功处理" + communityBuildings.size() + "条记录，其中更新" + toUpdateList.size() + "条，新增" + toInsertList.size() + "条";
        } catch (Exception e) {
            logger.info("appendCommunityBuilding error", e);
            return "解析失败: " + e.getMessage();
        }
    }


    /**
     * 根据入参的id字段查询数据库，若能查到数据，则根据入参数据进行覆盖更新
     *
     * @param request 小区楼栋信息请求
     * @return 更新是否成功
     */
    public Boolean updateOneCommunityBuilding(CommunityBuildingRequest request) {
        if (request == null || request.getId() == null || request.getId() <= 0) {
            logger.info("updateOneCommunityBuilding error: 参数错误，id不能为空");
            return false;
        }
        if (request.getMallID() == null || request.getMallID() <= 0) {
            logger.info("updateOneCommunityBuilding error: 参数错误，mallID不能为空");
            return false;
        }

        try {
            // 根据id查询数据库中的记录
            CommunityBuilding existedData = communityBuildingRepository.queryById(request.getId());
            if (existedData == null) {
                logger.info("updateOneCommunityBuilding error: 未找到id为{}的记录", request.getId());
                return false;
            }

            // 创建更新实体
            CommunityBuilding update = existedData.CreateEntity();

            // 设置更新字段
            update.setCommunityName(request.getCommunityName());
            update.setCommunityCode(request.getCommunityCode());
            update.setCommunitySort(request.getCommunitySort());
            update.setBuildingName(request.getBuildingName());
            update.setBuildingCode(request.getBuildingCode());
            update.setBuildingSort(request.getBuildingSort());
            update.setMinFloor(request.getMinFloor());
            update.setMaxFloor(request.getMaxFloor());
            update.setAvailableSuffixes(request.getAvailableSuffixes());
            update.setMallid(request.getMallID());

            // 保存更新
            communityBuildingRepository.saveEntity(update);

            return true;
        } catch (Exception e) {
            logger.warn("updateOneCommunityBuilding error", e);
            return false;
        }
    }

    /**
     * 删除入参id对应的数据
     *
     * @param request ID请求参数
     * @return 删除是否成功
     */
    public Boolean delOneCommunityBuilding(IDRequest request) {
        if (request == null || request.getId() == null || request.getId() <= 0) {
            logger.info("delOneCommunityBuilding error: 参数错误，id不能为空");
            return false;
        }

        try {
            // 先查询数据是否存在
            CommunityBuilding existedData = communityBuildingRepository.queryById(request.getId());
            if (existedData == null) {
                logger.info("delOneCommunityBuilding error: 未找到id为{}的记录", request.getId());
                return false;
            }

            // 删除数据
            return communityBuildingRepository.delById(request.getId());
        } catch (Exception e) {
            logger.warn("delOneCommunityBuilding error", e);
            return false;
        }
    }

    /**
     * 解析JSON文件
     *
     * @param file 数据json文件
     * @return 解析后的数据
     */
    private List<CommunityBuilding> parseJsonFile(MultipartFile file) {
        try {
            // 读取文件内容为字符串
            String jsonContent = new String(file.getBytes(), StandardCharsets.UTF_8);

            // 使用JSONArray直接解析JSON字符串
            JSONArray jsonArray = JSON.parseArray(jsonContent);
            List<CommunityBuilding> result = new ArrayList<>();

            // 手动将JSON对象转换为CommunityBuilding对象
            for (int i = 0; i < jsonArray.size(); i++) {
                JSONObject jsonObject = jsonArray.getJSONObject(i);
                CommunityBuilding building = CommunityBuilding.CreateEntity(CommunityBuilding.class);

                // 手动设置每个字段
                building.setCommunityName(jsonObject.getString("communityName"));
                building.setCommunityCode(jsonObject.getString("communityCode"));
                building.setCommunitySort(jsonObject.getInteger("communitySort"));
                building.setBuildingName(jsonObject.getString("buildingName"));
                building.setBuildingCode(jsonObject.getString("buildingCode"));
                building.setBuildingSort(jsonObject.getInteger("buildingSort"));
                building.setMinFloor(jsonObject.getInteger("minFloor"));
                building.setMaxFloor(jsonObject.getInteger("maxFloor"));

                // 处理数组类型的字段
                List<String> suffixes = new ArrayList<>();
                JSONArray suffixArray = jsonObject.getJSONArray("availableSuffixes");
                if (suffixArray != null) {
                    for (int j = 0; j < suffixArray.size(); j++) {
                        suffixes.add(suffixArray.getString(j));
                    }
                }
                building.setAvailableSuffixes(suffixes);

                // 创建/修改相关字段默认值
                defaualVal(building);

                result.add(building);
            }

            return result;
        } catch (Exception e) {
            throw new RuntimeException("JSON文件解析失败：" + e.getMessage());
        }
    }

    /**
     * 验证社区楼栋数据
     * 1. 相同communityCode的数据communityName和communitySort需要相同
     * 2. 不同communityCode的communitySort应该不同
     * 3. 同个communityCode下的不同buildingCode的buildingSort应该不同
     *
     * @param communityBuildings 社区楼栋数据列表
     * @return 错误信息，如果验证通过则返回null
     */
    private String validateCommunityData(List<CommunityBuilding> communityBuildings) {
        // 按communityCode分组
        Map<String, List<CommunityBuilding>> groupedByCode = communityBuildings.stream()
                .collect(Collectors.groupingBy(CommunityBuilding::getCommunityCode));

        // 用于检查不同communityCode的communitySort是否重复
        Map<Integer, String> communitySortMap = new HashMap<>();

        // 检查每个分组内的数据
        for (Map.Entry<String, List<CommunityBuilding>> entry : groupedByCode.entrySet()) {
            String communityCode = entry.getKey();
            List<CommunityBuilding> buildings = entry.getValue();

            if (buildings.isEmpty()) {
                continue;
            }

            // 获取第一个记录的communityName和communitySort作为参考
            String referenceName = buildings.get(0).getCommunityName();
            Integer referenceSort = buildings.get(0).getCommunitySort();

            // 检查不同communityCode的communitySort是否重复
            if (communitySortMap.containsKey(referenceSort)) {
                String existingCode = communitySortMap.get(referenceSort);
                return String.format("验证失败: 小区编码【%s】和【%s】的小区排序值都为 %d，不同小区的排序值不能相同",
                        existingCode, communityCode, referenceSort);
            } else {
                communitySortMap.put(referenceSort, communityCode);
            }

            // 用于检查同一社区内不同buildingCode的buildingSort是否重复
            Map<Integer, String> buildingSortMap = new HashMap<>();

            // 检查所有记录
            for (CommunityBuilding building : buildings) {
                // 检查communityName一致性
                if (!Objects.equals(building.getCommunityName(), referenceName)) {
                    return String.format("验证失败: 同小区编码【%s】的小区名称不一致，存在 '%s' 和 '%s'",
                            communityCode, referenceName, building.getCommunityName());
                }

                // 检查communitySort一致性
                if (!Objects.equals(building.getCommunitySort(), referenceSort)) {
                    return String.format("验证失败: 同小区编码【%s】的小区排序不一致，存在 %d 和 %d",
                            communityCode, referenceSort, building.getCommunitySort());
                }

                // 检查同一社区内不同buildingCode的buildingSort是否重复
                Integer buildingSort = building.getBuildingSort();
                String buildingCode = building.getBuildingCode();

                if (buildingSortMap.containsKey(buildingSort)) {
                    String existingBuildingCode = buildingSortMap.get(buildingSort);
                    return String.format("验证失败: 小区编码【%s】下的楼栋编码【%s】和【%s】的楼栋排序值都为 %d，同一小区内不同楼栋的排序值不能相同",
                            communityCode, existingBuildingCode, buildingCode, buildingSort);
                } else {
                    buildingSortMap.put(buildingSort, buildingCode);
                }
            }
        }

        // 验证通过
        return null;
    }

    /**
     * 根据入参条件分页查询业主认证记录
     *
     * @param request 查询条件
     * @return 分页查询结果
     */
    public Pager<OwnerVerifyRecordResponse> queryOwnerVerifyRecord(OwnerVerifyRecordRequest request) {
        logger.info("queryOwnerVerifyRecord request: {}", JSON.toJSONString(request));
        if (request == null) {
            logger.info("queryOwnerVerifyRecord error: 参数为空");
            return new Pager<>(1, 10, 0, new ArrayList<>());
        }
        Pager<OwnerVerifyRecord> pageResult = ownerVerifyRecordRepository.pageQueryOwnerVerifyRecord(request);

        List<OwnerVerifyRecordResponse> data = Optional.ofNullable(pageResult.getData()).orElse(new ArrayList<>()).stream()
                .map(x -> {
                    OwnerVerifyRecordResponse responseItem = new OwnerVerifyRecordResponse();
                    BeanUtils.copyProperties(x, responseItem);
                    responseItem.setReviewStatusStr(ApprovalStatusEnum.getDescByCode(responseItem.getReviewStatus()));
                    responseItem.setMallID(x.getMallid());
                    return responseItem;
                })
                .collect(Collectors.toList());
        return new Pager<>(pageResult.getPageIndex(), pageResult.getPageSize(), pageResult.getTotalCount(), data);

    }


    public OwnerVerifyRecordResponse getOwnerVerifyRecordDetail(IDRequest request) {
        logger.info("getOwnerVerifyRecordDetail request: {}", JSON.toJSONString(request));

        OwnerVerifyRecord ownerVerifyRecord = ownerVerifyRecordRepository.queryById(request.getId());
        OwnerVerifyRecordResponse responseItem = new OwnerVerifyRecordResponse();
        BeanUtils.copyProperties(ownerVerifyRecord, responseItem);
        responseItem.setReviewStatusStr(ApprovalStatusEnum.getDescByCode(responseItem.getReviewStatus()));
        responseItem.setMallID(ownerVerifyRecord.getMallid());

        return responseItem;
    }


    @Transactional(rollbackFor = Exception.class)
    public Boolean approvalOwnerVerifyRecord(ApprovalRequest request) {
        logger.info("approvalOwnerVerifyRecord request: {}", JSON.toJSONString(request));

        RLock lock = null;
        try {
            lock = redissonClient.getLock("ownerVerifyApprovalLock-" + request.getId());
            if (lock.tryLock(30, TimeUnit.SECONDS)) {
                // 1.查询入参ID的业主认证记录，若不存在直接抛异常提示"当前记录不存在"
                OwnerVerifyRecord ownerVerifyRecord = ownerVerifyRecordRepository.queryById(request.getId());
                if (ownerVerifyRecord == null) {
                    throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "当前记录不存在");
                }

                // 校验认证记录状态，若记录为审核中，则进行状态更新。否则提示"当前记录状态不是审核中，无法审核"
//                if (!ApprovalStatusEnum.PENDING.getCode().equals(ownerVerifyRecord.getReviewStatus())) {
//                    throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "当前记录状态不是审核中，无法审核");
//                }

                // 读取配置信息
                String targetLevelCfg = getExtConfig(ownerVerifyRecord.getMallid(), EXT_CONFIG_KEY, PARAM_KEY_TARGET_LEVEL);
                String medalIdCfg = getExtConfig(ownerVerifyRecord.getMallid(), EXT_CONFIG_KEY, PARAM_KEY_MEDAL_ID);
                if (StringUtils.isBlank(targetLevelCfg) || StringUtils.isBlank(medalIdCfg)) {
                    throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "系统配置错误【MallExtentionConfig】");
                }
                long targetCardLevel = Long.parseLong(targetLevelCfg);
                long medalID = Long.parseLong(medalIdCfg);
                long ownerUid = Long.parseLong(ownerVerifyRecord.getOwnerUid());


                // 3.调用用户中心查询用户卡等级，如果是微卡/银卡，则调整卡等级接口升级为金卡等级

                // 查询业主的系统会员卡
                BaseMcAPIResponse<GetMallCardResponse> cardRes = clientUser.getMallCard(new GetMallCardRequest(
                        ownerVerifyRecord.getMallid(), ownerUid,
                        ownerVerifyRecord.getOwnerMallCardNo(), ownerVerifyRecord.getOwnerPhone()));
                if (cardRes.getCode() != 1) {
                    throw new BizException(cardRes.getCode(), cardRes.getMessage());
                }
                // 查询商场的卡级配置
                BaseMcAPIResponse<List<MemberCardConfigModel>> mallCardSetting = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(ownerVerifyRecord.getMallid()));
                if (mallCardSetting.getCode() != 1) {
                    throw new BizException(mallCardSetting.getCode(), mallCardSetting.getMessage());
                }
                // 目标卡级
                Optional<MemberCardConfigModel> tagCardLevel = mallCardSetting.getData().stream().filter(x -> x.getCardLevel() == targetCardLevel).findAny();
                if (tagCardLevel.isEmpty()) {
                    throw new BizException(0, "目标卡等级错误");
                }
                logger.info("目标卡级：{}", JSON.toJSONString(tagCardLevel.get()));
                // 判断用户的当前卡级和目标卡级的大小关系
                if (tagCardLevel.get().getCardLevel() > cardRes.getData().getCardLevel()) {
                    // 调整卡级
                    UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                    updateMallCardRequest.setMallId(ownerVerifyRecord.getMallid());
                    updateMallCardRequest.setuId(ownerUid);
                    Map<String, String> map = new HashMap<>();
                    map.put("MemberCardConfigID", String.valueOf(tagCardLevel.get().getId()));
                    map.put("GraderecordRemark", "宝安华强业主认证调整卡级");
                    updateMallCardRequest.setUpdateDic(map);
                    var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
                    if (updateCardRes.getCode() != 1) {
                        throw new BizException(updateCardRes.getCode(), updateCardRes.getMessage());
                    }
                }

                // 4. 调用发放勋章接口
                ResultVO<List<grantMedalByMobileForOpenResponse>> grantMedalRes = medalClient.grantMedalByMobileForOpen(new grantMedalByMobileForOpenRequest() {{
                    setMallID(ownerVerifyRecord.getMallid());
                    setMobile(ownerVerifyRecord.getOwnerPhone());
                    setMedalID(medalID);
                }});
                if (grantMedalRes.code != 1) {
                    throw new BizException(grantMedalRes.code, grantMedalRes.msg);
                }

                // 2.更新认证记录状态为审核不通过，并更新审核不通过原因
                OwnerVerifyRecord updateRecord = ownerVerifyRecord.CreateEntity();
                updateRecord.setReviewStatus(ApprovalStatusEnum.PASS.getCode());
                updateRecord.setReviewDesc(request.getReviewDesc());
                updateRecord.setReviewTime(LocalDateTime.now());
                CMSUserDTO currUser = getCurrUser();
                updateRecord.setReviewerId(currUser.getId());
                updateRecord.setReviewerName(currUser.getName());
                updateRecord.setBeforeCardLevel(cardRes.getData().getCardLevel());
                updateRecord.setBeforeCardLevelName(cardRes.getData().getCardTitle());
                updateRecord.setMedalId(medalID);
                // 保存更新后的记录
                ownerVerifyRecordRepository.saveEntity(updateRecord);

            }
        } catch (BizException be) {
            throw be;
        } catch (Exception e) {
            logger.warn("approvalOwnerVerifyRecord error", e);
            throw new BizException(CodeEnum.FAIL);
        } finally {
            if (lock != null && lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }

        return true;
    }


    public Boolean rejectOwnerVerifyRecord(ApprovalRequest request) {
        logger.info("rejectOwnerVerifyRecord request: {}", JSON.toJSONString(request));
        RLock lock = null;
        try {
            lock = redissonClient.getLock("ownerVerifyApprovalLock-" + request.getId());
            if (lock.tryLock(30, TimeUnit.SECONDS)) {
                // 查询入参ID的业主认证记录，若不存在直接抛异常提示"当前记录不存在"
                OwnerVerifyRecord ownerVerifyRecord = ownerVerifyRecordRepository.queryById(request.getId());
                if (ownerVerifyRecord == null) {
                    throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "当前记录不存在");
                }

                // 校验认证记录状态，若记录为审核中，则进行状态更新。否则提示"当前记录状态不是审核中，无法审核"
                if (!ApprovalStatusEnum.PENDING.getCode().equals(ownerVerifyRecord.getReviewStatus())) {
                    throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "当前记录状态不是审核中，无法审核");
                }

                // 更新认证记录状态为审核不通过，并更新审核不通过原因
                OwnerVerifyRecord updateRecord = ownerVerifyRecord.CreateEntity();
                updateRecord.setReviewStatus(ApprovalStatusEnum.REJECT.getCode());
                updateRecord.setReviewDesc(request.getReviewDesc());
                updateRecord.setReviewTime(LocalDateTime.now());
                CMSUserDTO currUser = getCurrUser();
                updateRecord.setReviewerId(currUser.getId());
                updateRecord.setReviewerName(currUser.getName());

                // 保存更新后的记录
                ownerVerifyRecordRepository.saveEntity(updateRecord);

                return true;
            }
        } catch (BizException be) {
            throw be;
        } catch (Exception e) {
            logger.warn("rejectOwnerVerifyRecord error", e);
            throw new BizException(CodeEnum.FAIL);
        } finally {
            if (lock != null && lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
        return false;
    }


    @Transactional(rollbackFor = Exception.class)
    public Boolean delOwnerVerifyRecord(IDRequest request) {
        logger.info("delOwnerVerifyRecord request: {}", JSON.toJSONString(request));
        OwnerVerifyRecord ownerVerifyRecord = ownerVerifyRecordRepository.queryById(request.getId());
        if (ownerVerifyRecord == null) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "当前记录不存在");
        }

        // 将状态置为删除状态，不删除记录
        OwnerVerifyRecord uptEntity = ownerVerifyRecord.CreateEntity(false);
        uptEntity.setReviewStatus(ApprovalStatusEnum.REMOVED.getCode());
        CMSUserDTO currUser = getCurrUser();
        uptEntity.setRemover(currUser.getName());
        uptEntity.setRemoverId(currUser.getId());
        uptEntity.setRemoveTime(LocalDateTime.now());
        Boolean uptRes = ownerVerifyRecordRepository.updateById(uptEntity);
        if (uptRes) {
            if (ownerVerifyRecord.getMedalId() != null && ownerVerifyRecord.getMedalId() > 0) {
                // 移除业主勋章
                DelUserMedalForOpenRequest delUserMedalForOpenRequest = new DelUserMedalForOpenRequest() {{
                    setMallID(ownerVerifyRecord.getMallid());
//                setMobile(ownerVerifyRecord.getOwnerPhone());
                    setMedalID(ownerVerifyRecord.getMedalId());
                    setUserId(Long.valueOf(ownerVerifyRecord.getOwnerUid()));
                }};
                logger.info("delOwnerVerifyRecord req: {}", JSON.toJSONString(delUserMedalForOpenRequest));
                ResultVO<Boolean> delMedalRes = medalClient.delUserMedalForOpen(delUserMedalForOpenRequest);
                logger.info("delOwnerVerifyRecord resp: {}", JSON.toJSONString(delMedalRes));
                if (delMedalRes.code != 1) {
                    if (delMedalRes.code == 1002) {
                        logger.warn("delOwnerVerifyRecord 移除勋章失败，用户不存在");
                    } else {
                        throw new BizException(delMedalRes.code, "移除勋章失败：" + delMedalRes.msg);
                    }
                }
            }
        }
        return uptRes;
    }


    public Void exportOwnerVerifyRecord(OwnerVerifyRecordRequest request) {
        logger.info("exportOwnerVerifyRecord request: {}", JSON.toJSONString(request));

        String affixExportUrl = "";
        try {
            affixExportUrl = getExtConfig(request.getMallID(), EXT_CONFIG_KEY, PARAM_KEY_AFFIX_EXPORT_URL);
        } catch (Exception e) {
            logger.warn("exportOwnerVerifyRecord get affixExportUrl config error", e);
        }
        String affixExportUrlFinal = affixExportUrl;

        int pageIndex = 1;
        long queryCount = 0L;
        long totalCount;
        List<OwnerVerifyExportDTO> exportList = new ArrayList<>();

        request.setPageSize(100);
        do {
            request.setPageIndex(pageIndex++);
            Pager<OwnerVerifyRecord> pageResult = ownerVerifyRecordRepository.pageQueryOwnerVerifyRecord(request);
            pageResult.getData().forEach(record -> exportList.add(convert2ExportDTO(record, affixExportUrlFinal)));
            totalCount = pageResult.getTotalCount();
            queryCount += pageResult.getData().size();
        } while (totalCount > queryCount);

        logger.info("exportOwnerVerifyRecord queryCount: {}, totalCount: {}", queryCount, totalCount);

        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20125);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        commonUploadUtil.exportExcel(exportList, addExportRequest,
                "宝安华强业主认证记录" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                ExcelUtil.XLSX, OwnerVerifyExportDTO.class);
        return null;
    }

    private OwnerVerifyExportDTO convert2ExportDTO(OwnerVerifyRecord record, String affixExportUrl) {
        OwnerVerifyExportDTO exportDTO = new OwnerVerifyExportDTO();
        exportDTO.setMallID(record.getMallid());
        exportDTO.setOwnerName(record.getOwnerName());
        exportDTO.setOwnerIDNumber(record.getOwnerIDNumber());
        exportDTO.setOwnerPhone(record.getOwnerPhone());
        exportDTO.setCommunityName(record.getCommunityName());
        exportDTO.setBuildingName(record.getBuildingName());
        exportDTO.setFloor(record.getFloor());
        exportDTO.setRoomNo(record.getRoomNo());
        exportDTO.setReviewStatusStr(ApprovalStatusEnum.getDescByCode(record.getReviewStatus()));
        exportDTO.setReviewerId(record.getReviewerId());
        exportDTO.setReviewerName(record.getReviewerName());
        exportDTO.setReviewTime(LocalDateTimeUtil.formatNormal(record.getReviewTime()));
        exportDTO.setReviewDesc(record.getReviewDesc());
        exportDTO.setOwnerUid(record.getOwnerUid());
        exportDTO.setOwnerUsername(record.getOwnerUsername());
        exportDTO.setCreateTime(LocalDateTimeUtil.formatNormal(record.getCreateTime()));
        exportDTO.setUpdateTime(LocalDateTimeUtil.formatNormal(record.getUpdateTime()));
        exportDTO.setRemover(record.getRemover());
        exportDTO.setRemoverId(record.getRemoverId() == null ? null : String.valueOf(record.getRemoverId()));
        exportDTO.setRemoveTime(LocalDateTimeUtil.formatNormal(record.getRemoveTime()));
        if (!CollectionUtils.isEmpty(record.getAffixes())) {
            exportDTO.setAffixUrl(String.format(affixExportUrl, record.getId(), record.getMallid()));
        }
        return exportDTO;
    }

    /**
     * 读取配置信息
     * @param mallID
     * @param configKey
     * @param paramKey
     * @return
     */
    private String getExtConfig(Long mallID, String configKey, String paramKey) {
        String extConfig = getExtConfig(mallID, configKey);
        if (StringUtils.isEmpty(extConfig)) {
            throw new BizException(CodeEnum.FAIL.getCode(), "MallExtentionConfig配置错误");
        }
        return JSONObject.parseObject(extConfig).getString(paramKey);
    }

}
