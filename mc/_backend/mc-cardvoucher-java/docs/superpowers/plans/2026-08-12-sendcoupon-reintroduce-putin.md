# SendCoupon Reintroduce PutInCouponManage Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Restore `PICMID` as the `PutInCouponManage.id`, enforce PICMID-scoped claim limits atomically, and keep coupon inventory on `CardVoucherRuleV2` for `POST /Coupon/Operating/v1/Send`.

**Architecture:** Resolve every PICMID to one active `PutInCouponManage`, then resolve its CVRID to `CardVoucherRuleV2`; RuleNo requests continue to resolve templates directly. Claim counters live in `coupon_ext`, use PICMID-only unique keys and mapper-level `INSERT IGNORE` plus conditional `UPDATE`, while `SendCouponService` keeps a request-local identity map from generated coupon entities to PICMID for rollback because `CardVoucherInfoV2` has no PICMID column.

**Tech Stack:** Java 17, Spring Boot 3.4.2, MyBatis-Plus, dynamic-datasource, MySQL, Maven

---

## File Map

- Modify `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/rule/PutInCouponManage.java`: add `NodeID`; mark retained legacy columns deprecated.
- Modify three entities under `mc-cardvoucher-entity/.../entity/info/`: mark retained `MallID` fields deprecated.
- Create three mapper interfaces under `mc-coupon-api-repository/.../repository/mapper/`: PICMID-only counter insert/update SQL.
- Modify three repositories under `mc-coupon-api-repository/.../repository/record/`: remove MallID from counter APIs and delegate atomic writes to the new mappers.
- Modify `mc-coupon-api-service/.../service/send/SendCouponService.java`: restore the PICMID lookup, per-path field resolution, limits, rollback, and response semantics.
- Modify `mc-coupon-api-contractmodel/.../SendCoupon_UserInfo.java` and `.../SendCouponModel.java`: restore the public PICMID contract.
- Modify `docs/ddl/coupon.sql` and `docs/ddl/coupon_ext.sql`: add the投放 table and update counter indexes.
- Modify `docs/demand/SEND_COUPON_LOGIC.md` and `AGENTS.md`: keep implementation knowledge and navigation accurate.

### Task 1: Align Entities And Public Contracts

**Files:**
- Modify: `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/rule/PutInCouponManage.java`
- Modify: `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/info/EDGetCouponRecord.java`
- Modify: `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/info/UserGetCouponRecord.java`
- Modify: `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/info/UserEDGetCouponRecord.java`
- Modify: `mc-coupon-api-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/dto/v1/operatingcoupon/entity/SendCoupon_UserInfo.java`
- Modify: `mc-coupon-api-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/dto/v1/operatingcoupon/model/SendCouponModel.java`

- [ ] **Step 1: Capture the current compile failure**

Run:

```powershell
mvn -pl mc-coupon-api-service -am test-compile -DskipTests
```

Expected: FAIL in `SendCouponService` for the current half-restored flow (`picm` and/or `getPutInCouponManageID`). Preserve the output as the red baseline; entity/contract edits alone are not expected to fix it.

- [ ] **Step 2: Add the active NodeID and mark only retained legacy投放 fields deprecated**

In `PutInCouponManage`, change the ID to nullable `Long`, add NodeID after `type`, and add `@Deprecated` to the retained legacy fields named by the design:

```java
@TableId(type = IdType.AUTO)
private Long id;

@TableField("NodeID")
private long nodeID;
```

Add `@Deprecated` immediately above these existing fields without renaming or deleting them:

```java
storeCount
storeOverGount
cancelCount
mallID
mallName
groupID
groupRuleID
levelType
createLevelType
putInLevelType
shopID
shopRuleID
```

Update their JavaDoc to include `【已废弃】`. Keep `cardVoucherRuleID`, `couponCenterRuleID`, `putInChannelID`, third-party fields, EP/ED/EPED fields, audit fields, and `state` unchanged.

- [ ] **Step 3: Mark counter MallID fields deprecated but retain their mappings**

Apply the same minimal change in all three counter entities:

```java
/**
 * 商场ID【已废弃，统计按PICMID】
 */
@Deprecated
@TableField("MallID")
private long mallID;
```

Do not add NodeID and do not remove the column mapping.

- [ ] **Step 4: Restore the request PICMID and third-party field contract**

Replace the PICMID block in `SendCoupon_UserInfo` with:

```java
/**
 * 投放ID（PutInCouponManage表ID）【与RuleNo二选一】
 */
@JsonProperty("PICMID")
@Schema(description = "投放ID（PutInCouponManage表ID）【与RuleNo二选一】")
private Long picmid;
```

Change the three third-party schemas to optional conditional descriptions and remove `requiredMode`:

```java
@Schema(description = "第三方ID【传PICMID时不用传，传RuleNo时必传】")
private String thirdPartyID;

@Schema(description = "第三方名称【传PICMID时不用传，传RuleNo时必传】")
private String thirdPartyName;

@Schema(description = "第三方ID子项ID【传PICMID时不用传，传RuleNo时必传】")
private String thirdPartyItemID;
```

- [ ] **Step 5: Restore the response PICMID contract**

Replace the PICMID block in `SendCouponModel` with:

```java
/**
 * 投放ID（PutInCouponManage表ID）；RuleNo发券返回0
 */
@JsonProperty("PICMID")
@Schema(description = "投放ID（PutInCouponManage表ID）；RuleNo发券返回0")
private long picmid;
```

- [ ] **Step 6: Compile the entity and contract modules**

Run:

```powershell
mvn -pl mc-cardvoucher-entity,mc-coupon-api-contractmodel -am test-compile -DskipTests
```

Expected: BUILD SUCCESS.

- [ ] **Step 7: Commit**

```powershell
git add mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/rule/PutInCouponManage.java mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/info/EDGetCouponRecord.java mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/info/UserGetCouponRecord.java mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/info/UserEDGetCouponRecord.java mc-coupon-api-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/dto/v1/operatingcoupon/entity/SendCoupon_UserInfo.java mc-coupon-api-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/dto/v1/operatingcoupon/model/SendCouponModel.java
git commit -m "refactor: restore put-in coupon contracts"
```

### Task 2: Make Claim Counters Atomic And PICMID-Scoped

**Files:**
- Create: `mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/mapper/EDGetCouponRecordMapper.java`
- Create: `mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/mapper/UserGetCouponRecordMapper.java`
- Create: `mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/mapper/UserEDGetCouponRecordMapper.java`
- Modify: `mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/record/EDGetCouponRecordRepository.java`
- Modify: `mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/record/UserGetCouponRecordRepository.java`
- Modify: `mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/record/UserEDGetCouponRecordRepository.java`

- [ ] **Step 1: Create the daily counter mapper**

```java
package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.EDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Insert;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Update;

@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface EDGetCouponRecordMapper extends BaseMapper<EDGetCouponRecord> {
    @Insert("INSERT IGNORE INTO EDGetCouponRecord (id, MallID, PICMID, Count, GetTimeCount) "
            + "VALUES (REPLACE(UUID(), '-', ''), 0, #{picmid}, 0, #{day})")
    int insertIgnore(@Param("picmid") long picmid, @Param("day") long day);

    @Update("<script>UPDATE EDGetCouponRecord SET Count=Count+1 "
            + "WHERE PICMID=#{picmid} AND GetTimeCount=#{day} "
            + "<if test='!infinite'>AND Count &lt; #{maxCount}</if></script>")
    int increment(@Param("picmid") long picmid, @Param("day") long day,
                  @Param("maxCount") int maxCount, @Param("infinite") boolean infinite);

    @Update("UPDATE EDGetCouponRecord SET Count=Count-1 "
            + "WHERE PICMID=#{picmid} AND GetTimeCount=#{day} AND Count>0")
    int decrement(@Param("picmid") long picmid, @Param("day") long day);
}
```

- [ ] **Step 2: Create the per-user counter mapper**

```java
package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.UserGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Insert;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Update;

@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface UserGetCouponRecordMapper extends BaseMapper<UserGetCouponRecord> {
    @Insert("INSERT IGNORE INTO UserGetCouponRecord (MallID, UID, PICMID, Count) VALUES (0, #{uid}, #{picmid}, 0)")
    int insertIgnore(@Param("picmid") long picmid, @Param("uid") long uid);

    @Update("<script>UPDATE UserGetCouponRecord SET Count=Count+1 "
            + "WHERE PICMID=#{picmid} AND UID=#{uid} "
            + "<if test='!infinite'>AND Count &lt; #{maxCount}</if></script>")
    int increment(@Param("picmid") long picmid, @Param("uid") long uid,
                  @Param("maxCount") int maxCount, @Param("infinite") boolean infinite);

    @Update("UPDATE UserGetCouponRecord SET Count=Count-#{count} "
            + "WHERE PICMID=#{picmid} AND UID=#{uid} AND Count>=#{count}")
    int decrement(@Param("picmid") long picmid, @Param("uid") long uid, @Param("count") int count);
}
```

- [ ] **Step 3: Create the per-user daily counter mapper**

```java
package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.UserEDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Insert;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Update;

@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface UserEDGetCouponRecordMapper extends BaseMapper<UserEDGetCouponRecord> {
    @Insert("INSERT IGNORE INTO UserEDGetCouponRecord (id, MallID, UID, PICMID, Count, GetTimeCount) "
            + "VALUES (REPLACE(UUID(), '-', ''), 0, #{uid}, #{picmid}, 0, #{day})")
    int insertIgnore(@Param("picmid") long picmid, @Param("uid") long uid, @Param("day") long day);

    @Update("<script>UPDATE UserEDGetCouponRecord SET Count=Count+1 "
            + "WHERE PICMID=#{picmid} AND UID=#{uid} AND GetTimeCount=#{day} "
            + "<if test='!infinite'>AND Count &lt; #{maxCount}</if></script>")
    int increment(@Param("picmid") long picmid, @Param("uid") long uid, @Param("day") long day,
                  @Param("maxCount") int maxCount, @Param("infinite") boolean infinite);

    @Update("UPDATE UserEDGetCouponRecord SET Count=Count-#{count} "
            + "WHERE PICMID=#{picmid} AND UID=#{uid} AND GetTimeCount=#{day} AND Count>=#{count}")
    int decrement(@Param("picmid") long picmid, @Param("uid") long uid,
                  @Param("day") long day, @Param("count") int count);
}
```

- [ ] **Step 4: Reduce each Repository to insert-then-conditional-update**

Inject each concrete mapper as a final field using a single constructor, for example:

```java
private final EDGetCouponRecordMapper mapper;

public EDGetCouponRecordRepository(EDGetCouponRecordMapper mapper) {
    this.mapper = mapper;
}
```

Use the equivalent concrete type in the other two repositories. Replace the counter write APIs with these signatures and behavior:

```java
// EDGetCouponRecordRepository
public EDGetCouponRecord updateGetCount(long picmid, int maxCount, long day, boolean infinite) {
    mapper.insertIgnore(picmid, day);
    if (mapper.increment(picmid, day, maxCount, infinite) != 1) {
        return null;
    }
    QueryWrapper<EDGetCouponRecord> query = new QueryWrapper<>();
    query.eq("PICMID", picmid).eq("GetTimeCount", day);
    return get(query);
}

public void restoreCount(long picmid, long day) {
    mapper.decrement(picmid, day);
}
```

```java
// UserGetCouponRecordRepository
public UserGetCouponRecord updateUserGetCount(long uid, long picmid, int maxCount, boolean infinite) {
    mapper.insertIgnore(picmid, uid);
    if (mapper.increment(picmid, uid, maxCount, infinite) != 1) {
        return null;
    }
    QueryWrapper<UserGetCouponRecord> query = new QueryWrapper<>();
    query.eq("PICMID", picmid).eq("UID", uid);
    return get(query);
}

public void restoreCount(long picmid, long uid, int count) {
    mapper.decrement(picmid, uid, Math.abs(count));
}
```

```java
// UserEDGetCouponRecordRepository
public UserEDGetCouponRecord addGetCount(long picmid, long uid, long day, int maxCount, boolean infinite) {
    mapper.insertIgnore(picmid, uid, day);
    if (mapper.increment(picmid, uid, day, maxCount, infinite) != 1) {
        return null;
    }
    QueryWrapper<UserEDGetCouponRecord> query = new QueryWrapper<>();
    query.eq("PICMID", picmid).eq("UID", uid).eq("GetTimeCount", day);
    return get(query);
}

public void reduceGetCount(long picmid, long uid, long day, int count) {
    mapper.decrement(picmid, uid, day, Math.abs(count));
}
```

Delete the pre-read limit checks and MallID predicates from these six write methods. Leave the other existing legacy read/cancel methods unchanged; do not route the Send flow through them.

- [ ] **Step 5: Compile the repository module**

Run:

```powershell
mvn -pl mc-coupon-api-repository -am test-compile -DskipTests
```

Expected: BUILD SUCCESS. A duplicate-key race is absorbed by `INSERT IGNORE`; the conditional UPDATE is the only limit decision.

- [ ] **Step 6: Commit**

```powershell
git add mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/mapper/EDGetCouponRecordMapper.java mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/mapper/UserGetCouponRecordMapper.java mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/mapper/UserEDGetCouponRecordMapper.java mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/record/EDGetCouponRecordRepository.java mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/record/UserGetCouponRecordRepository.java mc-coupon-api-repository/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/repository/record/UserEDGetCouponRecordRepository.java
git commit -m "fix: make coupon claim limits atomic"
```

### Task 3: Restore PICMID Resolution In SendCouponService

**Files:**
- Modify: `mc-coupon-api-service/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/service/send/SendCouponService.java`

- [ ] **Step 1: Add one request-local投放 result carrier without a new class**

Change `getCVRListBySend` to accept a caller-owned map:

```java
private APIResponse<List<CardVoucherRuleV2>> getCVRListBySend(
        SendCouponParam param, Map<Long, PutInCouponManage> putInByID) {
```

At the call site create and pass it:

```java
Map<Long, PutInCouponManage> putInByID = new java.util.HashMap<>();
APIResponse<List<CardVoucherRuleV2>> getCvrResult = getCVRListBySend(param, putInByID);
```

- [ ] **Step 2: Resolve PICMID through PutInCouponManage before querying templates**

Inside `getCVRListBySend`, keep the RuleNo list. Replace the current `cvridList` derived directly from PICMID with:

```java
List<Long> picmidList = param.getUserList().stream()
        .map(SendCoupon_UserInfo::getPicmid)
        .filter(x -> x != null && x > 0)
        .distinct()
        .collect(Collectors.toList());

if (!picmidList.isEmpty()) {
    List<PutInCouponManage> putIns = putInCouponManageRepository.getListForSend(picmidList);
    putIns.forEach(x -> putInByID.put(x.getId(), x));
    if (putInByID.size() != picmidList.size()) {
        response.setCode(ApiClientCode.DataError.getCode());
        response.setMessage(ApiClientCode.DataError.getDesc() + "【投放数据不存在或者状态异常】");
        return response;
    }
    List<Long> cvridList = putIns.stream()
            .map(PutInCouponManage::getCardVoucherRuleID)
            .distinct()
            .collect(Collectors.toList());
    cvrList.addAll(cardVoucherRuleV2Repository.getListForSend(cvridList));
}
```

After loading templates, verify every投放 CVRID exists before returning success:

```java
Set<Long> loadedCVRIDs = cvrList.stream().map(CardVoucherRuleV2::getId).collect(Collectors.toSet());
if (putInByID.values().stream().anyMatch(x -> !loadedCVRIDs.contains(x.getCardVoucherRuleID()))) {
    response.setCode(ApiClientCode.DataError.getCode());
    response.setMessage(ApiClientCode.DataError.getDesc() + "【投放对应的券模板数据有问题】");
    return response;
}
```

- [ ] **Step 3: Match a PICMID item through the投放 map**

Change the helper signature and PICMID branch:

```java
private CardVoucherRuleV2 matchCVR(SendCoupon_UserInfo item, List<CardVoucherRuleV2> cvrList,
                                   Map<Long, PutInCouponManage> putInByID) {
    if (item.getRuleNo() != null && !item.getRuleNo().trim().isEmpty()) {
        return cvrList.stream().filter(x -> item.getRuleNo().equals(x.getRuleNo())).findFirst().orElse(null);
    }
    PutInCouponManage putIn = putInByID.get(item.getPicmid());
    return putIn == null ? null : cvrList.stream()
            .filter(x -> x.getId() == putIn.getCardVoucherRuleID())
            .findFirst().orElse(null);
}
```

Update both callers: the main loop and `sendDataComparison`.

- [ ] **Step 4: Make request NodeID conditional on the selected path**

In `sendCouponParamCheck`, replace the unconditional NodeID check with a RuleNo-path check. PICMID-only requests obtain NodeID from投放:

```java
boolean hasRuleNoItem = param.getUserList().stream()
        .anyMatch(x -> x.getRuleNo() != null && !x.getRuleNo().trim().isEmpty());
if (hasRuleNoItem && (param.getNodeID() == null || param.getNodeID() <= 0)) {
    response.setCode(ApiClientCode.ParamError.getCode());
    response.setMessage(ApiClientCode.ParamError.getDesc() + ".01");
    return response;
}
```

- [ ] **Step 5: Validate RuleNo-path third-party fields and PICMID-path NodeID**

Pass `putInByID` into `sendDataComparison`. For each item, after matching the template:

```java
PutInCouponManage putIn = item.getRuleNo() == null || item.getRuleNo().trim().isEmpty()
        ? putInByID.get(item.getPicmid()) : null;
if (putIn == null && (isBlank(item.getThirdPartyID())
        || isBlank(item.getThirdPartyName()) || isBlank(item.getThirdPartyItemID()))) {
    response.setCode(ApiClientCode.ParamError.getCode());
    response.setMessage(ApiClientCode.ParamError.getDesc() + "【RuleNo发券必须传第三方渠道信息】");
    return response;
}
if (putIn != null && putIn.getNodeID() <= 0) {
    response.setCode(ApiClientCode.DataError.getCode());
    response.setMessage(ApiClientCode.DataError.getDesc() + "【投放节点数据有问题】");
    return response;
}
```

Add this private one-liner in `SendCouponService`:

```java
private boolean isBlank(String value) {
    return value == null || value.trim().isEmpty();
}
```

- [ ] **Step 6: Check the resolution slice before continuing**

Run:

```powershell
mvn -pl mc-coupon-api-service -am test-compile -DskipTests
```

Expected: it may still FAIL only at the known loop/rollback signatures addressed in Task 4; no `getCVRListBySend` or `matchCVR` type errors remain. Do not commit this intermediate, non-compiling state.

```powershell
rg -n "picmid\(=CVRID\)|x\.getId\(\) == item\.getPicmid\(\)" mc-coupon-api-service/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/service/send/SendCouponService.java
```

### Task 4: Restore Limits, Per-Path Fields, And Rollback

**Files:**
- Modify: `mc-coupon-api-service/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/service/send/SendCouponService.java`

- [ ] **Step 1: Resolve per-item source fields in the loop**

Keep the RuleNo `changeChannel` lookup once before the loop, but only fail for a missing channel if at least one RuleNo item exists. At the start of each item iteration derive:

```java
PutInCouponManage putIn = item.getRuleNo() == null || item.getRuleNo().trim().isEmpty()
        ? putInByID.get(item.getPicmid()) : null;
long picmid = putIn == null ? 0L : putIn.getId();
long putInChannelID = putIn == null ? ruleNoPutInChannel.getId() : putIn.getPutInChannelID();
Long sendNodeID = putIn == null ? param.getNodeID() : putIn.getNodeID();
```

For PICMID requests overwrite the request item values before entity construction and response mapping:

```java
if (putIn != null) {
    item.setThirdPartyID(putIn.getThirdPartyID());
    item.setThirdPartyName(putIn.getThirdPartyName());
    item.setThirdPartyItemID(putIn.getThirdPartyItemID());
}
```

- [ ] **Step 2: Check send-node permission per resolved item instead of one global NodeID**

Change `checkSendNodePermission` to receive `putInByID` and return `Map<SendCoupon_UserInfo, CardVoucherRuleOrg>` backed by `IdentityHashMap`. Iterate request items, resolve each item's template and expected node as PICMID `putIn.nodeID` or RuleNo `param.nodeID`, then match that exact `(CVRID, NodeID)` in `cardVoucherRuleOrgRepository.getSendNodes(cvrIDList)`. Return `ParamError` if any item has no matching node. Keying by item is required because two投放 records can point to the same CVRID but use different NodeIDs.

Use the item-keyed result when creating each coupon:

```java
CardVoucherRuleOrg sendNode = itemToSendNode.get(item);
CardVoucherInfoV2 coupon = getCouponEntity(
        param, item, cvr, tpvc, nowTime, putInChannelID, sendNode);
```

- [ ] **Step 3: Apply limits only for PICMID and remember successful claims**

Create before the loop:

```java
Map<CardVoucherInfoV2, Long> couponPicmidMap = new java.util.IdentityHashMap<>();
```

Replace the undefined `picm` call with:

```java
if (putIn != null && !maxGetInfiniteCheck(putIn, item, failureList)) {
    continue;
}
```

Change `maxGetInfiniteCheck` and all three repository calls to the MallID-free signatures from Task 2. Keep the existing staged rollback behavior, but call:

```java
restoreGetCount(item.getUserID(), putIn.getId(), true, false, false);
restoreGetCount(item.getUserID(), putIn.getId(), true, true, false);
```

Inside both methods normalize nullable UserID once so no-user channels do not unbox null:

```java
long userID = item.getUserID() == null ? 0L : item.getUserID();
```

After creating the coupon entity, record only PICMID coupons:

```java
if (putIn != null) {
    couponPicmidMap.put(coupon, picmid);
}
```

- [ ] **Step 4: Restore counters on every later failure**

Change `restoreGetCount` to:

```java
private void restoreGetCount(Long userID, Long picmid,
                             boolean restoreED, boolean restoreEP, boolean restoreEPED) {
    if (picmid == null || picmid <= 0) {
        return;
    }
    long day = CouponBusiness.getDaysNumber();
    if (restoreED) {
        edGetCouponRecordRepository.restoreCount(picmid, day);
    }
    if (restoreEP) {
        userGetCouponRecordRepository.restoreCount(picmid, userID, 1);
    }
    if (restoreEPED) {
        userEDGetCouponRecordRepository.reduceGetCount(picmid, userID, day, 1);
    }
}
```

Call it when third-party code acquisition fails, inventory deduction fails, VCode generation/save fails, and all-success rollback occurs. Pass `couponPicmidMap.get(coupon)` for generated coupons. RuleNo coupons map to null and are skipped.

If `assignIdsAndVCodes` returns failure, restore every provisional coupon before returning: increment its `CardVoucherRuleV2` inventory, restore `couponTpvcMap.get(coupon)` when present, and call `restoreGetCount(coupon.getUserID(), couponPicmidMap.get(coupon), true, true, true)`. This closes the current batch-level early-return leak.

Thread `couponPicmidMap` through `saveCouponList`, `createCoupon`, `failRestoreBase`, and `failBack` only where rollback requires it; do not add PICMID to `CardVoucherInfoV2`.

- [ ] **Step 5: Fix response PICMID values**

Add a `long picmid` argument to `getCouponReceiveModel`, pass the request item's PICMID or 0, and replace:

```java
model.setPicmid(check.getCardVoucherRuleID());
```

with:

```java
model.setPicmid(picmid);
```

For new success/failure models use:

```java
model.setPicmid(item.getPicmid() == null ? 0L : item.getPicmid());
```

Remove every assignment that puts `CardVoucherRuleID` into `picmid`.

- [ ] **Step 6: Write resolved fields into the coupon and downstream tasks**

Pass the resolved `putInChannelID` and matched `CardVoucherRuleOrg` into `getCouponEntity`. Ensure:

```java
cvi.setPutInChannelID(putInChannelID);
cvi.setThirdPartyID(item.getThirdPartyID());
cvi.setThirdPartyName(item.getThirdPartyName());
cvi.setThirdPartyItemID(item.getThirdPartyItemID());
```

For PICMID, the item values were overwritten from投放; for RuleNo, they remain request values. Use the matched send-node object for `SendNodeType/ID/Name`. Set response NodeID from `coupon.getSendNodeId()` and change `addCouponExpireTask` to `task.setNodeID(cvi.getSendNodeId())`; `saveSendFollowUp` has no NodeID field and remains unchanged.

- [ ] **Step 7: Compile the complete service flow**

Run:

```powershell
mvn -pl mc-coupon-api-service -am test-compile -DskipTests
```

Expected: BUILD SUCCESS; no references remain to undefined `picm`, `getPutInCouponManageID()`, counter MallID arguments, or CVRID-as-PICMID.

- [ ] **Step 8: Commit**

```powershell
git add mc-coupon-api-service/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/service/send/SendCouponService.java
git commit -m "fix: restore put-in routing and claim limits"
```

### Task 5: Add And Migrate MySQL DDL

**Files:**
- Modify: `docs/ddl/coupon.sql`
- Modify: `docs/ddl/coupon_ext.sql`

- [ ] **Step 1: Add PutInCouponManage to coupon.sql**

Add a `CREATE TABLE IF NOT EXISTS PutInCouponManage` block using the entity's exact column names and types. Required active columns:

```sql
`id` BIGINT NOT NULL AUTO_INCREMENT,
`CVRID` BIGINT NOT NULL DEFAULT 0,
`CouponCenterRuleID` BIGINT NOT NULL DEFAULT 0,
`Type` INT NOT NULL DEFAULT 0,
`NodeID` BIGINT NOT NULL DEFAULT 0,
`PICID` BIGINT NOT NULL DEFAULT 0,
`PutInChannelNo` VARCHAR(128) NULL,
`PutInChannelName` VARCHAR(255) NULL,
`ThirdPartyID` VARCHAR(128) NULL,
`ThirdPartyName` VARCHAR(255) NULL,
`TPIID` VARCHAR(128) NULL,
`EPMaxGet` INT NOT NULL DEFAULT 0,
`IsEPMaxGetInfinite` TINYINT(1) NOT NULL DEFAULT 0,
`EDMaxGet` INT NOT NULL DEFAULT 0,
`IsEDMaxGetInfinite` TINYINT(1) NOT NULL DEFAULT 0,
`EPEDMaxGet` INT NOT NULL DEFAULT 0,
`IsEPEDMaxGetInfinite` TINYINT(1) NULL,
`PlatformType` INT NOT NULL DEFAULT 0,
`CreateID` BIGINT NOT NULL DEFAULT 0,
`CreateName` VARCHAR(255) NULL,
`CreateTime` DATETIME NULL,
`UpdateID` BIGINT NOT NULL DEFAULT 0,
`UpdateName` VARCHAR(255) NULL,
`UpdateTime` DATETIME NULL,
`State` INT NOT NULL DEFAULT 0
```

Also retain the deprecated columns with `COMMENT '已废弃'`: `MallID`, `MallName`, `StoreCount`, `StoreOverGount`, `CancelCount`, `GroupID`, `GroupRuleID`, `LevelType`, `CreateLevelType`, `PutInLevelType`, `ShopID`, `ShopRuleID`. Add `PRIMARY KEY (id)` and indexes on `CVRID`, `NodeID`, and `(State, id)`.

- [ ] **Step 2: Change counter comments and unique indexes in coupon_ext.sql**

Change each `MallID` comment to `商场ID(已废弃)`. Replace indexes with:

```sql
CREATE UNIQUE INDEX `uk_picmid_gettimecount`
  ON `EDGetCouponRecord` (`PICMID`, `GetTimeCount`);
CREATE UNIQUE INDEX `uk_picmid_uid_gettimecount`
  ON `UserEDGetCouponRecord` (`PICMID`, `UID`, `GetTimeCount`);
CREATE UNIQUE INDEX `uk_picmid_uid`
  ON `UserGetCouponRecord` (`PICMID`, `UID`);
```

For an existing database, execute equivalent migration statements after deduplicating rows by the new keys:

```sql
DROP INDEX `uk_mallid_picmid_gettimecount` ON `EDGetCouponRecord`;
DROP INDEX `uk_mallid_picmid_uid_gettimecount` ON `UserEDGetCouponRecord`;
DROP INDEX `uk_mallid_picmid_uid` ON `UserGetCouponRecord`;
```

- [ ] **Step 3: Check DDL/entity column parity**

Run:

```powershell
rg -n "NodeID|CVRID|PICID|TPIID|EPMaxGet|EDMaxGet|EPEDMaxGet|State" docs/ddl/coupon.sql mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/rule/PutInCouponManage.java
rg -n "uk_(picmid|gettimecount|uid)|MallID.*已废弃" docs/ddl/coupon_ext.sql
```

Expected: every active投放 field appears in both DDL and entity; only the three PICMID-scoped unique indexes remain for counter tables.

- [ ] **Step 4: Commit**

```powershell
git add docs/ddl/coupon.sql docs/ddl/coupon_ext.sql
git commit -m "docs: add put-in coupon mysql schema"
```

### Task 6: Verify Behavior And Update Knowledge

**Files:**
- Modify: `docs/demand/SEND_COUPON_LOGIC.md`
- Modify: `AGENTS.md`

- [ ] **Step 1: Run focused compile verification**

```powershell
mvn -pl mc-coupon-api-hostweb -am test-compile -DskipTests
```

Expected: BUILD SUCCESS.

- [ ] **Step 2: Run the full project test suite**

```powershell
mvn test
```

Expected: BUILD SUCCESS. If an unrelated pre-existing module fails, record the exact module/test and still run the focused command from Step 1 to prove this path compiles.

- [ ] **Step 3: Perform four database-backed API checks**

Against a local/test environment with the DDL applied, call `POST /Coupon/Operating/v1/Send` and verify:

1. PICMID path: third-party fields, NodeID, and PICID come from `PutInCouponManage`; response PICMID equals投放 ID; template inventory decreases by one; all three counters increase by one.
2. RuleNo path: third-party fields come from request; PICID comes from `changeChannel`; response PICMID is `0`; no counter row changes.
3. Limit path: set one finite limit to its maximum; the next request returns that layer's shortage code and no later counter remains incremented.
4. `AllSuccess=true` path: force one item to fail after another succeeds; generated coupon is abandoned, template inventory is restored, third-party code is restored, and PICMID counters return to their original values.

- [ ] **Step 4: Update SEND_COUPON_LOGIC.md as the single source of truth**

Replace the obsolete statements that PICMID means CVRID and that投放/counter tables were removed. Document these final rules:

```markdown
- PICMID = PutInCouponManage.id；通过投放记录的 CVRID 查 CardVoucherRuleV2。
- PICMID 路径从投放记录覆盖 NodeID、PICID、ThirdPartyID、ThirdPartyName、TPIID；RuleNo 路径从入参和 changeChannel 取值。
- EP/ED/EPED 领取限制仅 PICMID 路径生效，统计唯一维度为 PICMID（附加 UID/日期），MallID 已废弃。
- 统计增加使用 INSERT IGNORE + 带 Count < maxGet 条件的原子 UPDATE；后续失败按 PICMID 回滚。
- 库存始终在 CardVoucherRuleV2 扣减/恢复，不使用 PutInCouponManage 的废弃库存列。
- 回参 PICMID：PICMID 路径返回投放ID，RuleNo 路径返回0。
```

- [ ] **Step 5: Update the root documentation navigation**

Change the `docs/demand/SEND_COUPON_LOGIC.md` navigation entry in `AGENTS.md` so it mentions `PutInCouponManage` routing and PICMID-only claim limits instead of saying the投放 and three counter tables were removed.

- [ ] **Step 6: Confirm no obsolete semantics remain**

Run:

```powershell
rg -n "PICMID.*CVRID|picmid\(=CVRID\)|getPutInCouponManageID|param\.getMallID\(\).*restoreGetCount|投放.*移除|3 张领取统计表.*移除" mc-coupon-api-service mc-coupon-api-contractmodel docs/demand/SEND_COUPON_LOGIC.md AGENTS.md
```

Expected: no live-code or current-document matches claiming PICMID is CVRID or that投放 limits are removed.

- [ ] **Step 7: Commit**

```powershell
git add docs/demand/SEND_COUPON_LOGIC.md AGENTS.md
git commit -m "docs: restore send coupon put-in rules"
```

- [ ] **Step 8: Inspect the final diff**

```powershell
git status --short
git diff --check HEAD~5..HEAD
```

Expected: only planned files are changed, no whitespace errors, and all intended commits are present.
