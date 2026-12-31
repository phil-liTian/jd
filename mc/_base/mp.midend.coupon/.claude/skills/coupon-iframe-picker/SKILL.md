---
name: coupon-iframe-picker
description: >
  通过 iframe 接入 mp.midend.coupon 券模板选择器的标准指南。父页面加载 /couponIframe 页面，
  用户在弹框中选择券后，页面通过 window.parent.postMessage 将选中券回传（type: midend-couponmessage）。
  支持单选/多选（isMutible）与券类型限定（types）。当用户提到 iframe 选券、couponIframe、
  midend-couponmessage、选券弹窗 iframe、嵌入券选择器时应激活此 skill。
---

# 券选择器 iframe 接入指南

- 适用范围：任意 Web 项目通过 `<iframe>` 加载 `mp.midend.coupon` 的 `/couponIframe` 页面，获取用户选中的券模板
- 触发场景：当前项目需要让用户选择券（营销活动、发券任务、权益配置等），又不想自己实现券列表
- 前置依赖：父页面与 `mp.midend.coupon` 部署域**同根域**（共享登录态 / Cookie），否则接口 401

## 1. 工作原理

1. 父页面用 `<iframe>` 加载 `/couponIframe?...`，页面内部是一个常驻 `el-dialog`（无关闭按钮）。
2. 用户在弹框中筛选、勾选券模板，点击「确定」或「取消」。
3. 页面通过 `window.parent.postMessage` 向父窗口发送消息：

```ts
window.parent.postMessage(
  {
    type: 'midend-couponmessage',
    operationType: 'confirm' | 'cancel',
    fromSource: JSON.stringify(pdata), // 多选=数组，单选=对象；cancel 时为 ''
  },
  '*'
);
```

4. 父页面监听 `message` 事件，按 `type === 'midend-couponmessage'` 过滤并 `JSON.parse(fromSource)` 取值，随后移除 iframe。

## 2. URL 参数

### 选择行为

| 参数        | 必填 | 说明                                                         | 示例        |
| ----------- | ---- | ------------------------------------------------------------ | ----------- |
| `isMutible` | 否   | `true` 多选；否则单选                                        | `true`      |
| `types`     | 否   | 限定券类型（逗号分隔字符串）。下拉仅展示、列表仅查询这些类型 | `1,2,3,4,5` |
| `mgroupID`  | 否   | 集团 ID（租户上下文）                                        | -           |
| `mallID`    | 否   | 项目 ID（租户上下文）                                        | -           |

> 券类型：1=代金券、2=折扣券、3=兑换券、4=优惠券、5=停车券、7=入场券。

### 搜索条件（可选）

以下字段可经链接传入作为初始搜索条件，字段名与券模板列表筛选区一致：

| 参数              | 类型    | 说明                                                 | 示例      |
| ----------------- | ------- | ---------------------------------------------------- | --------- |
| `ruleNo`          | string  | 券模板编号                                           | `V202601` |
| `name`            | string  | 券名称                                               | `满减券`  |
| `type`            | number  | 券类型（单值；若同时传了 `types`，须落在限定集合内） | `1`       |
| `ruleStatus`      | number  | 券模板状态                                           | `1`       |
| `hasDraft`        | boolean | 是否存在草稿（`true`/`false`）                       | `true`    |
| `auditStatus`     | number  | 券审批状态                                           | `2`       |
| `isThirdVCode`    | boolean | 券码来源（`false`=内部券，`true`=三方券）            | `false`   |
| `isDonation`      | boolean | 转赠功能状态（`true`=允许转赠，`false`=不可转赠）    | `true`    |
| `tprName`         | string  | 三方名称                                             | `美团`    |
| `isStock`         | boolean | 是否只看可用库存；**默认 `true`**                    | `false`   |
| `createNodeType`  | number  | 创建主体类型                                         | `3`       |
| `createNodeID`    | number  | 创建主体 ID                                          | `4`       |
| `orgSendNodeID`   | number  | 券可发放方 ID                                        | `4`       |
| `orgVerifyNodeID` | number  | 券可核销方 ID                                        | `5`       |

> 布尔值传字符串 `true`/`false`；未传的字段使用页面默认值。`isStock` 不传默认 `true`（只看可用库存），显式传 `false` 可查看含无库存的全部。点"重置"会清空条件并将 `isStock` 复位为 `true`。

iframe URL 模板（`mp.midend.coupon` 的 `base` 为 `/a/mpv-coupon`）：

```
https://<主站域名>/a/mpv-coupon/couponIframe?isMutible=true&types=1,2,3&name=满减券&isStock=true&mgroupID=xx&mallID=xx
```

## 3. 接入流程

### 步骤 1：构造 iframe URL

按业务确定 `isMutible` 与 `types`，拼接 URL。

### 步骤 2：父页面监听 message 并解析

#### 场景 A：Vue 3 父组件（推荐）

```vue
<template>
  <el-button @click="visible = true">选择券</el-button>
  <iframe v-if="visible" :src="iframeSrc" class="coupon-iframe" />
</template>

<script setup lang="ts">
  import { computed, onBeforeUnmount, ref } from 'vue';

  const visible = ref(false);
  const iframeSrc = computed(() => {
    const base = 'https://xxx/a/mpv-coupon/couponIframe';
    const params = new URLSearchParams({
      isMutible: 'true',
      types: '1,2,3',
      name: '满减券',
      isStock: 'true',
      mgroupID: '1',
      mallID: '2',
    });
    return `${base}?${params.toString()}`;
  });

  interface CouponMessage {
    type: 'midend-couponmessage';
    operationType: 'confirm' | 'cancel';
    fromSource: string;
  }

  function onMessage(e: MessageEvent) {
    const data = e.data as CouponMessage | undefined;
    if (!data || data.type !== 'midend-couponmessage') return;
    if (data.operationType === 'confirm') {
      const selected = JSON.parse(data.fromSource); // 多选=数组，单选=对象
      console.log('已选券：', selected);
      // TODO: 业务处理 selected
    }
    visible.value = false; // confirm / cancel 都关闭 iframe
  }
  window.addEventListener('message', onMessage);
  onBeforeUnmount(() => window.removeEventListener('message', onMessage));
</script>

<style scoped>
  .coupon-iframe {
    position: fixed;
    inset: 0;
    width: 100vw;
    height: 100vh;
    border: 0;
    z-index: 9999;
  }
</style>
```

#### 场景 B：原生 JS / 其他框架

```js
// 1. 创建 iframe
const frame = document.createElement('iframe');
frame.src =
  'https://xxx/a/mpv-coupon/couponIframe?isMutible=true&types=1,2,3&name=满减券&isStock=true&mgroupID=1&mallID=2';
Object.assign(frame.style, {
  position: 'fixed',
  inset: '0',
  width: '100vw',
  height: '100vh',
  border: '0',
  zIndex: '9999',
});
document.body.appendChild(frame);

// 2. 监听回传
function onCouponMessage(e) {
  const data = e.data;
  if (!data || data.type !== 'midend-couponmessage') return;
  if (data.operationType === 'confirm') {
    const selected = JSON.parse(data.fromSource);
    console.log('已选券：', selected);
  }
  frame.remove();
  window.removeEventListener('message', onCouponMessage);
}
window.addEventListener('message', onCouponMessage);
```

## 4. 回传数据结构

### 消息体

| 字段            | 类型                     | 说明                         |
| --------------- | ------------------------ | ---------------------------- |
| `type`          | `'midend-couponmessage'` | 固定，用于过滤               |
| `operationType` | `'confirm' \| 'cancel'`  | 确定 / 取消                  |
| `fromSource`    | `string`                 | JSON 字符串，需 `JSON.parse` |

### `fromSource` 解析结果

| 模式                     | operationType=confirm      | operationType=cancel |
| ------------------------ | -------------------------- | -------------------- |
| 多选（`isMutible=true`） | `VoucherListItem[]` 数组   | `''`（空字符串）     |
| 单选                     | `VoucherListItem` 单个对象 | `''`（空字符串）     |

### 单条券字段速查

| 字段             | 类型      | 说明           |
| ---------------- | --------- | -------------- |
| `id`             | `number`  | 券模板 ID      |
| `ruleNo`         | `string`  | 券模板编号     |
| `name`           | `string`  | 券名称         |
| `type`           | `number`  | 券类型         |
| `ruleStatus`     | `number`  | 券模板状态     |
| `storeCount`     | `number?` | 总库存         |
| `storeOverCount` | `number?` | 可用库存       |
| `createNodeName` | `string?` | 创建主体名称   |
| `indateDesc`     | `string?` | 券码有效期描述 |

> 完整字段见 `mp.midend.coupon` 的 `src/types/couponTemplate.ts` 中 `VoucherListItem`。

## 5. 注意事项

1. **同域鉴权**：iframe 须与主站同根域，共享登录态，否则接口 401。
2. **`isMutible` 拼写**：参数名是 `isMutible`（非 multiple），值为字符串 `'true'` 才多选。
3. **取消也要处理**：点「取消」会发 `operationType: 'cancel'`，父页面需同样移除 iframe，不要只在 confirm 时收尾。
4. **页面即弹框**：iframe 加载后是一个常驻 `el-dialog`（无关闭按钮、无外层布局），只能通过 取消/确定 触发 postMessage，由父页面移除 iframe。
5. **`types` 限定**：传入后券类型下拉只展示这些类型，列表查询也只查这些类型（后端 `CardVoucher/V2/list` 的 `type` 支持逗号分隔）。
6. **只读选择器**：该页面已移除新增券、操作列、库存调整等管理能力；`isStock` 默认 `true`（只看可用库存），可经 URL 显式传 `false` 打开全部查看。
7. **搜索条件可经 URL 预设**：`ruleNo`/`name`/`type`/`ruleStatus`/`hasDraft`/`auditStatus`/`isThirdVCode`/`isDonation`/`tprName`/`isStock`/`createNodeType`/`createNodeID`/`orgSendNodeID`/`orgVerifyNodeID` 均可由链接传入作为初始筛选条件，字段名与券模板列表筛选区一致。

## 6. 接入检查清单

- [ ] iframe URL 已按业务设置 `isMutible` 与 `types`
- [ ] 如需预置筛选条件，已按字段名拼入 URL（`ruleNo`/`name`/`type`/.../`isStock` 等）
- [ ] 父页面已 `window.addEventListener('message', handler)` 并按 `type` 过滤
- [ ] confirm 与 cancel 两个分支都处理了 iframe 移除
- [ ] 组件卸载时（`onBeforeUnmount`）已 `removeEventListener`
- [ ] 已确认 iframe 与主站同根域（鉴权上下文）
- [ ] 解析 `fromSource` 时区分多选（数组）/单选（对象）
