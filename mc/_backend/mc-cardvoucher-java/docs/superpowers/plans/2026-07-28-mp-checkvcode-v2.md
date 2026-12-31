# MP CheckVCode V2 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在后台 `CardVoucherV2Controller` 新增 `POST CardVoucher/V2/checkvcode`，调用 coupon-api CheckVCode 并组装 UE「券核销-校验」展示出参。

**Architecture:** Controller 薄封装；`CheckVCodeV2Service` 取当前用户 `orgIdList` 作为 `NodeIDList`，调 `CouponClient.checkVCode`，再按 `cardVoucherRuleID` 查 `CardVoucherRuleV2` 补全模板字段，组装 `CheckVCodeV2Response`。

**Tech Stack:** Java 17、Spring Boot 3、`CouponClient`（Retrofit）、MyBatis-Plus、`BizResult` / `BizResultUtil`、JUnit 4

**Spec:** `docs/superpowers/specs/2026-07-28-mp-checkvcode-v2-design.md`

## Global Constraints

- 路径固定：`POST CardVoucher/V2/checkvcode`
- 入参仅 `vCode`；`NodeIDList` 必须来自 `AuthContextUtil.getCurrentUser().getOrgIdList()`
- 暂不加 `@CheckPermission`
- 不修改 coupon-api CheckVCode 核心逻辑
- 本接口不执行真正核销（Use）
- 出参对齐 UE，不透传 `CheckVCodeModel`
- 模板查不到时软降级（模板字段 `"-"` / null），不挡主流程

---

## File Structure

| 文件 | 职责 |
|------|------|
| `mc-cardvoucher-contractmodel/.../mp/verification/CheckVCodeV2Request.java` | 入参 |
| `mc-cardvoucher-contractmodel/.../mp/verification/CheckVCodeV2Response.java` | UE 出参 |
| `mc-cardvoucher-mp-service/.../use/CheckVCodeV2Service.java` | 校验编排 + 组装 |
| `mc-cardvoucher-mp-service/src/test/.../use/CheckVCodeV2ServiceTest.java` | 组装逻辑单测 |
| `mc-cardvoucher-mp-website/.../CardVoucherV2Controller.java` | 路由入口 |

---

### Task 1: Request / Response DTO

**Files:**
- Create: `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/verification/CheckVCodeV2Request.java`
- Create: `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/verification/CheckVCodeV2Response.java`

**Interfaces:**
- Consumes: 无
- Produces: `CheckVCodeV2Request`、`CheckVCodeV2Response`（字段见下方完整代码；后续 Service/Controller 依赖这些类名与 getter/setter）

- [ ] **Step 1: 创建目录与 Request**

创建文件 `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/verification/CheckVCodeV2Request.java`：

```java
package com.jd.mallcoo.cardvoucher.contract.dto.mp.verification;

import io.swagger.v3.oas.annotations.Schema;
import lombok.Data;

/**
 * 后台核销前校验入参（V2）
 */
@Data
@Schema(description = "后台核销前校验入参（V2）")
public class CheckVCodeV2Request {

    @Schema(description = "券码", requiredMode = Schema.RequiredMode.REQUIRED)
    private String vCode;
}
```

- [ ] **Step 2: 创建 Response**

创建文件 `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/verification/CheckVCodeV2Response.java`：

```java
package com.jd.mallcoo.cardvoucher.contract.dto.mp.verification;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import io.swagger.v3.oas.annotations.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 后台核销前校验出参（V2），对齐 UE「券核销 → 点击校验」展示
 */
@Data
@Schema(description = "后台核销前校验出参（V2）")
public class CheckVCodeV2Response {

    // ---- 券信息 ----
    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "是否三方券码")
    private Boolean isThirdVCode;

    @Schema(description = "券码来源文案：内部券/三方券")
    private String codeSource;

    @Schema(description = "券模板创建方")
    private String createNodeName;

    @Schema(description = "三方名")
    private String tprName;

    @Schema(description = "券类型")
    private Integer type;

    @Schema(description = "券类型名称")
    private String typeName;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "券码")
    private String vCode;

    @Schema(description = "券状态")
    private Integer state;

    @Schema(description = "券说明信息")
    private String desc;

    @Schema(description = "券码有效期-生效时间")
    private LocalDateTime enableTime;

    @Schema(description = "券码有效期-失效时间")
    private LocalDateTime overdueTime;

    @Schema(description = "可用时段")
    private String usePartTime;

    // ---- 用户信息 ----
    @Schema(description = "用户昵称")
    private String nickName;

    @Schema(description = "用户手机号")
    private String mobile;

    @Schema(description = "UID")
    private Long userID;

    // ---- 核销信息（校验态）----
    @Schema(description = "券使用状态")
    private Integer useState;

    @Schema(description = "同模板用户剩余可用张数")
    private Integer availableCount;

    @Schema(description = "可选核销主体（券可核销方 ∩ 当前账号组织）")
    private List<CardVoucherRuleOrgDTO> nodeList = new ArrayList<>();

    @Schema(description = "核销业务名称")
    private String useSourceName;

    @Schema(description = "核销人账号")
    private String operatorAccount;

    @Schema(description = "相关可用券码列表")
    private List<String> relatedVCodes = new ArrayList<>();
}
```

- [ ] **Step 3: 编译 contractmodel 确认 DTO 可编译**

Run:

```bash
mvn -pl mc-cardvoucher-contractmodel -am compile -DskipTests
```

Expected: `BUILD SUCCESS`

- [ ] **Step 4: Commit**

```bash
git add mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/verification/CheckVCodeV2Request.java mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/verification/CheckVCodeV2Response.java
git commit -m "$(cat <<'EOF'
feat: add CheckVCode V2 request/response DTOs

EOF
)"
```

---

### Task 2: CheckVCodeV2Service + 组装单测

**Files:**
- Create: `mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/use/CheckVCodeV2Service.java`
- Create: `mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/use/CheckVCodeV2ServiceTest.java`
- Modify（可选小方法）: `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/rule/CardVoucherRuleV2Repository.java` — 增加 `getById(long id)`

**Interfaces:**
- Consumes: `CheckVCodeV2Request`、`CheckVCodeV2Response`、`CouponClient.checkVCode(CheckVCodeParam)`、`CardVoucherRuleV2Repository.getById(long)`、`AuthContextUtil.getCurrentUser()`
- Produces: `BizResult<CheckVCodeV2Response> checkVCode(CheckVCodeV2Request req)`；包内可见 `assembleResponse(...)` 供单测

- [ ] **Step 1: 给 Repository 增加 getById**

在 `CardVoucherRuleV2Repository.java` 的 `getByRuleNo` 方法后增加：

```java
/**
 * 按主键 ID 查询模板
 */
public CardVoucherRuleV2 getById(long id) {
    QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
    qw.eq("ID", id);
    return get(qw);
}
```

- [ ] **Step 2: 写失败单测（先测 assembleResponse）**

创建 `mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/use/CheckVCodeV2ServiceTest.java`：

```java
package com.jd.mallcoo.cardvoucher.mp.service.use;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Response;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCheckVCode;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CheckVCodeModel;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.State;
import org.junit.Test;

import java.time.LocalDateTime;
import java.util.List;

import static org.junit.Assert.*;

public class CheckVCodeV2ServiceTest {

    @Test
    public void assembleResponse_mapsUeFields_fromApiAndRule() {
        CheckVCodeModel api = new CheckVCodeModel();
        api.setName("春季满100减20券");
        api.setDesc("满100减20");
        api.setUsePartTime("周一至周日 10:00-22:00");
        api.setCardVoucherRuleID(100L);

        CouponInfoCheckVCode matched = new CouponInfoCheckVCode();
        matched.setVCode("123");
        matched.setType(CardVoucherType.Vouchers.getCode());
        matched.setState(State.Normal.getCode());
        matched.setUseState(UseCouponState.Normal.getCode());
        matched.setNickName("用户0362");
        matched.setMobile("18628530362");
        matched.setUserID(133917474L);
        matched.setEnableTime(LocalDateTime.of(2026, 4, 9, 0, 0));
        matched.setOverdueTime(LocalDateTime.of(2026, 4, 15, 23, 59, 59));

        CouponInfoCheckVCode other = new CouponInfoCheckVCode();
        other.setVCode("KQ10080202604093001");
        api.setCouponInfos(List.of(matched, other));

        CardVoucherRuleOrgDTO node = new CardVoucherRuleOrgDTO();
        node.setNodeId(412L);
        node.setNodeName("静安项目L1服务台");
        node.setNodeType(4);
        api.setNodeList(List.of(node));

        CardVoucherRuleV2 rule = new CardVoucherRuleV2();
        rule.setRuleNo("QM202604020004");
        rule.setIsThirdVCode(false);
        rule.setCreateNodeName("星汇商业集团 / 华东一区");
        rule.setTprName(null);

        CheckVCodeV2Response resp = CheckVCodeV2Service.assembleResponse(api, matched, rule, "cashier_demo_01");

        assertEquals("QM202604020004", resp.getRuleNo());
        assertEquals(Boolean.FALSE, resp.getIsThirdVCode());
        assertEquals("内部券", resp.getCodeSource());
        assertEquals("星汇商业集团 / 华东一区", resp.getCreateNodeName());
        assertEquals("-", resp.getTprName());
        assertEquals(Integer.valueOf(CardVoucherType.Vouchers.getCode()), resp.getType());
        assertEquals("代金券", resp.getTypeName());
        assertEquals("春季满100减20券", resp.getName());
        assertEquals("123", resp.getVCode());
        assertEquals(Integer.valueOf(State.Normal.getCode()), resp.getState());
        assertEquals("满100减20", resp.getDesc());
        assertEquals("周一至周日 10:00-22:00", resp.getUsePartTime());
        assertEquals("用户0362", resp.getNickName());
        assertEquals("18628530362", resp.getMobile());
        assertEquals(Long.valueOf(133917474L), resp.getUserID());
        assertEquals(Integer.valueOf(UseCouponState.Normal.getCode()), resp.getUseState());
        assertEquals(Integer.valueOf(2), resp.getAvailableCount());
        assertEquals(List.of("123", "KQ10080202604093001"), resp.getRelatedVCodes());
        assertEquals(1, resp.getNodeList().size());
        assertEquals(Long.valueOf(412L), resp.getNodeList().get(0).getNodeId());
        assertEquals("后台核销", resp.getUseSourceName());
        assertEquals("cashier_demo_01", resp.getOperatorAccount());
    }

    @Test
    public void assembleResponse_softDegrades_whenRuleMissing() {
        CheckVCodeModel api = new CheckVCodeModel();
        api.setName("券A");
        api.setDesc("说明");
        api.setUsePartTime("");
        CouponInfoCheckVCode matched = new CouponInfoCheckVCode();
        matched.setVCode("ABC");
        matched.setType(CardVoucherType.Vouchers.getCode());
        matched.setState(State.Normal.getCode());
        matched.setUseState(UseCouponState.Normal.getCode());
        matched.setUserID(1L);
        api.setCouponInfos(List.of(matched));

        CheckVCodeV2Response resp = CheckVCodeV2Service.assembleResponse(api, matched, null, "op1");

        assertEquals("-", resp.getRuleNo());
        assertNull(resp.getIsThirdVCode());
        assertEquals("-", resp.getCodeSource());
        assertEquals("-", resp.getCreateNodeName());
        assertEquals("-", resp.getTprName());
        assertEquals("ABC", resp.getVCode());
        assertEquals("后台核销", resp.getUseSourceName());
    }
}
```

- [ ] **Step 3: 运行单测，确认因 Service 不存在而失败**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am test -Dtest=CheckVCodeV2ServiceTest -DfailIfNoTests=false
```

Expected: FAIL（找不到 `CheckVCodeV2Service` / `assembleResponse`）

- [ ] **Step 4: 实现 CheckVCodeV2Service**

创建 `mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/use/CheckVCodeV2Service.java`：

```java
package com.jd.mallcoo.cardvoucher.mp.service.use;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Request;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Response;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCheckVCode;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CheckVCodeModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CheckVCodeParam;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * 后台核销前校验（V2）
 * <p>
 * 调用 coupon-api CheckVCode，再按 UE 组装后台展示字段。
 */
@Service
public class CheckVCodeV2Service {

    private static final String USE_SOURCE_NAME = "后台核销";
    private static final String DASH = "-";

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private CardVoucherRuleV2Repository cvrV2Repository;

    public BizResult<CheckVCodeV2Response> checkVCode(CheckVCodeV2Request req) {
        if (req == null || StringUtils.isBlank(req.getVCode())) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        List<Long> orgIdList = currentUser != null ? currentUser.getOrgIdList() : null;
        if (orgIdList == null || orgIdList.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        String vCode = req.getVCode().trim().replace(" ", "");

        CheckVCodeParam param = new CheckVCodeParam();
        param.setVCode(vCode);
        param.setNodeIDList(orgIdList.stream()
                .filter(Objects::nonNull)
                .filter(id -> id > 0)
                .distinct()
                .collect(Collectors.toList()));
        if (param.getNodeIDList().isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        CouponResult<CheckVCodeModel> apiResult = couponClient.checkVCode(param);
        if (apiResult == null) {
            return BizResultUtil.fail("校验失败");
        }
        if (apiResult.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(apiResult.getCode(), apiResult.getMessage());
        }
        if (apiResult.getData() == null
                || apiResult.getData().getCouponInfos() == null
                || apiResult.getData().getCouponInfos().isEmpty()) {
            return BizResultUtil.fail(Code.DataError.getCode(), Code.DataError.getDesc());
        }

        CheckVCodeModel apiData = apiResult.getData();
        CouponInfoCheckVCode matched = findMatchedCoupon(apiData.getCouponInfos(), vCode);
        if (matched == null) {
            matched = apiData.getCouponInfos().get(0);
        }

        CardVoucherRuleV2 rule = null;
        if (apiData.getCardVoucherRuleID() != null && apiData.getCardVoucherRuleID() > 0) {
            rule = cvrV2Repository.getById(apiData.getCardVoucherRuleID());
        }

        String operatorAccount = currentUser.getName() != null ? currentUser.getName() : DASH;
        CheckVCodeV2Response response = assembleResponse(apiData, matched, rule, operatorAccount);
        return BizResultUtil.success(response);
    }

    static CouponInfoCheckVCode findMatchedCoupon(List<CouponInfoCheckVCode> couponInfos, String vCode) {
        if (couponInfos == null || vCode == null) {
            return null;
        }
        return couponInfos.stream()
                .filter(c -> vCode.equals(c.getVCode()))
                .findFirst()
                .orElse(null);
    }

    /**
     * 将 coupon-api 结果 + 模板补全为 UE 出参（供单测直接调用）
     */
    static CheckVCodeV2Response assembleResponse(CheckVCodeModel api,
                                                 CouponInfoCheckVCode matched,
                                                 CardVoucherRuleV2 rule,
                                                 String operatorAccount) {
        CheckVCodeV2Response resp = new CheckVCodeV2Response();

        if (rule != null) {
            resp.setRuleNo(StringUtils.defaultIfBlank(rule.getRuleNo(), DASH));
            resp.setIsThirdVCode(rule.getIsThirdVCode());
            resp.setCodeSource(rule.getIsThirdVCode() ? "三方券" : "内部券");
            resp.setCreateNodeName(StringUtils.defaultIfBlank(rule.getCreateNodeName(), DASH));
            resp.setTprName(StringUtils.defaultIfBlank(rule.getTprName(), DASH));
        } else {
            resp.setRuleNo(DASH);
            resp.setIsThirdVCode(null);
            resp.setCodeSource(DASH);
            resp.setCreateNodeName(DASH);
            resp.setTprName(DASH);
        }

        resp.setName(api.getName());
        resp.setDesc(api.getDesc());
        resp.setUsePartTime(api.getUsePartTime());
        resp.setNodeList(api.getNodeList() != null ? api.getNodeList() : new ArrayList<>());

        resp.setVCode(matched.getVCode());
        resp.setType(matched.getType());
        CardVoucherType typeEnum = CommonEnum.getEnum(matched.getType(), CardVoucherType.class);
        resp.setTypeName(typeEnum != null ? typeEnum.getDesc() : DASH);
        resp.setState(matched.getState());
        resp.setEnableTime(matched.getEnableTime());
        resp.setOverdueTime(matched.getOverdueTime());
        resp.setNickName(matched.getNickName());
        resp.setMobile(matched.getMobile());
        resp.setUserID(matched.getUserID());
        resp.setUseState(matched.getUseState());

        List<CouponInfoCheckVCode> infos = api.getCouponInfos() != null ? api.getCouponInfos() : List.of();
        resp.setAvailableCount(infos.size());
        resp.setRelatedVCodes(infos.stream()
                .map(CouponInfoCheckVCode::getVCode)
                .filter(Objects::nonNull)
                .collect(Collectors.toList()));

        resp.setUseSourceName(USE_SOURCE_NAME);
        resp.setOperatorAccount(StringUtils.defaultIfBlank(operatorAccount, DASH));
        return resp;
    }
}
```

- [ ] **Step 5: 运行单测，确认通过**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am test -Dtest=CheckVCodeV2ServiceTest -DfailIfNoTests=false
```

Expected: `BUILD SUCCESS`，两个测试 PASS

- [ ] **Step 6: Commit**

```bash
git add mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/rule/CardVoucherRuleV2Repository.java mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/use/CheckVCodeV2Service.java mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/use/CheckVCodeV2ServiceTest.java
git commit -m "$(cat <<'EOF'
feat: add CheckVCodeV2Service for MP write-off precheck

EOF
)"
```

---

### Task 3: Controller 接入 + 编译验证

**Files:**
- Modify: `mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/CardVoucherV2Controller.java`

**Interfaces:**
- Consumes: `CheckVCodeV2Service.checkVCode(CheckVCodeV2Request)` → `BizResult<CheckVCodeV2Response>`
- Produces: HTTP `POST CardVoucher/V2/checkvcode`

- [ ] **Step 1: 在 Controller 注入 Service 并增加接口**

在 `CardVoucherV2Controller` 中：

1. 增加 import：

```java
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Request;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Response;
import com.jd.mallcoo.cardvoucher.mp.service.use.CheckVCodeV2Service;
```

2. 在 `cvrV2Service` 旁增加：

```java
@Autowired
private CheckVCodeV2Service checkVCodeV2Service;
```

3. 在类末尾 `adjustStock` 方法后、类结束 `}` 前增加：

```java
/**
 * 券核销前校验（V2）
 * <p>
 * 调用 coupon-api CheckVCode；NodeIDList 取当前登录账号组织节点。
 * 出参对齐 UE「券核销 → 点击校验」展示。
 */
@Operation(summary = "券核销前校验（V2）")
@PostMapping("checkvcode")
public BizResult<CheckVCodeV2Response> checkVCode(@RequestBody CheckVCodeV2Request req) {
    return checkVCodeV2Service.checkVCode(req);
}
```

不加 `@CheckPermission`（与 spec 一致）。

- [ ] **Step 2: 编译 website + service 依赖链**

Run:

```bash
mvn -pl mc-cardvoucher-mp-website -am compile -DskipTests
```

Expected: `BUILD SUCCESS`

- [ ] **Step 3: 再跑一遍单测回归**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am test -Dtest=CheckVCodeV2ServiceTest -DfailIfNoTests=false
```

Expected: PASS

- [ ] **Step 4: Commit**

```bash
git add mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/CardVoucherV2Controller.java
git commit -m "$(cat <<'EOF'
feat: expose CardVoucher/V2/checkvcode endpoint

EOF
)"
```

---

## Spec Coverage Checklist

| Spec 项 | Task |
|--------|------|
| POST CardVoucher/V2/checkvcode + body vCode | Task 3 |
| NodeIDList 来自 orgIdList | Task 2 |
| UE 出参 DTO | Task 1 + Task 2 assemble |
| 调 CouponClient.checkVCode | Task 2 |
| api 失败透传 | Task 2 |
| couponInfos 空 → DataError | Task 2 |
| 模板缺失软降级 | Task 2 + 单测 |
| 不加权限注解 | Task 3 |
| availableCount / relatedVCodes / nodeList | Task 2 |
| useSourceName=后台核销，operatorAccount=getName() | Task 2 |
