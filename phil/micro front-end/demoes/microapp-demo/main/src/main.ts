/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { createApp } from 'vue'
import microApp from '@micro-zoe/micro-app'
import './style.css'
import App from './App.vue'

// 初始化 micro-app
microApp.start()

// 设置全局配置
microApp.setGlobalData({
  disableScopecss: false,
  disableSandbox: false,
  shadowDOM: true,
})

// 监听子应用生命周期
microApp.addDataListener('my-app', (data) => {
  console.log('子应用数据变化:', data)
})

createApp(App).mount('#app')
