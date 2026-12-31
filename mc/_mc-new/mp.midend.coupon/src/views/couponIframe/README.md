# 券选择器 iframe 调用示例

`/couponIframe` 是 `mp.midend.coupon` 对外提供的**选券页面**，供其他项目通过 `<iframe>` 加载，用户在弹框中选择券模板后，页面通过 `window.parent.postMessage` 把选中结果回传给父页面。

## 1. URL 参数

### 选择行为

| 参数        | 必填 | 说明                                                                     | 示例        |
| ----------- | ---- | ------------------------------------------------------------------------ | ----------- |
| `isMutible` | 否   | `true` 时表格多选；否则单选                                              | `true`      |
| `types`     | 否   | 限定券类型，逗号分隔字符串；不传则不限制。下拉仅展示、列表仅查询这些类型 | `1,2,3,4,5` |
| `mgroupID`  | 否   | 租户上下文（集团 ID），与主站登录态保持一致                              | -           |
| `mallID`    | 否   | 租户上下文（商场 ID）                                                    | -           |

> 券类型枚举：1=代金券、2=折扣券、3=兑换券、4=优惠券、5=停车券、7=入场券。

### 搜索条件（可选）

除 `isMutible` / `types` 外，下列字段也可通过链接传入作为**初始搜索条件**，字段名与券模板列表筛选区一致：

| 参数              | 类型    | 说明                                                      | 示例      |
| ----------------- | ------- | --------------------------------------------------------- | --------- |
| `ruleNo`          | string  | 券模板编号                                                | `V202601` |
| `name`            | string  | 券名称                                                    | `满减券`  |
| `type`            | number  | 券类型（单值；若同时传了 `types` 限定，须落在限定集合内） | `1`       |
| `ruleStatus`      | number  | 券模板状态                                                | `1`       |
| `hasDraft`        | boolean | 是否存在草稿（`true`/`false`）                            | `true`    |
| `auditStatus`     | number  | 券审批状态                                                | `2`       |
| `isThirdVCode`    | boolean | 券码来源（`false`=内部券，`true`=三方券）                 | `false`   |
| `isDonation`      | boolean | 转赠功能状态（`true`=允许转赠，`false`=不可转赠）         | `true`    |
| `tprName`         | string  | 三方名称                                                  | `美团`    |
| `isStock`         | boolean | 是否只看可用库存；**默认 `true`**（只看可用库存）         | `false`   |
| `createNodeType`  | number  | 创建主体类型                                              | `3`       |
| `createNodeID`    | number  | 创建主体 ID                                               | `4`       |
| `orgSendNodeID`   | number  | 券可发放方 ID                                             | `4`       |
| `orgVerifyNodeID` | number  | 券可核销方 ID                                             | `5`       |

> 布尔值传字符串 `true`/`false`（小写）；未传的字段使用页面默认值。`isStock` 不传时默认 `true`，以保留"仅支持查看可用库存"的定位；显式传 `false` 可查看全部（含无库存）。点"重置"按钮会把条件清空并将 `isStock` 复位为 `true`。

### iframe URL 模板

项目 `base` 路径为 `/a/mpv-coupon`（见 `vite.config.ts`），完整地址：

```
https://<主站域名>/a/mpv-coupon/couponIframe?isMutible=true&types=1,2,3&ruleNo=V202601&name=满减券&isStock=true&mgroupID=xx&mallID=xx
```

## 2. 回传数据结构

父页面监听 `message` 事件，按 `type` 过滤：

```ts
type CouponMessage = {
  type: 'midend-couponmessage';
  operationType: 'confirm' | 'cancel';
  fromSource: string; // JSON 字符串，需 JSON.parse
};
```

- `operationType: 'confirm'`：用户点击「确定」。
  - 多选（`isMutible=true`）：`JSON.parse(fromSource)` 为 **数组**。
  - 单选：`JSON.parse(fromSource)` 为 **单个对象**（或 `null`，但确定前已强制至少选一张）。
- `operationType: 'cancel'`：用户点击「取消」，`fromSource` 为空字符串，父页面可据此移除 iframe。

### 选中项字段（单条）

| 字段             | 类型      | 说明                                                         |
| ---------------- | --------- | ------------------------------------------------------------ |
| `id`             | `number`  | 券模板 ID                                                    |
| `ruleNo`         | `string`  | 券模板编号                                                   |
| `name`           | `string`  | 券名称                                                       |
| `type`           | `number`  | 券类型                                                       |
| `ruleStatus`     | `number`  | 券模板状态                                                   |
| `storeCount`     | `number?` | 总库存                                                       |
| `storeOverCount` | `number?` | 可用库存                                                     |
| `createNodeName` | `string?` | 创建主体名称                                                 |
| `indateDesc`     | `string?` | 券码有效期描述                                               |
| ...              | -         | 详见 `VoucherListItem` 类型（`src/types/couponTemplate.ts`） |

## 3. 父页面接入示例

### Vanilla JS

```html
<iframe
  id="couponFrame"
  src="https://xxx/a/mpv-coupon/couponIframe?isMutible=true&types=1,2,3&name=满减券&isStock=true&mgroupID=1&mallID=2"
  style="position:fixed;inset:0;width:100vw;height:100vh;border:0;z-index:9999"
></iframe>
<script>
  function onCouponMessage(e) {
    const data = e.data;
    if (!data || data.type !== 'midend-couponmessage') return;
    if (data.operationType === 'confirm') {
      const selected = JSON.parse(data.fromSource);
      console.log('已选券：', selected); // 多选为数组，单选为对象
    }
    // confirm / cancel 都移除 iframe
    document.getElementById('couponFrame').remove();
    window.removeEventListener('message', onCouponMessage);
  }
  window.addEventListener('message', onCouponMessage);
</script>
```

### Vue 3 父组件

```vue
<template>
  <el-button @click="visible = true">选择券</el-button>
  <iframe v-if="visible" :src="iframeSrc" class="coupon-iframe" />
</template>

<script setup lang="ts">
  import { computed, onBeforeUnmount, ref } from 'vue';

  const visible = ref(false);
  const iframeSrc = computed(
    () =>
      'https://xxx/a/mpv-coupon/couponIframe?isMutible=true&types=1,2,3&name=满减券&isStock=true&mgroupID=1&mallID=2'
  );

  function onMessage(e: MessageEvent) {
    const data = e.data;
    if (!data || data.type !== 'midend-couponmessage') return;
    if (data.operationType === 'confirm') {
      const selected = JSON.parse(data.fromSource);
      console.log('已选券：', selected);
    }
    visible.value = false; // confirm / cancel 都关闭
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

## 4. 注意事项

1. **同域鉴权上下文**：iframe 与主站需同域（共享 Cookie / 登录态），否则 `listVouchers` 接口会 401。
2. **`isMutible` 拼写**：参数名沿用 `isMutible`（非 multiple），值为字符串 `'true'` 时才多选。
3. **取消也会发消息**：点击「取消」会发一条 `operationType: 'cancel'`，父页面应同样处理（移除 iframe），不要只在 confirm 时收尾。
4. **页面始终是弹框**：iframe 加载后即为一个常驻 `el-dialog`，无关闭按钮，仅靠 取消/确定 触发 postMessage，由父页面移除 iframe。
5. **`types` 限定**：传入后券类型下拉只展示这些类型，且列表查询只查这些类型（后端 `CardVoucher/V2/list` 的 `type` 支持逗号分隔多类型）。
