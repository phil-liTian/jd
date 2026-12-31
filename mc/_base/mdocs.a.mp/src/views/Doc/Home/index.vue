<template>
  <div class="Home">
    <homehead class="head" />
    <div class="bannerbox">
      <bannercom class="banner" />
      <noticecom class="notice" />
    </div>
    <menucom />
    <footcom />
  </div>
</template>

<script lang="ts">
import { defineComponent } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import homehead from '@/views/Doc/Home/homehead.vue'
import bannercom from '@/views/Doc/Home/bannercom.vue'
import noticecom from '@/views/Doc/Home/noticecom.vue'
import menucom from '@/views/Doc/Home/menucom.vue'
import footcom from '@/views/Doc/Home/footcom.vue'
import config from '@/utils/config'
import commonJS from '@/script/common'

export default defineComponent({
  name: 'Home',
  components: { homehead, bannercom, noticecom, menucom, footcom },
  setup() {
    const router = useRouter()
    const route = useRoute()
    if (commonJS._isMobile()) {
      if (route.path.toLowerCase().includes('doc/home')) {
        window.location.href = `/a/mdocs/mobile/home`
      }
    }
  },
})
</script>
<style lang="scss" scoped>
.Home {
  padding-top: 72px;
  .head {
    position: fixed;
    top: 0;
    left: 0;
    min-width: 1000px;
    z-index: 2;
  }
  .bannerbox {
    width: 80%;
    max-width: 1200px;
    margin: 30px auto;
    display: flex;
    .banner {
      width: calc(100% - 396px);
    }
    .notice {
      margin-left: 30px;
      width: 366px;
      height: 400px;
      background: #fff;
      box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
      border-radius: 12px;
    }
  }
}
</style>
