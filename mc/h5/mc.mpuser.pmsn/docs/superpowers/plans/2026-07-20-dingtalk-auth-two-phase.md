# 钉钉免登两段式改造 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将钉钉免登改为两段式——钉钉内 `requestAuthCode` 拿 code 后用 `dd.openLink` 打开外部浏览器，外部浏览器从 URL 取 code+corpId 跳后端登录接口。

**Architecture:** 用 `navigator.userAgent` 是否含 `DingTalk` 同步分流：钉钉内走阶段一（dd.ready → requestAuthCode → openLink 打开「当前页 URL + code」），外部浏览器走阶段二（URL 取 code/corpId → window.location.href 跳后端）。两层各司其职：UA 决定走哪条路，阶段一内 `dd.ready` 确保 jsapi 就绪。

**Tech Stack:** Vue 2.6 + vue-cli 4 + dingtalk-jsapi ^3.2.8 + element-ui 2.13。

## Global Constraints

- 只改 `src/views/dingtalk/auth.vue` 一个文件；不动 router / permission / api。
- `clientId` 保持硬编码 `"dingfju0pcpjcuxyof6y"`。
- 路由路径 `/dingtalauth`（含历史 typo）不在本次范围，保持不动。
- 后端登录接口 URL 保持 `/api/passport/app/authcheck/senghuodingding?code=...&corpId=...`。
- **本项目无测试运行器**（无 Jest/Vitest/Mocha、无 `tests/` 目录、`dingtalk-jsapi` 未安装到 node_modules），且目标行为依赖真实钉钉客户端。因此验证方式为**手动**（与本项目一贯做法一致，见近期 `fix:` 提交），不引入测试框架。
- **Git 提交策略**：未经用户明确指示不得自动 `git commit`/`git push`。提交步骤须先展示 diff 与拟用 commit message，等用户回复 "commit" 或 "go ahead" 后再执行。

## File Structure

- Modify: `src/views/dingtalk/auth.vue`（仅 `<script>` 块整体替换；`<template>`、`<style>` 不变）
  - 新增方法：`isDingTalkEnv()`、`login()`（分流）、`loginInDingTalk()`（阶段一）、`loginInExternalBrowser()`（阶段二）、`appendCodeToUrl(href, code)`、`fail(message)`（DRY 错误处理）。
  - 移除方法：旧 `realLogin(code, corpId)`（其逻辑并入 `loginInExternalBrowser`）。
  - 保留方法：`mounted`、`retry`、`data`。

---

## Task 1: 重写 auth.vue 的 `<script>` 为两段式

**Files:**
- Modify: `src/views/dingtalk/auth.vue`（`<script>` 块，当前第 18-101 行）

**Interfaces:**
- Consumes: `dingtalk-jsapi`（`dd.ready` / `dd.error` / `dd.requestAuthCode` / `dd.openLink`）、`window.location`。
- Produces: 无对外接口（页面组件内部方法）。

- [ ] **Step 1: 用以下内容整体替换 `<script>` 块（从 `import * as dd` 到 `</script>` 前的 `};`）**

```js
import * as dd from "dingtalk-jsapi";

const CLIENT_ID = "dingfju0pcpjcuxyof6y";

export default {
  name: "SimpleDingTalkAuth",
  data() {
    return {
      loading: true,
      error: null,
    };
  },
  mounted() {
    // 延迟执行，确保页面完全加载
    this.$nextTick(() => {
      this.login();
    });
  },
  methods: {
    // 是否在钉钉客户端内（钉钉 webview 的 UA 一定包含 DingTalk）
    isDingTalkEnv() {
      return /DingTalk/i.test(navigator.userAgent);
    },

    async login() {
      if (this.isDingTalkEnv()) {
        await this.loginInDingTalk();
      } else {
        await this.loginInExternalBrowser();
      }
    },

    // 阶段一：钉钉 webview 内，拿 code 后用 openLink 打开外部浏览器
    async loginInDingTalk() {
      try {
        const corpId = new URLSearchParams(window.location.search).get("corpid");
        if (!corpId) {
          this.fail("缺少企业ID(corpId)");
          return;
        }

        // 等待钉钉 jsapi 就绪 - 添加 try-catch 避免初始化报错
        await new Promise((resolve, reject) => {
          try {
            dd.ready(() => resolve());
            dd.error((err) => {
              console.error("钉钉初始化失败:", err);
              reject(new Error("钉钉初始化失败，请确保在钉钉环境中打开"));
            });
          } catch (e) {
            console.error("钉钉API异常:", e);
            reject(new Error("钉钉API初始化异常，请确保在钉钉环境中打开"));
          }
        });

        // 获取授权码
        const code = await new Promise((resolve, reject) => {
          dd.requestAuthCode({
            corpId: corpId,
            clientId: CLIENT_ID,
            onSuccess: (res) => resolve(res.code),
            onFail: () => reject(new Error("获取授权码失败")),
          });
        });

        // 用当前页 URL + code 打开外部浏览器（corpId 已在 URL 中，自动保留）
        const openUrl = this.appendCodeToUrl(window.location.href, code);
        dd.openLink({
          url: openUrl,
          success: () => {
            // 页面即将被外部浏览器接管，保持 loading 态
          },
          fail: () => {
            this.fail("打开外部浏览器失败");
          },
          complete: () => {},
        });
      } catch (error) {
        this.fail(error.message);
      }
    },

    // 阶段二：外部浏览器，从 URL 取 code+corpId 跳后端登录接口
    loginInExternalBrowser() {
      const urlParams = new URLSearchParams(window.location.search);
      const code = urlParams.get("code");
      const corpId = urlParams.get("corpid");

      if (!code) {
        this.fail("缺少授权码(code)");
        return;
      }
      if (!corpId) {
        this.fail("缺少企业ID(corpId)");
        return;
      }

      const apiUrl = `/api/passport/app/authcheck/senghuodingding?code=${encodeURIComponent(
        code
      )}&corpId=${encodeURIComponent(corpId)}`;
      console.log("调用后端接口:", apiUrl);
      window.location.href = apiUrl;
    },

    // 在当前 URL 上追加 code 参数（保留原有 query，重复则覆盖）
    appendCodeToUrl(href, code) {
      const url = new URL(href);
      url.searchParams.set("code", code);
      return url.toString();
    },

    fail(message) {
      this.error = message;
      this.loading = false;
    },

    retry() {
      this.loading = true;
      this.error = null;
      // 延迟重试，避免重复快速点击
      setTimeout(() => {
        this.login();
      }, 500);
    },
  },
};
```

- [ ] **Step 2: 确认 `<template>` 与 `<style>` 未被改动**

`<template>`（第 1-16 行）和 `<style scoped>`（第 103 行起）保持原样，不动。

- [ ] **Step 3: lint 校验**

Run: `npm run lint`
Expected: 无与 `src/views/dingtalk/auth.vue` 相关的 error。（若 eslint 报 `dd.openLink` / `URL` 未定义之类，属于全局配置问题，不在本任务范围；关注本文件自身的语法/风格错误。）

- [ ] **Step 4: 展示 diff，等用户确认提交**

Run: `git --no-pager diff src/views/dingtalk/auth.vue`
展示完整 diff，附拟用 commit message：

```
feat: 钉钉免登改为两段式（钉钉内 openLink 打开外部浏览器登录）

- UA 检测 /DingTalk/i 同步分流：钉钉内走 requestAuthCode + openLink，
  外部浏览器走 URL 取 code + 跳后端登录接口
- 阶段一 dd.ready 确保 jsapi 就绪，openLink 用「当前页 URL + code」打开外部浏览器
- 阶段二从 URL 取 code/corpId，encodeURIComponent 后跳 /api/passport/.../senghuodingding
- 新增 fail() 统一错误处理；移除旧 realLogin

Co-Authored-By: Claude <noreply@anthropic.com>
```

等用户回复 "commit" 或 "go ahead" 后再执行 `git add src/views/dingtalk/auth.vue && git commit`。**未经用户确认不得提交。**

---

## Task 2: 手动端到端验证

**Files:**
- 无文件改动；在真实钉钉客户端 + 外部浏览器中验证。

**前置：** 本地起 dev（`npm run dev`，dev server `http://f.mp-t.mallcoo.cn:8081`，`/api` 已代理到 `VUE_APP_ROOT`）或部署到测试环境。需真实钉钉客户端（手机/PC）。

- [ ] **Step 1: 阶段一——钉钉内访问有 corpId 的页面**

在钉钉客户端内打开 `https://<host>/a/pmsn/dingtalauth?corpid=dingxxx`（替换为真实 corpId 与 host）。
Expected：页面保持 loading；钉钉弹出/执行 `requestAuthCode`；拿到 code 后触发 `dd.openLink`，**外部系统浏览器**打开 `.../dingtalauth?corpid=dingxxx&code=<授权码>`。
观察：外部浏览器地址栏 URL 含 `code`，且 UA 不含 DingTalk。

- [ ] **Step 2: 阶段二——外部浏览器访问带 code 的页面**

在外部浏览器（上一步 openLink 打开的，或手动粘 URL）访问 `https://<host>/a/pmsn/dingtalauth?corpid=dingxxx&code=abc`。
Expected：页面跳转到 `/api/passport/app/authcheck/senghuodingding?code=abc&corpId=dingxxx`，由后端完成登录（写 cookie / 重定向）。

- [ ] **Step 3: 阶段二缺 code——显示「缺少授权码(code)」+ 重试**

外部浏览器访问 `https://<host>/a/pmsn/dingtalauth?corpid=dingxxx`（不带 code）。
Expected：显示错误文案「缺少授权码(code)」与重试按钮；点击重试重新进入 `login()`。

- [ ] **Step 4: 阶段一缺 corpId——显示「缺少企业ID(corpId)」+ 重试**

钉钉内访问 `https://<host>/a/pmsn/dingtalauth`（不带 corpid）。
Expected：显示错误文案「缺少企业ID(corpId)」与重试按钮。

- [ ] **Step 5: 失败路径——requestAuthCode / openLink 失败**

如可构造（例如 corpId 非法导致 `requestAuthCode` onFail，或 openLink fail）：
Expected：分别显示「获取授权码失败」或「打开外部浏览器失败」+ 重试按钮。

- [ ] **Step 6: 验证通过后汇报**

向用户汇报 5 个场景结果。若全部通过，本次改造完成；若有场景失败，回到 Task 1 修正。

---

## Self-Review

**1. Spec coverage：**
- UA 分流 → Task 1 `isDingTalkEnv` + `login`。✓
- 阶段一（corpId 校验 / dd.ready / requestAuthCode / openLink 当前页 URL+code / fail 保持 loading）→ Task 1 `loginInDingTalk` + `appendCodeToUrl`。✓
- 阶段二（code/corpId 校验 / window.location.href 跳后端 / encodeURIComponent）→ Task 1 `loginInExternalBrowser`。✓
- 错误处理表 6 条 → `fail()` 各调用点 + Task 2 Step 3/4/5 验证。✓
- retry / 模板 / clientId / 路由 typo 不动 → Global Constraints + Task 1 Step 2。✓
- 测试要点 5 条 → Task 2 Step 1-5。✓

**2. Placeholder scan：** 无 TBD/TODO；所有代码步骤含完整代码；命令含 expected。✓

**3. Type/命名一致性：** `isDingTalkEnv`、`loginInDingTalk`、`loginInExternalBrowser`、`appendCodeToUrl`、`fail` 在定义与调用处一致；`CLIENT_ID` 常量定义后用于 requestAuthCode。✓
