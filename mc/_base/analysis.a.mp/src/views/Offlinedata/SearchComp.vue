<template>
  <div class="search">
    <div class="condition">
      <div class="label">基础信息：</div>
      <ul v-if="basicinfors">
        <li>
          <label> <i class="red-icon">*</i>选择模板： </label>
          <div class="label-r">
            <el-select size="small" v-model="curTempVal" :disabled="propParam && propParam.code ? true : false" placeholder="请选择" @change="changeTemp">
              <el-option v-for="option in tempList" :key="option.id" :label="option.name" :value="option.id"></el-option>
            </el-select>
            <div class="tips">{{ curTemp.content }}</div>
          </div>
        </li>
        <li>
          <label> <i class="red-icon">*</i>报表名称： </label>
          <el-input size="small" v-model="basicinfors.nameCN" @input="onNameChanged" />
        </li>
      </ul>
    </div>
    <div class="condition tempRule" v-if="ruleList" :key="rulekey">
      <div class="label">模板规则：</div>
      <div class="temps">
        <component
          :is="temp.type + 'Temp'"
          :ref="'tempref' + i"
          v-for="(temp, i) in ruleList"
          :tempitem="temp"
          :alltemp="ruleList"
          @temp-change="item => tempchange(item, i)"
          :key="i"
          class="temp"
        ></component>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

import templateJS from '@/views/Template/templatejs.js'
import {
  EventTemp,
  GroupTemp,
  FilterTemp,
  TimePickerTemp,
  NumberPickerTemp,
  WindowTemp,
  FunnelTemp,
  ScatterTemp,
  PathTemp,
  AssociationTemp,
} from '@/components/templates'

//渲染组件的数据包含模板设置和search参数
export default {
  props: ['tempopts', 'basicinfors', 'propParam'],
  data() {
    return {
      tempList: null,
      curTemp: null,
      curTempVal: '',
      ruleList: null,
      rulekey: 0,
      searchParam: null,
      copybehaviorMeta: '',
    }
  },
  components: { EventTemp, GroupTemp, FilterTemp, TimePickerTemp, NumberPickerTemp, WindowTemp, FunnelTemp, ScatterTemp, PathTemp, AssociationTemp },
  computed: {
    ...mapState({
      originTempBehaviorMeta: state => state.originTempBehaviorMeta,
      tempBehaviorMeta: state => state.tempBehaviorMeta,
      operator: state => state.operator,
    }),
  },
  created() {
    this.copybehaviorMeta = [...this.originTempBehaviorMeta]
    this.$store.commit('setTempBehaviorMeta', this.copybehaviorMeta)
    this.searchParam = JSON.parse(JSON.stringify(this.propParam))
    this.tempList = this.tempopts.tempList
    this.curTemp = this.tempopts.curTemp
    this.curTempVal = this.curTemp.id
    this.definition = this.curTemp.definition
    this.init()
  },
  methods: {
    // 判断是否有请求参数，没有则根据模板数据渲染，有则重组设置数组渲染
    init() {
      this.ruleList = this.curTemp.definition.components.map(async (x, i) => {
        if (x.type == 'Group' || x.type == 'Filter') {
          let eventCode = x.settings.eventCode.map(f => {
            if (f.id) {
              return f.id
            } else {
              return f
            }
          })
          if (Array.isArray(eventCode[0])) {
            eventCode = eventCode[0]
          }
          x.settings.eventCode = eventCode
        }

        if (this.searchParam) {
          x.tempparam = this.searchParam.components.find(comp => {
            return comp.code == x.code
          })
        } else {
          x.tempparam = await templateJS.setToParam(x, this.tempBehaviorMeta, this.operator)
        }
        return x
      })
    },
    changeTemp(item) {
      this.$emit('changetempid', item)
    },
    onNameChanged() {
      this.$emit('onNameChanged', this.basicinfors)
    },
    tempchange(item, idx) {
      const _this = this
      // if (!this.searchParam) {
      //   this.searchParam = this.getparams()
      // }
      this.searchParam = this.getparams()

      //事件名称改变 修改分组过滤的引用事件id 指定事件不用修改
      if (this.searchParam) {
        let comp = this.searchParam.components[idx]
        comp = { ...item, code: comp.code, type: comp.type }
        this.searchParam.components[idx] = comp
        this.ruleList = this.curTemp.definition.components.map((x, i) => {
          if (x.type == 'Group' || x.type == 'Filter') {
            //事件组件
            if (x.settings.choiceEvent == 'event') {
              x.tempparam = _this.searchParam.components[i]
            } else {
              x.tempparam = _this.searchParam.components[i]
            }
          } else {
            x.tempparam = _this.searchParam.components[i]
          }
          return x
        })
      }
      this.rulekey++
    },
    //组件修改，
    tempupdata() {},
    getparams() {
      let _this = this
      let params = {
        code: this.curTemp.code,
        usage: this.curTemp.usage,
        components: [],
      }
      //点击查询 调用每个组件内容的方法导出参数 拼接查询参数
      this.curTemp.definition.components.forEach((x, i) => {
        let exportParam = _this.$refs['tempref' + i][0].exportParam()
        let getparam = {
          ...exportParam,
          code: x.code,
          type: x.type,
        }
        params.components.push(getparam)
      })
      return params
    },
    searchRequest(init) {
      let exportSearch = {
        params: this.getparams(),
        init: init,
      }
      this.$emit('changeres', exportSearch)
    },
  },
}
</script>

<style lang="scss" scoped>
.search {
  .condition {
    display: flex;
    margin-top: 15px;
    line-height: 32px;
    > .label {
      flex-shrink: 0;
      width: 110px;
      height: 32px;
      line-height: 32px;
      font-weight: bold;
      text-align: right;
      margin-right: 25px;
      font-size: 14px;
    }
    ul {
      flex: 1;
      li {
        margin-bottom: 10px;
        display: flex;
        > label {
          width: 100px;
          line-height: 32px;
          font-size: 14px;
          position: relative;
          word-break: keep-all;
          i {
            font-weight: normal;
            position: absolute;
            top: 0;
            left: -10px;
            line-height: 38px;
            color: red;
            font-size: 20px;
            list-style: none;
            font-style: normal;
          }
        }
        .label-r {
          > .el-select {
            width: 300px;
          }
          .tips {
            font-size: 14px;
            margin-top: 8px;
            line-height: 20px;
            margin-bottom: 8px;
            color: #adb5bd;
          }
        }
        > .el-input {
          width: 300px;
        }
      }
    }
  }
  .tempRule {
    padding: 5px 0 20px;
    .temps {
      flex: 1;
      .temp {
        border-bottom: 1px solid #e8ecf6;
        margin-bottom: 10px;
        padding-bottom: 10px;
        &:last-of-type {
          border-bottom: none;
          padding-bottom: 0;
          margin-bottom: 0;
        }
      }
    }
  }
  .searchbtn {
    margin-top: 15px;
    margin-bottom: 10px;
    .el-button {
      width: 64px;
      margin-left: 135px;
      border-radius: 20px;
    }
  }
}
</style>

<style lang="scss">
.tempRule {
  .temps {
    .temp {
      .role {
        display: flex;
        line-height: 32px;
        > label {
          line-height: 32px;
          font-size: 14px;
          width: 100px;
        }
        .role-con {
          flex: 1;
          .filter {
            margin-left: 24px;
          }
        }
      }
    }
  }
}
</style>
