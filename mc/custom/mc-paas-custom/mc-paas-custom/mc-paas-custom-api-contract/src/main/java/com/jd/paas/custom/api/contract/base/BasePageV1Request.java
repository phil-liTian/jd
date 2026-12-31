package com.jd.paas.custom.api.contract.base;

import cn.hutool.core.util.StrUtil;
import com.jd.paas.custom.common.utils.ICustomValidate;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author liuxiaoqing45
 * @date 2025-07-10
 */
@ApiModel
public class BasePageV1Request<T extends ICustomValidate> extends BaseMallIDV1Request implements ICustomValidate {

    /**
     * 查询模型
     */
    private T queryModel;
    /**
     * 上一次所在页的最后一条数据id
     */
    @Min(0)
    @ApiModelProperty(value = "上一次所在页的最后一条数据id")
    private Long lastId;

    /**
     * 上一次的页索引，可以与当前页索引相同
     */
    @Min(0)
    @ApiModelProperty(value = "上一次的页索引，可以与当前页索引相同", required = true)
    private int prePageIndex;

    /**
     * 页索引，从1开始。
     */
    @Min(1)
    @ApiModelProperty(value = "页索引，从1开始", required = true)
    private int pageIndex;

    /**
     * 每页数量，最小为1.
     */
    @Min(1)
    @ApiModelProperty(value = "每页数量，最小为1", required = true)
    private int pageSize;

    public T getQueryModel() {
        return queryModel;
    }

    public void setQueryModel(T queryModel) {
        this.queryModel = queryModel;
    }

    public Long getLastId() {
        return lastId;
    }

    public void setLastId(Long lastId) {
        this.lastId = lastId;
    }

    public int getPrePageIndex() {
        return prePageIndex;
    }

    public void setPrePageIndex(int prePageIndex) {
        this.prePageIndex = prePageIndex;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    @Override
    public String validate() {
        if (pageIndex <= 0) {
            return "页索引，从1开始";
        }
        if (pageSize < 1) {
            return "每页数量，最小为1";
        }
        if(queryModel != null){
            var errormsg = queryModel.validate();
            if (StrUtil.isEmpty(errormsg)) {
                return errormsg;
            }
        }
        return null;
    }
}
