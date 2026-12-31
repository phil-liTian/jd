<template>
  <div>
    <extGroup
      v-if="loadOK"
      ref="extgroupref"
      :groupdata="groupData"
      :paramgroup="groups"
      :grouppreset="grouppreset"
      :eventIds="initeventid()"
      :sets="sets"
      :metaEnums="metaEnums"
    ></extGroup>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { bi_extGroup as extGroup } from '@panasonic/bi-common'
import metadataJs from '@/script/metadataModules/index.js'
/**
 * 查询
 * groupName|eventsId|measureType|groupCode|code|aggregationsCode
 */
//分析维度 接收search的参数 转化为显示需要的数据格式 传出时 转化为 search请求需要的参数格式

//修改：接收一个对象包含 元数据类型和 事件id或category
// {
//   type:'',// behavior/attribute
//   eventID:[],// 25001/'user'
// }
export default {
  props: ['sets', 'importgroup', 'paramgroup', 'tempCode'],
  components: {
    extGroup,
  },
  data() {
    return {
      copyMetadata: null,
      groupData: [],
      showTempData: [], //显示数据
      groups: [],
      datasource: '', //数据源
      loadOK: false,
    }
  },
  computed: {
    ...mapState({
      grouppreset: state => state.grouppreset,
      tempBehaviorMeta: state => state.tempBehaviorMeta,
      attributeMeta: state => state.attributeMeta,
      metaEnums: state => state.metaEnums,
    }),
  },
  async created() {
    this.datasource = this.importgroup.type
    this.copyMetadata = this.datasource == 'entity' ? [...this.attributeMeta] : [...this.tempBehaviorMeta]
    this.timepreset = this.grouppreset
    if (this.datasource == 'entity') {
      await this.getgroupData2()
    } else {
      await this.getgroupData()
    }
    if (this.sets && ['event', 'entity'].includes(this.sets.attrFilterCode)) {
      this.groupData = this.groupData.map(x => {
        x.child = x.child.filter(c => {
          return c.groupCode == this.sets.attrFilterCode
        })
        return x
      })
    }
    this.groups = this.paramgroup ? this.paramgroup : []

    if (this.showTempData) {
      this.showTempData.forEach(x => {
        if (x.ranges) {
          x.ranges.forEach(r => {
            if (!r.start && r.start != 0 && !r.values) {
              r.start = '-∞'
            } else if (!r.end && r.end != 0 && !r.values) {
              r.end = '+∞'
            }
          })
        }
      })
    }

    this.loadOK = true
  },
  methods: {
    async getgroupData() {
      // if (!this.importgroup || !this.importgroup.events) return
      let events = await this.addproperty(this.importgroup.eventID || [])

      if (this.sets && this.sets.showType == 'separ') {
        events.forEach(item => {
          let pres = item.propertyGroups
          let p = {
            id: item.id,
            groupName: item.name,
            child: pres.map(x => {
              return {
                ...x,
                properties: x.properties.filter(c => c.usages && c.usages.includes('Group')),
              }
            }),
          }
          this.groupData.push(p)
        })
      } else {
        if (events.length === 1) {
          let g1 = {
            groupName: events[0].name,
            child: events[0].propertyGroups.map(x => {
              return {
                ...x,
                properties: x.properties.filter(c => c.usages && c.usages.includes('Group')),
              }
            }),
          }
          this.groupData.push(g1)
        } else {
          let pub1 = events[0] && events[0].propertyGroups[0] ? events[0].propertyGroups[0].properties : []
          let pub2 = events[0] && events[0].propertyGroups[1] ? events[0].propertyGroups[1].properties : []
          for (let i = 1; i < events.length; i++) {
            pub1 = pub1.filter(item => events[i].propertyGroups[0].properties.some(e => e.code === item.code && e.name === item.name))
            pub2 = pub2.filter(item => events[i].propertyGroups[1].properties.some(e => e.code === item.code && e.name === item.name))
          }
          let g2 = {
            groupName: '公有属性',
            child: [
              {
                groupCode: 'event',
                groupName: '事件属性',
                properties: pub1.filter(c => c.usages && c.usages.includes('Group')),
              },
              {
                groupCode: 'entity',
                groupName: '实体属性',
                properties: pub2.filter(c => c.usages && c.usages.includes('Group')),
              },
            ],
          }
          this.groupData.push(g2)
          if (!this.sets.showFilter || this.sets.showFilter != 'common') {
            events.forEach(item => {
              let pres = item.propertyGroups
              pres[0].properties = pres[0].properties.filter(item => !pub1.some(e => e.code === item.code))
              pres[1].properties = pres[1].properties.filter(item => !pub2.some(e => e.code === item.code))

              let p = {
                id: item.id,
                groupName: item.name,
                child: pres.map(x => {
                  return {
                    ...x,
                    properties: x.properties.filter(c => c.usages && c.usages.includes('Group')),
                  }
                }),
              }
              this.groupData.push(p)
            })
          }
        }
      }

      if (this.sets && this.sets.groupRange) {
        this.groupRangeFilter(this.sets.groupRange)
      }
    },
    async getgroupData2() {
      let events = await this.addproperty2(this.importgroup.eventID || [])
      if (events.length === 1) {
        let g1 = {
          groupName: events[0].name,
          child: events[0].propertyGroups.map(x => {
            return {
              ...x,
              properties: x.properties.filter(c => c.usages && c.usages.includes('Group')),
            }
          }),
        }
        this.groupData.push(g1)
      } else {
        let pub1 = events[0] && events[0].propertyGroups
        for (let i = 1; i < events.length; i++) {
          pub1 = pub1.filter(item => events[i].propertyGroups.some(e => e.code === item.code && e.name === item.name))
        }
        let g2 = {
          groupName: '公有属性',
          child: pub1.map(x => {
            return {
              ...x,
              properties: x.properties.filter(c => c.usages && c.usages.includes('Group')),
            }
          }),
        }
        this.groupData.push(g2)
        events.forEach(item => {
          let pres = item.propertyGroups
          pres = pres.filter(item => !pub1.some(e => e.code === item.code))

          let p = {
            id: item.id,
            groupName: item.name,
            child: pres.map(x => {
              return {
                ...x,
                properties: x.properties.filter(c => c.usages && c.usages.includes('Group')),
              }
            }),
          }
          this.groupData.push(p)
        })
      }
      if (this.sets && this.sets.groupRange) {
        this.groupRangeFilter(this.sets.groupRange)
      }
    },
    async addproperty(ids) {
      let events = await Promise.all(
        ids.map(async e => {
          let l = await this.filterEvent(e)
          if (!l) {
            return ''
          }
          l = await metadataJs.ensureHasDetail(l, { source: this.tempCode == 'distribution' ? 'scatter' : 'template' })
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
    //关联分析 分组过滤
    groupRangeFilter(groupRange) {
      if (groupRange[0] != 'All') {
        this.groupData.filter(x => {
          x.child = x.child.filter(c => {
            c.properties = c.properties.filter(p => {
              return groupRange.includes(p.dataType)
            })
            return c.properties.length > 0
          })
          return x.child.length > 0
        })
      }
    },

    filterEvent(id) {
      let l = null
      if (this.datasource == 'entity') {
        let event = this.copyMetadata.find(x => {
          return x.code == id
        })
        if (event) l = event
      } else {
        this.copyMetadata.forEach(x => {
          let event = x.events.find(k => {
            return k.id == id
          })
          if (event) l = event
        })
      }
      if (l) return _.cloneDeep(l)
    },
    exportgroup() {
      return this.$refs['extgroupref'] && this.$refs['extgroupref'].exportgroup()
    },
    initeventid() {
      let ids = []
      let list = this.importgroup.eventID || []
      list.forEach(x => {
        ids = ids.concat(x)
      })
      ids = ['behavior', 'event'].includes(this.datasource) ? ids : null
      return ids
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
@import '@/assets/style/pages/groupCom.scss';
@import '@/assets/style/component/group-popper.scss';
</style>
