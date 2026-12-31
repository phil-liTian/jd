# MPPutInCoupon V2 Controller Service Refactor Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make every `MPPutInCouponV2Controller` endpoint a thin delegate to `MPPutInCouponV2Service`.

**Architecture:** `MPPutInCouponV2Service` becomes the application-service facade for all V2 endpoints and reuses existing domain services. The Controller retains only transport metadata and direct delegation.

**Tech Stack:** Java 17, Spring Boot 3.4.2, Maven, JUnit/Mockito where practical.

## Global Constraints

- Preserve every route, HTTP method, permission annotation, request/response type, error code, message, and default value.
- Obtain `CMSUserDTO` inside `MPPutInCouponV2Service`, never inside the Controller.
- Do not add dependencies, abstractions, or Repository logic.
- Delete the commented legacy implementation of `saveMPPutInCoupon`.
- Do not create a Git commit unless the user explicitly requests one.

---

### Task 1: Move all endpoint orchestration into the V2 service

**Files:**
- Modify: `mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/sendcoupon/MPPutInCouponV2Service.java`

**Interfaces:**
- Consumes: existing `MPPutInCouponService`, `UserExportTaskService`, `CardVoucherRuleService`, `AuthContextUtil`, and `${search_minute}`.
- Produces: one public method per Controller endpoint, accepting the original parameter DTO and returning the original `BizResult` type.

- [ ] **Step 1: Add facade dependencies**

Inject `UserExportTaskService`, `CardVoucherRuleService`, and `${search_minute}` alongside the existing dependencies. Add only imports needed by migrated logic.

- [ ] **Step 2: Add query and command facade methods**

Add these exact signatures and move the existing Controller logic into them:

```java
public BizResult<MPPutInCouponRulePageListResponse> getMPPutInCouponRulePageList(GetMPPutInCouponRulePageListParam param)
public BizResult<Integer> getCouponCountByMPPICR(GetCouponCountByMPPICRParam request)
public BizResult<?> joinQueue(JoinQueueParam param)
public BizResult<MPPutInCouponInfoPageListResponse> getByMPPutInCouponInfoPageList(GetByMPPutInCouponInfoPageListParam param)
public BizResult<?> deleteMPPutInCouponInfoByID(DeleteMPPutInCouponInfoByIDParam param)
public BizResult<?> deleteMPPutInCouponInfoAll(DeleteMPPutInCouponInfoAllParam param)
public BizResult<?> quitMPPutInCoupon(DeleteCouponRulePutInParam param)
public BizResult<?> deleteCouponRulePutIn(DeleteCouponRulePutInParam param)
public BizResult<GetMPPutInCouponRuleModel> getMPPutInCouponRule(GetMPPutInCouponRuleParam param)
public BizResult<?> export(ExportMPPutInCouponParam param)
public BizResult<Integer> getCouponRuleState(GetCouponRuleStateParam param)
```

For user-aware commands, call `AuthContextUtil.getCurrentUser()` inside the corresponding service method. Preserve pagination defaults, trimming, export JSON keys, duplicate-export checks, and `MPResponse` conversion exactly.

- [ ] **Step 3: Move the integer configuration helper**

Move the Controller's helper unchanged:

```java
private boolean isInt(String value) {
    return Pattern.matches("^[+-]?\\d*$", value);
}
```

### Task 2: Reduce the Controller to transport-only delegation

**Files:**
- Modify: `mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/MPPutInCouponV2Controller.java`

**Interfaces:**
- Consumes: the Task 1 facade methods on `MPPutInCouponV2Service`.
- Produces: unchanged HTTP endpoints and response contracts.

- [ ] **Step 1: Replace all method bodies with direct delegation**

Each endpoint body must have this form, using its matching method:

```java
return mppicV2Service.methodName(param);
```

- [ ] **Step 2: Remove obsolete Controller dependencies and code**

Remove `MPPutInCouponService`, `UserExportTaskService`, `CardVoucherRuleService`, `CouponClient`, `${search_minute}`, `AuthContextUtil`, `CMSUserDTO`, the `isInt` helper, unused imports/logger, and the commented legacy `saveMPPutInCoupon` body. Keep `MPPutInCouponV2Service`, route annotations, permission annotations, Swagger annotations, DTOs, and `BizResult`.

### Task 3: Verify the refactor

**Files:**
- Verify: both modified Java files.

**Interfaces:**
- Consumes: Maven reactor module dependency graph.
- Produces: compile evidence that all moved types and signatures resolve.

- [ ] **Step 1: Check structural invariants**

Search the Controller and confirm there are no matches for:

```text
AuthContextUtil
CMSUserDTO
mppicService
uetService
cvrService
couponClient
@Value
```

Confirm every endpoint returns a call to `mppicV2Service`.

- [ ] **Step 2: Compile affected modules**

Run:

```bash
mvn -pl mc-cardvoucher-mp-website -am test -DskipTests
```

Expected: Maven exits with code `0` and reports `BUILD SUCCESS`.

- [ ] **Step 3: Review the final diff**

Confirm the Controller contains transport code only, the V2 Service contains all migrated orchestration, no endpoint contract changed, and no unrelated user changes were overwritten.
