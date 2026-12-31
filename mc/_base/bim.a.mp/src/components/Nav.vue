<template>
  <div class="nav">
    <el-menu
      class="el-menu-nav"
      background-color="#fff"
      text-color="#333"
      active-text-color="#333"
      :default-active="activeIndex"
      :default-openeds="defaultOpeneds"
    >
      <el-submenu v-for="(m, i) in menus" :key="i" :index="i.toString()">
        <template slot="title">
          <!-- <i class="el-icon-caret-right" /> -->
          <span>{{ m.title }}</span>
        </template>
        <el-menu-item v-for="(c, j) in m.children.filter(x => x.menuType == 'Page')" :key="j" :index="i + '-' + j">
          <a @click="tolink(c.href)">{{ c.title }}</a>
        </el-menu-item>
      </el-submenu>
    </el-menu>
  </div>
</template>

<script>
import store from '../store'
export default {
  components: {},
  props: [],
  filters: {
    hrefFilter(s) {
      let idx = (s.includes('/v2') && s.indexOf('/v2')) || (s.includes('.com') && s.indexOf('.com/') + 4) || (s.includes('.cn') && s.indexOf('.cn/') + 3)
      return s.substring(idx)
    },
  },
  data() {
    return {
      activeIndex: '',
      defaultOpeneds: ['0', '1', '2', '3', '4', '5', '6', '7', '8'],
      navlist: [{}],
      menus: [],
    }
  },
  created() {
    this.highlight()
  },
  mounted() {},
  methods: {
    init() {},
    highlight() {
      let path = this.$route.path
      let menus = store.state.menus
      menus.forEach((m, midx) => {
        m.children = m.children || []
        m.children.forEach((c, cidx) => {
          if (
            (c.href.includes('metadata') && path.includes('metadata')) ||
            (c.href.includes('template') && path.includes('template')) ||
            (c.href.includes('dataCenter/import/mp/statistics') && path.includes('dataCenter/import/mp/statistics')) ||
            (c.href.includes('dataCenter/import/interface/detail') && path.includes('dataCenter/import/interface/detail')) ||
            (c.href.includes('dataCenter/import/interface/statistics') && path.includes('dataCenter/import/interface/statistics')) ||
            (c.href.includes('dataCenter/import/interface/filter') && path.includes('dataCenter/import/interface/filter')) ||
            (c.href.includes('dataCenter/import/excel/files') && path.includes('dataCenter/import/excel/files')) ||
            (c.href.includes('dataCenter/import/excel/files') && path.includes('dataCenter/import/excel/event/upload')) ||
            (c.href.includes('dataCenter/import/excel/files') && path.includes('dataCenter/import/excel/entity/upload')) ||
            (c.href.includes('dataCenter/import/excel/statistics') && path.includes('dataCenter/import/excel/statistics')) ||
            (c.href.includes('dataCenter/targetMeasure') && path.includes('dataCenter/targetMeasure')) ||
            (c.href.includes('dataCenter/appid/index') && path.includes('dataCenter/appid/index')) ||
            (c.href.includes('dataCenter/appid/interface') && path.includes('dataCenter/appid/interface')) ||
            (c.href.includes('permissions/users') && path.includes('permissions/users')) ||
            (c.href.includes('permissions/roles') && path.includes('permissions/roles')) ||
            (c.href.includes('manage/project/list') && path.includes('manage/project/list')) ||
            (c.href.includes('manage/project/list') && path.includes('manage/project/add')) ||
            (c.href.includes('manage/project/list') && path.includes('manage/project/edit')) ||
            (c.href.includes('manage/project/groups') && path.includes('manage/project/groups')) ||
            (c.href.includes('manage/project/resetLogs') && path.includes('manage/project/resetLogs')) ||
            (c.href.includes('manage/project/reset') && path.includes('manage/project/reset')) ||
            (c.href.includes('manage/track/logs') && path.includes('manage/track/logs')) ||
            (c.href.includes('manage/track/modules') && path.includes('manage/track/modules')) ||
            (c.href.includes('manage/track/marks') && path.includes('manage/track/marks')) ||
            (c.href.includes('manage/track/error/statistics') && path.includes('manage/track/error/statistics')) ||
            (c.href.includes('manage/track/earlywarn') && path.includes('manage/track/earlywarn')) ||
            (c.href.includes('manage/track/pageComponent') && path.includes('manage/track/pageComponent')) ||
            (c.href.endsWith('manage/downCenter') && /manage\/downcenter((\/)|(\/\d+))?$/.test(path.toLowerCase())) ||
            (c.href.toLowerCase().endsWith('manage/downcenter/file/audit') && path.toLowerCase().endsWith('manage/downcenter/file/audit')) ||
            (c.href.includes('manage/bzlog') && path.includes('manage/bzlog')) ||
            (c.href.includes('manage/track/pagevisit') && path.includes('manage/track/pagevisit')) ||
            (c.href.includes('manage/track/b/module') && path.includes('manage/track/b/module')) ||
            (c.href.includes('manage/project/migrationPlan') && path.includes('manage/project/migrationPlan'))
          ) {
            this.activeIndex = midx + '-' + cidx
          }
        })
      })
      this.menus = menus
    },
    tolink(s) {
      if (s) {
        let idx = 0
        if (s.includes('.cn/')) {
          idx = s.indexOf('.cn/')
        } else if (s.includes('.net/')) {
          idx = s.indexOf('.net/')
        }
        if (idx > 0) {
          const path = s.indexOf('.net/') ? s.substring(idx + 4) : s.substring(idx + 3)
          this.$router.push({ path: path })
        } else {
          this.$router.push({ path: s })
        }
      }
    },
  },
}
</script>

<style lang="scss" scoped></style>
