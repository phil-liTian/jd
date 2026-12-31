<template>
  <div v-if="tempdata.settings" class="eventTemp">
    <div class="temp-top">
      <h3>组件：事件(code：{{ tempdata.code }})</h3>
      <i class="el-icon-close" @click.stop="$parent.delTemp(tempidx, '事件')" />
    </div>
    <div class="temp-mid">
      <div class="temp-item">
        <el-button plain size="small" v-text="eventSet.eventName ? eventSet.eventName : '标题名称'" />
        <el-button size="small" class="left_19">选择事件<i class="el-icon-arrow-down"/></el-button>
        <span v-if="eventSet.openTarget">的</span>
        <el-button v-if="eventSet.openTarget" size="small" type="info">选择指标<i class="el-icon-arrow-down"/></el-button>
        <span v-if="eventSet.moreTarget && eventSet.openTarget" class="addbtn el-icon-plus" />
      </div>
      <div v-if="groupSet.openGroup" class="temp-item">
        <el-button plain size="small" v-text="groupSet.groupName ? groupSet.groupName : '标题名称'" />
        <label>按</label>
        <el-button size="small" type="info">选择分组<i class="el-icon-arrow-down"/></el-button>
        <span>查看</span>
        <el-button v-if="groupSet.moreGroup" class="addbutton" size="small" type="info">+添加分组</el-button>
      </div>
      <div v-if="filterSet.openFilter" class="temp-item">
        <el-button plain size="small" v-text="filterSet.filterName ? filterSet.filterName : '标题名称'" />
        <el-button size="small" class="left_19" type="info">选择条件<i class="el-icon-arrow-down"/></el-button>
        <el-button class="addbutton" size="small" type="info">+添加条件</el-button>
      </div>
    </div>
    <div ref="sets" class="temp-set">
      <div class="temp-set-item">
        <h3>事件设置</h3>
        <ul>
          <li>
            <label>标题名称：</label>
            <div class="set-item-r">
              <el-input v-model="eventSet.eventName" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" />
            </div>
          </li>
          <li>
            <label>研究对象：</label>
            <div class="set-item-r">
              <el-select v-model="eventSet.actor" size="small" placeholder="请选择" @change="changeset">
                <el-option v-for="item in actors" :key="item.id" :label="item.name" :value="item.code" />
              </el-select>
            </div>
          </li>
          <li>
            <label>默认事件：</label>
            <div class="set-item-r">
              <el-select v-model="eventSet.eventsCode[0]" size="small" placeholder="请选择" @change="changeset">
                <el-option v-for="item in eventList" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </div>
          </li>
          <li>
            <label>是否固定：</label>
            <div class="set-item-r">
              <el-switch v-model="eventSet.isChange"> </el-switch>
            </div>
          </li>
          <li>
            <label>事件指标：</label>
            <div class="set-item-r">
              <el-switch v-model="eventSet.openTarget"> </el-switch>
            </div>
          </li>
          <li v-if="eventSet.openTarget">
            <label>选择指标：</label>
            <div class="set-item-r">
              <el-radio v-model="eventSet.moreTarget" :label="true">多指标</el-radio>
              <el-radio v-model="eventSet.moreTarget" :label="false">单指标</el-radio>
            </div>
          </li>
          <li v-if="eventSet.openTarget">
            <label>默认指标：</label>
            <div class="set-item-r">
              <el-cascader
                v-model="eventSet.defaultTargetCode"
                separator="的"
                filterable
                clearable
                popper-class="cascaderul"
                :props="setprop"
                size="small"
                :options="defaultTargetList"
              >
                <template slot-scope="{ node, data }">
                  <span>{{ data.name }}</span>
                  <el-popover
                    v-if="data.description"
                    popper-class="wenhao-pop"
                    placement="bottom-start"
                    title=""
                    width="200"
                    trigger="hover"
                    :content="data.description"
                  >
                    <i slot="reference" class="wenhao iconfont iconwenhao" />
                  </el-popover>
                </template>
              </el-cascader>
            </div>
          </li>
          <li v-if="eventSet.openTarget && !eventSet.moreTarget">
            <label>指标固定：</label>
            <div class="set-item-r">
              <el-switch v-model="eventSet.fixedTarget"> </el-switch>
            </div>
          </li>
        </ul>
      </div>
      <div class="temp-set-item">
        <h3>分组设置</h3>
        <ul>
          <li>
            <label>分组方式：</label>
            <div class="set-item-r">
              <el-switch v-model="groupSet.openGroup"> </el-switch>
            </div>
          </li>
          <li v-if="groupSet.openGroup">
            <label>分组数量：</label>
            <div class="set-item-r">
              <el-radio v-model="groupSet.moreGroup" :label="true">多个分组</el-radio>
              <el-radio v-model="groupSet.moreGroup" :abel="false">单个分组</el-radio>
            </div>
          </li>
          <li v-if="groupSet.openGroup">
            <label>属性过滤：</label>
            <div class="set-item-r">
              <el-select v-model="groupSet.attrFilterCode" size="small" placeholder="请选择" @change="changeset">
                <el-option v-for="(item, attridx) in attrFilterList" :key="attridx" :label="item.label" :value="item.value" />
              </el-select>
            </div>
          </li>
          <li v-if="groupSet.openGroup">
            <label>标题名称：</label>
            <div class="set-item-r">
              <el-input v-model="groupSet.groupName" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" />
            </div>
          </li>
          <li v-if="templateusage == 'Association'">
            <label>分组过滤：</label>
            <div :key="groupRangeKey" class="set-item-r">
              <el-select v-model="groupRange" multiple size="small" placeholder="请选择" @change="groupRangeChange">
                <el-option v-for="item in dataTypeList" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </div>
          </li>
        </ul>
      </div>
      <div class="temp-set-item">
        <h3>筛选设置</h3>
        <ul>
          <li>
            <label>筛选条件：</label>
            <div class="set-item-r">
              <el-switch v-model="filterSet.openFilter"> </el-switch>
            </div>
          </li>
          <li v-if="filterSet.openFilter">
            <label>标题名称：</label>
            <div class="set-item-r">
              <el-input v-model="filterSet.filterName" maxlength="6" placeholder="标题名称（字数限制1-6）" size="small" />
            </div>
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { dataTypeList } from '@/datas/static_data.js'
export default {
  props: {
    templateusage: {
      type: String,
      default: function() {
        return ''
      },
    },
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
      eventList: [],
      defaultTargetList: [],
      eventSet: {},
      groupSet: {},
      filterSet: {},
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
      setprop: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
      groupRangeKey: 0,
      dataTypeList: dataTypeList,
    }
  },
  computed: {
    ...mapState({
      actors: state => state.actors,
    }),
  },
  watch: {},
  created() {
    this.tempdata = this.showtemp[this.tempidx]
    this.eventSet = this.tempdata.settings.event
    this.groupSet = this.tempdata.settings.group
    this.filterSet = this.tempdata.settings.filter
    if (!this.groupSet.attrFilterCode) {
      this.groupSet.attrFilterCode = 'all'
    }
    if (this.templateusage == 'Association') {
      let range = this.groupSet.groupRange
      this.groupRange =
        range && range[0] != 'All'
          ? range
          : dataTypeList.map(x => {
              return x.value
            })
    } else {
      delete this.groupSet.groupRange
    }
  },
  mounted() {
    this.getEventList()
  },
  methods: {
    getEventList() {
      let events = []
      this.metadatas.beMetadata.forEach(x => {
        events = events.concat(x.events)
      })
      //根据研究对象筛选事件
      this.getActorEvents(this.eventSet.actor, events)
    },
    getActorEvents(item, events) {
      this.eventList = events.filter(x => {
        return x.actors.includes(item)
      })
      let curid = this.eventSet.eventsCode[0] || this.eventList[0].id
      let curEvent = this.eventList.find(x => {
        return x.id == curid
      })
      curEvent = curEvent ? curEvent : this.eventList[0]
      this.eventSet.eventsCode = [curEvent.id]

      this.defaultTargetList = curEvent.fixedMeasures
        ? curEvent.fixedMeasures.concat(curEvent.propertyGroups[0].properties)
        : curEvent.propertyGroups[0].properties
      let defaultTargetCode = this.eventSet.defaultTargetCode
      this.eventSet.defaultTargetCode = defaultTargetCode.length > 0 ? defaultTargetCode : []
    },
    groupRangeChange(items) {
      console.log(items)
      if (items.length == dataTypeList.length) {
        this.groupSet.groupRange = ['All']
      } else {
        this.groupSet.groupRange = items
      }
      this.$emit('changeTemp')
    },
    changeset() {
      this.$emit('changeTemp', this.showtemp)
    },
  },
}
</script>
<style lang="scss" scoped>
.el-switch {
  ::v-deep .el-switch__core {
    width: 50px !important;
  }
}
</style>
