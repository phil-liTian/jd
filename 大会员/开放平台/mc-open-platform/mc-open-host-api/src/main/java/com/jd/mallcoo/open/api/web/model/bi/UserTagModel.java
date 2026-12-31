package com.jd.mallcoo.open.api.web.model.bi;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 用户标签模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UserTagModel {
    private String name;
    private String group;
    private String type;
}
