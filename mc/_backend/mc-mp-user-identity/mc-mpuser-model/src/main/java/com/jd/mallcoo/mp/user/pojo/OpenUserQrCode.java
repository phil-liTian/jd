package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 固定二维码实体
 *
 * @author damon
 * @date 2020-08-12
 */

@Data
@Document(collection = "OpenUserQrCode")
public class OpenUserQrCode {

    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.Mallcoo, sequenceTable = "Sequence")
    private long id;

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
    private String qrString;
}
