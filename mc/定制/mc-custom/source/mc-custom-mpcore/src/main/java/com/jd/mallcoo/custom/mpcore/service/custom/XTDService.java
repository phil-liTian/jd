package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.support.ExcelTypeEnum;
import com.alibaba.fastjson.JSONArray;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.enums.CardVoucherType;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.xinghe.BindSourceEnum;
import com.jd.mallcoo.custom.common.enums.xtd.ProcessingStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.dto.xtd.MemberHjProjectDto;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.*;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.bindCar.BindCarDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.bindCar.XTDBindCarSettingDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.employee.EmployeeDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.employee.EmployeeExcelDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.employee.EmployeeReceiveCouponRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.*;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.ShopInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.SaveXTDContentConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.XTDContentConfigListRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.bindCar.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.employee.EmployeePageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.employee.EmployeeReceiveCouponRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.employee.ImportEmployeeRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.hj.HJAuditRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.hj.UpdateAuditRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportBrandBannerImagesRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportCateringTagsRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportRecommendDishesRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportShopExtraFieldRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ShopExtraFieldPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.UpdateShopExtraFieldRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ShopCategoryPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.UpdateShopCategoryRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportShopCategoryValueServicesRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.shop.ShopCategoryDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.shop.ShopCategoryValueServicesExcelDto;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopCategory;
import com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.article.ArticleClient;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleSubCategoryRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.shop.ShopExtraFieldDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.shop.ShopExtraFieldExcelDto;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetCouponRuleListParam;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetPutListByIDsParam;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.PutInCouponEntity;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.PutInCouponsParam;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomV3Client;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.customv3.xtd.ModifyGreenIntegralRequest;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMcAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetBatchShopsRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallCateListRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.park.ParkClient;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig.XTDContentConfigRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDServiceConfig;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.bindcar.XTDBindCarRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.bindcar.XTDBindCarSettingRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.employee.EmployeeReceiveCouponRecordRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.employee.EmployeeRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.styleinvitenew.InviteNewActivityCouponRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.styleinvitenew.InviteNewActivityRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.styleinvitenew.InviteNewConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.styleinvitenew.InviteNewRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ImageTextInfo;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDRelegationDetailed;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDRelegationRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDUpdateCardLevelRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.bindcar.XTDBindCar;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.bindcar.XTDBindCarSetting;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.employee.Employee;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.RecommendDish;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRule;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.exchangePoints.XTDExchangePointsRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.exchangePoints.UpdateXTDExchangeRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.exchangePoints.XTDExchangeRecordRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.custom.mp.contract.request.common.UpdateCustomComponentRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.common.CustomComponentRepository;
import com.jd.mallcoo.custom.pojo.mongo.common.CustomComponent;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.io.FilenameUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.util.Pair;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.InputStream;
import java.net.URL;
import java.nio.file.Files;
import java.time.LocalDateTime;
import java.util.*;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * 新天地Service
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
@Service
public class XTDService extends ServiceBase {
    @Autowired
    private XTDRelegationDetailedRepository xtdRelegationDetailedRepository;
    @Autowired
    private XTDRelegationRecordRepository xtdRelegationRecordRepository;
    @Autowired
    private XTDBindCarRepository xtdBindCarRepository;
    @Autowired
    private ClientUser clientuser;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private XTDUpdateCardLevelRecordRepository xtdUpdateCardLevelRecordRepository;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private GreenMemberQuestRepository greenMemberQuestRepository;
    @Autowired
    private GreenMemberQuestRecordRepository greenMemberQuestRecordRepository;

    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @Autowired
    private ParkClient parkClient;

    @Autowired
    private XTDServiceConfigRepository xtdServiceConfigRepository;

    /**
     * OSS 上传服务地址（从配置读取，与 CommonUploadUtil 中保持一致）
     */
    @Value("${upload.service.url}")
    private String uploadServiceUrl;


    /**
     * 获取保级明细
     *
     * @param request
     * @return
     */
    public BizResult<Pager<RelegationDetailedDto>> getRelegationDetailed(RelegationDetailedRequest request) {
        var res = xtdRelegationDetailedRepository.getRelegationDetailedPageList(request);
        return new BizResult<>(res);
    }

    /**
     * 获取保级记录
     *
     * @return
     */
    public BizResult<Pager<RelegationRecordDto>> getRelegationRecord(RelegationRecordRequest request) {
        var res = xtdRelegationRecordRepository.getRelegationRecordPageList(request);
        return new BizResult<>(res);
    }

    /**
     * 提交保级记录
     *
     * @param request
     * @return
     */
    public BizResult addRelegationRecord(AddRelegationRecordRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var xtdRelegationRecord = new XTDRelegationRecord();
        xtdRelegationRecord.setMallid(request.getMallId());
        xtdRelegationRecord.setCreateTime(LocalDateTime.now());
        xtdRelegationRecord.setCreator(currentUser.getName());
        xtdRelegationRecord.setCreatorId(currentUser.getId());
        xtdRelegationRecord.setUpdateTime(LocalDateTime.now());
        xtdRelegationRecord.setUpdator(currentUser.getName());
        xtdRelegationRecord.setUpdatorId(currentUser.getId());
        xtdRelegationRecord.setFileName(request.getFileName());
        xtdRelegationRecord.setFileUrl(request.getFileUrl());
        xtdRelegationRecord.setProcessingStatus(ProcessingStatusEnum.UNENFORCED.getCode());
        xtdRelegationRecord.setIsDel(false);
        xtdRelegationRecord.setType(1);
        xtdRelegationRecord.setLogs(new ArrayList<>() {{
            add(new OperateLog(currentUser.getId(), currentUser.getName(), LocalDateTime.now(), "添加保级记录"));
        }});
        xtdRelegationRecordRepository.saveEntity(xtdRelegationRecord);
        return new BizResult();
    }


    public BizResult submitApprovalVoucher(SubmitApprovalVoucherRequest request) {
        if (request.getRecordId() <= 0) {
            return new BizResult(0, "记录ID异常");
        }
        if (StringUtils.isEmpty(request.getApprovalFileName())) {
            return new BizResult(0, "文件名称不能为空");
        }
        if (StringUtils.isEmpty(request.getApprovalFileUrl())) {
            return new BizResult(0, "文件路径不能为空");
        }
        var result = xtdRelegationRecordRepository.UpdateApprovalVoucher(request.getRecordId(), request.getApprovalFileUrl(), request.getApprovalFileName());
        if (result) {
            return new BizResult();
        } else {
            return new BizResult(0, "上传凭证失败");
        }
    }

    /**
     * 执行保级
     *
     * @param request
     * @return
     */
    public BizResult executeRelegation(IdRequest request) {
        var entity = xtdRelegationRecordRepository.getRelegationRecord(request.getId());
        if (entity.getProcessingStatus() != ProcessingStatusEnum.UNENFORCED.getCode()) {
            return new BizResult(0, "该任务已执行");
        }
        if (xtdRelegationRecordRepository.IsExecuting(request.getMallID(), 1)) {
            return new BizResult(0, "已有正在执行的任务，请稍后重试");
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var result = xtdRelegationRecordRepository
                .updateStatus(request.getId(), ProcessingStatusEnum.EXECUTING.getCode(),
                        new OperateLog(currentUser.getId(), currentUser.getName(), LocalDateTime.now(), "开始执行"),
                        null, null
                );
        if (result) {
            asyncService.asyncDo(() -> {
                relegation(request.getId());
            });
            return new BizResult();
        } else {
            return new BizResult(0, "执行失败");
        }
    }

    @Async
    public void relegation(long id) {
        XTDRelegationRecord xtdRelegationRecord = xtdRelegationRecordRepository.getRelegationRecord(id);
        ;
        if (xtdRelegationRecord == null) {
            return;
        }
        //region 下载
        try {
            FileUtil.downloadHttpUrl(xtdRelegationRecord.getFileUrl(), "xtdRelegationTemp".concat(String.valueOf(xtdRelegationRecord.getMallid())), xtdRelegationRecord.getFileName());
        } catch (Exception ex) {
            xtdRelegationRecordRepository
                    .updateStatus(id, ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "执行失败：".concat(ex.getMessage())),
                            null, null
                    );
            return;
        }
        //endregion
        List<Object> data = null;
        //region 读取文件
        try {
            data = ExcelUtil.excelToObject(FileUtil.dirFilePath + "/xtdRelegationTemp".concat(String.valueOf(xtdRelegationRecord.getMallid())) + "/" + xtdRelegationRecord.getFileName(), null, 1, RelegationDetailsExcelDto.class);
        } catch (Exception ex) {
            xtdRelegationRecordRepository
                    .updateStatus(id, ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "读取表格数据失败：".concat(ex.getMessage())),
                            null, null
                    );
            return;
        } finally {
            //region 删除文件
            try {
                FileUtil.deleteDir(new File(FileUtil.dirFilePath + "/xtdRelegationTemp".concat(String.valueOf(xtdRelegationRecord.getMallid()))));
            } catch (Exception ex) {

            }
            //endregion
        }
        //endregion
        if (CollectionUtils.isEmpty(data)) {
            xtdRelegationRecordRepository
                    .updateStatus(id, ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "读取表格数据：".concat("未读取到可用数据")),
                            null, null
                    );
            return;
        }
        long count = data.size();
        long successCount = 0L;
        for (var item : data) {
            RelegationDetailsExcelDto relegationDetailsItem = (RelegationDetailsExcelDto) item;
            if (StringUtils.isEmpty(relegationDetailsItem.getMobile())) {
                count--;
                continue;
            }
            XTDRelegationDetailed detail = new XTDRelegationDetailed();
            detail.setMallid(xtdRelegationRecord.getMallid());
            detail.setMobile(relegationDetailsItem.getMobile());
            detail.setFileName(xtdRelegationRecord.getFileName());
            detail.setRecordId(xtdRelegationRecord.getId());
            detail.setCreateTime(LocalDateTime.now());
            detail.setCreator(xtdRelegationRecord.getUpdator());
            detail.setCreatorId(xtdRelegationRecord.getUpdatorId());
            detail.setUpdateTime(LocalDateTime.now());
            detail.setUpdator(xtdRelegationRecord.getUpdator());
            detail.setUpdatorId(xtdRelegationRecord.getUpdatorId());
            XTDRelegationDetailed finalDetail = detail;
            detail.setLogs(new ArrayList<>() {{
                add(new OperateLog(
                        finalDetail.getUpdatorId(),
                        finalDetail.getUpdator(),
                        LocalDateTime.now(),
                        "开始添加保级记录"));
            }});
            detail = xtdRelegationDetailedRepository.saveEntity(detail);
            try {
                //region 查询用户信息
                var user = clientuser.getUser(new GetUserRequest(xtdRelegationRecord.getMallid(), relegationDetailsItem.getMobile()));
                //endregion
                //表示成功
                if (user.getCode() == 1) {
                    var userId = user.getData().getId();
                    xtdRelegationDetailedRepository.addLog(detail.getId(),
                            new OperateLog(0, "System", LocalDateTime.now(), "获取用户ID成功:".concat(String.valueOf(userId))));
                    //region 添加保级记录
                    var addProtectionRecordRes = clientuser.addProtectionRecord(new AddProtectionRecordRequest(detail.getMallid(), userId));
                    if (addProtectionRecordRes.getCode() == 1) {
                        successCount++;
                        xtdRelegationDetailedRepository.updateResult(
                                detail.getId(),
                                true,
                                "添加保级记录成功",
                                new OperateLog(0, "System", LocalDateTime.now(), "添加保级记录成功"));
                    } else {
                        xtdRelegationDetailedRepository.updateResult(
                                detail.getId(),
                                false,
                                "添加保级记录失败".concat(addProtectionRecordRes.getMessage()),
                                new OperateLog(0, "System", LocalDateTime.now(), "添加保级记录失败:".concat(addProtectionRecordRes.getMessage())));
                    }
                    //endregion
                } else {
                    xtdRelegationDetailedRepository.updateResult(
                            detail.getId(),
                            false,
                            "获取用户信息失败".concat(user.getMessage()),
                            new OperateLog(0, "System", LocalDateTime.now(), "获取用户信息失败:".concat(user.getMessage())));
                }
            } catch (Exception ex) {
                xtdRelegationDetailedRepository.updateResult(
                        detail.getId(),
                        false,
                        "添加保级记录失败".concat(ex.getMessage()),
                        new OperateLog(0, "System", LocalDateTime.now(), "添加保级记录失败:".concat(ex.getMessage())));
            }
            //endregion
        }
        xtdRelegationRecordRepository
                .updateStatus(id, ProcessingStatusEnum.EXE_SUCCESS.getCode(),
                        new OperateLog(0, "System", LocalDateTime.now(), "执行完成"),
                        count, successCount
                );
    }


    /**
     * 获取保级记录日志
     *
     * @param request
     * @return
     */
    public BizResult<List<OperateLogDto>> getRelegationRecordLogs(IdRequest request) {
        XTDRelegationRecord xtdRelegationRecord = xtdRelegationRecordRepository.getRelegationRecord(request.getId());
        ;
        if (xtdRelegationRecord == null) {
            return new BizResult<>(0, "未查询到保级记录");
        }
        return new BizResult<>(ModelConverterUtil.toVos(xtdRelegationRecord.getLogs(), OperateLogDto.class));
    }

    /**
     * 调整会员卡等级
     *
     * @param request
     * @return
     */
    public BizResult updateMemberCardLevel(UpdateMemberCardLevelRequest request) {
        //region 判断参数
        if (StringUtils.isEmpty(request.getMobile())) {
            return new BizResult(0, "参数异常");
        }
        //endregion
        //region 初始化数据
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        XTDUpdateCardLevelRecord record = new XTDUpdateCardLevelRecord();
        record.setMallid(request.getMallID());
        record.setMobile(request.getMobile());
        record.setCardTypeIdAfter(request.getMemberCardConfigId());
        record.setTagId(request.getTagId());
        record.setIsDel(false);
        record.setCreator(currentUser.getName());
        record.setCreatorId(currentUser.getId());
        record.setUpdator(currentUser.getName());
        record.setUpdatorId(currentUser.getId());
        //endregion
        return updateMemberCardLevel(record);
    }

    /**
     * 调整会员卡等级
     *
     * @param record
     * @return
     */
    public BizResult updateMemberCardLevel(XTDUpdateCardLevelRecord record) {
        //region 初始化数据
        record.setCreateTime(LocalDateTime.now());
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(record.getCreator());
        record.setUpdatorId(record.getCreatorId());
        record.setIsDel(false);
        record.setUpdateCardLevel(false);
        record.setAddTag(false);
        OperateLog log = new OperateLog(record.getCreatorId(), record.getCreator(), LocalDateTime.now(), "开始执行");
        record.setLogs(new ArrayList<>() {
            {
                add(log);
            }
        });
        record = xtdUpdateCardLevelRecordRepository.saveEntity(record);
        //endregion
        try {
            //region 判断卡级是否正确
            if (record.getCardTypeIdAfter() != null) {
                var mallCardRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(record.getMallid()));
                if (mallCardRes.getCode() != 1) {
                    xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取商场卡配置失败：".concat(mallCardRes.getMessage())));
                    return new BizResult(mallCardRes.getCode(), mallCardRes.getMessage());
                }
                if (CollectionUtils.isEmpty(mallCardRes.getData())) {
                    xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取商场卡配置失败：".concat("未查到商场卡级配置")));
                    return new BizResult(0, "未查到商场卡级配置");
                }
                var cardTypeId = record.getCardTypeIdAfter();
                var cardConfig = mallCardRes.getData().stream().filter(item -> item.getId() == cardTypeId).findFirst().orElse(null);
                if (cardConfig == null) {
                    xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取商场卡配置失败：卡等级匹配失败=》".concat(JSONArray.toJSON(mallCardRes.getData()).toString())));
                    return new BizResult(0, "该商场不存在卡等级ID为【".concat(record.getCardTypeIdAfter().toString()).concat("】卡级"));
                }
                xtdUpdateCardLevelRecordRepository.updateCard(record.getId(), cardConfig.getTitle(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取会员卡配置成功:卡等级名称为".concat(cardConfig.getTitle())));
            }
            //endregion
            //region 获取会员标签
            if (record.getTagId() != null) {
                var mallTagRes = clientuser.getMemberTagList(new GetMemberTagListRequest(record.getMallid()));
                if (mallTagRes.getCode() != 1) {
                    xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取商场会员标签配置失败：".concat(mallTagRes.getMessage())));
                    return new BizResult(mallTagRes.getCode(), mallTagRes.getMessage());
                }
                if (CollectionUtils.isEmpty(mallTagRes.getData())) {
                    xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取商场会员标签配置失败：".concat("未查到会员标签配置")));
                    return new BizResult(0, "未查到会员标签配置");
                }
                var tagId = record.getTagId();
                var tagConfig = mallTagRes.getData().stream().filter(item -> item.getId() == tagId).findFirst().orElse(null);
                if (tagConfig == null) {
                    xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取商场会员标签配置失败：会员标签匹配失败=》".concat(JSONArray.toJSON(mallTagRes.getData()).toString())));
                    return new BizResult(0, "该商场不存在会员标签ID为【".concat(record.getTagId().toString()).concat("】标签"));
                }
                xtdUpdateCardLevelRecordRepository.updateTag(record.getId(), tagConfig.getTagName(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取商场会员标签配置成功:标签名称为".concat(tagConfig.getTagName())));
            }
            //endregion
            //region 获取会员信息
            var cardRes = clientuser.getMallCard(new GetMallCardRequest(record.getMallid(), 0, "", record.getMobile()));
            if (cardRes.getCode() != 1) {
                xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取会员信息失败：".concat(cardRes.getMessage())));
                return new BizResult(cardRes.getCode(), cardRes.getMessage());
            }
            xtdUpdateCardLevelRecordRepository.updateCardBefore(record.getId(), cardRes.getData().getUID(), cardRes.getData().getCardNo(), cardRes.getData().getCardTypeID(), cardRes.getData().getCardTitle(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取会员信息成功"));
            //endregion
            //region 判断
            if (record.getCardTypeIdAfter() == null || record.getTagId() == null) {
                xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "数据异常：".concat("卡级ID【" + record.getCardTypeIdAfter() + "】和标签ID【" + record.getTagId() + "】都不能为空")));
                return new BizResult(0, "卡级ID【" + record.getCardTypeIdAfter() + "】和标签ID【" + record.getTagId() + "】都不能为空");
            }
            //endregion
            //region 调整卡级
            if (record.getCardTypeIdAfter() != null) {
                if (record.getCardTypeIdAfter().equals(cardRes.getData().getCardTypeID())) {
                    xtdUpdateCardLevelRecordRepository.updateStatus(record.getId(), true, null, new OperateLog(0, "系统功能", LocalDateTime.now(), "调整会员卡级成功：".concat("当前卡级与被调整卡级相同")));
                } else {
                    UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                    updateMallCardRequest.setMallId(record.getMallid());
                    updateMallCardRequest.setuId(cardRes.getData().getUID());
                    Map<String, String> map = new HashMap<>();
                    map.put("MemberCardConfigID", record.getCardTypeIdAfter().toString());
                    map.put("GraderecordRemark", "定制功能：手动调整卡级");
                    updateMallCardRequest.setUpdateDic(map);
                    var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
                    if (updateCardRes.getCode() != 1) {
                        xtdUpdateCardLevelRecordRepository.updateStatus(record.getId(), false, null, new OperateLog(0, "系统功能", LocalDateTime.now(), "调整会员卡级失败：".concat(updateCardRes.getMessage())));
                        return new BizResult(updateCardRes.getCode(), updateCardRes.getMessage());
                    }
                    xtdUpdateCardLevelRecordRepository.updateStatus(record.getId(), true, null, new OperateLog(0, "系统功能", LocalDateTime.now(), "调整卡级成功"));
                }
            } else {
                xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "未配置调整的会员卡卡级"));
                return new BizResult(0, "未配置调整的会员卡卡级");
            }
            //endregion
            //region 打标签
            if (record.getTagId() != null) {
                AddMemberTagRequest addMemberTagRequest = new AddMemberTagRequest();
                addMemberTagRequest.setMallID(record.getMallid());
                addMemberTagRequest.setMobile(record.getMobile());
                var tagId = record.getTagId();
                List<Long> tagIds = new ArrayList<>() {
                    {
                        add(tagId);
                    }
                };
                addMemberTagRequest.setMemberTagIDList(tagIds);
                var addTagRes = clientuser.addMemberTag(addMemberTagRequest);
                if (addTagRes.getCode() != 1) {
                    xtdUpdateCardLevelRecordRepository.updateStatus(record.getId(), null, false, new OperateLog(0, "系统功能", LocalDateTime.now(), "打标签失败：".concat(addTagRes.getMessage())));
                    return new BizResult(addTagRes.getCode(), "调整会员卡级成功;打标签失败：".concat(addTagRes.getMessage()));
                } else {
                    xtdUpdateCardLevelRecordRepository.updateStatus(record.getId(), null, true, new OperateLog(0, "系统功能", LocalDateTime.now(), "打标签成功"));
                }

            } else {
                xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "未配置会员标签"));
                return new BizResult(0, "未配置会员标签");
            }
            //endregion
        } catch (Exception ex) {
            xtdUpdateCardLevelRecordRepository.updateLog(record.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "执行异常并中断：".concat(ex.getMessage())));
            return new BizResult(0, "执行异常并中断");
        }
        return new BizResult();
    }

    /**
     * 获取保级记录日志
     *
     * @param request
     * @return
     */
    public BizResult<List<OperateLogDto>> getUpdateCardLevelRecordLogs(IdRequest request) {
        var record = xtdUpdateCardLevelRecordRepository.getUpdateCardLevelRecord(request.getId());
        ;
        if (record == null) {
            return new BizResult<>(0, "未查询到调整卡级记录");
        }
        return new BizResult<>(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class));
    }

    /**
     * 获取调整卡级的记录
     *
     * @param request
     * @return
     */
    public BizResult<Pager<UpdateCardLevelRecordDto>> getUpdateCardLevelRecord(@RequestBody UpdateCardLevelRecordPageRequest request) {
        return new BizResult<>(xtdUpdateCardLevelRecordRepository.getUpdateCardLevelRecordPageList(request));
    }

    /**
     * 批量调整卡级记录
     *
     * @param request
     * @return
     */
    public BizResult batchUpdateMemberCardLevel(BatchUpdateMemberCardLevelRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var xtdRelegationRecord = new XTDRelegationRecord();
        xtdRelegationRecord.setMallid(request.getMallId());
        xtdRelegationRecord.setCreateTime(LocalDateTime.now());
        xtdRelegationRecord.setCreator(currentUser.getName());
        xtdRelegationRecord.setCreatorId(currentUser.getId());
        xtdRelegationRecord.setUpdateTime(LocalDateTime.now());
        xtdRelegationRecord.setUpdator(currentUser.getName());
        xtdRelegationRecord.setUpdatorId(currentUser.getId());
        xtdRelegationRecord.setFileName(request.getFileName());
        xtdRelegationRecord.setFileUrl(request.getFileUrl());
        xtdRelegationRecord.setProcessingStatus(ProcessingStatusEnum.UNENFORCED.getCode());
        xtdRelegationRecord.setIsDel(false);
        xtdRelegationRecord.setType(2);
        xtdRelegationRecord.setLogs(new ArrayList<>() {{
            add(new OperateLog(currentUser.getId(), currentUser.getName(), LocalDateTime.now(), "添加调整卡级记录"));
        }});
        xtdRelegationRecordRepository.saveEntity(xtdRelegationRecord);
        return new BizResult();
    }

    /**
     * 执行批量调整卡级
     *
     * @param request
     * @return
     */
    public BizResult executeBatchUpdateMemberCardLevel(IdRequest request) {
        var entity = xtdRelegationRecordRepository.getRelegationRecord(request.getId());
        if (entity.getProcessingStatus() != ProcessingStatusEnum.UNENFORCED.getCode()) {
            return new BizResult(0, "该任务已执行");
        }
        if (xtdRelegationRecordRepository.IsExecuting(request.getMallID(), 2)) {
            return new BizResult(0, "已有正在执行的任务，请稍后重试");
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var result = xtdRelegationRecordRepository
                .updateStatus(request.getId(), ProcessingStatusEnum.EXECUTING.getCode(),
                        new OperateLog(currentUser.getId(), currentUser.getName(),
                                LocalDateTime.now(), "开始执行"),
                        null, null
                );
        if (result) {
            asyncService.asyncDo(() -> {
                batchUpdateMemberCardLevel(request.getId());
            });
            return new BizResult();
        } else {
            return new BizResult(0, "执行失败");
        }
    }

    @Async
    public void batchUpdateMemberCardLevel(long id) {
        XTDRelegationRecord xtdRelegationRecord = xtdRelegationRecordRepository.getRelegationRecord(id);
        ;
        if (xtdRelegationRecord == null) {
            return;
        }
        //region 下载
        try {
            FileUtil.downloadHttpUrl(xtdRelegationRecord.getFileUrl(), "xtdBatchUpdateMemberCardLevelTemp".concat(String.valueOf(xtdRelegationRecord.getMallid())), xtdRelegationRecord.getFileName());
        } catch (Exception ex) {
            xtdRelegationRecordRepository
                    .updateStatus(id, ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "执行失败：".concat(ex.getMessage())),
                            null, null
                    );
            return;
        }
        //endregion
        List<Object> data = null;
        //region 读取文件
        try {
            data = ExcelUtil.excelToObject(FileUtil.dirFilePath + "/xtdBatchUpdateMemberCardLevelTemp".concat(String.valueOf(xtdRelegationRecord.getMallid())) + "/" + xtdRelegationRecord.getFileName(), null, 1, BatchUpdateMemberCardLevelExcelDto.class);
        } catch (Exception ex) {
            xtdRelegationRecordRepository
                    .updateStatus(id, ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "读取表格数据失败：".concat(ex.getMessage())),
                            null, null
                    );
            return;
        } finally {
            //region 删除文件
            try {
                FileUtil.deleteDir(new File(FileUtil.dirFilePath + "/xtdBatchUpdateMemberCardLevelTemp".concat(String.valueOf(xtdRelegationRecord.getMallid()))));
            } catch (Exception ex) {

            }
            //endregion
        }
        //endregion
        if (CollectionUtils.isEmpty(data)) {
            xtdRelegationRecordRepository
                    .updateStatus(id, ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "读取表格数据：".concat("未读取到可用数据")),
                            null, null
                    );
            return;
        }
        long count = data.size();
        long successCount = 0L;
        for (var item : data) {
            BatchUpdateMemberCardLevelExcelDto updateCardLevelRecordItem = (BatchUpdateMemberCardLevelExcelDto) item;
            if (StringUtils.isEmpty(updateCardLevelRecordItem.getMobile())) {
                count--;
                continue;
            }
            XTDUpdateCardLevelRecord detail = new XTDUpdateCardLevelRecord();
            detail.setMallid(xtdRelegationRecord.getMallid());
            detail.setMobile(updateCardLevelRecordItem.getMobile());
            detail.setIsDel(false);
            detail.setRecordId(xtdRelegationRecord.getId());
            detail.setCreator(xtdRelegationRecord.getUpdator());
            detail.setCreatorId(xtdRelegationRecord.getUpdatorId());
            detail.setUpdator(xtdRelegationRecord.getUpdator());
            detail.setUpdatorId(xtdRelegationRecord.getUpdatorId());
            try {
                detail.setCardTypeIdAfter(
                        StringUtils.isNotEmpty(updateCardLevelRecordItem.getMemberCardConfigId())
                                ? Integer.parseInt(updateCardLevelRecordItem.getMemberCardConfigId()) : null
                );
                detail.setTagId(StringUtils.isNotEmpty(updateCardLevelRecordItem.getTagId())
                        ? Long.parseLong(updateCardLevelRecordItem.getTagId()) : null);
                var updateRes = updateMemberCardLevel(detail);
                if (updateRes.bizCode == 1) {
                    successCount++;
                }
            } catch (Exception ex) {
                detail.setCreateTime(LocalDateTime.now());
                detail.setUpdateTime(LocalDateTime.now());
                detail.setUpdator(detail.getCreator());
                detail.setUpdatorId(detail.getCreatorId());
                detail.setIsDel(false);
                detail.setUpdateCardLevel(false);
                detail.setAddTag(false);
                OperateLog log = new OperateLog(detail.getCreatorId(), detail.getCreator(),
                        LocalDateTime.now(),
                        "标签ID【".concat(updateCardLevelRecordItem.getTagId()).concat("】或卡级ID【"
                                .concat(updateCardLevelRecordItem.getMemberCardConfigId())).concat("】错误：").concat(ex.getMessage()));
                detail.setLogs(new ArrayList<>() {
                    {
                        add(log);
                    }
                });
                detail = xtdUpdateCardLevelRecordRepository.saveEntity(detail);
            }
        }
        xtdRelegationRecordRepository
                .updateStatus(id, ProcessingStatusEnum.EXE_SUCCESS.getCode(),
                        new OperateLog(0, "System", LocalDateTime.now(), "执行完成"),
                        count, successCount
                );
    }

    /**
     * 批量刷数据
     *
     * @param request
     * @return
     */
    public BizResult brushData(BaseMallIDRequest request) {
        xtdRelegationRecordRepository.brushData(request.getMallID());
        return new BizResult();
    }

    /**
     * 获取商场配置
     */
    public BizResult<List<MemberCardConfigModel>> getMemberCardConfig(BaseMallIDRequest request) {
        var mallCardConfigRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (mallCardConfigRes.getCode() != 1) {
            return new BizResult<>(mallCardConfigRes.getCode(), mallCardConfigRes.getMessage());
        } else {
            return new BizResult<List<MemberCardConfigModel>>(mallCardConfigRes.getData());
        }
    }

    /**
     * 获取商场会员标签
     *
     * @param request
     * @return
     */
    public BizResult<List<MemberTagCModel>> getAllMemberTag(BaseMallIDRequest request) {
        var tagConfigRes = clientuser.getMemberTagList(new GetMemberTagListRequest(request.getMallID()));
        if (tagConfigRes.getCode() != 1) {
            return new BizResult<>(tagConfigRes.getCode(), tagConfigRes.getMessage());
        } else {
            return new BizResult<List<MemberTagCModel>>(tagConfigRes.getData());
        }
    }

    //region 绿色值
    @Autowired
    private DonationProjectRepository donationProjectRepository;
    @Autowired
    private GreenConventionShopRepository greenConventionShopRepository;
    @Autowired
    private GreenComponentConfigRepository greenComponentConfigRepository;
    @Autowired
    private GreenIntegralRuleRepository greenIntegralRuleRepository;
    @Autowired
    private GreenIntegralExchangeRuleRepository greenIntegralExchangeRuleRepository;
    @Autowired
    private DonationRecordRepository donationRecordRepository;
    @Autowired
    private UserConsumeRecordRepository userConsumeRecordRepository;
    @Autowired
    private GreenIntegralChangeRecordRepository greenIntegralChangeRecordRepository;
    @Autowired
    private XTDContentConfigRepository xtdContentConfigRepository;
    @Autowired
    private ArticleClient articleClient;

    /**
     * 新增or编辑捐赠项目
     *
     * @param request
     * @return
     */
    public BizResult updateDonationProject(UpdateDonationProjectRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var project = ModelConverterUtil.toVo(request, DonationProject.class);
        project.setMallid(request.getMallID());
        project.setCreateTime(LocalDateTime.now());
        project.setCreator(currentUser.getName());
        project.setCreatorId(currentUser.getId());
        project.setUpdateTime(LocalDateTime.now());
        project.setUpdator(currentUser.getName());
        project.setUpdatorId(currentUser.getId());
        project.setIsDel(false);
        project.setStatus(1);
        if (request.getId() > 0) {
            var oldProject = donationProjectRepository.getProjectById(request.getId(), request.getMallID());
            if (oldProject == null) {
                return new BizResult(0, "捐赠项目不存在");
            }
            if (!donationProjectRepository.updateProject(project)) {
                return new BizResult(0, "更新失败");
            }
        } else {
            project = donationProjectRepository.saveEntity(project);
            if (project.getId() <= 0) {
                return new BizResult(0, "新增失败");
            }
        }
        return new BizResult();
    }

    /**
     * 分页获取捐赠数据
     *
     * @param request
     * @return
     */
    public BizResult<Pager<DonationProjectDto>> getDonationProjectList(DonationProjectListRequest request) {
        return new BizResult(donationProjectRepository.getProjectList(request));
    }

    /**
     * 获取捐赠活动
     *
     * @return
     */
    public BizResult<DonationProjectDto> getDonationProject(IdRequest request) {
        var oldProject = donationProjectRepository.getProjectById(request.getId(), request.getMallID());
        if (oldProject == null) {
            return new BizResult(0, "捐赠项目不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(oldProject, DonationProjectDto.class));
    }

    /**
     * 更新捐赠项目状态
     *
     * @return
     */
    public BizResult UpdateDonationProjectStatus(UpdateStatusRequest request) {
        if (request.getStatus() != 0 && request.getStatus() != 1 && request.getStatus() != -1) {
            return new BizResult(0, "参数异常");
        }
        var oldProject = donationProjectRepository.getProjectById(request.getId(), request.getMallID());
        if (oldProject == null) {
            return new BizResult(0, "捐赠项目不存在");
        }
        if (!donationProjectRepository.updateStatus(request.getStatus(), request.getId())) {
            return new BizResult(0, "更新失败");
        }
        return new BizResult();
    }

    /**
     * 获取捐赠记录
     *
     * @return
     */
    public BizResult getDonationRecordList(DonationRecordListRequest request) {
        return new BizResult(donationRecordRepository.getRecordList(request));
    }

    /**
     * 公约商户
     *
     * @param request
     * @return
     */
    public BizResult getConventionShopList(ConventionShopListRequest request) {
        return new BizResult(greenConventionShopRepository.getConventionShopList(request));
    }

    /**
     * 添加公约商户
     *
     * @return
     */
    public BizResult addGreenConventionShop(AddGreenConventionShopRequest request) {
        if (CollectionUtils.isEmpty(request.getShopIds())) {
            return new BizResult(0, "参数异常");
        }
        var clientRequest = new GetBatchShopsRequest();
        clientRequest.setGetBatchShopsReqModel(new ArrayList<>());
        var batchShopItem = new GetBatchShopsRequest.GetBatchShopsReqModel();
        batchShopItem.setMallID(request.getMallID());
        batchShopItem.setShopIds(request.getShopIds());
        clientRequest.getGetBatchShopsReqModel().add(batchShopItem);
        var batchShopsRes = mallClient.GetBatchShops(clientRequest);
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (batchShopsRes.getCode() == 1) {//成功
            if (batchShopsRes.getData() == null || CollectionUtils.isEmpty(batchShopsRes.getData().GetBatchShopsResModelList)) {
                return new BizResult(0, "为获取到商户信息");
            } else {
                for (var item : batchShopsRes.getData().GetBatchShopsResModelList) {
                    if (item.MallID == request.getMallID()) {
                        for (var shopItem : item.ShopList) {
                            var shop = new GreenConventionShop();
                            shop.setMallid(item.MallID);
                            shop.setShopId(shopItem.ShopID);
                            shop.setShopName(shopItem.Name);
                            shop.setCommercialTypeID(shopItem.TypeID);
                            shop.setCommercialTypeName(shopItem.TypeName);
                            shop.setShopLogo(shopItem.ShopLogo);
                            shop.setCreateTime(LocalDateTime.now());
                            shop.setCreator(currentUser.getName());
                            shop.setCreatorId(currentUser.getId());
                            shop.setUpdateTime(LocalDateTime.now());
                            shop.setUpdator(currentUser.getName());
                            shop.setUpdatorId(currentUser.getId());
                            greenConventionShopRepository.addShop(shop);
                        }
                    }
                }
            }
        } else {
            return new BizResult(batchShopsRes.getCode(), batchShopsRes.getMessage());
        }
        return new BizResult();
    }

    /**
     * 更新公约商户信息
     *
     * @param request
     * @return
     */
    public BizResult updateGreenConventionShop(UpdateGreenConventionShopRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var shop = greenConventionShopRepository.getShopById(request.getId(), request.getMallID());
        if (shop == null) {
            return new BizResult<>(0, "商户不存在");
        }
        shop.setUpdateTime(LocalDateTime.now());
        shop.setUpdator(currentUser.getName());
        shop.setUpdatorId(currentUser.getId());
        shop.setIntroduce(request.getIntroduce());
        shop.setShopLogo(request.getShopLogo());
        shop.setShopPhoto(request.getShopPhoto());
        shop.setRank(request.getRank());
        if (!greenConventionShopRepository.updateShop(shop)) {
            return new BizResult(0, "更新失败");
        }
        ;
        return new BizResult();
    }

    /**
     * 获取公约商户
     *
     * @return
     */
    public BizResult<ConventionShopDto> getGreenConventionShop(IdRequest request) {
        var shop = greenConventionShopRepository.getShopById(request.getId(), request.getMallID());
        if (shop == null) {
            return new BizResult<>(0, "商户不存在");
        }
        if (StringUtils.isEmpty(shop.getShopPhoto())) {
            var shopRequest = new GetShopInfoRequest();
            shopRequest.MallID = request.getMallID();
            shopRequest.ShopID = shop.getShopId();
            shopRequest.IsIgoredStatus = true;
            var shopRes = mallClient.GetShopInfo(shopRequest);
            if (shopRes.getCode() == 1) {
                shop.setShopPhoto(shopRes.getData().Photo);
            }
        }
        return new BizResult<>(ModelConverterUtil.toVo(shop, ConventionShopDto.class));
    }

    /**
     * 更新公约商户状态
     *
     * @return
     */
    public BizResult updateGreenConventionShopStatus(UpdateStatusRequest request) {
        if (request.getStatus() != 0 && request.getStatus() != 1 && request.getStatus() != -1) {
            return new BizResult(0, "参数异常");
        }
        var oldProject = greenConventionShopRepository.getShopById(request.getId(), request.getMallID());
        if (oldProject == null) {
            return new BizResult(0, "商户不存在");
        }
        if (!greenConventionShopRepository.updateStatus(request.getStatus(), request.getId())) {
            return new BizResult(0, "更新失败");
        }
        return new BizResult();
    }

    /**
     * 获取组件配置
     */
    public BizResult<GreenComponentConfigDto> getGreenComponentConfig(GreenComponentConfigRequest request) {
        if (StringUtils.isEmpty(request.getCode())) {
            return new BizResult(0, "参数异常");
        }
        var config = greenComponentConfigRepository.getConfigByCode(request.getMallID(), request.getCode());
        if (config == null) {
            config = GreenComponentConfig.CreateEntity(GreenComponentConfig.class);
            config.setCode(request.getCode());
        }
        return new BizResult<>(ModelConverterUtil.toVo(config, GreenComponentConfigDto.class));

    }

    /**
     * 更新组件配置
     */
    public BizResult updateGreenComponentConfig(UpdateGreenComponentConfigRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (StringUtils.isEmpty(request.getCode()) || StringUtils.isEmpty(request.getContent())) {
            return new BizResult(0, "参数异常");
        }
        GreenComponentConfig config = GreenComponentConfig.CreateEntity(GreenComponentConfig.class);
        config = ModelConverterUtil.toVo(request, GreenComponentConfig.class);
        config.setMallid(request.getMallID());
        if (!greenComponentConfigRepository.updateConfig(config)) {
            return new BizResult(0, "操作失败");
        } else {
            return new BizResult();
        }
    }

    /**
     * 获取积分规则
     *
     * @param request
     * @return
     */
    public BizResult<Pager<GreenIntegralRuleDto>> getGreenIntegralRuleList(GreenIntegralRuleListRequest request) {
        return new BizResult<>(greenIntegralRuleRepository.getGreenIntegralRuleList(request));
    }

    /**
     * 获取积分规则
     *
     * @param request
     * @return
     */
    public BizResult<GreenIntegralRuleDto> getGreenIntegralRule(IdRequest request) {
        var rule = greenIntegralRuleRepository.getRuleById(request.getId(), request.getMallID());
        if (rule == null) {
            return new BizResult<>(0, "规则不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(rule, GreenIntegralRuleDto.class));
    }

    /**
     * 更新规则
     *
     * @param request
     * @return
     */
    public BizResult updateGreenIntegralRule(UpdateGreenIntegralRuleRequest request) {
        GreenIntegralRule rule = GreenIntegralRule.CreateEntity(GreenIntegralRule.class);
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        rule = ModelConverterUtil.toVo(request, GreenIntegralRule.class);
        rule.setMallid(request.getMallID());
        rule.setStatus(1);
        rule.setCreateTime(LocalDateTime.now());
        rule.setCreator(currentUser.getName());
        rule.setCreatorId(currentUser.getId());
        rule.setUpdateTime(LocalDateTime.now());
        rule.setUpdator(currentUser.getName());
        rule.setUpdatorId(currentUser.getId());
        if (rule.getRuleLevel() == 2) {
            List<GreenIntegralRule.CommercialItemInfo> list_new = request.getCommercialTypes().stream().map(new Function<UpdateGreenIntegralRuleRequest.CommercialItemInfo, GreenIntegralRule.CommercialItemInfo>() {
                @Override
                public GreenIntegralRule.CommercialItemInfo apply(UpdateGreenIntegralRuleRequest.CommercialItemInfo entity) {
                    GreenIntegralRule.CommercialItemInfo map = new GreenIntegralRule.CommercialItemInfo();
                    map.setId(entity.getId());
                    map.setName(entity.getName());
                    map.setParentId(entity.getParentId());
                    map.setParentName(entity.getParentName());
                    return map;
                }
            }).collect(Collectors.toList());
            rule.setCommercialTypes(list_new);
        } else {
            rule.setCommercialTypes(new ArrayList<>());
        }
        if (rule.getRuleLevel() == 3) {
            List<GreenIntegralRule.ShopItemInfo> list_new = request.getShops().stream().map(new Function<UpdateGreenIntegralRuleRequest.ShopItemInfo, GreenIntegralRule.ShopItemInfo>() {
                @Override
                public GreenIntegralRule.ShopItemInfo apply(UpdateGreenIntegralRuleRequest.ShopItemInfo entity) {
                    GreenIntegralRule.ShopItemInfo map = new GreenIntegralRule.ShopItemInfo();
                    map.setId(entity.getId());
                    map.setName(entity.getName());
                    return map;
                }
            }).collect(Collectors.toList());
            rule.setShops(list_new);
        } else {
            rule.setShops(new ArrayList<>());
        }
        if (request.getId() <= 0) {
            rule = greenIntegralRuleRepository.saveRule(rule);
            if (rule.getId() <= 0) {
                return new BizResult(0, "新增失败");
            }
        } else if (!greenIntegralRuleRepository.updateRule(rule)) {
            return new BizResult(0, "编辑失败");
        }
        return new BizResult();
    }

    /**
     * 更新规则
     *
     * @param request
     * @return
     */
    public BizResult updateGreenIntegralRuleStatus(UpdateStatusRequest request) {
        if (request.getStatus() != 0 && request.getStatus() != 1 && request.getStatus() != -1) {
            return new BizResult(0, "参数异常");
        }
        var oldProject = greenIntegralRuleRepository.getRuleById(request.getId(), request.getMallID());
        if (oldProject == null) {
            return new BizResult(0, "能量值规则不存在");
        }
        if (!greenIntegralRuleRepository.updateStatus(request.getStatus(), request.getId())) {
            return new BizResult(0, "更新失败");
        }
        return new BizResult();
    }

    /**
     * 获取兑换规则
     *
     * @param request
     * @return
     */
    public BizResult<GreenIntegralExchangeRuleDto> getGreenIntegralExchangeRule(BaseMallIDRequest request) {
        var rule = greenIntegralExchangeRuleRepository.getConfigByMallId(request.getMallID());
        if (rule == null) {
            rule = GreenIntegralExchangeRule.CreateEntity(GreenIntegralExchangeRule.class);
        }
        return new BizResult<>(ModelConverterUtil.toVo(rule, GreenIntegralExchangeRuleDto.class));

    }

    /**
     * 更新兑换规则
     *
     * @param request
     * @return
     */
    public BizResult updateGreenIntegralExchangeRule(UpdateGreenIntegralExchangeRuleRequest request) {
        GreenIntegralExchangeRule rule = GreenIntegralExchangeRule.CreateEntity(GreenIntegralExchangeRule.class);
        rule = ModelConverterUtil.toVo(request, GreenIntegralExchangeRule.class);
        rule.setMallid(request.getMallID());
        if (!greenIntegralExchangeRuleRepository.updateRule(rule)) {
            return new BizResult(0, "操作失败");
        } else {
            return new BizResult();
        }
    }

    //region XTD车牌绑定配置
    /**
     * 获取商场业态
     *
     * @return
     */
    public BizResult getMallCategoryList(BaseMallIDRequest request) {
        var mallCategoryRequest = new GetMallCateListRequest();
        mallCategoryRequest.MallID = request.getMallID();
        var mallCategoryRes = mallClient.GetMallCategoryList(mallCategoryRequest);
        if (mallCategoryRes.getCode() != 1) {
            return new BizResult(0, mallCategoryRes.getMessage());
        }
        return new BizResult(mallCategoryRes.getData());
    }

    /**
     * 获取消费积分记录
     *
     * @return
     */
    public BizResult getUserConsumeRecord(UserConsumeRecordRequest request) {
        return new BizResult(userConsumeRecordRepository.getRecordList(request));
    }

    /**
     * 积分变更记录
     *
     * @param request
     * @return
     */
    public BizResult getGreenIntegralChangeRecordPage(GreenIntegralChangeRecordRequest request) {
        return new BizResult(greenIntegralChangeRecordRepository.getRecordPageList(request));
    }

    /**
     * 积分变更记录
     *
     * @param request
     * @return
     */
    public List<GreenIntegralChangeRecord> getGreenIntegralChangeRecord(GreenIntegralChangeRecordRequest request) {
        return greenIntegralChangeRecordRepository.getRecordList(request);
    }


    @Autowired
    private GreenUserRepository greenUserRepository;

    @Autowired
    private CustomV3Client customV3Client;

    @Autowired
    private ClientUser clientUser;

    /**
     * @param request
     * @return
     */
    public BizResult modifyIntegral(ModifyGreenIntegralRequest request) {
        var groupId = getGroupId(request.getMallID());
        var greenUser = greenUserRepository.getGreenUserByUserIdAndGroupId(request.getUserId(), groupId);
        if ((greenUser.getUsableIntegral() + request.getIntegral()) < 0) {
            return new BizResult(0, "绿心不足，扣减失败");
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        request.setType(11);
        request.setOperatorID(currentUser.getId());
        request.setOperatorName(currentUser.getName());
        request.setRefPrefix("MP");
        request.setRefId(String.valueOf(System.currentTimeMillis()));
        var modifyGreenIntegralRes = customV3Client.modifyGreenIntegral(request);
        if (modifyGreenIntegralRes.code != 1) {
            return new BizResult(modifyGreenIntegralRes.code, modifyGreenIntegralRes.msg);
        }
        if (modifyGreenIntegralRes.data.bizCode != 1) {
            return new BizResult(modifyGreenIntegralRes.data.bizCode, modifyGreenIntegralRes.data.msg);
        }
        return new BizResult();
    }

    /**
     * 获取绿心用户详情
     *
     * @param request
     * @return
     */
    public BizResult<GreenUserDto> getGreenUser(GreenUserRequest request) {
        var groupId = getGroupId(request.getMallID());
        UserBatchDicCModel.UserBatchCModel user = GetUserBatch(request.getMallID(), request.getKeyWord());
        if (user == null) {
            return new BizResult(0, "获取用户失败");
        }
        var greenUser = greenUserRepository.getGreenUserByUserIdAndGroupId(user.UserID, groupId);
        GreenUserDto result = new GreenUserDto();
        if (greenUser != null) {
            result = ModelConverterUtil.toVo(greenUser, GreenUserDto.class);
        }
        result.setCardNo(user.CardNo);
        result.setUserId(user.UserID);
        result.setMobile(user.Mobile);
        return new BizResult<>(result);
    }

    /**
     * 分页获取绿心用户数据
     *
     * @param request
     * @return
     */
    public BizResult<Pager<GreenUserDto>> getGreenUserPage(GreenUserPageRequest request) {
        var groupId = getGroupId(request.getMallID());
        return new BizResult<>(greenUserRepository.getPage(request, groupId));
    }

    /**
     * 批量获取
     *
     * @param mallId
     * @param keyWord
     * @return
     */
    public UserBatchDicCModel.UserBatchCModel GetUserBatch(long mallId, String keyWord) {
        UserBatchDicCModel.UserBatchCModel user = null;
        BaseMcAPIResponse<UserBatchDicCModel> userBatchRes = null;
        GetUserBatchRequest getUserBatchRequest = new GetUserBatchRequest();
        GetUserBatchRequest.GetUserBatchModel requestItem = new GetUserBatchRequest.GetUserBatchModel();
        requestItem.MallID = mallId;
        requestItem.ParaValue = keyWord;
        requestItem.RefID = keyWord;
        if (keyWord.length() == 11 && keyWord.startsWith("1")) {
            requestItem.ParaType = 2;
            getUserBatchRequest.GetList = new ArrayList<>() {{
                add(requestItem);
            }};
            userBatchRes = clientUser.GetUserBatch(getUserBatchRequest);
            if (userBatchRes.getCode() != 1) {
                throw new BizException(userBatchRes.getCode(), userBatchRes.getMessage());
            }
            if (userBatchRes.getData() != null && userBatchRes.getData().UserBatchDic != null && !userBatchRes.getData().UserBatchDic.isEmpty()) {
                var userItem = userBatchRes.getData().UserBatchDic.get(keyWord);
                if (userItem != null) {
                    user = userItem;
                }
            }
        }
        if (user == null) {
            requestItem.ParaType = 3;
            getUserBatchRequest.GetList = new ArrayList<>() {{
                add(requestItem);
            }};
            userBatchRes = clientUser.GetUserBatch(getUserBatchRequest);
            if (userBatchRes.getCode() != 1) {
                throw new BizException(userBatchRes.getCode(), userBatchRes.getMessage());
            }
            if (userBatchRes.getData() != null && userBatchRes.getData().UserBatchDic != null && !userBatchRes.getData().UserBatchDic.isEmpty()) {
                var userItem = userBatchRes.getData().UserBatchDic.get(keyWord);
                if (userItem != null) {
                    user = userItem;
                }
            }
        }
        if (keyWord.length() == 11 || keyWord.startsWith("1")) {
            requestItem.ParaType = 2;
            getUserBatchRequest.GetList = new ArrayList<>() {{
                add(requestItem);
            }};
            userBatchRes = clientUser.GetUserBatch(getUserBatchRequest);
            if (userBatchRes.getCode() != 1) {
                throw new BizException(userBatchRes.getCode(), userBatchRes.getMessage());
            }
            if (userBatchRes.getData() != null && userBatchRes.getData().UserBatchDic != null && !userBatchRes.getData().UserBatchDic.isEmpty()) {
                var userItem = userBatchRes.getData().UserBatchDic.get(keyWord);
                if (userItem != null) {
                    user = userItem;
                }
            }
        }
        return user;
    }

    private long getGroupId(long mallId) {
        GetMallInfoRequest getMallInfoRequest = new GetMallInfoRequest();
        getMallInfoRequest.setMallid(mallId);
        var mallRes = mallClient.GetMallInfo(getMallInfoRequest);
        if (mallRes.getCode() != 1) {
            throw new BizException(mallRes.getCode(), mallRes.getMessage());
        }
        return mallRes.getData().GroupID;
    }

    /**
     * 获取公约商户的id
     *
     * @param request
     * @return
     */
    public BizResult getGreenConventionShopIds(BaseMallIDRequest request) {
        return new BizResult(greenConventionShopRepository.getShopIds(request.getMallID()));
    }

    /**
     * 获取规则中的业态
     *
     * @param request
     * @return
     */
    public BizResult getGreenIntegralRuleCommercialTypes(BaseIdRequest request) {
        return new BizResult(greenIntegralRuleRepository.getCommercialTypes(request.getMallID(), request.getId()));
    }

    /**
     * 获取规则中的商户
     *
     * @param request
     * @return
     */
    public BizResult getGreenIntegralRuleShops(BaseIdRequest request) {
        return new BizResult(greenIntegralRuleRepository.getShops(request.getMallID(), request.getId()));
    }

    /**
     * 获取规则引擎列表
     *
     * @return
     */
    public BizResult getGreenMemberQuestList(GreenMemberQuestRequest request) {
        return new BizResult(greenMemberQuestRepository.getGreenMemberQuestList(request));
    }

    /**
     * 获取规则引擎详情
     *
     * @return
     */
    public BizResult getGreenMemberQuest(IdRequest request) {
        var rule = greenMemberQuestRepository.getRuleById(request.getId(), request.getMallID());
        if (rule == null) {
            rule = GreenMemberQuest.CreateEntity(GreenMemberQuest.class);
        }
        return new BizResult<>(ModelConverterUtil.toVo(rule, GreenMemberQuestDto.class));
    }

    /**
     * 更新规则引擎
     *
     * @param request
     * @return
     */
    public BizResult updateGreenMemberQuest(UpdateGreenMemberQuestRequest request) {
        GreenMemberQuest rule = GreenMemberQuest.CreateEntity(GreenMemberQuest.class);
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        rule = ModelConverterUtil.toVo(request, GreenMemberQuest.class);
        rule.setMallid(request.getMallID());
        rule.setStatus(1);
        rule.setCreateTime(LocalDateTime.now());
        rule.setCreator(currentUser.getName());
        rule.setCreatorId(currentUser.getId());
        rule.setUpdateTime(LocalDateTime.now());
        rule.setUpdator(currentUser.getName());
        rule.setUpdatorId(currentUser.getId());
        if (rule.getId() <= 0) {//新增
            rule = greenMemberQuestRepository.saveEntity(rule);
            if (rule.getId() <= 0) {
                return new BizResult(0, "新增失败");
            }
        } else if (!greenMemberQuestRepository.updateRule(rule)) {
            return new BizResult(0, "编辑失败");
        }
        return new BizResult();
    }

    /**
     * 更新状态
     *
     * @param request
     * @return
     */
    public BizResult updateGreenMemberQuestStatus(UpdateStatusRequest request) {
        if (request.getStatus() != 0 && request.getStatus() != 1 && request.getStatus() != -1) {
            return new BizResult(0, "参数异常");
        }
        var oldProject = greenMemberQuestRepository.getRuleById(request.getId(), request.getMallID());
        if (oldProject == null) {
            return new BizResult(0, "规则任务不存在");
        }
        if (!greenMemberQuestRepository.updateStatus(request.getStatus(), request.getId())) {
            return new BizResult(0, "更新失败");
        }
        return new BizResult();
    }

    /**
     * 获取任务奖励记录
     *
     * @param request
     * @return
     */
    public BizResult getGreenMemberQuestRecord(GreenMemberQuestRecordRequest request) {
        return new BizResult(greenMemberQuestRecordRepository.getRecordList(request));
    }
    //endregion

    //region 金额兑换规则
    @Autowired
    private AmountExchangeRuleRepository amountExchangeRuleRepository;

    /**
     * 获取绿心兑换金额配置
     *
     * @param request
     * @return
     */
    public BizResult<AmountExchangeRuleDto> getAmountExchangeRule(BaseMallIDRequest request) {
        var rule = amountExchangeRuleRepository.getRuleByMallId(request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVo(rule, AmountExchangeRuleDto.class));
    }

    /**
     * 更新绿心兑换金额配置
     *
     * @param request
     * @return
     */
    public BizResult updateAmountExchangeRule(AmountExchangeRuleRequest request) {
        var rule = amountExchangeRuleRepository.getRuleByMallId(request.getMallID());
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (rule == null) {//新增
            rule = AmountExchangeRule.CreateEntity(AmountExchangeRule.class);
            rule.setMallid(request.getMallID());
            rule.setProportion(request.getProportion());
            rule.setCreateTime(LocalDateTime.now());
            rule.setCreator(currentUser.getName());
            rule.setCreatorId(currentUser.getId());
            rule.setUpdateTime(LocalDateTime.now());
            rule.setUpdator(currentUser.getName());
            rule.setUpdatorId(currentUser.getId());
            amountExchangeRuleRepository.saveEntity(rule);
        } else {
            rule.setProportion(request.getProportion());
            rule.setUpdateTime(LocalDateTime.now());
            rule.setUpdator(currentUser.getName());
            rule.setUpdatorId(currentUser.getId());
            rule = amountExchangeRuleRepository.updateRule(rule);
        }
        if (rule == null) {
            return new BizResult(0, "操作失败");
        }
        return new BizResult();
    }
    //endregion

    //region style Ⅱ 活动
    @Autowired
    private InviteNewConfigRepository inviteNewConfigRepository;

    @Autowired
    private InviteNewActivityRepository inviteNewActivityRepository;

    @Autowired
    private InviteNewActivityCouponRepository inviteNewActivityCouponRepository;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private InviteNewRecordRepository inviteNewRecordRepository;
    @Autowired
    private XTDBrilliantMemberRecordRepository memberRecordRepository;

    /**
     * 邀新的发券渠道
     */
    private final int invitePutInChannelID = 49;//发券渠道枚举 62;
    //region 配置

    /**
     * 获取配置信息
     *
     * @param request
     * @return
     */
    public BizResult<InviteNewConfigDto> getInviteNewConfig(BaseMallIDRequest request) {
        var config = inviteNewConfigRepository.getInviteNewConfig(request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVo(config, InviteNewConfigDto.class));
    }

    /**
     * 更新配置信息
     *
     * @param request
     * @return
     */
    public BizResult updateInviteNewConfig(UpdateInviteNewConfigRequest request) {
        var config = inviteNewConfigRepository.getInviteNewConfig(request.getMallID());
        if (config == null) {//表示新增
            config = ModelConverterUtil.toVo(request, InviteNewConfig.class);
            config.setMallid(request.getMallID());
            defaualVal(config);
            config = inviteNewConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "新增失败");
            }
        } else {
            config.setBannerList(ModelConverterUtil.toVos(request.getBannerList(), ImageTextInfo.class));
            config.setBubbleList(ModelConverterUtil.toVos(request.getBubbleList(), BubbleInfo.class));
            config.setIconList(ModelConverterUtil.toVos(request.getIconList(), ImageTextInfo.class));
            config.setShopBannerList(ModelConverterUtil.toVos(request.getShopBannerList(), ImageTextInfo.class));
            config.setInviteNewBackground(request.getInviteNewBackground());
            defaualVal(config);
            config = inviteNewConfigRepository.updateInviteNewConfig(config);
            if (config == null) {
                return new BizResult(0, "编辑失败");
            }
        }
        return new BizResult();
    }

    //endregion
    //region 活动配置
    public BizResult<Pager<BaseInviteNewActivityDto>> getInviteNewActivityList(InviteNewActivityListRequest request) {
        return new BizResult<>(inviteNewActivityRepository.getActivityList(request));
    }

    /**
     * 新增或者修改活动
     *
     * @param request
     * @return
     */
    public BizResult updateInviteNewActivity(updateInviteNewActivityRequest request) {
        var activity = ModelConverterUtil.toVo(request, InviteNewActivity.class);
        activity.setMallid(request.getMallID());
        activity.setStatus(0);
        defaualVal(activity);
        if (request.getId() <= 0) {
            activity.setActivityNo(UUID.randomUUID().toString());
            activity.setReceiveReward(null);
            activity.setWriteOffReward(null);
            BizResult<InviteNewActivityReward> receiveRewardRes = receiveRewardPutInCoupon(activity, request, activity.getActivityNo());
            if (receiveRewardRes.getBizCode() != 1) {
                return new BizResult(receiveRewardRes.getBizCode(), receiveRewardRes.getMsg());
            }
            BizResult<InviteNewActivityReward> writeOffRewardRes = writeOffRewardPutInCoupon(activity, request, activity.getActivityNo());
            if (writeOffRewardRes.getBizCode() != 1) {
                return new BizResult(writeOffRewardRes.getBizCode(), writeOffRewardRes.getMsg());
            }
            activity.setReceiveReward(receiveRewardRes.getData());
            activity.setWriteOffReward(writeOffRewardRes.getData());
            activity = inviteNewActivityRepository.saveEntity(activity);
            if (activity == null) {
                return new BizResult(0, "操作失败");
            }
        } else {
            activity = inviteNewActivityRepository.getActivity(request.getMallID(), request.getId());
            if (activity == null) {
                return new BizResult(0, "操作失败：数据不存在");
            }
            BizResult<InviteNewActivityReward> receiveRewardRes = receiveRewardPutInCoupon(activity, request, StringUtils.isEmpty(activity.getActivityNo()) ? String.valueOf(activity.getId()) : activity.getActivityNo());
            if (receiveRewardRes.getBizCode() != 1) {
                return new BizResult(receiveRewardRes.getBizCode(), receiveRewardRes.getMsg());
            }
            BizResult<InviteNewActivityReward> writeOffRewardRes = writeOffRewardPutInCoupon(activity, request, StringUtils.isEmpty(activity.getActivityNo()) ? String.valueOf(activity.getId()) : activity.getActivityNo());
            if (writeOffRewardRes.getBizCode() != 1) {
                return new BizResult(writeOffRewardRes.getBizCode(), writeOffRewardRes.getMsg());
            }
            activity.setReceiveReward(receiveRewardRes.getData());
            activity.setWriteOffReward(writeOffRewardRes.getData());
            activity.setName(request.getName());
            activity.setBackground(request.getBackground());
            activity.setMainPicture(request.getMainPicture());
            activity.setRule(request.getRule());
            activity.setPictures(request.getPictures());
            activity.setRank(request.getRank());
            defaualVal(activity);
            inviteNewActivityRepository.updateActivity(request.getId(), activity);
        }
        return new BizResult();
    }

    /**
     * 分享奖励更新券
     *
     * @return
     */
    public BizResult<InviteNewActivityReward> receiveRewardPutInCoupon(InviteNewActivity activity, updateInviteNewActivityRequest request, String activityNo) {
        List<PutInCoupon> oldCoupons = activity != null && activity.getReceiveReward() != null && activity.getReceiveReward().isHasRewardCoupon() ? activity.getReceiveReward().getCouponRuleList() : new ArrayList<>();
        List<PutInCouponDto> newCoupons = request.getReceiveReward() != null && !CollectionUtils.isEmpty(request.getReceiveReward().getCouponRuleList()) ? request.getReceiveReward().getCouponRuleList() : new ArrayList<>();
        List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
        if ((request.getReceiveReward() == null || !request.getReceiveReward().isHasRewardCoupon()) && !CollectionUtils.isEmpty(oldCoupons)) {
            for (PutInCoupon coupon : oldCoupons) {
                PutInCouponEntity entity = new PutInCouponEntity();
                entity.setType(coupon.getType());
                entity.setId(coupon.getPutID());
                entity.setPutInChannelID(invitePutInChannelID);
                entity.setThirdPartyID(activityNo);
                entity.setThirdPartyItemID(String.format("%s_ReceiveReward_%s", activityNo, coupon.getRuleID()));
                entity.setThirdPartyName(activity.getName());
                DeletePutInCoupon.add(entity);
            }
            oldCoupons = new ArrayList<>();
        } else if (request.getReceiveReward() != null && request.getReceiveReward().isHasRewardCoupon()) {
            for (PutInCouponDto coupon : newCoupons) {
                //投放券类型
                PutInCouponEntity entity = new PutInCouponEntity();
                entity.setType(coupon.getType());
                entity.setPutInChannelID(invitePutInChannelID);
                entity.setCardVoucherRuleID(coupon.getRuleID());
                entity.setThirdPartyID(activityNo);
                entity.setIsEPMaxGetInfinite(true);
                entity.setIsEDMaxGetInfinite(true);
                entity.setIsEPEDMaxGetInfinite(true);
                entity.setThirdPartyItemID(String.format("%s_ReceiveReward_%s", activityNo, coupon.getRuleID()));
                entity.setThirdPartyName(activity.getName());
                if (coupon.isHasDel()) {
                    PutInCoupon oldCoupon = oldCoupons.stream().filter(x -> x.getPutID() == coupon.getPutID()).findFirst().orElse(null);
                    if (oldCoupon != null) {
                        entity.setId(oldCoupon.getPutID());
                        DeletePutInCoupon.add(entity);
                        oldCoupons = oldCoupons.stream().filter(x -> x.getPutID() != coupon.getPutID()).collect(Collectors.toList());
                    }
                } else if (coupon.getPutID() > 0) {
                    PutInCoupon oldCoupon = oldCoupons.stream().filter(x -> x.getPutID() == coupon.getPutID()).findFirst().orElse(null);
                    if (oldCoupon != null) {
                        oldCoupon.setRewardCount(coupon.getRewardCount());
                        oldCoupon.setName(coupon.getName());
                        oldCoupon.setType(coupon.getType());
                        if (coupon.getUpdatePutInCount() != 0) {
                            entity.setStoreCount(coupon.getUpdatePutInCount());
                            entity.setId(oldCoupon.getPutID());
                            UpdatePutInCoupon.add(entity);
                            oldCoupon.setPutInCount(oldCoupon.getPutInCount() + coupon.getUpdatePutInCount());
                            oldCoupon.setRemainCount(oldCoupon.getRemainCount() + coupon.getUpdatePutInCount());
                        }
                    }
                } else {
                    entity.setStoreCount(coupon.getPutInCount());
                    AddPutInCoupon.add(entity);
                    oldCoupons.add(ModelConverterUtil.toVo(coupon, PutInCoupon.class));
                }
            }
        }
        if (!CollectionUtils.isEmpty(AddPutInCoupon) || !CollectionUtils.isEmpty(UpdatePutInCoupon) || !CollectionUtils.isEmpty(DeletePutInCoupon)) {
            var requestModel = new PutInCouponsParam();
            requestModel.setMallId(activity.getMallid());
            requestModel.setUserId(getCurrUser().getId());
            requestModel.setUserName(getCurrUser().getName());
            requestModel.setAddPutInCoupon(AddPutInCoupon);
            requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
            requestModel.setDeletePutInCoupon(DeletePutInCoupon);
            var putInRes = clientCoupon.putInCouponBatch(requestModel);
            if (putInRes.getCode() == 1) {
                if (StringUtils.isNotEmpty(putInRes.getData().getFailKey())) {
                    throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                }
                List<PutInCoupon> addCoupons = oldCoupons;
                if (addCoupons.size() > 0) { //新增需要 更新 投放ID
                    putInRes.getData().getItemResult().forEach((key, val) -> {
                        var putInCoupon = addCoupons.stream().filter(item -> item.getRuleID() == val.getCardVoucherRuleID()).findFirst().orElse(null);
                        if (putInCoupon != null) {
                            putInCoupon.setPutID(val.getPutInID());
                        }
                    });
                }
            } else {
                return new BizResult(0, String.format("券投放失败：%s", putInRes.getMessage()));
            }
        }
        var inviteNewActivityReward = ModelConverterUtil.toVo(request.getReceiveReward(), InviteNewActivityReward.class);
        if (inviteNewActivityReward != null) {
            inviteNewActivityReward.setCouponRuleList(oldCoupons);
        }
        return new BizResult(inviteNewActivityReward);
    }

    public BizResult<InviteNewActivityReward> writeOffRewardPutInCoupon(InviteNewActivity activity, updateInviteNewActivityRequest request, String activityNo) {
        List<PutInCoupon> oldCoupons = activity != null && activity.getWriteOffReward() != null && activity.getWriteOffReward().isHasRewardCoupon() ? activity.getWriteOffReward().getCouponRuleList() : new ArrayList<>();
        List<PutInCouponDto> newCoupons = request.getWriteOffReward() != null && !CollectionUtils.isEmpty(request.getWriteOffReward().getCouponRuleList()) ? request.getWriteOffReward().getCouponRuleList() : new ArrayList<>();
        List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
        if ((request.getWriteOffReward() == null || !request.getWriteOffReward().isHasRewardCoupon()) && !CollectionUtils.isEmpty(oldCoupons)) {
            for (PutInCoupon coupon : oldCoupons) {
                PutInCouponEntity entity = new PutInCouponEntity();
                entity.setType(coupon.getType());
                entity.setId(coupon.getPutID());
                entity.setPutInChannelID(invitePutInChannelID);
                entity.setThirdPartyID(activityNo);
                entity.setThirdPartyItemID(String.format("%s_WriteOffReward_%s", activityNo, coupon.getRuleID()));
                entity.setThirdPartyName(activity.getName());
                DeletePutInCoupon.add(entity);
            }
            oldCoupons = new ArrayList<>();
        } else if (request.getWriteOffReward() != null && request.getWriteOffReward().isHasRewardCoupon()) {
            for (PutInCouponDto coupon : newCoupons) {
                //投放券类型
                PutInCouponEntity entity = new PutInCouponEntity();
                entity.setType(coupon.getType());
                entity.setPutInChannelID(invitePutInChannelID);
                entity.setCardVoucherRuleID(coupon.getRuleID());
                entity.setThirdPartyID(activityNo);
                entity.setIsEPMaxGetInfinite(true);
                entity.setIsEDMaxGetInfinite(true);
                entity.setIsEPEDMaxGetInfinite(true);
                entity.setThirdPartyItemID(String.format("%s_WriteOffReward_%s", activityNo, coupon.getRuleID()));
                entity.setThirdPartyName(activity.getName());
                if (coupon.isHasDel()) {
                    PutInCoupon oldCoupon = oldCoupons.stream().filter(x -> x.getPutID() == coupon.getPutID()).findFirst().orElse(null);
                    if (oldCoupon != null) {
                        entity.setId(oldCoupon.getPutID());
                        DeletePutInCoupon.add(entity);
                        oldCoupons = oldCoupons.stream().filter(x -> x.getPutID() != coupon.getPutID()).collect(Collectors.toList());
                    }
                } else if (coupon.getPutID() > 0) {
                    PutInCoupon oldCoupon = oldCoupons.stream().filter(x -> x.getPutID() == coupon.getPutID()).findFirst().orElse(null);
                    if (oldCoupon != null) {
                        oldCoupon.setRewardCount(coupon.getRewardCount());
                        oldCoupon.setName(coupon.getName());
                        oldCoupon.setType(coupon.getType());
                        if (coupon.getUpdatePutInCount() != 0) {
                            entity.setStoreCount(coupon.getUpdatePutInCount());
                            entity.setId(oldCoupon.getPutID());
                            UpdatePutInCoupon.add(entity);
                            oldCoupon.setPutInCount(oldCoupon.getPutInCount() + coupon.getUpdatePutInCount());
                            oldCoupon.setRemainCount(oldCoupon.getRemainCount() + coupon.getUpdatePutInCount());
                        }
                    }

                } else {
                    entity.setStoreCount(coupon.getPutInCount());
                    AddPutInCoupon.add(entity);
                    oldCoupons.add(ModelConverterUtil.toVo(coupon, PutInCoupon.class));
                }
            }
        }
        if (!CollectionUtils.isEmpty(AddPutInCoupon) || !CollectionUtils.isEmpty(UpdatePutInCoupon) || !CollectionUtils.isEmpty(DeletePutInCoupon)) {
            var requestModel = new PutInCouponsParam();
            requestModel.setMallId(activity.getMallid());
            requestModel.setUserId(getCurrUser().getId());
            requestModel.setUserName(getCurrUser().getName());
            requestModel.setAddPutInCoupon(AddPutInCoupon);
            requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
            requestModel.setDeletePutInCoupon(DeletePutInCoupon);
            var putInRes = clientCoupon.putInCouponBatch(requestModel);
            if (putInRes.getCode() == 1) {
                if (StringUtils.isNotEmpty(putInRes.getData().getFailKey())) {
                    throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                }
                List<PutInCoupon> addCoupons = oldCoupons;
                if (addCoupons.size() > 0) { //新增需要 更新 投放ID
                    putInRes.getData().getItemResult().forEach((key, val) -> {
                        var putInCoupon = addCoupons.stream().filter(item -> item.getRuleID() == val.getCardVoucherRuleID()).findFirst().orElse(null);
                        if (putInCoupon != null) {
                            putInCoupon.setPutID(val.getPutInID());
                        }
                    });
                }
            } else {
                return new BizResult(0, String.format("券投放失败：%s", putInRes.getMessage()));
            }
        }
        var inviteNewActivityReward = ModelConverterUtil.toVo(request.getWriteOffReward(), InviteNewActivityReward.class);
        if (inviteNewActivityReward != null) {
            inviteNewActivityReward.setCouponRuleList(oldCoupons);
        }
        return new BizResult(inviteNewActivityReward);
    }

    /**
     * 投放券
     *
     * @return
     */
    public BizResult putInCoupon(InviteNewActivity activity, List<InviteNewActivityCouponDto> newCoupons, List<InviteNewActivityCoupon> oldCoupons) {
        oldCoupons = CollectionUtils.isEmpty(oldCoupons) ? new ArrayList<>() : oldCoupons;
        List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
        List<Pair<Query, Update>> updateCoupons = new LinkedList<>();
        List<InviteNewActivityCoupon> addCoupons = new ArrayList<>();
        if (CollectionUtils.isEmpty(newCoupons)) {
            //region 处理券投放
            for (InviteNewActivityCouponDto coupon : newCoupons) {
                PutInCouponEntity entity = new PutInCouponEntity();
                InviteNewActivityCoupon activityCoupon = oldCoupons.stream().filter(x -> x.getPutID() == coupon.getPutID()).findFirst().orElse(null);
                //投放券类型
                entity.setId(coupon.getPutID());
                entity.setType(coupon.getType());
                entity.setPutInChannelID(invitePutInChannelID);
                entity.setCardVoucherRuleID(coupon.getRuleID());
                entity.setThirdPartyID(String.valueOf(activity.getId()));
                entity.setIsEPMaxGetInfinite(true);
                entity.setIsEDMaxGetInfinite(true);
                entity.setIsEPEDMaxGetInfinite(true);
                entity.setThirdPartyName(activity.getName());
                CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
                Update update = new Update();
                update.set(DBConsts.UPDATOR_ID, currentUser.getId());
                update.set(DBConsts.UPDATOR, currentUser.getName());
                update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
                if (coupon.isHasDel()) {
                    if (coupon.getPutID() <= 0 || activityCoupon == null) {
                        continue;
                    }
                    Query query = (new Query()).addCriteria(Criteria.where(DBConsts.ID).is(activityCoupon.getId()));
                    update.set(DBConsts.IS_DEL, true);
                    update.set("Status", -1);
                    updateCoupons.add(Pair.of(query, update));
                    entity.setThirdPartyItemID(activityCoupon.getActivityCouponNo());
                    DeletePutInCoupon.add(entity);
                } else if (coupon.getPutID() <= 0) {
                    if (coupon.getPutInCount() > 0) {
                        activityCoupon = ModelConverterUtil.toVo(coupon, InviteNewActivityCoupon.class);
                        activityCoupon.setActivityCouponNo(UUID.randomUUID().toString());
                        defaualVal(activityCoupon);
                        addCoupons.add(activityCoupon);
                        entity.setThirdPartyItemID(activityCoupon.getActivityCouponNo());
                        entity.setStoreCount(coupon.getPutInCount());
                        AddPutInCoupon.add(entity);
                    }
                } else if (coupon.getPutID() > 0) {
                    if (activityCoupon == null || coupon.getUpdatePutInCount() <= 0) {
                        continue;
                    }
                    Query query = (new Query()).addCriteria(Criteria.where(DBConsts.ID).is(activityCoupon.getId()));
                    entity.setStoreCount(coupon.getUpdatePutInCount());
                    entity.setThirdPartyItemID(activityCoupon.getActivityCouponNo());
                    update.inc("PutInCount", coupon.getUpdatePutInCount());
                    update.inc("RemainCount", coupon.getUpdatePutInCount());
                    updateCoupons.add(Pair.of(query, update));
                    UpdatePutInCoupon.add(entity);
                }
            }
            if (!CollectionUtils.isEmpty(AddPutInCoupon) || !CollectionUtils.isEmpty(UpdatePutInCoupon) || !CollectionUtils.isEmpty(DeletePutInCoupon)) {
                var requestModel = new PutInCouponsParam();
                requestModel.setMallId(activity.getMallid());
                requestModel.setUserId(getCurrUser().getId());
                requestModel.setUserName(getCurrUser().getName());
                requestModel.setAddPutInCoupon(AddPutInCoupon);
                requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
                requestModel.setDeletePutInCoupon(DeletePutInCoupon);
                var putInRes = clientCoupon.putInCouponBatch(requestModel);
                if (putInRes.getCode() == 1) {
                    if (StringUtils.isNotEmpty(putInRes.getData().getFailKey())) {
                        throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                    }
                    if (addCoupons.size() > 0) { //新增需要 更新 投放ID
                        putInRes.getData().getItemResult().forEach((key, val) -> {
                            var putInCoupon = addCoupons.stream().filter(item -> item.getRuleID() == val.getCardVoucherRuleID()).findFirst().orElse(null);
                            if (putInCoupon != null) {
                                putInCoupon.setPutID(val.getPutInID());
                                putInCoupon.setActivityId(activity.getId());
                                putInCoupon.setStatus(1);
                                putInCoupon.setMallid(activity.getMallid());
                            }
                        });
                    }
                    inviteNewActivityCouponRepository.bulkOps(addCoupons, updateCoupons);
                } else {
                    return new BizResult(0, String.format("券投放失败：%s", putInRes.getMessage()));
                }
            }
            //endregion
        }
        return new BizResult();
    }

    /**
     * 获取详情
     *
     * @param request
     * @return
     */
    public BizResult<InviteNewActivityDto> getInviteNewActivity(IdRequest request) {
        var activity = inviteNewActivityRepository.getActivity(request.getMallID(), request.getId());
        if (activity == null) {
            return new BizResult(0, "活动不存在");
        }
        var data = ModelConverterUtil.toVo(activity, InviteNewActivityDto.class);
        //region 查询券信息
        try {
            List<Long> ruleIds = new ArrayList<>();
            if (data.getReceiveReward() != null && !CollectionUtils.isEmpty(data.getReceiveReward().getCouponRuleList())) {
                var receive_list = data.getReceiveReward().getCouponRuleList().stream().map(x -> x.getRuleID()).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(receive_list)) {
                    ruleIds.addAll(receive_list);
                }
            }
            if (data.getWriteOffReward() != null && !CollectionUtils.isEmpty(data.getWriteOffReward().getCouponRuleList())) {
                var receive_list = data.getWriteOffReward().getCouponRuleList().stream().map(x -> x.getRuleID()).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(receive_list)) {
                    ruleIds.addAll(receive_list);
                }
            }
            if (!CollectionUtils.isEmpty(ruleIds)) {
                List<GetCouponRuleListParam.GetCouponRuleList_In> list_new = ruleIds.stream().map(new Function<Long, GetCouponRuleListParam.GetCouponRuleList_In>() {
                    @Override
                    public GetCouponRuleListParam.GetCouponRuleList_In apply(Long ruleId) {
                        GetCouponRuleListParam.GetCouponRuleList_In map = new GetCouponRuleListParam.GetCouponRuleList_In();
                        map.CVRID = ruleId;
                        return map;
                    }
                }).collect(Collectors.toList());
                var ruleInList = new GetCouponRuleListParam();
                ruleInList.GetCouponRuleInList = list_new;
                var rulesRes = clientCoupon.GetCouponRuleList(ruleInList);
                if (rulesRes.getCode() == 1) {
                    for (var ruleCoupon : rulesRes.getData().GetCouponRuleOutList) {
                        if (data.getReceiveReward() != null && !CollectionUtils.isEmpty(data.getReceiveReward().getCouponRuleList())) {
                            var inviteCoupon = data.getReceiveReward().getCouponRuleList().stream().filter(item -> item.getRuleID() == ruleCoupon.ID).findFirst().orElse(null);
                            if (inviteCoupon != null) {
                                inviteCoupon.setStoreCount(ruleCoupon.StoreCount);
                                inviteCoupon.setStoreOverCount(ruleCoupon.StoreOverGount);
                                inviteCoupon.setName(ruleCoupon.Name);
                                inviteCoupon.setType(ruleCoupon.Type);
                                inviteCoupon.setTypeName(CommonEnum.getEnum(ruleCoupon.Type, CardVoucherType.class).getDesc());
                            }
                        }
                        if (data.getWriteOffReward() != null && !CollectionUtils.isEmpty(data.getWriteOffReward().getCouponRuleList())) {
                            var inviteCoupon = data.getWriteOffReward().getCouponRuleList().stream().filter(item -> item.getRuleID() == ruleCoupon.ID).findFirst().orElse(null);
                            if (inviteCoupon != null) {
                                inviteCoupon.setStoreCount(ruleCoupon.StoreCount);
                                inviteCoupon.setStoreOverCount(ruleCoupon.StoreOverGount);
                                inviteCoupon.setName(ruleCoupon.Name);
                                inviteCoupon.setType(ruleCoupon.Type);
                                inviteCoupon.setTypeName(CommonEnum.getEnum(ruleCoupon.Type, CardVoucherType.class).getDesc());
                            }
                        }

                    }
                }
            }

        } catch (Exception ex) {

        }
        //endregion
        //region 查询投放信息
        try {
            List<Long> putIds = new ArrayList<>();
            if (data.getReceiveReward() != null && !CollectionUtils.isEmpty(data.getReceiveReward().getCouponRuleList())) {
                var receive_list = data.getReceiveReward().getCouponRuleList().stream().map(x -> x.getPutID()).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(receive_list)) {
                    putIds.addAll(receive_list);
                }
            }
            if (data.getWriteOffReward() != null && !CollectionUtils.isEmpty(data.getWriteOffReward().getCouponRuleList())) {
                var receive_list = data.getWriteOffReward().getCouponRuleList().stream().map(x -> x.getPutID()).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(receive_list)) {
                    putIds.addAll(receive_list);
                }
            }
            if (!CollectionUtils.isEmpty(putIds)) {
                var putList = new GetPutListByIDsParam();
                putList.PICMIDList = putIds;
                putList.MallID = activity.getMallid();
                var putsRes = clientCoupon.GetPutListByIDs(putList);
                if (putsRes.getCode() == 1 && !CollectionUtils.isEmpty(putsRes.getData())) {
                    for (var putCoupon : putsRes.getData()) {
                        if (data.getReceiveReward() != null && !CollectionUtils.isEmpty(data.getReceiveReward().getCouponRuleList())) {
                            var inviteCoupon = data.getReceiveReward().getCouponRuleList().stream().filter(item -> item.getPutID() == putCoupon.ID).findFirst().orElse(null);
                            if (inviteCoupon != null) {
                                inviteCoupon.setPutInCount(putCoupon.StoreCount);
                                inviteCoupon.setRemainCount(putCoupon.StoreOverGount);
                            }
                        }
                        if (data.getWriteOffReward() != null && !CollectionUtils.isEmpty(data.getWriteOffReward().getCouponRuleList())) {
                            var inviteCoupon = data.getWriteOffReward().getCouponRuleList().stream().filter(item -> item.getPutID() == putCoupon.ID).findFirst().orElse(null);
                            if (inviteCoupon != null) {
                                inviteCoupon.setPutInCount(putCoupon.StoreCount);
                                inviteCoupon.setRemainCount(putCoupon.StoreOverGount);
                            }
                        }

                    }
                }
            }
        } catch (Exception ex) {

        }
        //endregion
        return new BizResult<>(data);
    }

    /**
     * 更新活动状态
     *
     * @param request
     * @return
     */
    public BizResult updateInviteNewActivityStatus(UpdateStatusRequest request) {
        if (request.getStatus() != 0 && request.getStatus() != 1 && request.getStatus() != -1) {
            return new BizResult(0, "参数异常");
        }
        var activity = inviteNewActivityRepository.getActivity(request.getMallID(), request.getId());
        if (activity == null) {
            return new BizResult(0, "活动不存在");
        }
        if (!inviteNewActivityRepository.updateStatus(request.getStatus(), request.getId())) {
            return new BizResult(0, "更新失败");
        }
        asyncService.asyncDo(() -> {
            if (request.getStatus() == -1) {//删除并删除券
                //region 删除券
                var coupons = inviteNewActivityCouponRepository.getCoupons(request.getMallID(), request.getId());
                List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
                if (!CollectionUtils.isEmpty(coupons)) {
                    for (InviteNewActivityCoupon coupon : coupons) {
                        if (coupon.getPutID() > 0) {
                            PutInCouponEntity entity = new PutInCouponEntity();
                            entity.setId(coupon.getPutID());
                            entity.setType(coupon.getType() == 0 ? 1 : coupon.getType());
                            entity.setPutInChannelID(invitePutInChannelID);
                            entity.setThirdPartyID(String.valueOf(activity.getId()));
                            entity.setThirdPartyItemID(String.format("%s_%s_%s_%s", String.valueOf(activity.getId()), coupon.getId(), coupon.getRuleID(), coupon.getShopId()));
                            entity.setThirdPartyName(activity.getName());
                            DeletePutInCoupon.add(entity);
                        }
                    }
                }
                if (activity.getReceiveReward() != null && activity.getReceiveReward().isHasRewardCoupon() && !CollectionUtils.isEmpty(activity.getReceiveReward().getCouponRuleList())) {
                    for (PutInCoupon coupon : activity.getReceiveReward().getCouponRuleList()) {
                        if (coupon.getPutID() > 0) {
                            PutInCouponEntity entity = new PutInCouponEntity();
                            entity.setId(coupon.getPutID());
                            entity.setType(coupon.getType() == 0 ? 1 : coupon.getType());
                            entity.setPutInChannelID(invitePutInChannelID);
                            entity.setThirdPartyID(String.valueOf(activity.getId()));
                            entity.setThirdPartyItemID(String.format("%s_ReceiveReward_%s", StringUtils.isEmpty(activity.getActivityNo()) ? activity.getId() : activity.getActivityNo(), coupon.getRuleID()));
                            entity.setThirdPartyName(activity.getName());
                            DeletePutInCoupon.add(entity);
                        }
                    }
                }
                if (activity.getWriteOffReward() != null && activity.getWriteOffReward().isHasRewardCoupon() && !CollectionUtils.isEmpty(activity.getWriteOffReward().getCouponRuleList())) {
                    for (PutInCoupon coupon : activity.getReceiveReward().getCouponRuleList()) {
                        if (coupon.getPutID() > 0) {
                            PutInCouponEntity entity = new PutInCouponEntity();
                            entity.setId(coupon.getPutID());
                            entity.setType(coupon.getType() == 0 ? 1 : coupon.getType());
                            entity.setPutInChannelID(invitePutInChannelID);
                            entity.setThirdPartyID(String.valueOf(activity.getId()));
                            entity.setThirdPartyItemID(String.format("%s_WriteOffReward_%s", StringUtils.isEmpty(activity.getActivityNo()) ? activity.getId() : activity.getActivityNo(), coupon.getRuleID()));
                            entity.setThirdPartyName(activity.getName());
                            DeletePutInCoupon.add(entity);
                        }
                    }
                }
                if (!CollectionUtils.isEmpty(DeletePutInCoupon)) {
                    for (PutInCouponEntity coupon : DeletePutInCoupon) {
                        var requestModel = new PutInCouponsParam();
                        requestModel.setMallId(request.getMallID());
                        requestModel.setUserId(getCurrUser().getId());
                        requestModel.setUserName(getCurrUser().getName());
                        requestModel.setDeletePutInCoupon(new ArrayList<>() {{
                            add(coupon);
                        }});
                        requestModel.setUpdatePutInCoupon(new ArrayList<>());
                        requestModel.setAddPutInCoupon(new ArrayList<>());
                        var putInRes = clientCoupon.putInCouponBatch(requestModel);
                    }
                }
                //endregion
            }
        });
        return new BizResult();
    }
    //endregion
    //region  券相关

    /**
     * 获取活动券列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<InviteNewActivityCouponDto>> getInviteNewActivityCouponList(InviteNewActivityCouponListRequest request) {
        return new BizResult<>(inviteNewActivityCouponRepository.getActivityCouponList(request));
    }

    /**
     * 获取商户券信息
     *
     * @return
     */
    public BizResult<InviteNewActivityCouponDto> getInviteNewActivityCoupon(IdRequest request) {
        var coupon = inviteNewActivityCouponRepository.getCoupon(request.getMallID(), request.getId());
        if (coupon == null) {
            return new BizResult<>(0, "券不存在");
        }
        var data = ModelConverterUtil.toVo(coupon, InviteNewActivityCouponDto.class);
        //region 查询券信息
        try {
            if (data.getPutID() > 0) {
                //region 查询券信息
                List<GetCouponRuleListParam.GetCouponRuleList_In> list_new = new ArrayList<>();
                GetCouponRuleListParam.GetCouponRuleList_In map = new GetCouponRuleListParam.GetCouponRuleList_In();
                map.CVRID = data.getRuleID();
                list_new.add(map);
                var ruleInList = new GetCouponRuleListParam();
                ruleInList.GetCouponRuleInList = list_new;
                var rulesRes = clientCoupon.GetCouponRuleList(ruleInList);
                if (rulesRes.getCode() == 1) {
                    for (var ruleCoupon : rulesRes.getData().GetCouponRuleOutList) {
                        if (data.getRuleID() == ruleCoupon.ID) {
                            data.setStoreCount(ruleCoupon.StoreCount);
                            data.setStoreOverCount(ruleCoupon.StoreOverGount);
                            data.setCouponName(ruleCoupon.Name);
                            data.setCouponSubtitle(ruleCoupon.Subtitle);
                            data.setType(ruleCoupon.Type);
                            data.setRuleNo(ruleCoupon.RuleNo);
                            data.setTypeName(CommonEnum.getEnum(ruleCoupon.Type, CardVoucherType.class).getDesc());
                        }
                    }
                }
                //endregion
                //region 查询投放信息
                List<Long> putIds = new ArrayList<>();
                putIds.add(data.getPutID());
                if (!CollectionUtils.isEmpty(putIds)) {
                    var putList = new GetPutListByIDsParam();
                    putList.PICMIDList = putIds;
                    putList.MallID = coupon.getMallid();
                    var putsRes = clientCoupon.GetPutListByIDs(putList);
                    if (putsRes.getCode() == 1 && !CollectionUtils.isEmpty(putsRes.getData())) {
                        for (var putCoupon : putsRes.getData()) {
                            if (data.getPutID() == putCoupon.ID) {
                                data.setPutInCount(putCoupon.StoreCount);
                                data.setRemainCount(putCoupon.StoreOverGount);
                            }
                        }
                    }
                }
                //endregion
            }

        } catch (Exception ex) {

        }
        try {
            if (data.getShopId() > 0) {
                GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
                getShopInfoRequest.MallID = coupon.getMallid();
                getShopInfoRequest.ShopID = coupon.getShopId();
                getShopInfoRequest.IsIgoredStatus = true;
                var mallres = mallClient.GetShopInfo(getShopInfoRequest);
                if (mallres.getCode() == 1 && mallres.getData() != null) {
                    data.setShopName(mallres.getData().ShopName);
                    data.setShopLogo(mallres.getData().Logo);
                    data.setShopPhoto(mallres.getData().Photo);
                }
            }
        } catch (Exception ex) {

        }
        //endregion
        return new BizResult<>(data);
    }

    /**
     * 添加商户券信息
     *
     * @return
     */
    public BizResult addInviteNewActivityCoupon(UpdateInviteNewActivityCouponRequest request) {
        var activity = inviteNewActivityRepository.getActivity(request.getMallID(), request.getActivityId());
        if (activity == null) {
            return new BizResult(0, "活动不存在");
        }
        if (inviteNewActivityCouponRepository.existsByShopId(activity.getId(), request.getShopId())) {
            return new BizResult(0, "此邀新活动下已存在【".concat(request.getShopName()).concat("】商户"));
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        InviteNewActivityCoupon coupon = ModelConverterUtil.toVo(request, InviteNewActivityCoupon.class);
        coupon.setMallid(activity.getMallid());
        defaualVal(coupon);
        coupon.setActivityCouponNo(UUID.randomUUID().toString());
        List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
        //region 券模板
        PutInCouponEntity entity = new PutInCouponEntity();
        //投放券类型
        entity.setType(request.getType());
        entity.setPutInChannelID(invitePutInChannelID);
        entity.setCardVoucherRuleID(coupon.getRuleID());
        entity.setThirdPartyID(String.valueOf(activity.getId()));
        entity.setIsEPMaxGetInfinite(true);
        entity.setIsEDMaxGetInfinite(true);
        entity.setIsEPEDMaxGetInfinite(true);
        entity.setThirdPartyName(activity.getName());
        entity.setThirdPartyItemID(coupon.getActivityCouponNo());
        entity.setStoreCount(coupon.getPutInCount());
        //endregion
        AddPutInCoupon.add(entity);
        var requestModel = new PutInCouponsParam();
        requestModel.setMallId(activity.getMallid());
        requestModel.setUserId(getCurrUser().getId());
        requestModel.setUserName(getCurrUser().getName());
        requestModel.setAddPutInCoupon(AddPutInCoupon);
        requestModel.setDeletePutInCoupon(new ArrayList<>());
        requestModel.setUpdatePutInCoupon(new ArrayList<>());
        var putInRes = clientCoupon.putInCouponBatch(requestModel);
        if (putInRes.getCode() == 1) {
            if (StringUtils.isNotEmpty(putInRes.getData().getFailKey())) {
                throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
            }
            putInRes.getData().getItemResult().forEach((key, val) -> {
                if (coupon.getRuleID() == val.getCardVoucherRuleID()) {
                    coupon.setPutID(val.getPutInID());
                    coupon.setStatus(1);
                }
            });
            var couponRes = inviteNewActivityCouponRepository.saveEntity(coupon);
            if (couponRes == null) {
                return new BizResult(0, "操作失败");
            }
        } else {
            return new BizResult(0, String.format("券投放失败：%s", putInRes.getMessage()));
        }
        return new BizResult();
    }

    /**
     * 更新商户券信息
     *
     * @param request
     * @return
     */
    public BizResult updateInviteNewActivityCoupon(UpdateInviteNewActivityCouponRequest request) {
        var activity = inviteNewActivityRepository.getActivity(request.getMallID(), request.getActivityId());
        if (activity == null) {
            return new BizResult(0, "活动不存在");
        }
        var coupon = inviteNewActivityCouponRepository.getCoupon(request.getMallID(), request.getId());
        if (coupon == null) {
            return new BizResult<>(0, "券不存在");
        }
        if (request.getUpdatePutInCount() != 0) {//更新券投放
            List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
            //region 券模板
            PutInCouponEntity entity = new PutInCouponEntity();
            //投放券类型
            entity.setId(coupon.getPutID());
            entity.setType(request.getType());
            entity.setPutInChannelID(invitePutInChannelID);
            entity.setCardVoucherRuleID(coupon.getRuleID());
            entity.setThirdPartyID(String.valueOf(activity.getId()));
            entity.setIsEPMaxGetInfinite(true);
            entity.setIsEDMaxGetInfinite(true);
            entity.setIsEPEDMaxGetInfinite(true);
            entity.setThirdPartyName(activity.getName());
            entity.setThirdPartyItemID(coupon.getActivityCouponNo());
            entity.setStoreCount(request.getUpdatePutInCount());
            //endregion
            UpdatePutInCoupon.add(entity);
            var requestModel = new PutInCouponsParam();
            requestModel.setMallId(activity.getMallid());
            requestModel.setUserId(getCurrUser().getId());
            requestModel.setUserName(getCurrUser().getName());
            requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
            requestModel.setDeletePutInCoupon(new ArrayList<>());
            requestModel.setAddPutInCoupon(new ArrayList<>());
            var putInRes = clientCoupon.putInCouponBatch(requestModel);
            if (putInRes.getCode() == 1) {
                if (StringUtils.isNotEmpty(putInRes.getData().getFailKey())) {
                    throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                }
            } else {
                return new BizResult(0, String.format("券投放失败：%s", putInRes.getMessage()));
            }
        }
        var couponRes = inviteNewActivityCouponRepository.updateCoupon(request);
        if (couponRes == null) {
            return new BizResult<>(0, "更新失败");
        }
        return new BizResult();
    }

    /**
     * 更新活动状态
     *
     * @param request
     * @return
     */
    public BizResult updateInviteNewActivityCouponStatus(UpdateStatusRequest request) {

        var coupon = inviteNewActivityCouponRepository.getCoupon(request.getMallID(), request.getId());
        if (coupon == null) {
            return new BizResult<>(0, "券不存在");
        }
        var activity = inviteNewActivityRepository.getActivity(request.getMallID(), coupon.getActivityId());
        if (activity == null) {
            return new BizResult(0, "活动不存在");
        }
        if (!inviteNewActivityCouponRepository.updateStatus(request.getStatus(), request.getId())) {
            return new BizResult(0, "更新失败");
        }
        if (request.getStatus() == -1) {//删除并删除券
            //region 删除券
            try {
                if (coupon.getPutID() > 0) {
                    List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
                    PutInCouponEntity entity = new PutInCouponEntity();
                    entity.setId(coupon.getPutID());
                    entity.setPutInChannelID(invitePutInChannelID);
                    entity.setThirdPartyID(String.valueOf(activity.getId()));
                    entity.setThirdPartyItemID(coupon.getActivityCouponNo());
                    entity.setThirdPartyName(activity.getName());
                    entity.setType(0);
                    DeletePutInCoupon.add(entity);
                    var requestModel = new PutInCouponsParam();
                    requestModel.setMallId(request.getMallID());
                    requestModel.setUserId(getCurrUser().getId());
                    requestModel.setUserName(getCurrUser().getName());
                    requestModel.setDeletePutInCoupon(DeletePutInCoupon);
                    requestModel.setUpdatePutInCoupon(new ArrayList<>());
                    requestModel.setAddPutInCoupon(new ArrayList<>());
                    var putInRes = clientCoupon.putInCouponBatch(requestModel);
                    if (putInRes.getCode() == 1) {
                        if (StringUtils.isNotEmpty(putInRes.getData().getFailKey())) {
                            inviteNewActivityCouponRepository.updateStatus(activity.getStatus(), request.getId());
                            throw new BizException(0, String.format("券删除失败：%s", putInRes.getMessage()));
                        }
                    } else {
                        inviteNewActivityCouponRepository.updateStatus(activity.getStatus(), request.getId());
                        return new BizResult(0, String.format("券投放失败：%s", putInRes.getMessage()));
                    }
                }
            } catch (Exception ex) {
                inviteNewActivityCouponRepository.updateStatus(activity.getStatus(), request.getId());
                return new BizResult(0, String.format("券投放失败：%s", ex.getMessage()));
            }

            //endregion
        }
        return new BizResult();
    }
    //endregion
    //region 获取商户信息

    /**
     * 获取商户信息
     *
     * @param request
     * @return
     */
    public BizResult<ShopInfoDto> getShopInfo(IdRequest request) {
        GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
        getShopInfoRequest.MallID = request.getMallID();
        getShopInfoRequest.ShopID = request.getId();
        getShopInfoRequest.IsIgoredStatus = true;
        ShopInfoDto data = new ShopInfoDto();
        var mallres = mallClient.GetShopInfo(getShopInfoRequest);
        if (mallres.getCode() == 1 && mallres.getData() != null) {
            data.setShopId(mallres.getData().ShopID);
            data.setShopName(mallres.getData().ShopName);
            data.setShopLogo(mallres.getData().Logo);
            data.setShopPhoto(mallres.getData().Photo);
        } else {
            return new BizResult<>(0, mallres.getMessage());
        }
        return new BizResult<>(data);
    }

    //endregion
    //region 领取记录
    public BizResult<Pager<InviteNewRecordDto>> getInviteNewRecordList(ReceiverRecordListRequest request) {
        var result = inviteNewRecordRepository.getInviteNewRecordList(request);

        if (!CollectionUtils.isEmpty(result.getData())) {
            var data = result.getData();
            List<Long> Ids = data.stream().map(x -> x.getActivityCouponId()).collect(Collectors.toList());
            var list = inviteNewActivityCouponRepository.getCoupons(request.getMallID(), Ids);
            if (!CollectionUtils.isEmpty(list)) {
                for (InviteNewRecordDto record : data) {
                    var coupon = list.stream()
                            .filter(x -> x.getId() == record.getActivityCouponId())
                            .findFirst().orElse(null);
                    if (coupon != null) {
                        record.setShopId(coupon.getShopId());
                        record.setShopName(coupon.getShopName());
                    }

                }
                result.setData(data);
            }
        }
        return new BizResult<>(result);
    }
    //endregion
    //endregion

    //region 员工券
    @Autowired
    private EmployeeRepository employeeRepository;

    @Autowired
    private EmployeeReceiveCouponRecordRepository employeeReceiveCouponRecordRepository;

    /**
     * 提交保级记录
     *
     * @param request
     * @return
     */
    public BizResult importEmployee(ImportEmployeeRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var xtdRelegationRecord = new XTDRelegationRecord();
        xtdRelegationRecord.setMallid(request.getMallID());
        xtdRelegationRecord.setCreateTime(LocalDateTime.now());
        xtdRelegationRecord.setCreator(currentUser.getName());
        xtdRelegationRecord.setCreatorId(currentUser.getId());
        xtdRelegationRecord.setUpdateTime(LocalDateTime.now());
        xtdRelegationRecord.setUpdator(currentUser.getName());
        xtdRelegationRecord.setUpdatorId(currentUser.getId());
        xtdRelegationRecord.setFileName(request.getFileName());
        xtdRelegationRecord.setFileUrl(request.getFileUrl());
        xtdRelegationRecord.setProcessingStatus(ProcessingStatusEnum.UNENFORCED.getCode());
        xtdRelegationRecord.setIsDel(false);
        xtdRelegationRecord.setType(3);
        xtdRelegationRecord.setLogs(new ArrayList<>() {{
            add(new OperateLog(currentUser.getId(), currentUser.getName(), LocalDateTime.now(), "添加导入记录"));
        }});
        xtdRelegationRecordRepository.saveEntity(xtdRelegationRecord);
        asyncService.asyncDo(() -> {
            relegationImportEmployee(xtdRelegationRecord);
        });
        return new BizResult();
    }

    /**
     * 执行导入员工
     *
     * @param record
     */
    @Async
    public void relegationImportEmployee(XTDRelegationRecord record) {
        try {
            //region 读取文件获取表格数据
            URL url = new URL(record.getFileUrl());
            String extension = FilenameUtils.getExtension(url.getPath()).toLowerCase();
            // 根据文件扩展名判断Excel类型
            ExcelTypeEnum excelType;
            switch (extension) {
                case "xlsx":
                    excelType = ExcelTypeEnum.XLSX;
                    break;
                case "xls":
                    excelType = ExcelTypeEnum.XLS;
                    break;
                default:
                    throw new IllegalArgumentException("不支持的文件类型: " + extension);
            }
            //endregion
            try (InputStream inputStream = url.openStream()) {
                List<EmployeeExcelDto> dataList = EasyExcel.read(inputStream)
                        .excelType(excelType)  // 设置Excel类型
                        .head(EmployeeExcelDto.class)
                        .sheet()
                        .doReadSync();
                //region 处理数据
                if (CollectionUtils.isEmpty(dataList)) {
                    xtdRelegationRecordRepository
                            .updateStatus(record.getId(),
                                    ProcessingStatusEnum.EXE_FAIL.getCode(),
                                    new OperateLog(0, "System", LocalDateTime.now(), "读取表格数据：".concat("未读取到可用数据"))
                                    , null, null);
                } else {
                    long successCount = 0l;
                    long count = 0l;
                    for (var data : dataList) {
                        count++;
                        if (StringUtils.isEmpty(data.getWorkNumber())) {
                            data.setRemarks("员工工号为空");
                            continue;
                        }
                        if (StringUtils.isEmpty(data.getIdCardLastSixDigits())) {
                            data.setRemarks("身份证后六位为空");
                            continue;
                        }
                        if (employeeRepository.exists(record.getMallid(), data.getWorkNumber())) {
                            data.setRemarks("员工工号已存在");
                            continue;
                        }
                        Employee employee = new Employee();
                        employee.setWorkNumber(data.getWorkNumber());
                        employee.setIdCardLastSixDigits(data.getIdCardLastSixDigits());
                        employee.setCreator(record.getCreator());
                        employee.setIsDel(false);
                        employee.setMallid(record.getMallid());
                        employee.setCreateTime(LocalDateTime.now());
                        employee.setCreatorId(record.getCreatorId());
                        employeeRepository.saveEntity(employee);
                        data.setRemarks("成功");
                        successCount++;
                    }
                    //region 上传结果文件
                    try {
                        var resultUrl = commonUploadUtil.upload(dataList, record.getFileName(), EmployeeExcelDto.class);
                        xtdRelegationRecordRepository
                                .updateStatus(record.getId(), ProcessingStatusEnum.EXE_SUCCESS.getCode(),
                                        new OperateLog(0, "System", LocalDateTime.now(), "读取表格数据：".concat("未读取到可用数据")),
                                        count, successCount, resultUrl
                                );
                    } catch (Exception ex) {
                        xtdRelegationRecordRepository
                                .updateStatus(record.getId(), ProcessingStatusEnum.EXE_FAIL.getCode(),
                                        new OperateLog(0, "System", LocalDateTime.now(), "读取表格数据：".concat("未读取到可用数据")),
                                        count, successCount
                                );
                    }
                    //endregion
                }
                //endregion
            } catch (Exception ex) {
                xtdRelegationRecordRepository
                        .updateStatus(record.getId(), ProcessingStatusEnum.EXE_FAIL.getCode(),
                                new OperateLog(0, "System", LocalDateTime.now(), "读取表格数据：".concat("未读取到可用数据")),
                                null, null
                        );
            }
        } catch (Exception ex) {
            xtdRelegationRecordRepository
                    .updateStatus(record.getId(), ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "加载文件失败"),
                            null, null
                    );
        }
    }

    /**
     * 获取员工分页数据
     *
     * @return
     */
    public BizResult<Pager<EmployeeDto>> getEmployeePage(EmployeePageRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (StringUtils.isNotEmpty(request.getWorkNumber())) {
            criteria = criteria.and("WorkNumber").is(request.getWorkNumber());
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var result = employeeRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, EmployeeDto.class, sortFunction, null);
        return new BizResult<>(result);
    }

    /**
     * 员工券领取记录
     *
     * @return
     */
    public BizResult<Pager<EmployeeReceiveCouponRecordDto>> getEmployeeReceiveCouponRecordPage(EmployeeReceiveCouponRecordPageRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (StringUtils.isNotEmpty(request.getWorkNumber())) {
            criteria = criteria.and("WorkNumber").is(request.getWorkNumber());
        }
        if (StringUtils.isNotEmpty(request.getMobile())) {
            criteria.and("Mobile").is(request.getMobile());
        }
        Criteria cri = null;
        if (request.getCreateTimeStart() != null) {
            cri = Criteria.where(DBConsts.UPDATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if (cri == null) {
                cri = Criteria.where(DBConsts.UPDATE_TIME).lt(request.getCreateTimeEnd());
            } else {
                cri.lt(request.getCreateTimeEnd());
            }
        }
        if (cri != null) {
            criteria.andOperator(cri);
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var result = employeeReceiveCouponRecordRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, EmployeeReceiveCouponRecordDto.class, sortFunction, null);
        return new BizResult<>(result);

    }

    /**
     * 删除
     *
     * @param request
     * @return
     */
    public BizResult deleteEmployee(UpdateStatusRequest request) {
        Employee employee = new Employee();
        employee.setMallid(request.getMallID());
        employee.setId(request.getId());
        defaualVal(employee);
        var result = employeeRepository.delete(employee);
        if (result == null) {
            return new BizResult(0, "操作失败");
        }
        return new BizResult();
    }
    //endregion


    //region 朗廷活动记录列表
    public BizResult<Pager<GetActivityRecordResponse>> GetActivityRecordList(GetActivityRecordRequest request) {
        return new BizResult<>(memberRecordRepository.getActivityRecordList(request));
    }

    /**
     * 逻辑删除朗廷活动记录
     *
     * @param request
     * @return
     */
    public BizResult deleteActivityRecord(DeleteActivityRecordRequest request) {
        if (StringUtils.isEmpty(request.getRecordNo())) {
            return new BizResult(0, "记录编号不能为空");
        }

        // 检查记录是否存在
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("RecordNo").is(request.getRecordNo());

        var record = memberRecordRepository.queryOne(criteria);
        if (record == null) {
            return new BizResult(0, "记录不存在");
        }

        // 执行逻辑删除
        boolean result = memberRecordRepository.deleteActivityRecord(record.getId(), request.getMallID());
        if (result) {
            return BizResultUtil.success("删除成功");
        } else {
            return BizResultUtil.fail(0, "删除失败");
        }
    }
    //endregion

    //region 车牌绑定功能

    @Autowired
    private ThirdApi thirdApi;
    /**
     * 绑定车牌
     */
    public BizResult bindCar(BindCarRequest request) {
        if(StringUtils.isEmpty(request.getPlateNo())){
            return new BizResult(0,"参数异常");
        }
        if(request.getPlateNo().contains(" ")){
            return new BizResult(0,"请检查车牌号是否输入正确");
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        try {
            //region 获取用户信息
            var mallCardRes = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile()));
            if (mallCardRes.getCode() != 1) {
                throw new BizException(mallCardRes.getCode(), mallCardRes.getMessage());
            }
            long userId = mallCardRes.getData().getUID();
            //endregion
            //region 获取卡等级配置
            var extConfig = customExtConfigClient.
                    GetMallExtentionConfig(new GetMallExtentionConfigRequest("XTD_BindCar_Card_Config",12152L));
            ObjectMapper mapper = new ObjectMapper();
            try {
                var cardConfig= mapper.readValue(extConfig.getData().getConfigValue(), new TypeReference<Map<String, String>>() {
                });
                if(!mallCardRes.getData().getCardCode().equals(cardConfig.get("CardCode"))){
                    return new BizResult(0,"当前会员是"+mallCardRes.getData().getCardTitle()+",只有"+cardConfig.get("CardTitle")+"才可以参加");
                }
            } catch (Exception e) {
                throw new BizException(0, "功能异常");
            }
            //endregion
            //region 获取是否是当前会籍
            var thirdRes=thirdApi.AnyMallCard(new AnyRequest() {
                {
                    setMallID(request.getMallID());
                    setMethod("GetMemberHjProject");
                    setArgs(Arrays.asList(mallCardRes.getData().getRefID()));
                }
            });
            if(thirdRes.getCode()==1){
                ObjectMapper objectMapper = new ObjectMapper();
                try {
                    var memberHjProject= objectMapper.readValue(thirdRes.getData(), MemberHjProjectDto.class);
                    if(memberHjProject.getHjMallId()==null){
                        return new BizResult(0,"获取会员会籍失败");
                    }else if(!memberHjProject.getHjMallId().equals(request.getMallID())){
                        return new BizResult(0,"该会员的会籍不属于当前商场");
                    }
                }catch (Exception ex)
                {
                    return new BizResult(0,"获取会员会籍失败");
                }
            }else{
                return new BizResult(thirdRes.getCode(),thirdRes.getMessage());
            }
            //endregion
            //region 获取集团ID（通过商场ID）
            var getMallInfoRequest = new GetMallInfoRequest();
            getMallInfoRequest.setMallid(request.getMallID());
            var mallRes = mallClient.GetMallInfo(getMallInfoRequest);
            if (mallRes.getCode() != 1) {
                throw new BizException(mallRes.getCode(), mallRes.getMessage());
            }
            long groupId = mallRes.getData().GroupID;
            //endregion
            //region 获取配置
            var setting = xtdBindCarSettingRepository.getSetting(groupId,1);
            if(setting==null){
                setting=new XTDBindCarSetting(){
                    {
                        setBindCarNumber(2);
                        setPlateNoBindUserNumberLimited(2);
                        setYearNumberLimited(2);
                    }
                };
            }
            //endregion
            //region 判断车牌被绑定的数量
            var bindPlateNos = xtdBindCarRepository.queryByPlateNoAndUserIdAndGroupId(groupId, request.getCarInputType(), request.getPlateNo(),userId);
            if(!CollectionUtils.isEmpty(bindPlateNos)){
                //region 检查当前用户是否已绑定该车牌
                var existingBind = bindPlateNos.stream().anyMatch(item->item.getUserId()==userId&&item.getPlateNo().equals(request.getPlateNo()));
                if (existingBind) {
                    return new BizResult(0, "该车牌已绑定");
                }
                //endregion
                //region 每个车牌的用户绑定数
                var userIdDistinct= bindPlateNos.stream().filter(x->x.getPlateNo().equals(request.getPlateNo()))
                        .map(XTDBindCar::getUserId)
                        .distinct().collect(Collectors.toList());
                if (userIdDistinct.size()>=setting.getPlateNoBindUserNumberLimited()) {
                    return new BizResult(0, "一个车牌最多可绑定"+setting.getPlateNoBindUserNumberLimited()+"个会员");
                }
                //endregion
                //region 每个用户的车牌绑定数
                var plateNoDistinct = bindPlateNos.stream().filter(x->x.getUserId()==userId)
                        .map(XTDBindCar::getPlateNo)
                        .distinct().collect(Collectors.toList());
                if (plateNoDistinct.size()>=setting.getBindCarNumber()) {
                    return new BizResult(0, "一个会员最多可绑定"+setting.getBindCarNumber()+"个车牌");
                }
                //endregion
            }
            //endregion
            //region 每年车牌的添加次数
             var startTime= LocalDateTime.of(LocalDateTime.now().getYear(),1,1,0,0,0);
             var queryCountByUserIdAndBinTime=xtdBindCarRepository.queryCountByUserIdAndBinTime(groupId,userId,
                     startTime, startTime.plusYears(1));
             if(queryCountByUserIdAndBinTime>=setting.getYearNumberLimited()){
                 return new BizResult(0, "会员达每年添加车牌次数限制:"+setting.getYearNumberLimited()+"次");
             }
            //endregion
            //region 初始化车牌绑定数据
            XTDBindCar newPlateNo = new XTDBindCar();
            // 商场集团信息
            newPlateNo.setMallId(request.getMallID());
            newPlateNo.setGroupId(groupId);
            newPlateNo.setMallName(mallRes.getData().MallName);
            // 用户信息（XTDBindCarRequest已包含）
            newPlateNo.setUserName(mallCardRes.getData().getUserName());
            newPlateNo.setMobile(request.getMobile());
            newPlateNo.setUserId(userId);
            // 车牌信息
            newPlateNo.setPlateNo(request.getPlateNo());
            newPlateNo.setBindTime(LocalDateTime.now());
            newPlateNo.setCarInputType(request.getCarInputType());
            newPlateNo.setHasBind(true);
            newPlateNo.setIsDel(false);
            newPlateNo.setSource(BindSourceEnum.CUSTOM_ADMIN.getCode());
            newPlateNo.setCreateTime(LocalDateTime.now());
            newPlateNo.setUpdateTime(LocalDateTime.now());
            newPlateNo.setBindOperator(currentUser.getName());
            newPlateNo.setBindOperatorId(currentUser.getId());
            // 设置默认值
            newPlateNo.setUnBindMallId(0L);
            newPlateNo.setUnBindType(0);
            newPlateNo.setUnBindRemarks("");
            newPlateNo.setUnBindOperatorId(0L);
            newPlateNo.setUnBindOperator("");
            //endregion
            var savedEntity = xtdBindCarRepository.saveEntity(newPlateNo);

            return new BizResult(savedEntity.getId());
        } catch (BizException e) {
            return new BizResult(e.getCode(), e.getMessage());
        } catch (Exception e) {
            return new BizResult(0, "绑定失败：" + e.getMessage());
        }
    }

    /**
     * 解绑车牌
     *
     * @return
     */
    public BizResult unBindCar(UnBindCarRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var bindCar = xtdBindCarRepository.queryById(request.getId());
        if (bindCar == null || !bindCar.isHasBind()) {
            return new BizResult(0, "没有可解绑的车牌");
        }
        var groupPlateNo = xtdBindCarRepository.getPlateNoByGroupId(bindCar.getGroupId(), bindCar.getUserId(), bindCar.getPlateNo());
        if (CollectionUtils.isEmpty(groupPlateNo)) {
            return new BizResult();
        }
        //region 解绑车牌
        XTDBindCar unBindPlateNo = new XTDBindCar();
        unBindPlateNo.setUnBindTime(LocalDateTime.now());
        unBindPlateNo.setUnBindMallId(bindCar.getMallId());
        unBindPlateNo.setUnBindType(1);
        unBindPlateNo.setHasBind(false);
        unBindPlateNo.setUnBindRemarks(request.getUnBindRemarks());
        unBindPlateNo.setUnBindOperator(currentUser.getName());
        unBindPlateNo.setUnBindOperatorId(currentUser.getId());
        xtdBindCarRepository.UnBind(bindCar.getId(), unBindPlateNo);
        //endregion
        return new BizResult();
    }
    /**
     * 获取车牌绑定列表
     *
     * @param request 请求参数
     * @return 车牌绑定列表
     */
    public BizResult<Pager<BindCarDto>> getBindCarList(BindCarListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false);
        if(request.getQueryMallId()!=null){
            criteria = criteria.and(DBConsts.MAll_ID).is(request.getQueryMallId());
        }
        if(request.getGroupId()!=null){
            criteria = criteria.and("GroupId").is(request.getGroupId());
        }
        if(request.getQueryMallId()==null&&request.getGroupId()==null){
            return new BizResult<>(0,"参数异常");
        }
        // 添加查询条件
        if (StringUtils.isNotEmpty(request.getPlateNo())) {
            criteria = criteria.and("PlateNo").is(request.getPlateNo());
        }
        if (StringUtils.isNotEmpty(request.getMobile())) {
            criteria = criteria.and("Mobile").is(request.getMobile());
        }
        if (request.getUserId() != null) {
            criteria = criteria.and("UserId").is(request.getUserId());
        }
        if (request.getHasBind() != null) {
            criteria = criteria.and("IsBind").is(request.getHasBind());
        }
        if (request.getBindTimeStart() != null && request.getBindTimeEnd() != null) {
            criteria = criteria.and("BindTime").gte(request.getBindTimeStart()).lt(request.getBindTimeEnd());
        } else if (request.getBindTimeEnd() != null) {
            criteria = criteria.and("BindTime").lt(request.getBindTimeEnd());
        } else if (request.getBindTimeStart() != null) {
            criteria = criteria.and("BindTime").gte(request.getBindTimeStart());
        }

        if (request.getUnBindTimeStart() != null && request.getUnBindTimeEnd() != null) {
            criteria = criteria.and("UnBindTime").gte(request.getUnBindTimeStart()).lt(request.getUnBindTimeEnd());
        } else if (request.getUnBindTimeEnd() != null) {
            criteria = criteria.and("UnBindTime").lt(request.getUnBindTimeEnd());
        } else if (request.getUnBindTimeStart() != null) {
            criteria = criteria.and("UnBindTime").gte(request.getUnBindTimeStart());
        }
        // 设置排序规则
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "BindTime"));

        // 执行分页查询
        var result = xtdBindCarRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                criteria,
                BindCarDto.class,
                sortFunction,
                null
        );
        return new BizResult<>(result);
    }
    //endregion

    //region XTD车牌绑定配置

    @Autowired
    private XTDBindCarSettingRepository xtdBindCarSettingRepository;
    /**
     * 获取XTD车牌绑定配置
     * @param request
     * @return
     */
    public BizResult<XTDBindCarSettingDto> getBindCarSetting(BindCarSettingRequest request) {
        var setting = xtdBindCarSettingRepository.getSetting(request.getProjectId(),request.getProjectType());
        if(setting==null){
            return new BizResult<>();
        }
        return  new BizResult<>(ModelConverterUtil.toVo(setting, XTDBindCarSettingDto.class));
    }

    /**
     * 更新XTD车牌绑定配置
     * @param request
     * @return
     */
    public BizResult updateBindCarSetting(UpdateBindCarSettingRequest request) {
        var newSetting = ModelConverterUtil.toVo(request, XTDBindCarSetting.class);
        defaualVal(newSetting);
        var setting = xtdBindCarSettingRepository.getSetting(request.getProjectId(), request.getProjectType());
        if (setting == null) {
            xtdBindCarSettingRepository.saveEntity(newSetting);
            if(newSetting.getId()<=0){
                return new BizResult(0,"添加配置失败");
            }
        }
        newSetting=xtdBindCarSettingRepository.updateSetting(newSetting);
        if(newSetting==null){
            return new BizResult(0,"更新配置失败");
        }
        return new BizResult();
    }
    //endregion

    //region 会籍审核
    @Autowired
    private  XTDHJAuditRecordRepository xtdhjAuditRecordRepository;


    /**
     * 获取会籍审核列表
     * @param request
     * @return
     */
    public BizResult<Pager<HJAuditRecordDto>> getHJAuditRecordPageList(HJAuditRecordPageRequest request){
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false);
        criteria = criteria.and("HJMallId").is(request.getMallID());
        // 添加查询条件
        if (StringUtils.isNotEmpty(request.getMobile())) {
            criteria = criteria.and("Mobile").is(request.getMobile());
        }
        if (request.getOriginalHJMallId()!=null) {
            criteria = criteria.and("OriginalHJMallId").is(request.getOriginalHJMallId());
        }
        // 设置排序规则
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        // 执行分页查询
        var result = xtdhjAuditRecordRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                criteria,
                HJAuditRecordDto.class,
                sortFunction,
                null
        );
        return new BizResult<>(result);
    }
    /**
     * 审核
     * @param request
     * @return
     */
    public BizResult updateAuditRecord(@RequestBody UpdateAuditRecordRequest request){
        if(request.getAuditStatus()!=1&&request.getAuditStatus()!=-1){
            return new BizResult(0,"参数异常");
        }
        var record=xtdhjAuditRecordRepository.queryById(request.getId());
        if(record==null||!record.getHjMallId().equals(request.getMallID())){
           return new BizResult(0,"申请不存在");
        }
        if(!record.getAuditStatus().equals(0)){
            return new BizResult(0,"该申请已审核");
        }

        //region 会籍每3年限修改1次
        var auditRecord = xtdhjAuditRecordRepository.getRecord(record.getGroupId(), record.getUserId());
        if (auditRecord!=null&&auditRecord.getApplyTime().plusYears(3).isAfter(LocalDateTime.now())) {
            throw new BizException(0, "会籍每3年限修改1次");
        }
        //endregion
        ConciseOperateLog log=new ConciseOperateLog();
        log.setOperatorID(getCurrUser().getId());
        log.setOperatorName(getCurrUser().getName());
        log.setRemarks(request.getRemark());
        log.setOperatorTime(LocalDateTime.now());
        if(request.getAuditStatus()==1){
            //region 获取当前会员信息
            var cardRes=clientuser.getMallCard(new GetMallCardRequest(record.getHjMallId(),record.getUserId(),"",""));
            if(cardRes.getCode()!=1){
                return new BizResult(cardRes.getCode(),cardRes.getMessage());
            }

            //endregion
            //region  变更会籍
            var thirdRes=thirdApi.AnyMallCard(new AnyRequest() {
                {
                    setMallID(request.getMallID());
                    setMethod("UpdateMemberHjProject");
                    setArgs(Arrays.asList(record.getHjMallId().toString(),cardRes.getData().getRefID(),request.getRemark()));
                }
            });
            if(thirdRes.getCode()!=1){
                return new BizResult(thirdRes.getCode(),thirdRes.getMessage());
            }
            //endregion
        }
        var updateRecord=xtdhjAuditRecordRepository.audit(record.getId(),request.getAuditStatus(),log);
        if(updateRecord==null){
             return new BizResult(0,"操作失败");
        }
        return new BizResult();
    }
    //endregion

    //region 内容配置

    /**
     * 新增/编辑内容配置（id≤0 新增，>0 编辑）
     *
     * @param request
     * @return
     */
    public BizResult saveContentConfig(SaveXTDContentConfigRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        XTDContentConfig config = ModelConverterUtil.toVo(request, XTDContentConfig.class);
        config.setMallid(request.getMallID());
        config.setCreator(currentUser.getName());
        config.setCreatorId(currentUser.getId());
        config.setUpdator(currentUser.getName());
        config.setUpdatorId(currentUser.getId());
        config.setCreateTime(LocalDateTime.now());
        config.setUpdateTime(LocalDateTime.now());
        config.setIsDel(false);
        if (request.getId() <= 0) {
            config.setStatus(1);
            config = xtdContentConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "新增失败");
            }
        } else {
            XTDContentConfig old = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
            if (old == null) {
                return new BizResult(0, "内容配置不存在");
            }
            System.out.println(config + "" + request.getStatus());
            // 编辑支持启用/禁用：仅接受 0/1；未传或非法值时沿用旧状态（-1 删除走独立接口，防误删）
            if (request.getStatus() != null && (request.getStatus() == 0 || request.getStatus() == 1)) {
                config.setStatus(request.getStatus());
            } else {
                config.setStatus(old.getStatus());
            }
            if (!xtdContentConfigRepository.updateConfig(config)) {
                return new BizResult(0, "更新失败");
            }
        }
        return new BizResult();
    }

    /**
     * 获取内容配置列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<XTDContentConfigDto>> getContentConfigList(XTDContentConfigListRequest request) {
        return new BizResult<>(xtdContentConfigRepository.getConfigList(request));
    }

    /**
     * 根据 id 获取内容配置详情
     *
     * @param request
     * @return
     */
    public BizResult<XTDContentConfigDto> getContentConfig(IdRequest request) {
        XTDContentConfig config = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
        if (config == null) {
            return new BizResult<>(0, "内容配置不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(config, XTDContentConfigDto.class));
    }

    /**
     * 逻辑删除内容配置
     *
     * @param request
     * @return
     */
    public BizResult deleteContentConfig(IdRequest request) {
        XTDContentConfig config = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
        if (config == null) {
            return new BizResult(0, "内容配置不存在");
        }
        if (!xtdContentConfigRepository.updateStatus(-1, request.getId(), request.getMallID())) {
            return new BizResult(0, "删除失败");
        }
        return new BizResult();
    }

    /**
     * 获取内容二级分类列表（代理 content 服务，原样透传返回结果）
     *
     * @param request
     * @return
     */
    public BizResult<Object> getSubCategoryList(ArticleSubCategoryRequest request) {
        McBaseResponse<Object> resp = articleClient.GetSubCategoryList(request);
        if (resp == null) {
            return new BizResult<>(0, "内容服务调用失败");
        }
        return new BizResult<>(resp.getCode(), resp.getMessage(), resp.getData());
    }

    //endregion

    //region 社区巴士配置
    private static final String COMMUNITY_BUS_CONFIG_CODE = "XTD_Community_Bus_Config";

    /**
     * 更新社区巴士配置（富文本）
     *
     * @return
     */
    public BizResult updateCommunityBusConfig(UpdateCustomComponentRequest request) {
        if (StringUtils.isEmpty(request.getComponentContent())) {
            return new BizResult(0, "配置内容不能为空");
        }
        var component = ModelConverterUtil.toVo(request, CustomComponent.class);
        component.setMallid(request.getMallID());
        component.setComponentCode(COMMUNITY_BUS_CONFIG_CODE);
        defaualVal(component);
        if (parkHomeComponentRepository.existsByCode(request.getMallID(), component.getComponentCode())) {
            component = parkHomeComponentRepository.updateComponent(component);
            if (component == null) {
                return new BizResult(0, "操作失败");
            }
        } else {
            component = parkHomeComponentRepository.saveEntity(component);
            if (component.getId() <= 0) {
                return new BizResult(0, "操作失败");
            }
        }
        return new BizResult();
    }

    /**
     * 查询社区巴士配置（富文本）
     *
     * @return
     */
    public BizResult<String> getCommunityBusConfig(BaseMallIDRequest request) {
        var result = parkHomeComponentRepository.getComponent(request.getMallID(), COMMUNITY_BUS_CONFIG_CODE);
        if (result == null) {
            return new BizResult<>("");
        } else {
            return new BizResult<>(result.getComponentContent());
        }
    }
    //endregion

    //region 商户配置
    @Autowired
    private ShopExtraFieldRepository shopExtraFieldRepository;

    /**
     * 获取商户额外字段分页列表
     * @param request 分页查询请求
     * @return 分页结果
     */
    public BizResult<Pager<ShopExtraFieldDto>> getShopExtraFieldPageList(ShopExtraFieldPageRequest request) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).ne(true);
        criteria = criteria.and(DBConsts.MAll_ID).is(request.getMallID());

        if (StringUtils.isNotEmpty(request.getShopName())) {
            criteria = criteria.and("ShopName").regex(request.getShopName());
        }
        if (StringUtils.isNotEmpty(request.getShopCode())) {
            criteria = criteria.and("ShopCode").regex(request.getShopCode());
        }
        if (request.getBlockID() != null) {
            criteria = criteria.and("BlockID").is(request.getBlockID());
        }
        if (request.getCommercialTypeID() != null) {
            criteria = criteria.and("CommercialTypeID").is(request.getCommercialTypeID());
        }
        if (StringUtils.isNotEmpty(request.getTag())) {
            criteria = criteria.and("TagList").is(request.getTag());
        }
        if (request.getFloorID() != null) {
            criteria = criteria.and("ShopFloorList.FloorID").is(request.getFloorID());
        }
        if (request.getOpeningTimeStart() != null && request.getOpeningTimeEnd() != null) {
            criteria = criteria.and("OpeningTime").gte(request.getOpeningTimeStart()).lte(request.getOpeningTimeEnd());
        } else if (request.getOpeningTimeStart() != null) {
            criteria = criteria.and("OpeningTime").gte(request.getOpeningTimeStart());
        } else if (request.getOpeningTimeEnd() != null) {
            criteria = criteria.and("OpeningTime").lte(request.getOpeningTimeEnd());
        }

        var result = shopExtraFieldRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                criteria,
                ShopExtraFieldDto.class,
                DBConsts.ID,
                (entity, dto) -> {
                    if (!CollectionUtils.isEmpty(entity.getShopFloorList())) {
                        dto.setFloorName(entity.getShopFloorList().stream()
                                .map(f -> f.getFloorName())
                                .filter(name -> name != null && !name.isEmpty())
                                .collect(Collectors.joining(",")));
                    }
                }
        );
        return new BizResult<>(result);
    }

    /**
     * 获取商户额外字段详情
     * @param request ID请求
     * @return 详情
     */
    public BizResult<ShopExtraFieldDto> getShopExtraField(IdRequest request) {
        var entity = shopExtraFieldRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (entity == null) {
            return new BizResult<>(0, "记录不存在");
        }
        var dto = ModelConverterUtil.toVo(entity, ShopExtraFieldDto.class);
        if (!CollectionUtils.isEmpty(entity.getShopFloorList())) {
            dto.setFloorName(entity.getShopFloorList().stream()
                    .map(f -> f.getFloorName())
                    .filter(name -> name != null && !name.isEmpty())
                    .collect(Collectors.joining(",")));
        }
        return new BizResult<>(dto);
    }

    /**
     * 编辑商户额外字段（仅编辑非标准字段）
     * @param request 编辑请求
     * @return 操作结果
     */
    public BizResult updateShopExtraField(UpdateShopExtraFieldRequest request) {
        var entity = shopExtraFieldRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (entity == null) {
            return new BizResult(0, "记录不存在");
        }

        Update update = new Update();
        if (request.getOpeningTime() != null) {
            update.set("OpeningTime", request.getOpeningTime());
        }
        if (request.getBrandBannerImages() != null) {
            update.set("BrandBannerImages", request.getBrandBannerImages());
        }
        if (request.getBrandIntroduction() != null) {
            update.set("BrandIntroduction", request.getBrandIntroduction());
        }
        if (request.getHasPrivateRoom() != null) {
            update.set("HasPrivateRoom", request.getHasPrivateRoom());
        }
        if (request.getWechatQrCodeUrl() != null) {
            update.set("WechatQrCodeUrl", request.getWechatQrCodeUrl());
        }
        if (request.getCateringTags() != null) {
            update.set("CateringTags", request.getCateringTags());
        }
        if (request.getRecommendDishes() != null) {
            var dishes = ModelConverterUtil.toVos(request.getRecommendDishes(), RecommendDish.class);
            update.set("RecommendDishes", dishes);
        }
        if (request.getMenuImages() != null) {
            update.set("MenuImages", request.getMenuImages());
        }

        var result = shopExtraFieldRepository.updateExtraFields(request.getId(), request.getMallID(), update);
        if (result == null) {
            return new BizResult(0, "更新失败");
        }
        return new BizResult();
    }

    /**
     * 删除商户额外字段
     * @param request 状态请求
     * @return 操作结果
     */
    public BizResult deleteShopExtraField(UpdateStatusRequest request) {
        var success = shopExtraFieldRepository.deleteById(request.getId(), request.getMallID());
        if (!success) {
            return new BizResult(0, "删除失败");
        }
        return new BizResult();
    }

    /**
     * 批量导入商户品牌 Banner 图片
     * <p>
     * 前端上传 zip 包获取 FileUrl 后调用本接口。zip 包解压后应为多个文件夹，
     * 文件夹名即 ShopID，文件夹内部为该商户的多张 Banner 图片。
     * <p>
     * 处理流程：
     * 1. 校验参数并创建导入记录（XTDRelegationRecord, Type=4）；
     * 2. 异步下载 zip 文件到本地临时目录；
     * 3. 解压 zip；
     * 4. 遍历顶层目录（每个目录名对应 ShopID），依次读取图片文件；
     * 5. 将每张图片以 Base64 上传到 OSS，拿到 filePath；
     * 6. 按 ShopID 汇总图片地址，更新 ShopExtraField.BrandBannerImages；
     * 7. 更新导入记录状态与日志，清理临时文件。
     *
     * @param request 导入请求
     * @return 操作结果
     */
    public BizResult importBrandBannerImages(ImportBrandBannerImagesRequest request) {
        if (request == null || request.getMallID() <= 0) {
            return new BizResult(0, "参数异常");
        }
        if (StringUtils.isEmpty(request.getFileUrl())) {
            return new BizResult(0, "文件地址不能为空");
        }

        // 创建导入记录（Type=4:导入商户品牌Banner图片）
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        XTDRelegationRecord record = new XTDRelegationRecord();
        record.setMallid(request.getMallID());
        record.setCreateTime(LocalDateTime.now());
        record.setCreator(currentUser != null ? currentUser.getName() : "System");
        record.setCreatorId(currentUser != null ? currentUser.getId() : 0);
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(currentUser != null ? currentUser.getName() : "System");
        record.setUpdatorId(currentUser != null ? currentUser.getId() : 0);
        record.setFileName(request.getFileName());
        record.setFileUrl(request.getFileUrl());
        record.setType(4);
        record.setProcessingStatus(ProcessingStatusEnum.UNENFORCED.getCode());
        record.setIsDel(false);
        long userId = currentUser != null ? currentUser.getId() : 0;
        String userName = currentUser != null ? currentUser.getName() : "System";
        record.setLogs(new ArrayList<OperateLog>() {{
            add(new OperateLog(userId, userName, LocalDateTime.now(), "添加导入记录"));
        }});
        xtdRelegationRecordRepository.saveEntity(record);

        asyncService.asyncDo(() -> executeImportBrandBannerImages(request, record));
        return new BizResult();
    }

    /**
     * 执行商户品牌 Banner 图片导入的实际逻辑（异步执行）
     * @param request 导入请求
     * @param record 导入记录（用于跟踪进度和结果）
     */
    private void executeImportBrandBannerImages(ImportBrandBannerImagesRequest request, XTDRelegationRecord record) {
        String workDirPath = "/tmp/xtd/brandBanner/" + request.getMallID() + "_" + System.currentTimeMillis();
        File workDir = new File(workDirPath);
        File zipFile = null;
        long shopTotalCount = 0L;
        long shopSuccessCount = 0L;
        long imageTotalCount = 0L;
        long imageSuccessCount = 0L;

        // 标记开始执行
        xtdRelegationRecordRepository.updateStatus(record.getId(),
                ProcessingStatusEnum.EXECUTING.getCode(),
                new OperateLog(0, "System", LocalDateTime.now(), "开始处理导入"),
                null, null);

        try {
            if (!workDir.exists()) {
                workDir.mkdirs();
            }

            // 1. 下载 zip 包到本地
            String rawName = StringUtils.isNotEmpty(request.getFileName()) ? request.getFileName() : "brand_banner.zip";
            String zipName = rawName.replaceAll("[\\\\/:*?\"<>|]", "_");
            if (zipName.contains("?")) {
                zipName = zipName.substring(0, zipName.indexOf('?'));
            }
            if (StringUtils.isEmpty(zipName)) {
                zipName = "brand_banner.zip";
            }
            zipFile = new File(workDir, zipName);
            try (InputStream in = new URL(request.getFileUrl()).openStream();
                 FileOutputStream out = new FileOutputStream(zipFile)) {
                byte[] buffer = new byte[8 * 1024];
                int len;
                while ((len = in.read(buffer)) != -1) {
                    out.write(buffer, 0, len);
                }
            }

            // 2. 解压 zip 到工作目录下的 unzip 子目录（Windows 打包的 zip 常用 GBK，回退到 UTF-8）
            File unzipDir = new File(workDir, "unzip");
            if (!unzipDir.exists()) {
                unzipDir.mkdirs();
            }
            try {
                cn.hutool.core.util.ZipUtil.unzip(zipFile, unzipDir, java.nio.charset.Charset.forName("GBK"));
            } catch (Exception zipEx) {
                cn.hutool.core.util.ZipUtil.unzip(zipFile, unzipDir, java.nio.charset.StandardCharsets.UTF_8);
            }

            // 3. 遍历顶层目录（以 ShopID 命名的文件夹），处理每个商户的图片
            File[] shopDirs = unzipDir.listFiles();
            if (shopDirs == null || shopDirs.length == 0) {
                xtdRelegationRecordRepository.updateStatus(record.getId(),
                        ProcessingStatusEnum.EXE_FAIL.getCode(),
                        new OperateLog(0, "System", LocalDateTime.now(), "解压后未找到任何文件夹"),
                        0L, 0L);
                return;
            }
            // 部分 zip 包解压后会带一层根目录，做一次向下探测
            if (shopDirs.length == 1 && shopDirs[0].isDirectory() && !isNumericName(shopDirs[0].getName())) {
                File[] inner = shopDirs[0].listFiles();
                if (inner != null && inner.length > 0) {
                    shopDirs = inner;
                }
            }

            UploadUtil uploadUtil = new UploadUtil();
            StringBuilder detailLog = new StringBuilder();
            for (File shopDir : shopDirs) {
                if (shopDir == null || !shopDir.isDirectory()) {
                    continue;
                }
                shopTotalCount++;
                String shopIdStr = shopDir.getName();
                long shopId;
                try {
                    shopId = Long.parseLong(shopIdStr.trim());
                } catch (NumberFormatException ex) {
                    detailLog.append("跳过非数字目录：").append(shopIdStr).append("；");
                    continue;
                }

                File[] imageFiles = shopDir.listFiles();
                if (imageFiles == null || imageFiles.length == 0) {
                    detailLog.append("ShopID=").append(shopId).append(" 目录为空；");
                    continue;
                }
                List<String> imageUrls = new ArrayList<>();
                long shopImageTotal = 0L;
                long shopImageOk = 0L;
                for (File imageFile : imageFiles) {
                    if (imageFile == null || !imageFile.isFile() || !isImageFile(imageFile.getName())) {
                        continue;
                    }
                    shopImageTotal++;
                    imageTotalCount++;
                    try {
                        byte[] bytes = Files.readAllBytes(imageFile.toPath());
                        String base64 = Base64.getEncoder().encodeToString(bytes);
                        FileRes fileRes = uploadUtil.uploadBase64(uploadServiceUrl, "public", base64, imageFile.getName(), AuthTypeEnum.SECRET);
                        if (fileRes == null) {
                            continue;
                        }
                        if (!StringUtils.isEmpty(fileRes.getErr())) {
                            continue;
                        }
                        String filePath = fileRes.getFullPath();
                        if (StringUtils.isNotEmpty(filePath)) {
                            imageUrls.add(filePath);
                            shopImageOk++;
                            imageSuccessCount++;
                        }
                    } catch (Exception ignore) {
                     // 单张图片失败不影响其他图片
                    }
                }

                if (imageUrls.isEmpty()) {
                    detailLog.append("ShopID=").append(shopId)
                            .append(" 无成功上传的图片(")
                            .append(shopImageOk).append("/").append(shopImageTotal).append(")；");
                    continue;
                }

                // 4. 更新对应 ShopExtraField 的 BrandBannerImages（仅非餐饮商户，ShopType != 2）
                var entity = shopExtraFieldRepository.getByShopId(shopId, request.getMallID());
                if (entity == null) {
                    detailLog.append("ShopID=").append(shopId).append(" 未找到额外字段记录；");
                    continue;
                }
                if (entity.getShopType() != null && entity.getShopType() == 2) {
                    detailLog.append("ShopID=").append(shopId).append(" 为餐饮商户，跳过品牌Banner导入；");
                    continue;
                }
                Update update = new Update();
                update.set("BrandBannerImages", imageUrls);
                shopExtraFieldRepository.updateExtraFields(entity.getId(), request.getMallID(), update);
                shopSuccessCount++;
            }

            // 5. 完成后更新记录
            String summary = String.format("导入完成：商户 %d/%d 成功，图片 %d/%d 成功。%s",
                    shopSuccessCount, shopTotalCount, imageSuccessCount, imageTotalCount,
                    detailLog.length() > 0 ? "明细：" + detailLog.toString() : "");
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_SUCCESS.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), summary),
                    shopTotalCount, shopSuccessCount);
        } catch (Exception ex) {
            // 异步流程异常仅记录到导入记录
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_FAIL.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), "执行异常：" + ex.getMessage()),
                    shopTotalCount, shopSuccessCount);
        } finally {
            // 清理临时目录
            try {
                FileUtil.deleteDir(workDir);
            } catch (Exception ignore) {
            }
        }
    }

    /**
     * 批量导入商户推荐菜
     * <p>
     * 前端上传 zip 包获取 FileUrl 后调用本接口。zip 包解压后应为多个文件夹，
     * 文件夹名即 ShopID，文件夹内部为该商户的推荐菜图片，图片文件名即菜名。
     * <p>
     * 处理流程：
     * 1. 校验参数并创建导入记录（XTDRelegationRecord, Type=5）；
     * 2. 异步下载 zip 文件到本地临时目录；
     * 3. 解压 zip；
     * 4. 遍历顶层目录（每个目录名对应 ShopID），依次读取图片文件；
     * 5. 将每张图片以 Base64 上传到 OSS，拿到 filePath；
     * 6. 按 ShopID 汇总 (菜名=文件名去扩展名, 图片=filePath) 为 RecommendDish 列表，
     *    更新对应 ShopExtraField.RecommendDishes；
     * 7. 更新导入记录状态与日志，清理临时文件。
     *
     * @param request 导入请求
     * @return 操作结果
     */
    public BizResult importRecommendDishes(ImportRecommendDishesRequest request) {
        if (request == null || request.getMallID() <= 0) {
            return new BizResult(0, "参数异常");
        }
        if (StringUtils.isEmpty(request.getFileUrl())) {
            return new BizResult(0, "文件地址不能为空");
        }

        // 创建导入记录（Type=5:导入商户推荐菜）
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        XTDRelegationRecord record = new XTDRelegationRecord();
        record.setMallid(request.getMallID());
        record.setCreateTime(LocalDateTime.now());
        record.setCreator(currentUser != null ? currentUser.getName() : "System");
        record.setCreatorId(currentUser != null ? currentUser.getId() : 0);
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(currentUser != null ? currentUser.getName() : "System");
        record.setUpdatorId(currentUser != null ? currentUser.getId() : 0);
        record.setFileName(request.getFileName());
        record.setFileUrl(request.getFileUrl());
        record.setType(5);
        record.setProcessingStatus(ProcessingStatusEnum.UNENFORCED.getCode());
        record.setIsDel(false);
        long userId = currentUser != null ? currentUser.getId() : 0;
        String userName = currentUser != null ? currentUser.getName() : "System";
        record.setLogs(new ArrayList<OperateLog>() {{
            add(new OperateLog(userId, userName, LocalDateTime.now(), "添加导入记录"));
        }});
        xtdRelegationRecordRepository.saveEntity(record);

        asyncService.asyncDo(() -> executeImportRecommendDishes(request, record));
        return new BizResult();
    }

    /**
     * 执行商户推荐菜导入的实际逻辑（异步执行）
     * @param request 导入请求
     * @param record 导入记录（用于跟踪进度和结果）
     */
    private void executeImportRecommendDishes(ImportRecommendDishesRequest request, XTDRelegationRecord record) {
        String workDirPath = "/tmp/xtd/recommendDish/" + request.getMallID() + "_" + System.currentTimeMillis();
        File workDir = new File(workDirPath);
        File zipFile = null;
        long shopTotalCount = 0L;
        long shopSuccessCount = 0L;
        long imageTotalCount = 0L;
        long imageSuccessCount = 0L;

        // 标记开始执行
        xtdRelegationRecordRepository.updateStatus(record.getId(),
                ProcessingStatusEnum.EXECUTING.getCode(),
                new OperateLog(0, "System", LocalDateTime.now(), "开始处理导入"),
                null, null);

        try {
            if (!workDir.exists()) {
                workDir.mkdirs();
            }

            // 1. 下载 zip 包到本地
            String rawName = StringUtils.isNotEmpty(request.getFileName()) ? request.getFileName() : "recommend_dish.zip";
            String zipName = rawName.replaceAll("[\\\\/:*?\"<>|]", "_");
            if (zipName.contains("?")) {
                zipName = zipName.substring(0, zipName.indexOf('?'));
            }
            if (StringUtils.isEmpty(zipName)) {
                zipName = "recommend_dish.zip";
            }
            zipFile = new File(workDir, zipName);
            try (InputStream in = new URL(request.getFileUrl()).openStream();
                 FileOutputStream out = new FileOutputStream(zipFile)) {
                byte[] buffer = new byte[8 * 1024];
                int len;
                while ((len = in.read(buffer)) != -1) {
                    out.write(buffer, 0, len);
                }
            }

            // 2. 解压 zip（Windows 打包常用 GBK，回退到 UTF-8）
            File unzipDir = new File(workDir, "unzip");
            if (!unzipDir.exists()) {
                unzipDir.mkdirs();
            }
            try {
                cn.hutool.core.util.ZipUtil.unzip(zipFile, unzipDir, java.nio.charset.Charset.forName("GBK"));
            } catch (Exception zipEx) {
                cn.hutool.core.util.ZipUtil.unzip(zipFile, unzipDir, java.nio.charset.StandardCharsets.UTF_8);
            }

            // 3. 遍历顶层目录（以 ShopID 命名的文件夹）
            File[] shopDirs = unzipDir.listFiles();
            if (shopDirs == null || shopDirs.length == 0) {
                xtdRelegationRecordRepository.updateStatus(record.getId(),
                        ProcessingStatusEnum.EXE_FAIL.getCode(),
                        new OperateLog(0, "System", LocalDateTime.now(), "解压后未找到任何文件夹"),
                        0L, 0L);
                return;
            }
            // 兼容 zip 内单一根目录
            if (shopDirs.length == 1 && shopDirs[0].isDirectory() && !isNumericName(shopDirs[0].getName())) {
                File[] inner = shopDirs[0].listFiles();
                if (inner != null && inner.length > 0) {
                    shopDirs = inner;
                }
            }

            UploadUtil uploadUtil = new UploadUtil();
            StringBuilder detailLog = new StringBuilder();
            for (File shopDir : shopDirs) {
                if (shopDir == null || !shopDir.isDirectory()) {
                    continue;
                }
                shopTotalCount++;
                String shopIdStr = shopDir.getName();
                long shopId;
                try {
                    shopId = Long.parseLong(shopIdStr.trim());
                } catch (NumberFormatException ex) {
                    detailLog.append("跳过非数字目录：").append(shopIdStr).append("；");
                    continue;
                }

                File[] imageFiles = shopDir.listFiles();
                if (imageFiles == null || imageFiles.length == 0) {
                    detailLog.append("ShopID=").append(shopId).append(" 目录为空；");
                    continue;
                }

                List<RecommendDish> dishes = new ArrayList<>();
                long shopImageTotal = 0L;
                long shopImageOk = 0L;
                for (File imageFile : imageFiles) {
                    if (imageFile == null || !imageFile.isFile() || !isImageFile(imageFile.getName())) {
                        continue;
                    }
                    shopImageTotal++;
                    imageTotalCount++;
                    // 取文件名去扩展名作为菜名
                    String dishName = FilenameUtils.getBaseName(imageFile.getName());
                    if (StringUtils.isEmpty(dishName)) {
                        continue;
                    }
                    // 菜名长度截断到 20 字（业务规则）
                    if (dishName.length() > 20) {
                        dishName = dishName.substring(0, 20);
                    }
                    try {
                        byte[] bytes = Files.readAllBytes(imageFile.toPath());
                        String base64 = Base64.getEncoder().encodeToString(bytes);
                        FileRes fileRes = uploadUtil.uploadBase64(uploadServiceUrl, "public", base64, imageFile.getName(), AuthTypeEnum.SECRET);
                        if (fileRes == null) {
                            continue;
                        }
                        if (!StringUtils.isEmpty(fileRes.getErr())) {
                            continue;
                        }
                        String filePath = fileRes.getFullPath();
                        if (StringUtils.isNotEmpty(filePath)) {
                            RecommendDish dish = new RecommendDish();
                            dish.setDishName(dishName);
                            dish.setThumbnailUrl(filePath);
                            dishes.add(dish);
                            shopImageOk++;
                            imageSuccessCount++;
                        }
                    } catch (Exception ignore) {
                        // 单张图片失败不影响其他图片
                    }
                }

                if (dishes.isEmpty()) {
                    detailLog.append("ShopID=").append(shopId)
                            .append(" 无成功上传的推荐菜(")
                            .append(shopImageOk).append("/").append(shopImageTotal).append(")；");
                    continue;
                }

                // 4. 更新对应 ShopExtraField 的 RecommendDishes（仅餐饮商户，ShopType == 2）
                var entity = shopExtraFieldRepository.getByShopId(shopId, request.getMallID());
                if (entity == null) {
                    detailLog.append("ShopID=").append(shopId).append(" 未找到额外字段记录；");
                    continue;
                }
                if (entity.getShopType() == null || entity.getShopType() != 2) {
                    detailLog.append("ShopID=").append(shopId).append(" 非餐饮商户，跳过推荐菜导入；");
                    continue;
                }
                Update update = new Update();
                update.set("RecommendDishes", dishes);
                shopExtraFieldRepository.updateExtraFields(entity.getId(), request.getMallID(), update);
                shopSuccessCount++;
            }

            // 5. 完成后更新记录
            String summary = String.format("导入完成：商户 %d/%d 成功，推荐菜 %d/%d 成功。%s",
                    shopSuccessCount, shopTotalCount, imageSuccessCount, imageTotalCount,
                    detailLog.length() > 0 ? "明细：" + detailLog.toString() : "");
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_SUCCESS.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), summary),
                    shopTotalCount, shopSuccessCount);
        } catch (Exception ex) {
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_FAIL.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), "执行异常：" + ex.getMessage()),
                    shopTotalCount, shopSuccessCount);
        } finally {
            try {
                FileUtil.deleteDir(workDir);
            } catch (Exception ignore) {
            }
        }
    }

    /**
     * 批量导入商户餐饮标签
     * <p>
     * 前端上传 zip 包获取 FileUrl 后调用本接口。zip 包解压后应为多个文件夹，
     * 文件夹名即 ShopID，文件夹内部为该商户的多张餐饮标签图片
     * （C 端展示的餐饮标签本身即为图片）。
     * <p>
     * 处理流程：
     * 1. 校验参数并创建导入记录（XTDRelegationRecord, Type=6）；
     * 2. 异步下载 zip 文件到本地临时目录；
     * 3. 解压 zip；
     * 4. 遍历顶层目录（每个目录名对应 ShopID），依次读取图片文件；
     * 5. 将每张图片以 Base64 上传到 OSS，拿到 filePath；
     * 6. 按 ShopID 汇总图片地址列表，写入 ShopExtraField.CateringTags；
     * 7. 更新导入记录状态与日志，清理临时文件。
     *
     * @param request 导入请求
     * @return 操作结果
     */
    public BizResult importCateringTags(ImportCateringTagsRequest request) {
        if (request == null || request.getMallID() <= 0) {
            return new BizResult(0, "参数异常");
        }
        if (StringUtils.isEmpty(request.getFileUrl())) {
            return new BizResult(0, "文件地址不能为空");
        }

        // 创建导入记录（Type=6:导入商户餐饮标签）
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        XTDRelegationRecord record = new XTDRelegationRecord();
        record.setMallid(request.getMallID());
        record.setCreateTime(LocalDateTime.now());
        record.setCreator(currentUser != null ? currentUser.getName() : "System");
        record.setCreatorId(currentUser != null ? currentUser.getId() : 0);
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(currentUser != null ? currentUser.getName() : "System");
        record.setUpdatorId(currentUser != null ? currentUser.getId() : 0);
        record.setFileName(request.getFileName());
        record.setFileUrl(request.getFileUrl());
        record.setType(6);
        record.setProcessingStatus(ProcessingStatusEnum.UNENFORCED.getCode());
        record.setIsDel(false);
        long userId = currentUser != null ? currentUser.getId() : 0;
        String userName = currentUser != null ? currentUser.getName() : "System";
        record.setLogs(new ArrayList<OperateLog>() {{
            add(new OperateLog(userId, userName, LocalDateTime.now(), "添加导入记录"));
        }});
        xtdRelegationRecordRepository.saveEntity(record);

        asyncService.asyncDo(() -> executeImportCateringTags(request, record));
        return new BizResult();
    }

    /**
     * 执行商户餐饮标签导入的实际逻辑（异步执行）
     * @param request 导入请求
     * @param record 导入记录（用于跟踪进度和结果）
     */
    private void executeImportCateringTags(ImportCateringTagsRequest request, XTDRelegationRecord record) {
        String workDirPath = "/tmp/xtd/cateringTag/" + request.getMallID() + "_" + System.currentTimeMillis();
        File workDir = new File(workDirPath);
        File zipFile = null;
        long shopTotalCount = 0L;
        long shopSuccessCount = 0L;
        long imageTotalCount = 0L;
        long imageSuccessCount = 0L;

        // 标记开始执行
        xtdRelegationRecordRepository.updateStatus(record.getId(),
                ProcessingStatusEnum.EXECUTING.getCode(),
                new OperateLog(0, "System", LocalDateTime.now(), "开始处理导入"),
                null, null);

        try {
            if (!workDir.exists()) {
                workDir.mkdirs();
            }

            // 1. 下载 zip 包到本地
            String rawName = StringUtils.isNotEmpty(request.getFileName()) ? request.getFileName() : "catering_tag.zip";
            String zipName = rawName.replaceAll("[\\\\/:*?\"<>|]", "_");
            if (zipName.contains("?")) {
                zipName = zipName.substring(0, zipName.indexOf('?'));
            }
            if (StringUtils.isEmpty(zipName)) {
                zipName = "catering_tag.zip";
            }
            zipFile = new File(workDir, zipName);
            try (InputStream in = new URL(request.getFileUrl()).openStream();
                 FileOutputStream out = new FileOutputStream(zipFile)) {
                byte[] buffer = new byte[8 * 1024];
                int len;
                while ((len = in.read(buffer)) != -1) {
                    out.write(buffer, 0, len);
                }
            }

            // 2. 解压 zip（Windows 打包常用 GBK，回退到 UTF-8）
            File unzipDir = new File(workDir, "unzip");
            if (!unzipDir.exists()) {
                unzipDir.mkdirs();
            }
            try {
                cn.hutool.core.util.ZipUtil.unzip(zipFile, unzipDir, java.nio.charset.Charset.forName("GBK"));
            } catch (Exception zipEx) {
                cn.hutool.core.util.ZipUtil.unzip(zipFile, unzipDir, java.nio.charset.StandardCharsets.UTF_8);
            }

            // 3. 遍历顶层目录（以 ShopID 命名的文件夹）
            File[] shopDirs = unzipDir.listFiles();
            if (shopDirs == null || shopDirs.length == 0) {
                xtdRelegationRecordRepository.updateStatus(record.getId(),
                        ProcessingStatusEnum.EXE_FAIL.getCode(),
                        new OperateLog(0, "System", LocalDateTime.now(), "解压后未找到任何文件夹"),
                        0L, 0L);
                return;
            }
            // 兼容 zip 内单一根目录
            if (shopDirs.length == 1 && shopDirs[0].isDirectory() && !isNumericName(shopDirs[0].getName())) {
                File[] inner = shopDirs[0].listFiles();
                if (inner != null && inner.length > 0) {
                    shopDirs = inner;
                }
            }

            UploadUtil uploadUtil = new UploadUtil();
            StringBuilder detailLog = new StringBuilder();
            for (File shopDir : shopDirs) {
                if (shopDir == null || !shopDir.isDirectory()) {
                    continue;
                }
                shopTotalCount++;
                String shopIdStr = shopDir.getName();
                long shopId;
                try {
                    shopId = Long.parseLong(shopIdStr.trim());
                } catch (NumberFormatException ex) {
                    detailLog.append("跳过非数字目录：").append(shopIdStr).append("；");
                    continue;
                }

                File[] imageFiles = shopDir.listFiles();
                if (imageFiles == null || imageFiles.length == 0) {
                    detailLog.append("ShopID=").append(shopId).append(" 目录为空；");
                    continue;
                }

                List<String> tagUrls = new ArrayList<>();
                long shopImageTotal = 0L;
                long shopImageOk = 0L;
                for (File imageFile : imageFiles) {
                    if (imageFile == null || !imageFile.isFile() || !isImageFile(imageFile.getName())) {
                        continue;
                    }
                    shopImageTotal++;
                    imageTotalCount++;
                    try {
                        byte[] bytes = Files.readAllBytes(imageFile.toPath());
                        String base64 = Base64.getEncoder().encodeToString(bytes);
                        FileRes fileRes = uploadUtil.uploadBase64(uploadServiceUrl, "public", base64, imageFile.getName(), AuthTypeEnum.SECRET);
                        if (fileRes == null) {
                            continue;
                        }
                        if (!StringUtils.isEmpty(fileRes.getErr())) {
                            continue;
                        }
                        String filePath = fileRes.getFullPath();
                        if (StringUtils.isNotEmpty(filePath)) {
                            tagUrls.add(filePath);
                            shopImageOk++;
                            imageSuccessCount++;
                        }
                    } catch (Exception ignore) {
                        // 单张图片失败不影响其他图片
                    }
                }

                if (tagUrls.isEmpty()) {
                    detailLog.append("ShopID=").append(shopId)
                            .append(" 无成功上传的餐饮标签(")
                            .append(shopImageOk).append("/").append(shopImageTotal).append(")；");
                    continue;
                }

                // 4. 更新对应 ShopExtraField 的 CateringTags（仅餐饮商户，ShopType == 2）
                var entity = shopExtraFieldRepository.getByShopId(shopId, request.getMallID());
                if (entity == null) {
                    detailLog.append("ShopID=").append(shopId).append(" 未找到额外字段记录；");
                    continue;
                }
                if (entity.getShopType() == null || entity.getShopType() != 2) {
                    detailLog.append("ShopID=").append(shopId).append(" 非餐饮商户，跳过餐饮标签导入；");
                    continue;
                }
                Update update = new Update();
                update.set("CateringTags", tagUrls);
                shopExtraFieldRepository.updateExtraFields(entity.getId(), request.getMallID(), update);
                shopSuccessCount++;
            }

            // 5. 完成后更新记录
            String summary = String.format("导入完成：商户 %d/%d 成功，餐饮标签 %d/%d 成功。%s",
                    shopSuccessCount, shopTotalCount, imageSuccessCount, imageTotalCount,
                    detailLog.length() > 0 ? "明细：" + detailLog.toString() : "");
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_SUCCESS.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), summary),
                    shopTotalCount, shopSuccessCount);
        } catch (Exception ex) {
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_FAIL.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), "执行异常：" + ex.getMessage()),
                    shopTotalCount, shopSuccessCount);
        } finally {
            try {
                FileUtil.deleteDir(workDir);
            } catch (Exception ignore) {
            }
        }
    }

    /**
     * 批量导入商户额外字段(Excel)
     * <p>
     * 前端上传 Excel 获取 FileUrl 后调用本接口。Excel 列结构：
     * 商户ID、开业时间(yyyy-MM-dd HH:mm:ss)、
     * 是否含包厢预定(是/否，仅餐饮商户 ShopType=2 生效)、
     * 品牌简介(不超过 200 字，仅非餐饮商户 ShopType!=2 生效)。
     * <p>
     * 处理流程：
     * 1. 校验参数并创建导入记录（XTDRelegationRecord, Type=7）；
     * 2. 异步下载 Excel 并解析（支持 xls/xlsx）；
     * 3. 逐行校验（商户ID、时间格式、HasPrivateRoom、BrandIntroduction、
     *    ShopExtraField 是否存在），并按商户类型过滤字段；
     * 4. 汇总失败行到"备注"列，重新生成结果 Excel 上传到 OSS，
     *    结果地址写入 XTDRelegationRecord.ResultUrl；
     * 5. 更新导入记录状态与日志。
     *
     * @param request 导入请求
     * @return 操作结果
     */
    public BizResult importShopExtraField(ImportShopExtraFieldRequest request) {
        if (request == null || request.getMallID() <= 0) {
            return new BizResult(0, "参数异常");
        }
        if (StringUtils.isEmpty(request.getFileUrl())) {
            return new BizResult(0, "文件地址不能为空");
        }

        // 创建导入记录（Type=7:导入商户额外字段）
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        XTDRelegationRecord record = new XTDRelegationRecord();
        record.setMallid(request.getMallID());
        record.setCreateTime(LocalDateTime.now());
        record.setCreator(currentUser != null ? currentUser.getName() : "System");
        record.setCreatorId(currentUser != null ? currentUser.getId() : 0);
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(currentUser != null ? currentUser.getName() : "System");
        record.setUpdatorId(currentUser != null ? currentUser.getId() : 0);
        record.setFileName(request.getFileName());
        record.setFileUrl(request.getFileUrl());
        record.setType(7);
        record.setProcessingStatus(ProcessingStatusEnum.UNENFORCED.getCode());
        record.setIsDel(false);
        long userId = currentUser != null ? currentUser.getId() : 0;
        String userName = currentUser != null ? currentUser.getName() : "System";
        record.setLogs(new ArrayList<OperateLog>() {{
            add(new OperateLog(userId, userName, LocalDateTime.now(), "添加导入记录"));
        }});
        xtdRelegationRecordRepository.saveEntity(record);

        asyncService.asyncDo(() -> executeImportShopExtraField(request, record));
        return new BizResult();
    }

    /**
     * 执行商户额外字段 Excel 导入的实际逻辑（异步执行）
     * @param request 导入请求
     * @param record 导入记录
     */
    private void executeImportShopExtraField(ImportShopExtraFieldRequest request, XTDRelegationRecord record) {
        // 标记开始执行
        xtdRelegationRecordRepository.updateStatus(record.getId(),
                ProcessingStatusEnum.EXECUTING.getCode(),
                new OperateLog(0, "System", LocalDateTime.now(), "开始处理导入"),
                null, null);

        try {
            // 1. 通过 URL 打开 Excel，判断类型
            URL url = new URL(request.getFileUrl());
            String extension = FilenameUtils.getExtension(url.getPath()).toLowerCase();
            ExcelTypeEnum excelType;
            switch (extension) {
                case "xlsx":
                    excelType = ExcelTypeEnum.XLSX;
                    break;
                case "xls":
                    excelType = ExcelTypeEnum.XLS;
                    break;
                default:
                    xtdRelegationRecordRepository.updateStatus(record.getId(),
                            ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "不支持的文件类型：" + extension),
                            0L, 0L);
                    return;
            }

            // 2. 解析 Excel
            List<ShopExtraFieldExcelDto> dataList;
            try (InputStream inputStream = url.openStream()) {
                dataList = EasyExcel.read(inputStream)
                        .excelType(excelType)
                        .head(ShopExtraFieldExcelDto.class)
                        .sheet()
                        .doReadSync();
            }

            if (CollectionUtils.isEmpty(dataList)) {
                xtdRelegationRecordRepository.updateStatus(record.getId(),
                        ProcessingStatusEnum.EXE_FAIL.getCode(),
                        new OperateLog(0, "System", LocalDateTime.now(), "未读取到可用数据"),
                        0L, 0L);
                return;
            }

            // 3. 逐行处理
            java.time.format.DateTimeFormatter formatter =
                    java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            long total = 0L;
            long success = 0L;
            for (ShopExtraFieldExcelDto row : dataList) {
                total++;
                if (row == null) {
                    continue;
                }
                // 清空之前的备注，避免旧信息污染
                row.setRemarks(null);

                String shopIdStr = row.getShopId() == null ? null : row.getShopId().trim();
                String openingTimeStr = row.getOpeningTime() == null ? null : row.getOpeningTime().trim();
                String hasPrivateRoomStr = row.getHasPrivateRoom() == null ? null : row.getHasPrivateRoom().trim();
                String brandIntroductionStr = row.getBrandIntroduction() == null ? null : row.getBrandIntroduction().trim();

                if (StringUtils.isEmpty(shopIdStr)) {
                    row.setRemarks("商户ID为空");
                    continue;
                }
                long shopId;
                try {
                    shopId = Long.parseLong(shopIdStr);
                } catch (NumberFormatException ex) {
                    row.setRemarks("商户ID格式非法");
                    continue;
                }

                // 解析开业时间（允许为空，表示本行不更新该字段）
                LocalDateTime openingTime = null;
                if (StringUtils.isNotEmpty(openingTimeStr)) {
                    try {
                        openingTime = LocalDateTime.parse(openingTimeStr, formatter);
                    } catch (Exception ex) {
                        row.setRemarks("开业时间格式非法(应为yyyy-MM-dd HH:mm:ss)");
                        continue;
                    }
                }

                // 解析 HasPrivateRoom（允许为空，表示本行不更新该字段）
                Boolean hasPrivateRoom = null;
                if (StringUtils.isNotEmpty(hasPrivateRoomStr)) {
                    if ("是".equals(hasPrivateRoomStr) || "true".equalsIgnoreCase(hasPrivateRoomStr)) {
                        hasPrivateRoom = Boolean.TRUE;
                    } else if ("否".equals(hasPrivateRoomStr) || "false".equalsIgnoreCase(hasPrivateRoomStr)) {
                        hasPrivateRoom = Boolean.FALSE;
                    } else {
                        row.setRemarks("是否含包厢预定值非法(应为 是/否)");
                        continue;
                    }
                }

                // 解析 BrandIntroduction（允许为空，表示本行不更新该字段；不超过 200 字）
                String brandIntroduction = null;
                if (StringUtils.isNotEmpty(brandIntroductionStr)) {
                    if (brandIntroductionStr.length() > 200) {
                        row.setRemarks("品牌简介超过 200 字");
                        continue;
                    }
                    brandIntroduction = brandIntroductionStr;
                }

                if (openingTime == null && hasPrivateRoom == null && brandIntroduction == null) {
                    row.setRemarks("开业时间、是否含包厢预定、品牌简介均为空");
                    continue;
                }

                var entity = shopExtraFieldRepository.getByShopId(shopId, request.getMallID());
                if (entity == null) {
                    row.setRemarks("未找到商户额外字段记录");
                    continue;
                }

                // 商户类型相关字段过滤：
                //  - HasPrivateRoom 仅对餐饮商户(ShopType=2)生效
                //  - BrandIntroduction 仅对非餐饮商户(ShopType!=2)生效
                boolean isCatering = entity.getShopType() != null && entity.getShopType() == 2;
                List<String> ignoredNotes = new ArrayList<>();
                if (hasPrivateRoom != null && !isCatering) {
                    hasPrivateRoom = null;
                    ignoredNotes.add("非餐饮商户忽略是否含包厢预定");
                }
                if (brandIntroduction != null && isCatering) {
                    brandIntroduction = null;
                    ignoredNotes.add("餐饮商户忽略品牌简介");
                }

                if (openingTime == null && hasPrivateRoom == null && brandIntroduction == null) {
                    row.setRemarks(ignoredNotes.isEmpty()
                            ? "无可更新字段"
                            : String.join("；", ignoredNotes) + "，且开业时间为空");
                    continue;
                }

                Update update = new Update();
                if (openingTime != null) {
                    update.set("OpeningTime", openingTime);
                }
                if (hasPrivateRoom != null) {
                    update.set("HasPrivateRoom", hasPrivateRoom);
                }
                if (brandIntroduction != null) {
                    update.set("BrandIntroduction", brandIntroduction);
                }
                var updated = shopExtraFieldRepository.updateExtraFields(entity.getId(), request.getMallID(), update);
                if (updated == null) {
                    row.setRemarks("更新失败");
                    continue;
                }
                row.setRemarks(ignoredNotes.isEmpty()
                        ? "成功"
                        : "成功(" + String.join("；", ignoredNotes) + ")");
                success++;
            }

            // 4. 生成结果 Excel 上传 OSS
            String resultUrl = null;
            try {
                String resultFileName = "商户额外字段导入结果_"
                        + DateTimeUtil.formatDateyyyyMMddHHmmss(cn.hutool.core.date.DateTime.now())
                        + ".xlsx";
                resultUrl = commonUploadUtil.upload(dataList, resultFileName, ShopExtraFieldExcelDto.class);
            } catch (Exception ex) {
                // 结果文件生成失败不影响主流程
            }

            // 5. 更新导入记录
            String summary = String.format("导入完成：成功 %d/%d 行", success, total);
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_SUCCESS.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), summary),
                    total, success, resultUrl);
        } catch (Exception ex) {
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_FAIL.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), "执行异常：" + ex.getMessage()),
                    null, null);
        }
    }

    /**
     * 判断字符串是否为纯数字（用于识别 ShopID 命名的文件夹）
     */
    private boolean isNumericName(String name) {
        if (StringUtils.isEmpty(name)) {
            return false;
        }
        for (int i = 0; i < name.length(); i++) {
            if (!Character.isDigit(name.charAt(i))) {
                return false;
            }
        }
        return true;
    }

    /**
     * 简单判断文件是否为图片（按扩展名）
     */
    private boolean isImageFile(String fileName) {
        if (StringUtils.isEmpty(fileName)) {
            return false;
        }
        String lower = fileName.toLowerCase();
        return lower.endsWith(".jpg") || lower.endsWith(".jpeg") || lower.endsWith(".png")
                || lower.endsWith(".gif") || lower.endsWith(".bmp") || lower.endsWith(".webp");
    }

    /**
     * 全量同步商户及业态数据（调用 Service 端 SyncShopData 接口）
     * @param request 包含商场ID的请求
     * @return 操作结果
     */
    public BizResult syncShopData(BaseMallIDRequest request) {
        var res = customV3Client.syncShopData(request.getMallID());
        if (res == null || res.data == null) {
            throw new BizException(0, "同步失败：服务端无响应");
        }
        return res.data;
    }

    //endregion

    //region 服务管理

    /**
     * 查询主服务列表（Level=1），置顶服务始终排在第一位，其余按 SortOrder 升序
     */
    public List<XTDServiceDto> queryServiceList(BaseMallIDRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("Level").is(1);
        List<XTDServiceConfig> list = xtdServiceConfigRepository.query(criteria,
                q -> q.with(Sort.by(Sort.Direction.DESC, "IsTop"))
                        .with(Sort.by(Sort.Direction.ASC, "SortOrder")));
        List<XTDServiceDto> result = new ArrayList<>();
        for (XTDServiceConfig item : list) {
            XTDServiceDto dto = new XTDServiceDto();
            BeanUtils.copyProperties(item, dto);
            dto.setId(item.getId());
            dto.setBizStatus(item.getBizStatus());
            // 回填 modules
            if (item.getModules() != null) {
                List<XTDModuleRefDto> moduleDtos = new ArrayList<>();
                for (XTDServiceConfig.ModuleRef ref : item.getModules()) {
                    XTDModuleRefDto m = new XTDModuleRefDto();
                    m.setModuleId(ref.getModuleId());
                    m.setModuleName(ref.getModuleName());
                    moduleDtos.add(m);
                }
                dto.setModules(moduleDtos);
            }
            result.add(dto);
        }
        return result;
    }

    /**
     * 分页查询子服务列表（Level=2），可按 ParentId 过滤，按 SortOrder 升序
     * 结果中补充 ParentName
     */
    public Pager<XTDSubServiceDto> querySubServiceList(XTDSubServiceQueryRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("Level").is(2)
                .and("IsDel").ne(true);
        if (request.getParentId() != null && request.getParentId() > 0) {
            criteria = criteria.and("ParentId").is(request.getParentId());
        }

        Pager<XTDSubServiceDto> pager = xtdServiceConfigRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                criteria,
                XTDSubServiceDto.class,
                q -> q.with(Sort.by(Sort.Direction.ASC, "SortOrder")),
                null);

        // 批量补充 ParentName
        if (pager != null && pager.getData() != null && !pager.getData().isEmpty()) {
            List<Long> parentIds = pager.getData().stream()
                    .map(XTDSubServiceDto::getParentId)
                    .distinct()
                    .filter(id -> id > 0)
                    .collect(Collectors.toList());
            if (!parentIds.isEmpty()) {
                Criteria parentCriteria = Criteria.where("_id").in(parentIds);
                List<XTDServiceConfig> parents = xtdServiceConfigRepository.query(parentCriteria);
                Map<Long, String> parentNameMap = parents.stream()
                        .collect(Collectors.toMap(XTDServiceConfig::getId, XTDServiceConfig::getServiceName));
                for (XTDSubServiceDto dto : pager.getData()) {
                    dto.setParentName(parentNameMap.getOrDefault(dto.getParentId(), ""));
                }
            }
        }
        return pager;
    }

    /**
     * 新建或编辑主服务
     * id=0 为新建，id>0 为编辑
     */
    public XTDServiceDto saveService(XTDServiceRequest request) {
        if (StringUtils.isBlank(request.getServiceName())) {
            throw new BizException(0, "服务名称不能为空");
        }
        if (request.getServiceName().length() > 10) {
            throw new BizException(0, "服务名称不能超过10个字");
        }
        XTDServiceConfig entity;
        if (request.getId() > 0) {
            entity = xtdServiceConfigRepository.queryById(request.getId());
            if (entity == null) {
                throw new BizException(0, "服务不存在");
            }
            entity = entity.CreateEntity(true);
        } else {
            entity = XTDServiceConfig.CreateEntity(XTDServiceConfig.class);
            entity.setMallid(request.getMallID());
            entity.setLevel(1);
            entity.setBizStatus(1);
            entity.setSortOrder(getMaxSortOrder(request.getMallID(), 1) + 1);
        }
        entity.setServiceName(request.getServiceName());
        entity.setImage(request.getImage());
        // 置顶处理：置顶时必须上传置顶大图；非置顶时清空置顶大图
        boolean isTop = Boolean.TRUE.equals(request.getTop());
        if (isTop && StringUtils.isBlank(request.getTopImage())) {
            throw new BizException(0, "置顶服务必须上传置顶大图");
        }
        entity.setTop(isTop);
        entity.setTopImage(isTop ? request.getTopImage() : null);
        // 持久化前端选择的 modules
        if (request.getModules() != null) {
            List<XTDServiceConfig.ModuleRef> refs = new ArrayList<>();
            for (XTDModuleRefDto m : request.getModules()) {
                XTDServiceConfig.ModuleRef ref = new XTDServiceConfig.ModuleRef();
                ref.setModuleId(m.getModuleId());
                ref.setModuleName(m.getModuleName());
                refs.add(ref);
            }
            entity.setModules(refs);
        } else {
            entity.setModules(null);
        }
        defaualVal(entity);
        XTDServiceConfig saved = xtdServiceConfigRepository.saveEntity(entity);
        // 同一 MallID 下只能有一个置顶主服务，取消其他主服务的置顶状态
        if (isTop) {
            clearOtherTopService(request.getMallID(), saved.getId());
        }
        XTDServiceDto dto = new XTDServiceDto();
        BeanUtils.copyProperties(saved, dto);
        dto.setId(saved.getId());
        dto.setBizStatus(saved.getBizStatus());
        return dto;
    }

    /**
     * 新建或编辑子服务
     */
    public XTDSubServiceDto saveSubService(XTDSubServiceRequest request) {
        if (StringUtils.isBlank(request.getServiceName())) {
            throw new BizException(0, "子服务名称不能为空");
        }
        if (request.getServiceName().length() > 10) {
            throw new BizException(0, "服务名称不能超过10个字");
        }
        if (StringUtils.isNotBlank(request.getDescription()) && request.getDescription().length() > 20) {
            throw new BizException(0, "服务说明不能超过20个字");
        }
        XTDServiceConfig entity;
        if (request.getId() > 0) {
            entity = xtdServiceConfigRepository.queryById(request.getId());
            if (entity == null) {
                throw new BizException(0, "子服务不存在");
            }
            entity = entity.CreateEntity(true);
        } else {
            if (request.getParentId() <= 0) {
                throw new BizException(0, "请选择绑定的主服务");
            }
            XTDServiceConfig parent = xtdServiceConfigRepository.queryById(request.getParentId());
            if (parent == null) {
                throw new BizException(0, "绑定的主服务不存在");
            }
            entity = XTDServiceConfig.CreateEntity(XTDServiceConfig.class);
            entity.setMallid(request.getMallID());
            entity.setLevel(2);
            entity.setBizStatus(1);
            // 新建时若传入 sortOrder 则使用，否则默认追加到末尾
            if (request.getSortOrder() != null) {
                entity.setSortOrder(request.getSortOrder());
            } else {
                entity.setSortOrder(getMaxSortOrder(request.getMallID(), 2) + 1);
            }
        }
        entity.setServiceName(request.getServiceName());
        entity.setThumbnailImage(request.getThumbnailImage());
        entity.setDescription(request.getDescription());
        entity.setContent(request.getContent());
        entity.setParentId(request.getParentId());
        // 编辑时若传入 sortOrder 则同步更新
        if (request.getId() > 0 && request.getSortOrder() != null) {
            entity.setSortOrder(request.getSortOrder());
        }
        defaualVal(entity);
        XTDServiceConfig saved = xtdServiceConfigRepository.saveEntity(entity);
        XTDSubServiceDto dto = new XTDSubServiceDto();
        BeanUtils.copyProperties(saved, dto);
        dto.setId(saved.getId());
        dto.setBizStatus(saved.getBizStatus());
        return dto;
    }

    /**
     * 删除服务；删除主服务时校验是否存在绑定的子服务
     */
    public Boolean deleteService(XTDDeleteServiceRequest request) {
        XTDServiceConfig entity = xtdServiceConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "服务不存在");
        }
        if (entity.getLevel() == 1) {
            boolean hasChild = xtdServiceConfigRepository.exist(
                    Criteria.where("ParentId").is(request.getId()).and("Level").is(2));
            if (hasChild) {
                throw new BizException(0, "该服务下存在子级服务，请先删除子级服务后再操作");
            }
        }
        XTDServiceConfig del = entity.CreateEntity(true);
        del.setIsDel(true);
        defaualVal(del);
        xtdServiceConfigRepository.saveEntity(del);
        return true;
    }

    /**
     * 切换服务启用/禁用状态
     */
    public Boolean changeServiceStatus(XTDChangeServiceStatusRequest request) {
        XTDServiceConfig entity = xtdServiceConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "服务不存在");
        }
        XTDServiceConfig update = entity.CreateEntity(true);
        update.setBizStatus(request.getStatus());
        defaualVal(update);
        xtdServiceConfigRepository.saveEntity(update);
        return true;
    }

    /**
     * 切换单个主服务置顶状态（一个 MallID 下最多只有一个置顶主服务）
     */
    public Boolean changeServiceTop(XTDChangeServiceTopRequest request) {
        if (request.getTop() == null) {
            throw new BizException(0, "置顶状态不能为空");
        }
        XTDServiceConfig entity = xtdServiceConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "服务不存在");
        }
        if (entity.getLevel() != 1) {
            throw new BizException(0, "仅主服务支持置顶");
        }
        boolean isTop = Boolean.TRUE.equals(request.getTop());
        if (isTop && StringUtils.isBlank(entity.getTopImage())) {
            // 置顶时校验已有置顶大图
            throw new BizException(0, "置顶服务必须上传置顶大图");
        }
        XTDServiceConfig update = entity.CreateEntity(true);
        update.setTop(isTop);
        // TopImage 保持不变，取消置顶不清除大图，便于再次置顶时沿用
        defaualVal(update);
        XTDServiceConfig saved = xtdServiceConfigRepository.saveEntity(update);
        if (isTop) {
            clearOtherTopService(entity.getMallid(), saved.getId());
        }
        return true;
    }

    /**
     * 拖拽排序：批量更新 SortOrder
     */
    public Boolean sortService(XTDSortServiceRequest request) {
        if (request.getSortItems() == null || request.getSortItems().isEmpty()) {
            throw new BizException(0, "排序列表不能为空");
        }
        for (XTDSortServiceRequest.SortItem item : request.getSortItems()) {
            XTDServiceConfig entity = xtdServiceConfigRepository.queryById(item.getId());
            if (entity == null) continue;
            XTDServiceConfig update = entity.CreateEntity(true);
            update.setSortOrder(item.getSortOrder());
            defaualVal(update);
            xtdServiceConfigRepository.saveEntity(update);
        }
        return true;
    }

    /**
     * 单条修改 SortOrder（主服务和子服务通用）
     */
    public Boolean updateSortOrder(XTDUpdateSortOrderRequest request) {
        XTDServiceConfig entity = xtdServiceConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "服务不存在");
        }
        XTDServiceConfig update = entity.CreateEntity(true);
        update.setSortOrder(request.getSortOrder());
        defaualVal(update);
        xtdServiceConfigRepository.saveEntity(update);
        return true;
    }

    /**
     * 取消指定 MallID 下除 excludeId 外所有主服务的置顶状态
     * 用于保证一个 MallID 下最多只有一个置顶主服务
     */
    private void clearOtherTopService(long mallId, long excludeId) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("Level").is(1)
                .and("IsTop").is(true)
                .and("_id").ne(excludeId);
        List<XTDServiceConfig> list = xtdServiceConfigRepository.query(criteria);
        if (list == null || list.isEmpty()) {
            return;
        }
        for (XTDServiceConfig item : list) {
            XTDServiceConfig update = item.CreateEntity(true);
            update.setTop(false);
            defaualVal(update);
            xtdServiceConfigRepository.saveEntity(update);
        }
    }

    /**
     * 获取指定 MallID 和层级下当前最大 SortOrder
     */
    private long getMaxSortOrder(long mallId, int level) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("Level").is(level);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "SortOrder"));
        query.limit(1);
        List<XTDServiceConfig> list = xtdServiceConfigRepository.query(query);
        if (list != null && !list.isEmpty()) {
            return list.get(0).getSortOrder();
        }
        return 0;
    }

    //endregion

    //region 车场首页配置

    @Autowired
    private CustomComponentRepository parkHomeComponentRepository;

    private static final String PARK_HOME_PAGE_CONFIG_CODE = "XTD_Park_Home_Page_Config";

    /**
     * 更新车场首页配置
     *
     * @return
     */
    public BizResult updateParkHomeConfig(UpdateCustomComponentRequest request) {
        if (StringUtils.isEmpty(request.getComponentContent())) {
            return new BizResult(0, "配置内容不能为空");
        }
        var component = ModelConverterUtil.toVo(request, CustomComponent.class);
        component.setMallid(request.getMallID());
        component.setComponentCode(PARK_HOME_PAGE_CONFIG_CODE);
        defaualVal(component);
        if (parkHomeComponentRepository.existsByCode(request.getMallID(), component.getComponentCode())) {
            component = parkHomeComponentRepository.updateComponent(component);
            if (component == null) {
                return new BizResult(0, "操作失败");
            }
        } else {
            component = parkHomeComponentRepository.saveEntity(component);
            if (component.getId() <= 0) {
                return new BizResult(0, "操作失败");
            }
        }
        return new BizResult();
    }

    /**
     * 查询车场首页配置
     *
     * @return
     */
    public BizResult<String> getParkHomeConfig(BaseMallIDRequest request) {
        var result = parkHomeComponentRepository.getComponent(request.getMallID(), PARK_HOME_PAGE_CONFIG_CODE);
        if (result == null) {
            return new BizResult<>("");
        } else {
            return new BizResult<>(result.getComponentContent());
        }
    }
    //endregion
    //region 停车场配置

    @Autowired
    private XTDParkExtendRepository xtdParkExtendRepository;

    /**
     * 查询停车场配置分页列表
     */
    public BizResult<Pager<XTDParkExtendDto>> getParkExtendPageList(com.jd.mallcoo.custom.mp.contract.request.xtd.park.ParkExtendPageRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and(DBConsts.IS_DEL).ne(true);
        if (StringUtils.isNotEmpty(request.getParkName())) {
            criteria = criteria.and("ParkName").regex(request.getParkName());
        }
        if (request.getStatus() != null) {
            criteria = criteria.and("Status").is(request.getStatus());
        }
        var result = xtdParkExtendRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                criteria,
                XTDParkExtendDto.class,
                DBConsts.ID
        );
        return new BizResult<>(result);
    }

    /**
     * 获取停车场配置详情
     */
    public BizResult<XTDParkExtendDto> getParkExtend(IdRequest request) {
        var entity = xtdParkExtendRepository.queryById(request.getId());
        if (entity == null) {
            return new BizResult<>(0, "停车场配置不存在");
        }
        var dto = ModelConverterUtil.toVo(entity, XTDParkExtendDto.class);
        return new BizResult<>(dto);
    }

    /**
     * 新增或编辑停车场配置
     */
    public BizResult<XTDParkExtendDto> saveParkExtend(com.jd.mallcoo.custom.mp.contract.request.xtd.park.SaveParkExtendRequest request) {
        com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDParkExtend entity;
        if (request.getId() > 0) {
            com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDParkExtend origin = xtdParkExtendRepository.queryById(request.getId());
            if (origin == null) {
                return new BizResult<>(0, "停车场配置不存在");
            }
            entity = (com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDParkExtend) origin.CreateEntity(true);
        } else {
            entity = new com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDParkExtend();
            entity.setMallid(request.getMallID());
            entity.setStatus(1);
        }
        entity.setParkName(request.getParkName());
        entity.setParkCode(request.getParkCode());
        entity.setLatitude(request.getLatitude());
        entity.setLongitude(request.getLongitude());
        entity.setCoverImage(request.getCoverImage());
        defaualVal(entity);
        xtdParkExtendRepository.saveEntity(entity);
        var dto = ModelConverterUtil.toVo(entity, XTDParkExtendDto.class);
        return new BizResult<>(dto);
    }

    /**
     * 调整停车场状态（启用/禁用）
     */
    public BizResult<Boolean> updateParkExtendStatus(UpdateStatusRequest request) {
        var entity = xtdParkExtendRepository.queryById(request.getId());
        if (entity == null) {
            return new BizResult<>(0, "停车场配置不存在");
        }
        com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDParkExtend update =
                (com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDParkExtend) entity.CreateEntity(true);
        update.setStatus(request.getStatus());
        defaualVal(update);
        xtdParkExtendRepository.saveEntity(update);
        return new BizResult<>(true);
    }

    //endregion

    //region 一级业态分类管理

    @Autowired
    private ShopCategoryRepository shopCategoryRepository;

    /**
     * 获取一级业态分类列表（分页+名称模糊查询）
     * 直接读 XTDShopCategory 表，数据由 SyncShopData 接口同步写入
     */
    public BizResult<Pager<ShopCategoryDto>> getShopCategoryList(ShopCategoryPageRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and(DBConsts.IS_DEL).ne(true);
        if (StringUtils.isNotEmpty(request.getCategoryName())) {
            criteria = criteria.and("CategoryName").regex(request.getCategoryName());
        }
        var result = shopCategoryRepository.getPage(
                request.getPageIndex(), request.getPageSize(),
                criteria, ShopCategoryDto.class, DBConsts.ID);
        return new BizResult<>(result);
    }

    /**
     * 更新一级业态分类的增值服务清单
     */
    public BizResult<ShopCategoryDto> updateShopCategory(UpdateShopCategoryRequest request) {
        long mallID = request.getMallID();
        int categoryID = request.getCategoryID();
        ShopCategory entity = shopCategoryRepository.getByCategoryID(mallID, categoryID);
        if (entity == null) {
            return new BizResult<>(0, "未找到对应的业态分类，请先同步数据");
        }
        shopCategoryRepository.updateValueServices(entity.getId(), request.getValueServices());
        ShopCategoryDto dto = new ShopCategoryDto();
        dto.setId(entity.getId());
        dto.setCategoryID(entity.getCategoryID());
        dto.setCategoryName(entity.getCategoryName());
        dto.setShopCount(entity.getShopCount());
        dto.setValueServices(request.getValueServices());
        return new BizResult<>(dto);
    }

    /**
     * 批量导入一级业态增值服务（Excel，Type=8）
     * Excel 列：一级业态ID、增值服务（逗号分隔）、备注（结果回填）
     */
    public BizResult importShopCategoryValueServices(ImportShopCategoryValueServicesRequest request) {
        if (request == null || request.getMallID() <= 0) return new BizResult(0, "参数异常");
        if (StringUtils.isEmpty(request.getFileUrl())) return new BizResult(0, "文件地址不能为空");
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        long userId = currentUser != null ? currentUser.getId() : 0;
        String userName = currentUser != null ? currentUser.getName() : "System";
        XTDRelegationRecord record = new XTDRelegationRecord();
        record.setMallid(request.getMallID());
        record.setCreateTime(LocalDateTime.now());
        record.setCreator(userName); record.setCreatorId(userId);
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(userName); record.setUpdatorId(userId);
        record.setFileName(request.getFileName());
        record.setFileUrl(request.getFileUrl());
        record.setType(8);
        record.setProcessingStatus(ProcessingStatusEnum.UNENFORCED.getCode());
        record.setIsDel(false);
        final long fUid = userId; final String fName = userName;
        record.setLogs(new ArrayList<OperateLog>() {{ add(new OperateLog(fUid, fName, LocalDateTime.now(), "添加导入记录")); }});
        xtdRelegationRecordRepository.saveEntity(record);
        asyncService.asyncDo(() -> executeImportShopCategoryValueServices(request, record));
        return new BizResult();
    }

    private void executeImportShopCategoryValueServices(
            ImportShopCategoryValueServicesRequest request, XTDRelegationRecord record) {
        xtdRelegationRecordRepository.updateStatus(record.getId(),
                ProcessingStatusEnum.EXECUTING.getCode(),
                new OperateLog(0, "System", LocalDateTime.now(), "开始处理导入"), null, null);
        try {
            java.net.URL url = new java.net.URL(request.getFileUrl());
            String ext = org.apache.commons.io.FilenameUtils.getExtension(url.getPath()).toLowerCase();
            com.alibaba.excel.support.ExcelTypeEnum excelType;
            switch (ext) {
                case "xlsx": excelType = com.alibaba.excel.support.ExcelTypeEnum.XLSX; break;
                case "xls":  excelType = com.alibaba.excel.support.ExcelTypeEnum.XLS;  break;
                default:
                    xtdRelegationRecordRepository.updateStatus(record.getId(),
                            ProcessingStatusEnum.EXE_FAIL.getCode(),
                            new OperateLog(0, "System", LocalDateTime.now(), "不支持的文件类型：" + ext), 0L, 0L);
                    return;
            }
            List<ShopCategoryValueServicesExcelDto> dataList;
            try (java.io.InputStream in = url.openStream()) {
                dataList = com.alibaba.excel.EasyExcel.read(in)
                        .excelType(excelType).head(ShopCategoryValueServicesExcelDto.class)
                        .sheet().doReadSync();
            }
            if (CollectionUtils.isEmpty(dataList)) {
                xtdRelegationRecordRepository.updateStatus(record.getId(),
                        ProcessingStatusEnum.EXE_FAIL.getCode(),
                        new OperateLog(0, "System", LocalDateTime.now(), "未读取到可用数据"), 0L, 0L);
                return;
            }
            long total = 0L, success = 0L;
            for (ShopCategoryValueServicesExcelDto row : dataList) {
                total++;
                if (row == null) continue;
                row.setRemarks(null);
                String catIdStr = row.getCategoryId() == null ? null : row.getCategoryId().trim();
                if (StringUtils.isEmpty(catIdStr)) { row.setRemarks("一级业态ID为空"); continue; }
                int categoryId;
                try { categoryId = Integer.parseInt(catIdStr); }
                catch (NumberFormatException ex) { row.setRemarks("一级业态ID格式非法"); continue; }
                ShopCategory entity = shopCategoryRepository.getByCategoryID(request.getMallID(), categoryId);
                if (entity == null) { row.setRemarks("未找到对应的业态类"); continue; }
                List<String> valueServices = new ArrayList<>();
                if (StringUtils.isNotEmpty(row.getValueServices())) {
                    for (String item : row.getValueServices().split(",")) {
                        String t = item.trim(); if (!t.isEmpty()) valueServices.add(t);
                    }
                }
                shopCategoryRepository.updateValueServices(entity.getId(), valueServices);
                row.setRemarks("成功"); success++;
            }
            String resultUrl = null;
            try {
                String fn = "业态增值服务导入结果_" + com.jd.mallcoo.custom.common.utils.DateTimeUtil.formatDateyyyyMMddHHmmss(cn.hutool.core.date.DateTime.now()) + ".xlsx";
                resultUrl = commonUploadUtil.upload(dataList, fn, ShopCategoryValueServicesExcelDto.class);
            } catch (Exception ignore) {}
            String summary = String.format("导入完成：成功 %d/%d 行", success, total);
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_SUCCESS.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), summary), total, success, resultUrl);
        } catch (Exception ex) {
            xtdRelegationRecordRepository.updateStatus(record.getId(),
                    ProcessingStatusEnum.EXE_FAIL.getCode(),
                    new OperateLog(0, "System", LocalDateTime.now(), "执行异常：" + ex.getMessage()), null, null);
        }
    }

    //endregion

    //region 住宅积分转化
    @Autowired
    private IRepository<XTDExchangePointsRule> xtdExchangePointsRuleIRepository;
    @Autowired
    private IRepository<XTDExchangePointsRecord> xtdExchangePointsRecordIRepository;

    /**
     * 获取住宅积分转化规则
     * @param request
     * @return
     */
    public BizResult<XTDExchangePointsRule> exchangeRuleDetail(BaseMallIDRequest request) {
        var rule = xtdExchangePointsRuleIRepository.queryOneByMallId(request.getMallID());
        return BizResultUtil.success(rule);
    }

    /**
     * 更新住宅积分转化规则
     * @param request
     * @return
     */
    public BizResult updateExchangeRule(UpdateXTDExchangeRuleRequest request) {
        var rule = ModelConverterUtil.toVo(request, XTDExchangePointsRule.class);
        rule.setMallid(request.getMallID());
        var existRule = xtdExchangePointsRuleIRepository.queryOneByMallId(request.getMallID());
        if (existRule == null) {
            defaualVal(rule);
            xtdExchangePointsRuleIRepository.saveEntity(rule);
        } else {
            XTDExchangePointsRule newRule = existRule.CreateEntity();
            newRule.setEffectiveTime(rule.getEffectiveTime());
            newRule.setOriginPoints(rule.getOriginPoints());
            newRule.setDestPoints(rule.getDestPoints());
            newRule.setMinExUnit(rule.getMinExUnit());
            newRule.setLimitType(rule.getLimitType());
            newRule.setLimitNum(rule.getLimitNum());
            newRule.setOriginType(rule.getOriginType());
            newRule.setDestType(rule.getDestType());
            newRule.setMaxPointsPre(rule.getMaxPointsPre());
            newRule.setMinPointsPre(rule.getMinPointsPre());
            newRule.setExchangeRules(rule.getExchangeRules());
            defaualVal(newRule);
            xtdExchangePointsRuleIRepository.updateById(newRule);
        }
        return new BizResult();
    }

    /**
     * 住宅积分转化记录分页查询
     * @param request
     * @return
     */
    public BizResult exchangeRecordList(XTDExchangeRecordRequest request) {
        Criteria criteria = getExchangeRecordCriteria(request);
        var result = xtdExchangePointsRecordIRepository.getPage(request.getPageModel(),
                criteria, XTDExchangePointsRecord.class, "CreateTime");
        return new BizResult(result);
    }

    private Criteria getExchangeRecordCriteria(XTDExchangeRecordRequest request) {
        Criteria criteria = Criteria.where("MallID")
                .is(request.getMallID()).and("Status").is(1);

        if (StringUtils.isNotEmpty(request.getDestUserId())) {
            criteria.and("DestUserId").is(request.getDestUserId());
        }
        if (StringUtils.isNotEmpty(request.getMobile())) {
            criteria.and("Mobile").is(request.getMobile());
        }
        if (StringUtils.isNotEmpty(request.getCardNo())) {
            criteria.and("CardNo").is(request.getCardNo());
        }

        Criteria cri = null;
        if (request.getCreateTimeStart() != null) {
            cri = Criteria.where(DBConsts.CREATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if (cri == null) {
                cri = Criteria.where(DBConsts.CREATE_TIME).lt(request.getCreateTimeEnd());
            } else {
                cri.lt(request.getCreateTimeEnd());
            }
        }
        if (cri != null) {
            criteria.andOperator(cri);
        }
        return criteria;
    }

    /**
     * 住宅积分转化记录导出列表（供 Controller 组装导出任务）
     * @param request
     * @return
     */
    public List<XTDExchangePointsRecordDto> exchangeRecordExportList(XTDExchangeRecordRequest request) {
        Criteria criteria = getExchangeRecordCriteria(request);
        List<XTDExchangePointsRecord> recordList = xtdExchangePointsRecordIRepository.query(criteria);
        var retRecords = new ArrayList<XTDExchangePointsRecordDto>();
        for (var record : recordList) {
            XTDExchangePointsRecordDto recordDto = new XTDExchangePointsRecordDto();
            recordDto.setExchangeNo(record.getExchangeNo());
            recordDto.setMobile(record.getMobile());
            recordDto.setCardNo(record.getCardNo());
            recordDto.setDestUserId(record.getDestUserId());
            recordDto.setOriginPoints(record.getOriginPoints());
            recordDto.setDestPoints(record.getDestPoints());
            recordDto.setStatus("");
            if (record.getStatus() == 0)
                recordDto.setStatus("兑换中");
            else if (record.getStatus() == 1)
                recordDto.setStatus("兑换成功");
            else
                recordDto.setStatus("兑换失败");
            if (record.getCreateTime() != null)
                recordDto.setCreateTime(LocalDateTimeUtil.formatNormal(record.getCreateTime()));
            retRecords.add(recordDto);
        }
        return retRecords;
    }
    //endregion
}
