package com.jd.mallcoo.open.api.web.model.mp.v3;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 用户集团
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MallGroupSimpleModel {

    private Long groupID;

    private Long privateCRMGroupID;

    private String name;
}
