package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.common.enums.Status;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * 首页模块配置草稿
 */
@Data
@Document(collection = "IndexPageDraft")
public class IndexPageDraft extends IndexPage {
    public IndexPageDraft() {
        super.setStatus(Status.Normal.getCode());
    }
}