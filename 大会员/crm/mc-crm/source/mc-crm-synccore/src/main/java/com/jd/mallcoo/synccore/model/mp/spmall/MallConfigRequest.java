package com.jd.mallcoo.synccore.model.mp.spmall;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商场配置表变更通知入参
 *
 * @author wangchongfei
 * @date 2021/7/20 16:07
 */
@Document(collection = "MallConfig")
public class MallConfigRequest extends BaseMongoDataNoticeRequest {
    /**
     *
     */
    private long id;

    /**
     *项目ID
     */
    private Long MallID;

    /**
     * 是否支持国际手机号
     */
    private boolean IsInternationalMobileNumber;

    /**
     * 国际手机代码ID集合
     */
    public List<Long> InternationalMobileIDList;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public boolean isInternationalMobileNumber() {
        return IsInternationalMobileNumber;
    }

    public void setInternationalMobileNumber(boolean internationalMobileNumber) {
        IsInternationalMobileNumber = internationalMobileNumber;
    }

    public List<Long> getInternationalMobileIDList() {
        return InternationalMobileIDList;
    }

    public void setInternationalMobileIDList(List<Long> internationalMobileIDList) {
        InternationalMobileIDList = internationalMobileIDList;
    }
}
