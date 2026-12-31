<template>
  <div class="introduce-container">
    <!-- 项目介绍头部 -->
    <div class="header-section">
      <h1>CRM Base 项目介绍</h1>
      <p class="subtitle">基于 MF 模块联邦的基座项目，提供统一的组件库和开发规范</p>
    </div>

    <!-- 技术栈介绍 -->
    <div class="tech-stack-section">
      <h2>技术栈</h2>
      <div class="tech-grid">
        <div class="tech-item">
          <h3>前端框架</h3>
          <p>Vue 3.5+ with Composition API</p>
        </div>
        <div class="tech-item">
          <h3>模块联邦</h3>
          <p>@phil/vite-plugin-federation</p>
        </div>
        <div class="tech-item">
          <h3>UI 组件库</h3>
          <p>Element Plus 2.11+</p>
        </div>
        <div class="tech-item">
          <h3>构建工具</h3>
          <p>Vite 4.5+</p>
        </div>
        <div class="tech-item">
          <h3>样式预处理</h3>
          <p>Less / Sass</p>
        </div>
        <div class="tech-item">
          <h3>类型系统</h3>
          <p>TypeScript</p>
        </div>
      </div>
    </div>

    <!-- 组件 / 枚举 / 工具方法：左导航 + 右详情 -->
    <div class="docs-section">
      <h2>组件 / 枚举 / 工具方法</h2>
      <p class="section-desc">
        左侧选择条目，右侧查看对应的使用示例与说明；组件 / 枚举 / 工具方法均已通过模块联邦暴露。
      </p>
      <el-container class="docs-layout">
        <el-aside width="220px" class="docs-sider">
          <el-menu :default-active="activeKey" @select="(index) => (activeKey = index)">
            <el-menu-item-group
              v-for="g in docGroups"
              :key="g.title"
              :title="g.title"
            >
              <el-menu-item
                v-for="item in g.items"
                :key="item.key"
                :index="item.key"
              >
                {{ item.label }}
              </el-menu-item>
            </el-menu-item-group>
          </el-menu>
        </el-aside>

        <el-main class="docs-content">
          <!-- JDButton -->
          <div v-if="activeKey === 'jd-button'" class="component-card">
            <h3>JDButton 按钮组件</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code><JDButton type="primary" size="large">主要按钮</JDButton></code></pre>

            <h4>支持的属性</h4>
            <ul>
              <li><code>type</code> - 按钮类型: primary / success / warning / danger / info</li>
              <li><code>size</code> - 按钮尺寸: large / default / small</li>
              <li><code>loading</code> - 加载状态: boolean</li>
              <li><code>disabled</code> - 禁用状态: boolean</li>
              <li><code>plain</code> - 朴素按钮: boolean</li>
              <li><code>round</code> - 圆角按钮: boolean</li>
              <li><code>circle</code> - 圆形按钮: boolean</li>
            </ul>
          </div>
          <div class="example-section">
            <h4>示例</h4>
            <JDButton type="primary">主要按钮</JDButton>
            <JDButton type="success">成功按钮</JDButton>
            <JDButton type="warning">警告按钮</JDButton>
            <JDButton type="danger">危险按钮</JDButton>
          </div>
        </div>
      </div>

          <!-- JDTable -->
          <div v-else-if="activeKey === 'jd-table'" class="component-card">
        <h3>JDTable 表格组件</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code><JDTable
  :columns="columns"
  :data="tableData"
  :pagination="paginationConfig"
  @page-change="handlePageChange"
/></code></pre>

            <h4>主要属性</h4>
            <ul>
              <li><code>columns</code> - 表格列配置: BasicColumns[]</li>
              <li><code>data</code> - 表格数据: Recordable[]</li>
              <li><code>api</code> - 数据获取函数: Function</li>
              <li><code>formConfig</code> - 搜索表单配置: FormProps</li>
              <li><code>pagination</code> - 分页配置: object</li>
              <li><code>loading</code> - 加载状态: boolean</li>
              <li><code>border</code> - 纵向边框: boolean</li>
              <li><code>stripe</code> - 斑马纹: boolean</li>
              <li><code>fit</code> - 宽度自适应: boolean</li>
              <li><code>show-overflow-tooltip</code> - 超出隐藏提示: boolean</li>
            </ul>
          </div>
          <div class="example-section">
            <h4>列配置示例</h4>
            <pre><code>const columns = [
  {
    prop: 'name',
    label: '姓名',
    width: 120
  },
  {
    prop: 'age',
    label: '年龄',
    sortable: true
  },
  {
    prop: 'action',
    label: '操作',
    fixed: 'right',
    width: 150,
    list: [
      { label: '编辑', type: 'primary' },
      { label: '删除', type: 'danger' }
    ]
  }
]</code></pre>
          </div>
        </div>
      </div>

          <!-- JDForm -->
          <div v-else-if="activeKey === 'jd-form'" class="component-card">
        <h3>JDForm 表单组件</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code><JDForm
  :schemas="formSchemas"
  @submit="handleSubmit"
  @reset="handleReset"
/></code></pre>

            <h4>主要属性</h4>
            <ul>
              <li><code>schemas</code> - 表单项配置: FormSchema[]</li>
              <li><code>labelWidth</code> - 标签宽度: string | number</li>
              <li><code>layout</code> - 表单布局: horizontal | vertical | inline</li>
              <li><code>showActionButtonGroup</code> - 显示操作按钮: boolean</li>
              <li><code>showSubmitButton</code> - 显示提交按钮: boolean</li>
              <li><code>showResetButton</code> - 显示重置按钮: boolean</li>
              <li><code>submitButtonOptions</code> - 提交按钮配置: object</li>
              <li><code>resetButtonOptions</code> - 重置按钮配置: object</li>
            </ul>
          </div>
          <div class="example-section">
            <h4>表单项配置示例</h4>
            <pre><code>const formSchemas = [
  {
    field: 'name',
    label: '姓名',
    component: 'Input',
    required: true,
    colProps: { span: 12 }
  },
  {
    field: 'gender',
    label: '性别',
    component: 'Select',
    componentProps: {
      options: [
        { label: '男', value: 'male' },
        { label: '女', value: 'female' }
      ]
    }
  },
  {
    field: 'birthday',
    label: '生日',
    component: 'DatePicker',
    componentProps: {
      format: 'YYYY-MM-DD'
    }
  }
]</code></pre>
          </div>
        </div>
      </div>

          <!-- JDModal -->
          <div v-else-if="activeKey === 'jd-modal'" class="component-card">
        <h3>JDModal 模态框组件</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code><JDModal
  v-model="visible"
  title="模态框标题"
  @ok="handleOk"
  @cancel="handleCancel"
>
  模态框内容
</JDModal></code></pre>

            <h4>主要属性</h4>
            <ul>
              <li><code>modelValue</code> - 显示状态: boolean</li>
              <li><code>title</code> - 标题: string</li>
              <li><code>width</code> - 宽度: string | number</li>
              <li><code>top</code> - 距离顶部: string</li>
              <li><code>fullscreen</code> - 全屏: boolean</li>
              <li><code>draggable</code> - 可拖拽: boolean</li>
              <li><code>showClose</code> - 显示关闭按钮: boolean</li>
              <li><code>closeOnClickModal</code> - 点击遮罩关闭: boolean</li>
              <li><code>showFooter</code> - 显示底部: boolean</li>
              <li><code>okText</code> - 确认按钮文字: string</li>
              <li><code>cancelText</code> - 取消按钮文字: string</li>
            </ul>
          </div>
        </div>
      </div>

          <!-- JDPage -->
          <div v-else-if="activeKey === 'jd-page'" class="component-card">
        <h3>JDPage 页面布局组件</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code><JDPage title="页面标题">
  <template #headerContent>
    自定义头部内容
  </template>
页面主体内容
</JDPage></code></pre>

            <h4>主要属性</h4>
            <ul>
              <li><code>title</code> - 页面标题: string</li>
              <li><code>showBack</code> - 显示返回按钮: boolean</li>
              <li><code>loading</code> - 加载状态: boolean</li>
              <li><code>ghost</code> - 幽灵模式: boolean</li>
            </ul>
          </div>
        </div>
      </div>

          <!-- JDMenu -->
          <div v-else-if="activeKey === 'jd-menu'" class="component-card">
        <h3>JDMenu 导航菜单组件</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code>
          <JDMenu :menus="menuList" :collapsed="collapsed" @select="handleMenuSelect" />
        </code></pre>

            <h4>主要属性</h4>
            <ul>
              <li><code>menus</code> - 菜单数据: Menu[]</li>
              <li><code>collapsed</code> - 折叠状态: boolean</li>
              <li><code>theme</code> - 主题: light | dark</li>
              <li><code>mode</code> - 模式: vertical | horizontal</li>
              <li><code>accordion</code> - 手风琴模式: boolean</li>
            </ul>
          </div>
        </div>
      </div>

          <!-- MpLayout -->
          <div v-else-if="activeKey === 'mp-layout'" class="component-card">
        <h3>MpLayout 布局组件</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code>
          <MpLayout :menus="menuList" :userInfo="userInfo" :collapsed="collapsed">
            <router-view />
          </MpLayout>
        </code></pre>

            <h4>主要属性</h4>
            <ul>
              <li><code>menus</code> - 菜单数据: Menu[]</li>
              <li><code>userInfo</code> - 用户信息: object</li>
              <li><code>collapsed</code> - 侧边栏折叠: boolean</li>
              <li><code>showTabs</code> - 显示标签页: boolean</li>
              <li><code>fixedHeader</code> - 固定头部: boolean</li>
              <li><code>fixedSider</code> - 固定侧边栏: boolean</li>
            </ul>
          </div>
        </div>
      </div>

          <!-- JdRichText -->
          <div v-else-if="activeKey === 'jd-richtext'" class="component-card">
        <h3>JdRichText 富文本组件</h3>
        <div class="component-content richtext-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code>&lt;JdRichText v-model="richTextHtml" :height="300" /&gt;</code></pre>

            <h4>主要属性</h4>
            <ul>
              <li><code>modelValue</code> - HTML 内容（支持 v-model）: string</li>
              <li><code>tools</code> - 工具栏布局: full / simple / mini / mfull / skin1（默认 skin1）</li>
              <li><code>skin</code> - 皮肤: default / nostyle / o2007blue / o2007silver / vista（默认 default）</li>
              <li><code>height</code> - 编辑器高度: number（默认 300）</li>
              <li><code>placeholder</code> - 占位文本: string</li>
              <li><code>cleanPaste</code> - 粘贴清理模式: 0 / 1 / 2（默认 2）</li>
              <li><code>uploadImgUrl</code> - 自定义图片上传页 URL: string</li>
              <li><code>uploadVideoUrl</code> - 自定义视频上传页 URL: string</li>
            </ul>

            <h4>暴露方法（ref 调用）</h4>
            <ul>
              <li><code>getHtml()</code> - 获取编辑器 HTML 源码</li>
              <li><code>setHtml(html)</code> - 设置编辑器 HTML 源码</li>
              <li><code>getEditor()</code> - 获取底层 xheditor 实例</li>
              <li><code>destroy()</code> - 销毁编辑器</li>
            </ul>
          </div>
          <div class="example-section richtext-example">
            <h4>示例</h4>
            <JdRichText ref="richTextRef" v-model="richTextHtml" :height="240" placeholder="请输入内容…" />
            <div class="richtext-output">
              <div class="output-header">
                <span>编辑后获取到的内容（点击「获取内容」按钮更新）</span>
                <JDButton type="primary" size="small" @click="handleGetRichText">获取内容</JDButton>
              </div>
              <pre class="output-pre"><code>{{ richTextOutput || '（暂无内容）' }}</code></pre>
            </div>
          </div>
        </div>
      </div>

          <!-- JdCropper -->
          <div v-else-if="activeKey === 'jd-cropper'" class="component-card">
        <h3>JdCropper 图片裁剪组件</h3>
        <div class="component-content richtext-content">
          <div class="props-section">
            <h4>基础用法</h4>
            <pre><code>&lt;JdCropper
  :options="cropperOptions"
  :disabled="false"
  @submit="handleCropperSubmit"
  @cancel="handleCropperCancel"
/&gt;</code></pre>

            <h4>主要属性</h4>
            <ul>
              <li><code>options</code> - 裁剪 / 上传配置: object</li>
              <li><code>disabled</code> - 是否禁用: boolean（默认 false）</li>
            </ul>

            <h4>options 常用字段</h4>
            <ul>
              <li><code>uploadType</code> - 布局: original / leftRight（默认）/ topBottom</li>
              <li><code>fixedNumber</code> - 裁剪框宽高比例: number[]（默认 [1,1]）</li>
              <li><code>autoCropWidth / autoCropHeight</code> - 自动裁剪框宽高: number（默认 100）</li>
              <li><code>imgTypesLimit</code> - 允许的图片扩展名: string</li>
              <li><code>maxSize</code> - 图片大小上限（MB）: number（默认 2）</li>
              <li><code>imgFolder</code> - 上传文件夹: string（默认 sp_mall）</li>
              <li><code>uploadUrl</code> - 自定义上传地址（缺省走 env）: string</li>
              <li><code>initImgUrl</code> - 初始图片地址: string</li>
              <li><code>content</code> - 文案内容: string</li>
            </ul>

            <h4>事件</h4>
            <ul>
              <li><code>submit</code> - 裁剪上传完成，返回上传响应对象（含 fullPath）</li>
              <li><code>cancel</code> - 用户取消</li>
            </ul>

            <h4>暴露方法（ref 调用）</h4>
            <ul>
              <li><code>showImg(url)</code> - 外部设置展示图地址（leftRight/topBottom）</li>
            </ul>
          </div>
          <div class="example-section richtext-example">
            <h4>在线演示（可切换布局 / 比例 / 禁用）</h4>
            <div class="cropper-controls">
              <span class="ctrl-label">布局：</span>
              <el-radio-group v-model="cropperLayout" size="small">
                <el-radio-button label="leftRight">左右</el-radio-button>
                <el-radio-button label="topBottom">上下</el-radio-button>
                <el-radio-button label="original">原始</el-radio-button>
              </el-radio-group>

              <span class="ctrl-label">比例：</span>
              <el-radio-group v-model="cropperRatio" size="small">
                <el-radio-button label="1:1">1:1</el-radio-button>
                <el-radio-button label="16:9">16:9</el-radio-button>
                <el-radio-button label="4:3">4:3</el-radio-button>
                <el-radio-button label="free">自由</el-radio-button>
              </el-radio-group>

              <JDButton
                size="small"
                :type="cropperDisabled ? 'danger' : 'info'"
                @click="cropperDisabled = !cropperDisabled"
              >
                {{ cropperDisabled ? '已禁用（点击启用）' : '已启用（点击禁用）' }}
              </JDButton>

              <JDButton type="primary" size="small" @click="handleCropperShowImg">
                showImg 设置展示图
              </JDButton>
            </div>

            <JdCropper
              :key="cropperKey"
              ref="cropperRef"
              :options="cropperOptions"
              :disabled="cropperDisabled"
              @submit="handleCropperSubmit"
              @cancel="handleCropperCancel"
            />
            <div class="richtext-output">
              <div class="output-header">
                <span>上传结果（submit 事件实时更新）</span>
                <JDButton type="primary" size="small" @click="handleGetCropper">获取结果</JDButton>
              </div>
              <pre class="output-pre"><code>{{ cropperOutput || '（暂无内容）' }}</code></pre>
            </div>

            <h4>各使用方式代码示例</h4>

            <h5>1. leftRight 布局（左缩略图 + 右文案，默认）</h5>
            <pre><code>&lt;JdCropper
  :options="{ uploadType: 'leftRight', fixedNumber: [16, 9], content: '建议尺寸 320×180' }"
  @submit="handleSubmit"
/&gt;</code></pre>

            <h5>2. topBottom 布局（上预览 + 下按钮）</h5>
            <pre><code>&lt;JdCropper
  :options="{ uploadType: 'topBottom', fixedNumber: [4, 3], autoCropWidth: 200, autoCropHeight: 150 }"
  @submit="handleSubmit"
/&gt;</code></pre>

            <h5>3. original 布局（仅上传按钮，点开裁剪弹窗）</h5>
            <pre><code>&lt;JdCropper
  :options="{ uploadType: 'original', fixedNumber: [1, 1] }"
  @submit="handleSubmit"
/&gt;</code></pre>

            <h5>4. 1:1 头像裁剪（固定比例 + 固定截图框）</h5>
            <pre><code>&lt;JdCropper
  :options="{
    uploadType: 'leftRight',
    fixedNumber: [1, 1],
    fixedBox: true,        // 固定截图框大小不可拖拽缩放
    autoCropWidth: 120,
    autoCropHeight: 120,
    enlarge: 2,            // 输出 2 倍图，保证清晰度
    content: '头像建议 240×240'
  }"
  @submit="handleSubmit"
/&gt;</code></pre>

            <h5>5. 自由比例（关闭 fixed，可任意拉伸裁剪框）</h5>
            <pre><code>&lt;JdCropper
  :options="{ uploadType: 'leftRight', fixed: false, centerBox: true }"
  @submit="handleSubmit"
/&gt;</code></pre>

            <h5>6. 通过 ref 调用 showImg 外部设置展示图</h5>
            <pre><code>&lt;JdCropper ref="cropperRef" :options="{ uploadType: 'leftRight' }" @submit="handleSubmit" /&gt;
&lt;JDButton @click="cropperRef?.showImg('https://i1.mallcoo.cn/xxx.png')"&gt;设置展示图&lt;/JDButton&gt;</code></pre>

            <h5>7. disabled 禁用（仅展示，不可选图/裁剪/删除）</h5>
            <pre><code>&lt;JdCropper :options="opts" :disabled="true" @submit="handleSubmit" /&gt;</code></pre>

            <h5>8. 自定义上传地址与文件夹（不走 env）</h5>
            <pre><code>&lt;JdCropper
  :options="{
    uploadType: 'leftRight',
    uploadUrl: 'https://upload3.mallcoo.cn/UpLoad/UpLoadBase64',
    imgFolder: 'sp_avatar',
    imgTypesLimit: '.png,.jpg,.jpeg',
    maxSize: 5
  }"
  @submit="handleSubmit"
/&gt;</code></pre>

            <h5>9. 联邦远程引入（模块联邦）</h5>
            <pre><code>// 宿主应用
const JdCropper = defineAsyncComponent(() =&gt; import('crm-base/JDCropper'));</code></pre>
          </div>
        </div>
      </div>

          <!-- copyText 复制（交互演示） -->
          <div v-else-if="activeKey === 'util-copytext'" class="component-card">
        <h3>copyText 复制到剪贴板</h3>
        <div class="component-content richtext-content">
          <div class="props-section">
            <h4>方法签名</h4>
            <pre><code>copyText(text: string, successMsg?: string, errorMsg?: string): Promise&lt;boolean&gt;</code></pre>

            <h4>说明</h4>
            <ul>
              <li>基于 <code>vue-clipboard3</code>，成功 / 失败均通过 <code>ElMessage</code> 自动提示</li>
              <li><code>text</code> 为空时提示「复制内容为空」警告，不写入剪贴板</li>
              <li>非 HTTPS / Clipboard API 不可用时自动回退 <code>execCommand</code>，尽量保证可用</li>
              <li>返回 <code>Promise&lt;boolean&gt;</code>，调用方可 await 后按结果分支处理</li>
            </ul>

            <h4>引用方式</h4>
            <pre><code>// 本项目内
import { copyText } from '@/utils';

// 宿主应用（模块联邦，经 JDUtils 暴露）
import { copyText } from 'crm-base/JDUtils';</code></pre>
          </div>
          <div class="example-section richtext-example">
            <h4>示例</h4>
            <div class="copy-demo">
              <div class="copy-row">
                <span class="row-label">1. 基础用法（默认提示）：</span>
                <span class="copy-text">{{ copyLink }}</span>
                <JDButton type="primary" size="small" @click="handleCopyBasic">复制链接</JDButton>
              </div>

              <div class="copy-row">
                <span class="row-label">2. 自定义提示文案：</span>
                <span class="copy-text">{{ copyOrderNo }}</span>
                <JDButton type="primary" size="small" @click="handleCopyCustomMsg">复制单号</JDButton>
              </div>

              <div class="copy-row">
                <span class="row-label">3. await 判断结果：</span>
                <JDButton type="primary" size="small" @click="handleCopyAwait">复制并查看结果</JDButton>
                <span class="copy-result">{{ copyAsyncResult || '（点击按钮后显示）' }}</span>
              </div>

              <div class="copy-row">
                <span class="row-label">4. 空内容（警告提示）：</span>
                <JDButton type="info" size="small" @click="handleCopyEmpty">复制空文本</JDButton>
              </div>
            </div>
          </div>
        </div>
          </div>

          <!-- CouponType 券类型 -->
          <div v-else-if="activeKey === 'enum-coupon-type'" class="component-card">
            <h3>CouponType 券类型</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>取值表</h4>
            <ul>
              <li><code>CouponType.None = 0</code> - 占位（不展示在下拉）</li>
              <li><code>CouponType.Vouchers = 1</code> - 代金券</li>
              <li><code>CouponType.DiscountCoupon = 2</code> - 折扣券</li>
              <li><code>CouponType.ExchangeVoucher = 3</code> - 兑换券</li>
              <li><code>CouponType.Coupon = 4</code> - 优惠券</li>
              <li><code>CouponType.ParkingTicket = 5</code> - 停车券</li>
              <li><code>CouponType.BuyCoupons = 6</code> - 团购券</li>
              <li><code>CouponType.EntranceVoucher = 7</code> - 入场券</li>
            </ul>
            <pre><code>import { CouponType, CouponTypeLabel, CouponTypeOptions } from '@/enums';
// 宿主应用（模块联邦）：import { CouponType, CouponTypeOptions } from 'crm-base/JDEnums';

CouponTypeLabel[CouponType.Vouchers];   // '代金券'
CouponTypeOptions;                       // [{ label: '代金券', value: 1 }, ...]（已过滤 None）</code></pre>
          </div>
          <div class="example-section">
            <h4>CouponTypeOptions 渲染</h4>
            <div class="tag-list">
              <el-tag v-for="item in couponTypeTags" :key="item.value" type="info" class="enum-tag">
                {{ item.value }} · {{ item.label }}
              </el-tag>
            </div>
          </div>
        </div>
      </div>

          <!-- formatImgUrl 格式化图片地址 -->
          <div v-else-if="activeKey === 'util-formatimgurl'" class="component-card">
            <h3>formatImgUrl 格式化图片地址</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>签名</h4>
            <pre><code>formatImgUrl(imgPath, value, width?, height?, type?, quality=100, folder='png'): string</code></pre>
            <ul>
              <li><code>type</code> - 0 等比缩放 / 1 裁剪 / 2 补白 / 3 以宽度等比 / 4 以高度等比</li>
            </ul>
            <pre><code>formatImgUrl('https://i1.mallcoo.cn', 'M00/00/00/wKgB91aB', 200, 200, 3);</code></pre>
          </div>
          <div class="example-section">
            <h4>在线演示</h4>
            <div class="utils-row">
              <span class="row-label">原图路径：</span>
              <el-input v-model="fmtImgBase" size="small" style="width: 220px" />
            </div>
            <div class="utils-row">
              <span class="row-label">宽 × 高：</span>
              <el-input-number v-model="fmtImgWidth" size="small" :min="10" :step="50" controls-position="right" />
              <el-input-number v-model="fmtImgHeight" size="small" :min="10" :step="50" controls-position="right" />
            </div>
            <div class="utils-result">{{ fmtImgResult }}</div>
          </div>
        </div>
      </div>

          <!-- isNullOrEmpty 判空 -->
          <div v-else-if="activeKey === 'util-isnullorempty'" class="component-card">
        <h3>isNullOrEmpty 判空</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>签名</h4>
            <pre><code>isNullOrEmpty(value: any): boolean</code></pre>
            <p>对 null/undefined/空串/纯空格/'null'/'undefined'（忽略大小写）均判为空。</p>
          </div>
          <div class="example-section">
            <h4>在线演示</h4>
            <div class="utils-row">
              <span class="row-label">输入值：</span>
              <el-input v-model="isNullInput" size="small" style="width: 220px" placeholder="试试输入空格、null、undefined" />
              <span class="utils-result">isNullOrEmpty =&gt; {{ isNullResult }}</span>
            </div>
          </div>
        </div>
      </div>

          <!-- isFunction 判断函数 -->
          <div v-else-if="activeKey === 'util-isfunction'" class="component-card">
        <h3>isFunction 判断函数</h3>
        <div class="component-content">
          <div class="props-section">
            <pre><code>isFunction(val): boolean  // typeof val === 'function'
isFunction(() =&gt; {});  // true
isFunction('hello');   // false</code></pre>
          </div>
        </div>
      </div>

          <!-- deepClone 深拷贝 -->
          <div v-else-if="activeKey === 'util-deepclone'" class="component-card">
        <h3>deepClone 深拷贝</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>导出</h4>
            <ul>
              <li><code>deepClone(value)</code> - 深拷贝</li>
              <li><code>deepCloneWithCircular(value)</code> - 支持循环引用（默认导出）</li>
              <li><code>fastDeepClone(value)</code> - 基于 JSON 的快速深拷贝（无函数/循环）</li>
            </ul>
          </div>
          <div class="example-section">
            <h4>在线演示（修改副本不影响原对象）</h4>
            <JDButton type="primary" size="small" @click="handleDeepClone">执行深拷贝并修改副本</JDButton>
            <pre class="output-pre"><code>{{ cloneLog || '（点击按钮查看结果）' }}</code></pre>
          </div>
        </div>
      </div>

          <!-- debounce / throttle 防抖与节流 -->
          <div v-else-if="activeKey === 'util-debounce'" class="component-card">
        <h3>debounce / throttle 防抖与节流</h3>
        <div class="component-content">
          <div class="props-section">
            <h4>导出</h4>
            <ul>
              <li><code>debounce(fn, delay=300)</code> - 尾调用防抖</li>
              <li><code>debounceImmediate(fn, delay=300, immediate=true)</code> - 立即执行防抖</li>
              <li><code>debounceWithCancel(fn, delay)</code> - 带 cancel 的防抖</li>
              <li><code>throttle(fn, delay)</code> - 节流</li>
              <li><code>throttleImmediate(fn, delay)</code> - 立即执行节流</li>
              <li><code>throttleWithCancel(fn, delay)</code> - 带 cancel 的节流</li>
            </ul>
            <pre><code>const run = debounce(() =&gt; { ... }, 600);
// useDebouncedRef / useDebounce：ref 与函数式防抖组合式封装</code></pre>
          </div>
          <div class="example-section">
            <h4>在线对比（连续点击按钮，600ms 窗口）</h4>
            <div class="utils-row">
              <JDButton type="primary" size="small" @click="handleDebounceClick">防抖点击</JDButton>
              <JDButton type="success" size="small" @click="handleThrottleClick">节流点击</JDButton>
              <JDButton type="info" size="small" @click="handleResetClick">重置计数</JDButton>
            </div>
            <div class="utils-result">
              点击次数：{{ clickCount }} ｜ 防抖执行：{{ debounceCount }} ｜ 节流执行：{{ throttleCount }}
            </div>
            <p class="utils-tip">快速连点：防抖只在停歇后执行 1 次；节流每 600ms 至多执行 1 次。</p>
          </div>
        </div>
      </div>
        </el-main>
      </el-container>
    </div>

    <!-- 模块联邦配置 -->
    <div class="federation-section">
      <h2>模块联邦配置</h2>
      <div class="config-card">
        <h3>暴露的模块</h3>
        <pre><code>// vite.config.ts
        federation({
        name: 'crm-base',
        filename: 'remoteEntry.js',
        exposes: {
        './JDHttp': './src/http/index',
        './JDTable': './src/components/jd-table/BasicTable.vue',
        './JDForm': './src/components/jd-form/BasicForm.vue',
        './JDButton': './src/components/jd-button/BasicButton.vue',
        './JDModal': './src/components/jd-modal/BasicModal.vue',
        './JDPage': './src/components/jd-page/BasicPage.vue',
        './JDMenu': './src/components/jd-menu/NavigationMenu.vue',
        './MpLayout': './src/components/mp-layout/default/index.vue',
        './JDUtils': './src/utils/index.ts',
        './JDRichText': './src/components/jd-business/jd-richText/jd-richText.vue',
        './JDCropper': './src/components/jd-business/jd-cropper/jd-cropper.vue',
        './JDEnums': './src/enums/index.ts',
        './JDProjectSelector': './src/components/jd-business/jd-project-selector/jd-project-selector.vue'
        },
        shared: {
        vue: { singleton: true, requiredVersion: '^3.5.17' },
        'element-plus': { singleton: true, requiredVersion: '^2.11.4' },
        'vue-router': { singleton: true, requiredVersion: '^4.6.0' },
        }
        })</code></pre>
      </div>
    </div>

    <!-- 快速开始 -->
    <div class="quick-start-section">
      <h2>快速开始</h2>
      <div class="steps">
        <div class="step">
          <h3>1. 安装依赖</h3>
          <pre><code>npm install</code></pre>
        </div>
        <div class="step">
          <h3>2. 启动开发服务器</h3>
          <pre><code>npm run dev</code></pre>
        </div>
        <div class="step">
          <h3>3. 构建项目</h3>
          <pre><code>npm run build</code></pre>
        </div>
        <div class="step">
          <h3>4. 预览构建结果</h3>
          <pre><code>npm run preview</code></pre>
        </div>
      </div>
    </div>

    <!-- 使用示例 -->
    <div class="usage-section">
      <h2>在子应用中使用</h2>
      <div class="usage-example">
        <h3>1. 配置模块联邦</h3>
        <pre><code>// 子应用的 vite.config.ts
        federation({
        name: 'child-app',
        remotes: {
        'crm-base': 'http://localhost:3000/remoteEntry.js',
        },
        shared: {
        vue: { singleton: true },
        'element-plus': { singleton: true },
        }
        })</code></pre>

        <h3>2. 使用远程组件</h3>
        <pre><code>// 在子应用中引入远程组件
        import JDTable from 'crm-base/JDTable'
        import JDForm from 'crm-base/JDForm'
        import JDButton from 'crm-base/JDButton'

        // 使用组件
        <template>
  <div>
    <JDButton type="primary" @click="handleClick">点击我</JDButton>
    <JDTable :columns="columns" :data="tableData" />
    <JDForm :schemas="formSchemas" @submit="handleSubmit" />
  </div>
</template></code></pre>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';
import JDButton from '@/components/jd-button/BasicButton.vue';
import JdRichText from '@/components/jd-business/jd-richText/jd-richText.vue';
import JdCropper from '@/components/jd-business/jd-cropper/jd-cropper.vue';
import {
  copyText,
  formatImgUrl,
  isNullOrEmpty,
  isFunction,
  deepClone,
  debounce,
  throttle,
} from '@/utils';
import {
  CouponType,
  CouponTypeLabel,
  CouponTypeOptions,
} from '@/enums';

const handleClick = () => {
  console.log('按钮被点击了');
};

// 左导航分组数据：点击左侧条目，右侧切换对应详情
const docGroups = [
  {
    title: '组件',
    items: [
      { key: 'jd-button', label: 'JDButton 按钮' },
      { key: 'jd-table', label: 'JDTable 表格' },
      { key: 'jd-form', label: 'JDForm 表单' },
      { key: 'jd-modal', label: 'JDModal 模态框' },
      { key: 'jd-page', label: 'JDPage 页面布局' },
      { key: 'jd-menu', label: 'JDMenu 导航菜单' },
      { key: 'mp-layout', label: 'MpLayout 布局' },
      { key: 'jd-richtext', label: 'JdRichText 富文本' },
      { key: 'jd-cropper', label: 'JdCropper 图片裁剪' },
    ],
  },
  {
    title: '枚举',
    items: [
      { key: 'enum-coupon-type', label: 'CouponType 券类型' },
    ],
  },
  {
    title: '工具方法',
    items: [
      { key: 'util-copytext', label: 'copyText 复制' },
      { key: 'util-formatimgurl', label: 'formatImgUrl 图片地址' },
      { key: 'util-isnullorempty', label: 'isNullOrEmpty 判空' },
      { key: 'util-isfunction', label: 'isFunction 判函数' },
      { key: 'util-deepclone', label: 'deepClone 深拷贝' },
      { key: 'util-debounce', label: 'debounce/throttle 防抖节流' },
    ],
  },
];
const activeKey = ref('jd-button');

// JdRichText 富文本组件示例
// 传入的展示内容（初始 HTML）
const richTextHtml = ref(
  '<p>这是一段<b>初始内容</b>，可在编辑器中修改后点击「获取内容」查看结果。</p>',
);
// 编辑后拿到的组件内容
const richTextOutput = ref('');
const richTextRef = ref(null);

const handleGetRichText = () => {
  // 通过 ref 调用组件暴露的 getHtml() 获取编辑器当前 HTML
  const html = richTextRef.value?.getHtml() ?? '';
  richTextOutput.value = html;
  console.log('富文本内容：', html);
};

// JdCropper 图片裁剪组件示例
const cropperRef = ref(null);
const cropperOutput = ref('');

// 在线演示控件：布局 / 比例 / 禁用
const cropperLayout = ref('leftRight'); // 'original' | 'leftRight' | 'topBottom'
const cropperRatio = ref('16:9'); // '1:1' | '16:9' | '4:3' | 'free'
const cropperDisabled = ref(false);

// 比例映射
const ratioMap = {
  '1:1': [1, 1],
  '16:9': [16, 9],
  '4:3': [4, 3],
  free: [1, 1],
};

// 演示用配置：随布局/比例联动
const cropperOptions = computed(() => ({
  uploadType: cropperLayout.value,
  fixedNumber: ratioMap[cropperRatio.value],
  // free 模式关闭固定比例，裁剪框可自由拉伸
  fixed: cropperRatio.value !== 'free',
  autoCropWidth: cropperRatio.value === '1:1' ? 120 : 160,
  autoCropHeight: cropperRatio.value === '1:1' ? 120 : 90,
  maxSize: 2,
  content: '建议上传 jpg/png，不超过 2MB',
}));

// 布局/比例变化时强制重建实例，保证 vue-cropper 重新初始化
const cropperKey = computed(() => `${cropperLayout.value}-${cropperRatio.value}`);

const handleCropperSubmit = (res) => {
  // res 为上传接口返回对象，通常含 fullPath
  cropperOutput.value = res ? JSON.stringify(res, null, 2) : '（已删除）';
  console.log('裁剪上传结果：', res);
};

const handleCropperCancel = () => {
  console.log('用户取消裁剪');
};

const handleGetCropper = () => {
  // 上传结果在 submit 事件中实时更新，此处仅打印最新结果
  console.log('当前裁剪上传结果：', cropperOutput.value);
};

// ref.showImg：外部设置展示图地址（仅 leftRight/topBottom 生效）
const handleCropperShowImg = () => {
  cropperRef.value?.showImg('https://i1.mallcoo.cn/demo/cropper-preview.png');
};

// copyText 复制方法示例
const copyLink = ref('https://mallcoo.cn/a/base/introduce');
const copyOrderNo = ref('A8B9C0D1E2F3');
const copyAsyncResult = ref('');

// 1. 基础用法：默认提示「复制成功 / 复制失败」
const handleCopyBasic = () => {
  copyText(copyLink.value);
};

// 2. 自定义成功 / 失败提示文案
const handleCopyCustomMsg = () => {
  copyText(copyOrderNo.value, '单号已复制，去粘贴吧', '单号复制失败，请手动复制');
};

// 3. await 判断结果，按返回值分支处理
const handleCopyAwait = async () => {
  const ok = await copyText(copyLink.value, '链接已复制', '复制失败');
  copyAsyncResult.value = ok ? '✅ 复制成功' : '❌ 复制失败';
};

// 4. 空内容：会提示「复制内容为空」警告
const handleCopyEmpty = () => {
  copyText('');
};

// ===== 枚举 / 工具方法演示 =====

// 枚举选项直接渲染为 tag 列表
const couponTypeTags = CouponTypeOptions;

// formatImgUrl 演示
const fmtImgBase = ref('M00/00/00/wKgB91aB123');
const fmtImgWidth = ref(200);
const fmtImgHeight = ref(200);
const fmtImgResult = computed(() =>
  formatImgUrl('https://i1.mallcoo.cn', fmtImgBase.value, fmtImgWidth.value, fmtImgHeight.value, 3),
);

// isNullOrEmpty 演示
const isNullInput = ref('  ');
const isNullResult = computed(() => isNullOrEmpty(isNullInput.value));

// isFunction 演示
const isFnResult = computed(() => ({
  fn: isFunction(() => {}),
  str: isFunction('hello'),
  obj: isFunction({}),
}));

// deepClone 演示
const cloneLog = ref('');
const handleDeepClone = () => {
  const obj = { a: 1, nested: { b: 2 } };
  const copy = deepClone(obj);
  copy.nested.b = 999; // 修改副本
  cloneLog.value = JSON.stringify(
    { 原对象: obj, 深拷贝副本: copy },
    null,
    2,
  );
};

// debounce / throttle 对比演示
const clickCount = ref(0); // 实际点击次数
const debounceCount = ref(0); // 防抖执行次数
const throttleCount = ref(0); // 节流执行次数
const runDebounce = debounce(() => {
  debounceCount.value += 1;
}, 600);
const runThrottle = throttle(() => {
  throttleCount.value += 1;
}, 600);
const handleDebounceClick = () => {
  clickCount.value += 1;
  runDebounce();
};
const handleThrottleClick = () => {
  clickCount.value += 1;
  runThrottle();
};
const handleResetClick = () => {
  clickCount.value = 0;
  debounceCount.value = 0;
  throttleCount.value = 0;
};
</script>

<style scoped lang="less">
.introduce-container {
  padding: 20px;
  max-width: 1200px;
  margin: 0 auto;
}

.header-section {
  text-align: center;
  margin-bottom: 40px;

  h1 {
    font-size: 36px;
    color: #303133;
    margin-bottom: 10px;
  }

  .subtitle {
    font-size: 16px;
    color: #909399;
  }
}

.tech-stack-section {
  margin-bottom: 40px;

  h2 {
    font-size: 24px;
    color: #303133;
    margin-bottom: 20px;
  }
}

.tech-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
}

.tech-item {
  background: #f5f7fa;
  padding: 20px;
  border-radius: 8px;
  text-align: center;

  h3 {
    font-size: 16px;
    color: #303133;
    margin-bottom: 8px;
  }

  p {
    font-size: 14px;
    color: #909399;
  }
}

.components-section {
  margin-bottom: 40px;

  h2 {
    font-size: 24px;
    color: #303133;
    margin-bottom: 20px;
  }
}

.component-card {
  background: #fff;
  border: 1px solid #e4e7ed;
  border-radius: 8px;
  padding: 20px;
  margin-bottom: 20px;

  h3 {
    font-size: 18px;
    color: #303133;
    margin-bottom: 15px;
  }
}

.component-content {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;

  @media (max-width: 768px) {
    grid-template-columns: 1fr;
  }
}

.props-section {
  h4 {
    font-size: 14px;
    color: #606266;
    margin-bottom: 10px;
  }

  ul {
    margin: 10px 0;
    padding-left: 20px;
  }

  li {
    margin-bottom: 5px;
    font-size: 13px;
    color: #606266;
  }

  pre {
    background: #f5f7fa;
    padding: 12px;
    border-radius: 4px;
    overflow-x: auto;
    font-size: 12px;
    margin: 10px 0;
  }
}

.example-section {
  h4 {
    font-size: 14px;
    color: #606266;
    margin-bottom: 10px;
  }
}

.federation-section {
  margin-bottom: 40px;

  h2 {
    font-size: 24px;
    color: #303133;
    margin-bottom: 20px;
  }
}

.config-card {
  background: #f5f7fa;
  padding: 20px;
  border-radius: 8px;

  h3 {
    font-size: 16px;
    color: #303133;
    margin-bottom: 15px;
  }

  pre {
    background: #fff;
    padding: 15px;
    border-radius: 4px;
    overflow-x: auto;
    font-size: 12px;
    border: 1px solid #e4e7ed;
  }
}

.quick-start-section {
  margin-bottom: 40px;

  h2 {
    font-size: 24px;
    color: #303133;
    margin-bottom: 20px;
  }
}

.steps {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
}

.step {
  background: #f5f7fa;
  padding: 20px;
  border-radius: 8px;

  h3 {
    font-size: 16px;
    color: #303133;
    margin-bottom: 10px;
  }

  pre {
    background: #fff;
    padding: 12px;
    border-radius: 4px;
    font-size: 12px;
    border: 1px solid #e4e7ed;
  }
}

.usage-section {
  margin-bottom: 40px;

  h2 {
    font-size: 24px;
    color: #303133;
    margin-bottom: 20px;
  }
}

.usage-example {
  background: #f5f7fa;
  padding: 20px;
  border-radius: 8px;

  h3 {
    font-size: 16px;
    color: #303133;
    margin-bottom: 15px;
  }

  pre {
    background: #fff;
    padding: 15px;
    border-radius: 4px;
    overflow-x: auto;
    font-size: 12px;
    border: 1px solid #e4e7ed;
    margin: 10px 0;
  }
}

code {
  color: #e83e8c;
  background: #f5f7fa;
  padding: 2px 4px;
  border-radius: 3px;
  font-family: 'Monaco', 'Menlo', 'Ubuntu Mono', monospace;
}

// JdRichText 富文本组件示例区域
.richtext-content {
  grid-template-columns: 1fr 1.4fr;
}

.richtext-example {
  display: flex;
  flex-direction: column;
  gap: 16px;

  .richtext-output {
    .output-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 10px;
      margin-bottom: 8px;

      span {
        font-size: 13px;
        color: #606266;
      }
    }

    .output-pre {
      background: #f5f7fa;
      padding: 12px;
      border-radius: 4px;
      overflow-x: auto;
      font-size: 12px;
      max-height: 180px;
      overflow-y: auto;
      border: 1px solid #e4e7ed;
      margin: 0;

      code {
        background: transparent;
        color: #303133;
        padding: 0;
        white-space: pre-wrap;
        word-break: break-all;
      }
    }
  }

  // JdCropper 在线演示控件
  .cropper-controls {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px 14px;
    padding: 10px 12px;
    margin-bottom: 12px;
    background: #fafbfc;
    border: 1px solid #ebeef5;
    border-radius: 4px;

    .ctrl-label {
      font-size: 13px;
      color: #606266;
    }
  }

  // copyText 复制方法示例
  .copy-demo {    display: flex;
    flex-direction: column;
    gap: 14px;

    .copy-row {
      display: flex;
      align-items: center;
      gap: 10px;
      flex-wrap: wrap;

      .row-label {
        font-size: 13px;
        color: #606266;
        min-width: 150px;
      }

      .copy-text {
        font-family: monospace;
        font-size: 13px;
        color: #303133;
        background: #f5f7fa;
        padding: 2px 8px;
        border-radius: 4px;
        border: 1px solid #e4e7ed;
        word-break: break-all;
      }

      .copy-result {
        font-size: 13px;
        color: #606266;
      }
    }
  }

  // 枚举 / 工具方法说明区
  .section-desc {
    font-size: 13px;
    color: #606266;
    margin: 0 0 16px;
    line-height: 1.7;

    code {
      background: #f5f7fa;
      padding: 1px 6px;
      border-radius: 3px;
      color: #e6a23c;
    }
  }

  .tag-list {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;

    .enum-tag {
      font-family: monospace;
    }
  }

  .utils-row {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px;
    margin-bottom: 10px;

    .row-label {
      font-size: 13px;
      color: #606266;
      min-width: 80px;
    }
  }

  .utils-result {
    font-family: monospace;
    font-size: 13px;
    color: #303133;
    background: #f5f7fa;
    padding: 8px 12px;
    border-radius: 4px;
    border: 1px solid #e4e7ed;
    word-break: break-all;
    margin-top: 6px;
  }

  .utils-tip {
    font-size: 12px;
    color: #909399;
    margin: 8px 0 0;
  }

  // 左导航 + 右详情布局
  .docs-section {
    margin-top: 40px;

    > h2 {
      font-size: 24px;
      color: #303133;
      margin-bottom: 8px;
    }
  }

  .docs-layout {
    border: 1px solid #ebeef5;
    border-radius: 6px;
    margin-top: 16px;

    :deep(.el-aside) {
      background: #fff;
      border-right: 1px solid #ebeef5;
      overflow-y: auto;
      max-height: calc(100vh - 120px);
      position: sticky;
      top: 16px;
    }

    :deep(.el-aside .el-menu) {
      border-right: 0;
    }

    :deep(.el-menu-item-group__title) {
      font-size: 12px;
      color: #909399;
      font-weight: 600;
      letter-spacing: 0.5px;
    }

    :deep(.el-menu-item) {
      font-size: 13px;
      height: 40px;
      line-height: 40px;
    }

    :deep(.el-main) {
      padding: 24px;
      background: #fafbfc;
    }
  }

  .docs-content {
    min-width: 0;

    .component-card {
      margin-bottom: 0;
    }
  }
}
</style>
