<template>
  <div class="search">
    <div class="condition">
      <div class="label">基础信息：</div>
      <ul v-if="basicinfors">
        <li>
          <label> <i class="red-icon">*</i>中文标题： </label>
          <el-input size="small" v-model="basicinfors.nameCN" @input="onNameChanged" />
        </li>
        <li>
          <label>英文标题：</label>
          <el-input size="small" v-model="basicinfors.nameEN" @input="onNameChanged" />
        </li>
      </ul>
    </div>
    <div class="condition">
      <div class="label">分析规则：</div>
      <div class="custom_search clearfix">
        <h3>选择卡片</h3>
        <div class="custom_box">
          <div class="left">
            <el-input v-model="listKeyWord" placeholder="请输入卡片关键字" size="small" @input="debounce"></el-input>
            <el-menu class="custom_menu" :default-openeds="defaultOpeneds">
              <el-submenu :index="midx.toString()" v-for="(menu, midx) in showList1" :key="midx">
                <template slot="title">
                  <i class="el-icon-caret-right"></i>
                  <span>{{ menu.name }}</span>
                </template>
                <el-menu-item-group>
                  <draggable :key="bookmarkskey" :list="menu.bookmarks" :options="menu.options1" @start="moveStart(midx)" @end="moveEnd" class="dragArea">
                    <el-menu-item :key="cardidx" :index="midx + '-' + cardidx" v-for="(card, cardidx) in menu.bookmarks" :class="{ checked: card.checked }"
                      >{{ card.name }}<b>({{ card.id }})</b></el-menu-item
                    >
                  </draggable>
                </el-menu-item-group>
              </el-submenu>
            </el-menu>
          </div>
          <div class="right hasadvance" v-if="relations.length > 0" :key="advanceKey">
            <draggable
              v-if="isMove"
              class="dragAreato"
              :class="{ dashedArea: isMove }"
              v-model="checkBookmarks"
              @start="start22"
              @end="end22"
              :options="options2"
            >
              <Combine
                v-if="
                  (bookmarkId && analysesList.length > 0 && advanceList) ||
                    (hash && analysesList.length > 0 && advanceList) ||
                    (!hash && !bookmarkId && advanceList)
                "
                ref="combineref"
                :advances="advanceList"
                :relations="relations"
                :analyseslist="analysesList"
                class="combinebox"
                key="combine1"
              ></Combine>
            </draggable>
            <div v-if="!isMove && advanceList" class="showArea">
              <Combine
                v-if="
                  (bookmarkId && analysesList.length > 0 && advanceList) ||
                    (hash && analysesList.length > 0 && advanceList) ||
                    (!hash && !bookmarkId && advanceList)
                "
                ref="combineref"
                :advances="advanceList"
                :relations="relations"
                :analyseslist="analysesList"
                @changerela="changeRela"
                @updatecard="updatecard"
                class="combinebox"
                :key="combine2"
              ></Combine>
            </div>
            <Combinetable
              :key="listkey"
              ref="combinetable"
              v-if="analysesList.length > 0"
              :analyseslist="analysesList"
              :columnsList="columnsList"
              @movelist="movelist"
            ></Combinetable>
          </div>
          <!-- 无数据 -->
          <div class="right noadvance" v-if="checkBookmarks.length == 0">
            <draggable
              class="dragAreato"
              :class="{ dashedArea: isMove }"
              v-model="checkBookmarks"
              @start="start22"
              @end="end22"
              :options="options2"
            ></draggable>
            <div class="nocard">
              <i class="iconfont iconxingzhuangjiehe"></i>
              <span>将卡片拖拽到此处</span>
            </div>
          </div>
        </div>
      </div>
    </div>
    <div class="custom_time dis_flex" v-if="hastime">
      <div class="label">选择时间：</div>
      <extDatetime
        :key="JSON.stringify(cuntomTime)"
        :proptimeidx="0"
        :propDate="cuntomTime"
        @timechange="
          item => {
            timechange(0, item)
          }
        "
      />
      <el-select class="set-contrast" v-model="contrastType" size="mini" @change="contrastchange">
        <el-option v-for="item in contrastoptions" :key="item.value" :label="item.label" :value="item.value"></el-option>
      </el-select>
      <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="400" trigger="click">
        <ul>
          <li><b>环比：</b></li>
          <li>指选择时间段与上一周期时间段的数据对比。</li>
          <li>举例，“2020-10-01 至 2020-10-07” 的环比时间为</li>
          <li>2020-09-24 至 2020-09-30”；</li>
          <li><b>同比：</b></li>
          <li>指选择时间段的去年同期时间段的数据对比。</li>
          <li>举例，“2020-10-01 至 2020-10-07” 的同比时间为</li>
          <li>“2019-10-01 至 2019-10-07”；</li>
          <li class="mini">
            <b>特别说明：</b>
            <p>若分组方式中设置了“事件发生时间”的分组粒度大于用户所选时间范围，则系统自动按分组的时间粒度计算数据。</p>
            <p>举例，时间控件选择的时间为“2020-10-01 至 2020-10-07” ，分析维度中“事件发生时间”按“月”分组。则：</p>
            <p>1）基准数据为“2020-10-01 至 2020-10-31”的数据；</p>
            <p>2）环比数据为“2020-09-01 至 2020-09-30”的数据；</p>
            <p>3）同比数据为“2019-10-01 至 2019-10-31”的数据。</p>
          </li>
        </ul>
        <i class="wenhao iconfont iconwenhao4" slot="reference"></i>
      </el-popover>
      <extDatetime
        v-if="contrastType == 'Contrast' && cuntomTime[1]"
        :proptimeidx="1"
        :propDate="cuntomTime"
        @timechange="
          item => {
            timechange(1, item)
          }
        "
      />
    </div>
    <div class="searchbtn" v-if="system == 'bi'">
      <el-button type="primary" size="small" @click="searchClick">查询</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import draggable from 'vuedraggable'
import Combine from './combine'
import Combinetable from './combinetable'

import { getAdvance, getAdvanceColumns } from '@/api/bi.js'

export default {
  props: ['basicinfors', 'searchParam'],
  data() {
    return {
      advanceList: null, //所有卡片
      showList1: [], //筛选显示卡片
      relations: [],
      falgs: 'article',
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      listKeyWord: '',
      defaultOpeneds: [],
      checkBookmarks: [], //已选卡片
      checkedids: [], //已选卡片id
      analysesList: [], //已选卡片最新数据
      options2: { group: { name: 'article', pull: 'false', put: 'false' }, sort: false, disabled: false },
      isMove: false,

      columnsList: [],
      hastime: false,
      cuntomTime: null,
      combine2: 0,
      advanceKey: 0,
      listkey: 0,
      bookmarkskey: 0,
      bookmarkId: this.$route.params.bookmarkId,

      contrastType: '',
      contrastoptions: [
        { value: 'Current', label: '无对比' },
        { value: 'Contrast', label: '对比' },
        { value: 'Last', label: '同比' },
        { value: 'Circle', label: '环比' },
        { value: 'LastAndCircle', label: '同环比' },
      ],

      hash: this.$route.hash,
      debounce: _.debounce(() => {
        this.filterList()
      }, 200),
    }
  },
  components: {
    draggable,
    Combine,
    Combinetable,
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      system: state => state.system,
    }),
  },
  async created() {
    this.init()
    let getAdvanceres = await getAdvance()
    this.advanceList = getAdvanceres.data
    this.advanceList.forEach((x, i) => {
      x.options1 = { group: { name: 'article' + i, pull: 'clone' }, filter: '.undraggable', sort: false }
    })
    this.showList1 = _.cloneDeep(this.advanceList)
    this.disabledDrag()
  },
  methods: {
    async init() {
      //初始化 根据search参数 赋值
      if (this.searchParam) {
        this.relations = this.searchParam.relations
        this.cuntomTime = this.searchParam.timeRanges
        this.contrastType = this.searchParam.contrastType
        this.checkBookmarks = this.searchParam.analyses
        this.columnsList = this.searchParam.columns
        let list = []
        this.checkBookmarks.forEach(async x => {
          let getAdvanceColumnsres = ''
          try {
            getAdvanceColumnsres = await getAdvanceColumns(x.id)
          } catch (error) {}
          if (getAdvanceColumnsres) {
            let columnsRes = getAdvanceColumnsres.data
            if (columnsRes.hash != x.hash) {
              x.ischange = true
            }
          } else {
            x.isdeletecard = true
            x.ischange = true
          }

          let colu = this.columnsList.filter(c => {
            return c.bookmarkID == x.id
          })
          x.columns = colu
          list.push(x)
          if (list.length == this.checkBookmarks.length) {
            this.analysesList = list
            this.listkey++
            this.initcardtime()
          }
        })
      }
      if (!this.cuntomTime) {
        this.cuntomTime = [
          {
            mode: 'Relative',
            relative: {
              unit: 'Day',
              defines: [
                {
                  unitValue: '-14',
                },
              ],
            },
          },
        ]
      }
      if (!this.contrastType) {
        this.contrastType = 'Current'
      }
    },
    //开始拖拽
    moveStart(idx) {
      this.isMove = true
      this.options2.group = this.showList1[idx].options1.group.name
      this.checkedids = this.analysesList.map(x => {
        return x.id
      })
    },
    //拖拽结束 //已拖拽到list2的 禁止拖拽
    async moveEnd(ev) {
      this.isMove = false
      if (this.checkBookmarks.length > 5) {
        this.$message.error('选择卡片不能超过5个')
        return
      }
      let curid = this.checkBookmarks[ev.newDraggableIndex] && this.checkBookmarks[ev.newDraggableIndex].id
      if (this.checkedids.includes(curid)) {
        this.checkBookmarks.splice(ev.newDraggableIndex, 1)
        return false
      }
      if (ev.to.className.includes('dragAreato')) {
        let moveCard = this.checkBookmarks[ev.newDraggableIndex]
        //拖拽结束 获取列名
        let getAdvanceColumnsres = await getAdvanceColumns(moveCard.id)
        let columnsRes = getAdvanceColumnsres.data
        //拖拽卡片检测是否有无分组卡片 若有则放在无分组卡片之前
        this.inspectList(columnsRes)
        let addcolumns = columnsRes.columns.map(x => {
          x.bookmarkID = moveCard.id
          let name = x.showTitle ? x.showTitle : x.title
          this.$set(x, 'showTitle', name)
          this.$set(x, 'isHidden', false)
          x.displayType = x.displayType ? x.displayType : ''
          return x
        })
        this.columnsList = this.columnsList.concat(addcolumns)
        this.columnsList.forEach((x, idx) => {
          this.$set(this.columnsList, idx, x)
        })

        this.disabledDrag()
      }
      this.initcardtime()
    },
    disabledDrag() {
      let checkids = this.checkBookmarks.map(x => {
        return x.id
      })
      this.showList1.forEach(x => {
        x.bookmarks.forEach(book => {
          if (checkids.includes(book.id)) {
            this.$set(book, 'checked', true)
          } else {
            this.$set(book, 'checked', false)
          }
        })
      })
      this.bookmarkskey++
    },
    inspectList(moveCard) {
      //拖拽有分组卡片 且已选择的 有无分组卡片时 拖拽卡片插入到第一个无分组之前
      let move_group = moveCard.columns.find(c => {
        return c.usage == 'Group'
      })
      let noGroup = this.analysesList.find(x => {
        let groupcolumns = x.columns.find(c => {
          return c.usage == 'Group'
        })
        if (!groupcolumns) {
          return true
        }
      })
      if (noGroup && move_group) {
        let noGroupidx = this.checkedids.indexOf(noGroup.id)
        this.analysesList.splice(noGroupidx, 0, moveCard)
        this.relations = this.initRelation(moveCard, move_group, noGroupidx)
      } else {
        this.analysesList.push(moveCard)
        this.relations = this.initRelation(moveCard, move_group)
      }

      //比较选中数组lsit2和relations参数 得到最新relations
    },
    start22() {},
    end22() {},
    initRelation(moveCard, move_group, noGroupidx) {
      let relation = []
      //比较选中数组 checkBookmarks 和 relations 参数 得到最新relations
      let copyList2 = _.cloneDeep(this.checkBookmarks)
      let relationsLen = this.relations.length
      let copyrelation = _.cloneDeep(this.relations)
      let newcard = {}
      if (noGroupidx === 0 || noGroupidx) {
        if (copyList2.length > 2) {
          relation = copyrelation

          let relationidx = noGroupidx - 1 >= 0 ? noGroupidx - 1 : 0
          let copyitem = _.cloneDeep(copyrelation[relationidx])

          if (move_group && noGroupidx === 0) {
            newcard = {
              left: moveCard.id,
              right: copyrelation[relationidx].left,
              join: 'cross',
              pairs: [],
            }
          } else if (move_group && noGroupidx !== 0) {
            newcard = {
              left: copyrelation[relationidx].left,
              right: moveCard.id,
              join: '',
              pairs: [],
            }
          } else {
            newcard = {
              left: copyrelation[relationidx].left,
              right: moveCard.id,
              join: 'cross',
              pairs: [],
            }
          }
          copyitem.left = moveCard.id
          relation.splice(relationidx, 0, newcard)
          relation[relationidx + 1] = copyitem
        } else {
          newcard = {
            left: moveCard.id,
            right: copyrelation[relationsLen - 1].right,
            join: 'cross',
            pairs: [],
          }
          relation.push(newcard)
        }
      } else {
        if (relationsLen > 0) {
          if (copyList2.length > 2) {
            relation = copyrelation
          }
          //新增卡片关联 如果卡片无分组 join为 cross 且不可配置
          if (move_group) {
            newcard = {
              left: copyrelation[relationsLen - 1].right,
              right: moveCard.id,
              join: '',
              pairs: [],
            }
          } else {
            newcard = {
              left: copyrelation[relationsLen - 1].right,
              right: moveCard.id,
              join: 'cross',
              pairs: [],
            }
          }
        } else {
          newcard = {
            right: moveCard.id,
            join: '',
            pairs: [],
          }
        }
        relation.push(newcard)
      }

      this.advanceKey++
      return relation
    },

    filterList() {
      let copylist1 = _.cloneDeep(this.advanceList)
      if (this.listKeyWord) {
        copylist1.forEach((x, sidx) => {
          this.defaultOpeneds.push(sidx.toString())
          x.bookmarks = x.bookmarks.filter(m => {
            return this.$commonJs.matchSoftly(m.name, this.listKeyWord) || String(m.id).includes(this.listKeyWord)
          })
        })
      }
      this.showList1 = copylist1
    },
    changeRela(item) {
      let idset = new Set()
      item.forEach(x => {
        idset.add(x.left)
        idset.add(x.right)
      })
      let showids = [...idset]
      this.checkBookmarks = this.checkBookmarks.filter(x => {
        return showids.includes(x.id)
      })
      this.analysesList = this.analysesList.filter(x => {
        return showids.includes(x.id)
      })
      this.relations = item
      if (this.checkBookmarks.length == 0) {
        this.relations = []
      }
      let allids = []
      this.relations.forEach(x => {
        allids.push(x.left)
        allids.push(x.right)
      })
      this.columnsList = this.columnsList.filter(x => {
        if (x.columnType == 'Expression') {
          if (!x.expression || !x.expression.formula) return true
          let matcheds = x.expression.formula.match(/(\d+\$)/g)
          if (!matcheds || matcheds.length == 0) return true
          let ids = []
          matcheds.forEach(item => {
            let num = item.match(/\d+/g)[0]
            if (num) ids.push(num)
          })
          return ids.every(x => allids.find(y => y == x))
        }
        return allids.includes(x.bookmarkID)
      })
      this.columnsList.forEach((x, idx) => {
        this.$set(this.columnsList, idx, x)
      })
      this.disabledDrag()

      this.initcardtime()
      this.combine2++
      this.listkey++
    },
    updatecard(card) {
      this.analysesList = this.analysesList.map(x => {
        if (x.id == card.id) {
          x = card
        }
        return x
      })

      this.columnsList = this.columnsList.filter(x => {
        return x.bookmarkID !== card.id
      })
      let addcolumns = card.columns.map(x => {
        x.bookmarkID = card.id
        let name = x.showTitle ? x.showTitle : x.title
        this.$set(x, 'showTitle', name)
        this.$set(x, 'isHidden', false)
        x.displayType = x.displayType ? x.displayType : ''
        return x
      })
      this.columnsList = this.columnsList.concat(addcolumns)
      this.listkey++
    },
    filterNode(value, data) {
      if (!value) return true
      return data.label.indexOf(value) !== -1
    },
    onNameChanged() {
      this.$emit('onNameChanged', this.basicinfors)
    },

    movelist(item) {
      this.columnsList = item
      this.listkey++
    },

    timechange(idx, item) {
      this.cuntomTime[idx] = item
    },
    contrastchange(item) {
      if (item === 'Contrast' && this.cuntomTime.length == 1) {
        const firstTime = this.cuntomTime[0].mode == 'Relative' ? this.$commJs1.getshowdata(this, this.cuntomTime[0], 'contrast') : this.cuntomTime[0]
        const diff_days = this.moment(firstTime.end).diff(this.moment(firstTime.start), 'days')
        const contrastData1 = this.moment(firstTime.start)
          .subtract(diff_days + 1, 'days')
          .format('YYYY-MM-DD')
        const contrastData2 = this.moment(firstTime.start)
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
        let list = {
          start: contrastData1,
          end: contrastData2,
          mode: firstTime.mode,
        }
        this.cuntomTime.push(list)
      } else {
        this.cuntomTime = [this.cuntomTime[0]]
      }
    },
    searchClick() {
      if (this.analysesList.length > 1) {
        this.searchRequest('init')
      } else {
        this.$message.error('至少选择两个卡片')
      }
    },
    initcardtime() {
      this.hastime = false
      this.analysesList.forEach(x => {
        if (!this.hastime && x.category === 'behavior') {
          this.hastime = true
        }
        if (!this.hastime && x.category === 'template') {
          const components = JSON.parse(x.definition).parameter.components
          const timeRanges = components.find(c => {
            return c.type === 'TimePicker'
          })
          if (timeRanges) this.hastime = true
        }
      })
    },
    searchRequest(init) {
      let isSearchOk = true
      let parameter = {}
      let copyanalyses = _.cloneDeep(this.analysesList)

      // 检测是否有时间
      // this.initcardtime()
      // if (this.hastime) {
      //   parameter.timeRanges = this.cuntomTime
      // }
      parameter.contrastType = this.contrastType
      parameter.timeRanges = this.cuntomTime
      parameter.analyses = copyanalyses.map(x => {
        delete x.columns
        return x
      })
      parameter.relations = this.$refs['combineref'].exportParam()
      parameter.relations.forEach(x => {
        if ((x.pairs.length == 0 && x.join != 'cross') || !x.join) {
          // && x.join != 'full'
          this.$message.error('卡片必须有关联')
          isSearchOk = false
        }
      })
      if (this.columnsList.some(x => x.columnType == 'Expression' && !x.showTitle)) {
        this.$message.error(`自定义指标显示名称不能为空！`)
        return
      }
      const _this = this
      let formaterror = this.columnsList.some((x, i) => {
        if (x.columnType == 'Expression') {
          const result = _this.$refs['combinetable'].checkfourope(i)
          if (!(result || result === 0 || result === Infinity)) {
            return true
          }
          return false
        }
      })
      if (formaterror) {
        this.$message.error(`自定义指标格式错误！`)
        return
      }
      parameter.columns = this.columnsList

      let param = {}
      param.settings = {}
      param.parameter = parameter

      let exportSearch = {
        param: parameter,
        init: init,
      }
      if (isSearchOk) {
        this.$emit('changeres', exportSearch)
      }
    },
    saveBookmark() {},
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
@import './scss/search.scss';
.search {
  border-radius: 10px;
  padding: 20px 15px !important;
}
.nocard {
  color: #aaa;
}
</style>
<style lang="scss">
@import './scss/globel.scss';
.custom_time {
  .set-contrast {
    width: 60px;
    margin-left: 5px;
    margin-right: 5px;
    border: none;
    .el-input {
      input {
        height: 20px;
        line-height: 20px;
        border: none !important;
        text-align: right;
        padding-left: 0;
      }
      .el-input__inner {
        color: #7b829e !important;
        padding-right: 20px;
      }
      .el-input__suffix {
        // top: 4px;
        right: 2px;
        .el-input__icon {
          width: 15px;
        }
      }
      &.is-focus {
        .el-input__suffix {
          // top: -4px;
        }
      }
    }
  }
}
</style>
