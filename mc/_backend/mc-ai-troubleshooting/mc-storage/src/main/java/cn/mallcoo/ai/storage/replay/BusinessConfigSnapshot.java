package cn.mallcoo.ai.storage.replay;

import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class BusinessConfigSnapshot {
    private String businessCode;
    private String businessName;
    private List<String> enabledSources;
    private List<PluginSnapshot> plugins;
}
