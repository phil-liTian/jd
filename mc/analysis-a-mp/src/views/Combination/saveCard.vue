<template>
  <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
    <h2>{{ cardinfo.cardname }}</h2>
    <div class="btns dis_flex">
      <el-popover popper-class="save-popper" width="400" trigger="manual" placement="bottom-end" v-model="visible">
        <div class="cardsbox">
          <el-tabs v-if="!isnewcard && activeName" v-model="activeName" @tab-click="tabsClick">
            <el-tab-pane label="更新当前卡片" name="update"> </el-tab-pane>
            <el-tab-pane label="另存为新卡片" name="addnew"> </el-tab-pane>
          </el-tabs>
          <div v-if="activeName == 'update'" class="tabitem update">
            <h3>
              添加到数据面板
              <i class="wenhao iconfont iconwenhao4"
                ><span>(每个数据面板最多添加{{ maxSizeOfDashboardBookmark }}个卡片)</span></i
              >
            </h3>
            <div class="carlist">
              <ul>
                <li v-for="(card, cidx) in updataList" :key="cidx">{{ card.name }} <i @click="delcard(cidx)">删除</i></li>
              </ul>
              <el-popover placement="right-start" width="290" v-model="addcardvisible" trigger="click">
                <div class="treebox" @mouseleave="mouseleave">
                  <el-input type="text" v-model="cardKeyword" placeholder="请输入关键字" size="small" @input.native="filterCard"></el-input>
                  <el-tree :data="showTrees" :props="defaultProps" node-key="id" :default-expanded-keys="defaultKeys" @node-click="treesClick">
                    <div slot-scope="{ node, data }">
                      <template v-if="data.nodeType == 'Folder'">
                        <span>{{ node.label }}</span>
                      </template>
                      <template v-if="data.nodeType == 'Page'">
                        <span :class="{ fullcard: data.isFull }"
                          >{{ node.label }}<b class="cardcount">({{ data.bookmarkCount }})</b></span
                        >
                      </template>
                    </div>
                  </el-tree>
                </div>
                <el-button type="text" slot="reference">+ 选择数据面板</el-button>
              </el-popover>
            </div>
          </div>
          <div v-if="activeName == 'addnew'" class="tabitem addnew">
            <h3>
              添加到数据面板
              <i class="wenhao iconfont iconwenhao4"
                ><span>(每个数据面板最多添加{{ maxSizeOfDashboardBookmark }}个卡片)</span></i
              >
            </h3>
            <div class="carlist">
              <ul>
                <li v-for="(card, cidx) in updataList" :key="cidx">{{ card.name }} <i @click="delcard(cidx)">删除</i></li>
              </ul>
              <template>
                <el-popover placement="right-start" width="290" v-model="addcardvisible" trigger="click">
                  <div class="treebox" @mouseleave="mouseleave">
                    <el-input type="text" v-model="cardKeyword" placeholder="请输入关键字" size="small" @input.native="filterCard"></el-input>
                    <el-tree :data="showTrees" :props="defaultProps" node-key="id" :default-expanded-keys="defaultKeys" @node-click="treesClick">
                      <div slot-scope="{ node, data }">
                        <template v-if="data.nodeType == 'Folder'">
                          <span>{{ node.label }}</span>
                        </template>
                        <template v-if="data.nodeType == 'Page'">
                          <span :class="{ fullcard: data.isFull }"
                            >{{ node.label }}<b class="cardcount">({{ data.bookmarkCount }})</b></span
                          >
                        </template>
                      </div>
                    </el-tree>
                  </div>
                  <el-button type="text" slot="reference">+ 选择数据面板</el-button>
                </el-popover>
              </template>
            </div>
          </div>
        </div>
        <div class="popover-content">
          <!-- <el-input
            :rows="5"
            size="small"
            type="textarea"
            class="textarea"
            maxlength="100"
            placeholder="可输入备注信息，100字以内"
            v-model="content"
          ></el-input> -->
          <div class="popover-btns">
            <el-button size="mini" round @click="visible = false">取消</el-button>
            <el-button size="mini" round @click="save" type="primary">确定</el-button>
          </div>
        </div>
        <!-- <el-button plain size="small" slot="reference" @click="backBtn">取消</el-button> -->
        <el-button type="primary" size="small" slot="reference" @click="savebtn">保存</el-button>
      </el-popover>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getDashboardTrees, postBookmark, putBookmark } from '@/api/bi.js'

// 保存卡片 更新 或者 新增
export default {
  props: ['cardinfo', 'bookmarkres', 'charttime', 'cardlist', 'griddata', 'nameinfo', 'contrastType'],
  data() {
    return {
      visible: false,
      addcardvisible: false,
      content: '',
      isnewcard: false,
      activeName: '',
      copyList: [], //拷贝含有卡片的数据面板
      updataList: [], //含有卡片的数据面板
      maxSizeOfDashboardBookmark: 0,
      copyTrees: [], //接口获取tree
      treesList: [], //排除已选的tree
      showTrees: [], //显示的tree

      defaultProps: {
        children: 'children',
        label: 'name',
      },
      defaultKeys: [],
      cardKeyword: '',
      save: this.$commJs2.debounce(this.savefun, 1000, true),
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  created() {
    this.content = this.nameinfo.content
    this.init()
  },
  methods: {
    mouseleave() {
      this.addcardvisible = false
    },
    savebtn() {
      this.visible = true
    },
    backBtn() {
      // this.$router.go(-1)
      // window.history.back()
      // location.href = `${BI_config.dashboardUrl}${BI_config.dashboardProxy}/index/${this.$route.query.projectID}?projectID=${this.$route.query.projectID}`
      if (_window.opener) {
        // 关闭当前窗口
        _window.close()
        if (!_window.opener.closed) {
          _window.opener.focus()
        }
      } else {
        // 如果是单独访问的
        if (_window.history.length > 1) {
          this.$router.go(-1)
        } else {
          _window.open('', '_self').close()
        }
      }
    },
    async init() {
      const res = await getDashboardTrees()
      let ids = []
      if (this.$route.query && this.$route.query.dashboardID) {
        ids.push(Number(this.$route.query.dashboardID))
      }
      if (Object.keys(this.bookmarkres).length == 0) {
      } else {
        ids.push(...this.bookmarkres.dashboardIDs)
      }
      res.data.trees = res.data.trees.filter(x => {
        if (x.nodeType == 'Folder') {
          if (!x.disabled) {
            //有访问权限
            return true
          } else {
            //没有访问权限 只保留卡片初始引用的数据面板
            x.children = x.children.filter(y => ids.includes(y.id))
            return x.children.length > 0
          }
        } else {
          if (!x.disabled) {
            return true
          } else {
            return ids.includes(x.id)
          }
        }
      })
      this.copyTrees = res.data.trees
      this.maxSizeOfDashboardBookmark = res.data.maxSize
      this.inittrees(this.bookmarkres.dashboardIDs)
      this.showTrees = JSON.parse(JSON.stringify(this.treesList))
      this.getUpdataList()
    },
    getUpdataList() {
      // 如果链接有 dashboardID 默认添加
      let list = []
      let Ids = []
      if (this.$route.query && this.$route.query.dashboardID) {
        Ids.push(Number(this.$route.query.dashboardID))
      }
      if (Object.keys(this.bookmarkres).length == 0) {
        this.isnewcard = true
        this.activeName = 'addnew'
      } else {
        this.activeName = 'update'
        Ids = Ids.concat(this.bookmarkres.dashboardIDs)
      }
      if (Ids.length > 0) {
        this.copyTrees.forEach(x => {
          if (x.nodeType == 'Folder') {
            x.children.forEach(c => {
              if (Ids.includes(c.id)) {
                list.push(c)
              }
            })
          } else {
            if (Ids.includes(x.id)) {
              list.push(x)
            }
          }
        })
      }
      this.updataList = list
    },
    tabsClick(tab, evt) {
      if (tab.name == 'update') {
        this.updataList = this.copyList
      }
      if (tab.name == 'addnew') {
        this.copyList = JSON.parse(JSON.stringify(this.updataList))
        this.updataList = []
      }
      this.inittrees()
    },
    treesClick(e) {
      if (e.nodeType == 'Folder') {
      } else {
        if (e.isFull) {
        } else {
          this.updataList.push(e)
          this.inittrees()
        }
      }
    },
    inittrees(dashboardIDs) {
      const copyTrees = JSON.parse(JSON.stringify(this.copyTrees))
      const Ids = dashboardIDs
        ? dashboardIDs
        : this.updataList.map(x => {
            return x.id
          })
      this.treesList = copyTrees.filter(el => {
        if (el.nodeType == 'Folder' && el.children) {
          el.children = el.children.filter(e => {
            return !Ids.includes(e.id)
          })
          return el.children.length > 0
        } else {
          return !Ids.includes(el.id)
        }
      })
      this.filterCard()
    },
    filterCard() {
      setTimeout(() => {
        //关键字不为空 则拷贝数据查询 否则等于全部数据
        let tree = JSON.parse(JSON.stringify(this.treesList))
        if (this.cardKeyword) {
          this.defaultKeys = tree.map(x => {
            return x.id
          })
        } else {
          this.defaultKeys = []
        }
        this.showTrees = tree.filter(el => {
          if (el.nodeType == 'Folder' && el.children) {
            el.children = el.children.filter(e => {
              return e.name && e.name.includes(this.cardKeyword)
            })
            return el.children.length > 0
          } else {
            return el.name && el.name.includes(this.cardKeyword)
          }
        })
        this.listkey++
      }, 100)
    },
    delcard(idx) {
      this.updataList.splice(idx, 1)
      this.inittrees()
    },
    cancel() {
      this.visible = false
      setTimeout(() => {
        this.updataList = JSON.parse(JSON.stringify(this.copyList))
        this.inittrees()
      }, 300)
    },
    async savefun() {
      let nores = false
      this.visible = false
      if (!this.$commonJs._point('BI_F0001')) {
        this.$alert(`您的权限不足, 无法保存卡片`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }

      const analyses = this.cardlist.map((x, i) => {
        const pos = {
          col: this.griddata[i].h,
          row: this.griddata[i].w,
          x: this.griddata[i].x,
          y: this.griddata[i].y,
        }
        if (x.cardtype === 'word') {
          if (!x.chartoption.searchRes && x.chartoption.searchRes !== '0') {
            nores = true
          } else {
            return {
              words: x.chartoption.searchRes,
              position: pos,
              settings: x.chartoption.chartSetting,
            }
          }
        } else {
          if (!x.bookmark) {
            nores = true
          } else {
            let parameter = JSON.parse(x.bookmark.definition).parameter
            const styleSet = x.chartoption?.chartSetting?.styleSet ?? null
            if (styleSet && styleSet.allDimValues) {
              parameter.enableHistory = styleSet.allDimValues
            }
            const definition = { parameter: parameter }
            return {
              id: x.bookmark.id,
              hash: x.bookmark.hash,
              name: x.bookmark.name,
              category: x.bookmark.category,
              definition: JSON.stringify(definition),
              position: pos,
              settings: x.chartoption.chartSetting,
            }
          }
        }
      })
      if (nores) {
        this.$alert(`请完善全部图表`, '提示', {
          confirmButtonText: '确定',
        })
        return
      }

      if (analyses.length === 0) {
        this.$alert(`至少选择一个卡片`, '提示', {
          confirmButtonText: '确定',
        })
        return
      }

      let definition = {
        parameter: {
          analyses: analyses,
          timeRanges: this.charttime,
          contrastType: this.contrastType,
        },
        settings: {
          nameCN: this.nameinfo.nameCN,
          nameEN: this.nameinfo.nameEN,
        },
      }
      const Ids = this.updataList.map(x => {
        return x.id
      })
      if (Ids.length > 1) {
        this.$message.error('一个卡片只能添加到一个数据面板')
        return
      }
      let param = {
        nameCN: this.nameinfo.nameCN,
        nameEN: this.nameinfo.nameEN,
        content: this.nameinfo.content,
        category: this.cardinfo.category,
        definition: definition,
        dashboardIDs: Ids,
      }
      // if (['segment', 'attribute'].includes(this.cardinfo.category)) {
      //   param.actor = this.chartoption.searchParam.category
      // }
      // if (this.cardinfo.category == 'template') {
      //   param.referenceID = this.cardinfo.curTemp.id
      // }
      if (!param.nameCN) {
        this.$message.warning('请填写中文标题')
        return
      }
      // let nameCNValidation = this.$commonJs.containsSpecialCharacters(param.nameCN)
      // let nameENValidation = this.$commonJs.containsSpecialCharacters(param.nameEN)
      // if (!nameCNValidation.isValid || !nameENValidation.isValid) {
      //   this.$message.warning(`卡片标题不能包含${nameCNValidation.pattern}等特殊符号`)
      //   return
      // }
      // 不管更新还是另存为 只要添加到了数据面板 就跳到第一个数据面板
      const firstdashboardcard = this.updataList[0]
      // 不能超过 maxSizeOfDashboardBookmark 个卡片
      const bookmarkCount = firstdashboardcard && firstdashboardcard.bookmarkCount
      if (this.activeName == 'update') {
        if (bookmarkCount > this.maxSizeOfDashboardBookmark) {
          this.$message.warning(`数据面板不能超过${this.maxSizeOfDashboardBookmark}个卡片！`)
          return
        }
        param.id = this.$route.params.bookmarkId
        putBookmark(param).then(v => {
          this.visible = false
          if (firstdashboardcard && !firstdashboardcard.disabled) {
            window.location.href =
              BI_config.dashboardUrl +
              BI_config.dashboardProxy +
              '/Index/' +
              this.$route.params.projectID +
              '#/' +
              firstdashboardcard.id +
              '?projectID=' +
              this.$route.params.projectID
          } else {
            // this.$router.push({
            //   path: BI_config.analysisProxy + '/bookmark/' + this.$route.params.projectID + '/' + this.cardinfo.category,
            // })
            window.location.href =
              BI_config.analysisUrl +
              BI_config.analysisProxy +
              '/bookmark/' +
              this.$route.params.projectID +
              '/' +
              this.cardinfo.category +
              '?projectID=' +
              this.$route.params.projectID
          }
        })
      } else {
        if (bookmarkCount >= this.maxSizeOfDashboardBookmark) {
          this.$message.warning(`数据面板不能超过${this.maxSizeOfDashboardBookmark}个卡片！`)
          return
        }
        postBookmark(param).then(v => {
          if (firstdashboardcard && !firstdashboardcard.disabled) {
            window.location.href =
              BI_config.dashboardUrl +
              BI_config.dashboardProxy +
              '/Index/' +
              this.$route.params.projectID +
              '#/' +
              firstdashboardcard.id +
              '?projectID=' +
              this.$route.params.projectID
          } else {
            // this.$router.push({
            //   path: BI_config.analysisProxy + '/bookmark/' + this.$route.params.projectID + '/' + this.cardinfo.category,
            // })
            window.location.href =
              BI_config.analysisUrl +
              BI_config.analysisProxy +
              '/bookmark/' +
              this.$route.params.projectID +
              '/' +
              this.cardinfo.category +
              '?projectID=' +
              this.$route.params.projectID
          }
        })
      }
    },
  },
}
</script>

<style lang="scss">
.save-popper {
  .cardsbox {
    .el-tabs {
      .el-tabs__nav {
        width: 100%;
        .el-tabs__item {
          width: 50%;
          text-align: center;
        }
        .el-tabs__active-bar {
          height: 4px;
          border-radius: 4px;
        }
      }
    }
  }
}
</style>
<style lang="scss" scoped>
.save-popper {
  .cardsbox {
    .tabitem {
      h3 {
        font-weight: normal;
        margin-bottom: 10px;
        .wenhao {
          span {
            font-size: 12px;
            color: #7b829e;
            width: 220px;
            left: 20px;
            top: -10px;
          }
        }
      }
      .carlist {
        border: 1px solid #e8ecf6;
        margin-bottom: 10px;
        padding: 0 10px;
        ul {
          li {
            display: inline-block;
            border-radius: 20px;
            background: #e9f3ff;
            font-size: 14px;
            color: #7b829e;
            position: relative;
            margin: 10px 5px 5px 0;
            padding: 1px 8px;
            line-height: 22px;
            cursor: pointer;
            &:hover {
              i {
                display: block;
              }
            }
            i {
              display: none;
              position: absolute;
              top: 0;
              left: 0;
              width: 100%;
              height: 100%;
              line-height: 22px;
              border-radius: 20px;
              text-align: center;
              font-size: 12px;
              color: #244159;
              background: #ccc;
            }
          }
        }
      }
    }
  }
}
.treebox {
  max-height: 320px;
  overflow-y: auto;
  .cardcount {
    display: inline-block;
    @include high_color1($highcolor-cheng);
    margin-left: 4px;
  }
  .fullcard {
    color: #ccc;
    .cardcount {
      color: #ccc;
    }
  }
}
</style>
