<template>
  <div class="list">
    <div class="head">
      <div class="left">
        <img src="@/assets/images/logo.png" alt="" @click="jumptohome" />
      </div>
      <el-button size="mini" @click="checkCatalog">目 录</el-button>
    </div>
    <!-- <leftnav :key="navkey" /> -->
    <detail class="detail" :key="detailkey" />
    <!-- 目录 弹出框 -->
    <Popup :show="showCatalog" position="bottom" :style="{ height: '70%' }" :close-on-click-overlay="true" @click-overlay="clickOverlay">
      <catalog @selectedArticle="selectedArticle" @closepop="clickOverlay" />
    </Popup>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, toRefs, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
// import leftnav from '@/views/Support/components/leftnav.vue'
import { Popup } from 'vant'
import config from '@/utils/config'
import { getToken, removeToken } from '@/utils/auth'
import env_config from '@/utils/config'

import detail from '@/views/Mobile/Details/detail.vue'
import catalog from '@/views/Mobile/Details/catalog.vue'

export default defineComponent({
  name: 'List',
  components: {
    // leftnav,
    detail,
    Popup,
    catalog,
  },
  setup() {
    const route = useRoute()
    const router = useRouter()

    let state = reactive({
      navkey: 0,
      detailkey: 0,
      showCatalog: false,
    })

    // 是否登录
    if (!getToken()) {
      location.href = `${env_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
    }

    const checkCatalog = () => {
      state.showCatalog = true
    }
    const clickOverlay = () => {
      state.showCatalog = false
    }
    const selectedArticle = () => {
      state.showCatalog = false
    }
    const jumptohome = () => {
      router.push({ path: '/a/mdocs/mobile/home' })
    }

    let routeprojectID = computed(() => route.query.docType)
    let routedocID = computed(() => route.query.docID)
    watch(routeprojectID, (newValue, oldValue) => {
      state.navkey++
      state.detailkey++
    })
    watch(routedocID, (newValue, oldValue) => {
      state.detailkey++
    })
    onMounted(async () => {})

    return {
      ...toRefs(state),
      checkCatalog,
      clickOverlay,
      selectedArticle,
      jumptohome,
    }
  },
})
</script>

<style lang="scss" scoped>
.list {
  height: 100%;
  background: #fff;
  position: relative;
  padding-top: 60px;
  .head {
    width: 100%;
    height: 60px;
    padding: 0 15px;
    display: flex;
    align-items: center;
    position: fixed;
    top: 0;
    left: 0;
    z-index: 2;
    background: #fff;
    box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
    .left {
      flex: 1;
      img {
        width: 40%;
      }
    }
    .el-button {
      height: 32px;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      border-radius: 16px;
      font-size: 14px;
      color: #f3f7fe;
    }
  }
  .detail {
    width: 100%;
  }
}
</style>
