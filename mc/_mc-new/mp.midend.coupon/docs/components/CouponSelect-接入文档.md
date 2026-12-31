# 公共选券组件接入文档

> 组件路径：`src/components/business/CouponSelect`  
> 接口：`POST /CardVoucher/V2/selectlist`（前端封装为 `/api/mpv-coupon/CardVoucher/V2/selectlist`）  
> UE 参照：后台发券 → 新增后台发券 →「选择券」弹窗

---

## 1. 能力说明

| 能力        | 说明                                                                                                                                          |
| ----------- | --------------------------------------------------------------------------------------------------------------------------------------------- |
| 分页选券    | 对接选券组件分页查询 V2                                                                                                                       |
| 单选 / 多选 | 通过 `multiple` 配置，默认多选                                                                                                                |
| 筛选        | 券模板编号、券名称、券类型、创建方类型、创建方、可核销方                                                                                      |
| 新增券模板  | 在弹窗标题下方按 `voucherTypes` 展示对应的「+ 新增XXX券」按钮（未传时默认展示全部）；点击后新开页面到 `couponTemplate/Create?type=<按钮类型>` |
| 确认回传    | 点击「保存选择」后，`confirm` 事件始终返回 **完整行数据数组** `CouponSelectItem[]`（单选长度为 0 或 1）                                       |
| 跨页勾选    | 多选模式下翻页保留已选                                                                                                                        |
| 回显        | 通过 `selectedIds` 传入已选券模板 ID                                                                                                          |

---

## 2. 快速接入

```vue
<template>
  <el-button type="primary" @click="pickerVisible = true">选择券</el-button>

  <CouponSelect
    v-model:visible="pickerVisible"
    :multiple="true"
    :selected-ids="selectedIds"
    :voucher-types="[1, 2, 5]"
    :apply-channels="[1, 3]"
    @confirm="onCouponConfirm"
    @cancel="onCouponCancel"
  />
</template>

<script setup lang="ts">
  import { ref } from 'vue';
  import CouponSelect from '@/components/business/CouponSelect/index.vue';
  import type { CouponSelectItem } from '@/types/couponSelect';

  const pickerVisible = ref(false);
  const selectedIds = ref<number[]>([]);
  const selectedCoupons = ref<CouponSelectItem[]>([]);

  function onCouponConfirm(rows: CouponSelectItem[]) {
    selectedCoupons.value = rows;
    selectedIds.value = rows.map(r => r.id);
    // 业务侧使用完整行数据：ruleNo / name / storeOverCount / orgVerifyList ...
  }

  function onCouponCancel() {
    // 可选：取消逻辑
  }
</script>
```

---

## 3. Props

| 属性            | 类型                                | 默认值      | 说明                                                                                                                           |
| --------------- | ----------------------------------- | ----------- | ------------------------------------------------------------------------------------------------------------------------------ |
| `visible`       | `boolean`                           | —           | 弹窗显隐，配合 `v-model:visible`                                                                                               |
| `multiple`      | `boolean`                           | `true`      | `true` 多选（checkbox）；`false` 单选（radio）                                                                                 |
| `title`         | `string`                            | `'选择券'`  | 弹窗标题                                                                                                                       |
| `selectedIds`   | `number[]`                          | `[]`        | 回显已选券模板 ID（对应行字段 `id`）                                                                                           |
| `voucherTypes`  | `Array<number \| string> \| string` | `undefined` | 限定券类型；支持数组或逗号分隔字符串，发送到接口 `type`（如 `[1,2]` 或 `'1,2'`），并同步限制组件内「券类型」下拉只展示这些类型 |
| `applyChannels` | `Array<number \| string> \| string` | `undefined` | 限定适用业务；支持数组或逗号分隔字符串，发送到接口 `applyChannel`（如 `[1,3]` 或 `'1,3'`）                                     |

### 单选示例

```vue
<CouponSelect v-model:visible="pickerVisible" :multiple="false" @confirm="onSingleConfirm" />
```

```ts
function onSingleConfirm(rows: CouponSelectItem[]) {
  const coupon = rows[0]; // 单选未选时不会触发 confirm（会 toast 提示）
  if (!coupon) return;
  // ...
}
```

---

## 4. Events

| 事件             | 参数                         | 说明                                                     |
| ---------------- | ---------------------------- | -------------------------------------------------------- |
| `update:visible` | `(visible: boolean)`         | 弹窗显隐双向绑定                                         |
| `confirm`        | `(rows: CouponSelectItem[])` | 点击「保存选择」且至少选中 1 条时触发；**始终为数组**    |
| `cancel`         | —                            | 点击「取消」或关闭弹窗时触发（点取消会先关弹窗再抛事件） |

> 未选择任何券时点击「保存选择」会提示「请至少选择一张券」，不关闭弹窗、不触发 `confirm`。

---

## 5. 返回行数据结构 `CouponSelectItem`

类型定义：`src/types/couponSelect.ts`

| 字段             | 类型                      | 说明                                                        |
| ---------------- | ------------------------- | ----------------------------------------------------------- |
| `id`             | `number`                  | 券模板 ID（勾选主键）                                       |
| `type`           | `number`                  | 券类型：1 代金 / 2 折扣 / 3 兑换 / 4 优惠 / 5 停车 / 7 入场 |
| `ruleNo`         | `string`                  | 券模板编号                                                  |
| `name`           | `string`                  | 券名称                                                      |
| `createNodeType` | `number`                  | 创建方类型：1 集团 / 2 项目组 / 3 项目 / 4 项目子节点       |
| `createNodeId`   | `number`                  | 创建方节点 ID                                               |
| `createNodeName` | `string`                  | 创建方名称                                                  |
| `indateDesc`     | `string`                  | 券码有效期描述                                              |
| `orgVerifyList`  | `CardVoucherRuleOrgDTO[]` | 可核销方列表                                                |
| `storeCount`     | `number`                  | 总库存                                                      |
| `storeOverCount` | `number`                  | 可用库存                                                    |
| `updateTime`     | `string`                  | 最后修改时间                                                |

`CardVoucherRuleOrgDTO`：

```ts
{
  nodeType: number;
  nodeId: number;
  parentId: number;
  nodeName: string;
}
```

---

## 6. 表格列（与 UE 对齐）

选择 | 券类型 | 券模板编号 | 券名称 | 券创建方类型 | 券创建方 | 券码有效期 | 券可核销方 | 总库存 | 可用库存 | 最后修改

- 「券可核销方」：有数据时展示「查看」，弹窗列出 `orgVerifyList`
- 支持点击行切换勾选

---

## 7. 接口说明

| 项       | 值                                                                                                               |
| -------- | ---------------------------------------------------------------------------------------------------------------- |
| 封装方法 | `listSelectableCoupons`（`src/apis/couponSelect/index.ts`）                                                      |
| 路径     | `POST /api/mpv-coupon/CardVoucher/V2/selectlist`                                                                 |
| 代理     | Vite 将 `/api/mpv-coupon` 转发到 `VITE_COUPON_API_BASE`，并去掉前缀，实际打到 `{BASE}/CardVoucher/V2/selectlist` |

请求参数（组件内部组装，业务侧一般无需直调）：

| 参数                     | 说明                                                     |
| ------------------------ | -------------------------------------------------------- |
| `pageIndex` / `pageSize` | 分页                                                     |
| `ruleNo`                 | 券模板编号                                               |
| `name`                   | 券名称                                                   |
| `type`                   | 券类型（组件会将 `voucherTypes` / 筛选值序列化为逗号串） |
| `applyChannel`           | 适用业务（来自 `applyChannels`，逗号分隔）               |
| `createNodeType`         | 创建方类型                                               |
| `createNodeId`           | 创建方 ID                                                |
| `orgVerifyNodeId`        | 可核销方 ID                                              |
| `MallID`                 | 商场 ID（组件暂未暴露，需要时可扩展 Props）              |

---

## 8. 后台发券典型接入（多选）

```vue
<template>
  <el-button type="primary" @click="openPicker">选择券</el-button>

  <!-- 已选结果展示表略 -->

  <CouponSelect
    v-model:visible="pickerVisible"
    :multiple="true"
    :selected-ids="form.coupons.map(c => c.id)"
    @confirm="handlePickCoupons"
  />
</template>

<script setup lang="ts">
  import { ref, reactive } from 'vue';
  import CouponSelect from '@/components/business/CouponSelect/index.vue';
  import type { CouponSelectItem } from '@/types/couponSelect';

  const pickerVisible = ref(false);
  const form = reactive({
    coupons: [] as Array<CouponSelectItem & { issueCount: string; perUserLimit: string }>,
  });

  function openPicker() {
    pickerVisible.value = true;
  }

  function handlePickCoupons(rows: CouponSelectItem[]) {
    // 合并：新选中的追加；已存在的保留投放量等业务字段
    const map = new Map(form.coupons.map(c => [c.id, c]));
    rows.forEach(row => {
      if (!map.has(row.id)) {
        map.set(row.id, { ...row, issueCount: '1', perUserLimit: '1' });
      } else {
        // 用最新行数据刷新库存等字段，保留业务录入
        const old = map.get(row.id)!;
        map.set(row.id, { ...row, issueCount: old.issueCount, perUserLimit: old.perUserLimit });
      }
    });
    form.coupons = Array.from(map.values());
  }
</script>
```

---

## 9. 注意事项

1. **确认返回始终是数组**，单选 / 多选不要分支判断事件签名。
2. **`selectedIds` 仅含 ID**：打开弹窗时若该页尚未加载到对应行，勾选状态会在翻到对应页或本页数据返回后补全行详情。
3. **分层约束**：公共组件经 `apis/couponSelect` 调接口，业务页不要直接 `import defHttp`。
4. 开发环境需保证 `VITE_COUPON_API_BASE` 指向可用券服务；`vite-plugin-mock` 关闭后请求会打到真实后端。

---

## 10. 相关文件索引

| 文件                                                   | 说明     |
| ------------------------------------------------------ | -------- |
| `src/components/business/CouponSelect/index.vue`       | 组件实现 |
| `src/components/business/CouponSelect/constants.ts`    | 展示枚举 |
| `src/apis/couponSelect/index.ts`                       | 接口封装 |
| `src/types/couponSelect.ts`                            | DTO 类型 |
| `docs/api/后台接口文档.md` →「选券组件分页查询（V2）」 | 接口协议 |
