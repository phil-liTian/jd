package com.jd.mallcoo.cardvoucher.contract.dto.history;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 撤销核销 返回券实体
 */
@Data
@Schema(description = "撤销核销 返回券实体")
public class CancelCheckVCodeModel implements Serializable {

    private static final long serialVersionUID = 1L;
}
