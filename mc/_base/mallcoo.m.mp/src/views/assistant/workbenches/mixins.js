// directivesMixin.js
export default {
  directives: {
    "click-outside": {
      bind(el, binding, vnode) {
        el.clickOutsideEvent = function(event) {
          // 检查点击是否发生在元素内部
          if (!(el === event.target || el.contains(event.target))) {
            // 如果点击发生在外部，则调用绑定的方法
            vnode.context[binding.expression](event)
          }
        }
        document.body.addEventListener("click", el.clickOutsideEvent)
      },
      unbind(el) {
        document.body.removeEventListener("click", el.clickOutsideEvent)
      },
    },
  },
}
