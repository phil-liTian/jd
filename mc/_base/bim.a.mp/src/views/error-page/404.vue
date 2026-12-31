<template>
  <div class="page404">
    <div class="main404">
      <img :src="require('@/assets/images/404img.png')" />
      <span>抱歉，您访问的页面不存在,或没有访问权限！</span>
      <!-- <a v-if="url" style="cursor: pointer;" @click="tolink()">回到首页</a> -->
    </div>
  </div>
</template>

<script>
import store from '../../store'
import BI_config from '@/utils/config'
export default {
  data() {
    return {
      url: '',
    }
  },
  created() {
    let menus = store.state.menus
    this.url = (menus[0] && menus[0].children && menus[0].children[0] && menus[0].children[0].href) || ''
  },
  methods: {
    tolink() {
      let menus = store.state.menus
      let s = menus[0].children[0].href.replace('/v2', '')
      window.location.href = BI_config.manageProxy + s
    },
  },
}
</script>

<style lang="scss" scoped>
.page404 {
  min-height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  .main404 {
    text-align: center;
    padding-bottom: 100px;
    span {
      display: block;
      font-size: 16px;
      color: #606266;
    }
    a {
      display: inline-block;
      width: 100px;
      height: 40px;
      line-height: 40px;
      margin-top: 20px;
      background: #3aa0ff;
      border-radius: 20px;
      border-radius: 20px;
      font-size: 14px;
      color: #fff;
      text-align: center;
    }
  }
}
</style>
