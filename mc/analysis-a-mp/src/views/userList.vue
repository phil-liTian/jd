<template>
  <div class="layout userlayout" :class="{ closeLeft: closeLeft }">
    <headerComponent class="head" v-if="headInfo" :headdata="headInfo" :menuKey="menuKey" @getInfo="getLeftStatus"></headerComponent>
    <!-- <news class="news_x" v-if="headInfo"></news> -->
    <router-view class="page-main" :class="{ hasnews: news && news.isShow && news.detailUrl }" v-if="initdata" :key="routeKey"></router-view>
  </div>
</template>
<script>
import Vue from 'vue'
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getHomeInfo, getProjectMalls } from '@/api/bi'
// import headerComponent from '@/components/headerComponent2'
import headerComponent from '@/components/headerComponent'
import news from '@/components/news.vue'
import { getGrouppreset } from '@/api/bi'
import { postAlarm } from '@/api/otherapi'
import watermark from '@/plugin/watermark.js'
export default {
  name: 'userlist',
  filters: {
    hrefFilter(s) {
      let idx =
        (s.includes('/v2') && s.indexOf('/v2')) ||
        (s.includes('.com') && s.indexOf('.com/') + 4) ||
        (s.includes('.cn') && s.indexOf('.cn/') + 3) ||
        (s.includes('.net') && s.indexOf('.net/') + 4)
      return '/a/console' + s.substring(idx + 2)
    },
  },
  data() {
    return {
      closeLeft: false, //菜单开关
      headInfo: null,
      menuKey: '1',
      activeidx: '',
      openeds: [0],
      routeKey: Symbol(),
      initdata: false,
      hightIdx: 0,
      projectlisturl: BI_config.dashboardUrl + BI_config.dashboardProxy + '/list',
      copyLastPath: '',
    }
  },
  components: {
    headerComponent,
    news,
  },
  watch: {
    '$route.path': function() {
      this.initHight()
    },
    'basicInfo.project.disableWatermark': function() {
      if (this.basicInfo.project && !this.basicInfo.project.disableWatermark) {
        watermark.set(this.basicInfo.user.name, this.basicInfo.project.watermarkOpacity)
      } else {
        watermark.set('')
      }
    },
    'basicInfo.project.watermarkOpacity': function() {
      if (this.basicInfo.project && !this.basicInfo.project.disableWatermark) {
        watermark.set(this.basicInfo.user.name, this.basicInfo.project.watermarkOpacity)
      } else {
        watermark.set('')
      }
    },
  },
  computed: {
    ...mapState({
      news: state => state.news,
      defaultMenus: state => state.defaultMenus,
      basicInfo: state => state.basicInfo,
    }),
  },
  async created() {
    this.copyLastPath = JSON.parse(JSON.stringify(this.$route.path))

    Vue.headers = {
      'Mallcoo-BI-ProjectID': this.$route.params.projectID,
    }
    Vue.headers['Accept-Language'] = 'zh-cn'

    await this.$commonJs._salejudge(this.$route)
    await this.getInfo()
    await this.init()
    await this.grouppreset()
  },
  methods: {
    updateRouteKey(href) {
      setTimeout(() => {
        if (href.includes(this.copyLastPath)) {
          this.routeKey = Symbol()
        }
        this.copyLastPath = JSON.parse(JSON.stringify(this.$route.path))
      }, 100)
    },
    getInfo() {
      return new Promise(async (resolve, reject) => {
        try {
          this.info = await getHomeInfo()
          this.$store.commit('setBasicInfo', this.info.data)
          const mallsres = await getProjectMalls()
          this.$store.commit('setProjectMalls', mallsres.data)

          let axisUnit = this.info.data.project.axisUnit
          this.$store.commit('setPageunit', axisUnit)
          // 默认 开启水印
          if (!this.info.data.project.disableWatermark) {
            watermark.set(this.info.data.user.name)
          }
          resolve()
        } catch (e) {
          reject(e)
        }
      })
    },
    handleOpen(key, keyPath) {},
    handleClose(key, keyPath) {},
    async init() {
      let defaultMenus = this.defaultMenus
      if (defaultMenus.length === 0) {
        //权限 没菜单权限跳转404
        this.$router.push({ path: `${BI_config.analysisProxy}/404` })
      } else {
        //数据面板跳转链接
        let dashboard = defaultMenus.find(x => {
          return x.code == 'dashboard'
        })
        if (dashboard) {
        }
        //分析模型跳转链接
        let analysis = defaultMenus.find(x => {
          return x.code == 'analysis'
        })
        if (analysis) {
        }
        //系统管理跳转链接 默认第一个
        let system = defaultMenus.find(x => {
          return x.code == 'system'
        })
        if (system) {
        }
        this.headInfo = defaultMenus
      }
    },
    async grouppreset() {
      getGrouppreset().then(v => {
        this.$store.commit('setGrouppreset', v.data)
        this.initdata = true
      })
    },
    getLeftStatus(e) {
      this.closeLeft = e.closeLeft
      this.headInfo = e
    },
  },
  mounted() {
    Vue.config.errorHandler = (err, vm, info) => {
      //没必要的js报错排除钉钉警告
      //el-cascader 级联选择器 增加搜索关键字搜索错误  400 不发警告
      if (
        err.message &&
        (err.message.includes('路由跳转取消请求') ||
          err.message.includes('Cannot read properties of null') ||
          err.message.includes("Cannot read property 'level' of null") ||
          err.message.includes('ResizeObserver loop limit exceeded') ||
          err.message.includes('Request failed with status code 400'))
      )
        return
      console.error(err)
      //测试环境不告警
      if (window.location.href.includes('-t')) return
      if (process.env.NODE_ENV === 'production') {
        const param = {
          message: err.message,
          stackTrace: err.stack,
          referer: window.location.href,
        }
        // 钉钉告警
        postAlarm(param)
        // sgm 告警
        // window.__sgm__.error(err)
      }
    }
    window.addEventListener(
      'resize',
      () => {
        debounce()
      },
      false
    )
    const debounce = _.debounce(
      () => {
        if (this.basicInfo.project && !this.basicInfo.project.disableWatermark) {
          watermark.set(this.basicInfo.user.name, this.basicInfo.project.watermarkOpacity)
        } else {
          watermark.set('')
        }
      },
      300,
      {
        trailing: true,
      }
    )
  },
}
</script>

<style lang="scss" scoped>
.layout {
  width: 100%;
  height: 100%;
  min-height: 100%;
  overflow-y: hidden;
  .head {
    width: 100%;
    min-width: 1000px;
    height: 50px;
    background: #fff;
    position: absolute;
    top: 0;
    z-index: 99;
    transition: 0.3s ease-in-out;
  }
  .news_x {
    left: 15px;
    width: calc(100% - 30px);
  }
}
</style>
<style lang="scss">
.userlayout {
  .page-main {
    background: #fff;
    border-radius: 10px;
    width: calc(100% - 32px);
    height: calc(100% - 70px) !important;
    margin: 70px 16px 0;
    padding: 0;
    &.hasnews {
      margin-top: 118px;
    }
    .home-top {
      background: #fff;
      height: 50px;
      padding: 0 15px 0 20px;
      z-index: 222;
      // box-shadow: 0 0 11px 0 rgba(0, 0, 0, 0.12);
    }
  }
}
</style>
