import * as ElementPlusIconsVue from '@element-plus/icons-vue';
import { App } from 'vue';

const Icons = {
  install(app: App) {
    for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
      const AsyncComp = defineAsyncComponent(() => Promise.resolve(component));
      app.component(key, AsyncComp);
    }
  },
};

export default Icons;
