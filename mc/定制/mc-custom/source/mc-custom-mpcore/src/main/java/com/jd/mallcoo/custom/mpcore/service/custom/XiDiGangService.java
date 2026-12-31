package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.xidigang.SettlementStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.xidigang.*;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGCouponMerchantListRes;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGCouponSummationRes;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGSettlementListRes;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGCouponRecordDetailRes;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetCouponVerificationBIDataRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xidigang.XDGSettlementConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xidigang.XDGCouponSettlementRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.settlement.XDGCouponSettlementRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.settlement.XDGSettlement;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CompletableFuture;

/**
 * 熙地港结算单管理服务
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@Service
public class XiDiGangService extends ServiceBase {

    @Autowired
    private CustomExtConfigClient customExtConfigClient;
    @Autowired
    private XDGSettlementConfigRepository settlementConfigRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private XDGCouponSettlementRecordRepository couponSettlementRecordRepository;

    //region 结算单 配置
    /**
     * 新增/编辑结算单配置
     */
    public BizResult<Boolean> saveSettlementConfig(XDGSaveSettlementRequest request) {
        try {
            // 实体构建
            XDGSettlement entity = XDGSettlement.CreateEntity(XDGSettlement.class);
            BeanUtils.copyProperties(request, entity);
            entity.setMallid(request.getMallID());
            defaualVal(entity);

            // 生成结算单编号
            if (request.getId() == null || request.getId() == 0) {
                String settlementNo = generateSettlementNo(request.getMallID());
                entity.setSettlementNo(settlementNo);
                entity.setStatus(SettlementStatusEnum.DRAFT.getCode());
            }

            // TODO: 保存到数据库
            XDGSettlement savedEntity = settlementConfigRepository.saveEntity(entity);
            //修改操作
            if (savedEntity == null) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }

            return new BizResult<>(true);
        } catch (Exception e) {
            throw new BizException(0, "保存结算单配置失败：" + e.getMessage());
        }
    }


    /**
     * 获取结算单详情
     */
    public BizResult<XDGSettlementListRes> getSettlementDetail(IdRequest request) {
        try {
            // TODO: 实现详情查询逻辑
            XDGSettlement detail = settlementConfigRepository.queryById(request.getId());
            if(detail != null){
                var result = ModelConverterUtil.toVo(detail, XDGSettlementListRes.class);
                return BizResultUtil.success(result);
            }
            return BizResultUtil.fail(0, "结算单不存在");
        } catch (Exception e) {
            throw new BizException(0, "获取结算单详情失败：" + e.getMessage());
        }
    }

    /**
     * 分页获取结算单列表
     */
    public BizResult<Pager<XDGSettlementListRes>> getSettlementList(XDGSettlementListRequest request) {
        try {

            Pager<XDGSettlementListRes> pageInfo = settlementConfigRepository.qrySettlementListPage(request);
            return BizResultUtil.success(pageInfo);

        } catch (Exception e) {
            throw new BizException(0, "查询结算单列表失败：" + e.getMessage());
        }
    }

    /**
     * 修改结算单状态
     */
    public BizResult<Boolean> updateSettlementStatus(XDGSettlementStatusRequest request) {
        try {
            // TODO: 实现状态修改逻辑
            XDGSettlement entity = XDGSettlement.CreateEntity(XDGSettlement.class);
            if (request.getStatus() != null) {
                if (request.getStatus() == 1) {
                    //推送
                    entity.setStatus(1);
                } else if (request.getStatus() == 3) {
                    //作废
                    entity.setStatus(3);
                } else if (request.getStatus() == -1) {
                    //删除
                    entity.setIsDel(true);
                }
                entity.setId(request.getId());
                XDGSettlement queryById = settlementConfigRepository.queryById(entity);
                if (queryById == null) {
                    throw new BizException(0, "结算单信息不存在！");
                }
                if(request.getStatus() == -1 && queryById.getStatus() != 0) {
                    throw new BizException(0, "删除失败，结算单已推送！");
                }
                defaualVal(entity);

                if(request.getStatus() == 1){
                    //todo 推送 获取BI核销券数据
                    CompletableFuture.runAsync(() -> {
                        GetCouponVerificationBIDataRequest biDataRequest = new GetCouponVerificationBIDataRequest();
                        biDataRequest.MallID = request.getMallID();
                        biDataRequest.SettlementID = request.getId();
                        customExtConfigClient.GetCouponVerificationBIData(biDataRequest);
                    });

                }else if(request.getStatus() == 3){
                    //作废 同步批量处理已有券核销记录
                    try {
                        // 根据 mallID 和 settlementId 查询并更新 XDGCouponSettlementRecord 表数据状态为作废(2)
                        Long mallId = request.getMallID();
                        Long settlementId = request.getId();
                        
                        // 批量更新券核销记录状态为作废
                        Boolean updateResult = couponSettlementRecordRepository.batchUpdateStatusByMallIdAndSettlementId(
                            mallId, settlementId, 3, getCurrUser().getId(), getCurrUser().getName()); // 3: 已作废
                        
                        if (!updateResult) {
                            // 记录日志但不影响主流程
                            System.err.println("批量更新券核销记录状态失败 - mallId: " + mallId + ", settlementId: " + settlementId);
                        }
                    } catch (Exception e) {
                        // 记录异常但不影响主流程
                        System.err.println("批量更新券核销记录状态异常: " + e.getMessage());
                    }
                }

                if (settlementConfigRepository.updateById(entity)) {
                    return BizResultUtil.success(true);
                }
            }
            return BizResultUtil.fail(0, "操作失败！");

        } catch (Exception e) {
            throw new BizException(0, "修改结算单状态失败：" + e.getMessage());
        }
    }

    //endregion



    /**
     * 查询结算单券核销记录详情
     */
    public BizResult<Pager<XDGCouponRecordDetailRes>> getCouponRecordDetail(XDGCouponRecordDetailRequest request) {
        try {
            // TODO: 实现券核销记录查询逻辑
            Pager<XDGCouponRecordDetailRes> pageInfo = couponSettlementRecordRepository.qryCouponSettlementPage(request);
            return BizResultUtil.success(pageInfo);
            
        } catch (Exception e) {
            throw new BizException(0, "查询券核销记录详情失败：" + e.getMessage());
        }
    }


    /**
     * 查询结算单券核销记录详情
     */
    public BizResult<XDGCouponSummationRes> getCouponSummation(XDGCouponSummationRequest request) {
        try {
            // TODO: 实现券核销记录查询逻辑
            List<XDGCouponSettlementRecord> pageInfo = couponSettlementRecordRepository.queryByMallIdAndSettlementId(request.getMallID(),
                    request.getSettlementId());
            XDGCouponSummationRes res = new XDGCouponSummationRes();
            if(!CollectionUtils.isEmpty(pageInfo)){

                var count = pageInfo.stream().mapToLong(XDGCouponSettlementRecord::getVerificationCount).sum();
                res.setVerificationCount(count);

                var costSum = pageInfo.stream()
                        .map(XDGCouponSettlementRecord::getCouponCostSum)
                        .filter(Objects::nonNull)
                        .reduce(BigDecimal.ZERO, BigDecimal::add);
                res.setCouponCostSum(costSum);
                
                var subsidySum = pageInfo.stream()
                        .map(XDGCouponSettlementRecord::getCouponSubsidySum)
                        .filter(Objects::nonNull)
                        .reduce(BigDecimal.ZERO, BigDecimal::add);
                res.setCouponSubsidySum(subsidySum);

                return BizResultUtil.success(res);
            }

            return BizResultUtil.fail("查询券核销统计异常");

        } catch (Exception e) {
            throw new BizException(0, "查询券核销记录详情失败：" + e.getMessage());
        }
    }


    /**
     * 删除结算单配置
     */
    public BizResult<Boolean> deleteSettlement(IdRequest request) {
        try {
            // TODO: 实现删除逻辑
            // 1. 验证结算单是否存在
            // 2. 验证是否可以删除（只有草稿状态才能删除）
            // 3. 删除结算单及相关数据
            
            return new BizResult<>(true);
        } catch (Exception e) {
            throw new BizException(0, "删除结算单失败：" + e.getMessage());
        }
    }


    /**
     * 导出结算单数据
     */
    public BizResult<String> exportSettlement(XDGSettlementListRequest request) {
        try {
            // TODO: 实现导出逻辑
            // 1. 查询数据
            // 2. 生成Excel文件
            // 3. 返回文件路径或下载链接
            
            return new BizResult<>("导出功能待实现");
        } catch (Exception e) {
            throw new BizException(0, "导出结算单数据失败：" + e.getMessage());
        }
    }

    /**
     * 导出券核销记录数据
     */
    public BizResult<String> exportCouponRecord(XDGCouponRecordDetailRequest request) {
        try {
            // TODO: 实现导出逻辑
            
            return new BizResult<>("导出功能待实现");
        } catch (Exception e) {
            throw new BizException(0, "导出券核销记录数据失败：" + e.getMessage());
        }
    }

    /**
     * 生成结算单编号
     * 格式：SET + YYYYMMDD + 流水号 (如：SET20240131001)
     */
    private String generateSettlementNo(long mallID) {
        String dateStr = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd"));
        // TODO: 实现流水号生成逻辑，这里暂时使用随机数
        var orderNo = autoIncrementedStringRepository.getNextCode("JS" + dateStr, mallID, XDGSettlement.class.getName(), "SettlementNo", 0L, "000000");
        return orderNo;
    }

    /**
     * 获取状态名称
     */
    private String getStatusName(Integer status) {
        if (status == null) {
            return "未知";
        }
        switch (status) {
            case 1:
                return "待确认";
            case 2:
                return "已确认";
            case 3:
                return "已作废";
            case 4:
                return "已完成";
            default:
                return "未知状态";
        }
    }
    
    /**
     * 查询券核销商户列表
     * 按商户维度聚合券核销记录
     */
    public BizResult<List<XDGCouponMerchantListRes>> getCouponMerchantList(XDGCouponRecordDetailRequest request) {
        try {
            // 查询券核销商户列表
            List<XDGCouponMerchantListRes> pageInfo = couponSettlementRecordRepository.qryCouponMerchantPage(request);
            for (XDGCouponMerchantListRes res : pageInfo) {
                res.setStatus(res.getStatus());
            }
            return BizResultUtil.success(pageInfo);
            
        } catch (Exception e) {
            throw new BizException(0, "查询券核销商户列表失败：" + e.getMessage());
        }
    }
}