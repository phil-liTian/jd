<template>
  <router-view v-if="isHideMenu"></router-view>
  <LayComponent :menuidentify="menuidentify" :propOptions="propOptions" v-else>
    <RouterView />
  </LayComponent>
</template>
<script>
import { defineComponent, computed } from 'vue'
import { LayComponent } from '@/components/menu'
import { useRoute, useRouter } from 'vue-router'
import storeApp from '@/stores/app'
const appStore = storeApp()

export default defineComponent({
  name: 'menuLayout',
  components: {
    LayComponent,
  },
  setup() {
    const route = useRoute()

    const isHideMenu = computed(() => appStore.sidebar.withoutMenu)

    return {
      menuidentify: 'a',
      /*
       * propOptions 参数:
       *
       *  baseUrl : 项目域名 必填 String eg: '//mp-t.mallcoo.cn'
       *  menuApi : 接口域名 必填 String eg: '//mp-t.mallcoo.cn'
       *  signoutUrl : 退出登录地址 必填 String eg: '//passport.mp-t.mallcoo.cn/LoginOut'
       *  passwordUrl : 修改密码地址 必填 String eg: '//pmsn.mp-t.mallcoo.cn'
       *  handleUrl : 帮助中心链接 选填 String eg: '//mp-t.mallcoo.cn/a/publicpage/service'
       *  imgPath : 图片地址 选填 String eg: '//i1-t.mallcoo.cn'
       */
      propOptions: {
        baseUrl: import.meta.env.VITE_APP_LOCAL,
        menuApi: import.meta.env.VITE_APP_LOCAL,
        signoutUrl: import.meta.env.VITE_APP_LOCAL + 'LoginOut',
        passwordUrl: import.meta.env.VITE_APP_LOCAL + 'a/pmsn',
        handleUrl: import.meta.env.VITE_APP_LOCAL + '/a/publicpage/service',
        imgPath: import.meta.env.VITE_APP_PIC_ROOT,
      },
      isHideMenu,
    }
  },
})
</script>

<style lang="scss" scoped></style>
