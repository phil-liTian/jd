package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.math.BigDecimal;

/**
 * 商场会员卡
 *
 * @author mallcoo
 */
@Data
@Document(collection = "MallCard")
public class MallCard implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场id
     */
    @Field("MallID")
    private Long mallId;

    /**
     * 会员卡类型ID
     */
    @Field("CardTypeID")
    private Long cardTypeId;

    /**
     * 卡号（会员卡卡号）
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 积分(当前拥有的)
     */
    @Field("Bonus")
    private BigDecimal bonus;

    /**
     * 用户UID[为0表示未绑定猫酷用户]
     */
    @Field("UID")
    private Long uid;

    /**
     * 集团商场ID
     */
    @Field("MallGroupID")
    private Long mallGroupId;
}
