package com.jd.paas.custom.mp.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.mp.contract.annotation.Desensitized;
import com.jd.paas.custom.common.enums.ExperienceActivityStatusEnum;
import com.jd.paas.custom.common.enums.ExperiencePasswordStatusEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.request.experience.*;
import com.jd.paas.custom.mp.contract.request.xadyc.BaseMallIDRequest;
import com.jd.paas.custom.mp.contract.request.xadyc.IdRequest;
import com.jd.paas.custom.mp.contract.response.dto.experience.ExperienceActivityDto;
import com.jd.paas.custom.mp.contract.response.dto.experience.ExperiencePasswordDto;
import com.jd.paas.custom.mp.contract.response.dto.experience.ExperienceRedemptionDto;
import com.jd.paas.custom.mp.core.client.mall2.MallApi;
import com.jd.paas.custom.mp.core.client.mall2.dto.GetMallListRequest;
import com.jd.paas.custom.mp.core.client.mall2.dto.MallDTO;
import com.jd.paas.custom.mp.core.client.user.ClientUser;
import com.jd.paas.custom.mp.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.paas.custom.mp.core.client.user.dto.MemberCardConfigModel;
import com.jd.paas.custom.mp.core.dto.ExperienceCardExchangeListDto;
import com.jd.paas.custom.mp.core.export.ExperienceCardExchangeDto;
import com.jd.paas.custom.mp.core.repository.mongo.experience.*;
import com.jd.paas.custom.pojo.mongo.experience.*;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.security.SecureRandom;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class ExperienceService {

    @Autowired
    private ExperienceActivityRepository experienceActivityRepository;

    @Autowired
    private ExperienceCardExchangeRepository experienceCardExchangeRepository;

    @Autowired
    private ExperiencePasswordRepository experiencePasswordRepository;

    @Autowired
    private ExperienceActivityRedemptionRepository experienceActivityRedemptionRepository;

    @Autowired
    private ExperienceRedemptionRepository experienceRedemptionRepository;

    @Autowired
    private MallApi mallApi;

    @Autowired
    private ClientUser clientUser;

    /**
     * 公共方法：保存体验口令实体
     */
    private void saveExperiencePasswordEntity(ExperiencePassword entity, String operation) {
        ServiceUtil.defaultVal(entity);
        ExperiencePassword savedEntity = experiencePasswordRepository.saveEntity(entity);
        if (savedEntity == null) {
            throw new BizException(0, operation + "失败，请稍后重试！");
        }
    }

    /**
     * 公共方法：保存体验活动实体
     */
    private ExperienceActivity saveExperienceActivityEntity(ExperienceActivity entity, String operation) {
        ServiceUtil.defaultVal(entity);
        ExperienceActivity savedEntity = experienceActivityRepository.saveEntity(entity);
        if (savedEntity == null) {
            throw new BizException(0, operation + "失败，请稍后重试！");
        }
        return savedEntity;
    }

    /**
     * 获取体验口令列表
     */
    public BizResult<Pager<ExperiencePasswordDto>> getExperiencePasswordList(ExperiencePasswordListRequest request) {
        try {
            // 参数校验
            if (request == null) {
                return BizResultUtil.fail("请求参数不能为空");
            }
            
            // 查询实体分页数据
            Pager<ExperiencePassword> entityPager = experiencePasswordRepository.findEntityByCondition(request);
            
            // 空结果快速返回
            if (entityPager == null || entityPager.getTotalCount() == 0) {
                return BizResultUtil.success(createEmptyPager(request));
            }
            
            // 转换为DTO并计算状态
            List<ExperiencePasswordDto> dtoList = convertToDto(entityPager.getData());
            
            // 构建结果
            Pager<ExperiencePasswordDto> result = new Pager<>(
                request.getPageIndex(),
                request.getPageSize(),
                entityPager.getTotalCount(),
                dtoList
            );
            
            return BizResultUtil.success(result);
            
        } catch (BizException e) {
            return BizResultUtil.fail(e.getMessage());
        } catch (Exception e) {
            // 记录详细错误信息用于排查
            String errorMsg = String.format("获取体验口令列表失败 - 页码:%d, 页大小:%d, 错误:%s",
                request != null ? request.getPageIndex() : -1,
                request != null ? request.getPageSize() : -1,
                e.getMessage());
            return BizResultUtil.fail(errorMsg);
        }
    }
    
    /**
     * 创建空的分页结果
     */
    private Pager<ExperiencePasswordDto> createEmptyPager(ExperiencePasswordListRequest request) {
        return new Pager<>(
            request.getPageIndex(),
            request.getPageSize(),
            0,
            Collections.emptyList()
        );
    }
    
    /**
     * 将实体列表转换为DTO列表并计算状态
     */
    private List<ExperiencePasswordDto> convertToDto(List<ExperiencePassword> entities) {
        if (entities == null || entities.isEmpty()) {
            return Collections.emptyList();
        }
        
        LocalDateTime now = LocalDateTime.now();
        
        return entities.stream()
                .map(entity -> convertSingleEntityToDto(entity, now))
                .collect(Collectors.toList());
    }
    
    /**
     * 转换单个实体为DTO并计算状态
     */
    private ExperiencePasswordDto convertSingleEntityToDto(ExperiencePassword entity, LocalDateTime currentTime) {
        if (entity == null) {
            return null;
        }
        
        ExperiencePasswordDto dto = new ExperiencePasswordDto();
        
        // 复制基础属性
        dto.setId(entity.getId());
        dto.setCreateTime(entity.getCreateTime());
        dto.setUpdateTime(entity.getUpdateTime());
        dto.setBizStatus(entity.getBizStatus());
        
        // 复制业务属性
        dto.setActivityId(entity.getActivityId());
        dto.setActivityName(entity.getActivityName());
        dto.setPasswordContent(entity.getPasswordContent());
        dto.setPublishStatus(entity.getPublishStatus());
        dto.setEverEnabled(entity.getEverEnabled());
        
        // 设置时间字段，让DTO自己处理时间格式化
        dto.setEffectiveStartTime(entity.getEffectiveStartTime());
        dto.setEffectiveEndTime(entity.getEffectiveEndTime());
        
        // 计算并设置口令状态
        calculatePasswordStatus(dto, currentTime);
        
        return dto;
    }
    
    /**
     * 计算单个口令的状态
     */
    private void calculatePasswordStatus(ExperiencePasswordDto password, LocalDateTime currentTime) {
        if (password == null || password.getEffectiveStartTime() == null || password.getEffectiveEndTime() == null) {
            return;
        }
        
        if (currentTime.isBefore(password.getEffectiveStartTime())) {
            password.setPasswordStatus(1); // 待生效
        } else if (currentTime.isAfter(password.getEffectiveEndTime())) {
            password.setPasswordStatus(3); // 已过期
        } else {
            password.setPasswordStatus(2); // 生效中
        }
    }

    /**
     * 保存体验口令（新增或编辑）
     */
    public BizResult<Boolean> saveExperiencePassword(SaveExperiencePasswordRequest request) {
        try {
            ExperiencePassword existingEntity = null;
            
            // 编辑模式：检查是否处于启用状态
            if (request.getId() > 0) {
                existingEntity = experiencePasswordRepository.findByStringId(request.getId());
                if (existingEntity == null) {
                    throw new BizException(0, "体验口令不存在");
                }
                if (existingEntity.getPublishStatus().equals(ExperiencePasswordStatusEnum.ENABLED.getCode())) {
                    throw new BizException(0, "启用状态下无法编辑，请先禁用后再编辑");
                }
            }
            
            // 校验口令有效期时间
            if (request.getEffectiveStartTime() != null && request.getEffectiveEndTime() != null) {
                if (request.getEffectiveStartTime().isAfter(request.getEffectiveEndTime())) {
                    throw new BizException(0, "口令有效开始时间不能晚于结束时间");
                }
            }
            
            // 校验口令有效期结束时间不得晚于活动结束时间
            if (request.getActivityId() != null && request.getEffectiveEndTime() != null) {
                ExperienceActivity activity = experienceActivityRepository.findByStringId(request.getActivityId());
                if (activity != null && activity.getActivityEndTime() != null) {
                    if (request.getEffectiveEndTime().isAfter(activity.getActivityEndTime())) {
                        throw new BizException(0, "口令有效期结束时间不得晚于活动结束时间");
                    }
                }
            }
            
            // 检查口令内容是否重复（排除自身）
            ExperiencePassword existingPassword = experiencePasswordRepository.findByContentExcludeId(request.getPasswordContent(), request.getId());
            if (existingPassword != null) {
                throw new BizException(0, "口令内容已存在，请使用其他内容");
            }
            
            ExperiencePassword entity;
            
            if (request.getId() > 0 && existingEntity != null) {
                // 编辑模式：创建代理对象用于变更跟踪
                entity = existingEntity.ProxyClass();
                entity.setId(existingEntity.getId());
                
                // 复制属性到代理对象
                BeanUtils.copyProperties(request, entity);
            } else {
                // 新增模式：创建新实体
                entity = ExperiencePassword.CreateEntity(ExperiencePassword.class);
                BeanUtils.copyProperties(request, entity);

                // 新增口令默认禁用
                entity.setPublishStatus(ExperiencePasswordStatusEnum.DISABLED.getCode()); // 禁用
                entity.setEverEnabled(false); // 新增口令默认未启用过
            }
            
            // 保存实体并验证结果
            saveExperiencePasswordEntity(entity, "保存体验口令");
            
            return BizResultUtil.success(true);
            
        } catch (BizException e) {
            return BizResultUtil.fail(e.getMessage());
        } catch (Exception e) {
            return BizResultUtil.fail("保存体验口令失败：" + e.getMessage());
        }
    }


    /**
     * 统一操作体验口令（删除和更新状态）
     */
    public BizResult<String> operateExperiencePassword(Long id, Integer publishStatus) {
        try {
            ExperiencePassword password = experiencePasswordRepository.findByStringId(id);
            if (password == null) {
                throw new BizException(0, "口令不存在");
            }
            ExperiencePassword experiencePassword = password.ProxyClass();
            experiencePassword.setId(password.getId());
            
            // publishStatus = -1：删除操作
            if (publishStatus == ExperiencePasswordStatusEnum.DELETED.getCode()) {
                // 检查口令是否曾经启用过，如果启用过则无法删除
                if (Boolean.TRUE.equals(password.getEverEnabled())) {
                    throw new BizException(0, "口令曾经启用过，无法删除");
                }
                experiencePassword.setBizStatus(-1);
                experiencePassword.setDel(true);
            } else {
                // publishStatus = 1或2：更新发布状态
                experiencePassword.setPublishStatus(publishStatus);
                
                // 如果是启用操作，标记为曾经启用过
                if (publishStatus == ExperiencePasswordStatusEnum.ENABLED.getCode()) {
                    experiencePassword.setEverEnabled(true);
                }
            }
            // 保存实体并验证结果
           saveExperiencePasswordEntity(experiencePassword, "操作体验口令");
            
            if (publishStatus == ExperiencePasswordStatusEnum.DELETED.getCode()) {
                return BizResultUtil.success("删除成功");
            } else {
                String statusDesc = publishStatus == ExperiencePasswordStatusEnum.DISABLED.getCode() ? "禁用" : "启用";
                return BizResultUtil.success("更新发布状态为" + statusDesc + "成功");
            }
            
        } catch (BizException e) {
            return BizResultUtil.fail(e.getMessage());
        } catch (Exception e) {
            return BizResultUtil.fail("操作体验口令失败：" + e.getMessage());
        }
    }

    /**
     * 获取体验活动列表
     */
    public Pager<ExperienceActivityDto> getExperienceActivityList(ExperienceActivityListRequest request) {
        try {
            return experienceActivityRepository.findByCondition(request);
        } catch (Exception e) {
            throw new BizException(0, "获取体验活动列表失败：" + e.getMessage());
        }
    }

    /**
     * 获取体验活动详情
     */
    public ExperienceActivityDto getExperienceActivityDetail(IdRequest request) {
        try {
            if (request.getId() < 0) {
                throw new BizException(0, "活动ID不能为空");
            }
            
            ExperienceActivity activity = experienceActivityRepository.findByStringId(request.getId());
            if (activity == null) {
                throw new BizException(0, "体验活动不存在");
            }
            
            return  ModelConverterUtil.toVo(activity, ExperienceActivityDto.class);
            
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            throw new BizException(0, "获取体验活动详情失败：" + e.getMessage());
        }
    }

    /**
     * 修改体验活动状态
     */
    public String updateExperienceActivityStatus(ExperienceActivityOperationRequest request) {
        try {
            ExperienceActivity activity = experienceActivityRepository.findByStringId(request.getId());
            if (activity == null) {
                throw new BizException(0, "体验活动不存在");
            }
            Integer currentStatus = activity.getActivityStatus();
            Integer targetStatus = request.getActivityStatus();
            
            // 验证状态转换逻辑
            validateStatusTransition(currentStatus, targetStatus, activity);
            ExperienceActivity experienceActivity = activity.ProxyClass();
            experienceActivity.setId(activity.getId());
            // 执行状态转换
            if (targetStatus == -1) {
                // 删除操作
                experienceActivity.setBizStatus(-1);
                experienceActivity.setDel(true);
            } else {
                // 更新活动状态
                experienceActivity.setActivityStatus(targetStatus);
            }

            // 保存实体并验证结果
            saveExperienceActivityEntity(experienceActivity, "修改体验活动状态");
            return "操作成功";
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            throw new BizException(0, "修改体验活动状态失败：" + e.getMessage());
        }
    }

    /**
     * 验证活动状态转换逻辑
     */
    private void validateStatusTransition(Integer currentStatus, Integer targetStatus, ExperienceActivity activity) {
        // 删除操作的验证
        if (targetStatus == -1) {
            return; // 删除操作暂不限制
        }
        
        // 验证目标状态的合法性
        if (targetStatus < 0 || targetStatus > 2) {
            throw new BizException(0, "无效的活动状态");
        }
        
        // 如果当前状态为空，设置默认值
        if (currentStatus == null) {
            currentStatus = 0; // 默认待发布
        }
        
        // 状态转换规则验证
        switch (currentStatus) {
            case 0: // 待发布
                if (targetStatus != 1) {
                    throw new BizException(0, "待发布状态只能转换为启用状态");
                }
                break;
                
            case 1: // 启用
                if (targetStatus != 2) {
                    throw new BizException(0, "启用状态只能转换为停用状态");
                }
                break;
                
            case 2: // 停用
                if (targetStatus == ExperienceActivityStatusEnum.ENABLED.getCode()) {
                    // 停用转启用：需要校验活动有效期
                    LocalDateTime now = LocalDateTime.now();
                    if (activity.getActivityEndTime() != null && activity.getActivityEndTime().isBefore(now)) {
                        throw new BizException(0, "活动已过期，无法启用");
                    }
                } else {
                    throw new BizException(0, "停用状态只能转换为启用状态");
                }
                break;
                
            default:
                throw new BizException(0, "当前活动状态异常");
        }
    }

    /**
     * 保存体验活动（新增或编辑）
     */
    public BizResult<Long> saveExperienceActivity(SaveExperienceActivityRequest request) {
        try {
            // 验证活动时间
            if (request.getActivityStartTime() != null && request.getActivityEndTime() != null) {
                if (request.getActivityStartTime().isAfter(request.getActivityEndTime())) {
                    throw new BizException(0, "活动开始时间不能晚于结束时间");
                }
            }
            if (request.getDeployCardCount()<1){
                throw new BizException(0, "投放数量必须是正整数");
            }
            
            // 获取商场信息并更新 deployProjects 的地址和坐标
            if (request.getDeployProjects() != null && !request.getDeployProjects().isEmpty()) {
                List<Long> mallIds = request.getDeployProjects().stream()
                    .map(SaveExperienceActivityRequest.DeployProject::getDeployProjectId)
                    .distinct()
                    .filter(Objects::nonNull)
                    .collect(Collectors.toList());
                
                if (!mallIds.isEmpty()) {
                    GetMallListRequest getMallListRequest = new GetMallListRequest();
                    getMallListRequest.setMallIdList(mallIds);
                    getMallListRequest.setPageIndex(1);
                    getMallListRequest.setPageSize(mallIds.size());
                    
                    ResultVO<BizResult<Pager<MallDTO>>> mallListResult = mallApi.getMallList(getMallListRequest);
                    if (mallListResult.code == 1 && mallListResult.data != null &&
                        mallListResult.data.getBizCode() == 1 && mallListResult.data.getData() != null &&
                        mallListResult.data.getData().getData() != null) {
                        
                        List<MallDTO> mallList = mallListResult.data.getData().getData();
                        
                        // 根据商场ID更新 deployProjects 的地址和坐标信息
                        for (SaveExperienceActivityRequest.DeployProject deployProject : request.getDeployProjects()) {
                            if (deployProject.getDeployProjectId() != null) {
                                mallList.stream()
                                    .filter(mall -> mall.getId() == deployProject.getDeployProjectId())
                                    .findFirst()
                                    .ifPresent(mall -> {
                                        deployProject.setAddress(mall.getAddress());
                                        if (mall.getLocation() != null) {
                                            SaveExperienceActivityRequest.DeployProject.Loc loc =
                                                new SaveExperienceActivityRequest.DeployProject.Loc();
                                            loc.setLongitude(mall.getLocation().getLongitude());
                                            loc.setLatitude(mall.getLocation().getLatitude());
                                            deployProject.setLocation(loc);
                                        }
                                    });
                            }
                        }
                    }
                }
            }
            
            ExperienceActivity entity;
            if(request.getShareEnabled() == null){
                request.setShareEnabled(true);
            }
            if (request.getId() > 0) {
                // 编辑模式：获取现有实体
                ExperienceActivity existingEntity = experienceActivityRepository.findByStringId(request.getId());
                if (existingEntity == null) {
                    throw new BizException(0, "体验活动不存在");
                }
                if (existingEntity.getRedemptionType() == 1 && existingEntity.getExportRedemptionCount()>request.getDeployCardCount()) {
                    throw new BizException(0, "兑换投放数量不能小于已导出数量");
                }
                
                // 检查编辑权限：发布后（启用状态）体验卡类型ID及领取后有效期不支持编辑
                if (existingEntity.getActivityStatus() != null && existingEntity.getActivityStatus() != 0) {
                    if (existingEntity.getActivityStatus() == 1){
                        // 检查是否修改了受限字段
                        if (!Objects.equals(existingEntity.getDeployCardTypeId(), request.getDeployCardTypeId()) ||
                                existingEntity.getCardValidStartTime().equals(request.getCardValidStartTime()) ||
                                !existingEntity.getCardValidEndTime().equals(request.getCardValidEndTime())) {
                            throw new BizException(0, "活动已发布，体验卡类型ID及领取后有效期不支持编辑");
                        }
                    }
                    if (!Objects.equals(existingEntity.getRedemptionType(), request.getRedemptionType())){
                        throw new BizException(0, "活动发布后不支持兑换模式切换");
                    }
                }
                
                // 创建代理对象用于变更跟踪
                entity = existingEntity.ProxyClass();
                entity.setId(existingEntity.getId());

                // 复制属性到代理对象
                BeanUtils.copyProperties(request, entity);
                long daysBetween = ChronoUnit.DAYS.between(entity.getCardValidStartTime(), entity.getCardValidEndTime());
                entity.setCardValidDays((int) daysBetween);

                entity.setJumpConfig(ModelConverterUtil.toVo(request.getJumpConfig(), ExperienceActivity.JumpConfig.class));
            } else {
                // 新增模式：创建新实体
                entity = ExperienceActivity.CreateEntity(ExperienceActivity.class);
                BeanUtils.copyProperties(request, entity);
                long daysBetween = ChronoUnit.DAYS.between(entity.getCardValidStartTime(), entity.getCardValidEndTime());
                entity.setCardValidDays((int) daysBetween);
                entity.setJumpConfig(ModelConverterUtil.toVo(request.getJumpConfig(), ExperienceActivity.JumpConfig.class));
                entity.setExportRedemptionCount(0);
                // 新增活动默认待发布状态
                entity.setActivityStatus(ExperienceActivityStatusEnum.PENDING.getCode()); // 待发布
                entity.setBizStatus(1); // 1-启用
            }
            if (entity.getRedemptionType() == 1) {
                long count = experienceRedemptionRepository.countExperienceRedemption();
                if (count < entity.getDeployCardCount()) {
                    generateRedemptionCodes(entity.getDeployCardCount()*2);
                }
            }

            long id =entity.getId()==0?experienceActivityRepository.createIncID(): entity.getId();
            if (entity.getRedemptionType() == 1) {
                long count = experienceActivityRedemptionRepository.countExperienceActivityRedemption(id);
                if (count < entity.getDeployCardCount()) {
                    int needCount = (int) (entity.getDeployCardCount() - count);
                    List<ExperienceRedemption> experienceRedemptionList = experienceRedemptionRepository.findExperienceRedemptionList(needCount);
                    int availableCount = experienceRedemptionList == null ? 0 : experienceRedemptionList.size();
                    if (availableCount < needCount) {
                        throw new BizException(0, "预热兑换码数量不够，当前仅剩" + availableCount + "条，需要" + needCount + "条");
                    }
                    if (experienceRedemptionList == null || experienceRedemptionList.isEmpty()) {
                        throw new BizException(0, "预热兑换码数量不足");
                    }
                    List<Long> ids = experienceRedemptionList.stream().map(ExperienceRedemption::getId).collect(Collectors.toList());
                    experienceRedemptionRepository.updateStatusByIds(ids, 1);
                    experienceActivityRedemptionRepository.batchInsert(experienceRedemptionList, id, entity.getActivityName());
                }
            }
            if(entity.getId()>0) {
                ExperienceActivity experienceActivity = saveExperienceActivityEntity(entity, "保存体验活动");
                id = experienceActivity.getId();
            } else {
                ServiceUtil.defaultVal(entity);
                entity.setId(id);
                entity.setDel(false);
                experienceActivityRepository.saveEntity(entity);
            }
            return BizResultUtil.success(id);
            
        } catch (BizException e) {
            return BizResultUtil.fail(e.getMessage());
        } catch (Exception e) {
            return BizResultUtil.fail("保存体验活动失败：" + e.getMessage());
        }
    }

    /**
     * 获取指定活动下的有效口令列表（用于导出）
     * 条件：待生效及生效中并且是启用状态下的口令
     */
    public Pager<ExperiencePasswordDto> getExperiencePasswordListByActivity(ExperienceCardDownloadRequest request) {
            Pager<ExperiencePasswordDto> pager = experiencePasswordRepository.findValidPasswordsByActivity(request.getActivityId());
            
            if (pager != null && pager.getData() != null) {
                LocalDateTime now = LocalDateTime.now();
                
                // 过滤并设置状态：只保留待生效和生效中的口令，剔除已过期的数据
                List<ExperiencePasswordDto> validPasswords = pager.getData().stream()
                    .filter(dto -> {
                        // 检查时间有效性
                        if (dto.getEffectiveStartTime() != null && dto.getEffectiveEndTime() != null) {
                            // 只保留未过期的数据（待生效或生效中）
                            return !now.isAfter(dto.getEffectiveEndTime());
                        }
                        return true; // 如果时间为空，保留数据
                    })
                    .peek(dto -> {
                        // 为有效数据设置正确的状态
                        if (dto.getEffectiveStartTime() != null && dto.getEffectiveEndTime() != null) {
                            if (now.isBefore(dto.getEffectiveStartTime())) {
                                dto.setPasswordStatus(1); // 待生效
                            } else {
                                dto.setPasswordStatus(2); // 生效中
                            }
                        }
                    })
                    .collect(Collectors.toList());
                
                // 更新分页数据
                pager.setData(validPasswords);
                pager.setTotalCount(validPasswords.size());
            }
            
            return pager;
    }

    /**
     * 获取体验卡兑换记录列表（用于导出）
     */
    @Desensitized(sourceType = 2)
    public Pager<ExperienceCardExchangeDto> getExchangeRecordList(ExperienceCardExchangeRequest request) {
        Pager<ExperienceCardExchange> entityPager = experienceCardExchangeRepository.findByCondition(request);
        List<ExperienceCardExchangeDto> dtoList = ModelConverterUtil.toVos(entityPager.getData(), ExperienceCardExchangeDto.class);
        return new Pager<>(entityPager.getPageIndex(), entityPager.getPageSize(), entityPager.getTotalCount(), dtoList);
    }

    /**
     * 获取体验卡兑换记录列表（用于列表查询）
     */
    @Desensitized(sourceType = 1)
    public Pager<ExperienceCardExchangeListDto> getExchangeRecordPageList(ExperienceCardExchangeRequest request) {
        Pager<ExperienceCardExchange> entityPager = experienceCardExchangeRepository.findByCondition(request);
        List<ExperienceCardExchangeListDto> dtoList = ModelConverterUtil.toVos(entityPager.getData(), ExperienceCardExchangeListDto.class);
        return new Pager<>(entityPager.getPageIndex(), entityPager.getPageSize(), entityPager.getTotalCount(), dtoList);
    }

    public List<MemberCardConfigModel> getMemberCardConfig(BaseMallIDRequest request) {
        GetMemberCardConfigRequest configRequest = new GetMemberCardConfigRequest(request.getMallID());
        var cardConfigResult =clientUser.getMemberCardConfig(configRequest);
        if (cardConfigResult.getCode() == 1 && cardConfigResult.getData() != null) {
            return  cardConfigResult.getData();
        }
        return null;
    }

    public void generateRedemptionCodes(int count) {
        if (count <= 0) {
            throw new BizException(0, "生成条数必须大于0");
        }
        Set<String> allCodes = new HashSet<>();
        int retryCount = 0;
        int maxRetry = count * 3;
        while (allCodes.size() < count && retryCount < maxRetry) {
            String code = generateRandomRedemptionCode();
            allCodes.add(code);
            retryCount++;
        }
        if (allCodes.size() < count) {
            throw new BizException(0, "生成兑换码数量不足，请重试");
        }
        Set<String> existingCodes = experienceRedemptionRepository.findExistingCodes(allCodes);
        allCodes.removeAll(existingCodes);
        while (allCodes.size() < count) {
            String code = generateRandomRedemptionCode();
            allCodes.add(code);
        }
        List<ExperienceRedemption> redemptions = allCodes.stream()
                .limit(count)
                .map(code -> {
                    ExperienceRedemption redemption = new ExperienceRedemption();
                    redemption.setRedemptionCode(code);
                    redemption.setStatus(0);
                    return redemption;
                })
                .collect(Collectors.toList());
        experienceRedemptionRepository.saveAll(redemptions);
    }

    private String generateRandomRedemptionCode() {
        SecureRandom secureRandom = new SecureRandom();
        String letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        String digits = "0123456789";
        
        List<Character> codeChars = new ArrayList<>(8);
        for (int i = 0; i < 3; i++) {
            codeChars.add(letters.charAt(secureRandom.nextInt(letters.length())));
        }
        for (int i = 0; i < 5; i++) {
            codeChars.add(digits.charAt(secureRandom.nextInt(digits.length())));
        }
        
        Collections.shuffle(codeChars, secureRandom);
        
        StringBuilder code = new StringBuilder(8);
        for (Character c : codeChars) {
            code.append(c);
        }
        return code.toString();
    }

    /**
     * 获取指定活动下的兑换码列表（用于导出）
     */
    public List<ExperienceRedemptionDto> getExperienceRedemptionListByActivity(ExperienceCardDownloadRequest request) {
        if (request.getCount() < 1){
            throw new BizException(0, "参数不合规");
        }
        ExperienceActivity existingEntity = experienceActivityRepository.findByStringId(request.getActivityId());
        if (existingEntity == null){
            throw new BizException(0, "该活动不存在");
        }
        int needCount = existingEntity.getDeployCardCount() - existingEntity.getExportRedemptionCount();
        if (request.getCount() > needCount) {
            throw new BizException(0, "导出数量超过剩余可导出数量");
        }
        List<ExperienceActivityRedemption> activityRedemptions = experienceActivityRedemptionRepository.findByActivityIdAndStatus(request.getActivityId(), 1, request.getCount());
        if (activityRedemptions == null || activityRedemptions.isEmpty()) {
            throw new BizException(0, "该活动无可导出兑换码");
        }
        if (activityRedemptions.size() < request.getCount()) {
            throw new BizException(0, "可导出兑换码数量不足，当前仅剩" + activityRedemptions.size() + "条");
        }
        List<Long> ids = activityRedemptions.stream()
                .map(ExperienceActivityRedemption::getId)
                .collect(Collectors.toList());
        List<Long> redemptionIds = activityRedemptions.stream()
                .map(ExperienceActivityRedemption::getRedemptionId)
                .collect(Collectors.toList());
        experienceActivityRedemptionRepository.updateStatusByIds(ids, 2);
        experienceRedemptionRepository.updateStatusByIds(redemptionIds, 2);
        ExperienceActivity activity = existingEntity.ProxyClass();
        activity.setId(existingEntity.getId());
        activity.setExportRedemptionCount(existingEntity.getExportRedemptionCount() + activityRedemptions.size());
        experienceActivityRepository.saveEntity(activity);
        return activityRedemptions.stream()
                .map(ar -> {
                    ExperienceRedemptionDto dto = new ExperienceRedemptionDto();
                    dto.setRedemptionCode(ar.getRedemptionCode());
                    dto.setActivityId(ar.getActivityId());
                    dto.setActivityName(ar.getActivityName());
                    return dto;
                })
                .collect(Collectors.toList());
    }

}
