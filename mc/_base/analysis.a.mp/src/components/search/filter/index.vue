<template>
  <div class="filter" :key="filterkey">
    <div class="filterBox">
      <div class="qiebox" style="display: none" v-show="showFilter.length > 1">
        <div class="qieboxin">
          <span @click="andSwitch" v-text="andText == 'and' ? '且' : '或'"></span>
        </div>
      </div>
      <div class="filtList" :style="{ 'margin-left': showFilter.length > 1 ? '' : '-24px' }" :key="showFilterkey">
        <div class="rowitem" v-show="showFilter.length > 0" v-for="(row, rowidx) in showFilter" :key="rowidx">
          <div class="colitem" v-if="isGroupProject">
            <choiceProject v-if="isGroupLabel" :propInfo="row" @changeProjects="ids => changeProjects(ids, row)" />
            <!-- <el-select v-model="row.projectIDs" multiple collapse-tags size="small" placeholder="请选择项目">
              <el-option v-for="item in groupLabelProjects" :key="item.id" :label="item.name" :value="item.id"> </el-option>
            </el-select> -->
          </div>
          <div class="colitem" v-if="!isGroupProject || (isGroupProject && row.groupProjectIDs && row.groupProjectIDs.length)">
            <el-popover popper-class="grouppopover" placement="bottom-start" width="860" trigger="click" v-model="row.popVisible" :key="filterkey">
              <filterPopper
                v-if="row.popVisible"
                :key="row.idskey"
                :isGroupLabel="isGroupProject"
                :groupdata="groupData"
                @change-filtermame="changeFilterName"
                :rowindex="rowidx"
                :filterTemp="showFilter"
                :operator="operator"
              />
              <el-button class="groupshowname" placeholder="请选择" size="small" slot="reference"
                >{{ row.showname
                }}<b v-if="row.hassame" :class="row.category == 'event' ? 'evtattr' : 'etyattr'" v-text="row.category == 'event' ? '事件' : '实体'"></b
                ><i class="el-icon-caret-bottom"></i
              ></el-button>
            </el-popover>
          </div>
          <extFilter
            v-if="!isGroupProject || (isGroupProject && row.groupProjectIDs && row.groupProjectIDs.length)"
            :row="row"
            :rowidx="rowidx"
            :eventids="initeventid()"
            :enumsdata="initenums(row)"
            :source="paramfilter.source"
            @changeitem="changeitem"
          ></extFilter>

          <span class="filt-unit" v-if="row.unit">{{ row.unit }}</span>
          <i class="el-icon-close" @click="delFilterColum(rowidx)"></i>
        </div>
      </div>
    </div>
    <el-button class="addbtn" type="text" @click="addFilterRow" size="small"><i class="plusicon">+</i>添加条件</el-button>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterPopper from '@/components/search/filterPopper.vue'
import choiceProject from '@/views/Tag/tagTree/components/choiceProject.vue'
import comJs from '../com'
import { bi_extFilter as extFilter, commlogicjs } from '@panasonic/bi-common'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  props: ['paramfilter', 'eventlist', 'isGroupProject', 'ignoreFields'],
  data() {
    return {
      copyFilterModel: null,
      groupData: [],
      showFilter: [],
      copyMetadata: null,

      geolocations: [], //项目
      filterkey: 0,
      showFilterkey: 0,
      andText: '',

      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: {
    filterPopper,
    extFilter,
    choiceProject,
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      operator: state => state.operator,
      metaEnums: state => state.metaEnums,
      groupLabelProjects: state => state.groupLabelProjects,
      labelMeta: state => state.labelMeta, //临时代码
    }),
  },
  watch: {},
  async created() {
    this.geolocations = this.basicInfo.geolocations
    this.groupData = await comJs.getgroupData(this, this.paramfilter, 'Filter', this.ignoreFields)
    this.init()
  },
  methods: {
    andSwitch() {
      if (this.andText == 'and') {
        this.andText = 'or'
        this.copyFilterModel.operator = 'or'
      } else {
        this.andText = 'and'
        this.copyFilterModel.operator = 'and'
      }
      this.filterkey++
    },
    init() {
      let filter = this.paramfilter.filter || {
        conditions: [],
        operator: 'and',
      }
      this.copyFilterModel = JSON.parse(JSON.stringify(filter))
      const conditions = (filter && filter.conditions && JSON.parse(JSON.stringify(filter.conditions))) || []
      this.andText = filter.operator
      this.showFilter = this.initFilt(conditions)
    },
    initFilt(conditions) {
      let d = JSON.parse(JSON.stringify(this.groupData))
      let showFilter = []
      conditions.forEach((x, idx) => {
        d.forEach(g => {
          g.child.forEach(c => {
            let properties = JSON.parse(JSON.stringify(c.properties))
            let l = properties.filter(p => {
              return p.code == x.code && (!x.eventID || g.id == x.eventID) && (!x.category || x.category == p.category)
            })[0]
            if (l) {
              const findope = this.operator.filter(k => {
                return k.dataTypes.includes(l.dataType)
              })[0]
              if (!findope) {
                this.$alert('没有当前字段类型', '提示', {
                  confirmButtonText: '确定',
                })
                return
              }
              const ope = findope.modes
              let operator = []
              if (l.dataType == 'Date') {
                let mod = ope.filter(k => {
                  return k.modeCode == x.mode || k.modeCode == x.modeCode
                })
                operator = mod[0] ? mod[0].operators : []
                l.dataOperators = ope
                l.operators = operator
              } else {
                operator = ope[0].operators
                l.operators = operator
              }

              if (l.dataType == 'Geo') {
                let geo = this.geolocations.find(g => {
                  return g.latitude == x.values[0] && g.longitude == x.values[1]
                })
                if (geo) {
                  this.$set(l, 'geoValue', geo.id)
                } else {
                  this.$alert('该项目绑定的项目未配置地图坐标', '提示', {
                    confirmButtonText: '确定',
                  })
                }

                x.values.splice(0, 2)
              }

              l.mode = x.mode
              this.$set(l, 'modeCode', x.mode)
              l.operator = x.operator
              let curoperator = operator.find(op => {
                return op.code == x.operator
              })
              l.canAutoComplete = curoperator.canAutoComplete
              l.canMultiple = curoperator.canMultiple
              l.quantity = curoperator.quantity
              l.tagCombinations = x.tagCombinations
              l.valueType = x.valueType
              l.filename = x.filename
              l.filepath = x.filepath
              let vals = []
              if (l.operator == 'day_inrange') {
                x.values.forEach(va => {
                  let list1 = typeof va == 'string' ? [va.substring(0, 2), va.substring(2, 4)] : []
                  vals.push(list1)
                })
              } else {
                vals = x.values
              }
              // 如果是枚举属性 从枚举列表查找是否有对应code 组成 enumsvalues
              if (l.enums && l.enums.length > 0) {
                const enumsDatas = commlogicjs.initEnumsData(l.enums, this.metaEnums)
                let enumsvals = JSON.parse(JSON.stringify(vals))
                const newvals = vals.map((val, validx) => {
                  const findval = enumsDatas.find(fd => {
                    const fdcodes = fd.code.split('[,,*]')
                    return fdcodes.includes(val)
                  })
                  if (findval) {
                    enumsvals[validx] = findval.code
                    return findval.nameCN
                  } else {
                    return val
                  }
                })
                this.$set(l, 'enumsvalues', enumsvals)
                this.$set(l, 'values', newvals)
              } else {
                if (x.dataType == 'String') {
                  const newvals = _.cloneDeep(vals)
                  if (!['regex_match', 'regex_not_match'].includes(x.operator)) {
                    this.$set(l, 'enumsvalues', newvals)
                  }
                }
                this.$set(l, 'values', vals)
              }

              // l.tags = x.tags
              l.tags =
                x.tagGroups ||
                (x.tags &&
                  x.tags.map(t => {
                    return {
                      mode: 'current',
                      ...t,
                    }
                  }))
              l.eventID = g.id ? g.id : null
              l.showname = g.id ? g.groupName + '的' + l.name : l.name
              l.popVisible = false
              if (this.$commJs2.isSameGroup(l, d)) {
                l.hassame = true
              }
              // 集团标签
              if (x.projectIDs) {
                l.groupProjectIDs = x.projectIDs
              }
              showFilter.push(l)
            }
          })
        })
      })
      return showFilter
    },
    addFilterRow() {
      let d = JSON.parse(JSON.stringify(this.groupData))
      if (!d[0] || !d[0].child[0]) return
      let first = d[0].child[0].properties[0]
      const findope = this.operator.filter(x => {
        return x.dataTypes.includes(first.dataType)
      })[0]
      if (!findope) {
        this.$alert('没有当前字段类型', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      const ope = findope.modes

      let operator = JSON.parse(JSON.stringify(ope[0].operators))
      if (first.dataType == 'Date') {
        first.dataOperators = ope
        first.operators = operator
      } else {
        first.operators = operator
      }

      if (first.dataType == 'Geo') {
        if (this.geolocations[0]) {
          this.$set(first, 'geoValue', this.geolocations[0].id)
        } else {
          this.$alert('该项目绑定的项目未配置地图坐标', '提示', {
            confirmButtonText: '确定',
          })
        }
      }

      this.$set(first, 'modeCode', ope[0].modeCode)
      this.$set(first, 'operator', operator[0].code)
      this.$set(first, 'canAutoComplete', operator[0].canAutoComplete)
      this.$set(first, 'canMultiple', operator[0].canMultiple)
      this.$set(first, 'quantity', operator[0].quantity)
      this.$set(first, 'values', [])
      this.$set(first, 'tags', [])
      let event = d[0]
      first.eventID = event.id ? event.id : null
      first.showname = event.id ? event.groupName + '的' + first.name : first.name
      if (this.$commJs2.isSameGroup(first, d)) {
        first.hassame = true
      }
      this.showFilter.push(first)
      this.filterkey++
      this.$emit('eventchange', this.showFilter)
    },
    //名称修改
    changeFilterName(item) {
      this.showFilter = item
      this.showFilterkey++
      this.$emit('eventchange', this.showFilter)
    },
    initeventid() {
      const ids = (this.eventlist && (this.paramfilter?.eventIds ?? null)) || null
      return ids
    },
    initenums(row) {
      const enumsDatas = commlogicjs.initEnumsData(row.enums, this.metaEnums)
      return enumsDatas
    },
    changeitem(i, item) {
      this.showFilter[i] = item
    },
    delFilterColum(idx) {
      this.showFilter.splice(idx, 1)
      this.filterkey++
    },
    changeProjects(ids, event) {
      this.$set(event, 'groupProjectIDs', ids)
      const newids = event.idskey ? event.idskey++ : 0
      this.$set(event, 'idskey', newids)

      if (event.projectIDs && event.projectIDs.length) {
        if (!event.groupProjectIDs.every(y => event.projectIDs.includes(y))) {
          this.$set(event, 'code', '')
          this.$set(event, 'showname', '请选择')
        }
      }
    },

    exportfilter() {
      let conditions = []
      let self = this
      let copyshowFilter = JSON.parse(JSON.stringify(self.showFilter))
      if (self.showFilter) {
        conditions = copyshowFilter.map(x => {
          if (x.operator == 'day_inrange') {
            let day_val = x.values.map(v => {
              let value = v[0] + '' + v[1]
              return value
            })
            x.values = day_val
          }
          let vals = x.values && x.values.filter(x => x !== 'undefined' && x !== null && x !== '')
          let values =
            vals &&
            vals.map(v => {
              return typeof v == 'number' ? v : v.trim()
            })
          if (x.enumsvalues && x.enumsvalues.length > 0) {
            values = x.enumsvalues
              .filter(val => val !== 'undefined' && val !== null && val !== '')
              .map(val => {
                const valcodes = String(val).split('[,,*]')
                return String(val).includes('[,,*]') ? valcodes[0] : val
              })
          }
          if (x.dataType == 'Geo') {
            let geo = this.geolocations.find(g => {
              return g.id == x.geoValue
            })
            let tudo = [geo.latitude, geo.longitude]
            values = tudo.concat(values)
          }
          let copyTags = []
          if (x.tags) {
            copyTags = JSON.parse(JSON.stringify(x.tags))
            copyTags = copyTags.map(tg => {
              delete tg.visible
              if (tg.mode === 'current') {
                delete tg.preset
              }
              return tg
            })
          }
          //标签 自定义分组
          let copyTagcombinations = []
          if (x.tagCombinations) {
            copyTagcombinations = JSON.parse(JSON.stringify(x.tagCombinations))
            copyTagcombinations = copyTagcombinations
              .map(tg => {
                tg.tags = tg.tags.map(t => {
                  let newt = {
                    mode: t.mode,
                    group: t.group,
                    value: t.value,
                  }
                  if (t.id) {
                    newt.id = t.id
                  }
                  return newt
                })
                delete tg.huopopover
                delete tg.qiepopover
                return tg
              })
              .filter(t => t.tags.length > 0)
          }

          let item = {
            eventID: x.eventID ? x.eventID : null,
            code: x.code,
            mode: x.modeCode,
            operator: x.operator,
            dataType: x.dataType,
            category: x.category,
            tags: copyTags,
            tagCombinations: copyTagcombinations,
            values: values,
            valueType: x.valueType,
            filename: x.filename,
            filepath: x.filepath,
            quantity: x.operators.filter(o => o.code == x.operator)[0].quantity,
          }
          // 集团标签
          if (x.groupProjectIDs) {
            item.projectIDs = x.groupProjectIDs
          }
          return item
        })
      }
      conditions = conditions.filter(x => {
        if (x.quantity == 0) {
          return true
        }
        if (['Tag', 'Medal', 'TagEx', 'Segment'].includes(x.dataType)) return x.tags.length >= x.quantity || x.tagCombinations.length >= x.quantity
        if (x.dataType == 'Geo') return x.values.length >= 2 + x.quantity
        if (x.valueType == 'file') {
          return x.filename && x.filepath
        }
        return x.values.length >= x.quantity
      })

      let filter = null
      if (conditions.length > 0) {
        filter = {
          operator: self.copyFilterModel.operator,
          conditions: conditions,
        }
      }
      return filter
    },
  },
  mounted() {},
}
</script>
<style lang="scss">
@import '@/assets/style/pages/filterCom.scss';
</style>
