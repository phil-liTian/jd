package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.Consume;
import org.apache.ibatis.annotations.Param;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public interface ConsumeMapper extends BaseMapper<Consume> {
    List<Consume> GetOneByShopIdRefID(@Param("projectId") Long projectId, @Param("shopId") Long shopId, @Param("refId") String refId);

    List<Consume> GetConsumeByShopId(@Param("projectId") Long projectId, @Param("shopId") Long shopId, @Param("tradeNo") String tradeNo);

    List<Consume> GetConsumeByShopCode(@Param("projectId") Long projectId, @Param("shopCode") String shopCode, @Param("tradeNo") String tradeNo);

    List<Consume> GetConsumeByShopIdAndAmount(@Param("projectId") Long projectId, @Param("shopId") Long shopId,
                                        @Param("amount") BigDecimal amount, @Param("tradeTime") LocalDateTime tradeTime);

    List<Consume> GetConsumeByShopCodeAndAmount(@Param("projectId") Long projectId, @Param("shopCode") String shopCode,
                                          @Param("amount") BigDecimal amount, @Param("tradeTime") LocalDateTime tradeTime);

    List<Consume> GetConsumeByShopIdOrShopCodeAndAmountAndDviceId(@Param("projectId") Long projectId, @Param("shopId") Long shopId,
                                                            @Param("shopCode") String shopCode, @Param("amount") BigDecimal amount,
                                                            @Param("tradeTime") LocalDateTime tradeTime, @Param("deviceId") String deviceId);

    List<Consume> GetConsumeByShopIdAndAmountAndDviceId(@Param("projectId") Long projectId, @Param("shopId") Long shopId,
                                                  @Param("amount") BigDecimal amount, @Param("tradeTime") LocalDateTime tradeTime,
                                                  @Param("deviceId") String deviceId);

    List<Consume> GetConsumeByShopCodeAndAmountAndDviceId(@Param("projectId") Long projectId, @Param("shopCode") String shopCode,
                                                    @Param("amount") BigDecimal amount, @Param("tradeTime") LocalDateTime tradeTime,
                                                    @Param("deviceId") String deviceId);

    List<Consume> GetConsumeByShopIdAndAmountAndTradeSerialNo(@Param("projectId") Long projectId, @Param("shopId") Long shopId,
                                                        @Param("amount") BigDecimal amount, @Param("tradeTime") LocalDateTime tradeTime,
                                                        @Param("tradeSerialNo") String tradeSerialNo);

    List<Consume> GetConsumeByShopCodeAndAmountAndTradeSerialNo(@Param("projectId") Long projectId, @Param("shopCode") String shopCode,
                                                          @Param("amount") BigDecimal amount, @Param("tradeTime") LocalDateTime tradeTime,
                                                          @Param("tradeSerialNo") String tradeSerialNo);

    List<Consume> GetConsumeByShopIdAndAmountAndConsBonusOriginAndUserId(@Param("projectId") Long projectId, @Param("shopId") Long shopId,
                                                                   @Param("amount") BigDecimal amount, @Param("tradeTime") LocalDateTime tradeTime,
                                                                   @Param("consBonusOrigin") Integer consBonusOrigin, @Param("userId") Long userId);

    List<Consume> GetConsumeByShopCodeAndAmountAndConsBonusOriginAndUserId(@Param("projectId") Long projectId, @Param("shopCode") String shopCode,
                                                                     @Param("amount") BigDecimal amount, @Param("tradeTime") LocalDateTime tradeTime,
                                                                     @Param("consBonusOrigin") Integer consBonusOrigin, @Param("userId") Long userId);
}
