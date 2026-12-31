package com.jd.mallcoo.service.core.service.core;

import com.jd.mallcoo.enums.basic.CardVoucherType;
import com.jd.mallcoo.pojo.entity.JumpButton;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JumpButtonDto;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.service.othersys.MallService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;


/**
 * 公用service
 */
@Service
public class PubService {

    /**
     * mallservice
     */
    @Autowired
    private MallService mallService;

    @Value("${parting.ticket.goto.park.url}")
    private String url;

    /**
     * 获取跳转按钮
     *
     * @param mallID     商场ID
     * @param type       券类型
     * @param jumpButton 跳转按钮
     * @return 跳转按钮DTO
     */
    public JumpButtonDto getJumpButton(long mallID, CardVoucherType type, JumpButton jumpButton) {
        if (jumpButton == null) {
            // 如果没有跳转按钮且不是停车券，则直接返回
            if (type.getCode() != CardVoucherType.ParkingTicket.getCode()) {
                return null;
            }

            // 当没有配置时，停车券默认给之前就存在的按钮配置
            JumpButtonDto defaultButton = new JumpButtonDto();
            defaultButton.setShow(true);
            defaultButton.setName("去缴停车费");
            defaultButton.setUrl(url.replace("{MallID}", String.valueOf(mallID)));
            return defaultButton;
        }

        JumpButtonDto jbModel = CouponMapping.INSTANCE.mapJumpButtonModel(jumpButton);
        if (jbModel.getSysResID() <= 0) {
            return jbModel;
        }

        // 获取对应url
        jbModel.setUrl(mallService.getSysResUrl(mallID, jbModel.getSysResID()));

        return jbModel;
    }
}
