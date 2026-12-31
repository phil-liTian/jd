package com.jd.mallcoo.custom.core.service.custom;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Arrays;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import com.jd.mallcoo.custom.common.enums.hangtiankej.HangtiankejCertStatusEnum;
import com.jd.mallcoo.custom.common.enums.hangtiankej.HangtiankejCertTypeEnum;
import com.jd.mallcoo.custom.common.enums.hangtiankej.HangtiankejTagSourceEnum;
import com.jd.mallcoo.custom.common.enums.hangtiankej.HangtiankejTagTypeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.dto.hangtiankej.HangtiankejCertStatusResponse;
import com.jd.mallcoo.custom.contract.dto.hangtiankej.HangtiankejHotelCertApplyResponse;
import com.jd.mallcoo.custom.contract.dto.hangtiankej.HangtiankejOfficeCertResponse;
import com.jd.mallcoo.custom.contract.request.hangtiankej.HangtiankejCertStatusRequest;
import com.jd.mallcoo.custom.contract.request.hangtiankej.HangtiankejHotelCertApplyRequest;
import com.jd.mallcoo.custom.contract.request.hangtiankej.HangtiankejOfficeCertRequest;
import com.jd.mallcoo.custom.core.client.bi.BIClient;
import com.jd.mallcoo.custom.core.client.bi.dto.ChangetagModel;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UserCModel;
import com.jd.mallcoo.custom.core.repository.mongo.hangtiankej.HangtiankejHotelCertificationRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hangtiankej.HangtiankejOfficeCertificationRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.hangtiankej.HangtiankejHotelCertification;
import com.jd.mallcoo.custom.pojo.mongo.custom.hangtiankej.HangtiankejOfficeCertification;

/**
 * 航天科技认证服务（API端-小程序）
 * @author JoyCode
 * @date 2025-03-06
 */
@Service
public class HangtiankejCertificationService extends ServiceBase {

    @Autowired
    private HangtiankejHotelCertificationRepository hotelCertificationRepository;
    
    @Autowired
    private HangtiankejOfficeCertificationRepository officeCertificationRepository;
    
    @Autowired
    private BIClient biClient;
    
    @Autowired
    private HangTianKeJiService hangTianKeJiService;
    
    @Autowired
    private ClientUser clientUser;

  
    public HangtiankejOfficeCertResponse officeCert(HangtiankejOfficeCertRequest request) {
        // 1. 验证参数
        if (request.getUserId() == null) {
            throw new BizException(0, "用户ID不能为空");
        }
        if (request.getMallID() == 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        
        Long mallId = request.getMallID();
        
        // 2. 检查是否已有认证成功记录，不允许重复认证，不增加认证记录
        HangtiankejOfficeCertification existingCert = officeCertificationRepository.findLatestOfficeRecord(request.getUserId(), mallId);
        if (existingCert != null && HangtiankejCertStatusEnum.APPROVED.getCode().equals(existingCert.getStatus())) {
            // 有认证成功记录，不允许重复认证，不增加认证记录
            HangtiankejOfficeCertResponse response = new HangtiankejOfficeCertResponse();
            response.setSuccess(false);
            response.setMessage("已完成写字楼认证，无需重复认证");
            return response;
        }
        
        // 2.1 验证手机号
        hangTianKeJiService.checkPhone(request);
        
        // 3. 获取用户信息
        String userName = null;
        String mobile = null;
        try {
            GetUserRequest userRequest = new GetUserRequest(mallId, null, request.getUserId());
            UserBaseResponse<UserCModel> userResponse = clientUser.getUser(userRequest);
            if (userResponse != null && userResponse.getCode() == 1 && userResponse.getData() != null) {
                UserCModel userInfo = userResponse.getData();
                if (userInfo != null) {
                    userName = userInfo.getUserName();
                    mobile = userInfo.getMobile();
                }
            }
        } catch (Exception e) {
            // 获取用户信息失败不影响主流程，只记录日志
            logger.warn("获取用户信息失败: userId={}, mallId={}", request.getUserId(), mallId, e);
        }
        
        // 4. 写字楼认证成功，创建认证记录（认证成功才有记录）
        try {
            HangtiankejOfficeCertification officeCert = new HangtiankejOfficeCertification();
            officeCert.setMallid(mallId);
            officeCert.setUserId(request.getUserId());
            officeCert.setUserName(userName);
            officeCert.setMobile(mobile);
            officeCert.setStatus(HangtiankejCertStatusEnum.APPROVED.getCode());
            officeCert.setApplyTime(LocalDateTime.now());
            officeCert.setAuditTime(LocalDateTime.now());
            officeCert.setAuditResult(0); // 通过
            officeCert.setAuditRemark("写字楼认证成功");
            
            officeCertificationRepository.saveEntity(officeCert);
            logger.info("写字楼认证记录创建成功: userId={}, mallId={}", request.getUserId(), mallId);
        } catch (Exception e) {
            logger.error("写字楼认证记录创建失败: userId={}, mallId={}", request.getUserId(), mallId, e);
            throw new BizException(0, "认证记录创建失败，请稍后重试");
        }
        
        // 4. 调用标签服务打标签
        addTagToMember(request.getUserId(), mallId, HangtiankejTagTypeEnum.OFFICE,
                HangtiankejTagSourceEnum.OFFICE_CERT);
        
        HangtiankejOfficeCertResponse response = new HangtiankejOfficeCertResponse();
        response.setSuccess(true);
        response.setMessage("写字楼认证成功");
        return response;
    }

    /**
     * 酒店认证申请
     * @param request 认证申请请求
     * @return 申请结果
     */
    public HangtiankejHotelCertApplyResponse hotelCertApply(HangtiankejHotelCertApplyRequest request) {
        // 1. 验证参数
        if (request.getUserId() == null) {
            throw new BizException(0, "用户ID不能为空");
        }
        if (request.getMallID() == 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        
        Long mallId = request.getMallID();
        
        // 2. 检查是否已有认证记录，状态为0（待审核）或2（已通过）的不允许重复提交
        HangtiankejHotelCertification existing = hotelCertificationRepository.findLatestHotelRecord(request.getUserId(), mallId);
        if (existing != null) {
            if (HangtiankejCertStatusEnum.PENDING.getCode().equals(existing.getStatus())) {
                // 有认证记录且状态为0（待审核），不允许重复提交，不增加认证记录
                HangtiankejHotelCertApplyResponse response = new HangtiankejHotelCertApplyResponse();
                response.setSuccess(false);
                response.setMessage("已有待审核的申请，请勿重复提交");
                return response;
            }
            if (HangtiankejCertStatusEnum.APPROVED.getCode().equals(existing.getStatus())) {
                // 有认证记录且状态为2（已通过），不允许重复提交，不增加认证记录
                HangtiankejHotelCertApplyResponse response = new HangtiankejHotelCertApplyResponse();
                response.setSuccess(false);
                response.setMessage("已通过酒店认证，请勿重复申请");
                return response;
            }
        }
        
        // 3. 获取用户信息
        String userName = null;
        String mobile = null;
        try {
            GetUserRequest userRequest = new GetUserRequest(mallId, null, request.getUserId());
            UserBaseResponse<UserCModel> userResponse = clientUser.getUser(userRequest);
            if (userResponse != null && userResponse.getCode() == 1 && userResponse.getData() != null) {
                UserCModel userInfo = userResponse.getData();
                if (userInfo != null) {
                    userName = userInfo.getUserName();
                    mobile = userInfo.getMobile();
                }
            }
        } catch (Exception e) {
            // 获取用户信息失败不影响主流程，只记录日志
            logger.warn("获取用户信息失败: userId={}, mallId={}", request.getUserId(), mallId, e);
        }
        
        // 4. 创建认证申请
        HangtiankejHotelCertification certification;
        try {
            certification = new HangtiankejHotelCertification();
            certification.setMallid(mallId);
            certification.setUserId(request.getUserId());
            certification.setUserName(userName);
            certification.setMobile(mobile);
            certification.setStatus(HangtiankejCertStatusEnum.PENDING.getCode());
            certification.setApplyTime(LocalDateTime.now());
            
            certification = hotelCertificationRepository.saveEntity(certification);
            logger.info("酒店认证申请创建成功: userId={}, mallId={}", request.getUserId(), mallId);
        } catch (Exception e) {
            logger.error("酒店认证申请创建失败: userId={}, mallId={}", request.getUserId(), mallId, e);
            throw new BizException(0, "认证申请创建失败，请稍后重试");
        }
        
        // 4. 返回申请结果
        HangtiankejHotelCertApplyResponse response = new HangtiankejHotelCertApplyResponse();
        response.setSuccess(true);
        response.setMessage("酒店认证申请已提交，等待审核");
        response.setCertId(String.valueOf(certification.getId()));
        return response;
    }

    /**
     * 查询认证状态（通用）
     * @param request 状态查询请求
     * @return 认证状态
     */
    public HangtiankejCertStatusResponse certStatus(HangtiankejCertStatusRequest request) {
        // 1. 验证参数
        if (request.getUserId() == null) {
            throw new BizException(0, "用户ID不能为空");
        }
        if (request.getMallID() == 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (request.getType() == null) {
            throw new BizException(0, "认证类型不能为空");
        }
        
        Long mallId = request.getMallID();
        Integer type = request.getType();
        
        // 2. 根据类型查询认证记录
        HangtiankejCertStatusResponse response = new HangtiankejCertStatusResponse();
        
        if (HangtiankejCertTypeEnum.OFFICE.getCode().equals(type)) {
            // 写字楼认证：查询写字楼认证记录
            logger.info("查询写字楼认证状态，userId: {}, mallId: {}", request.getUserId(), mallId);
            HangtiankejOfficeCertification officeCert = officeCertificationRepository.findLatestOfficeRecord(request.getUserId(), mallId);
            
            if (officeCert != null) {
                response.setCertId(String.valueOf(officeCert.getId()));
                response.setCertStatus(officeCert.getStatus());
                if (officeCert.getStatus() != null) {
                    HangtiankejCertStatusEnum statusEnum = HangtiankejCertStatusEnum.getByCode(officeCert.getStatus());
                    response.setCertStatusDesc(statusEnum != null ? statusEnum.getDesc() : null);
                }
                if (officeCert.getApplyTime() != null) {
                    response.setApplyTime(officeCert.getApplyTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                }
                response.setAuditTime(officeCert.getAuditTime() != null
                    ? officeCert.getAuditTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))
                    : null);
                response.setAuditRemark(officeCert.getAuditRemark());
            } else {
                response.setCertId(null);
                response.setCertStatus(null);
                response.setCertStatusDesc(null);
                response.setApplyTime(null);
                response.setAuditTime(null);
                response.setAuditRemark("未认证");
            }
        } else if (HangtiankejCertTypeEnum.HOTEL.getCode().equals(type)) {
            // 酒店认证：查询最新的一条酒店认证记录
            logger.info("查询酒店认证状态，userId: {}, mallId: {}", request.getUserId(), mallId);
            HangtiankejHotelCertification certification = hotelCertificationRepository.findLatestHotelRecord(request.getUserId(), mallId);
            
            if (certification != null) {
                response.setCertId(String.valueOf(certification.getId()));
                response.setCertStatus(certification.getStatus());
                if (certification.getStatus() != null) {
                    HangtiankejCertStatusEnum statusEnum = HangtiankejCertStatusEnum.getByCode(certification.getStatus());
                    response.setCertStatusDesc(statusEnum != null ? statusEnum.getDesc() : null);
                }
                if (certification.getApplyTime() != null) {
                    response.setApplyTime(certification.getApplyTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                }
                response.setAuditTime(certification.getAuditTime() != null
                    ? certification.getAuditTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))
                    : null);
                
                // 使用数据库中的审核备注，如果没有则根据状态设置默认值
                if (certification.getAuditRemark() != null && !certification.getAuditRemark().trim().isEmpty()) {
                    response.setAuditRemark(certification.getAuditRemark());
                } else {
                    // 根据状态设置默认审核备注
                    if (certification.getStatus() != null) {
                        switch (certification.getStatus()) {
                            case 0:
                                response.setAuditRemark("待审核");
                                break;
                            case 1:
                                response.setAuditRemark("认证中");
                                break;
                            case 2:
                                response.setAuditRemark("已认证");
                                break;
                            case 3:
                                response.setAuditRemark("认证失败");
                                break;
                            default:
                                response.setAuditRemark("未知状态");
                                break;
                        }
                    } else {
                        response.setAuditRemark("状态未知");
                    }
                }
            } else {
                response.setCertId(null);
                response.setCertStatus(null);
                response.setCertStatusDesc(null);
                response.setApplyTime(null);
                response.setAuditTime(null);
                response.setAuditRemark("未认证");
            }
        } else {
            throw new BizException(0, "认证类型参数错误");
        }
        
        return response;
    }

    /**
     * 调用标签服务给用户打标签
     * @param userId 用户ID
     * @param mallId 商场ID
     * @param tagType 标签类型
     * @param tagSource 标签来源
     */
    private void addTagToMember(Long userId, Long mallId, HangtiankejTagTypeEnum tagType,
            HangtiankejTagSourceEnum tagSource) {
        if (tagType == null || tagSource == null) {
            logger.warn("打标签参数为空: userId={}, mallId={}, tagType={}, tagSource={}", userId, mallId, tagType, tagSource);
            return;
        }
        
        try {
            ChangetagModel model = new ChangetagModel();
            model.setMallId(mallId);
            model.setUserId(userId);
            model.setTagGroup("聚梦天地");
            model.setTagName(tagType.getValue());
          
            
            biClient.UserTag_Import(Arrays.asList(model));
        } catch (Exception e) {
            logger.warn("打标签失败: userId={}, mallId={}, tagType={}", userId, mallId, tagType, e);
            // 打标签失败不影响主流程，只记录日志
        }
    }
}