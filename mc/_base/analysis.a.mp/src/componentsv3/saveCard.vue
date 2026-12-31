<template>
  <div class="home-top dis_flex">
    <h2>
      {{ cardinfo.cardname }}
      <!-- <el-button
        v-if="
          ['behavior', 'attribute'].includes(cardinfo.category) &&
            basicInfo.project.analysisVersion == '3.0' &&
            basicInfo.project.isVersionSwitchVisible &&
            system == 'bi'
        "
        type="text"
        @click="checkDialog = true"
        ><i class="iconfont iconqiehuan"></i>切换2.0版</el-button
      > -->
    </h2>
    <div class="btns dis_flex" v-if="system == 'bi' && !isIframe">
      <!-- <ul class="shorturlbtn">
        <ShortUrl />
      </ul> -->
      <el-popover popper-class="save-popper" width="400" trigger="manual" placement="bottom-end" v-model="visible">
        <div class="cardsbox">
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
                          >{{ node.label }}<b class="cardcount">(已添加{{ data.bookmarkCount }}个)</b></span
                        >
                      </template>
                    </div>
                  </el-tree>
                </div>
                <el-button v-show="updataList.length == 0" type="text" slot="reference">+ 选择数据面板</el-button>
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
                            >{{ node.label }}<b class="cardcount">(已添加{{ data.bookmarkCount }}个)</b></span
                          >
                        </template>
                      </div>
                    </el-tree>
                  </div>
                  <el-button v-show="updataList.length == 0" type="text" slot="reference">+ 选择数据面板</el-button>
                </el-popover>
              </template>
            </div>
          </div>
        </div>
        <div class="popover-content">
          <div class="popover-btns">
            <el-button size="mini" round @click="cancel">取消</el-button>
            <el-button size="mini" round @click="save" type="primary">确定</el-button>
          </div>
        </div>
        <!-- <el-button plain size="small" slot="reference" @click="backBtn">取消</el-button> -->
        <el-button
          :type="chartoption && chartoption.searchRes ? 'primary' : 'info'"
          size="small"
          slot="reference"
          :disabled="chartoption && chartoption.searchRes ? false : true"
          @click="savebtn"
        >
          保存
        </el-button>
      </el-popover>
    </div>

    <!-- 切换3.0版 -->
    <el-dialog
      class="thmemBottomMenu newinsdialog"
      title="切换3.0版"
      :visible.sync="checkDialog"
      width="1000px"
      :close-on-click-modal="false"
      :append-to-body="true"
    >
      <div v-if="checkDialog" class="dialog-body inslist">
        <h2>切换2.0版提示</h2>
        <span>切换2.0版后，基于3.0版搭建的卡片以下配置项将会失效：</span>
        <div class="ins-item">
          <label>1. 卡片指标</label>
          <p>
            基于3.0版搭建的卡片，指标若配置了 “ 单位后缀 ” ，切换2.0版后则单位后缀失效；
          </p>
        </div>
        <div class="ins-item">
          <label>2. 卡片分组</label>
          <p>
            基于3.0版搭建的卡片，若部分分组配置了 “ 隐藏未知 ” ，切换2.0版后则全部分组默认隐藏未知；
          </p>
        </div>
        <div class="ins-item">
          <label>3. 数据排序</label>
          <p>基于3.0版搭建的卡片，若配置了多组排序字段，切换2.0版后则排序字段失效；</p>
        </div>
        <div class="ins-item">
          <label>4. 筛选条件</label>
          <p>
            基于3.0版搭建的卡片，筛选条件若同时存在 “ 且 ” 、 “ 或 ” 关系，切换2.0版后则筛选条件失效。
          </p>
        </div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="checkDialog = false">暂不切换</el-button>
        <el-button type="primary" size="small" @click="checkVersion">切换2.0版</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { getDashboardTrees, postBookmark, putBookmark } from '@/api/bi.js'
import { putProjectAnalysisVersion } from '@/api/common.js'
import ShortUrl from '@/components/shortUrl.vue'

// 保存卡片 更新 或者 新增
export default {
  props: ['cardinfo', 'bookmarkres', 'chartoption'],
  components: { ShortUrl },
  data() {
    return {
      visible: false,
      addcardvisible: false,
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
      checkDialog: false,

      isIframe: false,
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      enableRealtimeRefresh: state => state.enableRealtimeRefresh,
      basicInfo: state => state.basicInfo,
      system: state => state.system,
    }),
    projectID() {
      return this.$route.params.projectID
    },
  },
  created() {
    this.isIframe = this.$route.query.isiframe
    this.init()
  },
  methods: {
    mouseleave() {
      this.addcardvisible = false
    },
    savebtn() {
      if (this.chartoption && !this.chartoption.searchRes) return
      // 数据面板过来的 且选择的数据面板只有一个的 直接保存成功
      if (this.$route.query && this.$route.query.dashboardID) {
        this.savefun()
      } else {
        this.visible = true
      }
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
      this.content = this.bookmarkres.content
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
      this.maxSizeOfDashboardBookmark = res.data.maxSize || 20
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
      this.copyList = JSON.parse(JSON.stringify(list))
      this.updataList = list
    },
    treesClick(e) {
      if (e.nodeType == 'Folder') {
      } else {
        if (e.isFull) {
        } else {
          this.updataList = [e]
          this.inittrees()
          this.addcardvisible = false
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
    async checkVersion() {
      this.checkDialog = false
      await putProjectAnalysisVersion({ version: '2.0' })
      this.$message.success('切换成功')
      this.basicInfo.project.analysisVersion = '2.0'
      this.$store.commit('setBasicInfo', this.basicInfo)

      let path = BI_config.analysisProxy + '/' + this.cardinfo.category + '/' + this.$route.params.projectID
      path = this.$route.params.bookmarkId ? path + '/' + this.$route.params.bookmarkId + this.$route.hash : path + this.$route.hash
      setTimeout(() => {
        this.$router.push({
          path: path,
        })
      }, 50)
    },

    async savefun(isiframe) {
      if (!this.$commonJs._point('BI_F0001')) {
        this.$alert(`您的权限不足, 无法保存卡片`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      if (!this.chartoption.searchRes) {
        this.$alert(`未查询结果, 无法保存卡片`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      let settings = _.cloneDeep(this.chartoption.chartSetting)
      const searchParam = this.chartoption.searchParam
      let isnonefield = false
      settings.propGroupSet.groups = settings.propGroupSet.groups.map(x => {
        const findevent = searchParam.groups.find(
          et => x.fullAlias && (!x.privateID || x.privateID == et.eventID) && et.code == x.code && x.alias == x.newalias
        )
        if (!findevent || searchParam.groups.length != settings.propGroupSet.groups.length) {
          isnonefield = true
          return
        }
        let newx = {
          alias: x.newalias,
          fullAlias: x.fullAlias,
          code: x.code,
          eventID: x.eventID,
          hideUnknown: x.hideUnknown,
          rename: x.rename,
          usage: x.usage,
        }
        if (x.groupformat && x.groupformat.length) {
          newx.groupformat = x.groupformat
        }
        return newx
      })
      settings.propGroupSet.props = settings.propGroupSet.props.map(x => {
        if (x.alias.includes('m')) {
          const findevent =
            (searchParam.events &&
              searchParam.events.find(et => (this.cardinfo.category == 'behavior' && et.id && et.id == x.id) || this.cardinfo.category == 'attribute')) ||
            (searchParam.category && searchParam)
          if (!findevent) {
            isnonefield = true
            return
          }
          const findmea = findevent.measures.find(
            mea =>
              mea.code == x.code && (!mea.aggregation || mea.aggregation == x.aggregation) && (!mea.target || mea.target == x.target) && x.alias == x.newalias
          )
          if (!findmea) {
            isnonefield = true
            return
          }
          if (x.newalias != 'm' + findmea.sequence && x.newalias != 'f' + findmea.sequence) {
            x.newalias = x.newalias.replace(/\d/g, findmea.sequence)
          }
        }
        return {
          alias: x.newalias,
          fullAlias: x.fullAlias,
          id: x.id,
          code: x.code,
          aggregation: x.aggregation,
          target: x.target,
          dataFilter: x.dataFilter,
          dataFormat: x.dataFormat,
          rename: x.rename,
          usage: x.usage,
        }
      })
      let meaLen = 0
      if (searchParam && searchParam.events) {
        searchParam.events.forEach(x => {
          if (x.type == 'Expression') {
            meaLen++
          } else if (x.measures) {
            meaLen += x.measures.length
          }
        })
      } else {
        if (searchParam.category && searchParam.measures) {
          meaLen += searchParam.measures.length
        }
      }

      if (isnonefield || meaLen != settings.propGroupSet.props.length) {
        this.$message.error('卡片定义有调整，请查询后再保存')
        return
      }
      delete settings.content
      // 得到新版v3 settings

      let definition = {
        parameter: searchParam,
        settings: settings,
      }
      const Ids = this.updataList.map(x => {
        return x.id
      })
      if (Ids.length > 1) {
        this.visible = true
        this.$message.error('一个卡片只能添加到一个数据面板')
        return
      }
      const content = this.chartoption.chartSetting.content
      let param = {
        nameCN: settings.nameCN,
        nameEN: settings.nameEN,
        content,
        category: this.cardinfo.category,
        definition: definition,
        dashboardIDs: Ids,
        enableRealtimeRefresh: this.enableRealtimeRefresh,
      }
      if (['segment', 'attribute'].includes(this.cardinfo.category)) {
        param.actor = this.chartoption.searchParam.category
      }
      if (this.cardinfo.category == 'template') {
        param.referenceID = this.cardinfo.curTemp.id
      }
      if (!param.nameCN) {
        this.$message.warning('请填写中文标题')
        return
      }
      if (isiframe && isiframe == 'iframe') {
        return param
      }

      // 不管更新还是另存为 只要添加到了数据面板 就跳到第一个数据面板
      const firstdashboardcard = this.updataList[0]
      // 不能超过 maxSizeOfDashboardBookmark 个卡片
      const bookmarkCount = firstdashboardcard && firstdashboardcard.bookmarkCount
      const mdashboardID = this.$route.query.mdashboardID
      if (this.activeName == 'update') {
        if (bookmarkCount > this.maxSizeOfDashboardBookmark) {
          this.$message.warning(`数据面板不能超过${this.maxSizeOfDashboardBookmark}个卡片！`)
          return
        }
        param.id = this.$route.params.bookmarkId
        putBookmark(param).then(v => {
          this.visible = false
          if (mdashboardID) {
            window.location.href =
              BI_config.dashboardUrl +
              BI_config.dashboardProxy +
              '/Index/mobile/' +
              this.$route.params.projectID +
              '?projectID=' +
              this.$route.query.projectID +
              '#/' +
              firstdashboardcard.id
          } else {
            if (firstdashboardcard && !firstdashboardcard.disabled) {
              window.location.href =
                BI_config.dashboardUrl +
                BI_config.dashboardProxy +
                '/Index/' +
                this.$route.params.projectID +
                '?projectID=' +
                this.$route.query.projectID +
                '#/' +
                firstdashboardcard.id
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
              '?projectID=' +
              this.$route.query.projectID +
              '#/' +
              firstdashboardcard.id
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
  mounted() {
    window.getAnalysisIframeParam = async type => {
      if (type == 'iframe-parent') {
        const cardParam = await this.savefun('iframe')
        const cardIndex = this.$route.query.cardIndex ? Number(this.$route.query.cardIndex) : ''
        window.microApp.dispatch({ type: 'iframe-dispatch-analysis', data: { cardParam, cardIndex } })
      }
    }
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

.newinsdialog {
  .el-dialog {
  }
  .el-dialog__header {
    display: none;
  }
  .el-dialog__body {
  }
  .inslist {
    padding-left: 25px !important;
    h2 {
      text-align: center;
      font-size: 20px;
      margin-bottom: 40px;
    }
    > span {
      display: block;
      margin-bottom: 20px;
    }
    .ins-item {
      margin-bottom: 15px;
      label {
        font-weight: bold;
      }
      p {
        margin-bottom: 20px;
        padding-left: 20px;
      }
      img {
        width: 95%;
        padding-left: 20px;
      }
    }
    .special-tips {
      color: #dd4a3a;
    }
  }
}
</style>
<style lang="scss" scoped>
.home-top {
  width: 100%;
  min-width: 1470px;
}
.save-popper {
  .cardsbox {
    .tabitem {
      h3 {
        font-weight: normal;
        margin-bottom: 10px;
        .wenhao {
          span {
            font-size: 12px;
            color: #adb5bd;
            width: 220px;
            left: 20px;
            top: -10px;
          }
        }
      }
      .carlist {
        border: 1px solid #dcdfe6;
        margin-bottom: 10px;
        padding: 0 10px;
        ul {
          li {
            display: inline-block;
            border-radius: 20px;
            background: #e9f3ff;
            font-size: 14px;
            color: #666;
            position: relative;
            margin: 10px 5px 10px 0;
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
              color: #333;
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
