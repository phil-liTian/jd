package com.jd.mallcoo.custom.mpcore.service.custom;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import com.jd.mallcoo.custom.common.enums.hangtiankej.HangtiankejCertStatusEnum;
import com.jd.mallcoo.custom.common.enums.hangtiankej.HangtiankejCertTypeEnum;
import com.jd.mallcoo.custom.common.enums.hangtiankej.HangtiankejTagSourceEnum;
import com.jd.mallcoo.custom.common.enums.hangtiankej.HangtiankejTagTypeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejCertDeleteRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejHotelCertAuditListRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejHotelCertAuditRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejHotelCertExportRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejOfficeCertExportRequest;
import com.jd.mallcoo.custom.mp.contract.request.hangtiankej.HangtiankejOfficeCertListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hangtiankej.HangtiankejHotelCertAuditResponse;
import com.jd.mallcoo.custom.mp.contract.response.hangtiankej.HangtiankejOfficeCertListResponse;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.ChangetagModel;
import com.jd.mallcoo.custom.mpcore.client.mpMallClient.MpServiceClient;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hangtiankej.HangtiankejHotelCertificationRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hangtiankej.HangtiankejOfficeCertificationRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.BaseServiceInterface;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.pojo.mongo.custom.hangtiankej.HangtiankejHotelCertification;
import com.jd.mallcoo.custom.pojo.mongo.custom.hangtiankej.HangtiankejOfficeCertification;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;

/**
 * 航天科技认证服务（后台管理端）
 * @author JoyCode
 * @date 2025-03-06
 */
@Service
public class HangtiankejCertificationService extends ServiceBase implements BaseServiceInterface<HangtiankejHotelCertAuditRequest, Boolean> {

    private static final Logger logger = LoggerFactory.getLogger(HangtiankejCertificationService.class);

    @Autowired
    private HangtiankejHotelCertificationRepository hotelCertificationRepository;
    
    @Autowired
    private HangtiankejOfficeCertificationRepository officeCertificationRepository;
    
    @Autowired
    private com.jd.mallcoo.custom.mpcore.client.bi.BIClient biClient;
    
    @Autowired
    private CommonUploadUtil commonUploadUtil;
    
    @Autowired
    private AsyncService asyncService;
    
    @Autowired
    private MpServiceClient mpServiceClient;
    
    /**
     * 导出酒店认证审核列表
     * @param request 导出请求
     * @return 导出结果
     */
    public BizResult exportHotelCertList(HangtiankejHotelCertExportRequest request) {
        logger.info("开始导出酒店认证审核列表，请求参数：mallId={}, status={}, name={}, mobile={}, startTime={}, endTime={}",
                   request.getMallID(), request.getStatus(), request.getName(),
                   request.getMobile(), request.getStartTime(), request.getEndTime());
        
        // 1. 获取或创建导出任务
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(20133); // 酒店认证导出类型
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        if (export != null && export.code == 1 && export.data != null && export.data.bizCode == 1 && export.data.getData() != null) {
            downloadId = export.data.getData().getId();
        } else {
            AddExportRequest addExportRequest = new AddExportRequest();
            CMSUserDTO currentUser = getCurrUser();
            addExportRequest.setUserID(currentUser.getId());
            addExportRequest.setUserName(currentUser.getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(20133); // 酒店认证导出类型
            addExportRequest.setFilterExp("酒店认证审核列表导出");
            addExportRequest.setGroupID(0L);
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
            if (bizResultResultVO == null || bizResultResultVO.code == 0 || bizResultResultVO.data == null ||
                bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                String errorMsg = (bizResultResultVO != null && bizResultResultVO.data != null) ?
                    bizResultResultVO.data.getMsg() : "创建导出任务失败";
                throw new BizException(0, errorMsg);
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }
        
        long finalDownloadId = downloadId;
        
        // 2. 异步执行导出任务
        asyncService.asyncDo(() -> {
            try {
                // 构建查询条件（复用列表查询逻辑）
                HangtiankejHotelCertAuditListRequest listRequest = new HangtiankejHotelCertAuditListRequest();
                listRequest.setMallID(request.getMallID());
                listRequest.setStatus(request.getStatus());
                listRequest.setName(request.getName());
                listRequest.setMobile(request.getMobile());
                listRequest.setNickName(request.getNickName());
                listRequest.setStartTime(request.getStartTime());
                listRequest.setEndTime(request.getEndTime());
                listRequest.setPageIndex(1);
                listRequest.setPageSize(10000); // 导出最多1万条数据
                
                // 查询所有数据
                Pager<HangtiankejHotelCertAuditResponse> pager = hotelCertAuditList(listRequest);
                List<HangtiankejHotelCertAuditResponse> exportData = pager.getData();
                
                logger.info("酒店认证审核列表导出，查询到 {} 条数据", exportData.size());
                
                // 设置导出字段
                List<String> exportFields = new ArrayList<String>() {{
                    add("userName");
                    add("mobile");
                    add("status");
                    add("applyTime");
                    add("auditTime");
                    add("auditRemark");
                }};
                
                // 导出Excel
                commonUploadUtil.exportExcel(exportData, finalDownloadId, exportFields,
                        "酒店认证审核列表" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".xlsx",
                        HangtiankejHotelCertAuditResponse.class);
                        
            } catch (Exception ex) {
                logger.warn("导出酒店认证审核列表失败", ex);
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("导出失败：" + ex.getMessage());
                mpServiceClient.updateExport(updateExportRequest);
            }
        });
        
        return new BizResult<>("酒店认证审核数据导出任务已创建，任务ID：" + downloadId);
    }
    
    /**
     * 导出写字楼认证列表
     * @param request 导出请求
     * @return 导出结果
     */
    public BizResult exportOfficeCertList(HangtiankejOfficeCertExportRequest request) {
        logger.info("开始导出写字楼认证列表，请求参数：mallId={}, name={}, mobile={}, nickName={}, startTime={}, endTime={}",
                   request.getMallID(), request.getName(), request.getMobile(),
                   request.getNickName(), request.getStartTime(), request.getEndTime());
        
        // 1. 获取或创建导出任务
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(20132); // 写字楼认证导出类型
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        if (export != null && export.code == 1 && export.data != null && export.data.bizCode == 1 && export.data.getData() != null) {
            downloadId = export.data.getData().getId();
        } else {
            AddExportRequest addExportRequest = new AddExportRequest();
            CMSUserDTO currentUser = getCurrUser();
            addExportRequest.setUserID(currentUser.getId());
            addExportRequest.setUserName(currentUser.getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(20132); // 写字楼认证导出类型
            addExportRequest.setFilterExp("写字楼认证列表导出");
            addExportRequest.setGroupID(0L);
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
            if (bizResultResultVO == null || bizResultResultVO.code == 0 || bizResultResultVO.data == null ||
                bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                String errorMsg = (bizResultResultVO != null && bizResultResultVO.data != null) ?
                    bizResultResultVO.data.getMsg() : "创建导出任务失败";
                throw new BizException(0, errorMsg);
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }
        
        long finalDownloadId = downloadId;
        
        // 2. 异步执行导出任务
        asyncService.asyncDo(() -> {
            try {
                // 构建查询条件（复用列表查询逻辑）
                HangtiankejOfficeCertListRequest listRequest = new HangtiankejOfficeCertListRequest();
                listRequest.setMallID(request.getMallID());
                listRequest.setName(request.getName());
                listRequest.setMobile(request.getMobile());
                listRequest.setNickName(request.getNickName());
                listRequest.setStartTime(request.getStartTime());
                listRequest.setEndTime(request.getEndTime());
                listRequest.setPageIndex(1);
                listRequest.setPageSize(10000); // 导出最多1万条数据
                
                // 查询所有数据
                Pager<HangtiankejOfficeCertListResponse> pager = officeCertList(listRequest);
                List<HangtiankejOfficeCertListResponse> exportData = pager.getData();
                
                logger.info("写字楼认证列表导出，查询到 {} 条数据", exportData.size());
                
                // 设置导出字段
                List<String> exportFields = new ArrayList<String>() {{
                    add("userName");
                    add("mobile");
                    add("status");
                    add("applyTime");
                    add("auditTime");
                    add("auditRemark");
                }};
                
                // 导出Excel
                commonUploadUtil.exportExcel(exportData, finalDownloadId, exportFields,
                        "写字楼认证列表" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".xlsx",
                        HangtiankejOfficeCertListResponse.class);
                        
            } catch (Exception ex) {
                logger.warn("导出写字楼认证列表失败", ex);
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("导出失败：" + ex.getMessage());
                mpServiceClient.updateExport(updateExportRequest);
            }
        });
        
        return new BizResult<>("写字楼认证数据导出任务已创建，任务ID：" + downloadId);
    }
    

    /**
     * 酒店认证审核
     * @param request 审核请求
     * @return 审核结果
     */
    public Boolean hotelCertAudit(HangtiankejHotelCertAuditRequest request) {
   
        // 添加调试信息：方法调用时间
        long startTime = System.currentTimeMillis();
        // 1. 验证参数
        if (request.getCertId() == null) {
            logger.warn("审核ID为空，请求参数：certId=null, auditResult={}, auditRemark={}, auditorId={}",
                        request.getAuditResult(), request.getAuditRemark(), request.getAuditorId());
            throw new BizException(0, "审核ID不能为空");
        }
        if (request.getAuditResult() == null) {
            logger.warn("审核结果为空，certId={}, auditResult=null", request.getCertId());
            throw new BizException(0, "审核结果不能为空，且只能为0（通过）或1（拒绝）");
        }
        if (request.getAuditResult() != 0 && request.getAuditResult() != 1) {
            logger.warn("审核结果值无效，certId={}, auditResult={}（只能为0或1）",
                        request.getCertId(), request.getAuditResult());
            throw new BizException(0, "审核结果不能为空，且只能为0（通过）或1（拒绝）");
        }
        // 2. 查询认证申请

        // 添加详细的查询调试信息
       
        
        HangtiankejHotelCertification certification = null;
        if (request.getCertId() != null) {
            certification = hotelCertificationRepository.queryById(request.getCertId().longValue());
        }
        logger.info("查询认证申请结果：certId={}, 查询结果={}", request.getCertId(), certification != null ? "存在" : "不存在");
        

        if (certification == null) {
            logger.warn("认证申请不存在，certId={}", request.getCertId());
            throw new BizException(0, "认证申请不存在");
        }
        
        logger.info("查询到认证申请详情：certId={}, userId={}, mallId={}, status={}",
                   certification.getId(), certification.getUserId(), certification.getMallid(), certification.getStatus());
        
        // 3. 更新审核信息
        Integer oldStatus = certification.getStatus();
        Integer newStatus = request.getAuditResult() == 0 ? HangtiankejCertStatusEnum.APPROVED.getCode() : HangtiankejCertStatusEnum.REJECTED.getCode();
        
        logger.info("更新审核信息，certId={}, oldStatus={}, newStatus={}, auditorId={}, auditRemark={}",
                   certification.getId(), oldStatus, newStatus, request.getAuditorId(), request.getAuditRemark());
        
        // 使用CreateEntity创建代理对象来跟踪字段变更
        HangtiankejHotelCertification updateCert = certification.CreateEntity();
        
        if (updateCert == null) {
            logger.error("创建更新实体失败，certId={}", certification.getId());
            throw new BizException(0, "创建更新实体失败");
        }
        defaualVal(updateCert, request);
        updateCert.setStatus(newStatus);
        updateCert.setAuditRemark(request.getAuditRemark());
        updateCert.setAuditorId(request.getAuditorId());
        updateCert.setAuditTime(LocalDateTime.now());
        
        boolean updateResult = hotelCertificationRepository.updateById(updateCert);
        logger.info("更新审核信息结果：certId={}, updateResult={}", certification.getId(), updateResult);
   
        
        // 4. 如果审核通过，调用标签服务打标签
        if (request.getAuditResult() == 0) {
            logger.info("审核通过，开始为用户打标签，userId={}, mallId={}, tagType={}",
                       certification.getUserId(), certification.getMallid(), HangtiankejTagTypeEnum.HOTEL);
            try {
                addTagToMember(certification.getUserId(), certification.getMallid(), HangtiankejTagTypeEnum.HOTEL,
                        HangtiankejTagSourceEnum.HOTEL_CERT);
                logger.info("用户标签添加成功，userId={}, mallId={}", certification.getUserId(), certification.getMallid());
            } catch (Exception e) {
                logger.warn("用户标签添加失败，userId={}, mallId={}, error={}",
                           certification.getUserId(), certification.getMallid(), e.getMessage(), e);
            }
            
            // 5. 由于删除了认证记录表，这里不再创建认证记录
            // 酒店认证通过后，只需要更新酒店认证表的状态即可
        }
        
        long endTime = System.currentTimeMillis();
        logger.info("酒店认证审核完成，耗时：{}ms, certId={}", (endTime - startTime), request.getCertId());
        
        return true;
    }

    

    /**
     * 查询酒店认证审核列表
     * @param request 列表查询请求
     * @return 审核列表
     */
    public Pager<HangtiankejHotelCertAuditResponse> hotelCertAuditList(HangtiankejHotelCertAuditListRequest request) {
        
        logger.info("开始查询酒店认证审核列表，请求参数：mallId={}, status={}, name={}, mobile={}, nickName={}, startTime={}, endTime={}, pageIndex={}, pageSize={}",
                   request.getMallID(), request.getStatus(), request.getName(), request.getMobile(),
                   request.getNickName(), request.getStartTime(), request.getEndTime(),
                   request.getPageIndex(), request.getPageSize());
        
        // 1. 构建查询条件
        Criteria criteria = Criteria.where("Mallid").is(request.getMallID());
        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
            logger.debug("添加状态筛选条件：status={}", request.getStatus());
        }
        
        // 添加姓名精确查询（禁止使用模糊查询）
        if (StringUtils.isNotBlank(request.getName())) {
            criteria.and("UserName").is(request.getName());
            logger.debug("添加姓名筛选条件：name={}", request.getName());
        }
        
        // 添加手机号精确查询（禁止使用模糊查询）
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("Mobile").is(request.getMobile());
            logger.debug("添加手机号筛选条件：mobile={}", request.getMobile());
        }
        
        // 添加时间范围筛选
        if (request.getStartTime() != null || request.getEndTime() != null) {
            Criteria timeCriteria = Criteria.where("ApplyTime");
            if (request.getStartTime() != null) {
                timeCriteria.gte(request.getStartTime());
                logger.debug("添加开始时间筛选条件：startTime={}", request.getStartTime());
            }
            if (request.getEndTime() != null) {
                timeCriteria.lte(request.getEndTime());
                logger.debug("添加结束时间筛选条件：endTime={}", request.getEndTime());
            }
            criteria.andOperator(timeCriteria);
        }
        
        // 如果没有指定时间范围，默认查询最近2个月的数据
        if (request.getStartTime() == null && request.getEndTime() == null) {
            LocalDateTime defaultStartTime = LocalDateTime.now().minusMonths(2);
            criteria.and("ApplyTime").gte(defaultStartTime);
            logger.debug("添加默认时间筛选条件：startTime={}", defaultStartTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        }
        
        // 2. 分页查询
        Pager<HangtiankejHotelCertification> pager = hotelCertificationRepository.getPage(
                request.getPageIndex(), request.getPageSize(), criteria, HangtiankejHotelCertification.class);
        
        // 3. 转换响应数据
        List<HangtiankejHotelCertAuditResponse> responseList = new ArrayList<>();
        if (pager != null && pager.getData() != null && !pager.getData().isEmpty()) {
            responseList = pager.getData().stream().map(cert -> {
                HangtiankejHotelCertAuditResponse response = new HangtiankejHotelCertAuditResponse();
                response.setCertId(cert.getId());
                response.setUserId(cert.getUserId());
                response.setUserName(cert.getUserName());
                response.setMobile(cert.getMobile());
                response.setStatus(cert.getStatus());
                response.setApplyTime(cert.getApplyTime() != null
                    ? cert.getApplyTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))
                    : null);
                response.setAuditTime(cert.getAuditTime() != null
                    ? cert.getAuditTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))
                    : null);
                response.setAuditRemark(cert.getAuditRemark());
                return response;
            }).collect(Collectors.toList());
        }
        
        // 4. 构建分页响应
        return new Pager<>(request.getPageIndex(), request.getPageSize(),
                pager != null ? pager.getTotalCount() : 0, responseList);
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
        try {
            ChangetagModel model = new ChangetagModel();
            model.setMallId(mallId);
            model.setUserId(userId);
            model.setTagGroup("聚梦天地");
            model.setTagName(tagType.getValue());
          
            
            List<ChangetagModel> list = new ArrayList<>();
            list.add(model);
            biClient.UserTag_Import(list);
        } catch (Exception e) {
            // 打标签失败不影响主流程，只记录日志
            e.printStackTrace();
        }
    }

    /**
     * 查询写字楼认证结果列表
     * @param request 列表查询请求
     * @return 认证列表
     */
    public Pager<HangtiankejOfficeCertListResponse> officeCertList(HangtiankejOfficeCertListRequest request) {
        
        logger.info("开始查询写字楼认证结果列表，请求参数：mallId={}, name={}, mobile={}, nickName={}, startTime={}, endTime={}, pageIndex={}, pageSize={}",
                   request.getMallID(), request.getName(), request.getMobile(),
                   request.getNickName(), request.getStartTime(), request.getEndTime(),
                   request.getPageIndex(), request.getPageSize());
        
        // 1. 构建查询条件 - 写字楼不需要审核状态筛选
        Criteria criteria = Criteria.where("Mallid").is(request.getMallID());
        
        // 添加姓名精确查询（禁止使用模糊查询）
        if (StringUtils.isNotBlank(request.getName())) {
            criteria.and("UserName").is(request.getName());
            logger.debug("添加姓名筛选条件：name={}", request.getName());
        }
        
        // 添加手机号精确查询（禁止使用模糊查询）
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("Mobile").is(request.getMobile());
            logger.debug("添加手机号筛选条件：mobile={}", request.getMobile());
        }
        
        // 添加时间范围筛选
        if (request.getStartTime() != null || request.getEndTime() != null) {
            Criteria timeCriteria = Criteria.where("ApplyTime");
            if (request.getStartTime() != null) {
                timeCriteria.gte(request.getStartTime());
                logger.debug("添加开始时间筛选条件：startTime={}", request.getStartTime());
            }
            if (request.getEndTime() != null) {
                timeCriteria.lte(request.getEndTime());
                logger.debug("添加结束时间筛选条件：endTime={}", request.getEndTime());
            }
            criteria.andOperator(timeCriteria);
        }
        
        // 如果没有指定时间范围，默认查询最近2个月的数据
        if (request.getStartTime() == null && request.getEndTime() == null) {
            LocalDateTime defaultStartTime = LocalDateTime.now().minusMonths(2);
            criteria.and("ApplyTime").gte(defaultStartTime);
            logger.debug("添加默认时间筛选条件：startTime={}", defaultStartTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        }
        
        // 2. 分页查询
        Pager<HangtiankejOfficeCertification> pager = officeCertificationRepository.getPage(
                request.getPageIndex(), request.getPageSize(), criteria, HangtiankejOfficeCertification.class);
        
        // 3. 转换响应数据
        List<HangtiankejOfficeCertListResponse> responseList = new ArrayList<>();
        if (pager != null && pager.getData() != null && !pager.getData().isEmpty()) {
            responseList = pager.getData().stream().map(cert -> {
                HangtiankejOfficeCertListResponse response = new HangtiankejOfficeCertListResponse();
                response.setCertId(cert.getId());
                response.setUserId(cert.getUserId());
                response.setUserName(cert.getUserName());
                response.setMobile(cert.getMobile());
                response.setStatus(cert.getStatus());
                response.setApplyTime(cert.getApplyTime() != null
                    ? cert.getApplyTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))
                    : null);
                response.setAuditTime(cert.getAuditTime() != null
                    ? cert.getAuditTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))
                    : null);
                response.setAuditRemark(cert.getAuditRemark());
                return response;
            }).collect(Collectors.toList());
        }
        
        // 4. 构建分页响应
        return new Pager<>(request.getPageIndex(), request.getPageSize(),
                pager != null ? pager.getTotalCount() : 0, responseList);
    }

    /**
     * 删除认证
     * @param request 删除认证请求
     * @return 删除结果
     */
    public Boolean deleteCertification(HangtiankejCertDeleteRequest request) {
        logger.info("开始删除认证，userId={}, mallId={}, type={}, id={}",
                   request.getUserId(), request.getMallID(), request.getType(), request.getId());
        
        // 1. 验证参数
        if (request.getType() == null) {
            throw new BizException(0, "认证类型不能为空");
        }
        
        Long mallId = request.getMallID();
        Integer type = request.getType();
        String id = request.getId();
        
        // 2. 根据认证类型处理
        if (HangtiankejCertTypeEnum.HOTEL.getCode().equals(type)) {
            // 酒店认证：必须有记录ID
            if (id == null) {
                throw new BizException(0, "认证记录ID不能为空");
            }
            
            HangtiankejHotelCertification certification = null;
            try {
                long certId = Long.parseLong(id);
                certification = hotelCertificationRepository.queryById(certId);
                logger.info("根据记录ID查询酒店认证，id={}, 查询结果={}", id, certification != null ? "存在" : "不存在");
            } catch (NumberFormatException e) {
                logger.warn("酒店认证ID格式错误，id={}", id);
                throw new BizException(0, "认证ID格式错误");
            }
            
            if (certification != null) {
                // 从认证记录中获取userId
                Long userId = certification.getUserId();
                
                // 更新状态为待认证
                HangtiankejHotelCertification updateCert = certification.CreateEntity();
                defaualVal(updateCert, request);
                updateCert.setStatus(HangtiankejCertStatusEnum.NOT_CERTIFIED.getCode());
                updateCert.setAuditRemark("管理员删除认证，状态重置为待认证");
                updateCert.setAuditorId(request.getOperatorId());
                updateCert.setAuditTime(LocalDateTime.now());
                
                hotelCertificationRepository.updateById(updateCert);
                logger.info("酒店认证状态已更新为待认证，certId={}, userId={}", certification.getId(), userId);
                
                // 删除用户标签
                try {
                    deleteTagFromMember(userId, mallId, HangtiankejTagTypeEnum.HOTEL);
                    logger.info("酒店认证标签已删除，userId={}, mallId={}", userId, mallId);
                } catch (Exception e) {
                    logger.warn("删除酒店认证标签失败，userId={}, mallId={}, error={}", userId, mallId, e.getMessage(), e);
                }
            } else {
                logger.warn("未找到酒店认证记录，id={}", id);
                throw new BizException(0, "认证记录不存在");
            }
            
        } else if (HangtiankejCertTypeEnum.OFFICE.getCode().equals(type)) {
            // 写字楼认证：必须有记录ID
            if (id == null) {
                throw new BizException(0, "认证记录ID不能为空");
            }
            
            HangtiankejOfficeCertification certification = null;
            try {
                long certId = Long.parseLong(id);
                certification = officeCertificationRepository.queryById(certId);
                logger.info("根据记录ID查询写字楼认证，id={}, 查询结果={}", id, certification != null ? "存在" : "不存在");
            } catch (NumberFormatException e) {
                logger.warn("写字楼认证ID格式错误，id={}", id);
                throw new BizException(0, "认证ID格式错误");
            }
            
            if (certification != null) {
                // 从认证记录中获取userId
                Long userId = certification.getUserId();
                
                // 更新状态为待认证
                HangtiankejOfficeCertification updateCert = certification.CreateEntity();
                defaualVal(updateCert, request);
                updateCert.setStatus(HangtiankejCertStatusEnum.NOT_CERTIFIED.getCode());
                updateCert.setAuditRemark("管理员删除认证，状态重置为待认证");
                updateCert.setAuditorId(request.getOperatorId());
                updateCert.setAuditTime(LocalDateTime.now());
                
                officeCertificationRepository.updateById(updateCert);
                logger.info("写字楼认证状态已更新为待认证，certId={}, userId={}", certification.getId(), userId);
                
                // 删除用户标签
                try {
                    deleteTagFromMember(userId, mallId, HangtiankejTagTypeEnum.OFFICE);
                    logger.info("写字楼认证标签已删除，userId={}, mallId={}", userId, mallId);
                } catch (Exception e) {
                    logger.warn("删除写字楼认证标签失败，userId={}, mallId={}, error={}", userId, mallId, e.getMessage(), e);
                }
            } else {
                logger.warn("未找到写字楼认证记录，id={}", id);
                throw new BizException(0, "认证记录不存在");
            }
        } else {
            throw new BizException(0, "认证类型参数错误");
        }
        
        logger.info("删除认证完成，mallId={}, type={}, id={}", mallId, type, id);
        return true;
    }

    /**
     * 调用标签服务删除用户标签
     * @param userId 用户ID
     * @param mallId 商场ID
     * @param tagType 标签类型
     */
    private void deleteTagFromMember(Long userId, Long mallId, HangtiankejTagTypeEnum tagType) {
        try {
            ChangetagModel model = new ChangetagModel();
            model.setMallId(mallId);
            model.setUserId(userId);
            model.setTagGroup("聚梦天地");
            model.setTagName(tagType.getValue());
            
            List<ChangetagModel> list = new ArrayList<>();
            list.add(model);
            biClient.UserTag_Delete(list);
        } catch (Exception e) {
            logger.warn("删除标签失败: userId={}, mallId={}, tagType={}", userId, mallId, tagType, e);
            // 删除标签失败不影响主流程，只记录日志
        }
    }

    @Override
    public Boolean result(HangtiankejHotelCertAuditRequest request) {
        return hotelCertAudit(request);
    }
}