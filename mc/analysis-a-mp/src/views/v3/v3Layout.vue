<template>
  <div class="layout" :class="{ foldLeft: foldStatus.left, foldRight: foldStatus.right }">
    <headerComponent class="head" v-if="headInfo && !isInsightPuppeteer" :headdata="headInfo" :menuKey="menuKey" @getInfo="getLeftStatus" />
    <div class="page-r">
      <!-- <news class="news_x" v-if="headInfo && system == 'bi'"></news> -->
      <div
        id="layoutid"
        class="page-main-scroll"
        :class="{
          hasnews: news && news.isShow && news.detailUrl && system == 'bi',
          unhashead: !isShowHead,
          iframeunhashead: isIframeShowHead || isInsightPuppeteer,
          isInsightPuppeteer: isInsightPuppeteer,
        }"
      >
        <router-view class="page-main" v-if="initdata"></router-view>
      </div>
    </div>
  </div>
</template>
<script>
import Vue from 'vue'
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getHomeInfo, getMetadata, getMetadataEnums, getGrouppreset, getFilterOperator, getProjectMalls } from '@/api/bi'
import { getanalysismaintInfo, getOrCreateProject } from '@/api/common.js'
import headerComponent from '@/componentsv3/headerComponent'
import news from '@/components/news.vue'
import watermark from '@/plugin/watermark.js'
import { getAttrMetadata, getTempBehaviorMetadata } from '@/api/attributeApi'
import { postAlarm } from '@/api/otherapi'
export default {
  name: 'layout',
  data() {
    return {
      headInfo: null,
      menuKey: '',
      initdata: false,
      projectlisturl: BI_config.dashboardUrl + BI_config.dashboardProxy + '/list',
      copyLastPath: '',
      isShowHead: true, // 是否显示头
      isIframeShowHead: true, // iframe是否显示头
      isInsightPuppeteer: location.href.includes('pageType=insightPuppeteer'), // 是否puppeteer 导出pdf
    }
  },
  components: {
    headerComponent,
    news,
  },
  computed: {
    ...mapState({
      news: state => state.news,
      defaultMenus: state => state.defaultMenus,
      basicInfo: state => state.basicInfo,
      system: state => state.system,
      foldStatus: state => state.foldStatus,
    }),
  },
  watch: {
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
    '$route.fullPath': function() {
      setTimeout(() => {
        this.init()
      }, 100)
    },
  },
  async created() {
    this.initShowHead()
    const system = this.$route.query.system || 'bi'
    let projectID = ''
    this.$store.commit('setSystem', system)
    if (system && (system == 'me' || system == 'sale')) {
      const mallID = this.$route.params.projectID || this.$route.query.projectID
      const projectinfo = await getOrCreateProject(mallID)
      projectID = projectinfo.data.id
    } else {
      projectID = this.$route.params.projectID || this.$route.query.projectID
    }

    if (!projectID) {
      return
      // window.location.href = BI_config.dashboardUrl + BI_config.dashboardProxy + '/list'
    }
    this.copyLastPath = JSON.parse(JSON.stringify(this.$route.path))
    Vue.headers = {
      'Mallcoo-BI-ProjectID': projectID,
    }
    Vue.headers['Accept-Language'] = 'zh-cn'
    if (system && system == 'me') {
      Vue.headers['Mallcoo-BI-Source'] = 'me_dashboard2.0'
    }
    if (system && system == 'crm') {
      Vue.headers['Mallcoo-BI-Source'] = 'crm_dashboard2.0'
    }
    if (system && system == 'sale') {
      Vue.headers['Mallcoo-BI-Source'] = 'sale_dashboard2.0'
    }
    await this.$commonJs._salejudge(this.$route)
    await this.getInfo()

    await this.init()
    await this.grouppreset()
    //元数据
    Promise.all([getMetadata(), getAttrMetadata(), getTempBehaviorMetadata(), getFilterOperator(), getProjectMalls(), getMetadataEnums()]).then(values => {
      this.$store.commit('setbehaviorMeta', values[0].data)
      this.$store.commit('setattributeMeta', values[1].data)
      this.$store.commit('setOriginTempBehaviorMeta', values[2].data)
      this.$store.commit('setOperators', values[3].data)
      this.initdata = true
      this.$store.commit('setProjectMalls', values[4].data)
      this.$store.commit('setMetaEnums', values[5].data)

      // 实体中文字典
      const entityCategorys = values[1].data.map(x => {
        return {
          code: x.code,
          name: x.name,
        }
      })
      this.$store.commit('setEntityCategorys', entityCategorys)
    })
    let menuCategory = this.$route?.meta?.code
    if (menuCategory == 'analysis') {
      getanalysismaintInfo().then(v => {
        this.$store.commit('setmaintInfo', v.data)
      })
    } else if (menuCategory == 'system') {
    }
  },
  methods: {
    initShowHead() {
      const unHeadList = [
        /\/analysis\/behavior/,
        /\/analysis\/attribute/,
        /\/analysis\/v3\/behavior\/\d*/,
        /\/analysis\/v3\/attribute\/\d*/,
        /\/analysis\/segment\/\d*/,
        /\/analysis\/template\/\d*/,
        /\/analysis\/advance\/\d*/,
        /\/analysis\/combinedList\/\d*/,
        /\/analysis\/combination\/\d*/,
      ]
      if (unHeadList.some(s => s.test(this.$route.path))) {
        this.isShowHead = false
      } else {
        this.isShowHead = true
      }

      this.isIframeShowHead = this.$route.query.isiframe
    },
    getInfo() {
      return new Promise(async (resolve, reject) => {
        try {
          this.info = await getHomeInfo()
          this.$store.commit('setBasicInfo', this.info.data)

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
    init() {
      let defaultMenus = this.defaultMenus
      if (defaultMenus.length === 0) {
        //权限 没菜单权限跳转404
        this.$router.push({ path: BI_config.analysisProxy + '/404' })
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
      this.initHight()
    },
    async grouppreset() {
      getGrouppreset().then(v => {
        this.$store.commit('setGrouppreset', v.data)
      })
    },
    initHight() {
      let pathName = this.$route.meta.name
      const projectID = this.$route.params.projectID || this.$route.query.projectID
      const childs = []
      if (this.$EnvIsMallcoo) {
        childs.push({
          code: 'bzlog',
          href: BI_config.analysisProxy + '/bzlog/' + projectID,
          menuType: 'Page',
          title: '操作日志',
        })
      }
      childs.push({
        code: 'visitLog',
        href: BI_config.analysisProxy + '/visitlog/' + projectID,
        menuType: 'Page',
        title: '访问日志',
      })
      if (this.$commonJs._point('BI_M0108')) {
        childs.push({
          code: 'subscribe',
          href: BI_config.analysisProxy + '/subscribe/' + projectID,
          menuType: 'Page',
          title: '订阅管理',
        })
      }
      if (this.$commonJs._point('BI_M0111')) {
        childs.push({
          code: 'earlywarn',
          href: BI_config.analysisProxy + '/earlywarn/' + projectID,
          menuType: 'Page',
          title: '预警管理',
        })
      }
      const log = {
        children: childs,
      }
      let newheadinfo = [...(this.headInfo || []), log]
      // 获取菜单
      let curlist =
        this.headInfo &&
        newheadinfo.filter((x, i) => {
          let cur =
            x.children &&
            x.children.filter((m, midx) => {
              if (m.title == pathName) {
                this.activeidx = midx.toString()
                return true
              } else if (m.menuType == 'Folder') {
                let cur2 =
                  m.children &&
                  m.children.filter((k, kidx) => {
                    if (k.title == pathName) {
                      this.activeidx = midx + '-' + kidx
                      return true
                    } else if (k.menuType == 'Folder') {
                      let cur3 =
                        k.children &&
                        k.children.filter((j, jidx) => {
                          if (j.title == pathName) {
                            this.activeidx = midx + '-' + jidx
                            return true
                          }
                        })
                      return cur3 && cur3.length > 0
                    } else {
                      if (k.title == pathName) {
                        this.activeidx = midx + '-' + kidx
                        return true
                      }
                    }
                  })
                return cur2 && cur2.length > 0
              } else {
                if (m.title == pathName) {
                  this.activeidx = midx.toString()
                  return true
                }
              }
            })
          if (cur && cur.length > 0) {
            this.menuKey = i
            return true
          }
        })
      this.leftInfo = curlist && curlist[0] ? curlist[0].children : this.leftInfo
    },
    getLeftStatus(e) {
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
          err.message.includes('Request failed with status code 400') ||
          err.message.includes('Request failed with status code 401'))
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
  min-height: 100%;
  .head {
    width: 100%;
    min-width: 1000px;
    height: 50px;
    background: #fff;
    // position: fixed;
    z-index: 99;
    transition: 0.3s ease-in-out;
  }
  .page-l {
    width: 250px;
    position: fixed;
    left: 0;
    top: 0;
    z-index: 100;
    bottom: 0;
    background: #fff;
    box-shadow: 0 0 11px 0 rgba(0, 0, 0, 0.12);
    transition: 0.3s ease-in-out;
    .logo {
      width: 100%;
      height: 50px;
      @include high_bg1($highcolor-cheng);
      a {
        width: 100%;
        height: 100%;
        img {
          width: 133px;
        }
      }
    }
  }
  .page-r {
    // margin-left: 250px;
    transition: 0.3s ease-in-out;
  }
  .news_x {
    left: 15px;
    width: calc(100% - 30px);
  }
}
</style>
<style lang="scss">
.layout {
  .page-l {
    .el-menu-left {
      padding-top: 10px;
      border-right: none;
      .el-submenu {
        &.is-opened {
          .el-submenu__title {
            i {
              transform: rotateZ(90deg);
            }
          }
        }
      }
      .el-submenu__title {
        height: 34px;
        line-height: 34px;
        font-weight: bold;
        padding-left: 10px !important;
        &:hover {
          background: none;
        }
        i {
          color: #d1d1d1;
          font-size: 14px;
          margin-right: 0;
        }
        .el-submenu__icon-arrow {
          display: none;
        }
      }
      .el-menu-item {
        height: 34px;
        line-height: 34px;
        margin-left: 12px;
        a {
          display: block;
          color: #244159;
          width: 100%;
          height: 100%;
          font-weight: bold;
        }
        &:hover {
          background: none;
          a {
            @include high_color1($highcolor-cheng);
          }
        }
        &.is-active {
          a {
            @include high_color1($highcolor-cheng);
          }
        }
      }
    }
  }
  .page-r {
    .page-main-scroll {
      min-width: 1200px;
      width: 100%;
      position: absolute;
      // margin: 0 15px;
      top: 70px;
      transition: 0.3s ease-in-out;
      height: calc(100% - 70px);
      overflow-y: auto;
      &::-webkit-scrollbar {
        background-color: #fff;
      }
      &::-webkit-scrollbar-thumb {
        background-color: #fff;
      }
      &:hover {
        &::-webkit-scrollbar-thumb {
          background-color: rgba(0, 0, 0, 0.2);
        }
      }
      .__view {
        width: 100% !important;
      }
      &.hasnews {
        top: 120px;
        height: calc(100% - 120px);
      }
      &.unhashead {
        top: 70px;
        height: calc(100% - 70px);
        overflow-y: auto;
        margin: 0;
      }
      &.iframeunhashead {
        top: 0px;
        height: calc(100% - 0px);
      }
    }
    .page-main {
      width: 100%;
      padding: 0;
      .home-top {
        position: absolute;
        top: 0;
        background: #fff;
        height: 50px;
        padding: 0 15px 0 20px;
        z-index: 222;
        // box-shadow: 0 0 11px 0 rgba(0, 0, 0, 0.12);
        transition: 0.3s ease-in-out;
      }
      .searchref {
      }
      .search {
        background: #fff;
        padding: 70px 15px 20px;

        border-bottom: 1px solid #e8ecf6;
      }
    }
  }

  &.foldLeft {
    .search-main-l {
      display: none;
      width: 0 !important;
    }
    .fold-left {
      left: -4px !important;
      i {
        transform: rotate(180deg);
      }
    }
  }
  &.foldRight {
    .chart-l {
      width: 100% !important;
    }
    .chart-r {
      display: none;
      width: 0 !important;
    }
    .fold-right {
      right: -4px !important;
      i {
        transform: rotate(180deg);
      }
    }
  }
}

.isInsightPuppeteer {
  > .home.page-main {
    width: 100% !important;
    margin: 0;
    .home-top {
      .btns {
        display: none;
      }
    }
    .insight-page {
      .portrait-head,
      .portrait-main {
        .add-btn {
          display: none;
        }
        .compare-item {
          .item-r {
            display: none;
          }
        }
        > .head-r {
          display: none;
        }
      }
      .cardHead {
        .head-r {
          display: none;
        }
      }
    }
  }
}
</style>
