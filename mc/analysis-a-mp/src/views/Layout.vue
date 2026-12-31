<template>
  <div class="layout" :class="{ closeLeft: closeLeft }">
    <!-- <div class="page-l">
      <div class="logo">
        <a class="dis_flex_center" :href="projectlisturl" target="_self">
          <img src="../assets/images/eyelogo.png" alt />
        </a>
      </div>
      <el-menu :default-active="activeidx" :default-openeds="openeds" class="el-menu-left" @open="handleOpen" @close="handleClose">
        <div v-for="(menu, idx1) in leftInfo" :key="idx1">
          <el-submenu :index="idx1.toString()" v-if="menu.menuType == 'Folder'">
            <template slot="title">
              <i class="el-icon-caret-right"></i>
              <span>{{ menu.title }}</span>
            </template>
            <el-menu-item :index="idx1 + '-' + idx2" v-for="(item, idx2) in menu.children" :key="idx2">
              <router-link :to="item.href | hrefFilter" @click.native="updateRouteKey(item.href)">{{ item.title }}</router-link>
            </el-menu-item>
          </el-submenu>
          <el-menu-item :index="idx1.toString()" v-if="menu.menuType != 'Folder'">
            <router-link :to="menu.href | hrefFilter" @click.native="updateRouteKey(menu.href)">{{ menu.title }}</router-link>
          </el-menu-item>
        </div>
      </el-menu>
    </div> -->
    <div class="page-r">
      <headerComponent class="head" v-if="headInfo" :headdata="headInfo" :menuKey="menuKey" @getInfo="getLeftStatus"></headerComponent>
      <!-- <news v-if="headInfo && system == 'bi'"></news> -->
      <div
        id="layoutid"
        class="page-main-scroll"
        :class="{ hasnews: news && news.isShow && news.detailUrl && system == 'bi', unhashead: !isShowHead }"
        :style="{ width: closeLeft ? 'calc(100% - 0px)' : 'calc(100% - 0px)' }"
      >
        <router-view class="page-main" v-if="initdata" :key="routeKey"></router-view>
      </div>
    </div>
  </div>
</template>
<script>
import Vue from 'vue'
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getHomeInfo, getMetadata, getMetadataEnums, getGrouppreset, getFilterOperator, getProjectMalls } from '@/api/bi'
import { getanalysismaintInfo } from '@/api/common.js'
import headerComponent from '@/components/headerComponent'
import news from '@/components/news.vue'
import watermark from '@/plugin/watermark.js'
import { getAttrMetadata, getTempBehaviorMetadata } from '@/api/attributeApi'
import { postAlarm } from '@/api/otherapi'
export default {
  name: 'layout',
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
      leftInfo: [],
      menuKey: '',
      activeidx: '',
      openeds: [0],
      routeKey: Symbol(),
      initdata: false,
      hightIdx: 0,
      projectlisturl: BI_config.dashboardUrl + BI_config.dashboardProxy + '/list',
      copyLastPath: '',
      isShowHead: true, // 是否显示头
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
    }),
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
  async created() {
    this.initShowHead()
    const projectID = this.$route.params.projectID || this.$route.query.projectID
    if (!projectID) {
      // window.location.href = BI_config.dashboardUrl + BI_config.dashboardProxy + '/list'
      return
    }
    this.copyLastPath = JSON.parse(JSON.stringify(this.$route.path))

    Vue.headers = {
      'Mallcoo-BI-ProjectID': projectID,
    }
    Vue.headers['Accept-Language'] = 'zh-cn'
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
        // /\/analysis\/behavior/,
        // /\/analysis\/v3\/behavior\/\d*/,
        // /\/analysis\/v3\/attribute\/\d*/,
        // /\/analysis\/segment\/\d*/,
        // /\/analysis\/template\/\d*/,
        // /\/analysis\/advance\/\d*/,
        // /\/analysis\/combinedList\/\d*/,
        // /\/analysis\/combination\/\d*/,
      ]
      if (unHeadList.some(s => s.test(this.$route.path))) {
        this.isShowHead = false
      } else {
        this.isShowHead = true
      }
    },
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
        this.$router.push({ path: BI_config.analysisProxy + '/404' })
      } else {
        this.leftInfo = defaultMenus[0].children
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

        this.initHight()
      }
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
              if (m.menuType == 'Folder') {
                let cur2 =
                  m.children &&
                  m.children.filter((k, kidx) => {
                    if (k.title == pathName) {
                      this.activeidx = midx + '-' + kidx
                      return true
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
    .head {
      width: 100%;
      min-width: 1000px;
      height: 50px;
      background: #fff;
      // position: fixed;
      z-index: 99;
      transition: 0.3s ease-in-out;
    }
  }
  &.closeLeft {
    .page-l {
      left: -250px;
      transition: 0.3s ease-in-out;
      .tree-box {
        .addbtn {
          display: none;
        }
      }
    }
    .page-r {
      margin-left: 0;
      transition: 0.3s ease-in-out;
      .head {
        width: 100%;
        min-width: 1000px;
      }
    }
    .news {
      width: calc(100% - 40px);
      left: 20px;
      transition: 0.3s ease-in-out;
    }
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
      position: absolute;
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
    }
    .page-main {
      width: 100%;
      padding: 0;
      .home-top {
        position: absolute;
        background: #fff;
        height: 50px;
        padding: 0 15px 0 20px;
        z-index: 222;
        border-bottom: 1px solid #e8ecf6;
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
}
</style>
