/**
 * Layout 适配层：与 MF3/base Layout.vue 同源，在宿主 bundle 内运行以保证 Vue 响应式可靠。
 * pinia / 其余能力仍通过 MF 消费 base@VITE_MF_BASE_REMOTE。
 */
import LocalBaseLayout from './LocalLayout.vue'

export default LocalBaseLayout
