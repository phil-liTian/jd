package com.jd.mallcoo.crm.pojo.saas;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.Shop;

import java.io.Serializable;

/**
 * <p>
 * 商场
 * </p>
 *
 * @author wangchongfei
 * @since 2021-07-27
 */
@TableName(value = "project",autoResultMap = true)
public class ProjectSaas extends Project implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id",type =IdType.NONE)
    private Long id;
}
