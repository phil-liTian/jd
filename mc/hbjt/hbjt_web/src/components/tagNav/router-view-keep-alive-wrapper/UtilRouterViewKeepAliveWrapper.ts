import { defineComponent, h, VNode } from 'vue';

export function buildDynNameCompByVNode(name: string, vnode?: VNode) {
  if (!vnode) {
    return vnode;
  }
  return defineComponent({
    name,
    render() {
      return h(vnode);
    },
  });
}
