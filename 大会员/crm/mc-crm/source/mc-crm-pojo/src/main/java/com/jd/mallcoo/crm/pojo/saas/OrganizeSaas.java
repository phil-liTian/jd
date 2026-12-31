package com.jd.mallcoo.crm.pojo.saas;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.Organize;

import java.io.Serializable;

/**
 * <p>
 * 集团
 * </p>
 *
 * @author wangchongfei
 * @since 2021-07-27
 */
@TableName(value = "organize",autoResultMap = true)
public class OrganizeSaas extends Organize implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id",type =IdType.NONE)
    private Long id;
}
