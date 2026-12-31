import './qiankun/public-path.js'
import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import 'element-plus/dist/index.css'
import App from './App.vue'
import router, { routes } from './router'
import store from './store'

import VueMarkdownEditor from '@kangc/v-md-editor'
import '@kangc/v-md-editor/lib/style/base-editor.css'
import vuepressTheme from '@kangc/v-md-editor/lib/theme/vuepress.js'
import '@kangc/v-md-editor/lib/theme/style/vuepress.css'
// import creatPrismTheme from '@kangc/v-md-editor/lib/theme/prism.js'
import Prism from 'prismjs'
import 'prismjs/components/prism-json'
import createMermaidPlugin from '@kangc/v-md-editor/lib/plugins/mermaid/cdn.js'
import '@kangc/v-md-editor/lib/plugins/mermaid/mermaid.css'

import SvgIcon from '@/icons/index'
import '@/permission'
// import './qiankun/element.js'
// const prismTheme = creatPrismTheme({
//   Prism,
// })
// VueMarkdownEditor.vMdParser.theme(prismTheme)
VueMarkdownEditor.use(vuepressTheme, { Prism })
VueMarkdownEditor.use(createMermaidPlugin())

import dayjs from 'dayjs'
dayjs.locale('zh-cn')

import { Expand, Folder, Document, Switch, ArrowLeftBold, ArrowRightBold, ArrowDown, CaretBottom, CaretRight } from '@element-plus/icons'

let app: any = null

// qiankun 生命周期函数
async function bootstrap() {
  console.log('[vue] vue app bootstraped')
}

async function mount(props: any = {}) {
  const { sendEvent = () => {} } = props
  console.log('[vue] props from main framework', props)
  app = createApp(App)
  console.log('routes', routes);
  
  sendEvent(routes)
  if ( props?.initDefData ) {
    props?.initDefData(() => {
      return {
        appId: '4',
        menuidentify: '/mdocs/',
      }
    })
  }
  
  
  // 应用初始化
  app.config.globalProperties.$dayjs = dayjs
  app.provide('$dayjs', dayjs)

  const icons = [Expand, Folder, Document, Switch, ArrowLeftBold, ArrowRightBold, ArrowDown, CaretBottom, CaretRight]
  icons.map((item: any) => {
    app.component(item.name, item)
  })
  app.use(SvgIcon)
  app
    .use(ElementPlus, {
      size: 'small',
      zIndex: 1000,
      locale: zhCn,
    })
    .use(VueMarkdownEditor)
    .use(store)
    .use(router)
    .mount(props.container ? props.container.querySelector('#app') : '#app')

  // 错误处理
  app.config.errorHandler = (err: any, vm: any, info: any) => {
    const _window: any = window
    console.error(err)
    //测试环境不告警
    if (_window.location.href.includes('-t')) return
    //没必要的js报错排除警告
    if (err.message == '路由跳转取消请求') return
    if (process.env.NODE_ENV === 'production') {
      // sgm 告警
      _window.__sgm__.error(err)
    }
  }
}

async function unmount() {
  if (app) {
    app.unmount()
    app = null
  }
}

// 判断是否在 qiankun 环境下运行
if (!(window as any).__POWERED_BY_QIANKUN__) {
  // 独立运行
  mount({})
}

// qiankun 生命周期函数导出
export { bootstrap, mount, unmount }
