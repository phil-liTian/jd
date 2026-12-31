<template>
  <div id="app">
    <router-view />
  </div>
</template>
<script>
export default {
  data() {
    return {
      info: null,
    }
  },
  watch: {},
  methods: {
    init() {
      if (!(window.navigator.userAgent.indexOf('Chrome') && window.chrome)) {
        if (!window.localStorage.getItem('judgeChrome')) {
          this.$confirm('为了最优的产品体验，建议您下载使用Chrome（谷歌）浏览器', {
            confirmButtonText: '去下载',
            cancelButtonText: '继续使用',
            showClose: false,
            closeOnClickModal: false,
          })
            .then(() => {
              window.open(
                'https://www.baidu.com/s?wd=chrome%E6%B5%8F%E8%A7%88%E5%99%A8%E5%AE%98%E7%BD%91%E4%B8%8B%E8%BD%BD&rsv_spt=1&rsv_iqid=0xde4e974d0033f4b5&issp=1&f=3&rsv_bp=1&rsv_idx=2&ie=utf-8&rqlang=cn&tn=baiduhome_pg&rsv_enter=0&rsv_dl=ts_2&oq=chrome%25E6%25B5%258F%25E8%25A7%2588%25E5%2599%25A8%25E5%25AE%2598%25E7%25BD%2591%25E4%25B8%258B%25E8%25BD%25BD&rsv_t=f78eVFNyiubMLbInPXupZLRKQDzTm%2FbLruD2hd1Gx%2BgIosB5SAweCOvBtWrjII%2FGgD3G&rsv_btype=t&rsv_pq=d6bca8df006ae80a&prefixsug=chrome%25E6%25B5%258F%25E8%25A7%2588%25E5%2599%25A8%25E5%25AE%2598%25E7%25BD%2591%25E4%25B8%258B%25E8%25BD%25BD&rsp=2'
              )
            })
            .catch(() => {
              window.localStorage.setItem('judgeChrome', 'true')
            })
        }
      }
    },
  },
  created() {
    if (this.$route.fullPath.includes('/v2/analysis/v3/behavior')) {
      const newpath = this.$route.fullPath.replace('/v2/analysis/v3/behavior', '/analysis/v3/behavior')
      this.$router.replace({
        path: newpath,
        query: this.$route.query,
      })
    }
  },
  mounted() {
    this.init()
  },
}
</script>

<style>
@import '~@/assets/iconfont/iconfont.css';
</style>
<style lang="scss">
@import '@/assets/style/css';
#app {
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  width: 100%;
  height: 100%;
  min-width: 1200px;
  color: #303133;
}
// 为了让拖拽时 始终有手型 通过js 动态给body 添加类名 .sortable-chosen
.sortable-chosen {
  cursor: grabbing;
}
</style>
