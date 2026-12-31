/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { createApp } from 'vue'
import './style.css'
import App from './App.vue'

console.log('a====>');

// 微前端环境判断
function render() {
  createApp(App).mount('#app1')
}

// 非微前端环境直接渲染
if (!window.__MICRO_APP_ENVIRONMENT__) {
  render()
}

// 微前端环境生命周期
if (window.__MICRO_APP_ENVIRONMENT__) {
  console.log('微前端环境');
  
  // 监听卸载
  window.addEventListener('unmount', function () {
    console.log('微应用卸载了')
  })
  
  // 监听挂载
  window.addEventListener('mount', function () {
    console.log('微应用挂载了')
    render()
  })
}
