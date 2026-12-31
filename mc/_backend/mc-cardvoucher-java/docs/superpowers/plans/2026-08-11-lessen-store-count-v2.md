# V2 减少第三方 VCode 库存 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 `CardVoucherV2Controller` 新增 `POST /CardVoucher/V2/lessenstorecount`，按 `ruleNo` 逻辑删除未使用三方券码并同时扣减 `StoreCount`/`StoreOverCount`。

**Architecture:** Controller 接收 `LessenStoreCountV2Request`；`CardVoucherRuleV2Service.lessenStoreCount` 校验三方模板与库存后，经 MP `ThirdPartyVCodeService` 按 CVRID（无 MallID）查删未使用码，再复用 `CardVoucherRuleV2Repository.reduceStock` 原子扣库存。

**Tech Stack:** Java 17、Spring Boot 3、MyBatis-Plus、JUnit 4、Mockito 4（含 mockito-inline 静态 mock）、`BizResult` / `BizResultUtil`、`@DistributedLock`

**Spec:** `docs/superpowers/specs/2026-08-11-lessen-store-count-v2-design.md`

## Global Constraints

- 入参仅 `ruleNo` + `count`（JSON body），不使用 `mallID` / 模板数字 id
- 仅 `isThirdVCode=true` 的模板可调用；`adjuststock` 继续拒绝三方模板
- 库存两边都减：复用 `reduceStock(ruleNo, quantity)`（同时减 StoreCount 与 StoreOverCount）
- 三方码查询/删除不按 MallID；按 CVRID + State=Normal + UseState=Normal
- 不改 V1 `lessenstorecount`，不新增 coupon-api 接口
- 权限注解：`@CheckPermission("CardVoucherModule")`
- 并发：`@DistributedLock(key = "#req.ruleNo")`

---

## File Structure

| 文件 | 职责 |
|------|------|
| `mc-cardvoucher-contractmodel/.../rule/LessenStoreCountV2Request.java` | 入参 DTO |
| `mc-cardvoucher-mp-repository/.../info/ThirdPartyVCodeRepository.java` | 无 MallID 的未使用码查询与逻辑删除 |
| `mc-cardvoucher-mp-service/.../basic/ThirdPartyVCodeService.java` | 封装查删 |
| `mc-cardvoucher-mp-service/.../basic/CardVoucherRuleV2Service.java` | `lessenStoreCount` 业务 |
| `mc-cardvoucher-mp-website/.../CardVoucherV2Controller.java` | 暴露接口 |
| `mc-cardvoucher-mp-service/src/test/.../CardVoucherRuleV2LessenStoreCountTest.java` | 单测 |
| `mc-cardvoucher-mp-service/pom.xml` | 增加 mockito-inline（静态 mock AuthContextUtil） |

复用、不改：`CardVoucherRuleV2Repository.reduceStock` / `CardVoucherRuleV2SqlMapper.reduceStock`

---

### Task 1: 新建 LessenStoreCountV2Request

**Files:**
- Create: `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/rule/LessenStoreCountV2Request.java`

**Interfaces:**
- Produces: `LessenStoreCountV2Request` 字段 `String ruleNo`、`Integer count`

- [ ] **Step 1: 创建请求类**

```java
package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * V2 减少第三方 VCode 库存请求
 */
@Data
@Schema(description = "减少第三方VCode库存请求")
public class LessenStoreCountV2Request {

    @Schema(description = "券模板编码", requiredMode = Schema.RequiredMode.REQUIRED)
    private String ruleNo;

    @Schema(description = "减少数量（正整数）", requiredMode = Schema.RequiredMode.REQUIRED)
    private Integer count;
}
```

- [ ] **Step 2: 编译 contractmodel**

Run:

```bash
mvn -pl mc-cardvoucher-contractmodel compile -DskipTests
```

Expected: BUILD SUCCESS

- [ ] **Step 3: Commit**

```bash
git add mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/rule/LessenStoreCountV2Request.java
git commit -m "feat: add LessenStoreCountV2Request DTO"
```

---

### Task 2: ThirdPartyVCodeRepository 无 MallID 查删

**Files:**
- Modify: `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/info/ThirdPartyVCodeRepository.java`

**Interfaces:**
- Produces:
  - `Tuple getUnusedPageList(long cvrID, int pageSize, int pageIndex)` — 未使用码分页（State=Normal, UseState=Normal），按 ImportTime DESC
  - `ThirdPartyVCode logicalDeleteByCvrIdAndVCode(long cvrID, String vcode, long updateID, String updateName)` — 不校验 MallID

保留现有 `logicalDelete(..., mallID)` 不动（V1 仍用）。

- [ ] **Step 1: 在 `logicalDelete(long cvrID, String vcode, ... mallID)` 方法之后追加两个方法**

```java
    /**
     * 按 CVRID 分页查询未使用的第三方券码（忽略 MallID）
     */
    public Tuple getUnusedPageList(long cvrID, int pageSize, int pageIndex) {
        QueryWrapper<ThirdPartyVCode> countQw = new QueryWrapper<>();
        countQw.eq("CVRID", cvrID)
                .eq("State", State.Normal.getCode())
                .eq("UseState", UseCouponState.Normal.getCode());
        long count = count(countQw);

        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("CVRID", cvrID)
                .eq("State", State.Normal.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .orderByDesc("ImportTime");
        int skip = (pageIndex - 1) * pageSize;
        qw.last("LIMIT " + skip + ", " + pageSize);
        List<ThirdPartyVCode> dataList = getList(qw);
        return new Tuple(dataList, count);
    }

    /**
     * 按 CVRID + VCode 逻辑删除（忽略 MallID，供 V2 使用）
     */
    public ThirdPartyVCode logicalDeleteByCvrIdAndVCode(long cvrID, String vcode,
                                                       long updateID, String updateName) {
        if (vcode == null || vcode.isEmpty() || !BaseNumberUtil.gtZero(cvrID)) {
            return null;
        }
        QueryWrapper<ThirdPartyVCode> readQw = new QueryWrapper<>();
        readQw.eq("CVRID", cvrID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Normal.getCode())
                .eq("State", State.Normal.getCode());

        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("CVRID", cvrID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Normal.getCode())
                .eq("State", State.Normal.getCode())
                .set("State", State.Deleted.getCode());
        ThirdPartyVCode data = findOneAndUpdate(readQw, uw);
        String msg = String.format("把券模板ID为【%d】、VCode为【%s】的数据状态改为删除(V2)", cvrID, vcode);
        OperatingLog log = new OperatingLog();
        log.setContentAfter(msg);
        log.setOperatingID(updateID);
        log.setOperatingName(updateName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateState.getCode());
        operatingLogRepository.insert(log);
        return data;
    }
```

- [ ] **Step 2: 编译 mp-repository**

Run:

```bash
mvn -pl mc-cardvoucher-mp-repository -am compile -DskipTests
```

Expected: BUILD SUCCESS

- [ ] **Step 3: Commit**

```bash
git add mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/info/ThirdPartyVCodeRepository.java
git commit -m "feat: query/delete unused ThirdPartyVCode without MallID"
```

---

### Task 3: ThirdPartyVCodeService 封装

**Files:**
- Modify: `mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/basic/ThirdPartyVCodeService.java`

**Interfaces:**
- Consumes: `ThirdPartyVCodeRepository.getUnusedPageList`、`logicalDeleteByCvrIdAndVCode`
- Produces:
  - `Pair<List<ThirdPartyVCode>, Long> getUnusedPageList(long cvrID, int pageSize, int pageIndex)`
  - `List<ThirdPartyVCode> logicalDeleteByCvrId(List<ThirdPartyVCode> tpvcList, long updateID, String updateName)` — 返回删除失败集合

- [ ] **Step 1: 在现有 `logicalDelete` 方法后追加**

```java
    /**
     * 按 CVRID 分页查询未使用第三方券码（V2，忽略 MallID）
     */
    public Pair<List<ThirdPartyVCode>, Long> getUnusedPageList(long cvrID, int pageSize, int pageIndex) {
        Tuple tuple = thirdPartyVCodeRepository.getUnusedPageList(cvrID, pageSize, pageIndex);
        return Pair.of(tuple.getList(), tuple.getCount());
    }

    /**
     * 逻辑删除（V2，按 CVRID+VCode，忽略 MallID）
     *
     * @return 删除失败的集合
     */
    public List<ThirdPartyVCode> logicalDeleteByCvrId(List<ThirdPartyVCode> tpvcList,
                                                     long updateID, String updateName) {
        List<ThirdPartyVCode> failureList = new ArrayList<>();
        for (ThirdPartyVCode item : tpvcList) {
            ThirdPartyVCode tpvc = null;
            try {
                tpvc = thirdPartyVCodeRepository.logicalDeleteByCvrIdAndVCode(
                        item.getCardVoucherRuleID(), item.getVCode(), updateID, updateName);
            } catch (Exception e) {
                failureList.add(item);
                continue;
            }
            if (tpvc == null) {
                failureList.add(item);
            }
        }
        return failureList;
    }
```

确认类顶部已有：`Tuple`、`ArrayList`、`List`、`Pair` 的 import（现有文件已具备）。

- [ ] **Step 2: 编译 mp-service**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am compile -DskipTests
```

Expected: BUILD SUCCESS

- [ ] **Step 3: Commit**

```bash
git add mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/basic/ThirdPartyVCodeService.java
git commit -m "feat: wrap V2 ThirdPartyVCode unused query and delete"
```

---

### Task 4: CardVoucherRuleV2Service.lessenStoreCount + 单测

**Files:**
- Modify: `mc-cardvoucher-mp-service/pom.xml`（增加 mockito-inline）
- Modify: `mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/basic/CardVoucherRuleV2Service.java`
- Create: `mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/basic/CardVoucherRuleV2LessenStoreCountTest.java`

**Interfaces:**
- Consumes: `LessenStoreCountV2Request`；`cvrV2Repository.getByRuleNo` / `reduceStock`；`thirdPartyVCodeService.getUnusedPageList` / `logicalDeleteByCvrId`；`AuthContextUtil.getCurrentUser`；`checkOrgPermission`
- Produces: `BizResult<Integer> lessenStoreCount(LessenStoreCountV2Request req)`

- [ ] **Step 1: 在 mp-service/pom.xml 的 mockito-core 依赖后增加 mockito-inline**

```xml
        <dependency>
            <groupId>org.mockito</groupId>
            <artifactId>mockito-inline</artifactId>
            <version>4.11.0</version>
            <scope>test</scope>
        </dependency>
```

- [ ] **Step 2: 写失败单测（先写测再实现）**

创建 `CardVoucherRuleV2LessenStoreCountTest.java`：

```java
package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.LessenStoreCountV2Request;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.MockedStatic;
import org.mockito.junit.MockitoJUnitRunner;
import org.springframework.data.util.Pair;

import java.util.Collections;
import java.util.List;

import static org.junit.Assert.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

@RunWith(MockitoJUnitRunner.class)
public class CardVoucherRuleV2LessenStoreCountTest {

    @Mock
    private CardVoucherRuleV2Repository cvrV2Repository;
    @Mock
    private ThirdPartyVCodeService thirdPartyVCodeService;
    @InjectMocks
    private CardVoucherRuleV2Service service;

    @Test
    public void lessenStoreCount_rejectsNullRequest() {
        BizResult<Integer> result = service.lessenStoreCount(null);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("参数不能为空"));
    }

    @Test
    public void lessenStoreCount_rejectsEmptyRuleNo() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo(" ");
        req.setCount(1);
        BizResult<Integer> result = service.lessenStoreCount(req);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("模板编号不能为空"));
    }

    @Test
    public void lessenStoreCount_rejectsNonPositiveCount() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R1");
        req.setCount(0);
        BizResult<Integer> result = service.lessenStoreCount(req);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("数量必须为正整数"));
    }

    @Test
    public void lessenStoreCount_rejectsMissingRule() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-MISS");
        req.setCount(1);
        when(cvrV2Repository.getByRuleNo("R-MISS")).thenReturn(null);
        BizResult<Integer> result = service.lessenStoreCount(req);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("券模板不存在"));
    }

    @Test
    public void lessenStoreCount_rejectsNonThirdVCode() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-INNER");
        req.setCount(1);
        CardVoucherRuleV2 rule = new CardVoucherRuleV2();
        rule.setId(10L);
        rule.setRuleNo("R-INNER");
        rule.setIsThirdVCode(false);
        rule.setCreateNodeId(100L);
        rule.setStoreOverCount(5);
        when(cvrV2Repository.getByRuleNo("R-INNER")).thenReturn(rule);
        BizResult<Integer> result = service.lessenStoreCount(req);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("仅第三方券码模板支持此操作"));
    }

    @Test
    public void lessenStoreCount_rejectsInsufficientStore() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-T");
        req.setCount(3);
        CardVoucherRuleV2 rule = thirdRule(2);
        when(cvrV2Repository.getByRuleNo("R-T")).thenReturn(rule);
        CMSUserDTO user = new CMSUserDTO();
        user.setId(1L);
        user.setName("u");
        try (MockedStatic<AuthContextUtil> auth = mockStatic(AuthContextUtil.class)) {
            auth.when(AuthContextUtil::getCurrentUser).thenReturn(user);
            BizResult<Integer> result = service.lessenStoreCount(req);
            assertFalse(BizResultUtil.isSuccess(result));
            assertTrue(result.getMsg().contains("库存不足"));
            verify(thirdPartyVCodeService, never()).getUnusedPageList(anyLong(), anyInt(), anyInt());
        }
    }

    @Test
    public void lessenStoreCount_rejectsInsufficientCodes() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-T");
        req.setCount(2);
        CardVoucherRuleV2 rule = thirdRule(5);
        when(cvrV2Repository.getByRuleNo("R-T")).thenReturn(rule);
        when(thirdPartyVCodeService.getUnusedPageList(10L, 2, 1))
                .thenReturn(Pair.of(List.of(code("A")), 1L));
        CMSUserDTO user = new CMSUserDTO();
        user.setId(1L);
        user.setName("u");
        try (MockedStatic<AuthContextUtil> auth = mockStatic(AuthContextUtil.class)) {
            auth.when(AuthContextUtil::getCurrentUser).thenReturn(user);
            BizResult<Integer> result = service.lessenStoreCount(req);
            assertFalse(BizResultUtil.isSuccess(result));
            assertEquals(Code.DataIsLessThanTheNumberOfDeleted.getDesc(), result.getMsg());
            verify(cvrV2Repository, never()).reduceStock(anyString(), anyInt());
        }
    }

    @Test
    public void lessenStoreCount_successReducesStock() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-T");
        req.setCount(2);
        CardVoucherRuleV2 rule = thirdRule(5);
        when(cvrV2Repository.getByRuleNo("R-T")).thenReturn(rule);
        List<ThirdPartyVCode> codes = List.of(code("A"), code("B"));
        when(thirdPartyVCodeService.getUnusedPageList(10L, 2, 1))
                .thenReturn(Pair.of(codes, 2L));
        when(thirdPartyVCodeService.logicalDeleteByCvrId(eq(codes), eq(1L), eq("u")))
                .thenReturn(Collections.emptyList());
        when(cvrV2Repository.reduceStock("R-T", 2)).thenReturn(1);
        CMSUserDTO user = new CMSUserDTO();
        user.setId(1L);
        user.setName("u");
        try (MockedStatic<AuthContextUtil> auth = mockStatic(AuthContextUtil.class)) {
            auth.when(AuthContextUtil::getCurrentUser).thenReturn(user);
            BizResult<Integer> result = service.lessenStoreCount(req);
            assertTrue(BizResultUtil.isSuccess(result));
            assertEquals(Integer.valueOf(2), result.getData());
            verify(cvrV2Repository).reduceStock("R-T", 2);
        }
    }

    private static CardVoucherRuleV2 thirdRule(int storeOver) {
        CardVoucherRuleV2 rule = new CardVoucherRuleV2();
        rule.setId(10L);
        rule.setRuleNo("R-T");
        rule.setIsThirdVCode(true);
        rule.setCreateNodeId(100L);
        rule.setStoreOverCount(storeOver);
        return rule;
    }

    private static ThirdPartyVCode code(String v) {
        ThirdPartyVCode t = new ThirdPartyVCode();
        t.setCardVoucherRuleID(10L);
        t.setVCode(v);
        return t;
    }
}
```

注意：若 `CMSUserDTO` 无 `setId`/`setName` 或方法名不同，按实际 getter/setter 调整；运行失败时以编译器提示为准。

- [ ] **Step 3: 跑测确认失败（方法尚不存在）**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am test -Dtest=CardVoucherRuleV2LessenStoreCountTest
```

Expected: 编译失败或测试失败（`lessenStoreCount` / `thirdPartyVCodeService` 字段不存在）

- [ ] **Step 4: 实现 lessenStoreCount**

在 `CardVoucherRuleV2Service` 中：

1. 增加字段注入：

```java
    @Autowired
    private ThirdPartyVCodeService thirdPartyVCodeService;
```

2. 增加 import：

```java
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.LessenStoreCountV2Request;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import org.springframework.data.util.Pair;
```

3. 在 `adjustStock` 方法之后追加：

```java
    /**
     * 减少第三方 VCode 库存（V2）
     * <p>
     * 逻辑删除未使用三方码，并同时扣减 StoreCount / StoreOverCount。
     */
    @DistributedLock(key = "#req.ruleNo")
    public BizResult<Integer> lessenStoreCount(LessenStoreCountV2Request req) {
        if (req == null) {
            return BizResultUtil.fail("参数不能为空");
        }
        if (req.getRuleNo() == null || req.getRuleNo().trim().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        int count = req.getCount() == null ? 0 : Math.abs(req.getCount());
        if (count < 1) {
            return BizResultUtil.fail("数量必须为正整数");
        }

        CardVoucherRuleV2 rule = cvrV2Repository.getByRuleNo(req.getRuleNo().trim());
        if (rule == null) {
            return BizResultUtil.fail("券模板不存在");
        }
        if (!rule.getIsThirdVCode()) {
            return BizResultUtil.fail("仅第三方券码模板支持此操作");
        }
        BizResult<?> permErr = checkOrgPermission(rule.getCreateNodeId());
        if (permErr != null) {
            return BizResultUtil.fail(permErr.getBizCode(), permErr.getMsg());
        }
        if (rule.getStoreOverCount() < count) {
            return BizResultUtil.fail("库存不足，扣减失败");
        }

        Pair<List<ThirdPartyVCode>, Long> data =
                thirdPartyVCodeService.getUnusedPageList(rule.getId(), count, 1);
        if (data.getSecond() == null || data.getSecond() < count) {
            return BizResultUtil.fail(Code.DataIsLessThanTheNumberOfDeleted.getDesc());
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        long updateID = currentUser.getId();
        String updateName = currentUser.getName();

        List<ThirdPartyVCode> failureList =
                thirdPartyVCodeService.logicalDeleteByCvrId(data.getFirst(), updateID, updateName);
        int successCount = count - failureList.size();
        if (successCount < 1) {
            return BizResultUtil.fail("扣减失败");
        }

        int affected = cvrV2Repository.reduceStock(req.getRuleNo().trim(), successCount);
        if (affected == 0) {
            return BizResultUtil.fail("库存不足，扣减失败");
        }
        return BizResultUtil.success(successCount);
    }
```

- [ ] **Step 5: 跑测确认通过**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am test -Dtest=CardVoucherRuleV2LessenStoreCountTest
```

Expected: BUILD SUCCESS，全部测试 PASS

若 `CMSUserDTO` 字段 API 不一致导致编译失败，按实际 API 修正测试与实现中的 `getId`/`getName`（与 `adjustStock`/`AuthContextUtil` 用法对齐：参考 `CardVoucherController.lessenStoreCount` 使用的 `currentUser.getId()` / `getName()`）。

- [ ] **Step 6: Commit**

```bash
git add mc-cardvoucher-mp-service/pom.xml \
  mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/basic/CardVoucherRuleV2Service.java \
  mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/basic/CardVoucherRuleV2LessenStoreCountTest.java
git commit -m "feat: implement V2 lessenStoreCount for third-party vcodes"
```

---

### Task 5: CardVoucherV2Controller 暴露接口

**Files:**
- Modify: `mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/CardVoucherV2Controller.java`

**Interfaces:**
- Consumes: `cvrV2Service.lessenStoreCount(LessenStoreCountV2Request)`
- Produces: `POST CardVoucher/V2/lessenstorecount` → `BizResult<Integer>`

- [ ] **Step 1: 在 `adjustStock` 方法之后追加**

确认 import 中已有 `com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.*`（文件顶部已 `import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.*`，无需额外 import）。

```java
    /**
     * 减少第三方 VCode 库存（V2）
     * <p>
     * 逻辑删除未使用三方码，并同时扣减 StoreCount / StoreOverCount。
     * 仅 isThirdVCode=true 的模板可用；与 adjuststock（仅内部券）互补。
     */
    @Operation(summary = "减少第三方VCode库存（V2）")
    @PostMapping("lessenstorecount")
    @CheckPermission("CardVoucherModule")
    public BizResult<Integer> lessenStoreCount(@RequestBody LessenStoreCountV2Request req) {
        return cvrV2Service.lessenStoreCount(req);
    }
```

- [ ] **Step 2: 编译 mp-website**

Run:

```bash
mvn -pl mc-cardvoucher-mp-website -am compile -DskipTests
```

Expected: BUILD SUCCESS

- [ ] **Step 3: Commit**

```bash
git add mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/CardVoucherV2Controller.java
git commit -m "feat: expose V2 lessenstorecount endpoint"
```

---

### Task 6: 回归与计划收尾

- [ ] **Step 1: 再跑相关单测**

Run:

```bash
mvn -pl mc-cardvoucher-mp-service -am test -Dtest=CardVoucherRuleV2LessenStoreCountTest,CardVoucherRuleV2SelectListTest
```

Expected: BUILD SUCCESS

- [ ] **Step 2: 对照 spec 验收清单自检（手工勾选）**

| Spec 验收点 | 对应实现 |
|---|---|
| `POST /CardVoucher/V2/lessenstorecount` + JSON `{ruleNo,count}` | Task 1 + 5 |
| 仅三方模板 | Task 4 `isThirdVCode` 校验 |
| 无 MallID 查删 | Task 2 + 3 |
| 两边扣库存 | Task 4 `reduceStock` |
| 可删码不足文案 | Task 4 `Code.DataIsLessThanTheNumberOfDeleted` |
| 不改 V1 / adjuststock / coupon-api | 未改相关文件 |

- [ ] **Step 3: 若本 plan 文件尚未入库则提交**

```bash
git add docs/superpowers/plans/2026-08-11-lessen-store-count-v2.md
git commit -m "docs: add V2 lessen third-party vcode stock plan"
```

---

## Spec coverage self-check

| Spec 要求 | Task |
|---|---|
| 路径 / 权限 / 入参 / 出参 | Task 1, 5 |
| 核心流程 1–10 | Task 4 |
| 无 MallID 查删 | Task 2, 3 |
| 复用 reduceStock | Task 4 |
| DistributedLock | Task 4 |
| 错误文案与部分删除 | Task 4 |
| 单测覆盖主要失败/成功路径 | Task 4 |
| 不改 V1 / adjuststock / coupon-api | Global Constraints + File Structure |

无 TBD/占位符；方法签名在 Task 间一致：`getUnusedPageList` / `logicalDeleteByCvrId` / `lessenStoreCount(LessenStoreCountV2Request)`。
