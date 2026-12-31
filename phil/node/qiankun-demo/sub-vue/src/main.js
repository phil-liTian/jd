import { createApp } from 'vue'
import { createRouter, createWebHistory } from 'vue-router'
import { renderWithQiankun, qiankunWindow } from 'vite-plugin-qiankun/dist/helper'
import App from './App.vue'

let router = null
let app = null
let history = null

function render(props = {}) {
  const { container } = props
  history = createWebHistory(qiankunWindow.__POWERED_BY_QIANKUN__ ? '/sub-vue' : '/')
  router = createRouter({
    history,
    routes: [
      {
        path: '/',
        component: { template: '<div>子应用首页</div>' }
      }
    ]
  })

  app = createApp(App)
  app.use(router)
  app.mount(container ? container.querySelector('#app') : '#app')
}

renderWithQiankun({
  mount(props) {
    render(props)
  },
  bootstrap() {
    console.log('子应用启动')
  },
  unmount() {
    app?.unmount()
    app = null
    router = null
    history?.destroy()
  }
})

if (!qiankunWindow.__POWERED_BY_QIANKUN__) {
  render()
}