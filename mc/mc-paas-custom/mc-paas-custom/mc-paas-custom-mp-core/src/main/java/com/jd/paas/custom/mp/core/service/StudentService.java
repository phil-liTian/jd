package com.jd.paas.custom.mp.core.service;

import cn.hutool.core.date.DateTime;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.OperatorTypeEnum;
import com.jd.paas.custom.common.enums.VerifySourceEnum;
import com.jd.paas.custom.common.enums.VerifyStatusCheckEnum;
import com.jd.paas.custom.common.enums.VerifyStatusEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.*;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.contract.request.student.BatchVerifyRequest;
import com.jd.paas.custom.mp.contract.request.student.UserVerifyRequest;
import com.jd.paas.custom.mp.contract.request.student.VerifyConfigSaveRequest;
import com.jd.paas.custom.mp.contract.request.student.VerifyRecordListRequest;
import com.jd.paas.custom.mp.contract.response.dto.student.*;
import com.jd.paas.custom.mp.core.client.medal.ClientMedal;
import com.jd.paas.custom.mp.core.client.medal.dto.DelMedalByMobileForOpenRequest;
import com.jd.paas.custom.mp.core.client.medal.dto.GrantMedalByMobileForOpenRequest;
import com.jd.paas.custom.mp.core.client.medal.dto.GrantMedalByMobileForOpenResponse;
import com.jd.paas.custom.mp.core.client.medal.dto.MedalBaseResponse;
import com.jd.paas.custom.mp.core.client.user.ClientUser;
import com.jd.paas.custom.mp.core.client.user.dto.*;
import com.jd.paas.custom.mp.core.repository.mongo.AutoIncrementedRepository;
import com.jd.paas.custom.mp.core.repository.mongo.StudentVerifyRecordRepository;
import com.jd.paas.custom.mp.core.repository.mongo.VerifyPageSettingRepository;
import com.jd.paas.custom.mp.core.service.dto.BatchVerifyImportDto;
import com.jd.paas.custom.mp.core.service.dto.StudentVerifyRecordExportDto;
import com.jd.paas.custom.pojo.mongo.student.StudentVerifyRecord;
import com.jd.paas.custom.pojo.mongo.student.VerifyPageSetting;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 14:38
 * @Desc 学生服务相关
 */
@Service
@Slf4j
public class StudentService {

    @Autowired
    private StudentVerifyRecordRepository studentVerifyRecordRepository;
    @Autowired
    private VerifyPageSettingRepository verifyPageSettingRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private RedissonClient redissonClient;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;
    @Autowired
    private ExecutorService threadPoolExecutor;
    @Autowired
    private DownloadService downloadService;
    @Autowired
    private ClientMedal clientMedal;

    /**
     * 获取认证记录列表
     *
     * @param request 验证记录查询请求参数
     * @return 包含认证记录分页信息的BizResult
     */
    public BizResult<Pager<StudentVerifyRecordDto>> verifyRecordList(VerifyRecordListRequest request) {
        return BizResultUtil.success(studentVerifyRecordRepository.verifyRecordList(request));
    }

    /**
     * 验证检查
     *
     * @param request 用户验证请求参数
     * @return 包含验证检查结果的BizResult
     */
    public BizResult<VerifyCheckDto> verifyCheck(UserVerifyRequest request) {
        if (StringUtils.isBlank(request.getMobile()) && StringUtils.isBlank(request.getCardNo()))
            return BizResultUtil.fail("手机号与会员卡号不能同事为空");
        // 初始化验证状态
        VerifyCheckDto verifyCheckDto = new VerifyCheckDto();
        verifyCheckDto.setVerifyStatus(VerifyStatusCheckEnum.NOT.getCode());
        verifyCheckDto.setVerifyStatusDesc(VerifyStatusCheckEnum.NOT.getDesc());

        // 查询有效验证记录
        StudentVerifyRecord record = studentVerifyRecordRepository.findValidVerifyRecord(request);

        // 检查记录是否存在
        if (record != null) {
            verifyCheckDto.setVerifyStatus(VerifyStatusCheckEnum.VERIFIED.getCode());
            verifyCheckDto.setVerifyStatusDesc(VerifyStatusCheckEnum.VERIFIED.getDesc());
            verifyCheckDto.setStartTime(record.getStartTime());
            verifyCheckDto.setEndTime(record.getEndTime());
            return BizResultUtil.success(verifyCheckDto);
        }
        // 检查用户是否存在
        if (StringUtils.isNotBlank(request.getMobile())) {
            UserBaseResponse<UserCModel> user_res = clientUser.getUser(new GetUserRequest(request.getMallId(), request.getMobile(), 0));
            if (user_res.getCode() != 1 || user_res.getData() == null || user_res.getData().getID() == 0) {
                verifyCheckDto.setVerifyStatus(VerifyStatusCheckEnum.USER_NOT_EXIST.getCode());
                verifyCheckDto.setVerifyStatusDesc(VerifyStatusCheckEnum.USER_NOT_EXIST.getDesc());
            }
            return BizResultUtil.success(verifyCheckDto);
        }
        // 检查会员卡号是否存在
        UserBaseResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), 0, request.getCardNo(), request.getMobile()));
        if (mallCard_res.getCode() != 1 || mallCard_res.getData() == null || mallCard_res.getData().getID() == 0) {
            verifyCheckDto.setVerifyStatus(VerifyStatusCheckEnum.MEMBER_NOT_EXIST.getCode());
            verifyCheckDto.setVerifyStatusDesc(VerifyStatusCheckEnum.MEMBER_NOT_EXIST.getDesc());
        }
        return BizResultUtil.success(verifyCheckDto);
    }

    /**
     * 执行验证
     *
     * @param request 用户验证请求参数
     * @return 验证操作结果的BizResult
     */
    public BizResult verify(UserVerifyRequest request, VerifySourceEnum verifySource) {
        if (StringUtils.isBlank(request.getMobile()) && StringUtils.isBlank(request.getCardNo()))
            return BizResultUtil.fail("手机号与会员卡号不能同事为空");
        // 查询勋章配置
        VerifyPageSetting verifyPageSetting = verifyPageSettingRepository.queryByMallId(request.getMallId());
        if(verifyPageSetting == null || verifyPageSetting.getAdvancedConfig()==null||StringUtils.isBlank(verifyPageSetting.getAdvancedConfig().getMedalId())){

            return BizResultUtil.fail("未配置勋章ID,认证失败");
        }
        // 检查用户是否存在
        long userId = checkCard(request);
        if(StringUtils.isBlank(request.getCardNo())){
            UserBaseResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), userId));
            if(mallCard_res.getCode() == 1 && mallCard_res.getData()!=null)
                request.setCardNo(mallCard_res.getData().getCardNo());
        }
        String lock_key = String.format("%s:%s_%s", "verify", request.getMallId(), userId);
        RLock lock = redissonClient.getLock(lock_key);
        lock.lock();
        try {
            // 查询是否已存在认证记录
            request.setUserId(userId);
            StudentVerifyRecord studentVerifyRecord = studentVerifyRecordRepository.findValidVerifyRecord(request);
            if(studentVerifyRecord != null){
                return BizResultUtil.fail("该用户已认证，请勿重复认证");
            }
            studentVerifyRecord = new StudentVerifyRecord();
            studentVerifyRecord.setMallId(request.getMallId());
            String nextCode = autoIncrementedRepository.getNextCode("SVR", "StudentVerifyRecord", "VerifyNo", "0000000");
            studentVerifyRecord.setVerifyNo(nextCode);
            studentVerifyRecord.setUserId(userId);
            studentVerifyRecord.setCardNo(request.getCardNo());
            studentVerifyRecord.setMobile(request.getMobile());
            studentVerifyRecord.setVerifySource(verifySource.getCode());
            studentVerifyRecord.setCustomParam(ServiceUtil.currentUser().getName());
            studentVerifyRecord.setOperatorType(OperatorTypeEnum.Certify.getCode());
            studentVerifyRecord.setVerifyStatus(VerifyStatusEnum.PASSED.getCode());
            studentVerifyRecord.setStartTime(LocalDateTime.of(LocalDate.now(), LocalTime.MIN));
            studentVerifyRecord.setEndTime(studentVerifyRecord.getStartTime().plusDays(180));
            studentVerifyRecord.setBizStatus(1);
            studentVerifyRecord.setDel(false);
            studentVerifyRecord.setMedalId(verifyPageSetting.getAdvancedConfig().getMedalId());// 勋章id
            // 发放勋章
            GrantMedalByMobileForOpenRequest grantMedalByMobileForOpenRequest = new GrantMedalByMobileForOpenRequest();
            grantMedalByMobileForOpenRequest.setMallID(studentVerifyRecord.getMallId());
            grantMedalByMobileForOpenRequest.setMedalID(Long.parseLong(studentVerifyRecord.getMedalId()));
            grantMedalByMobileForOpenRequest.setMobile(studentVerifyRecord.getMobile());
            MedalBaseResponse<GrantMedalByMobileForOpenResponse> grantMedalResponse = clientMedal.grantMedalByMobile(grantMedalByMobileForOpenRequest);
            if(grantMedalResponse.getCode()!=1)
                return BizResultUtil.fail(grantMedalResponse.getMessage());

            ServiceUtil.defaultVal(studentVerifyRecord);
            studentVerifyRecordRepository.insert(studentVerifyRecord);
        } finally {
            lock.unlock();
        }
        return BizResultUtil.success();
    }

    private long checkCard(UserVerifyRequest request) {
        long userId = 0;
        if (StringUtils.isNotBlank(request.getMobile())) {
            UserBaseResponse<UserCModel> user_res = clientUser.getUser(new GetUserRequest(request.getMallId(), request.getMobile(), 0));
            if (user_res.getCode() != 1 || user_res.getData() == null || user_res.getData().getID() == 0) {
                // 手机号不存在，立即开卡
                userId = openCard(request.getMallId(), request.getMobile(),0);
            }
            else{
                userId = user_res.getData().getID();
            }
            return userId;
        }
        // 检查会员卡号是否存在
        UserBaseResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), 0, request.getCardNo(), request.getMobile()));
        if (mallCard_res.getCode() != 1
                || mallCard_res.getData() == null
                || mallCard_res.getData().getID() == 0) {
            throw new BizException("会员卡不存在");
        }
        userId = mallCard_res.getData().getUID();
        request.setMobile(mallCard_res.getData().getMobile());
        request.setCardNo(mallCard_res.getData().getCardNo());
        return userId;
    }

    private long openCard(Long mallId, String mobile,long userId) {
        var postMallCardRequest = new PostMallCardRequest();
        MallCardPostCModel mallCardPostCModel = new MallCardPostCModel();
        mallCardPostCModel.setDataSource(17);
        mallCardPostCModel.setBusinessSourceData("后台开卡");
        mallCardPostCModel.setBusinessSourceID(20000);
        mallCardPostCModel.setMallID(mallId);
        mallCardPostCModel.setMobile(mobile);
        mallCardPostCModel.setUID(userId);
        postMallCardRequest.setMallCardPostCModel(mallCardPostCModel);
        UserBaseResponse<UserLoginCModel> postMallCard_res = clientUser.postMallCard(postMallCardRequest);
        if(postMallCard_res.getCode() == 1 && postMallCard_res.getData() != null){
            return postMallCard_res.getData().getUID();
        }
        throw new BizException("开卡失败,"+postMallCard_res.getMessage());
    }

    /**
     * 批量验证
     *
     * @param request 批量验证请求参数
     * @return 包含批量验证结果的BizResult
     */
    public BizResult<BatchVerifyResultDto> batchVerify(BatchVerifyRequest request) {
        // 查询勋章配置
        VerifyPageSetting verifyPageSetting = verifyPageSettingRepository.queryByMallId(request.getMallId());
        if(verifyPageSetting == null || verifyPageSetting.getAdvancedConfig()==null||StringUtils.isBlank(verifyPageSetting.getAdvancedConfig().getMedalId())){

            return BizResultUtil.fail("未配置勋章ID,认证失败");
        }

        // 解析excel文件
        List<BatchVerifyImportDto> batchVerifyImports = ExcelUtil.readExcelFromUrl(request.getFileUrl(), BatchVerifyImportDto.class);
        batchVerifyImports = batchVerifyImports.stream().filter(e->StringUtils.isNotBlank(e.getMobile())).collect(Collectors.toList());
        if(CollectionUtils.isEmpty(batchVerifyImports)){
            return BizResultUtil.fail("文件内容解析为空");
        }
        // 异步认证
        List<BatchVerifyImportDto> finalBatchVerifyImports = batchVerifyImports;
        CompletableFuture.runAsync(() -> processBatchVerify(request.getMallId(), finalBatchVerifyImports),threadPoolExecutor);
        // 返回接收成功的结果
        BatchVerifyResultDto resultDto = new BatchVerifyResultDto();
        resultDto.setTotal(batchVerifyImports.size());
        resultDto.setMessage("批量认证请求已接收，正在异步处理中");
        return BizResultUtil.success(resultDto);
    }
    
    /**
     * 异步处理批量验证
     *
     * @param mallId 商场ID
     * @param batchVerifyImports 需要验证的数据列表
     */
    public void processBatchVerify(Long mallId, List<BatchVerifyImportDto> batchVerifyImports) {
        int successCount = 0;
        int failCount = 0;
        
        for (BatchVerifyImportDto importDto : batchVerifyImports) {
            try {
                // 构建验证请求
                UserVerifyRequest verifyRequest = new UserVerifyRequest();
                verifyRequest.setMallId(mallId);
                verifyRequest.setMobile(importDto.getMobile());
                BizResult verify_result = verify(verifyRequest,VerifySourceEnum.BATCH);
                if(verify_result.getBizCode() == 1)
                    successCount++;
                else
                    failCount++;

            } catch (Exception e) {
                failCount++;
                log.error("认证失败：" + e.getMessage(),e);
            }
        }
        log.info("批量认证处理完成，成功：" + successCount + "，失败：" + failCount);
    }

    /**
     * 导出验证记录
     *
     * @param request 验证记录查询请求参数
     * @return 导出操作结果的BizResult
     */
    public BizResult verifyExport(VerifyRecordListRequest request) {
        // 方法实现
        request.setUsePage(false);
        Pager<StudentVerifyRecordDto> recordPager = studentVerifyRecordRepository.verifyRecordList(request);
        List<StudentVerifyRecordExportDto> recordList = ModelConverterUtil.toVos(recordPager.getData(), StudentVerifyRecordExportDto.class);
        if(CollectionUtils.isEmpty(recordList)){
            return BizResultUtil.fail("导出数据为空");
        }
        // 导出数据
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(ServiceUtil.currentUser().getId());
        addExportRequest.setUserName(ServiceUtil.currentUser().getName());
        addExportRequest.setMallID(request.getMallId());
        addExportRequest.setExportType(20075);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        downloadService.exportExcel(recordList,addExportRequest,"学生认证记录" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",StudentVerifyRecordExportDto.class);
        return BizResultUtil.success();
    }

    /**
     * 获取认证配置信息
     *
     * @param request 商场ID请求参数
     * @return 包含认证配置信息的BizResult
     */
    public BizResult<VerifyPageSettingDto> verifyConfig(BaseMallIdRequest request) {
        VerifyPageSetting verifyPageSetting = verifyPageSettingRepository.queryByMallId(request.getMallId());
        if(verifyPageSetting == null)
        {
            return BizResultUtil.fail("未配置学生认证页面");
        }
        return BizResultUtil.success(ModelConverterUtil.toVo(verifyPageSetting,VerifyPageSettingDto.class));
    }

    /**
     * 保存或更新认证配置信息
     *
     * @param request 认证配置保存请求参数
     * @return 保存操作结果的BizResult
     */
    public BizResult verifyConfigSave(VerifyConfigSaveRequest request) {
        VerifyPageSetting verifyPageSetting = verifyPageSettingRepository.queryByMallId(request.getMallId());
        if(verifyPageSetting == null)
        {
            if(request.getSaveType()!=1)
                return BizResultUtil.fail("主页面信息未配置");
            verifyPageSetting = ModelConverterUtil.toVo(request, VerifyPageSetting.class);
            verifyPageSetting.setBizStatus(1);
            ServiceUtil.defaultVal(verifyPageSetting);
            verifyPageSettingRepository.save(verifyPageSetting);
            return BizResultUtil.success();
        }
        // 方法实现
        VerifyPageSetting new_verifyPageSetting = ModelConverterUtil.toVo(request, VerifyPageSetting.class);
        verifyPageSetting = verifyPageSetting.ProxyClass();
        verifyPageSetting.setMallId(request.getMallId());
        if(request.getSaveType() == 1){
            verifyPageSetting.setBgColor(new_verifyPageSetting.getBgColor());
            verifyPageSetting.setBgImage(new_verifyPageSetting.getBgImage());
            verifyPageSetting.setRule(new_verifyPageSetting.getRule());
            verifyPageSetting.setModuleConfigs(new_verifyPageSetting.getModuleConfigs());
            verifyPageSetting.setUnVerifyIcon(new_verifyPageSetting.getUnVerifyIcon());
            verifyPageSetting.setVerifiedIcon(new_verifyPageSetting.getVerifiedIcon());
        }
        else if(request.getSaveType() == 2){
            verifyPageSetting.setShareConfig(new_verifyPageSetting.getShareConfig());
        }
        else if(request.getSaveType() == 3){
            verifyPageSetting.setAdvancedConfig(new_verifyPageSetting.getAdvancedConfig());
        }
        ServiceUtil.defaultVal(verifyPageSetting);
        verifyPageSettingRepository.updateOne(verifyPageSetting.getId(),verifyPageSetting.getChangeMap());
        return BizResultUtil.success();
    }


    /**
     * 删除验证记录
     * @param request 包含ID和商场ID的请求参数
     * @return 包含操作结果的BizResult
     */
    public BizResult deleteVerify(UserVerifyRequest request) {
        // 查询验证记录
        StudentVerifyRecord record = studentVerifyRecordRepository.findValidVerifyRecord(request);
        if (record == null) {
            // 记录不存在，返回错误结果
            return BizResultUtil.fail("认证记录不存在");
        }
        if(record.getOperatorType() == OperatorTypeEnum.DELETE.getCode()){
            return BizResultUtil.fail("该认证记录已被删除");
        }
        // 删除勋章
        DelMedalByMobileForOpenRequest delMedalByMobileForOpenRequest = new DelMedalByMobileForOpenRequest();
        delMedalByMobileForOpenRequest.setMallID(record.getMallId());
        delMedalByMobileForOpenRequest.setMedalID(Long.parseLong(record.getMedalId()));
        delMedalByMobileForOpenRequest.setMobile(record.getMobile());
        delMedalByMobileForOpenRequest.setUserId(record.getUserId());
        MedalBaseResponse medalDelResponse = clientMedal.DelUserMedal(delMedalByMobileForOpenRequest);
        if(medalDelResponse.getCode()!=1)
            return BizResultUtil.fail(medalDelResponse.getMessage());
        // 删除验证记录
        record = record.ProxyClass();
        record.setOperatorType(OperatorTypeEnum.DELETE.getCode());
        record.setVerifyStatus(VerifyStatusEnum.DELETE.getCode());
        ServiceUtil.defaultVal(record);
        studentVerifyRecordRepository.updateOne(record.getId(),record.getChangeMap());
        return BizResultUtil.success();
    }
}








