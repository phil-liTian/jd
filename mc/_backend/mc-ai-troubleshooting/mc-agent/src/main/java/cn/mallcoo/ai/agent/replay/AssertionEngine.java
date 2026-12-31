package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.replay.ActualConclusion;
import cn.mallcoo.ai.storage.replay.ActualToolCall;
import cn.mallcoo.ai.storage.replay.AssertionLevel;
import cn.mallcoo.ai.storage.replay.AssertionResult;
import cn.mallcoo.ai.storage.replay.FixtureExpectation;
import cn.mallcoo.ai.storage.replay.ToolCallArgsExpectation;
import cn.mallcoo.ai.storage.replay.ToolCallExpectation;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Objects;

@Component
public class AssertionEngine {

    private static final int CONFIDENCE_TOLERANCE = 10;

    public ReplayResult evaluate(FixtureExpectation expectation,
                                 List<ActualToolCall> actualToolCalls,
                                 ActualConclusion actualConclusion) {
        List<AssertionResult> results = new ArrayList<>();
        if (expectation == null) {
            return ReplayResult.builder().passed(true).assertions(results).build();
        }
        evaluateToolCalls(expectation, actualToolCalls, results);
        evaluateConclusion(expectation, actualConclusion, results);
        boolean passed = results.stream()
                .filter(a -> a.getLevel() == AssertionLevel.HARD)
                .allMatch(a -> Boolean.TRUE.equals(a.getPassed()));
        return ReplayResult.builder()
                .passed(passed)
                .assertions(results)
                .actualToolCalls(actualToolCalls)
                .actualConclusion(actualConclusion)
                .build();
    }

    private void evaluateToolCalls(FixtureExpectation exp,
                                   List<ActualToolCall> actual,
                                   List<AssertionResult> out) {
        if (exp.getToolCalls() == null) {
            return;
        }
        for (ToolCallExpectation expect : exp.getToolCalls()) {
            ActualToolCall match = findBySeq(actual, expect.getSeq());
            boolean optional = Boolean.TRUE.equals(expect.getOptional());
            if (match == null) {
                out.add(hard("tool_call_" + expect.getSeq() + "_exists", optional,
                        "存在", "缺失", optional));
                continue;
            }
            ToolCallArgsExpectation args = expect.getArgs();
            if (args == null) {
                continue;
            }
            if (args.getBusinessTag() != null) {
                String actualTag = stringArg(match.getArgs(), "businessTag");
                out.add(hard("tool_call_" + expect.getSeq() + "_businessTag",
                        actualTag, args.getBusinessTag(),
                        Objects.equals(args.getBusinessTag(), actualTag)));
            }
            if (args.getSourcesContain() != null) {
                List<String> sources = listArg(match.getArgs(), "sources");
                boolean ok = args.getSourcesContain().stream().allMatch(sources::contains);
                out.add(hard("tool_call_" + expect.getSeq() + "_sources",
                        String.join(",", sources), String.join(",", args.getSourcesContain()), ok));
            }
        }
    }

    private void evaluateConclusion(FixtureExpectation exp,
                                    ActualConclusion conclusion,
                                    List<AssertionResult> out) {
        if (conclusion == null) {
            return;
        }
        if (exp.getFaultCategoryIn() != null && !exp.getFaultCategoryIn().isEmpty()) {
            boolean ok = exp.getFaultCategoryIn().contains(conclusion.getFaultCategory());
            out.add(soft("fault_category",
                    conclusion.getFaultCategory() != null ? conclusion.getFaultCategory().getLabel() : null,
                    exp.getFaultCategoryIn().stream().map(FaultCategory::getLabel).toList().toString(),
                    ok));
        }
        if (exp.getMinConfidence() != null && conclusion.getConfidenceScore() != null) {
            int min = exp.getMinConfidence() - CONFIDENCE_TOLERANCE;
            boolean ok = conclusion.getConfidenceScore() >= min;
            out.add(soft("min_confidence",
                    String.valueOf(conclusion.getConfidenceScore()),
                    String.valueOf(exp.getMinConfidence()), ok));
        }
        if (exp.getMustMention() != null) {
            String text = conclusion.getConclusionText() != null ? conclusion.getConclusionText() : "";
            for (String kw : exp.getMustMention()) {
                out.add(soft("must_mention_" + kw, text, kw, text.contains(kw)));
            }
        }
        if (exp.getMustNotMention() != null) {
            String text = conclusion.getConclusionText() != null ? conclusion.getConclusionText() : "";
            for (String kw : exp.getMustNotMention()) {
                out.add(soft("must_not_mention_" + kw, text, "不含" + kw, !text.contains(kw)));
            }
        }
    }

    // ---- 工具方法 ----

    private static ActualToolCall findBySeq(List<ActualToolCall> actual, Integer seq) {
        if (seq == null) {
            return actual.isEmpty() ? null : actual.get(0);
        }
        return actual.stream().filter(a -> seq.equals(a.getSeq())).findFirst().orElse(null);
    }

    private static AssertionResult hard(String rule, boolean optional, String expected, String actual, boolean passed) {
        return AssertionResult.builder()
                .rule(rule).level(AssertionLevel.HARD).passed(passed || optional)
                .expected(expected).actual(actual)
                .message(passed ? null : (optional ? "可选断言未满足" : "硬断言失败"))
                .build();
    }

    private static AssertionResult hard(String rule, String actual, String expected, boolean passed) {
        return hard(rule, false, expected, actual, passed);
    }

    private static AssertionResult soft(String rule, String actual, String expected, boolean passed) {
        return AssertionResult.builder()
                .rule(rule).level(AssertionLevel.SOFT).passed(passed)
                .expected(expected).actual(actual)
                .message(passed ? null : "软断言未满足")
                .build();
    }

    @SuppressWarnings("unchecked")
    private static List<String> listArg(Map<String, Object> args, String key) {
        Object v = args.get(key);
        if (v instanceof List<?> list) {
            return list.stream().map(String::valueOf).toList();
        }
        return List.of();
    }

    private static String stringArg(Map<String, Object> args, String key) {
        Object v = args.get(key);
        return v != null ? String.valueOf(v) : null;
    }
}
