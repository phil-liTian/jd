package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinMall;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinShop;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JoinMallListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JoinShopListTypeHandler;
import lombok.Data;

import java.util.List;

/**
 * 核销规则表
 */
@Data
@TableName(value = "VerificationRule", autoResultMap = true)
public class VerificationRule {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 商场ID
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 集团ID
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField("GroupID")
    private long groupID;

    /**
     * 卡券券模板ID（各券模块自己的ID）
     */
    @TableField("PlatformID")
    private long platformID;

    /**
     * 参与商家集合（核销商户）
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField(value = "JoinShopList", typeHandler = JoinShopListTypeHandler.class)
    private List<JoinShop> joinShopList;

    /**
     * 参与商场集合（核销商场）
     * @deprecated 已废弃，新代码勿引用
     */
    @Deprecated
    @TableField(value = "JoinMallList", typeHandler = JoinMallListTypeHandler.class)
    private List<JoinMall> joinMallList;

    /**
     * 券平台类别
     */
    @TableField("PlatformType")
    private int platformType;
}