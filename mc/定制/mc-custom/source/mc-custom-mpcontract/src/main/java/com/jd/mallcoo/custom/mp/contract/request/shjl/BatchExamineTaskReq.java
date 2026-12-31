package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/3/9
 * @description：
 */
public class BatchExamineTaskReq extends BaseMallIDRequest {

    @ApiModelProperty(value = "id集合")
    private List<Long> ids;

    @ApiModelProperty(value = "审批内容")
    private String content;

    @ApiModelProperty(value = "审核内容 1：通过 2：驳回")
    private Integer updateType;

    @Override
    public String validate() {
        if (CollectionUtils.isEmpty(ids)) {
            throw new BizException(-1, "id不能为空");
        }
        if (updateType == null) {
            throw new BizException(-1, "更新类型不能为空");
        }
        if (updateType == 2 && StringUtils.isBlank(content)) {
            throw new BizException(-1, "驳回情况下，驳回原因不能为空！");
        }
        return null;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public Integer getUpdateType() {
        return updateType;
    }

    public void setUpdateType(Integer updateType) {
        this.updateType = updateType;
    }

    public List<Long> getIds() {
        return ids;
    }

    public void setIds(List<Long> ids) {
        this.ids = ids;
    }
}
