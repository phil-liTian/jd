package com.jd.mallcoo.open.api.web.model.mp.v3;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 用户商场
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MallSimpleModel {

    private Long mainID;

    private Long mallID;

    private Long privateCRMMallID;

    private String name;
}
