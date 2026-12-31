<!--
 * @Author: phil
 * @Date: 2026-08-20
 * @Description: JDHttp 演示页面 - 基于 defHttp 封装的交互式示例
-->
<template>
  <div class="http-demo">
    <div class="demo-page-head">
      <h1>JDHttp 请求库</h1>
      <p>基于 Axios 封装的统一 HTTP 请求库，内置拦截器、重复请求取消、自动重试、错误处理</p>
    </div>

    <el-alert
      class="mf-hint"
      type="success"
      :closable="false"
      show-icon
    >
      <template #title>
        使用 <code>pmc</code> 脚手架创建的项目已自动集成 <code>crm-base/JDHttp</code> 模块联邦配置，可直接 <code>import { defHttp } from 'crm-base/JDHttp'</code>，无需手动配置 remote。
      </template>
    </el-alert>

    <!-- 代码接入示例 -->
    <div class="code-section">
      <el-alert
        type="warning"
        :closable="false"
        show-icon
        class="code-alert"
      >
        <template #title>
          下方代码仅为示例，实际项目接入请使用对应的 <strong>skill</strong> 完成模块联邦配置与 <code>defHttp</code> 引入，不要直接复制粘贴。
        </template>
      </el-alert>

      <div class="mac-window">
        <div class="mac-window__titlebar">
          <div class="mac-window__lights">
            <span class="mac-window__light mac-window__light--red"></span>
            <span class="mac-window__light mac-window__light--yellow"></span>
            <span class="mac-window__light mac-window__light--green"></span>
          </div>
          <div class="mac-window__title">local-import.ts</div>
          <div class="mac-window__spacer"></div>
        </div>
        <pre class="mac-window__body">{{ localImportCode }}</pre>
      </div>

      <div class="mac-window">
        <div class="mac-window__titlebar">
          <div class="mac-window__lights">
            <span class="mac-window__light mac-window__light--red"></span>
            <span class="mac-window__light mac-window__light--yellow"></span>
            <span class="mac-window__light mac-window__light--green"></span>
          </div>
          <div class="mac-window__title">remote-import.ts</div>
          <div class="mac-window__spacer"></div>
        </div>
        <pre class="mac-window__body">{{ remoteImportCode }}</pre>
      </div>

      <div class="mac-window">
        <div class="mac-window__titlebar">
          <div class="mac-window__lights">
            <span class="mac-window__light mac-window__light--red"></span>
            <span class="mac-window__light mac-window__light--yellow"></span>
            <span class="mac-window__light mac-window__light--green"></span>
          </div>
          <div class="mac-window__title">usage.ts</div>
          <div class="mac-window__spacer"></div>
        </div>
        <pre class="mac-window__body">{{ usageCode }}</pre>
      </div>
    </div>

    <div class="demo-body">
      <!-- 基础请求 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>基础请求</h3>
            <el-tag size="small" type="info">GET / POST</el-tag>
          </div>
        </div>

        <div class="demo-actions">
          <el-button type="primary" :loading="loading.get" @click="runGet">
            GET 查询用户
          </el-button>
          <el-button type="success" :loading="loading.post" @click="runPost">
            POST 创建用户
          </el-button>
        </div>

        <div class="demo-result" v-if="results.get || results.post">
          <div class="result-label">GET 返回：</div>
          <pre class="result-code">{{ formatResult(results.get) }}</pre>
          <div class="result-label">POST 返回：</div>
          <pre class="result-code">{{ formatResult(results.post) }}</pre>
        </div>
      </div>

      <!-- 错误处理 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>错误处理</h3>
            <el-tag size="small" type="danger">transformResponseHook 内置</el-tag>
          </div>
        </div>

        <div class="demo-actions">
          <el-button type="warning" :loading="loading.serverError" @click="runServerError">
            触发服务器错误 (m=5000)
          </el-button>
          <el-button type="warning" :loading="loading.bizError" @click="runBizError">
            触发业务错误 (bizCode!=1)
          </el-button>
        </div>

        <div class="demo-hint">
          服务器错误会弹出 ElMessageBox.alert；业务错误会通过 ElMessage.error 提示。
          两者都会 reject，下方 catch 区显示捕获到的错误。
        </div>

        <div class="demo-result" v-if="errors.error">
          <div class="result-label">catch 捕获：</div>
          <pre class="result-code">{{ formatResult(errors.error) }}</pre>
        </div>
      </div>

      <!-- 取消请求 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>主动取消请求</h3>
            <el-tag size="small" type="info">AbortController</el-tag>
          </div>
        </div>

        <div class="demo-actions">
          <el-button type="primary" :loading="loading.slow" @click="startSlow">
            发起慢请求 (3s)
          </el-button>
          <el-button type="danger" :disabled="!loading.slow" @click="cancelSlow">
            取消请求
          </el-button>
        </div>

        <div class="demo-hint">
          通过 AbortController.abort() 主动取消进行中的请求；ignoreCancelToken: true
          防止 AxiosCanceler 覆盖 signal。
        </div>

        <div class="demo-result" v-if="errors.slow">
          <div class="result-label">取消结果：</div>
          <pre class="result-code">{{ formatResult(errors.slow) }}</pre>
        </div>
      </div>

      <!-- 文件上传 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>文件上传</h3>
            <el-tag size="small" type="info">uploadFile · multipart/form-data</el-tag>
          </div>
        </div>

        <div class="demo-actions">
          <el-upload
            :show-file-list="false"
            :before-upload="handleUpload"
            :disabled="loading.upload"
          >
            <el-button type="primary" :loading="loading.upload">
              选择文件并上传
            </el-button>
          </el-upload>
        </div>

        <div class="demo-result" v-if="results.upload">
          <div class="result-label">上传返回：</div>
          <pre class="result-code">{{ formatResult(results.upload) }}</pre>
        </div>
      </div>

      <!-- 主要 API -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>主要 API</h3>
        </div>
        <ul class="prop-list">
          <li><code>defHttp.get(config, options?)</code><span>GET 请求</span></li>
          <li><code>defHttp.post(config, options?)</code><span>POST 请求</span></li>
          <li><code>defHttp.put(config, options?)</code><span>PUT 请求</span></li>
          <li><code>defHttp.delete(config, options?)</code><span>DELETE 请求</span></li>
          <li><code>defHttp.uploadFile(config, params)</code><span>文件上传，自动 FormData</span></li>
          <li><code>defHttp.setHeader(headers)</code><span>设置全局请求头</span></li>
          <li><code>defHttp.getAxios()</code><span>获取原生 AxiosInstance 追加拦截器</span></li>
        </ul>
      </div>

      <!-- RequestOptions -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>常用 RequestOptions</h3>
        </div>
        <ul class="prop-list">
          <li><code>isReturnNativeResponse</code><span>返回原生 AxiosResponse（含 headers）</span></li>
          <li><code>isTransformResponse</code><span>false 时跳过 transform，返回 res.data 原始结构</span></li>
          <li><code>ignoreCancelToken</code><span>false 时相同请求自动取消上一次</span></li>
          <li><code>withToken</code><span>true 时携带 Authorization: TOKEN__</span></li>
          <li><code>joinTime</code><span>GET 请求是否追加 _t 时间戳防缓存</span></li>
          <li><code>retryRequest</code><span>{ isOpenRetry, count, waitTime } 自动重试，仅 GET 生效</span></li>
        </ul>
      </div>

      <!-- CreateAxiosOptions 入参 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>CreateAxiosOptions 入参</h3>
            <el-tag size="small" type="info">createAxios(opt) 接收</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          继承自 Axios 原生 <code>AxiosRequestConfig</code>，并扩展 3 个定制字段（<code>axiosTransform.ts:14</code>）。
        </p>
        <table class="opt-table">
          <thead>
            <tr>
              <th>字段</th>
              <th>类型</th>
              <th>默认值</th>
              <th>说明</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td><code>transform</code></td>
              <td>AxiosTransform</td>
              <td>内置 transform</td>
              <td>拦截器与响应处理的实现，可整体替换以自定义行为</td>
            </tr>
            <tr>
              <td><code>authenticationScheme</code></td>
              <td>string</td>
              <td><code>''</code></td>
              <td>Token 鉴权方案前缀，如 <code>'Bearer'</code>，注入到 Authorization 头</td>
            </tr>
            <tr>
              <td><code>requestOptions</code></td>
              <td>RequestOptions</td>
              <td>见 RequestOptions 卡片</td>
              <td>请求级行为配置（前缀、时间戳、取消、重试等）</td>
            </tr>
            <tr>
              <td><code>headers</code></td>
              <td>AxiosRequestHeaders</td>
              <td><code>{ 'Content-Type': 'application/json;charset=UTF-8' }</code></td>
              <td>全局请求头（继承自 AxiosRequestConfig）</td>
            </tr>
            <tr>
              <td><code>timeout</code></td>
              <td>number</td>
              <td><code>10000</code></td>
              <td>请求超时（ms）</td>
            </tr>
            <tr>
              <td><code>baseURL</code></td>
              <td>string</td>
              <td><code>''</code></td>
              <td>Axios 原生 baseURL；注意 requestOptions.apiUrl 也会拼接 url，二者可二选一</td>
            </tr>
            <tr>
              <td><code>withCredentials</code></td>
              <td>boolean</td>
              <td><code>false</code></td>
              <td>跨域是否携带 Cookie</td>
            </tr>
            <tr>
              <td><code>responseType</code></td>
              <td>'json' | 'blob' | 'text' | ...</td>
              <td><code>'json'</code></td>
              <td>响应数据类型，下载文件时用 <code>'blob'</code></td>
            </tr>
            <tr>
              <td><code>paramsSerializer</code></td>
              <td>function</td>
              <td>—</td>
              <td>请求参数序列化函数（Axios 原生透传）</td>
            </tr>
            <tr>
              <td><code>adapter</code></td>
              <td>AxiosAdapter</td>
              <td>—</td>
              <td>自定义 HTTP adapter（Axios 原生透传，可用于 mock 或 node 适配）</td>
            </tr>
            <tr>
              <td><code>proxy</code></td>
              <td>object | false</td>
              <td>—</td>
              <td>代理转发配置（Axios 原生透传）</td>
            </tr>
            <tr>
              <td><code>其他 Axios 原生字段</code></td>
              <td>—</td>
              <td>—</td>
              <td>decompress、httpAgent、httpsAgent 等均透传</td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- AxiosTransform 全部 Hook -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>AxiosTransform 全部 Hook</h3>
            <el-tag size="small" type="info">axiosTransform.ts:20</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          替换 <code>transform</code> 字段时可实现以下钩子（全部可选）。
        </p>
        <table class="opt-table">
          <thead>
            <tr>
              <th>Hook</th>
              <th>触发时机</th>
              <th>用途</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td><code>beforeRequestHook(config, options)</code></td>
              <td>请求发出前</td>
              <td>修改 url/params/data，注入前缀与时间戳</td>
            </tr>
            <tr>
              <td><code>transformResponseHook(res, options)</code></td>
              <td>响应回到 request() 后</td>
              <td>处理 { m, d, e }，提取业务数据 d</td>
            </tr>
            <tr>
              <td><code>requestCatchHook(e, options)</code></td>
              <td>transform 内部抛错时</td>
              <td>自定义错误转换</td>
            </tr>
            <tr>
              <td><code>requestInterceptors(config, options)</code></td>
              <td>Axios 请求拦截器</td>
              <td>注入 Token、自定义头</td>
            </tr>
            <tr>
              <td><code>responseInterceptors(res)</code></td>
              <td>Axios 响应拦截器</td>
              <td>原始响应改写</td>
            </tr>
            <tr>
              <td><code>requestInterceptorsCatch(error)</code></td>
              <td>请求拦截器错误</td>
              <td>请求拦截层异常处理</td>
            </tr>
            <tr>
              <td><code>responseInterceptorsCatch(axiosInstance, error)</code></td>
              <td>响应拦截器错误</td>
              <td>GET 自动重试、统一错误上报</td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- 可满足的定制需求 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>可满足的定制需求</h3>
            <el-tag size="small" type="success">CreateAxiosOptions + requestOptions</el-tag>
          </div>
        </div>
        <table class="opt-table">
          <thead>
            <tr>
              <th>需求</th>
              <th>配置方式</th>
            </tr>
          </thead>
          <tbody>
            <tr><td>切换后端域名 / 网关</td><td><code>requestOptions.apiUrl: 'https://api.example.com'</code></td></tr>
            <tr><td>为一组接口加统一前缀</td><td><code>requestOptions.urlPrefix: '/v1'</code></td></tr>
            <tr><td>多业务域多实例</td><td>调用 <code>createAxios({ requestOptions: { apiUrl, urlPrefix } })</code> 为每个域创建独立实例</td></tr>
            <tr><td>关闭 GET 时间戳防缓存</td><td><code>requestOptions.joinTime: false</code></td></tr>
            <tr><td>不格式化 dayjs 等日期对象</td><td><code>requestOptions.formatDate: false</code></td></tr>
            <tr><td>自定义日期格式</td><td><code>requestOptions.dateTimeFormat: 'YYYY/MM/DD'</code></td></tr>
            <tr><td>防止重复请求自动取消</td><td><code>requestOptions.ignoreCancelToken: false</code>（相同 method+url+data 自动取消上一次）</td></tr>
            <tr><td>关闭 GET 自动重试</td><td><code>requestOptions.retryRequest: { isOpenRetry: false }</code></td></tr>
            <tr><td>调整重试次数与间隔</td><td><code>requestOptions.retryRequest: { count: 3, waitTime: 500 }</code></td></tr>
            <tr><td>携带 Token</td><td><code>requestOptions.withToken: true</code>，Token 从 localStorage.TOKEN__ 读取</td></tr>
            <tr><td>自定义 Token 方案</td><td><code>authenticationScheme: 'Bearer'</code> + <code>withToken: true</code></td></tr>
            <tr><td>取得原生响应头</td><td><code>requestOptions.isReturnNativeResponse: true</code></td></tr>
            <tr><td>跳过响应 transform</td><td><code>requestOptions.isTransformResponse: false</code>（返回原始 { m, d, e }）</td></tr>
            <tr><td>全局换请求头</td><td><code>headers: { 'X-Tenant-Id': 'xxx' }</code></td></tr>
            <tr><td>上传/下载文件</td><td>上传用 <code>defHttp.uploadFile</code>；下载配置 <code>responseType: 'blob'</code> + <code>isReturnNativeResponse: true</code></td></tr>
            <tr><td>跨域带 Cookie</td><td><code>withCredentials: true</code></td></tr>
            <tr><td>自定义响应判定逻辑</td><td><code>transform: { transformResponseHook(res, options) { ... } }</code> 替换内置 transform</td></tr>
            <tr><td>追加自定义拦截器</td><td><code>createAxios(...)</code> 后调用 <code>instance.getAxios().interceptors.request.use(...)</code></td></tr>
            <tr><td>替换请求参数序列化</td><td><code>paramsSerializer</code>（Axios 原生透传）</td></tr>
            <tr><td>自定义 HTTP adapter</td><td><code>adapter</code>（Axios 原生透传，可用于 mock 或 node 适配）</td></tr>
            <tr><td>代理转发</td><td><code>proxy</code>（Axios 原生透传）</td></tr>
            <tr><td>单次请求覆盖全局配置</td><td>调用方法时传入第二参数：<code>defHttp.get(config, { withToken: true, ignoreCancelToken: false })</code></td></tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive } from 'vue';
import { ElMessage } from 'element-plus';
import { httpDemoApi } from '@/api/demo-http';

const localImportCode = `import { defHttp } from '@/utils/http/axios';
// defHttp.get/post/put/delete/uploadFile/setHeader/getAxios`;

const remoteImportCode = `import { defHttp } from 'crm-base/JDHttp';`;

const usageCode = `// GET
const user = await defHttp.get({ url: '/api/user/1' });

// POST
await defHttp.post({
  url: '/api/user',
  data: { name: 'phil', email: 'phil@example.com' },
});

// 上传文件（自动 FormData）
await defHttp.uploadFile(
  { url: '/api/upload' },
  { file, data: { folder: 'sp_mall' } }
);`;

const loading = reactive({
  get: false,
  post: false,
  serverError: false,
  bizError: false,
  slow: false,
  upload: false,
});

const results = reactive<Record<string, any>>({
  get: null,
  post: null,
  upload: null,
});

const errors = reactive<Record<string, any>>({
  error: null,
  slow: null,
});

let slowController: AbortController | null = null;

const formatResult = (val: any) => {
  if (val === null || val === undefined) return '';
  if (typeof val === 'string') return val;
  try {
    return JSON.stringify(val, null, 2);
  } catch {
    return String(val);
  }
};

const runGet = async () => {
  loading.get = true;
  errors.error = null;
  try {
    const data = await httpDemoApi.getUser(1);
    results.get = data;
    ElMessage.success('GET 请求成功');
  } catch (e) {
    errors.error = e;
  } finally {
    loading.get = false;
  }
};

const runPost = async () => {
  loading.post = true;
  errors.error = null;
  try {
    const data = await httpDemoApi.createUser({
      name: 'phil',
      email: 'phil@example.com',
    });
    results.post = data;
    ElMessage.success('POST 请求成功');
  } catch (e) {
    errors.error = e;
  } finally {
    loading.post = false;
  }
};

const runServerError = async () => {
  loading.serverError = true;
  errors.error = null;
  try {
    await httpDemoApi.triggerServerError();
  } catch (e) {
    errors.error = e;
  } finally {
    loading.serverError = false;
  }
};

const runBizError = async () => {
  loading.bizError = true;
  errors.error = null;
  try {
    await httpDemoApi.triggerBizError();
  } catch (e) {
    errors.error = e;
  } finally {
    loading.bizError = false;
  }
};

const startSlow = async () => {
  loading.slow = true;
  errors.slow = null;
  slowController = new AbortController();
  try {
    const data = await httpDemoApi.fetchSlow(slowController.signal);
    results.get = data;
    ElMessage.success('慢请求完成');
  } catch (e: any) {
    errors.slow = e?.code === 'ERR_CANCELED' || e?.name === 'CanceledError'
      ? '请求已被 AbortController 取消'
      : e;
  } finally {
    loading.slow = false;
    slowController = null;
  }
};

const cancelSlow = () => {
  slowController?.abort();
};

const handleUpload = async (file: File) => {
  loading.upload = true;
  errors.error = null;
  try {
    const data = await httpDemoApi.upload(file);
    results.upload = data;
    ElMessage.success('上传成功');
  } catch (e) {
    errors.error = e;
  } finally {
    loading.upload = false;
  }
  return false;
};
</script>

<style scoped lang="less">
.http-demo {
  padding: 24px 32px 48px;
  max-width: 1200px;
  margin: 0 auto;
  background: #f7f8fa;
  min-height: 100vh;
}

.demo-page-head {
  padding-bottom: 20px;
  margin-bottom: 24px;
  border-bottom: 1px solid #ebeef5;

  h1 {
    font-size: 22px;
    color: #1f1f1f;
    margin: 0 0 8px;
    font-weight: 600;
    padding-left: 12px;
    position: relative;

    &::before {
      content: '';
      position: absolute;
      left: 0;
      top: 2px;
      bottom: 2px;
      width: 4px;
      background: linear-gradient(180deg, #409eff 0%, #337ecc 100%);
      border-radius: 2px;
    }
  }

  p {
    font-size: 13px;
    color: #8c8c8c;
    margin: 0;
    padding-left: 12px;
  }
}

.mf-hint {
  margin-bottom: 20px;

  code {
    background: rgba(103, 194, 58, 0.12);
    color: #67c23a;
    padding: 1px 6px;
    border-radius: 3px;
    font-family: 'Monaco', monospace;
    font-size: 12px;
  }
}

.code-section {
  display: flex;
  flex-direction: column;
  gap: 16px;
  margin-bottom: 20px;
}

.code-alert {
  margin: 0;
}

.mac-window {
  background: #1e1e1e;
  border-radius: 10px;
  box-shadow: 0 12px 32px rgba(0, 0, 0, 0.28), 0 2px 6px rgba(0, 0, 0, 0.18);
  overflow: hidden;
  border: 1px solid #0a0a0a;
}

.mac-window__titlebar {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 9px 14px;
  background: linear-gradient(180deg, #3a3a3c 0%, #2c2c2e 100%);
  border-bottom: 1px solid #000;
  user-select: none;
}

.mac-window__lights {
  display: flex;
  gap: 8px;
  flex-shrink: 0;
}

.mac-window__light {
  width: 12px;
  height: 12px;
  border-radius: 50%;
  display: inline-block;
  box-shadow: inset 0 0 0 0.5px rgba(0, 0, 0, 0.4);

  &--red {
    background: #ff5f57;
  }
  &--yellow {
    background: #febc2e;
  }
  &--green {
    background: #28c840;
  }
}

.mac-window__title {
  flex: 1;
  text-align: center;
  color: #c7c7c7;
  font-size: 12px;
  font-family: -apple-system, BlinkMacSystemFont, 'SF Pro Text', sans-serif;
  letter-spacing: 0.3px;
}

.mac-window__spacer {
  width: 48px;
  flex-shrink: 0;
}

.mac-window__body {
  margin: 0;
  padding: 16px 20px;
  color: #f0f0f0;
  font-family: 'Monaco', 'Menlo', 'SF Mono', monospace;
  font-size: 13px;
  line-height: 1.75;
  overflow-x: auto;
  white-space: pre;
  background: #1e1e1e;
  min-height: 60px;
}

.demo-body {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.demo-card {
  background: #ffffff;
  border: 1px solid #ebeef5;
  border-radius: 10px;
  padding: 20px 24px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05), 0 4px 12px rgba(0, 0, 0, 0.03);
  transition: box-shadow 0.2s, border-color 0.2s;

  &:hover {
    box-shadow: 0 2px 6px rgba(0, 0, 0, 0.06), 0 8px 24px rgba(0, 0, 0, 0.05);
    border-color: #d9e2ec;
  }
}

.demo-card-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
  padding-bottom: 12px;
  border-bottom: 1px solid #f0f2f5;

  .card-title-wrap {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  h3 {
    font-size: 15px;
    color: #1f1f1f;
    margin: 0;
    font-weight: 600;
    position: relative;
    padding-left: 10px;

    &::before {
      content: '';
      position: absolute;
      left: 0;
      top: 3px;
      bottom: 3px;
      width: 3px;
      background: #409eff;
      border-radius: 1.5px;
    }
  }
}

.demo-actions {
  display: flex;
  gap: 12px;
  flex-wrap: wrap;
}

.demo-hint {
  margin-top: 12px;
  font-size: 12px;
  color: #606266;
  line-height: 1.7;
  background: linear-gradient(180deg, #f5f7fa 0%, #f0f4f8 100%);
  padding: 10px 14px;
  border-radius: 6px;
  border-left: 3px solid #409eff;
}

.demo-result {
  margin-top: 16px;
  display: flex;
  flex-direction: column;
  gap: 6px;

  .result-label {
    font-size: 12px;
    color: #303133;
    font-weight: 600;
  }

  .result-code {
    margin: 0;
    background: #1f1f1f;
    color: #f0f0f0;
    padding: 12px 14px;
    border-radius: 6px;
    font-family: 'Monaco', 'Menlo', monospace;
    font-size: 12px;
    line-height: 1.6;
    overflow-x: auto;
    white-space: pre-wrap;
    word-break: break-all;
  }
}

.prop-list {
  list-style: none;
  padding: 0;
  margin: 0;

  li {
    padding: 9px 0;
    border-bottom: 1px solid #f5f7fa;
    font-size: 13px;
    color: #303133;
    line-height: 1.6;
    transition: background 0.15s;

    &:hover {
      background: #fafcff;
    }

    &:last-child {
      border-bottom: 0;
    }

    code {
      display: inline-block;
      min-width: 220px;
      background: #ecf5ff;
      color: #1b6dc1;
      padding: 2px 8px;
      border-radius: 3px;
      font-family: 'Monaco', monospace;
      font-size: 12px;
      margin-right: 12px;
    }
  }
}

.opt-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 8px;
  font-size: 12px;

  th,
  td {
    border: 1px solid #ebeef5;
    padding: 9px 11px;
    text-align: left;
    vertical-align: middle;
    line-height: 1.6;
  }

  th {
    background: linear-gradient(180deg, #f5f7fa 0%, #eef2f7 100%);
    color: #303133;
    font-weight: 600;
  }

  td {
    color: #606266;
  }

  tr:hover td {
    background: #fafcff;
  }

  td:first-child {
    color: #1f1f1f;
  }

  code {
    background: #ecf5ff;
    color: #1b6dc1;
    padding: 1px 6px;
    border-radius: 3px;
    font-family: 'Monaco', monospace;
    font-size: 11px;
    white-space: nowrap;
  }
}
</style>
