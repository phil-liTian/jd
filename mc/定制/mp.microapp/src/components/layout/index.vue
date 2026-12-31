<template>
  <router-view v-if="isHideMenu"></router-view>
  <LayComponent :menuidentify="menuidentify" :propOptions="propOptions" v-else>
    <app-main />
  </LayComponent>
</template>
<script>
import { defineComponent, computed, watch } from 'vue'
import { AppMain } from './components'
import { LayComponent } from '@/components/menu'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import config from '@/utils/config'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
    LayComponent,
  },
  setup() {
    const route = useRoute()
    const store = useStore()

    const isHideMenu = computed(() => store.getters.sidebar.withoutMenu)

    watch(isHideMenu, () => {
      isHideMenu.value = store.getters.sidebar.withoutMenu
    })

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
        baseUrl: config.local,
        menuApi: config.local,
        signoutUrl: config.password + '/LoginOut',
        passwordUrl: config.pmsnApi,
        handleUrl: config.local + '/a/publicpage/service',
        imgPath: config.picRoot,
      },
      isHideMenu,
    }
  },
})
</script>

<style lang="scss" scoped></style>
