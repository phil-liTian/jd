package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.enums.ApprovalStatusEnum;
import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.bahq.CommunityRequest;
import com.jd.mallcoo.custom.contract.request.bahq.OwnerVerifyRequest;
import com.jd.mallcoo.custom.contract.response.bahq.BuildingResponse;
import com.jd.mallcoo.custom.contract.response.bahq.CommunityResponse;
import com.jd.mallcoo.custom.contract.response.bahq.OwnerVerifyResponse;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.core.client.user.dto.UserCModel;
import com.jd.mallcoo.custom.core.repository.mongo.bahq.BAHQOwnerApiRepository;
import com.jd.mallcoo.custom.core.repository.mongo.bahq.OwnerVerifyRecordRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.CommunityBuilding;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.OwnerVerifyRecord;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.DigestUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

/**
 * @Description 宝安华强业主api service
 * @Author qianbingshun.1
 * @Date 2025/10/17 14:35
 **/
@Service("bahqOwnerApiService")
public class BAHQOwnerApiService extends ServiceBase {

    @Autowired
    private BAHQOwnerApiRepository bahqOwnerApiRepository;
    
    @Autowired
    private OwnerVerifyRecordRepository ownerVerifyRecordRepository;

    @Autowired
    private RedissonClient redissonClient;

    /**
     * 查询商场关联的小区列表，排序后返回
     * @param request 商场id
     * @return 排序后的小区列表
     */
    public List<CommunityResponse> getCommunityList(BaseMallIDRequest request) {
        logger.info("getCommunityList param: {}", JSON.toJSONString(request));
        if (request.getMallID() <= 0) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "商场ID不能为空且大于0");
        }
        List<CommunityBuilding> communityBuildings = bahqOwnerApiRepository.findByMallId(request.getMallID());

        // 根据 communityCode 去重，保留第一个出现的元素
        communityBuildings = new ArrayList<>(communityBuildings.stream()
                .collect(Collectors.toMap(
                        CommunityBuilding::getCommunityCode,
                        building -> building,
                        (existing, replacement) -> existing))
                .values());

        // 排序
        communityBuildings.sort(Comparator.comparing(CommunityBuilding::getCommunitySort));
        return communityBuildings.stream().map(x -> {
            CommunityResponse communityResponse = new CommunityResponse();
            communityResponse.setCommunityCode(x.getCommunityCode());
            communityResponse.setCommunityName(x.getCommunityName());
            communityResponse.setCommunitySort(x.getCommunitySort());
            return communityResponse;
        }).collect(Collectors.toList());
    }


    /**
     * 查询小区关联的楼栋列表，排序后返回
     * @param request 商场id、小区编码
     * @return 排序后的楼栋列表及楼层、室号后缀
     */
    public List<BuildingResponse> getCommunityBuildings(CommunityRequest request) {
        logger.info("getCommunityBuildings param: {}", JSON.toJSONString(request));
        if (request.getMallID() <= 0) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "商场ID不能为空且大于0");
        }
        if (!StringUtils.hasLength(request.getCommunityCode())) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "商场编码不能为空");
        }
        List<CommunityBuilding> communityBuildings = bahqOwnerApiRepository.findByMallId(request.getMallID());
        return communityBuildings.stream().filter(x -> x.getCommunityCode().equals(request.getCommunityCode()))
                .sorted(Comparator.comparing(CommunityBuilding::getBuildingSort))
                .map(x -> {
                    BuildingResponse buildingResponse = new BuildingResponse();
                    buildingResponse.setBuildingCode(x.getBuildingCode());
                    buildingResponse.setBuildingName(x.getBuildingName());
                    buildingResponse.setBuildingSort(x.getBuildingSort());
                    buildingResponse.setRoomSuffixes(x.getAvailableSuffixes());
                    for (int i = x.getMinFloor(); i <= x.getMaxFloor(); i++) {
                        List<Integer> floorList = Optional.ofNullable(buildingResponse.getFloorList()).orElse(new ArrayList<>());
                        floorList.add(i);
                        buildingResponse.setFloorList(floorList);
                    }
                    return buildingResponse;
                }).collect(Collectors.toList());
    }

    /**
     * 提交业主认证信息
     * @param request 业主认证请求参数
     * @return 认证记录ID
     */
    public Long submitOwnerVerifyInfo(OwnerVerifyRequest request) {
        logger.info("submitOwnerVerifyInfo param: {}", JSON.toJSONString(request));
        
        // 获取当前用户信息
        UserCModel curUser = getCurrUser(request);
//        logger.info("submitOwnerVerifyInfo curUser: {}", JSON.toJSONString(curUser));
        if (curUser == null || curUser.getID() <= 0) {
            throw new BizException("用户不存在");
        }
        String userId = String.valueOf(curUser.getID());
        String username = curUser.getUserName();
        long mallID = request.getMallID();

        GetMallCardResponse mallCard = getMallcard(request);
        logger.info("submitOwnerVerifyInfo mallCard: {}", JSON.toJSONString(mallCard));

        // 锁同个地址
        String lockKey = mallID + request.getAddress();
        logger.info("submitOwnerVerifyInfo lockKey: {}", lockKey);
        lockKey = DigestUtils.md5DigestAsHex(lockKey.getBytes());
        logger.info("submitOwnerVerifyInfo lockKey md5: {}", lockKey);

        Long resultVerifyId = null;

        RLock lock = null;
        try {
            lock = redissonClient.getLock("submitOwnerVerifyInfo-" + lockKey);
            boolean b = lock.tryLock(30, TimeUnit.SECONDS);
            if (b) {
                List<OwnerVerifyRecord> ownerVerifyRecords = ownerVerifyRecordRepository.findByOwnerUid(mallID, userId);

                // 1. 校验提交人是否存在已认证成功的记录，若存在，即使是不同的房子也不允许提交认证
                List<OwnerVerifyRecord> approvedRecords = ownerVerifyRecords.stream()
                        .filter(x -> x.getReviewStatus() == 2 && BizStatusEnum.NORMAL.getCode() == x.getBizStatus())
                        .collect(Collectors.toList());
                if (!approvedRecords.isEmpty()) {
                    throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "您已认证过业主身份");
                }

                List<OwnerVerifyRecord> addressVerifyRecords = ownerVerifyRecordRepository.findByAddress(mallID,
                        request.getCommunityCode(), request.getBuildingCode(), request.getFloor(), request.getRoomNo());

                // 2. 校验提交的小区+楼栋+楼层+房号的唯一性，即同个房子只允许一条审核通过的认证记录
                List<OwnerVerifyRecord> approvedAddressRecords = addressVerifyRecords.stream()
                        .filter(x -> x.getReviewStatus() == 2 && BizStatusEnum.NORMAL.getCode() == x.getBizStatus())
                        .collect(Collectors.toList());
                if (!approvedAddressRecords.isEmpty()) {
                    throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "该地址已存在认证记录");
                }

                // 3. 如果认证的地址存在审核中的认证记录，则看提交人是否相同
                List<OwnerVerifyRecord> pendingAddressRecords = addressVerifyRecords.stream()
                        .filter(x -> x.getReviewStatus() == 0).collect(Collectors.toList());
                if (!pendingAddressRecords.isEmpty()) {
                    // 如果提交人不同，则不允许提交认证
                    boolean isSameUser = pendingAddressRecords.stream()
                            .anyMatch(record -> record.getOwnerUid().equals(userId));
                    if (!isSameUser) {
                        throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "该地址已存在认证记录");
                    }

                    // 如果是同一个人，则执行修改逻辑
                    OwnerVerifyRecord existingRecord = pendingAddressRecords.get(0);
                    updateExistingRecord(existingRecord, request, userId, username, mallCard.getMobile(), mallCard.getCardNo());
                    return existingRecord.getId();
                }

                // 4. 校验提交人是否存在审核中的认证记录，存在则看地址是否相同
                List<OwnerVerifyRecord> pendingUserRecords = ownerVerifyRecords.stream()
                        .filter(x -> x.getReviewStatus() == 0).collect(Collectors.toList());
                if (!pendingUserRecords.isEmpty()) {
                    // 检查是否是同一个地址
                    boolean isSameAddress = pendingUserRecords.stream()
                            .anyMatch(record -> record.getCommunityCode().equals(request.getCommunityCode())
                                    && record.getBuildingCode().equals(request.getBuildingCode())
                                    && record.getFloor().equals(request.getFloor())
                                    && record.getRoomNo().equals(request.getRoomNo()));

                    // 如果不是同一个地址，则不允许提交认证
                    if (!isSameAddress) {
                        throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "您已提交过其他地址认证，请等待审核");
                    }

                    // 如果是同一个地址，则执行修改逻辑
                    OwnerVerifyRecord existingRecord = pendingUserRecords.get(0);
                    updateExistingRecord(existingRecord, request, userId, username, mallCard.getMobile(), mallCard.getCardNo());
                    return existingRecord.getId();
                }

                // 5. 校验通过后，保存认证记录，审核状态默认为审批中
                OwnerVerifyRecord newRecord = createNewRecord(request, userId, username, mallCard.getMobile(), mallCard.getCardNo());
                OwnerVerifyRecord savedRecord = ownerVerifyRecordRepository.saveEntity(newRecord);
                resultVerifyId = savedRecord.getId();
            }
        } catch (BizException be) {
            throw be;
        } catch (Exception e) {
            logger.warn(e.getMessage(), e);
            throw new BizException(CodeEnum.FAIL.getCode(), e.getMessage());
        } finally {
            if (lock != null && lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }

        return resultVerifyId;
    }
    
    /**
     * 更新已存在的认证记录
     * @param existingRecord 已存在的认证记录
     * @param request 请求参数
     * @param userId 用户ID
     * @param username 用户名
     */
    private void updateExistingRecord(OwnerVerifyRecord existingRecord, OwnerVerifyRequest request, String userId, String username,
                                      String phone, String mallCardNo) {
        existingRecord.setOwnerName(request.getOwnerName());
        existingRecord.setOwnerIDNumber(request.getOwnerIDNumber());
        existingRecord.setCommunityName(request.getCommunityName());
        existingRecord.setCommunityCode(request.getCommunityCode());
        existingRecord.setBuildingName(request.getBuildingName());
        existingRecord.setBuildingCode(request.getBuildingCode());
        existingRecord.setFloor(request.getFloor());
        existingRecord.setRoomNo(request.getRoomNo());
        existingRecord.setAffixes(request.getAffixes());
        existingRecord.setOwnerUid(userId);
        existingRecord.setOwnerUsername(username);
        existingRecord.setOwnerPhone(phone);
        existingRecord.setOwnerMallCardNo(mallCardNo);
        existingRecord.setReviewStatus(0); // 审核中
        
        ownerVerifyRecordRepository.saveEntity(existingRecord);
    }
    
    /**
     * 创建新的认证记录
     *
     * @param request  请求参数
     * @param userId   用户ID
     * @param username 用户名
     * @param phone 业主系统手机号
     * @param cardNo 业主系统会员卡号
     * @return 新的认证记录
     */
    private OwnerVerifyRecord createNewRecord(OwnerVerifyRequest request, String userId, String username, String phone, String cardNo) {
        OwnerVerifyRecord record = OwnerVerifyRecord.CreateEntity(OwnerVerifyRecord.class);
        record.setMallid(request.getMallID());
        record.setOwnerName(request.getOwnerName());
        record.setOwnerIDNumber(request.getOwnerIDNumber());
        record.setCommunityName(request.getCommunityName());
        record.setCommunityCode(request.getCommunityCode());
        record.setBuildingName(request.getBuildingName());
        record.setBuildingCode(request.getBuildingCode());
        record.setFloor(request.getFloor());
        record.setRoomNo(request.getRoomNo());
        record.setAffixes(request.getAffixes());
        record.setOwnerUid(userId);
        record.setOwnerUsername(username);
        record.setOwnerPhone(phone);
        record.setOwnerMallCardNo(cardNo);
        record.setReviewStatus(0); // 审核中

        if (record.getId() == 0) {
            record.setCreateTime(LocalDateTime.now());
            record.setIsDel(false);
        }
        record.setUpdateTime(LocalDateTime.now());
        record.setBizStatus(BizStatusEnum.NORMAL.getCode());
        
        return record;
    }

    /**
     * 获取业主认证信息
     * @param request 用户ID请求参数
     * @return 业主认证信息
     */
    public OwnerVerifyResponse getOwnerVerifyInfo(BaseUserIdRequest request) {
        logger.info("getOwnerVerifyInfo param: {}", JSON.toJSONString(request));
        
        // 获取当前用户信息
        UserCModel curUser = getCurrUser(request);
        if (curUser == null || curUser.getID() <= 0) {
            throw new BizException("用户不存在");
        }
        String userId = String.valueOf(curUser.getID());
        long mallID = request.getMallID();

        // 查询用户的认证记录，优先查询审核通过的记录
        List<OwnerVerifyRecord> ownerVerifyRecords = ownerVerifyRecordRepository.findByOwnerUid(mallID, userId);
        if (!ownerVerifyRecords.isEmpty()) {
            ownerVerifyRecords.sort(Comparator.comparing(OwnerVerifyRecord::getCreateTime).reversed());
            OwnerVerifyRecord ownerVerifyRecord = ownerVerifyRecords.get(0);
            // 如果最近一条认证记录是业务删除态，表示该记录认证通过，但被业务删除，则认为没有有效记录，需要返回null
            if (BizStatusEnum.NORMAL.getCode() == ownerVerifyRecord.getBizStatus()
                    && !Objects.equals(ApprovalStatusEnum.REMOVED.getCode(), ownerVerifyRecord.getReviewStatus())) {
                return convertToResponse(ownerVerifyRecord);
            }
        }
        
        // 如果没有任何认证记录，返回null
        return null;
    }
    
    /**
     * 将认证记录转换为响应对象
     * @param record 认证记录
     * @return 响应对象
     */
    private OwnerVerifyResponse convertToResponse(OwnerVerifyRecord record) {
        OwnerVerifyResponse response = new OwnerVerifyResponse();
        response.setId(record.getId());
        response.setMallID(record.getMallid());
        response.setOwnerName(record.getOwnerName());
        response.setOwnerIDNumber(record.getOwnerIDNumber());
        response.setCommunityName(record.getCommunityName());
        response.setCommunityCode(record.getCommunityCode());
        response.setBuildingName(record.getBuildingName());
        response.setBuildingCode(record.getBuildingCode());
        response.setFloor(record.getFloor());
        response.setRoomNo(record.getRoomNo());
        response.setAffixes(record.getAffixes());
        
        // 将Integer类型的reviewStatus转换为String类型
        if (record.getReviewStatus() != null) {
            response.setReviewStatus(record.getReviewStatus());
            response.setReviewStatusStr(ApprovalStatusEnum.getDescByCode(record.getReviewStatus()));
        }
        
        response.setReviewerName(record.getReviewerName());
        response.setReviewTime(record.getReviewTime());
        response.setReviewDesc(record.getReviewDesc());
        
        return response;
    }

}
