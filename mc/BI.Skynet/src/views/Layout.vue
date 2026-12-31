<template>
  <div class="layout" :class="{ closeLeft: closeLeft }">
    <!-- <HeadComponent :closeLeft="closeLeft" @checkMenu="checkMenu" /> -->
    <div class="layout-main">
      <!-- <LeftNav v-if="leftmenu.length > 0" :menu="leftmenu" class="page-l" /> -->
      <router-view v-if="userinfo.id" class="page-m" />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import router from '@/router'
import store from '@/store'
import HeadComponent from '@/components/HeadComponent.vue'
import LeftNav from '@/components/LeftNav.vue'
import { getHomeInfo, getMenus } from '@/api/eventfield'

export default defineComponent({
  name: 'Layout',
  props: {
    msg: String,
  },
  components: { HeadComponent, LeftNav },
  setup() {
    let userinfo = ref({})
    let leftmenu = ref([])
    //左侧菜单开关
    let closeLeft = ref()
    const checkMenu = (item: boolean) => {
      closeLeft.value = item
    }
    onMounted(async () => {
      let res2: any = await getMenus()
      if (!(res2 && res2.length)) {
        router.push({ path: '/404' })
      }
      leftmenu.value = res2
      let res: any = await getHomeInfo()
      userinfo.value = res
      store.commit('setUser', res)
    })
    return {
      userinfo,
      closeLeft,
      checkMenu,
      leftmenu,
    }
  },
})
</script>

<style lang="scss">
.layout {
  height: 100%;
  .layout-main {
    height: 100%;
    padding-top: 10px;
    .page-l {
      width: 250px;
      position: fixed;
      left: 0;
      top: 60px;
      z-index: 100;
      bottom: 0;
      // background: #222e3d;
      transition: 0.3s ease-in-out;
    }
    .page-m {
      height: 100%;
      // margin-left: 250px;
      padding: 16px;
      transition: 0.3s ease-in-out;
    }
  }

  &.closeLeft {
    .page-l {
      left: -250px;
      transition: 0.3s ease-in-out;
    }
    .page-m {
      margin-left: 0;
      transition: 0.3s ease-in-out;
      .page-top {
        width: calc(100% - 40px);
      }
    }
    .headComp {
      .logo {
        width: 0;
        opacity: 0;
        transition: 0.3s ease-in-out;
      }
    }
  }
}
</style>
