<template>
  <div class="analysis-menu">
    <div class="menu-list" v-for="(list, listidx) in analysisList" :key="listidx">
      <h3>{{ list.title }}</h3>
      <div class="list">
        <div class="list-item" v-for="(item, itemidx) in list.children" :key="itemidx" :class="{ active: listidx + '-' + itemidx == activeIdx }">
          <router-link :to="item.href | hrefFilter">{{ item.title }}</router-link>
        </div>
        <div class="more-children" v-if="list.moreChildren">
          <div class="more-btn" @click="popVisible = !popVisible">
            <span v-text="popVisible ? '收起' : '更多'"></span>
            <i :class="!popVisible ? 'el-icon-arrow-down' : 'el-icon-arrow-up'"></i>
          </div>
          <el-collapse-transition>
            <div class="more-list" v-if="popVisible">
              <div class="list-item" v-for="(item, itemidx) in list.moreChildren" :key="itemidx" :class="{ active: listidx + '-2-' + itemidx == activeIdx }">
                <router-link :to="item.href | hrefFilter">{{ item.title }}</router-link>
              </div>
            </div>
          </el-collapse-transition>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
import BI_config from '@/utils/config'
export default {
  props: ['propdata'],
  data() {
    return {
      analysisList: [],
      popVisible: false,
      activeIdx: '',
    }
  },
  computed: {},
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
  created() {
    this.init()
  },
  methods: {
    init() {
      this.analysisList = this.propdata.children.map(x => {
        let newx = _.cloneDeep(x)
        if (newx.code == 'AttributeAnanalysis') {
          const moreChildren = newx.children.slice(5)
          newx.moreChildren = moreChildren
          newx.children = newx.children.slice(0, 5)
        }

        return newx
      })
      this.initHight()
    },
    initHight() {
      let pathName = this.$route.meta.name
      this.activeIdx = ''
      this.analysisList.forEach((x, xidx) => {
        if (x.menuType == 'Folder') {
          let newcidx = ''
          let findHref = x.children.find((c, cidx) => {
            newcidx = cidx
            const v3path = location.pathname.replace('/analysis/v3', '/v2/analysis')
            return c.href == BI_config.analysisUrl + location.pathname + location.search || c.href == BI_config.analysisUrl + v3path + location.search
          })
          if (!findHref && x.moreChildren) {
            findHref = x.moreChildren.find((c, cidx) => {
              newcidx = '2-' + cidx
              const v3path = location.pathname.replace('/analysis/v3', '/v2/analysis')
              return c.href == BI_config.analysisUrl + location.pathname + location.search || c.href == BI_config.analysisUrl + v3path + location.search
            })
          }
          if (findHref) {
            this.activeIdx = xidx + '-' + newcidx
          }
        }
      })
      console.log(this.activeIdx)
      if (!this.activeIdx) {
        this.analysisList.forEach((x, xidx) => {
          if (x.menuType == 'Folder') {
            let newcidx = ''
            const findHref = x.children.find((c, cidx) => {
              newcidx = cidx
              return c.title == pathName
            })
            if (findHref) {
              this.activeIdx = xidx + '-' + newcidx
            }
          }
        })
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.analysis-menu {
  padding: 10px 20px;
  display: flex;
  .menu-list {
    width: 97px;
    text-align: left;
    &:last-of-type .list {
      border: none;
    }
    h3 {
      font-size: 14px;
      margin-bottom: 10px;
      padding-left: 20px;
      color: #333;
      white-space: nowrap;
    }
    .list {
      height: calc(100% - 30px);
      padding-right: 20px;
      border-right: 1px solid #e8ecf6;
    }
    .list-item {
      line-height: 30px;
      font-size: 14px;
      padding-left: 20px;
      cursor: pointer;
      &:hover a {
        @include high_color1($highcolor-cheng);
      }
      a {
        display: block;
        color: #333;
        white-space: nowrap;
      }
      &.active {
        a {
          @include high_color1($highcolor-cheng);
        }
      }
    }
    .more-children {
      position: relative;
      .more-btn {
        color: #999;
        cursor: pointer;
        margin-top: 5px;
        margin-left: 20px;
        span {
          margin-right: 3px;
        }
      }
      .more-list {
        position: absolute;
        top: 25px;
        padding: 10px 15px 10px 0;
        box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.08);
        border-radius: 4px;
        background: #fff;
      }
      .list-item {
        word-break: keep-all;
      }
    }
  }
}
</style>
