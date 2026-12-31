import { App } from 'vue'
import SvgIcon from '@/components/SvgIcon/index.vue'

// 使用 Vite 的 import.meta.glob 来动态导入所有 SVG 文件
const modules = import.meta.glob('./svg/*.svg', { eager: true })

export default (app: App): void => {
  app.component('svg-icon', SvgIcon)
}
