<template>
  <div class="datasource">
    <h4>数据源</h4>
    <div class="databox">
      <div v-if="curcard" class="cardname wordellipsis">
        {{ curcard.isdelete ? '（已删除）' : '' }}{{ curcard.name }}
        <div class="namehover">
          <span @click="delcurcard">删除</span><span @click="hrefedit">编辑</span>
          <span v-if="curcard.iscardchange" @click="freshcard" :class="{ cardchange: curcard.iscardchange }">更新</span>
        </div>
      </div>
      <el-popover v-if="!curcard" popper-class="card-popper" placement="bottom-start" title=" " width="258" trigger="click" v-model="visible">
        <div class="cardmenu">
          <el-input v-model="listKeyWord" placeholder="请输入卡片关键字" size="small" @input="filterList"></el-input>
          <el-menu class="custom_menu" :default-openeds="defaultOpeneds" @select="handleSelect">
            <el-submenu :index="midx.toString()" v-for="(menu, midx) in showList" :key="midx">
              <template slot="title">
                <i class="el-icon-caret-right"></i>
                <span>{{ menu.name }}</span>
              </template>
              <el-menu-item-group>
                <el-menu-item
                  :key="cardidx"
                  :index="midx + '-' + cardidx"
                  v-for="(card, cardidx) in menu.bookmarks"
                  class="aaaa"
                  :class="{ checked: card.checked }"
                  >{{ card.name }}<b>({{ card.id }})</b></el-menu-item
                >
              </el-menu-item-group>
            </el-submenu>
          </el-menu>
        </div>
        <el-button slot="reference" class="addbtn" type="text" size="small"><i class="plusicon">+</i>选择卡片</el-button>
      </el-popover>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getCombinationMetadata } from '@/api/bi.js'
export default {
  props: ['resdata', 'setting'],
  data() {
    return {
      visible: false,
      curcard: null,
      listKeyWord: '',
      defaultOpeneds: [],
      copyList: [],
      showList: [],
    }
  },
  computed: {
    ...mapState({
      combinationList: state => state.combinationList,
      selectcard: state => state.selectcard,
    }),
  },

  created() {
    this.init()
  },
  methods: {
    init() {
      if (this.selectcard.bookmark) {
        const id = this.selectcard.bookmark.id
        let allbooks = []
        this.combinationList.forEach(x => {
          allbooks = [...allbooks, ...x.bookmarks]
        })
        const oldcard = allbooks.find(x => {
          return x.id === id
        })
        this.curcard = this.selectcard.bookmark
        if (!oldcard) {
          this.curcard.isdelete = true
        } else if (oldcard.hash != this.curcard.hash) {
          this.curcard.iscardchange = true
        }
      }

      const cardtype = this.selectcard.cardtype
      const copylist = JSON.parse(JSON.stringify(this.combinationList))
      this.copyList = copylist.filter(x => {
        x.bookmarks = x.bookmarks.filter(book => {
          const definition = JSON.parse(book.definition)
          return definition.settings.type === cardtype
        })
        if (x.bookmarks.length > 0) {
          return x
        }
      })
      this.showList = JSON.parse(JSON.stringify(this.copyList))
    },
    addCard() {},
    filterList() {
      let copylist = JSON.parse(JSON.stringify(this.copyList))
      if (this.listKeyWord) {
        copylist.forEach(x => {
          x.bookmarks = x.bookmarks.filter(m => {
            return this.$commonJs.matchSoftly(m.name, this.listKeyWord) || String(m.id).includes(this.listKeyWord)
          })
        })
        setTimeout(() => {
          copylist.forEach((x, sidx) => {
            this.defaultOpeneds.push(sidx.toString())
          })
        }, 100)
      }
      this.showList = copylist
    },
    //选中卡片 更新仪表盘内卡片
    handleSelect(key, keypath) {
      const splitkey = key.split('-')
      this.curcard = this.showList[keypath[0]].bookmarks[splitkey[1]]
      this.visible = false
      this.Event.$emit('cardchange', this.curcard)
    },
    delcurcard() {
      this.curcard = null
      this.Event.$emit('cardchange', this.curcard)
    },
    hrefedit() {
      if (this.curcard.isdelete) {
        this.$confirm('该卡片已删除，不支持编辑！', '提示', {
          confirmButtonText: '确定',
          showCancelButton: false,
          type: 'warning',
        })
        return
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/${this.curcard.category}/${this.$route.params.projectID}/${this.curcard.id}`,
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href, '_blank')
    },
    async freshcard() {
      // if (this.curcard.isdelete) {
      //   this.$confirm('该卡片已删除，不支持更新！', '提示', {
      //     confirmButtonText: '确定',
      //     showCancelButton: false,
      //     type: 'warning',
      //   })
      //   return
      // }
      let changeres = await getCombinationMetadata(this.curcard.id)
      //如果图表类型改变
      const changesettings = JSON.parse(changeres.data.definition).settings
      if (this.curcard.settings.type !== changesettings.type) {
        this.$confirm('该卡片图表类型已修改，请删除后重新添加！', '提示', {
          confirmButtonText: '确定',
          showCancelButton: false,
          type: 'warning',
        })
        return
      }
      this.Event.$emit('cardchange', changeres.data)
      //更新 showList 的卡片
      this.showList.forEach(x => {
        x.bookmarks.forEach(b => {
          if (b.id === changeres.data.id) {
            b = changeres.data
          }
        })
      })
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.datasource {
  margin-bottom: 15px;
  h4 {
    margin-bottom: 10px;
    line-height: 30px;
    font-size: 14px;
    border-bottom: 1px solid #e8ecf6;
  }
  .databox {
    .cardname {
      background: #f5f7fa;
      padding: 3px 10px;
      min-height: 25px;
      border-radius: 20px;
      word-break: break-all;
      text-align: center;
      position: relative;
      &:hover {
        .namehover {
          display: block;
        }
      }
      .namehover {
        display: none;
        width: 100%;
        height: 100%;
        background: #f5f7fa;
        text-align: center;
        line-height: 24px;
        position: absolute;
        top: 0;
        left: 0;
        span {
          margin: 0 5px;
          cursor: pointer;
          &:hover {
            @include high_color1($highcolor-cheng);
          }
        }
      }
    }
    .cardmenu {
      > .el-input {
        margin: 10px 0;
      }
    }
    .addbtn {
      font-size: 14px;
      margin-bottom: 5px;
      @include high_color1($highcolor-cheng);
    }
  }
}
</style>
<style lang="scss">
.card-popper {
  width: 248px;
}
.cardmenu {
  .custom_menu {
    border-right: 0;
    // background: #f7f7f7;
    max-height: 400px;
    overflow: auto;
    .checked {
      color: #ff8500;
    }
    .el-submenu {
      &.is-opened {
        .el-icon-caret-right {
          transform: rotateZ(90deg);
        }
      }
      .el-submenu__icon-arrow {
        display: none;
      }
      .el-submenu__title {
        height: 40px;
        line-height: 40px;
        padding: 0 !important;
      }
      .el-menu {
        // background: #f7f7f7;
        .el-menu-item-group {
          .el-menu-item-group__title {
            display: none;
          }
          ul {
            li {
              height: 32px;
              line-height: 32px;
              padding-left: 20px !important;
              padding-right: 0 !important;
              b {
                font-weight: normal;
                color: #999;
                margin-left: 4px;
              }
            }
          }
        }
      }
    }
  }
}
</style>
