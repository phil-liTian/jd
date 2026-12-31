<!--
 * @Author: phil
 * @Date: 2025-11-13 13:55:33
 * @Description: 演示页面 - 展示项目基本功能和使用方法
 *
 * 本页面演示了以下功能：
 * 1. Pinia状态管理的使用
 * 2. API请求调用
 * 3. 响应式数据绑定
 * 4. 项目规范遵循
 * 5. Layout组件使用说明和参数配置
 * 6. 路由配置机制说明
-->
<template>
  <div class="demo-page">
    <!-- 模板使用说明 -->
    <section class="usage-instructions">
      <h2 class="section-title">模板使用说明</h2>
      <div class="instructions-content">
        <h3>第一步：修改基础路径配置</h3>
        <p>
          请修改
          <code>vite.config.ts</code>
          文件中的基础路径配置，根据您的项目需求设置正确的路由基础路径。
        </p>

        <h3>第二步：menu 默认的appId</h3>
        <p>
          当前模板默认使用的是商场层的菜单, 如果开发其他站点的功能, 需要将
          <code>src/router/routes/guard/permission.ts</code> 中 默认的appId调整到对应层级的appId
          比如说开发 运营平台 需要设置appId为4
        </p>

        <h3>第三步：修改重定向路径配置</h3>
        <p>
          请修改
          <code>/src/router/routes/modules/rules.ts</code>
          中重定向的路径
        </p>

        <h3>
          第四步：修改Layout组件参数, 都有默认值 若无特殊需求 只需要调整 menuIdentify
          为你当前站点的名称 比如权限系统 设置为/a/permission/
        </h3>
        <p>请修改 <code>src/layout/index.vue</code> 文件中MpLayout组件的参数配置，包括：</p>
        <ul>
          <li><code>logoImgBaseUrl</code> - Logo图片地址</li>
          <li><code>menuIdentify</code> - 站点标识</li>
          <li><code>signoutUrl</code> - 退出登录地址</li>
          <li><code>passwordUrl</code> - 个人信息页面地址</li>
          <li><code>appId</code> - 站点Id</li>
        </ul>

        <h3>第五步：修改permission中siteId的参数</h3>
        <p>
          请修改
          <code>src/store/modules/user.ts 中 getPermission方法 filterBySiteId中的参数</code>
          与原siteId逻辑一样, 可以传单个siteId, 也可以传入数组，具体可见 SiteDataManager 类
        </p>
      </div>
    </section>

    <!-- 页面标题区域 -->
    <header class="demo-header">
      <h1 class="demo-title">演示页面</h1>
      <p class="demo-subtitle">
        展示项目基本功能和使用示例, demo页面只在测试环境展示, 发到生产无需任何修改,
        当前开发阶段需要依赖远程模块, 需要启动crm.base项目
        <code>git地址 ssh://git@git.mallcoo.cn:33890/H5/crm.base.git </code>
      </p>
    </header>

    <!-- 主要内容区域 -->
    <main class="demo-content">
      <!-- 状态管理演示区域 -->
      <section class="demo-section">
        <h2 class="section-title">状态管理演示</h2>
        <div class="state-display">
          <p class="state-label">当前状态值：</p>
          <p class="state-value">{{ getTest }}</p>
        </div>
        <p class="section-description">
          从Pinia store获取的状态数据，展示了如何使用useAppStore()访问全局状态
        </p>
      </section>

      <!-- API调用演示区域 -->
      <section class="demo-section">
        <h2 class="section-title">API调用演示</h2>
        <div class="api-info">
          <p class="api-description">页面加载时自动调用demo接口，展示API请求的基本用法</p>
          <p class="api-note">注：实际项目中建议在onMounted生命周期中调用API</p>
        </div>
      </section>

      <!-- Layout使用说明区域 -->
      <section class="demo-section">
        <h2 class="section-title">Layout组件使用说明</h2>
        <div class="usage-guide">
          <h3>1. Layout组件参数</h3>
          <div class="props-table">
            <table>
              <thead>
                <tr>
                  <th>参数名</th>
                  <th>类型</th>
                  <th>默认值</th>
                  <th>说明</th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td><code>logoImgBaseUrl</code></td>
                  <td>String</td>
                  <td>-</td>
                  <td>Logo图片地址，用于显示站点Logo</td>
                </tr>
                <tr>
                  <td><code>menuIdentify</code></td>
                  <td>String</td>
                  <td>-</td>
                  <td>站点标识，如：a/pms2，用于区分不同站点</td>
                </tr>
                <tr>
                  <td><code>signoutUrl</code></td>
                  <td>String</td>
                  <td>-</td>
                  <td>退出登录地址，用户点击退出时跳转</td>
                </tr>
                <tr>
                  <td><code>passwordUrl</code></td>
                  <td>String</td>
                  <td>-</td>
                  <td>个人信息、修改密码地址</td>
                </tr>
                <tr>
                  <td><code>appId</code></td>
                  <td>String</td>
                  <td>-</td>
                  <td>站点id</td>
                </tr>
              </tbody>
            </table>
          </div>

          <h3>2. 参数说明</h3>
          <ul class="guidelines">
            <li><strong>logoImgBaseUrl</strong>：Logo图片地址，默认：https://i1-t.mallcoo.cn</li>
            <li><strong>menuIdentify</strong>：站点标识，用于标识不同的站点或系统 比如 a/pms2</li>
            <li>
              <strong>signoutUrl</strong>：退出登录地址，点击退出按钮时跳转
              默认：https://passport.mp-t.mallcoo.cn
            </li>
            <li>
              <strong>passwordUrl</strong>：个人信息和密码修改页面地址
              默认：https://pmsn.mp-t.mallcoo.cn
            </li>
            <li><strong>appId</strong>：站点id 默认：5</li>
          </ul>

          <h3>3. 注意事项</h3>
          <ul class="guidelines">
            <li>所有参数都是可选的，但建议根据实际需求配置</li>
            <li>Logo图片建议使用合适的尺寸（如：200x60px）</li>
            <li>站点标识用于菜单权限控制和站点识别</li>
            <li>退出地址和密码地址应该是有效的路由地址</li>
          </ul>
        </div>
      </section>

      <!-- 使用说明区域 -->
      <section class="demo-section">
        <h2 class="section-title">使用说明</h2>
        <div class="usage-guide">
          <h3>1. 状态管理使用</h3>
          <pre class="code-example"><code>import { useAppStore } from '@s/modules/app';
const { getTest } = useAppStore();</code></pre>

          <h3>2. API调用</h3>
          <pre class="code-example"><code>import demoReq from '@a/demo/index';
demoReq.requestGetTest();</code></pre>

          <h3>3. 项目规范</h3>
          <ul class="guidelines">
            <li>使用语义化HTML标签</li>
            <li>遵循BEM命名规范</li>
            <li>使用TypeScript类型检查</li>
            <li>遵循团队开发规范</li>
          </ul>
        </div>
      </section>

      <!-- 路由配置说明区域 -->
      <section class="demo-section">
        <h2 class="section-title">路由配置机制说明</h2>
        <div class="usage-guide">
          <h3>1. 自动化路由配置机制</h3>
          <p class="section-description">
            本项目采用自动化路由配置系统，通过扫描
            <code>src/views/**/page.ts</code> 文件动态生成路由配置，无需手动配置每个路由。
          </p>

          <h3>2. 文件结构要求</h3>
          <p>每个页面文件夹需要包含两个文件：</p>
          <ul class="guidelines">
            <li><strong>page.ts</strong> - 路由元数据配置文件</li>
            <li><strong>index.vue</strong> - 页面组件文件</li>
          </ul>

          <h3>3. 路由配置规则</h3>
          <div class="props-table">
            <table>
              <thead>
                <tr>
                  <th>配置项</th>
                  <th>说明</th>
                  <th>示例</th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td><code>path</code></td>
                  <td>根据文件夹路径自动生成</td>
                  <td><code>src/views/demo/</code> → <code>/demo</code></td>
                </tr>
                <tr>
                  <td><code>name</code></td>
                  <td>根据文件夹名称生成</td>
                  <td><code>demo</code> → <code>demo</code></td>
                </tr>
                <tr>
                  <td><code>meta</code></td>
                  <td>从 page.ts 文件导出对象获取</td>
                  <td><code>{ title: 'demo' }</code></td>
                </tr>
                <tr>
                  <td><code>component</code></td>
                  <td>自动关联 index.vue 文件</td>
                  <td><code>src/views/demo/index.vue</code></td>
                </tr>
              </tbody>
            </table>
          </div>

          <h3>4. 添加新页面步骤</h3>
          <ol class="guidelines">
            <li>在 <code>src/views/</code> 目录下创建新的文件夹</li>
            <li>在该文件夹中创建 <code>page.ts</code> 文件（定义路由元数据）</li>
            <li>在该文件夹中创建 <code>index.vue</code> 文件（页面组件）</li>
            <li>系统会自动扫描并生成对应的路由配置</li>
          </ol>

          <h3>5. page.ts 示例</h3>
          <pre class="code-example"><code>// src/views/your-page/page.ts
export default {
  title: '页面标题',
  // 其他路由元数据...
};</code></pre>

          <h3>6. 当前示例</h3>
          <p>本demo页面的配置：</p>
          <ul class="guidelines">
            <li>文件夹：<code>src/views/demo/</code></li>
            <li>路由路径：<code>/demo</code></li>
            <li>页面标题：<code>demo</code>（来自 page.ts）</li>
            <li>组件文件：<code>src/views/demo/index.vue</code></li>
          </ul>

          <h3>7. 优点</h3>
          <ul class="guidelines">
            <li><strong>高度自动化</strong> - 无需手动配置路由</li>
            <li><strong>约定优于配置</strong> - 统一的文件组织结构</li>
            <li><strong>易于维护</strong> - 文件结构清晰，路由关系明确</li>
            <li><strong>可扩展性强</strong> - 新增页面只需创建对应文件</li>
          </ul>
        </div>
      </section>
    </main>

    <!-- 页脚区域 -->
    <footer class="demo-footer">
      <p>© 2025 项目演示页面 - 遵循团队开发规范</p>
    </footer>
  </div>
</template>

<script setup>
  import { useAppStore } from '@s/modules/app';
  import demoReq from '@a/demo/index';

  // 从Pinia store获取状态
  const { getTest } = useAppStore();

  // 调用API接口（演示用途）
  // 注意：在生产环境中，建议在onMounted生命周期中调用
  demoReq.requestGetTest();
</script>

<style scoped lang="less">
  /* ==========================================================================
   演示页面样式
   ========================================================================== */

  /* 页面整体布局 */
  .demo-page {
    min-height: 100vh;
    background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
    padding: 20px;
    font-family:
      'SF Pro Display',
      -apple-system,
      BlinkMacSystemFont,
      sans-serif;
  }

  /* 头部区域样式 */
  .demo-header {
    text-align: center;
    margin-bottom: 40px;
    padding: 30px 0;
    background: rgba(255, 255, 255, 0.9);
    border-radius: 12px;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
  }

  .demo-title {
    font-size: 2.5rem;
    font-weight: 700;
    color: #2c3e50;
    margin: 0 0 10px 0;
    height: 50px;
    line-height: 50px;
    background: linear-gradient(45deg, #3498db, #2ecc71);
    -webkit-background-clip: text;
    -webkit-text-fill-color: transparent;
    background-clip: text;
  }

  .demo-subtitle {
    font-size: 1.1rem;
    color: #7f8c8d;
    margin: 0;
  }

  /* 模板使用说明样式 */
  .usage-instructions {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
    padding: 30px;
    border-radius: 12px;
    margin-bottom: 30px;
    box-shadow: 0 8px 30px rgba(102, 126, 234, 0.3);
  }

  .usage-instructions .section-title {
    color: white;
    border-bottom: 2px solid rgba(255, 255, 255, 0.3);
  }

  .instructions-content {
    h3 {
      color: #fff;
      margin: 20px 0 10px 0;
      font-size: 1.1rem;
    }

    p {
      color: rgba(255, 255, 255, 0.9);
      line-height: 1.6;
      margin: 10px 0;
    }

    ul {
      margin: 10px 0;
      padding-left: 20px;
    }

    li {
      color: rgba(255, 255, 255, 0.9);
      margin: 5px 0;
      line-height: 1.5;
    }

    code {
      background: rgba(255, 255, 255, 0.2);
      padding: 2px 6px;
      border-radius: 4px;
      font-family: 'SF Mono', Monaco, monospace;
      font-size: 0.9rem;
    }
  }

  /* 内容区域样式 */
  .demo-content {
    max-width: 800px;
    margin: 0 auto;
  }

  /* 区块样式 */
  .demo-section {
    background: rgba(255, 255, 255, 0.95);
    border-radius: 12px;
    padding: 30px;
    margin-bottom: 30px;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.08);
    transition:
      transform 0.3s ease,
      box-shadow 0.3s ease;

    &:hover {
      transform: translateY(-2px);
      box-shadow: 0 8px 30px rgba(0, 0, 0, 0.12);
    }
  }

  .section-title {
    font-size: 1.5rem;
    font-weight: 600;
    color: #34495e;
    margin: 0 0 20px 0;
    padding-bottom: 10px;
    border-bottom: 2px solid #ecf0f1;
  }

  .section-description {
    color: #7f8c8d;
    font-size: 0.95rem;
    line-height: 1.6;
    margin: 15px 0 0 0;
  }

  /* 状态显示区域 */
  .state-display {
    display: flex;
    align-items: center;
    gap: 15px;
    padding: 20px;
    background: #f8f9fa;
    border-radius: 8px;
    border-left: 4px solid #3498db;
  }

  .state-label {
    font-weight: 500;
    color: #2c3e50;
    margin: 0;
  }

  .state-value {
    font-size: 1.2rem;
    font-weight: 600;
    color: #3498db;
    margin: 0;
    font-family: 'SF Mono', Monaco, monospace;
  }

  /* API信息区域 */
  .api-info {
    padding: 20px;
    background: #f8f9fa;
    border-radius: 8px;
    border-left: 4px solid #2ecc71;
  }

  .api-description {
    color: #34495e;
    line-height: 1.6;
    margin: 0 0 10px 0;
  }

  .api-note {
    color: #e67e22;
    font-size: 0.9rem;
    font-style: italic;
    margin: 0;
  }

  /* 使用指南区域 */
  .usage-guide {
    h3 {
      font-size: 1.2rem;
      color: #34495e;
      margin: 25px 0 15px 0;
      font-weight: 600;
    }

    .code-example {
      background: #2c3e50;
      color: #ecf0f1;
      padding: 15px;
      border-radius: 6px;
      font-family: 'SF Mono', Monaco, monospace;
      font-size: 0.9rem;
      line-height: 1.5;
      overflow-x: auto;
      margin: 10px 0;
    }

    .guidelines {
      list-style: none;
      padding: 0;
      margin: 10px 0;

      li {
        padding: 8px 0;
        color: #34495e;
        position: relative;
        padding-left: 25px;

        &:before {
          content: '✓';
          position: absolute;
          left: 0;
          color: #2ecc71;
          font-weight: bold;
        }
      }
    }

    /* 参数表格样式 */
    .props-table {
      margin: 20px 0;
      overflow-x: auto;

      table {
        width: 100%;
        border-collapse: collapse;
        background: #f8f9fa;
        border-radius: 8px;
        overflow: hidden;
        box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);

        thead {
          background: linear-gradient(135deg, #3498db, #2ecc71);
          color: white;
        }

        th,
        td {
          padding: 12px 16px;
          text-align: left;
          border-bottom: 1px solid #e9ecef;
        }

        th {
          font-weight: 600;
          font-size: 0.9rem;
        }

        td {
          font-size: 0.85rem;
          color: #495057;

          code {
            background: #e9ecef;
            padding: 2px 6px;
            border-radius: 4px;
            font-family: 'SF Mono', Monaco, monospace;
            font-size: 0.8rem;
            color: #d63384;
          }
        }

        tr:hover {
          background: rgba(52, 152, 219, 0.05);
        }

        tr:last-child td {
          border-bottom: none;
        }
      }
    }
  }

  /* 页脚区域 */
  .demo-footer {
    text-align: center;
    padding: 30px 0;
    color: #7f8c8d;
    font-size: 0.9rem;
  }

  /* 响应式设计 */
  @media (max-width: 768px) {
    .demo-page {
      padding: 15px;
    }

    .demo-title {
      font-size: 2rem;
    }

    .demo-section {
      padding: 20px;
      margin-bottom: 20px;
    }

    .state-display {
      flex-direction: column;
      align-items: flex-start;
      gap: 10px;
    }
  }

  @media (max-width: 480px) {
    .demo-header {
      padding: 20px 0;
    }

    .demo-title {
      font-size: 1.8rem;
    }

    .section-title {
      font-size: 1.3rem;
    }

    .usage-guide {
      .code-example {
        font-size: 0.8rem;
        padding: 12px;
      }
    }
  }
</style>
