package com.jd.mallcoo.cardvoucher.ts.service.updatevcode;

import com.jd.mallcoo.cardvoucher.client.uniquecode.UniqueCodeClient;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponShowType;
import com.jd.mallcoo.cardvoucher.enums.CodeEnum;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.rule.CardVoucherRuleRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.UUID;

/**
 * Vcode null update
 * 对应 C#: UpdateVcodeService
 */
@Slf4j
@Service
public class UpdateVcodeService {

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    @Autowired
    private UniqueCodeClient uniqueCodeClient;

    /**
     * Vcode Null Update【Vcode更新服务使用】
     *
     * @return 处理结果
     */
//    public JobResponse<String> couponVcodeUpdate() {
//        return vcodeUpdate();
//    }

    /**
     * Vcode update
     *
     * @return 处理结果
     */
    private JobResponse<String> vcodeUpdate() {
        List<CardVoucherInfo> data = cardVoucherInfoRepository.getVcodeIsNull();
        if (data.isEmpty()) {
            return JobResponse.ok(null, "未找到需处理的券数据");
        }

        // 减少变更券表数据的次数
        String batchNo = UUID.randomUUID().toString().replace("-", "");

        for (CardVoucherInfo cvi : data) {
            if (cvi.getIsThirdVCode() != null && cvi.getIsThirdVCode()) {
                continue;
            }

            // 调用唯一码服务获取券码
             var uniqueData = uniqueCodeClient.getUniqueCodeByIDs(21,cvi.getId() + "","Num10");
            if (uniqueData != null && uniqueData.code == CodeEnum.SUCCESS.getCode() && uniqueData.data.containsKey(cvi.getId())) {
                // 临时使用随机生成的券码
                String vcode = CouponBusiness.synthetizeVCode(cvi.getType(),uniqueData.data.get(cvi.getId()), CouponShowType.None.getCode());
                cvi.setPlatformVCode(vcode);
                cvi.setVCode(vcode);
                cvi.setCenterVCode(CouponBusiness.getCenterVCode(vcode));

                cardVoucherInfoRepository.setVCode(cvi.getId(), cvi.getVCode(), cvi.getCenterVCode(), batchNo);
            }
        }

        return JobResponse.ok(null, String.format("共处理 %d 条数据", data.size()));
    }


}
