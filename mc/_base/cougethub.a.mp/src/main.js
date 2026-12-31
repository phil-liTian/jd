import './qiankun/public-path.js'
import Vue from 'vue'
import App from './App.vue'
import router, { routes } from './router'
import store from './store'

import 'normalize.css/normalize.css' // A modern alternative to CSS resets
import ElementUI from 'element-ui'
import 'element-ui/lib/theme-chalk/index.css'

import EmptyArea from '@/components/empty'
import LoadingArea from '@/components/loading'
import pageHead from '@/components/pageHead'
import pagination from '@/components/Pagination'
import '@/utils/permission'

import '@/styles/index.scss' // global css
import 'mp.layout/src/styles/index.scss'

import './icons' // icon
import '@/permission' // permission control
import './track'
import './qiankun/element.js'
import '@/utils/permission' // permission control
import './utils/mp-layout.js'

import VueClipboard from 'vue-clipboard2'
Vue.use(VueClipboard)

import _ from 'lodash'
Vue.prototype._ = _

Vue.config.productionTip = false

Vue.use(ElementUI, {
  size: 'large', // set element-ui default size
})

Vue.component('EmptyArea', EmptyArea)
Vue.component('LoadingArea', LoadingArea)
Vue.component('pageHead', pageHead)
Vue.component('pagination', pagination)
// 滚动条
import vuescroll from 'vuescroll'
Vue.use(vuescroll, {
  ops: {
    bar: {
      background: 'rgba(0, 0, 0, 0.2)',
      onlyShowBarOnScroll: false,
    },
  },
  name: 'myScroll',
})

// new Vue({
//   router,
//   store,
//   render: h => h(App),
// }).$mount('#app')

let instance = null

function render(props = {}) {
  const { container, sendEvent = () => {} } = props

  sendEvent(routes)

  instance = new Vue({
    router,
    store,
    render: h => h(App),
  }).$mount(container ? container.querySelector('#app') : '#app')
}

// 独立运行时
if (!window.__POWERED_BY_QIANKUN__) {
  render()
}

/**
 * bootstrap 只会在微应用初始化的时候调用一次，下次微应用重新进入时会直接调用 mount 钩子，不会再重复触发 bootstrap。
 * 通常我们可以在这里做一些全局变量的初始化，比如不会在 unmount 阶段被销毁的应用级别的缓存等。
 */
export async function bootstrap() {
  console.log('[vue] vue app bootstraped')
}

/**
 * 应用每次进入都会调用 mount 方法，通常我们在这里触发应用的渲染方法
 */
export async function mount(props) {
  console.log('[vue] props from main framework', props)
  props.initDefData(() => {
    return {
      appId: '5',
      menuidentify: '/cougethub/',
    }
  })
  render(props)
}

/**
 * 应用每次 切出/卸载 会调用的方法，通常在这里我们会卸载微应用的应用实例
 */
export async function unmount() {
  if (instance) {
    instance.$destroy()
    instance.$el.innerHTML = ''
    instance = null
  }
}

/**
 * 可选生命周期钩子，仅使用 loadMicroApp 方式加载微应用时生效
 */
export async function update(props) {
  console.log('update props', props)
}
