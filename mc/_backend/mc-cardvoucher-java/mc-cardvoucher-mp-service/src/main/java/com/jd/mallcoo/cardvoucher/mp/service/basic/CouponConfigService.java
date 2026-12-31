package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.entity.basic.CouponConfig;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.repository.basic.CouponConfigRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.shared.MallConfigRepository;
import com.jd.mallcoo.spmall.pojo.MallConfig;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 卡券系统配置服务
 * 对应 C#: CouponConfigService
 */
@Slf4j
@Service
public class CouponConfigService {

    @Autowired
    private CouponConfigRepository couponConfigRepository;

    @Autowired
    private MallConfigRepository mallConfigRepository;

    /**
     * 更改商户券配置
     *
     * @param mallID     商场ID
     * @param isAuditShopRule 是否需要审核
     * @return 是否成功
     */
    public MPResponse updateShopRuleConfig(long mallID, boolean isAuditShopRule) {
        MPResponse result = new MPResponse();
        result.setCode(Code.Success.getCode());

        if (mallID <= 0) {
            result.setCode(Code.ParameterError.getCode());
            return result;
        }
          couponConfigRepository.updateShopRuleAudit(mallID, isAuditShopRule);
        return  result;
    }

    /**
     * 是否需要审核商户券模板
     *
     * @param mallID 商场ID
     * @return true：需要审核，false：不需要审核
     */
    public boolean isAuditShopRule(long mallID) {
        CouponConfig config = couponConfigRepository.get(new QueryWrapper<CouponConfig>().eq("_id", mallID));
        if (config == null) {
            return false;
        }
        return config.getIsAuditShopRule();
    }

    /**
     * 获取商场关于卡券系统的配置信息
     *
     * @param mallID 商场ID
     * @return 卡券配置
     */
    public CouponConfig getByMallID(long mallID) {
        return couponConfigRepository.get(new QueryWrapper<CouponConfig>().eq("_id", mallID));
    }

    /**
     * 获取商场配置
     *
     * @param mallID 商场ID
     * @return 商场配置
     */
    public MallConfig getMallConfig(long mallID) {
        return mallConfigRepository.get(mallID);
    }
}
