package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.Size;

/**
 * 南京光环来宾楼 - 保存参观预约栏目请求
 *
 * @author liuxiaoqing45
 */
public class SaveReservationColumnRequest extends BaseMallIDRequest {

    /** 栏目ID（新增时传0或不传） */
    private Long id;

    /** 栏目名称（必填，≤10字） */
    @NotBlank(message = "栏目名称不能为空")
    @Size(max = 10, message = "栏目名称不能超过10个字")
    private String columnName;

    /** 栏目配图URL */
    private String imageUrl;

    /** 参观须知（≤5000字） */
    @Size(max = 5000, message = "参观须知不能超过5000字")
    private String visitNotice;

    /** 排序权重（越小越靠前） */
    private Integer sortWeight;

    /** 状态：1=启用，0=禁用 */
    private Integer status;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getColumnName() { return columnName; }
    public void setColumnName(String columnName) { this.columnName = columnName; }
    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public String getVisitNotice() { return visitNotice; }
    public void setVisitNotice(String visitNotice) { this.visitNotice = visitNotice; }
    public Integer getSortWeight() { return sortWeight; }
    public void setSortWeight(Integer sortWeight) { this.sortWeight = sortWeight; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}