package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-29
 */
public class PublishArticleDto {

    @JsonProperty("Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;
    /**
     * 状态
     * 1.正常：
     *      1.人工审核状态为”审核通过“
     *      2.自动审核状态为“正常”或“风险”，人工审核状态为“未审核”
     * 2.置顶：
     *      塘主对状态为“正常”的帖成功执行“置顶”操作
     * -1.冻结:
     *      人工审核状态为“待审核”
     * 0.删除:
     *      1.被执行”删除“操作（操作“删除”帖或“删除”塘）
     *      2.人工审核状态为“不通过”
     */
    @JsonProperty("Status")
    @ApiModelProperty(name = "Status",value ="1.正常；2.置顶；-1.冻结；0.删除" )
    private Integer status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
