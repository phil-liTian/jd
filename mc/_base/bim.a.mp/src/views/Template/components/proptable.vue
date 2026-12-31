<template>
  <div class="proptable">
    <div v-if="measureColumns.length > 0">
      <el-table :data="measureColumns" style="width: 100%" border>
        <el-table-column label="指标名称">
          <template slot-scope="scope">
            <el-input v-if="scope.row.isEdit" v-model="scope.row.code" size="small" />
            <span v-else>{{ scope.row.code }}</span>
          </template>
        </el-table-column>
        <el-table-column label="中文名">
          <template slot-scope="scope">
            <el-input v-if="scope.row.isEdit" v-model="scope.row.nameCN" size="small" />
            <span v-else>{{ scope.row.nameCN }}</span>
          </template>
        </el-table-column>
        <el-table-column label="英文名">
          <template slot-scope="scope">
            <el-input v-if="scope.row.isEdit" v-model="scope.row.nameEN" size="small" />
            <span v-else>{{ scope.row.nameEN }}</span>
          </template>
        </el-table-column>
        <el-table-column label="显示格式">
          <template slot-scope="scope">
            <el-select v-if="scope.row.isEdit" v-model="scope.row.displayType" size="small" filterable placeholder="请选择">
              <el-option v-for="item in displayTypes" :key="item.value" :label="item.text" :value="item.value" />
            </el-select>
            <span v-else> {{ scope.row.displayType ? metaDataDisplayType[scope.row.displayType] : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="指标链接">
          <template slot-scope="scope">
            <el-select v-if="scope.row.isEdit" v-model="scope.row.clickableType" size="small" filterable placeholder="请选择">
              <el-option v-for="item in clickableTypelist" :key="item.value" :label="item.text" :value="item.value" />
            </el-select>
            <span v-else> {{ scope.row.clickableType ? clickableTypes[scope.row.clickableType] : '无' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="120">
          <template slot-scope="scope">
            <div class="operatbtns">
              <el-button type="text" @click="saveTarget(scope.row.uuid)" v-text="scope.row.isEdit ? '保存' : '编辑'" />
              <el-button v-if="!scope.row.isEdit" type="text" @click="delTarget(scope.row.uuid)">删除</el-button>
              <el-button v-if="scope.row.isEdit" type="text" @click="scope.row.isEdit = false">取消</el-button>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="add-btn">
      <el-button type="text" @click="addColumns('Measure')">+ 数据指标</el-button>
    </div>
    <div v-if="groupColumns.length > 0">
      <el-table :data="groupColumns" style="width: 100%" border>
        <el-table-column label="分组名称">
          <template slot-scope="scope">
            <el-input v-if="scope.row.isEdit" v-model="scope.row.code" size="small" />
            <span v-else>{{ scope.row.code }}</span>
          </template>
        </el-table-column>
        <el-table-column label="中文名">
          <template slot-scope="scope">
            <el-input v-if="scope.row.isEdit" v-model="scope.row.nameCN" size="small" />
            <span v-else>{{ scope.row.nameCN }}</span>
          </template>
        </el-table-column>
        <el-table-column label="英文名">
          <template slot-scope="scope">
            <el-input v-if="scope.row.isEdit" v-model="scope.row.nameEN" size="small" />
            <span v-else>{{ scope.row.nameEN }}</span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="120">
          <template slot-scope="scope">
            <div class="operatbtns">
              <el-button type="text" @click="saveTarget(scope.row.uuid)" v-text="scope.row.isEdit ? '保存' : '编辑'" />
              <el-button v-if="!scope.row.isEdit" type="text" @click="delTarget(scope.row.uuid)">删除</el-button>
              <!-- <el-button v-if="scope.row.isEdit" type="text" @click="scope.row.isEdit = false">取消</el-button> -->
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="add-btn">
      <el-button type="text" @click="addColumns('Group')">+ 数据分组</el-button>
    </div>

    <div v-if="filterPropsData.length > 0">
      <el-table :data="filterPropsData" style="width: 100%" border>
        <el-table-column label="事件名称" width="300">
          <template slot-scope="scope">
            <el-select
              v-if="scope.row.isEdit"
              v-model="scope.row.eventsCode"
              filterable
              size="small"
              placeholder="请选择"
              @change="evt => changeevent(evt, scope.row)"
            >
              <el-option v-for="item in eventList" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
            <span v-else>{{ scope.row.eventsName }}</span>
          </template>
        </el-table-column>
        <el-table-column label="事件指标">
          <template slot-scope="scope">
            <div class="propnamebox">
              <div class="propNameItem" v-for="(item, idx) in scope.row.propList" :key="item.code">
                {{ item.name }}
                <span @click="delprop(scope.row, idx)">删除</span>
              </div>
              <el-select
                v-if="scope.row.isEdit"
                v-model="scope.row.propValue"
                size="small"
                filterable
                placeholder="请选择"
                @change="prop => changeprop(prop, scope.row)"
              >
                <el-option
                  v-for="(item, idx) in scope.row.propOptions"
                  :key="idx"
                  :label="item.name"
                  :value="item.code"
                  :disabled="scope.row.propCodes.includes(item.code)"
                >
                </el-option>
              </el-select>
            </div>
          </template>
        </el-table-column>
        <el-table-column v-if="templateUsage === 'Common'" label="操作" width="120">
          <template slot-scope="scope">
            <div class="operatbtns">
              <el-button type="text" @click="saveProp(scope.row.uuid)" v-text="scope.row.isEdit ? '保存' : '编辑'" />
              <el-button type="text" @click="delProp(scope.row.uuid)">删除</el-button>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="add-btn" v-if="templateUsage === 'Common'">
      <el-button type="text" @click="addFilterProps">+ 过滤事件指标</el-button>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
import { mapState } from 'vuex'
let guid = () => {
  let S4 = () => (((1 + Math.random()) * 0x10000) | 0).toString(16).substring(1)
  return S4() + S4() + '-' + S4() + '-' + S4() + '-' + S4() + '-' + S4() + S4() + S4()
}
export default {
  props: ['tempdefinition', 'templateUsage'],
  data() {
    return {
      definition: null,
      measureColumns: [],
      groupColumns: [],
      displayTypes: [],
      clickableTypes: {
        user: '用户列表',
        shop: '店铺列表',
      },
      clickableTypelist: [],
      // 过滤事件指标
      filterPropsData: [],
      eventList: [],
    }
  },
  computed: {
    ...mapState({
      behaviorMetadata: state => state.behaviorMetadata,
      attrMetadata: state => state.attrMetadata,
      scatterMetadata: state => state.scatterMetadata,
    }),
  },
  created() {
    this.definition = _.cloneDeep(this.tempdefinition)
    this.init()
    this.initEventList()
    // 显示格式
    let typelist = [{ text: '请选择', value: null }]
    Object.keys(this.metaDataDisplayType).forEach(key => {
      typelist.push({ text: this.metaDataDisplayType[key], value: key })
    })
    this.displayTypes = typelist

    // 指标链接
    let clickablelist = [{ text: '请选择', value: null }]
    Object.keys(this.clickableTypes).forEach(key => {
      clickablelist.push({ text: this.clickableTypes[key], value: key })
    })
    this.clickableTypelist = clickablelist

    if (this.templateUsage === 'Common') {
      if (this.definition.filterProps) {
        this.filterPropsData = this.inittable(this.definition.filterProps)
      } else {
        this.filterPropsData = []
      }
    }
  },
  methods: {
    init() {
      if (!this.definition) return
      this.measureColumns = this.definition.columns.filter(x => x.usage == 'Measure')
      this.groupColumns = this.definition.columns.filter(x => x.usage == 'Group')
    },
    inittable(filterProps) {
      const _this = this
      let newprop = []
      filterProps.forEach(x => {
        let list = []
        let event = _this.eventList.find(e => x.id === e.id)
        list = list.concat(event.fixedMeasures)
        event.propertyGroups.forEach(p => {
          list = list.concat(p.properties)
        })
        let propList = x.props.map(p => {
          const fondprop = list.find(l => l.code === p)
          return {
            code: fondprop.code,
            name: fondprop.name,
          }
        })
        let item = {
          eventsCode: x.id,
          eventsName: event.name,
          propValue: '',
          propList: propList,
          propCodes: x.props,
          propOptions: list,
          isEdit: false,
          uuid: guid(),
        }
        newprop.push(item)
      })

      return newprop
    },
    addColumns(usage) {
      let column = {
        code: '',
        nameCN: '',
        nameEN: '',
        usage: usage,
        isEdit: true,
        uuid: guid(),
        clickableType: '',
      }
      this.definition.columns.push(column)
      this.init()
    },
    saveTarget(uuid) {
      var index = this.definition.columns.findIndex(x => x.uuid == uuid)
      this.$set(this.definition.columns[index], 'isEdit', !this.definition.columns[index].isEdit)
    },
    delTarget(uuid) {
      var vm = this
      var usage = vm.definition.columns.find(x => x.uuid == uuid).usage
      vm.$confirm(`即将删除${usage == 'Measure' ? '数据指标' : '数据分组'}，是否继续?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          var index = vm.definition.columns.findIndex(x => x.uuid == uuid)
          vm.definition.columns.splice(index, 1)
          vm.$message({
            type: 'success',
            message: '删除成功!',
          })
          this.init()
        })
        .catch(() => {})
    },
    addFilterProps() {
      let item = {
        eventsCode: '',
        eventsName: '',
        propValue: '',
        propList: [],
        propCodes: [],
        isEdit: true,
        uuid: guid(),
      }
      if (!this.filterPropsData) {
        this.filterPropsData = []
      }
      this.filterPropsData.push(item)
      this.init()
    },
    saveProp(uuid) {
      var index = this.filterPropsData.findIndex(x => x.uuid == uuid)
      this.$set(this.filterPropsData[index], 'isEdit', !this.filterPropsData[index].isEdit)
    },
    delProp(uuid) {
      this.$confirm(`即将删除过滤事件指标，是否继续?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          let index = this.filterPropsData.findIndex(x => x.uuid == uuid)
          this.filterPropsData.splice(index, 1)
          this.$message({
            type: 'success',
            message: '删除成功!',
          })
          this.init()
        })
        .catch(() => {})
    },
    initEventList() {
      let events = []
      this.behaviorMetadata.forEach(x => {
        events = events.concat(x.events)
      })
      this.eventList = events
    },
    changeevent(item, row) {
      let list = []
      let event = this.eventList.find(x => x.id === item)
      list = list.concat(event.fixedMeasures)
      event.propertyGroups.forEach(x => {
        list = list.concat(x.properties)
      })
      row.propOptions = list

      row.eventsName = event.name
    },
    changeprop(code, row) {
      const findprop = row.propOptions.find(x => x.code === code)
      const newitem = {
        code,
        name: findprop.name,
      }
      row.propList.push(newitem)
      row.propCodes.push(code)
      row.propValue = ''
    },
    delprop(row, idx) {
      row.propList.splice(idx, 1)
      row.propCodes.splice(idx, 1)
    },
    exportParam() {
      let param = this.measureColumns.concat(this.groupColumns)
      const findEdit = param.find(x => x.isEdit)
      if (findEdit) {
       this.$message.error('指标图表有未保存数据')
        return
      }
      return param
    },
    exportpFilterParam() {
      const findEdit = this.filterPropsData.find(x => x.isEdit)
      if (findEdit) {
       this.$message.error('指标图表有未保存数据')
        return
      }
      let filterProps = this.filterPropsData
        .map(x => {
          return {
            id: x.eventsCode,
            props: x.propCodes,
          }
        })
        .filter(x => {
          return x.id && x.props.length > 0
        })
      return filterProps || []
    },
  },
}
</script>

<style lang="scss" scoped>
.propnamebox {
  display: flex;
  flex-wrap: wrap;
  .propNameItem {
    margin-right: 10px;
    margin-top: 5px;
    margin-bottom: 5px;
    border: 1px solid #eee;
    background: #ededed;
    border-radius: 5px;
    padding: 2px 5px;
    cursor: pointer;
    position: relative;
    span {
      display: none;
      position: absolute;
      left: 0;
      top: 0;
      width: 100%;
      height: 100%;
      border-radius: 5px;
      background: #fff;
      text-align: center;
      line-height: 26px;
    }
    &:hover {
      span {
        display: block;
      }
    }
  }
  .el-select {
    margin-top: 5px;
    margin-bottom: 5px;
  }
}
</style>
