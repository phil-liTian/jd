package com.jd.mallcoo.tuan.host.mp.controller.api;

import cn.hutool.core.util.DesensitizedUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.CouponStatus;
import com.jd.mallcoo.tuan.common.enums.OrderRefundStatus;
import com.jd.mallcoo.tuan.common.enums.TuanShareStatus;
import com.jd.mallcoo.tuan.common.enums.TuanWithdrawStatus;
import com.jd.mallcoo.tuan.common.utils.DesensitizationUtil;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.host.mp.controller.BaseController;
import com.jd.mallcoo.tuan.mp.contract.request.ShareProfitListRequest;
import com.jd.mallcoo.tuan.mp.contract.response.ShareProfitDetailModel;
import com.jd.mallcoo.tuan.mp.core.service.OrderBusiness;
import com.jd.mallcoo.tuan.mp.core.service.ShareProfitBusiness;
import com.jd.mallcoo.tuan.pojo.mongo.TuanShareDetail;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.util.StringUtils;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.math.BigDecimal;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@RestController
@RequestMapping("ShareProfitApi/")
public class ShareProfitApiController extends BaseController {

    @Autowired
    private ShareProfitBusiness shareProfitBusiness;

    @Autowired
    private OrderBusiness orderBusiness;

    @Value("${url.config.SiteDomain.CardVoucherMP.Url}")
    private String CardVoucherMP;
    @Value("${url.config.SiteDomain.PayCenterMP.Url}")
    private String PayCenterMP;

    /**
     * 获取拼单列表
     *
     * @param request 分润列表请求
     * @return 分润列表响应
     */
    @PostMapping("GetShareList")
    @Operation(summary = "获取拼单列表")
    public ResultVO<Pager<ShareProfitDetailModel>> getShareList(@RequestBody ShareProfitListRequest request) {

        // 获取进件工单列表
        Pager<TuanShareDetail> pager = shareProfitBusiness.getShareList(request);

        List<ShareProfitDetailModel> result = new ArrayList<>();

        if (pager != null && pager.getData() != null && pager.getTotalCount() > 0) {

            List<String> oids = pager.getData().stream().map(TuanShareDetail::getTuanOrderId).collect(Collectors.toList());

            // 获取订单明细表
            List<OrderItem> orderItemList = orderBusiness.getOrderItemListByOrderIdList(oids);
            var desensitizationModel = isHasOperatePermission(false);
            for (TuanShareDetail item : pager.getData()) {
                ShareProfitDetailModel model = new ShareProfitDetailModel();
                model.setID(item.getId());
                model.setMallId(item.getMallId());
                model.setUserMobile(!StringUtils.hasText(item.getUserMobile()) ? "--" : DesensitizationUtil.desensitized(item.getUserMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));
                model.setNickName(DesensitizationUtil.desensitized(item.getNickName(), DesensitizedUtil.DesensitizedType.CHINESE_NAME, desensitizationModel.getIsNickName()));
                model.setCouponRuleNo(item.getCouponRuleNo());

                model.setOrderTime(item.getOrderTime() == null ? "--" : item.getOrderTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                model.setPayTime(item.getPayTime() == null ? "--" : item.getPayTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                model.setShareSuccessTime(item.getShareStatus() == TuanShareStatus.Success.getCode() && item.getShareSuccessTime() != null ? item.getShareSuccessTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) : "--");
                model.setOrderName(item.getOrderName());
                model.setCouponName(item.getCouponName());
                model.setTuanOrderId(item.getTuanOrderId() != null ? item.getTuanOrderId() : "");
                model.setTuanId(item.getTuanId());
                model.setShareAmount(item.getShareAmount());
                model.setCouponAmount(item.getCouponAmount());
                model.setMallCommissionRateDesc(item.getMallCommissionRate().compareTo(BigDecimal.ZERO) > 0 ? item.getMallCommissionRate() + "%" : "0");
                model.setMallCommissionAmount(item.getMallCommissionAmount());
                model.setUserId(item.getUserId());
                model.setTuanId(item.getTuanId());

                model.setTuanShareOrderId(item.getTuanShareOrderId() != null ? item.getTuanShareOrderId() : "--");
                model.setPayShareOrderId(item.getPayShareOrderId() != null ? item.getPayShareOrderId() : "--");

                model.setWithdrawStatusDesc("--");
                model.setShareStatusDesc("--");
                model.setSharePayeeName("--");
                model.setShareStatusDesc(item.getShareStatus() == TuanShareStatus.CreateFailed.getCode() || item.getShareStatus() == TuanShareStatus.Waiting.getCode() ? TuanShareStatus.Waiting.getDesc() : EnumUtil.getDesc(item.getShareStatus(), TuanShareStatus.class));
                model.setSharePayeeName(item.getSharePayeeName() != null ? item.getSharePayeeName() : "--");

                if (item.getShareStatus() != TuanShareStatus.NotNeedShare.getCode()) {
                    model.setWithdrawStatusDesc(item.getWithdrawStatus() == TuanWithdrawStatus.Withdrawable.getCode() ? "是" : "否");
                }
                model.setCouponStatusDesc(EnumUtil.getDesc(item.getCouponStatus(), CouponStatus.class));
                model.setCouponDetailMpUrl(CardVoucherMP + "CardVoucher/VoucherDetailsList?mallID=" + item.getMallId() + "&groupID=1&ruleNo=" + item.getCouponRuleNo() + "&businessID=" + item.getTuanOrderItemId());

                model.setPayShareOrderListUrl("");
                if (StringUtils.hasText(item.getPayShareOrderId()) && (item.getShareStatus() == TuanShareStatus.Sharing.getCode() || item.getShareStatus() == TuanShareStatus.Success.getCode())) {
                    model.setPayShareOrderListUrl(PayCenterMP + "ShareOrder/List?mallID=" + item.getMallId() + "&groupID=3&shareOrderId=" + item.getPayShareOrderId());
                }

                OrderItem currentOrderItem = orderItemList.stream().filter(p -> p.getId().equals(item.getTuanOrderItemId())).findFirst().orElse(null);

                boolean isRefund = (currentOrderItem != null && (currentOrderItem.getRefundStatus() == OrderRefundStatus.Auditing.getCode() ||
                        currentOrderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode() ||
                        currentOrderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() ||
                        currentOrderItem.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode() ||
                        currentOrderItem.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode() ||
                        currentOrderItem.getRefundStatus() == OrderRefundStatus.RefundApplying.getCode())
                );
                model.setRefundDesc("否");
                if (isRefund) {
                    model.setRefundDesc("是");
                }
                result.add(model);
            }
        }
        return ResultVOUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), pager.getTotalCount(), result));
    }
}