/*
 * @Author: phil
 * @Date: 2025-05-09 10:18:57
 */
import { createApp } from 'vue'
import { LayComponentPlugin } from 'phil.menu'
import './style.css'
import App from './App.vue'

const app = createApp(App)

app.use(LayComponentPlugin, {})
app.mount('#app')
