<template>
  <div class="filter" :key="filterkey" v-if="loadOK">
    <div class="filterBox" v-if="showTempData.length > 0">
      <div class="qiebox" style="display:none;" v-show="showTempData.length > 1">
        <div class="qieboxin">
          <span @click="andSwitch" v-text="andText == 'and' ? '且' : '或'"></span>
        </div>
      </div>
      <div class="filtList" :style="{ 'margin-left': showTempData.length > 1 ? '' : '-24px' }">
        <div class="rowitem" v-for="(row, rowidx) in showTempData" :key="rowidx">
          <div class="colitem">
            <el-button v-if="settings.isFixed" class="groupshowname" placeholder="请选择" size="small" slot="reference"
              >{{ row.showname
              }}<b v-if="row.hassame" :class="row.category == 'event' ? 'evtattr' : 'etyattr'" v-text="row.category == 'event' ? '事件' : '实体'"></b
            ></el-button>
            <el-popover v-else popper-class="grouppopover" placement="bottom-start" width="660" trigger="click" v-model="row.popVisible">
              <filterPopper
                v-if="row.popVisible"
                :groupdata="groupData"
                @change-filtermame="changeFilterName"
                :rowindex="rowidx"
                :filterTemp="showTempData"
                :operator="operator"
                :datasource="datasource"
              />
              <el-button class="groupshowname" placeholder="请选择" size="small" slot="reference"
                >{{ row.showname
                }}<b v-if="row.hassame" :class="row.category == 'event' ? 'evtattr' : 'etyattr'" v-text="row.category == 'event' ? '事件' : '实体'"></b
                ><i class="el-icon-caret-bottom"></i
              ></el-button>
            </el-popover>
          </div>
          <extFilter :row="row" :rowidx="rowidx" :eventids="initeventid()" :enumsdata="initenums(row)" @changeitem="changeitem"></extFilter>

          <span class="filt-unit">{{ row.unit }}</span>
          <i v-if="!settings.isFixed" class="el-icon-close" @click="delFilterColum(rowidx)"></i>
        </div>
      </div>
    </div>
    <el-button v-if="(filtertype && settings.moreGroup) || !filtertype" class="addbtn" type="text" @click="addFilterRow" size="small"
      ><i class="plusicon">+</i>添加条件</el-button
    >
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterPopper from '@/components/search/filterPopper.vue'
import { bi_extFilter as extFilter, commlogicjs } from '@panasonic/bi-common'
import metadataJs from '@/script/metadataModules/index.js'

//筛选条件 接收search的参数 转化为显示需要的数据格式 传出时 转化为 search请求需要的参数格式

//修改：接收一个对象包含 元数据类型和 事件id或category
// {
//   type:'',// behavior/attribute
//   eventID:[],// 25001/'user'
// }

export default {
  props: ['importfilter', 'paramfilter', 'settings', 'filtertype', 'tempCode'],
  components: {
    filterPopper,
    extFilter,
  },
  data() {
    return {
      copyMetadata: null,
      filterkey: 0,
      groupData: [],
      filterModel: null,
      showTempData: [],
      andText: '',
      geolocations: [], //项目
      loadOK: false,
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      tempBehaviorMeta: state => state.tempBehaviorMeta,
      attributeMeta: state => state.attributeMeta,
      operator: state => state.operator,
      metaEnums: state => state.metaEnums,
    }),
  },
  async created() {
    this.geolocations = this.basicInfo.geolocations
    this.datasource = this.importfilter.type
    this.copyMetadata = this.datasource == 'entity' ? [...this.attributeMeta] : [...this.tempBehaviorMeta]
    if (this.datasource == 'entity') {
      await this.getgroupData2()
    } else {
      await this.getgroupData()
    }
    this.init()
    this.loadOK = true
  },
  methods: {
    init() {
      this.showTempData = this.initFilter()
    },
    async getgroupData() {
      let events = await this.addproperty(this.importfilter.eventID || [])
      if (this.settings && this.settings.showType == 'separ') {
        events.forEach(item => {
          let pres = item.propertyGroups
          let p = {
            id: item.id,
            groupName: item.name,
            child: pres,
          }
          this.groupData.push(p)
        })
      } else {
        if (events.length === 1) {
          let g1 = {
            groupName: events[0].name,
            child: events[0].propertyGroups,
          }
          this.groupData.push(g1)
        } else if (events.length > 1) {
          let pub1 = events[0] && events[0].propertyGroups[0] ? events[0].propertyGroups[0].properties : []
          let pub2 = events[0] && events[0].propertyGroups[1] ? events[0].propertyGroups[1].properties : []

          for (let i = 1; i < events.length; i++) {
            pub1 = pub1.filter(item => events[i].propertyGroups[0].properties.some(e => e.code === item.code && e.name === item.name))
            pub2 = pub2.filter(item => events[i].propertyGroups[1].properties.some(e => e.code === item.code && e.name === item.name))
          }
          let g2 = {
            groupName: '公有属性',
            child: [],
          }
          if (pub1 && pub1.length) {
            const pub1Item = {
              groupCode: 'event',
              groupName: '事件属性',
              properties: pub1,
            }
            g2.child.push(pub1Item)
          }
          if (pub2 && pub2.length) {
            const pub2Item = {
              groupCode: 'entity',
              groupName: '实体属性',
              properties: pub2,
            }
            g2.child.push(pub2Item)
          }
          if ((pub1 && pub1.length) || (pub2 && pub2.length)) {
            this.groupData.push(g2)
          }
          events.forEach(item => {
            let pres = item.propertyGroups
            pres[0].properties = pres[0].properties.filter(proper => !pub1.some(e => e.code === proper.code))
            pres[1].properties = pres[1].properties.filter(proper => !pub2.some(e => e.code === proper.code))
            let p = {
              id: item.id,
              groupName: item.name,
              child: pres,
            }
            if (pres && pres.length) {
              this.groupData.push(p)
            }
          })
        }
      }
    },
    async getgroupData2() {
      let events = await this.addproperty2(this.importfilter.eventID || [])
      if (events.length === 1) {
        let g1 = {
          groupName: events[0].name,
          child: events[0].propertyGroups,
        }
        this.groupData.push(g1)
      } else {
        let pub1 = events[0] && events[0].propertyGroups
        for (let i = 1; i < events.length; i++) {
          pub1 = pub1.filter(item => events[i].propertyGroups.some(e => e.code === item.code && e.name === item.name))
        }
        let g2 = {
          groupName: '公有属性',
          child: pub1,
        }
        this.groupData.push(g2)
        events.forEach(item => {
          let pres = item.propertyGroups
          pres = pres.filter(item => !pub1.some(e => e.code === item.code))

          let p = {
            id: item.id,
            groupName: item.name,
            child: pres,
          }
          this.groupData.push(p)
        })
      }
    },
    async addproperty(ids) {
      let events = await Promise.all(
        ids.map(async e => {
          let l = await this.filterEvent(e)
          if (!l) {
            return ''
          }
          let list = {}
          list.id = l.id
          list.name = l.name
          list['propertyGroups'] = l.propertyGroups
          return list
        })
      )
      events = events.filter(x => x)
      return events
    },
    async addproperty2(ids) {
      let events = await Promise.all(
        ids.map(async e => {
          let l = await this.filterEvent(e)
          let list = {}
          list.id = l.code
          list.name = l.name
          list['propertyGroups'] = l.entities
          return list
        })
      )
      return events
    },
    async filterEvent(id) {
      let l = null
      if (this.datasource == 'entity') {
        let event = this.copyMetadata.find(x => {
          return x.code == id
        })

        if (event) l = await metadataJs.ensureHasDetail(event, { source: 'attribute' })
      } else {
        for (const x of this.copyMetadata) {
          let event = x.events.find(k => {
            return k.id == id
          })
          if (event) {
            l = await metadataJs.ensureHasDetail(event, { source: this.tempCode == 'distribution' ? 'scatter' : 'template' })
            break // 找到匹配的事件后跳出循环
          }
        }
      }
      if (l) return _.cloneDeep(l)
    },
    initFilter() {
      let filter = (this.paramfilter && this.paramfilter.filter) || null
      if (!filter) {
        filter = {
          conditions: [],
          operator: 'and',
        }
      } else {
        this.andText = filter.operator
        let newconditions = []
        filter.conditions.forEach(x => {
          let ev = this.getfilterevent(x)
          if (!ev) return
          let l = ev.prop
          let ope = this.operator.find(k => {
            return k.dataTypes.includes(x.dataType)
          }).modes
          let operator = []
          if (x.dataType == 'Date') {
            let mod = ope.find(k => {
              return k.modeCode == x.mode || k.modeCode == x.modeCode
            })
            operator = mod ? mod.operators : null
            x.dataOperators = ope
            x.operators = operator
          } else {
            operator = ope[0].operators
            x.operators = operator
          }
          if (x.dataType == 'Geo') {
            let geo = this.geolocations.find(g => {
              return g.latitude == x.values[0] && g.longitude == x.values[1]
            })
            if (geo) {
              this.$set(x, 'geoValue', geo.id)
            } else {
              this.$alert('该项目绑定的项目未配置地图坐标', '提示', {
                confirmButtonText: '确定',
              })
            }

            x.values.splice(0, 2)
          }

          let vals = []
          if (x.operator == 'day_inrange') {
            x.values.forEach(va => {
              let list1 = typeof va == 'string' ? [va.substring(0, 2), va.substring(2, 4)] : []
              vals.push(list1)
            })
          } else {
            vals = x.values
          }
          // this.$set(x, 'values', vals)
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
            this.$set(x, 'enumsvalues', enumsvals)
            this.$set(x, 'values', newvals)
          } else {
            if (x.dataType == 'String') {
              const newvals = _.cloneDeep(vals)
              this.$set(l, 'enumsvalues', newvals)
            }
            this.$set(x, 'values', vals)
          }

          let curoperator = operator.find(op => {
            return op.code == x.operator
          })
          this.$set(x, 'canAutoComplete', curoperator.canAutoComplete)
          this.$set(x, 'canMultiple', curoperator.canMultiple)
          this.$set(x, 'quantity', curoperator.quantity)
          this.$set(x, 'modeCode', x.mode)
          x.eventID = ev.event.id ? ev.event.id : null
          x.showname = ev.event.id ? ev.event.groupName + '的' + l.name : l.name
          this.$set(x, 'popVisible', false)
          if (this.$commJs2.isSameGroup(l, this.groupData)) {
            x.hassame = true
          }

          newconditions.push(x)
        })

        filter.conditions = newconditions
      }
      this.filterModel = filter
      return filter.conditions
    },
    getfilterevent(e) {
      let ev = {}
      this.groupData.forEach(x => {
        if (this.datasource == 'entity') {
          let properties = JSON.parse(JSON.stringify(x.child))
          let prop = properties.find(p => {
            return p.code == e.code
          })
          if (prop) {
            ev.prop = prop
            ev.event = x
          }
        } else {
          x.child.forEach(c => {
            let properties = JSON.parse(JSON.stringify(c.properties))
            let prop = properties.find(p => {
              return p.code == e.code && (!e.eventID || x.id == e.eventID)
            })
            if (prop) {
              ev.prop = prop
              ev.event = x
            }
          })
        }
      })
      if (ev.prop) return ev
    },

    andSwitch() {
      if (this.andText == 'and') {
        this.andText = 'or'
        this.filterModel.operator = 'or'
      } else {
        this.andText = 'and'
        this.filterModel.operator = 'and'
      }
    },
    addFilterRow() {
      if (this.groupData.length == 0) return
      let d = JSON.parse(JSON.stringify(this.groupData))
      let first = {}
      if (this.datasource == 'entity') {
        first = d[0].child.length > 0 ? d[0].child[0] : d[1].child[0]
      } else {
        first = d[0].child[0].properties[0]
      }
      let ope = this.operator.find(x => {
        return x.dataTypes.includes(first.dataType)
      }).modes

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

      first.modeCode = ope[0].modeCode
      first.operator = operator[0].code
      first.canAutoComplete = operator[0].canAutoComplete
      first.canMultiple = operator[0].canMultiple
      first.quantity = operator[0].quantity
      first.values = []
      first.tags = []
      let event = d[0]
      first.eventID = event.id ? event.id : null
      first.showname = event.id ? event.groupName + '的' + first.name : first.name
      if (this.$commJs2.isSameGroup(first, d)) {
        first.hassame = true
      }
      this.showTempData.push(first)
      this.filterkey++
    },
    //名称修改
    changeFilterName(item) {
      this.showTempData = item
      this.filterkey++
    },
    initeventid() {
      let ids = []
      this.importfilter.eventID.forEach(x => {
        ids = ids.concat(x)
      })
      ids = ['behavior', 'event'].includes(this.datasource) ? ids : null
      return ids
    },
    initenums(row) {
      const enumsDatas = commlogicjs.initEnumsData(row.enums, this.metaEnums)
      return enumsDatas
    },
    changeitem(i, item) {
      this.showTempData[i] = item
    },

    delFilterColum(idx) {
      this.showTempData.splice(idx, 1)
      this.filterkey++
    },

    exportfilter() {
      let conditions = []
      let self = this
      let copyshowFilter = JSON.parse(JSON.stringify(self.showTempData))
      if (self.showTempData.length > 0) {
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
          return {
            eventID: x.eventID ? x.eventID : null,
            code: x.code,
            mode: x.modeCode,
            operator: x.operator,
            dataType: x.dataType,
            category: x.category,
            tags: x.tags,
            values: values,
            tagCombinations: copyTagcombinations,
            quantity: x.operators.filter(o => o.code == x.operator)[0].quantity,
          }
        })
      }
      conditions = conditions.filter(x => {
        if (x.quantity == 0) {
          return true
        }
        if (['Tag', 'Medal', 'TagEx', 'Segment'].includes(x.dataType)) return x.tags.length >= x.quantity || x.tagCombinations.length >= x.quantity
        if (x.dataType == 'Geo') return x.values.length >= 2 + x.quantity
        return x.values.length >= x.quantity
      })

      let filter = null
      if (conditions.length > 0) {
        filter = {
          operator: self.filterModel.operator,
          conditions: conditions,
        }
      }
      return filter
    },
  },

  mounted() {},
  destroyed() {
    this.groupData = []
    this.copyMetadata = []
  },
}
</script>
<style lang="scss">
@import '@/assets/style/pages/filterCom.scss';
</style>
