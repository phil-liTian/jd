import { createApp, h } from 'vue'
import './index.less'
let app: any = null
let container: HTMLElement | null = null

function show(text = '加载中...') {
  if (container) return 
  container = document.createElement('div')
  document.body.appendChild(container)
  app = createApp({
    render() {
      return h(
        'div',
        {
            class: 'jt-loading'
        },
        [
          h('div', {
            class: 'content'
          }),
          h(
            'div',
            {
              class:'texts'
            },
            text
          )
        ]
      )
    }
  })
  app.mount(container)
  // 动态添加动画样式
  if (!document.getElementById('jt-loading-style')) {
    const style = document.createElement('style')
    style.id = 'jt-loading-style'
    style.innerHTML = `
      @keyframes spin { to { transform: rotate(360deg); } }
    `
    document.head.appendChild(style)
  }
}

function hide() {
  if (app && container) {
    app.unmount()
    document.body.removeChild(container)
    container = null
    app = null
  }
}

export default { show, hide }