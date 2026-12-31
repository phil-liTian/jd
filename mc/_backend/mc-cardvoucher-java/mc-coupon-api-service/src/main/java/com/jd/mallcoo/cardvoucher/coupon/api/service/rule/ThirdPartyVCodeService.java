package com.jd.mallcoo.cardvoucher.coupon.api.service.rule;

import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.ThirdPartyVCodeRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.ThirdPartyVCodeMapping;
import com.jd.mallcoo.cardvoucher.coupon.clientcode.ApiClientCode;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetTPVCodeInfoListModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetTPVCodeInfoListParam;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.entity.FailVCode;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.entity.VCode;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.model.ThirdVCodeBatchAddModel;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.param.ThirdVCodeBatchAddParam;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.*;

/**
 * 第三方券码 Service
 * 对应 C#: Mc.Coupon.API.Service.Rule.ThirdPartyVCodeService
 */
@Service
public class ThirdPartyVCodeService {

    private static final Logger logger = LoggerFactory.getLogger(ThirdPartyVCodeService.class);

    @Autowired
    private ThirdPartyVCodeRepository thirdPartyVCodeRepositoryAsync;

    @Autowired
    private CardVoucherRuleV2Repository cardVoucherRuleV2Repository;

    /**
     * 批量新增第三方券码到数据库中
     *
     * @param request                   请求参数
     * @param thirdPartyVCodeAddMaxCount 一次最多支持导入的券码数量
     * @return 响应结果
     */
    public APIResponse<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(ThirdVCodeBatchAddParam request, int thirdPartyVCodeAddMaxCount) {
        // 入参校验
        APIResponse<ThirdVCodeBatchAddModel> response = checkRequestByThirdVCodeAdd(request, thirdPartyVCodeAddMaxCount);
        if (response.getCode() != ApiClientCode.Success.getCode()) {
            return response;
        }

        // 获取对应券模板实体（查询CardVoucherRuleV2，忽略MallID）并 验证数据有效性
        CardVoucherRuleV2 cvr = null;
        if (request.getCardVoucherRuleID() > 0) {
            cvr = cardVoucherRuleV2Repository.getByCVRID(request.getCardVoucherRuleID());
        } else {
            cvr = cardVoucherRuleV2Repository.getByRuleNo(request.getCardVoucherRuleNo());
        }
        if (cvr == null || cvr.getId() <= 0) {
            response.setCode(ApiClientCode.DataError.getCode());
            response.setMessage(ApiClientCode.DataError.getDesc());
            return response;
        }

        // 非使用第三方券码的券模板，无法导入第三方券码
        if (!cvr.getIsThirdVCode()) {
            response.setCode(ApiClientCode.NotThirdPartyCouponCanNotImportThirdVCode.getCode());
            response.setMessage(ApiClientCode.NotThirdPartyCouponCanNotImportThirdVCode.getDesc());
            return response;
        }

        // 校验节点权限：券模板的CreateNodeID必须在请求的NodeIDList中 todo 暂时隐藏
//        if (request.getNodeIDList() == null || !request.getNodeIDList().contains(cvr.getCreateNodeId())) {
//            response.setCode(ApiClientCode.DataError.getCode());
//            response.setMessage("无权限修改");
//            return response;
//        }

        // 初始化返回数据
        ThirdVCodeBatchAddModel model = new ThirdVCodeBatchAddModel();
        model.setFailureList(new ArrayList<>());
        model.setSumCount(request.getVCodeList().size());
        model.setSuccessCount(0);
        model.setFailureCount(0);
        response.setData(model);

        // 去重处理
        List<VCode> deduplicatedList = removeVCodeRepetition(request.getVCodeList(), model.getFailureList());
        request.setVCodeList(deduplicatedList);

        // 存储重复数据的集合（用于恢复已删除的券码）
        List<VCode> repeatList = new ArrayList<>();
        LocalDateTime insertTime = LocalDateTime.now();

        // 生成批次编号
        Random random = new Random(System.currentTimeMillis());
        String batchNumber = String.format("%d%d%s%d", request.getOperateID(), cvr.getId(),
                insertTime.format(java.time.format.DateTimeFormatter.ofPattern("yyyyMMdd")), random.nextInt());

        // 将第三方券码新增到数据库中
        for (VCode item : request.getVCodeList()) {
            if (item == null || item.getCode() == null || item.getCode().isEmpty()) {
                model.getFailureList().add(createFailVCode(item, "券码为空"));
                continue;
            }

            if (!CouponBusiness.vCodeFormatCheck(item.getCode())) {
                model.getFailureList().add(createFailVCode(item, "券码格式不符合要求"));
                continue;
            }

            try {
                // 将券码保存到第三方券码表中
                ThirdPartyVCode tpcv = new ThirdPartyVCode();
                tpcv.setBatchNumber(batchNumber);
                tpcv.setCardVoucherRuleID(cvr.getId());
                tpcv.setImportID(request.getOperateID());
                tpcv.setImportName(request.getOperateName());
                tpcv.setImportTime(insertTime);
                tpcv.setRuleNo(cvr.getRuleNo());
                tpcv.setUseState(UseCouponState.Normal.getCode());
                tpcv.setVCode(item.getCode());
                tpcv.setState(State.Normal.getCode());
                tpcv.setType(cvr.getType());

                boolean result = thirdPartyVCodeRepositoryAsync.add(tpcv);
                if (!result) {
                    model.getFailureList().add(createFailVCode(item, "抱歉，该券码已存在"));
                    continue;
                }

                // 新增成功，成功数量 +1
                model.setSuccessCount(model.getSuccessCount() + 1);
            } catch (Exception ex) {
                // 如果新增报错了，则基本上是因为数据库中已经有该VCode，从而触发了主键索引
                repeatList.add(item);
                model.getFailureList().add(createFailVCode(item, String.format("抱歉，该券码已存在[%s]", ex.getMessage())));
                logger.error("第三方券码导入异常，券码: {}", item.getCode(), ex);
            }
        }

        // 循环判断已经存在的数据是否为已删除的，如果是则进行恢复
        for (VCode item : repeatList) {
            try {
                ThirdPartyVCode tpvc = thirdPartyVCodeRepositoryAsync.recoveryDeleteVCode(
                        cvr.getId(), item.getCode(), request.getOperateID(), request.getOperateName());
                if (tpvc != null && tpvc.getId() != null && !tpvc.getId().isEmpty()) {
                    model.setSuccessCount(model.getSuccessCount() + 1);

                    // 如果有值，则表示该VCode恢复成功，可以当作成功新增的VCode，也将其从错误的VCode集合中剔除掉
                    // 因为 catch 中是同一个对象，所以此处用 x.getVCode().getCode().equals(item.getCode()) 来将该对象删除
                    final String vcode = item.getCode();
                    model.getFailureList().removeIf(x -> x.getVCode() != null && vcode.equals(x.getVCode().getCode()));
                }
            } catch (Exception ex) {
                logger.error("恢复删除的第三方券码异常，券码: {}", item.getCode(), ex);
            }
        }

        // 导入失败数量 = 错误数量
        model.setFailureCount(model.getFailureList().size());

        // 判断是否需要进行库存操作（最终成功新增到数据库中的数量，同时也是对应券模板需要增加的库存）
        if (model.getSuccessCount() > 0) {
            CardVoucherRuleV2 updatedCvr = cardVoucherRuleV2Repository.operatingStoreCount(
                    cvr.getId(), model.getSuccessCount());

            // 判断库存是否操作失败
            if (updatedCvr == null || updatedCvr.getId() <= 0) {
                response.setCode(ApiClientCode.ImportSuccessStoreCountUpdateFailure.getCode());
                response.setMessage(ApiClientCode.ImportSuccessStoreCountUpdateFailure.getDesc());
                return response;
            }
        }

        return response;
    }

    /**
     * 第三方券码导入接口 - 入参校验
     *
     * @param request                   请求参数
     * @param thirdPartyVCodeAddMaxCount 一次最多支持导入的券码数量
     * @return 响应结果
     */
    private APIResponse<ThirdVCodeBatchAddModel> checkRequestByThirdVCodeAdd(ThirdVCodeBatchAddParam request, int thirdPartyVCodeAddMaxCount) {
        APIResponse<ThirdVCodeBatchAddModel> response = new APIResponse<>();
        response.setCode(ApiClientCode.Success.getCode());
        response.setMessage(ApiClientCode.Success.getDesc());

        if (request == null || request.getOperateID() <= 0
                || request.getOperateName() == null || request.getOperateName().isEmpty()
                || request.getVCodeList() == null || request.getVCodeList().isEmpty()
                || (request.getCardVoucherRuleID() <= 0 && (request.getCardVoucherRuleNo() == null || request.getCardVoucherRuleNo().isEmpty()))) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        // 过滤掉空值
        List<VCode> filteredList = new ArrayList<>();
        for (VCode vcode : request.getVCodeList()) {
            if (vcode != null && vcode.getCode() != null && !vcode.getCode().isEmpty()) {
                filteredList.add(vcode);
            }
        }
        request.setVCodeList(filteredList);

        if (request.getVCodeList().isEmpty()) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        // 限制数量验证
        if (request.getVCodeList().size() > thirdPartyVCodeAddMaxCount) {
            response.setCode(ApiClientCode.DataOverflow.getCode());
            response.setMessage(String.format("%s[限制数量：%d]", ApiClientCode.DataOverflow.getDesc(), thirdPartyVCodeAddMaxCount));
            return response;
        }

        return response;
    }

    /**
     * 第三方券码导入接口 - 去除重复券码
     *
     * @param vcodeList   接口入参券码
     * @param failureList 异常券码集合
     * @return 去重后的券码列表
     */
    private List<VCode> removeVCodeRepetition(List<VCode> vcodeList, List<FailVCode> failureList) {
        Map<String, VCode> vCodeDic = new HashMap<>();
        List<VCode> newVCodeList = new ArrayList<>();

        for (VCode vCodeItem : vcodeList) {
            if (vCodeItem == null || vCodeItem.getCode() == null) {
                continue;
            }

            if (vCodeDic.containsKey(vCodeItem.getCode())) {
                failureList.add(createFailVCode(vCodeItem, "券码重复"));
                continue;
            }

            vCodeDic.put(vCodeItem.getCode(), vCodeItem);
            newVCodeList.add(vCodeItem);
        }

        return newVCodeList;
    }

    /**
     * 创建失败的券码对象
     *
     * @param vCode   券码
     * @param message 错误信息
     * @return 失败券码对象
     */
    private FailVCode createFailVCode(VCode vCode, String message) {
        FailVCode failVCode = new FailVCode();
        failVCode.setVCode(vCode);
        failVCode.setMessage(message);
        return failVCode;
    }

    // 第三方券码不加前缀，所以可以在CardVoucherInfoV2.VCode中直接查询
    /*
     * 根据第三方券码，批量获取其对应的券ID信息
     *
     * @param request 接口入参
     * @return 响应结果
    public APIResponse<List<GetTPVCodeInfoListModel>> getTPVCodeInfoList(GetTPVCodeInfoListParam request) {
        APIResponse<List<GetTPVCodeInfoListModel>> response = new APIResponse<>();
        response.setCode(ApiClientCode.Success.getCode());
        response.setMessage(ApiClientCode.Success.getDesc());

        // 基础参数校验（MallID已废弃，不再校验）
        if (request == null || request.getVCodeList() == null || request.getVCodeList().isEmpty()) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        List<ThirdPartyVCode> tpVCodeList = thirdPartyVCodeRepositoryAsync.getListVCodes(request.getVCodeList());
        if (tpVCodeList == null || tpVCodeList.isEmpty()) {
            response.setCode(ApiClientCode.DataIsNull.getCode());
            response.setMessage(ApiClientCode.DataIsNull.getDesc());
            return response;
        }

        // 结果集拼接
        List<GetTPVCodeInfoListModel> resultList = ThirdPartyVCodeMapping.INSTANCE.toGetTPVCodeInfoListModel(tpVCodeList);
        response.setData(resultList);

        return response;
    }
    */
}