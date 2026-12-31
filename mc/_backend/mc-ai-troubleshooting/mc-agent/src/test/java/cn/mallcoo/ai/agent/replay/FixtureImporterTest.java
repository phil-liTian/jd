package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.document.QueryAudit;
import cn.mallcoo.ai.storage.replay.ToolAuditSnapshot;
import org.junit.jupiter.api.Test;

import java.time.Instant;
import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;

class FixtureImporterTest {

    @Test
    void mapAudits_assignsSeqAndMockUrlKey() {
        Instant now = Instant.parse("2026-07-09T10:00:00Z");
        List<QueryAudit> audits = List.of(
                QueryAudit.builder()
                        .toolType("biz_log")
                        .businessTag("park")
                        .requestParams("{\"mallId\":1}")
                        .responseSnapshot("[{\"desc\":\"ok\"}]")
                        .statusCode("success")
                        .createdAt(now)
                        .build(),
                QueryAudit.builder()
                        .toolType("trace")
                        .businessTag("park")
                        .statusCode("success")
                        .createdAt(now.plusSeconds(1))
                        .build(),
                QueryAudit.builder()
                        .toolType("plugin")
                        .businessTag("park")
                        .requestParams("{\"pluginCode\":\"vehicle-binding\"}")
                        .statusCode("success")
                        .createdAt(now.plusSeconds(2))
                        .build()
        );

        List<ToolAuditSnapshot> snapshots = FixtureImporter.mapAudits(audits);

        assertEquals(3, snapshots.size());
        assertEquals(1, snapshots.get(0).getSeq());
        assertEquals("biz_log:park:1", snapshots.get(0).getMockUrlKey());
        assertEquals("biz_log", snapshots.get(0).getToolType());
        assertEquals("park", snapshots.get(0).getBusinessTag());
        assertEquals("success", snapshots.get(0).getStatusCode());

        assertEquals(2, snapshots.get(1).getSeq());
        assertEquals("trace:park:2", snapshots.get(1).getMockUrlKey());

        assertEquals(3, snapshots.get(2).getSeq());
        assertEquals("plugin:park:3", snapshots.get(2).getMockUrlKey());
        assertEquals("vehicle-binding", snapshots.get(2).getPluginCode());
    }

    @Test
    void mapAudits_emptyList_returnsEmpty() {
        assertEquals(List.of(), FixtureImporter.mapAudits(List.of()));
        assertEquals(List.of(), FixtureImporter.mapAudits(null));
    }

    @Test
    void mapAudits_pluginWithoutPluginCode_leavesPluginCodeNull() {
        List<QueryAudit> audits = List.of(
                QueryAudit.builder()
                        .toolType("plugin")
                        .businessTag("crm")
                        .requestParams("{\"method\":\"GET\"}")
                        .statusCode("blocked")
                        .build()
        );

        List<ToolAuditSnapshot> snapshots = FixtureImporter.mapAudits(audits);

        assertEquals(1, snapshots.get(0).getSeq());
        assertEquals("plugin:crm:1", snapshots.get(0).getMockUrlKey());
        assertNull(snapshots.get(0).getPluginCode());
    }
}
