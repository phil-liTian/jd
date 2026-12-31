package com.jd.mallcoo.crm.business;

import com.jd.mallcoo.crm.contract.request.consume.SerialNumberStrong;
import com.jd.mallcoo.crm.contract.request.consume.SerialNumberWeak;
import com.jd.mallcoo.crm.domain.GetConsumeBonusEntity;
import com.jd.mallcoo.crm.domain.GetConsumeBonusREntity;
import com.jd.mallcoo.crm.pojo.Consume;
import com.jd.mallcoo.crm.repository.ConsumeRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class ConsumeBusiness_delete {
    @Autowired
    private ConsumeRepository consumeRepository;

    public Consume GetConsumeHistory(SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak, Long userID, Integer consBonusOrigin, String appChannelID) {
        Consume resCons = null;
        if (serialNumberStrong != null) {
            if (!serialNumberStrong.getShopId().equals(0)) {
                resCons = consumeRepository.GetConsumeByShopId(serialNumberStrong.getProjectId(), serialNumberStrong.getShopId(), serialNumberStrong.getTradeNo());
            } else if (StringUtils.isNotEmpty(serialNumberStrong.getShopCode())) {
                resCons = consumeRepository.GetConsumeByShopCode(serialNumberStrong.getProjectId(), serialNumberStrong.getShopCode(), serialNumberStrong.getTradeNo());
            }
        } else if (serialNumberWeak != null) {
            if (!serialNumberWeak.getShopId().equals(0)) {
                resCons = consumeRepository.GetConsumeByShopIdAndAmount(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime());
            } else if (StringUtils.isNotEmpty(serialNumberWeak.getShopCode())) {
                resCons = consumeRepository.GetConsumeByShopCodeAndAmount(serialNumberWeak.getProjectId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime());
            }
            if (resCons != null) {
                Consume consTemp = null;
                if ((StringUtils.isNotEmpty(serialNumberWeak.getDeviceId()) && StringUtils.isNotEmpty(resCons.getDeviceId()) && !serialNumberWeak.getDeviceId().equals(resCons.getDeviceId()))
                        || (consTemp == null && StringUtils.isNotEmpty(serialNumberWeak.getTradeSerialNo()) && StringUtils.isNotEmpty(resCons.getTradeSerialNo()) && !serialNumberWeak.getTradeSerialNo().equals(resCons.getTradeSerialNo()))) {
                    if (StringUtils.isNotEmpty(serialNumberWeak.getDeviceId()) && StringUtils.isNotEmpty(resCons.getDeviceId()) && !serialNumberWeak.getDeviceId().equals(resCons.getDeviceId())) {
                        consTemp = consumeRepository.GetConsumeByShopIdOrShopCodeAndAmountAndDviceId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getDeviceId());
                        if (!serialNumberWeak.getShopId().equals(0)) {
                            consTemp = consumeRepository.GetConsumeByShopIdAndAmountAndDviceId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getDeviceId());
                        }
                        if (StringUtils.isNotEmpty(serialNumberWeak.getShopCode())) {
                            consTemp = consumeRepository.GetConsumeByShopCodeAndAmountAndDviceId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getDeviceId());
                        }
                    }
                    if (consTemp == null && StringUtils.isNotEmpty(serialNumberWeak.getTradeSerialNo()) && StringUtils.isNotEmpty(resCons.getTradeSerialNo()) && !serialNumberWeak.getTradeSerialNo().equals(resCons.getTradeSerialNo())) {
                        if (!serialNumberWeak.getShopId().equals(0)) {
                            consTemp = consumeRepository.GetConsumeByShopIdAndAmountAndTradeSerialNo(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getTradeSerialNo());
                        }
                        if (StringUtils.isNotEmpty(serialNumberWeak.getShopCode())) {
                            consTemp = consumeRepository.GetConsumeByShopCodeAndAmountAndTradeSerialNo(serialNumberWeak.getProjectId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getTradeSerialNo());
                        }
                    }
                    resCons = consTemp;
                }
            }
            //增加同一用户在+-2分钟内判重检查
            if (resCons == null && userID != null && consBonusOrigin != null) {
                if (!serialNumberWeak.getShopId().equals(0)) {
                    resCons = consumeRepository.GetConsumeByShopIdAndAmountAndConsBonusOriginAndUserId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), consBonusOrigin, userID);
                }
                if (StringUtils.isNotEmpty(serialNumberWeak.getShopCode())) {
                    resCons = consumeRepository.GetConsumeByShopCodeAndAmountAndConsBonusOriginAndUserId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), consBonusOrigin, userID);
                }
            }
        }
        return resCons;
    }

    /**
     * 消费积分
     * @param consRequest
     * @return
     */
    public BizResult<GetConsumeBonusREntity> GetConsumeBonus(GetConsumeBonusEntity consRequest) {
        BizResult<GetConsumeBonusREntity> res=new BizResult<>();
        return res;
    }
}
