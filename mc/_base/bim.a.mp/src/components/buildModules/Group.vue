<template>
  <div class="groupTemp">
    <div class="temp-top">
      <h3>组件：分组(code：{{ tempdata.code }})</h3>
      <i class="el-icon-close" @click.stop="$parent.delTemp(tempidx, '分组')" />
    </div>
    <div class="temp-mid">
      <div class="temp-item">
        <el-button plain size="small" v-text="groupSet.groupName ? groupSet.groupName : '标题名称'" />
        <label>按</label>
        <el-button size="small" type="info">选择分组<i class="el-icon-arrow-down"/></el-button>
        <span>查看</span>
        <el-button v-if="groupSet.moreGroup" class="addbutton" size="small" type="info">+添加分组</el-button>
      </div>
    </div>
    <div ref="sets" class="temp-set">
      <div class="temp-set-item">
        <h3>分组设置</h3>
        <ul>
          <li>
            <label>标题名称：</label>
            <div class="set-item-r">
              <el-input v-model="groupSet.groupName" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" />
            </div>
          </li>
          <li>
            <label>分组数量：</label>
            <div class="set-item-r">
              <el-radio v-model="groupSet.moreGroup" :label="true" @change="changeMoreGroup">多个分组</el-radio>
              <el-radio v-model="groupSet.moreGroup" :label="false" @change="changeMoreGroup">单个分组</el-radio>
            </div>
          </li>
        </ul>
      </div>
      <div class="temp-set-item">
        <h3>数据源设置</h3>
        <ul>
          <li>
            <label>数据源：</label>
            <div class="set-item-r">
              <el-radio v-model="groupSet.datasource" label="event" @change="changeEvent">事件</el-radio>
              <el-radio v-model="groupSet.datasource" label="entity" @change="changeEvent">实体</el-radio>
            </div>
          </li>
          <!-- 数据源-事件 -->
          <li v-if="groupSet.datasource == 'event'">
            <label>选择事件：</label>
            <div class="set-item-r">
              <el-radio v-if="haseventtemp" v-model="groupSet.choiceEvent" label="event" @change="changeEvent">事件组件</el-radio>
              <el-radio v-model="groupSet.choiceEvent" label="appoint" @change="changeEvent">指定事件</el-radio>
            </div>
          </li>
          <li v-if="groupSet.datasource == 'event' && groupSet.choiceEvent == 'event'">
            <label>事件组件：</label>
            <div class="set-item-r">
              <el-select v-model="groupSet.eventCode" multiple size="small" placeholder="请选择" @change="eventChange">
                <el-option v-for="(item, evidx) in eventList" :key="evidx" :label="item.name" :value="item.code" />
              </el-select>
            </div>
          </li>
          <li v-if="groupSet.datasource == 'event' && groupSet.choiceEvent == 'appoint'">
            <label>指定事件：</label>
            <div class="set-item-r">
              <el-select v-model="eventIds" multiple size="small" placeholder="请选择" @change="eventChange">
                <el-option v-for="(item, evidx) in allevents" :key="evidx" :label="item.name" :value="item.id" />
              </el-select>
            </div>
          </li>
          <li v-if="groupSet.datasource == 'event'">
            <label>显示方式：</label>
            <div class="set-item-r">
              <el-radio v-model="groupSet.showType" label="common" @change="changeset">公共</el-radio>
              <el-radio v-model="groupSet.showType" label="separ" @change="changeset">分离</el-radio>
            </div>
          </li>
          <li v-if="groupSet.datasource == 'event'">
            <label>显示过滤：</label>
            <div class="set-item-r">
              <el-radio v-model="groupSet.showFilter" label="common" @change="changeset">公共</el-radio>
              <el-radio v-model="groupSet.showFilter" label="all" @change="changeset">全部</el-radio>
            </div>
          </li>
          <!-- 数据源-实体 -->
          <li v-if="groupSet.datasource == 'entity'">
            <label>指定实体：</label>
            <div class="set-item-r">
              <el-select v-model="eventIds" multiple size="small" placeholder="请选择" @change="eventChange">
                <el-option v-for="(item, evidx) in allevents" :key="evidx" :label="item.name" :value="item.id" />
              </el-select>
            </div>
          </li>
          <li v-if="groupSet.datasource == 'event'">
            <label>属性过滤：</label>
            <div class="set-item-r">
              <el-select v-model="groupSet.attrFilterCode" size="small" placeholder="请选择" @change="changeset">
                <el-option v-for="(item, attridx) in attrFilterList" :key="attridx" :label="item.label" :value="item.value" />
              </el-select>
            </div>
          </li>
          <li v-if="groupSet.eventCode && groupSet.eventCode.length > 0">
            <label>默认分组：</label>
            <div class="set-item-r">
              <ul v-if="groupSet.defaultGroup.length > 0" class="groupnames">
                <li v-for="(g, gidx) in groupSet.defaultGroup" :key="gidx">
                  <span>{{ g.showname }}<i class="el-icon-close" @click="delGroupName(gidx)"/></span>
                </li>
              </ul>
              <el-popover
                v-if="groupSet.moreGroup || groupSet.defaultGroup.length == 0"
                :key="popkey"
                v-model="popVisible"
                popper-class="fields"
                placement="bottom-start"
                width="660"
                trigger="click"
              >
                <groupPopper
                  v-if="groupData && groupSet.defaultGroup"
                  :groupdata="groupData"
                  :rowindex="0"
                  :groupshowdata="groupSet.defaultGroup"
                  @change-GroupName="changeGroupName"
                />
                <el-input slot="reference" placeholder="请选择" size="small" suffix-icon="el-icon-caret-bottom" readonly class="eventName" />
              </el-popover>
            </div>
          </li>
          <li v-if="groupSet.eventCode && groupSet.eventCode.length > 0">
            <label>是否固定：</label>
            <div class="set-item-r">
              <el-switch v-model="groupSet.isFixed"> </el-switch>
            </div>
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script>
import groupPopper from '@/components/elements/groupPopper'
export default {
  components: {
    groupPopper,
  },
  props: {
    showtemp: {
      type: Array,
      default: function() {
        return []
      },
    },
    metadatas: {
      type: Object,
      default: function() {
        return {}
      },
    },
    tempidx: {
      type: Number,
      default: 101,
    },
  },
  data() {
    return {
      tempdata: null,
      eventList: [], //事件数据
      allevents: [],
      attrFilterList: [
        {
          label: '全部',
          value: 'all',
        },
        {
          label: '事件',
          value: 'event',
        },
        {
          label: '实体',
          value: 'entity',
        },
      ],
      tempEvent: [],
      eventIds: [],
      groupData: null,
      groupSet: null,
      popkey: 0,
      popVisible: false,
      showname: '',

      haseventtemp: true,
    }
  },
  created() {
    this.tempdata = this.showtemp[this.tempidx]
    this.groupSet = this.tempdata.settings
    //兼容旧的模板 增加默认新增字段值
    if (!this.groupSet.showFilter) {
      this.groupSet.showFilter = 'all'
    }
    this.init()
  },
  methods: {
    //判断是否有事件组件以及是否为指定事件：
    // 1，有事件组件 事件下拉显示事件组件；2，没有事件组件或者指定事件，事件下拉显示所有事件
    init() {
      //获取事件组件
      //根据事件源 选择的事件和实体  得到所有事件和所有id 实体
      let events = []
      if (this.groupSet.datasource == 'event') {
        this.tempEvent = this.showtemp.filter(x => {
          return ['Event', 'Funnel', 'Scatter', 'Path'].includes(x.type)
        })
        this.tempEvent = JSON.parse(JSON.stringify(this.tempEvent)).map(x => {
          x.name = x.code
          if (x.settings.event) {
            x.id = x.settings.event.eventsCode
          }
          return x
        })
        // 分布
        if (this.tempEvent[0] && this.tempEvent[0].type == 'Scatter') {
          this.metadatas.scatterMetadata.forEach(x => {
            events = events.concat(x.events)
          })
        } else {
          this.metadatas.beMetadata.forEach(x => {
            events = events.concat(x.events)
          })
        }
      } else if (this.groupSet.datasource == 'entity') {
        this.metadatas.attrMetadata.forEach(x => {
          events = events.concat(x)
        })
        events = events.map(x => {
          x.id = x.code
          return x
        })
      }
      this.allevents = events

      if (this.tempEvent.length > 0 && this.groupSet.choiceEvent != 'appoint') {
        this.eventList = this.tempEvent
      } else if (this.tempEvent.length == 0) {
        this.eventList = this.allevents
        this.haseventtemp = false
        this.groupSet.choiceEvent = 'appoint'
      } else {
        this.eventList = this.allevents
      }
      let allid = this.eventList.map(x => {
        if (this.groupSet.choiceEvent == 'appoint') {
          return x.id
        } else {
          return x.code
        }
      })
      //分组选择事件后，根据事件获取组件数据 区分是事件组件还是指定事件
      if (this.groupSet.datasource == 'event') {
        //若事件修改 更新分组里已绑定的事件 id
        let evtid = this.groupSet.eventCode.map(x => {
          let sameCode =
            this.groupSet.choiceEvent == 'appoint'
              ? this.allevents.filter(y => {
                  return y.id == x
                })
              : this.tempEvent.filter(y => {
                  return y.code == x
                })
          let tempid = sameCode.length > 0 ? (this.groupSet.choiceEvent == 'appoint' ? sameCode[0].id : sameCode[0].code) : x

          // x.id = sameCode.length > 0 ? sameCode[0].id : x.id
          if (allid.includes(tempid)) {
            return tempid
          }
        })
        if (Array.isArray(evtid[0])) {
          evtid = [...evtid[0]]
        }
        this.eventIds = evtid
        this.geteventgroupdata()
      } else {
        this.eventIds = this.groupSet.eventCode.length > 0 ? this.groupSet.eventCode : []
        this.getentitygroupdata()
      }
    },
    geteventgroupdata() {
      //根据显示类型 公有或分离  属性过滤后 显示分组
      //如果是组件名 找到组件里的事件id 若没有 取事件列表第一个
      let eventCode = this.eventIds.map(x => {
        if (typeof x !== 'number' && x.includes('C')) {
          const evt = this.tempEvent.find(t => {
            return t.code == x
          })
          x = evt.id && evt.id[0]
        }
        return x
      })
      if (eventCode.length > 0) {
        let curEvData = JSON.parse(JSON.stringify(this.allevents)).filter(x => {
          if (Array.isArray(eventCode)) {
            return eventCode.includes(x.id)
          } else {
            return eventCode.includes(x.id)
          }
        })
        curEvData = curEvData.length > 0 ? curEvData : [this.allevents[0]]
        this.groupData = []
        let filter = this.groupSet.attrFilterCode
        if (filter != 'all') {
          curEvData.forEach(x => {
            x.propertyGroups = x.propertyGroups.filter(y => {
              return y.groupCode == filter
            })
          })
        }
        if (this.groupSet.showType == 'common') {
          if (curEvData.length === 1) {
            let propers = curEvData[0].propertyGroups
            let g = {
              groupName: '公有属性',
              child: propers,
            }
            this.groupData.push(g)
            // 一个事件时 去掉分组里私有属性和不在事件里的属性
            let allprop = propers[1] ? propers[0].properties.concat(propers[1].properties) : propers[0].properties
            let allpropCodes = allprop.map(x => {
              return x.code
            })
            this.groupSet.defaultGroup = this.groupSet.defaultGroup.filter(x => {
              return !x.eventID && allpropCodes.includes(x.code)
            })
          } else {
            this.groupData = this.getcommon(filter, curEvData)

            //多个事件改变 去掉当前分组里事件的私有属性和不在事件里的属性
            this.groupSet.defaultGroup = this.groupSet.defaultGroup.filter(x => {
              return !x.eventID || eventCode.includes(x.eventID)
            })
          }
        } else {
          curEvData.forEach(item => {
            let pres = item.propertyGroups
            let p = {
              id: item.id,
              groupName: item.name,
              child: pres,
            }
            this.groupData.push(p)
          })
        }

        // =====================================
        let d = JSON.parse(JSON.stringify(this.groupData))
        if (this.groupSet.defaultGroup.length > 0) {
        } else {
          this.groupSet.defaultGroup = []
        }
      }
    },
    getentitygroupdata() {
      let eventCode = this.eventIds
      if (eventCode.length > 0) {
        let curEvData = JSON.parse(JSON.stringify(this.allevents)).filter(x => {
          return eventCode.includes(x.id)
        })
        this.groupData = []
        curEvData.forEach(item => {
          let pres = item.entities
          let p = {
            groupName: item.name,
            child: [
              {
                groupCode: item.id,
                groupName: item.name,
                properties: pres,
              },
            ],
          }
          this.groupData.push(p)
        })
        this.groupSet.defaultGroup = []
      }
    },
    getcommon(filter, curEvData) {
      let groupData = []
      let pub1 = []
      let pub2 = []
      let g = {}
      if (filter == 'all') {
        pub1 = curEvData[0].propertyGroups[0].properties
        pub2 = curEvData[0].propertyGroups[1].properties
        // pub2 = curEvData[0].propertyGroups[1].properties.filter(x => x.aggregations && x.aggregations.length > 0)
        for (let i = 1; i < curEvData.length; i++) {
          pub1 = pub1.filter(item => curEvData[i].propertyGroups[0].properties.some(e => e.code === item.code && e.name === item.name))
          pub2 = pub2.filter(item => curEvData[i].propertyGroups[1].properties.some(e => e.code === item.code && e.name === item.name))
          g = {
            groupName: '公有属性',
            child: [
              {
                groupCode: 'event',
                groupName: '事件属性',
                properties: pub1,
              },
              {
                groupCode: 'entity',
                groupName: '实体属性',
                properties: pub2,
              },
            ],
          }
        }
      } else {
        let propertyGroups = curEvData[0].propertyGroups[0]
        pub1 = propertyGroups.properties
        for (let i = 1; i < curEvData.length; i++) {
          pub1 = pub1.filter(item => curEvData[i].propertyGroups[0].properties.some(e => e.code === item.code && e.name === item.name))
          g = {
            groupName: '公有属性',
            child: [
              {
                groupCode: propertyGroups.groupCode,
                groupName: propertyGroups.groupName,
                properties: pub1,
              },
            ],
          }
        }
      }
      groupData.push(g)
      if (this.groupSet.showFilter == 'all') {
        curEvData.forEach(item => {
          let pres = item.propertyGroups
          if (filter == 'all') {
            pres[0].properties = pres[0].properties.filter(item => !pub1.some(e => e.code === item.code))
            pres[1].properties = pres[1].properties.filter(item => !pub2.some(e => e.code === item.code))
          } else {
            pres[0].properties = pres[0].properties.filter(item => !pub1.some(e => e.code === item.code))
          }
          let p = {
            id: item.id,
            groupName: item.name,
            child: pres,
          }
          groupData.push(p)
        })
      }
      return groupData
    },
    changeMoreGroup() {
      this.groupSet.defaultGroup = []
      this.$emit('changeTemp')
    },
    changeEvent() {
      this.groupSet.eventCode = []
      this.$emit('changeTemp')
    },
    eventChange(items) {
      // this.groupSet.eventCode = this.eventList.filter(x => {
      //   return items.includes(x.id)
      // })
      //事件源 事件/实体
      if (this.groupSet.datasource == 'event') {
        //事件选择如果是事件分组 取code  如果是指定事件 取id
        if (this.groupSet.choiceEvent == 'appoint') {
          let filterevent = this.eventList.filter(x => {
            return items.includes(x.id)
          })
          this.groupSet.eventCode = filterevent.map(x => {
            return x.id
          })
        } else {
          let filterevent = this.eventList.filter(x => {
            return items.includes(x.code)
          })
          this.groupSet.eventCode = filterevent.map(x => {
            return x.code
          })
        }
      }
      if (this.groupSet.datasource == 'entity') {
        let filterevent = this.eventList.filter(x => {
          return items.includes(x.code)
        })
        this.groupSet.eventCode = filterevent.map(x => {
          return x.id
        })
      }

      this.$emit('changeTemp')
    },
    changeGroupName(temp) {
      this.groupSet.defaultGroup = temp
      this.popVisible = false
      this.popkey++
    },
    delGroupName(i) {
      this.groupSet.defaultGroup.splice(i, 1)
      this.popkey++
    },
    changeset() {
      this.groupSet.defaultGroup = []
      this.$emit('changeTemp')
    },
  },
}
</script>
<style lang="scss" scoped>
.groupnames {
  span {
    line-height: 16px;
    font-size: 14px;
    i {
      text-align: center;
      margin-left: 5px;
      color: cornflowerblue;
    }
  }
}
.el-switch {
  ::v-deep .el-switch__core {
    width: 50px !important;
  }
}
</style>
