/*
 * @Author: phil
 * @Date: 2025-05-01 09:01:12
 */
// import { createApp } from 'vue'
// import './style.css'
import App from './App.vue'

// createApp(App).mount('#app')


// import App from "./App.vue";

const LayComponentPlugin = {
  name:  "LayComponentPlugin",  
  install(app) {
    app.component('LayComponent', App)
  }
}

window.LayComponentPlugin = LayComponentPlugin

