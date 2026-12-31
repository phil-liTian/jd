import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { Dialog } from 'vant'

import App from './App.vue'
import router from './router'

const app = createApp(App)

app.config.compilerOptions.isCustomElement = (tag) => {
  return tag.startsWith('wx-open-launch-weapp')
}

app.use(createPinia())
app.use(router)
app.use(Dialog)

app.mount('#app')
