package com.jd.mallcoo.cardvoucher.mp.website.business;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherRuleResponse;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.PlatformType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.website.config.WebConfig;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * 选券控件Business
 * 处理选券相关的业务逻辑
 */
@Slf4j
@Component
@Deprecated
public class SelCVRuleBusiness {


    @Autowired
    private WebConfig webConfig;

    /**
     * 获取列表表格中跳转到券模板的URL【商场券】
     *
     * @param platformType 所属平台
     * @param item         当前行的数据项
     * @return 跳转URL
     */
    public String getToRuleUrl(int platformType, CardVoucherRuleResponse item) {
        // 商场券
        String toRuleUrl = "";
        PlatformType type = CommonEnum.getEnum(platformType, PlatformType.class);

        switch (type) {
            case Mallcoo: // 猫酷券
                if (item.getLevelType() == LevelType.Mall.getCode()) {
                    toRuleUrl = String.format("%sCardVoucher/CardVoucherEdit?cvrid=%s&mallID=%s&cvTypeID=%s&groupID=1",
                            webConfig.getSiteDomain(), item.getId(), item.getMallID(), item.getType());
                } else {
                    toRuleUrl = String.format("%sGroupRule/CardVoucherView?cvrid=%s&mgroupID=%s&cvTypeID=%s",
                            webConfig.getSiteDomain(), item.getId(), item.getGroupID(), item.getType());
                }
                break;
            case Weixin: // 微信券
                toRuleUrl = String.format("%sCardVoucherRule/List?&mallID=%s",
                        webConfig.getSiteMpWxCoupon(), item.getMallID());
                break;
            default:
                log.warn("Unsupported platform type: {}", platformType);
                break;
        }

        return toRuleUrl;
    }

    /**
     * 获取列表表格中跳转到券模板的URL【集团券】
     *
     * @param item 当前行的数据项
     * @return 跳转URL
     */
    public String getToGroupRuleUrl(CardVoucherRuleResponse item) {
        // 集团券
        String toGroupRuleUrl = String.format("%sGroupRule/CardVoucherEdit?cvrid=%s&mgroupID=%s&cvTypeID=%s&groupID=1",
                webConfig.getSiteDomain(), item.getId(), item.getGroupID(), item.getType());
        return toGroupRuleUrl;
    }

    /**
     * 获取新增猫酷券模板URL
     *
     * @param level    当前层级
     * @param mallID   商场ID
     * @param mgroupID 集团ID
     * @return 新增猫酷券URL
     */
    public String getAddMallcooRuleUrl(LevelType level, Long mallID, Long mgroupID) {
        // 新增猫酷券地址处理
        String addMallcooRuleUrl = "";

        // 集团券
        if (level.equals(LevelType.Group)) {
            addMallcooRuleUrl = String.format("%sGroupRule/CardVoucherEdit?mgroupID=%s&groupID=1&cvrid=0&cvTypeID=",
                    webConfig.getSiteDomain(), mgroupID);
        } else if (level.equals(LevelType.Mall)) {
            addMallcooRuleUrl = String.format("%sCardVoucher/CardVoucherEdit?mallID=%s&groupID=1&cvrid=0&cvTypeID=",
                    webConfig.getSiteDomain(), mallID);
        }

        return addMallcooRuleUrl;
    }
}
