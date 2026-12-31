package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 固定二维码实体
 *
 * @author damon
 * @date 2020-08-12
 */

@Data
@Document(collection = "OpenUserQRCode")
public class OpenUserQrCode extends EntityBase {

    /**
     * 商场id
     */
    @Field("MallID")
    private long mallId;

    /**
     * 二维码id
     */
    @Field("QrID")
    private String qrId;

    /**
     * 二维码数据
     */
    @Field("QrString")
    private String qrContent;
}
