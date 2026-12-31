package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import javax.validation.constraints.NotNull;
import java.io.Serializable;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车申请单列表分页查询
 */
public class QryWYMallManagerInfoPageReq extends BasePageRequest implements Serializable {

    @ApiModelProperty(value = "ID")
    private Long id;

    /**
     * 商场名称
     */
    @ApiModelProperty(value = "商场名称")
    private String mallName;

    /**
     * 添加商场开始时间
     */
    @ApiModelProperty(value = "添加商场开始时间")
    private String createTimeStart;

    /**
     * 添加商场结束时间
     */
    @ApiModelProperty(value = "添加商场结束时间")
    private String createTimeEnd;

    private List<Long> mallIds;

    @Override
    public String validate() {
        if (StringUtils.isNotBlank(this.createTimeStart) && StringUtils.isBlank(this.createTimeEnd)) {
            throw new BizException(-1, "添加商场结束时间不能为空");
        }
        if (StringUtils.isBlank(this.createTimeStart) && StringUtils.isNotBlank(this.createTimeEnd)) {
            throw new BizException(-1, "添加商场开始时间不能为空");
        }
        return null;
    }

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(String createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public String getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(String createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}
