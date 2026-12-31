# mpSend 全量命名对齐设计

## 目标

将后台发券域从残留的 `batch-issue` / `BatchIssue*` 命名，全量对齐到已有页面目录 `mpSend`：API 目录、类型、导出函数、路由 name、CSS、常量与测试一并改名。

## 不做

- 不改后端 HTTP 路径与请求/响应字段名（如 `/api/mpv-coupon/MPPutInCoupon/...`、`MPPICRID`、`PutInInfoList`）。
- 不改页面 URL path：保持 `/mpSend/List`、`/mpSend/Detail`。
- 不保留旧名 re-export / 兼容别名。
- 不改 `docs/knowledge/mp-send/` 业务 PRD 内容（领域知识目录已是 `mp-send`）。
- 不自动 git commit。

## 变更范围

### 目录与文件

| 旧                         | 新                    |
| -------------------------- | --------------------- |
| `src/apis/batch-issue/`    | `src/apis/mpSend/`    |
| `src/types/batch-issue.ts` | `src/types/mpSend.ts` |
| `src/views/mpSend/`        | 保持不变              |

### 路由

| 项                                  | 旧                               | 新             |
| ----------------------------------- | -------------------------------- | -------------- |
| `definePage` / `defineOptions` name | `BatchIssueList`                 | `MpSendList`   |
| `definePage` / `defineOptions` name | `BatchIssueDetail`               | `MpSendDetail` |
| path                                | `/mpSend/List`、`/mpSend/Detail` | 不变           |

`typed-router.d.ts` 随构建/开发自动再生。

### 类型（`BatchIssue*` → `MpSend*`）

- `BatchIssueListParams` → `MpSendListParams`
- `BatchIssueTask` → `MpSendTask`
- `BatchIssueListResult` → `MpSendListResult`
- `BatchIssueCoupon` → `MpSendCoupon`
- `BatchIssueRecipient` → `MpSendRecipient`
- `ImportBatchIssueRecipientsParams` → `ImportMpSendRecipientsParams`
- `ImportedBatchIssueRecipient` → `ImportedMpSendRecipient`
- `SaveBatchIssueParams` → `SaveMpSendParams`
- `BatchIssueRule` → `MpSendRule`
- `BatchIssueDetailParams` → `MpSendDetailParams`
- `BatchIssueDetail` → `MpSendDetail`
- `BatchIssueDetailResult` → `MpSendDetailResult`
- `ExportBatchIssueParams` → `ExportMpSendParams`

### API 函数

- `listBatchIssues` → `listMpSends`
- `saveBatchIssue` → `saveMpSend`
- `importBatchIssueRecipients` → `importMpSendRecipients`
- `removeBatchIssueCoupon` → `removeMpSendCoupon`
- `joinBatchIssueQueue` → `joinMpSendQueue`
- `getBatchIssueRule` → `getMpSendRule`
- `getBatchIssueCouponCount` → `getMpSendCouponCount`
- `listBatchIssueDetails` → `listMpSendDetails`
- `exportBatchIssueDetails` → `exportMpSendDetails`
- `removeBatchIssueRecipient` → `removeMpSendRecipient`
- `removeAllBatchIssueRecipients` → `removeAllMpSendRecipients`
- `removeBatchIssuePutInCoupon` → `removeMpSendPutInCoupon`
- `getCouponRuleState` 保持不变（无 BatchIssue 前缀）

### 页面常量（`constants.ts`）

- `BATCH_ISSUE_STATE` → `MP_SEND_STATE`
- `BATCH_ISSUE_STATE_MAP` → `MP_SEND_STATE_MAP`
- `BATCH_ISSUE_STATE_OPTIONS` → `MP_SEND_STATE_OPTIONS`
- `BATCH_ISSUE_DETAIL_STATES` → `MP_SEND_DETAIL_STATES`
- `canShowIssueDetail` → `canShowMpSendDetail`

### CSS

- `.batch-issue-list` → `.mp-send-list`
- `.batch-issue-detail` → `.mp-send-detail`

### 引用更新

- `src/views/mpSend/List.vue`、`Detail.vue`
- `src/views/mpSend/__tests__/*`
- `src/apis/mpSend/__tests__/index.spec.ts`
- AutoImport 生成物（`src/types/auto-imports.d.ts`、`.eslintrc-auto-import.json`）随 `pnpm build` / `pnpm dev` 再生

## 验证

- `pnpm test -- src/apis/mpSend src/views/mpSend`
- `pnpm typecheck`
- 仓库内业务代码无 `batch-issue` / `BatchIssue` / `BATCH_ISSUE` 残留（历史 `docs/superpowers/` 叙述可保留）

## 与既有设计关系

`2026-07-28-mp-send-route-design.md` 曾约定「保留 batch-issue API/类型」。本文档取代该约定中的 API/类型保留策略；页面 path 已完成的 `/mpSend/*` 部分继续有效。
