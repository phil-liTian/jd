package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class ToolAuditSnapshot {
    private Integer seq;
    private String toolType;
    private String businessTag;
    private String pluginCode;
    private String requestParams;
    private String responseSnapshot;
    private String statusCode;
    private String mockUrlKey;
}
