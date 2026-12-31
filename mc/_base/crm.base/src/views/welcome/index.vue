<!--
 * @Author: phil
 * @Date: 2026-01-21 13:58:07
-->
<template>
  <div class="welcome-container">
    <!-- Hero -->
    <div class="hero">
      <div class="hero-bg"></div>
      <div class="hero-content">
        <div class="hero-badge">CRM Base · v1.0</div>
        <h1>欢迎使用 CRM Base 系统</h1>
        <p class="subtitle">基于 Vue 3 + Element Plus 的模块联邦基座项目，提供统一的组件库与开发规范</p>
        <div class="hero-stats">
          <div class="stat-item">
            <div class="stat-num">8+</div>
            <div class="stat-label">核心组件</div>
          </div>
          <div class="stat-divider"></div>
          <div class="stat-item">
            <div class="stat-num">14</div>
            <div class="stat-label">联邦模块</div>
          </div>
          <div class="stat-divider"></div>
          <div class="stat-item">
            <div class="stat-num">3.5+</div>
            <div class="stat-label">Vue 版本</div>
          </div>
        </div>
      </div>
    </div>

    <div class="content-wrap">
      <!-- skill 提示 -->
      <el-alert
        class="skill-hint"
        type="warning"
        :closable="false"
        show-icon
      >
        <template #title>
          当前模块联邦（MF）均已提供对应 <strong>skill</strong>，本页面仅作大致了解；实际接入请使用 <code>teamStudio</code> 拉取相应 skill 完成模块联邦配置与组件引入，不要直接复制本页代码。
        </template>
      </el-alert>

      <!-- 快速导航 -->
      <section class="section">
        <div class="section-head">
          <h2>快速导航</h2>
          <p class="section-desc">点击下方卡片快速跳转到对应组件演示，与左侧菜单保持一致</p>
        </div>
        <div
          v-for="group in featureGroups"
          :key="group.title"
          class="feature-group"
        >
          <div class="feature-group-title">{{ group.title }}</div>
          <div class="feature-grid">
            <div
              v-for="item in group.items"
              :key="item.key"
              class="feature-card"
              @click="goTo(item.path)"
            >
              <div class="feature-icon" :style="{ background: item.color }">
                <el-icon size="20"><component :is="item.icon" /></el-icon>
              </div>
              <div class="feature-info">
                <h3>{{ item.title }}</h3>
                <p>{{ item.desc }}</p>
              </div>
              <el-icon class="feature-arrow"><ArrowRight /></el-icon>
            </div>
          </div>
        </div>
      </section>

      <!-- 双栏：项目特性 + 快速开始 -->
      <section class="dual-section">
        <div class="panel">
          <div class="panel-head">
            <el-icon><Star /></el-icon>
            <h3>项目特性</h3>
          </div>
          <ul class="feature-list">
            <li>
              <span class="dot dot-green"></span>
              <span class="feature-name">Vue 3.5+</span>
              <span class="feature-meta">Composition API</span>
            </li>
            <li>
              <span class="dot dot-blue"></span>
              <span class="feature-name">@phil/vite-plugin-federation</span>
              <span class="feature-meta">模块联邦</span>
            </li>
            <li>
              <span class="dot dot-cyan"></span>
              <span class="feature-name">Element Plus 2.11+</span>
              <span class="feature-meta">UI 组件库</span>
            </li>
            <li>
              <span class="dot dot-purple"></span>
              <span class="feature-name">Vite 4.5+</span>
              <span class="feature-meta">构建工具</span>
            </li>
            <li>
              <span class="dot dot-orange"></span>
              <span class="feature-name">TypeScript</span>
              <span class="feature-meta">类型支持</span>
            </li>
            <li>
              <span class="dot dot-red"></span>
              <span class="feature-name">Less / Sass</span>
              <span class="feature-meta">样式预处理</span>
            </li>
          </ul>
        </div>

        <div class="panel">
          <div class="panel-head">
            <el-icon><Cpu /></el-icon>
            <h3>快速开始</h3>
          </div>
          <div class="terminal">
            <div class="terminal-head">
              <div class="term-dot dot-red"></div>
              <div class="term-dot dot-yellow"></div>
              <div class="term-dot dot-green"></div>
              <span class="term-title">bash</span>
            </div>
            <pre class="terminal-body"><code><span class="cmd-comment"># 安装依赖</span>
<span class="cmd-prompt">$</span> npm install

<span class="cmd-comment"># 启动开发服务器</span>
<span class="cmd-prompt">$</span> npm run dev

<span class="cmd-comment"># 构建项目</span>
<span class="cmd-prompt">$</span> npm run build

<span class="cmd-comment"># 预览构建结果</span>
<span class="cmd-prompt">$</span> npm run preview</code></pre>
          </div>
        </div>
      </section>

      <!-- 快捷创建模板（pmc） -->
      <section class="section" style="margin-top: 20px;">
        <div class="section-head">
          <h2>快捷创建模板</h2>
          <p class="section-desc">通过 <code>pnpm create pmc</code> 一行命令即可生成元数据 CRM 模板与 mp 模板，免去手动拷贝 <code>vite.config.ts</code>、模块联邦、tsconfig、eslint 等样板代码。</p>
          <el-alert
            class="pmc-hint"
            type="success"
            :closable="false"
            show-icon
          >
            <template #title>
              模板已预置 <code>@phil/vite-plugin-federation</code>、Element Plus、Axios、Vue Router 等依赖，并自动复用本仓库的代码规范。
            </template>
          </el-alert>
        </div>

        <div class="pmc-block">
          <!-- 左：使用方式 -->
          <div class="pmc-card">
            <div class="pmc-card-head">
              <el-icon><Promotion /></el-icon>
              <h3>使用方式</h3>
            </div>
            <p class="pmc-card-desc">在任意目录下执行以下命令，按提示选择模板类型即可：</p>
            <div class="terminal terminal-mini">
              <div class="terminal-head">
                <div class="term-dot dot-red"></div>
                <div class="term-dot dot-yellow"></div>
                <div class="term-dot dot-green"></div>
                <span class="term-title">bash</span>
              </div>
              <pre class="terminal-body"><code><span class="cmd-comment"># 创建元数据 CRM 模板（基于本仓库 crm.base）</span>
<span class="cmd-prompt">$</span> pnpm create pmc -t crm

<span class="cmd-comment"># 创建 mp（小程序）模板（轻量化，不含组织架构）</span>
<span class="cmd-prompt">$</span> pnpm create pmc -t mp</code></pre>
            </div>
            <p class="pmc-card-desc" style="margin-top: 12px;">执行后将生成完整的可运行工程，包含：</p>
            <ul class="pmc-feature-list">
              <li>
                <span class="dot dot-blue"></span>
                <span class="feature-name">Vue 3 + TypeScript + Vite 基础结构</span>
              </li>
              <li>
                <span class="dot dot-green"></span>
                <span class="feature-name">已配置好的 Module Federation（exposes / remotes）</span>
              </li>
              <li>
                <span class="dot dot-cyan"></span>
                <span class="feature-name">统一 tsconfig / eslint / prettier 规范</span>
              </li>
              <li>
                <span class="dot dot-purple"></span>
                <span class="feature-name">Element Plus、Axios、Vue Router 等常用依赖</span>
              </li>
              <li>
                <span class="dot dot-orange"></span>
                <span class="feature-name">远程模块调试用的 mock 数据</span>
              </li>
            </ul>
          </div>

          <!-- 右：后续命令 + 模板差异 -->
          <div class="pmc-card">
            <div class="pmc-card-head">
              <el-icon><Cpu /></el-icon>
              <h3>创建后常用命令</h3>
            </div>
            <div class="terminal terminal-mini">
              <div class="terminal-head">
                <div class="term-dot dot-red"></div>
                <div class="term-dot dot-yellow"></div>
                <div class="term-dot dot-green"></div>
                <span class="term-title">bash</span>
              </div>
              <pre class="terminal-body"><code><span class="cmd-comment"># 安装依赖</span>
<span class="cmd-prompt">$</span> pnpm install

<span class="cmd-comment"># 启动开发服务器</span>
<span class="cmd-prompt">$</span> pnpm dev

<span class="cmd-comment"># 构建生产包</span>
<span class="cmd-prompt">$</span> pnpm build

<span class="cmd-comment"># 以远程模块方式打包（生成 exposes JS）</span>
<span class="cmd-prompt">$</span> pnpm start</code></pre>
            </div>

            <div class="pmc-diff">
              <div class="pmc-diff-item">
                <div class="pmc-diff-tag tag-crm">crm</div>
                <div class="pmc-diff-info">
                  <div class="pmc-diff-title">元数据 CRM 模板</div>
                  <div class="pmc-diff-desc">基于本仓库 crm.base，面向元数据 CRM 业务，默认包含组织架构、项目组、商户等接口封装。</div>
                </div>
              </div>
              <div class="pmc-diff-item">
                <div class="pmc-diff-tag tag-mp">mp</div>
                <div class="pmc-diff-info">
                  <div class="pmc-diff-title">小程序模板</div>
                  <div class="pmc-diff-desc">面向小程序 / H5 端，更轻量，不包含组织架构相关模块，按需引入业务组件即可。</div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- 模块联邦接入 -->
      <section class="section">
        <div class="section-head">
          <h2>模块联邦接入</h2>
          <p class="section-desc">在子应用中接入 crm-base 暴露的组件、工具与枚举。使用 pmc 脚手架创建的模板已自动集成，可忽略以下步骤</p>
          <el-alert
            class="mf-hint"
            type="success"
            :closable="false"
            show-icon
          >
            <template #title>
              使用 <code>pmc</code> 脚手架创建的模板已自动集成模块联邦配置，以下步骤可跳过。
            </template>
          </el-alert>
        </div>

        <div class="mf-steps">
          <div class="mf-step">
            <div class="mf-step-num">1</div>
            <div class="mf-step-body">
              <h4>安装插件</h4>
              <p class="mf-step-desc">在子应用安装模块联邦插件</p>
              <div class="terminal terminal-mini">
                <div class="terminal-head">
                  <div class="term-dot dot-red"></div>
                  <div class="term-dot dot-yellow"></div>
                  <div class="term-dot dot-green"></div>
                  <span class="term-title">bash</span>
                </div>
                <pre class="terminal-body"><code><span class="cmd-prompt">$</span> pnpm add @phil/vite-plugin-federation</code></pre>
              </div>
            </div>
          </div>

          <div class="mf-step">
            <div class="mf-step-num">2</div>
            <div class="mf-step-body">
              <h4>配置 remotes</h4>
              <p class="mf-step-desc">在 <code>vite.config.ts</code> 中声明 crm-base 为远程模块，并共享 vue / element-plus / vue-router 单例</p>
              <div class="terminal terminal-mini">
                <div class="terminal-head">
                  <div class="term-dot dot-red"></div>
                  <div class="term-dot dot-yellow"></div>
                  <div class="term-dot dot-green"></div>
                  <span class="term-title">vite.config.ts</span>
                </div>
                <pre class="terminal-body"><code><span class="cmd-keyword">import</span> federation <span class="cmd-keyword">from</span> <span class="cmd-string">'@phil/vite-plugin-federation'</span>;

<span class="cmd-keyword">export default</span> defineConfig({
  plugins: [
    federation({
      name: <span class="cmd-string">'child-app'</span>,
      remotes: {
        <span class="cmd-string">'crm-base'</span>: <span class="cmd-string">'https://host/a/base/remoteEntry.js'</span>,
      },
      shared: {
        vue:            { singleton: <span class="cmd-bool">true</span> },
        <span class="cmd-string">'element-plus'</span>: { singleton: <span class="cmd-bool">true</span> },
        <span class="cmd-string">'vue-router'</span>:   { singleton: <span class="cmd-bool">true</span> },
      },
    }),
  ],
});</code></pre>
              </div>
            </div>
          </div>

          <div class="mf-step">
            <div class="mf-step-num">3</div>
            <div class="mf-step-body">
              <h4>引入远程模块</h4>
              <p class="mf-step-desc">在业务代码中按需引入组件、工具方法与枚举</p>
              <div class="terminal terminal-mini">
                <div class="terminal-head">
                  <div class="term-dot dot-red"></div>
                  <div class="term-dot dot-yellow"></div>
                  <div class="term-dot dot-green"></div>
                  <span class="term-title">example.vue</span>
                </div>
                <pre class="terminal-body"><code><span class="cmd-comment">// 组件</span>
<span class="cmd-keyword">import</span> JDTable  <span class="cmd-keyword">from</span> <span class="cmd-string">'crm-base/JDTable'</span>;
<span class="cmd-keyword">import</span> JDForm   <span class="cmd-keyword">from</span> <span class="cmd-string">'crm-base/JDForm'</span>;
<span class="cmd-keyword">import</span> JDButton <span class="cmd-keyword">from</span> <span class="cmd-string">'crm-base/JDButton'</span>;

<span class="cmd-comment">// 工具方法 / 枚举</span>
<span class="cmd-keyword">import</span> { copyText, deepClone } <span class="cmd-keyword">from</span> <span class="cmd-string">'crm-base/JDUtils'</span>;
<span class="cmd-keyword">import</span> { CouponType, CouponTypeOptions } <span class="cmd-keyword">from</span> <span class="cmd-string">'crm-base/JDEnums'</span>;</code></pre>
              </div>
            </div>
          </div>

          <div class="mf-step">
            <div class="mf-step-num">4</div>
            <div class="mf-step-body">
              <h4>异步引入（推荐）</h4>
              <p class="mf-step-desc">使用 <code>defineAsyncComponent</code> 按需加载远程组件，避免首屏阻塞</p>
              <div class="terminal terminal-mini">
                <div class="terminal-head">
                  <div class="term-dot dot-red"></div>
                  <div class="term-dot dot-yellow"></div>
                  <div class="term-dot dot-green"></div>
                  <span class="term-title">example.vue</span>
                </div>
                <pre class="terminal-body"><code><span class="cmd-keyword">import</span> { defineAsyncComponent } <span class="cmd-keyword">from</span> <span class="cmd-string">'vue'</span>;

<span class="cmd-keyword">const</span> JDTable = defineAsyncComponent(
  () =&gt; <span class="cmd-keyword">import</span>(<span class="cmd-string">'crm-base/JDTable'</span>)
);</code></pre>
              </div>
            </div>
          </div>
        </div>

        <div class="mf-modules">
          <div class="panel-head">
            <el-icon><Connection /></el-icon>
            <h3>已暴露的联邦模块</h3>
          </div>
          <div class="mf-modules-grid">
            <div
              v-for="m in federatedModules"
              :key="m.path"
              class="mf-module-tag"
              :class="{ 'is-disabled': m.disabled }"
            >
              <span class="mf-module-path">{{ m.path }}</span>
              <span class="mf-module-desc">{{ m.desc }}</span>
              <el-tag
                v-if="m.disabled"
                size="small"
                type="info"
                effect="plain"
                class="mf-module-badge"
              >
                暂不启用
              </el-tag>
            </div>
          </div>
        </div>
      </section>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import {
  HomeFilled,
  Menu as MenuIcon,
  FolderOpened,
  ArrowRight,
  Star,
  Cpu,
  Connection,
  Collection,
  Box,
  Picture,
  Edit,
  Promotion,
  Tools,
} from '@element-plus/icons-vue';

const router = useRouter();

const featureGroups = [
  {
    title: '开始',
    items: [
      { key: 'welcome', title: 'Welcome 欢迎', desc: '项目总览与模块联邦接入指引', path: '/demo', icon: HomeFilled, color: '#409eff' },
    ],
  },
  {
    title: '基础组件',
    items: [
      { key: 'menu', title: 'JDMenu 导航菜单', desc: '权限可配置的侧边导航菜单', path: '/demo/menu', icon: MenuIcon, color: '#909399' },
    ],
  },
  {
    title: '工具',
    items: [
      { key: 'http', title: 'JDHttp 请求库', desc: 'Axios 封装·拦截器·重试·取消', path: '/demo/http', icon: Connection, color: '#409eff' },
      { key: 'enum', title: 'JDEnums 业务枚举', desc: '统一管理枚举值与中文标签', path: '/demo/enum', icon: Collection, color: '#722ed1' },
      { key: 'utils', title: 'JDUtils 工具方法', desc: '防抖节流·深拷贝·剪贴板等', path: '/demo/utils', icon: Box, color: '#e6a23c' },
    ],
  },
  {
    title: '业务组件',
    items: [
      { key: 'organization', title: 'JDProjectSelector 组织架构', desc: '项目/项目组/组织架构选择器', path: '/demo/organization', icon: FolderOpened, color: '#13c2c2' },
      { key: 'cropper', title: 'JDCropper 图片裁剪', desc: '图片选择/裁剪/上传一体化', path: '/demo/cropper', icon: Picture, color: '#f56c6c' },
      { key: 'richtext', title: 'JDRichText 富文本', desc: '基于 xhEditor 的可视化编辑器', path: '/demo/richtext', icon: Edit, color: '#67c23a' },
    ],
  },
  {
    title: '前端专属工具',
    items: [
      { key: 'auto-publish', title: '自动发布 Auto Publish', desc: '批量获取项目分支与config，一键自动发布', path: '/frontend-tools/auto-publish', icon: Tools, color: '#67c23a' },
    ],
  },
];

const federatedModules = [
  { path: 'crm-base/JDHttp', desc: 'HTTP 请求封装' },
  { path: 'crm-base/JDTable', desc: '表格组件', disabled: true },
  { path: 'crm-base/JDForm', desc: '表单组件', disabled: true },
  { path: 'crm-base/JDButton', desc: '按钮组件', disabled: true },
  { path: 'crm-base/JDModal', desc: '模态框组件', disabled: true },
  { path: 'crm-base/JDPage', desc: '页面布局组件', disabled: true },
  { path: 'crm-base/JDMenu', desc: '导航菜单组件' },
  { path: 'crm-base/JDHooks', desc: '组合式 Hooks', disabled: true },
  { path: 'crm-base/MpLayout', desc: '整体布局组件', disabled: true },
  { path: 'crm-base/JDUtils', desc: '工具方法集' },
  { path: 'crm-base/JDRichText', desc: '富文本组件' },
  { path: 'crm-base/JDCropper', desc: '图片裁剪组件' },
  { path: 'crm-base/JDEnums', desc: '枚举定义' },
  { path: 'crm-base/JDProjectSelector', desc: '项目选择器组件' },
];

const goTo = (path: string) => {
  router.push(path);
};
</script>

<style scoped lang="less">
.welcome-container {
  min-height: 100vh;
  background: #f0f2f5;
}

/* ===== Hero ===== */
.hero {
  position: relative;
  padding: 64px 40px 56px;
  overflow: hidden;
  background: linear-gradient(135deg, #1d2b64 0%, #2a5298 60%, #409eff 100%);
  color: #fff;

  .hero-bg {
    position: absolute;
    inset: 0;
    background-image:
      radial-gradient(circle at 20% 30%, rgba(255, 255, 255, 0.08) 0%, transparent 40%),
      radial-gradient(circle at 80% 70%, rgba(255, 255, 255, 0.06) 0%, transparent 40%);
    pointer-events: none;
  }

  .hero-content {
    position: relative;
    max-width: 1100px;
    margin: 0 auto;
    text-align: center;
  }

  .hero-badge {
    display: inline-block;
    padding: 4px 12px;
    background: rgba(255, 255, 255, 0.15);
    backdrop-filter: blur(4px);
    border: 1px solid rgba(255, 255, 255, 0.2);
    border-radius: 12px;
    font-size: 12px;
    letter-spacing: 0.5px;
    margin-bottom: 16px;
  }

  h1 {
    font-size: 36px;
    font-weight: 700;
    margin: 0 0 12px;
    line-height: 1.2;
    letter-spacing: 0.5px;
  }

  .subtitle {
    font-size: 15px;
    color: rgba(255, 255, 255, 0.85);
    margin: 0 auto 28px;
    max-width: 640px;
    line-height: 1.6;
  }

  .hero-stats {
    display: inline-flex;
    align-items: center;
    gap: 24px;
    padding: 16px 28px;
    background: rgba(255, 255, 255, 0.1);
    backdrop-filter: blur(8px);
    border: 1px solid rgba(255, 255, 255, 0.15);
    border-radius: 12px;
  }

  .stat-item {
    text-align: center;

    .stat-num {
      font-size: 22px;
      font-weight: 700;
      line-height: 1.2;
    }

    .stat-label {
      font-size: 11px;
      color: rgba(255, 255, 255, 0.7);
      margin-top: 2px;
      letter-spacing: 0.5px;
    }
  }

  .stat-divider {
    width: 1px;
    height: 28px;
    background: rgba(255, 255, 255, 0.2);
  }
}

/* ===== Content ===== */
.content-wrap {
  max-width: 1100px;
  margin: 0 auto;
  padding: 32px 40px 48px;
}

.skill-hint {
  margin-bottom: 24px;

  code {
    background: rgba(230, 162, 60, 0.15);
    color: #e6a23c;
    padding: 1px 6px;
    border-radius: 3px;
    font-family: 'Monaco', monospace;
    font-size: 12px;
  }
}

.section {
  margin-bottom: 32px;
}

.section-head {
  margin-bottom: 20px;

  h2 {
    font-size: 20px;
    color: #1f1f1f;
    margin: 0 0 6px;
    font-weight: 600;
  }

  .section-desc {
    font-size: 13px;
    color: #8c8c8c;
    margin: 0;
  }
}

/* ===== Feature cards ===== */
.feature-group {
  margin-bottom: 20px;

  &:last-child {
    margin-bottom: 0;
  }
}

.feature-group-title {
  font-size: 12px;
  color: #909399;
  font-weight: 600;
  letter-spacing: 1px;
  text-transform: uppercase;
  margin-bottom: 10px;
  padding-left: 2px;
}

.feature-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 14px;
}

.feature-card {
  display: flex;
  align-items: center;
  gap: 14px;
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 10px;
  padding: 18px 20px;
  cursor: pointer;
  transition: all 0.2s ease;
  position: relative;

  &:hover {
    border-color: #d9d9d9;
    box-shadow: 0 6px 16px rgba(0, 0, 0, 0.08);
    transform: translateY(-2px);

    .feature-arrow {
      transform: translateX(2px);
      color: #409eff;
    }
  }

  .feature-icon {
    width: 40px;
    height: 40px;
    border-radius: 8px;
    display: flex;
    align-items: center;
    justify-content: center;
    color: #fff;
    flex-shrink: 0;
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.08);
  }

  .feature-info {
    flex: 1;
    min-width: 0;

    h3 {
      font-size: 14px;
      color: #1f1f1f;
      margin: 0 0 4px;
      font-weight: 600;
    }

    p {
      font-size: 12px;
      color: #8c8c8c;
      margin: 0;
    }
  }

  .feature-arrow {
    color: #bfbfbf;
    font-size: 14px;
    transition: all 0.2s;
  }
}

/* ===== Dual section ===== */
.dual-section {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;

  @media (max-width: 768px) {
    grid-template-columns: 1fr;
  }
}

.panel {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 10px;
  padding: 20px;

  .panel-head {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-bottom: 16px;
    padding-bottom: 12px;
    border-bottom: 1px solid #f0f0f0;

    .el-icon {
      color: #409eff;
      font-size: 16px;
    }

    h3 {
      font-size: 15px;
      color: #1f1f1f;
      margin: 0;
      font-weight: 600;
    }
  }
}

.feature-list {
  list-style: none;
  padding: 0;
  margin: 0;

  li {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 10px 0;
    border-bottom: 1px solid #f5f5f5;

    &:last-child {
      border-bottom: 0;
    }
  }

  .dot {
    width: 6px;
    height: 6px;
    border-radius: 50%;
    flex-shrink: 0;
  }

  .dot-green { background: #67c23a; }
  .dot-blue { background: #409eff; }
  .dot-cyan { background: #13c2c2; }
  .dot-purple { background: #722ed1; }
  .dot-orange { background: #e6a23c; }
  .dot-red { background: #f56c6c; }

  .feature-name {
    font-size: 13px;
    color: #1f1f1f;
    font-weight: 500;
    flex: 1;
  }

  .feature-meta {
    font-size: 11px;
    color: #bfbfbf;
  }
}

/* ===== Terminal ===== */
.terminal {
  background: #1f1f1f;
  border-radius: 8px;
  overflow: hidden;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.12);

  .terminal-head {
    display: flex;
    align-items: center;
    gap: 6px;
    padding: 10px 14px;
    background: #2a2a2a;
    border-bottom: 1px solid #1a1a1a;

    .term-dot {
      width: 10px;
      height: 10px;
      border-radius: 50%;
    }

    .dot-red { background: #ff5f56; }
    .dot-yellow { background: #ffbd2e; }
    .dot-green { background: #27c93f; }

    .term-title {
      font-size: 11px;
      color: #8c8c8c;
      margin-left: 8px;
      font-family: monospace;
    }
  }

  .terminal-body {
    margin: 0;
    padding: 14px 16px;
    font-family: 'Monaco', 'Menlo', monospace;
    font-size: 12px;
    line-height: 1.7;
    color: #d4d4d4;
    overflow-x: auto;

    .cmd-comment {
      color: #6a9955;
    }

    .cmd-prompt {
      color: #569cd6;
      margin-right: 6px;
    }

    .cmd-keyword {
      color: #c586c0;
    }

    .cmd-string {
      color: #ce9178;
    }

    .cmd-bool {
      color: #569cd6;
    }
  }
}

/* ===== PMC ===== */
.pmc-hint {
  margin-top: 12px;

  code {
    background: rgba(103, 194, 58, 0.12);
    color: #67c23a;
    padding: 1px 6px;
    border-radius: 3px;
    font-family: 'Monaco', monospace;
    font-size: 12px;
  }
}

.pmc-block {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
  }
}

.pmc-card {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 10px;
  padding: 20px;

  .pmc-card-head {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-bottom: 12px;
    padding-bottom: 12px;
    border-bottom: 1px solid #f0f0f0;

    .el-icon {
      color: #409eff;
      font-size: 16px;
    }

    h3 {
      font-size: 15px;
      color: #1f1f1f;
      margin: 0;
      font-weight: 600;
    }
  }

  .pmc-card-desc {
    font-size: 12px;
    color: #8c8c8c;
    margin: 0 0 12px;
    line-height: 1.6;

    code {
      background: #f5f5f5;
      color: #d4380d;
      padding: 1px 6px;
      border-radius: 3px;
      font-family: 'Monaco', monospace;
      font-size: 11px;
    }
  }
}

.pmc-feature-list {
  list-style: none;
  padding: 0;
  margin: 8px 0 0;

  li {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 8px 0;
    border-bottom: 1px dashed #f0f0f0;
    font-size: 13px;
    color: #303133;

    &:last-child {
      border-bottom: 0;
    }

    .dot {
      width: 6px;
      height: 6px;
      border-radius: 50%;
      flex-shrink: 0;
    }

    .dot-green { background: #67c23a; }
    .dot-blue { background: #409eff; }
    .dot-cyan { background: #13c2c2; }
    .dot-purple { background: #722ed1; }
    .dot-orange { background: #e6a23c; }

    .feature-name {
      flex: 1;
    }
  }
}

.pmc-diff {
  margin-top: 16px;
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.pmc-diff-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 14px;
  background: #fafbfc;
  border: 1px solid #f0f0f0;
  border-radius: 8px;

  .pmc-diff-tag {
    width: 72px;
    text-align: center;
    font-family: 'Monaco', 'Menlo', monospace;
    font-size: 12px;
    font-weight: 600;
    padding: 6px 0;
    border-radius: 6px;
    flex-shrink: 0;

    &.tag-crm {
      background: #ecf5ff;
      color: #409eff;
    }

    &.tag-mp {
      background: #f0f9eb;
      color: #67c23a;
    }
  }

  .pmc-diff-info {
    flex: 1;
    min-width: 0;

    .pmc-diff-title {
      font-size: 13px;
      color: #1f1f1f;
      font-weight: 600;
      margin-bottom: 2px;
    }

    .pmc-diff-desc {
      font-size: 12px;
      color: #8c8c8c;
      line-height: 1.6;
    }
  }
}

/* ===== MF Steps ===== */
.mf-hint {
  margin-top: 12px;

  code {
    background: rgba(103, 194, 58, 0.12);
    color: #67c23a;
    padding: 1px 6px;
    border-radius: 3px;
    font-family: 'Monaco', monospace;
    font-size: 12px;
  }
}

.mf-steps {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.mf-step {
  display: flex;
  gap: 16px;
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 10px;
  padding: 18px 20px;

  .mf-step-num {
    width: 28px;
    height: 28px;
    border-radius: 50%;
    background: linear-gradient(135deg, #409eff 0%, #337ecc 100%);
    color: #fff;
    font-size: 13px;
    font-weight: 600;
    display: flex;
    align-items: center;
    justify-content: center;
    flex-shrink: 0;
    box-shadow: 0 2px 6px rgba(64, 158, 255, 0.3);
  }

  .mf-step-body {
    flex: 1;
    min-width: 0;

    h4 {
      font-size: 14px;
      color: #1f1f1f;
      margin: 0 0 4px;
      font-weight: 600;
    }

    .mf-step-desc {
      font-size: 12px;
      color: #8c8c8c;
      margin: 0 0 12px;
      line-height: 1.6;

      code {
        background: #f5f5f5;
        color: #d4380d;
        padding: 1px 6px;
        border-radius: 3px;
        font-family: 'Monaco', monospace;
        font-size: 11px;
      }
    }
  }
}

.terminal-mini {
  .terminal-head {
    padding: 8px 12px;

    .term-dot {
      width: 8px;
      height: 8px;
    }

    .term-title {
      font-size: 10px;
    }
  }

  .terminal-body {
    padding: 10px 14px;
    font-size: 11px;
    line-height: 1.7;
  }
}

.mf-modules {
  margin-top: 24px;
}

.mf-modules-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 8px;
}

.mf-module-tag {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 10px 14px;
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 6px;
  transition: all 0.2s;

  &:hover {
    border-color: #409eff;
    box-shadow: 0 2px 8px rgba(64, 158, 255, 0.1);
  }

  &.is-disabled {
    background: #fafafa;
    border-color: #f0f0f0;
    opacity: 0.75;

    &:hover {
      border-color: #f0f0f0;
      box-shadow: none;
    }

    .mf-module-path {
      color: #909399;
      background: #f4f4f5;
      text-decoration: line-through;
    }

    .mf-module-desc {
      color: #c0c4cc;
    }
  }

  .mf-module-path {
    font-family: 'Monaco', 'Menlo', monospace;
    font-size: 12px;
    color: #409eff;
    background: #ecf5ff;
    padding: 2px 8px;
    border-radius: 3px;
    flex-shrink: 0;
  }

  .mf-module-desc {
    font-size: 12px;
    color: #8c8c8c;
    flex: 1;
  }

  .mf-module-badge {
    flex-shrink: 0;
  }
}
</style>
