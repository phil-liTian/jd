package cn.mallcoo.ai.storage.document;

import lombok.Data;
import lombok.Builder;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.index.TextIndexed;

import java.time.Instant;
import java.util.List;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
@Document(collection = "mc_fault_history")
@CompoundIndexes({
    @CompoundIndex(name = "idx_biz_time",      def = "{'businessTags':1,'createdAt':-1}"),
    @CompoundIndex(name = "idx_cat_deprecated", def = "{'faultCategory':1,'isDeprecated':1}"),
    @CompoundIndex(name = "idx_active_conf",    def = "{'isDeprecated':1,'confidenceScore':-1}")
})
public class FaultHistory {

    @Id
    private String id;

    @Indexed(unique = true)
    private String operationRecordId;

    /** 来源运营人员 ID（仅追溯，不参与隔离过滤——故障库为共享知识） */
    private String operatorId;
    private Long mallId;

    private List<String> businessTags;

    /** 故障分类，见 {@link FaultCategory} */
    private FaultCategory faultCategory;

    @TextIndexed(weight = 3)
    private String faultTitle;

    @TextIndexed(weight = 2)
    private List<String> faultFeatures;

    private String solutionPlan;

    @Builder.Default
    private Boolean isDeprecated = false;

    private Integer confidenceScore;
    private String channelId;

    private Instant createdAt;
    private Instant updatedAt;
    private Instant deprecatedAt;
}
