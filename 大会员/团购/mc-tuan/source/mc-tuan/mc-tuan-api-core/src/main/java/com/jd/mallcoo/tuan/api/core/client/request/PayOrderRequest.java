package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.ParkingExtenssion;
import com.jd.mallcoo.tuan.api.core.client.dto.UserAuth;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import org.apache.commons.lang3.StringUtils;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Map;

@Data
public class PayOrderRequest {
    @Schema(description = "订单编号")
    @JsonProperty("OrderNo")
    private String orderNo;

    @Schema(description = "支付金额")
    @JsonProperty("Amount")
    private BigDecimal amount;

    @Schema(description = "集团ID")
    @JsonProperty("ProjectId")
    private long projectId;

    @Schema(description = "商场ID")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "订单标题")
    @JsonProperty("OrderDes")
    private String orderDes;

    @Schema(description = "交易发起人")
    @JsonProperty("UserId")
    private long userId;

    @Schema(description = "过期时间（分钟）")
    @JsonProperty("ExpireMintues")
    private int expireMintues;

    @Schema(description = "应用类型（交易中心）")
    @JsonProperty("PayTarget")
    private int payTarget;

    @Schema(description = "支付成功时跳转的Url")
    @JsonProperty("ReturnUrl")
    private String returnUrl;

    @Schema(description = "交易创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "扩展字段，比如停车的时长等信息序列化后的字符串")
    @JsonProperty("ExtendStr")
    private String extendStr;

    @Schema(description = "折扣信息")
    @JsonProperty("DiscountList")
    private Map<String, BigDecimal> discountList;

    @Schema(description = "订单详细信息，可包含如团购ID等信息")
    @JsonProperty("Body")
    private Map<String, String> body;

    @Schema(description = "支付账号路由规则")
    @JsonProperty("RouteParam")
    private Map<String, String> routeParam;

    @Schema(description = "订单类型")
    @JsonProperty("OrderType")
    private String orderType;

    @Schema(description = "车场扩展（车场专用）")
    @JsonProperty("ParkingExtend")
    private ParkingExtenssion parkingExtend;

    @Schema(description = "是否仅支持平安付")
    @JsonProperty("AllowPaPayOnly")
    private boolean allowPaPayOnly;

    @Schema(description = "商品类型")
    @JsonProperty("GoodsType")
    private Integer goodsType;

    @Schema(description = "支付场景")
    @JsonProperty("TradeScene")
    private Integer tradeScene;

    @Schema(description = "指定用户信息")
    @JsonProperty("UserAuth")
    private UserAuth userAuth;

    /**
     * 验证支付单请求参数
     */
    public static boolean validate(PayOrderRequest request, String errMsg) {
        errMsg = StringUtils.EMPTY;
        if (request == null) {
            errMsg = "request对象不能为空;";
            return false;
        }

        if (request.getAmount().setScale(2, BigDecimal.ROUND_HALF_UP).doubleValue() < 0.01) {
            errMsg += "订单金额必须大于0";
        }

        if (StringUtils.isEmpty(request.getOrderNo())) {
            errMsg += "订单号不能为空;";
        }

        if (request.getCreateTime().plusMinutes(request.getExpireMintues()).isBefore(LocalDateTime.now())) {
            errMsg += String.format("过期时间必须大于%s;", LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        }

        if (request.getMallId() < 1) {
            errMsg += "商场ID不能小于1;";
        }

        return StringUtils.isEmpty(errMsg);
    }

    /**
     * tracing关键字
     */
    public String getSearchKey() {
        return orderNo;
    }
}
