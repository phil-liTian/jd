package com.jd.mallcoo.cardvoucher.contract.dto.openapi;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 基础参数（无商场ID）
 */
@Data
@Schema(description = "基础参数（无商场ID）")
public class BaseParam_NotMallID implements Serializable {

    private static final long serialVersionUID = 1L;
}
