<template>
  <el-form :model="formData" ref="formRef" :rules="rules" label-width="80px" :inline="false" size="small" class="cus_form">
    <div @click="closeAllPop">
      <el-form-item label="指标名称" prop="name">
        <el-input v-model="formData.name" style="width: 360px;"></el-input>
      </el-form-item>
      <el-form-item label="公式" class="cus_row" prop="customs">
        <spell-comp :customsData="formData.customs" ref="customsRef"></spell-comp>
      </el-form-item>
      <el-form-item label="备注" prop="desc">
        <el-input v-model="formData.desc" type="textarea" placeholder="100字以内"></el-input>
      </el-form-item>
    </div>
  </el-form>
</template>

<script>
// props customEventData
// {
//   formula: "25013$fixed_user_mid_distinct+25013$fixed_event_id_count/(8-25013$time$count)",
//   title: '',
//   desc: ''
// }
// 获取数据
// const res = await this.$refs['cuseventRef'].getExpression()
import { mapState } from 'vuex'
import datajs from '@/jsondatas/staticdata.js'
import comV3Js from '@/components/search/com_v3'
import spellComp from './spellComp.vue'
export default {
  props: ['customEventData'],
  components: {
    spellComp,
  },
  computed: {
    ...mapState({
      behaviorMeta: state => state.behaviorMeta,
    }),
  },
  data() {
    return {
      dataTypeIconDicts: datajs.dataTypeIconDicts,
      formData: {
        name: '',
        customs: [],
        desc: '',
      },
      rules: {
        name: [{ required: true, message: '请输入指标名称', trigger: 'blur' }],
        customs: [
          { required: true, message: '请输入指标公式', trigger: 'change' },
          {
            validator: (rule, value, callback) => {
              if (!this.formData.customs.length) {
                callback(new Error('请输入指标公式'))
              } else if (!this.checkFull()) {
                callback(new Error('指标定义不完整或不合法'))
              }
              callback()
            },
          },
        ],
      },
      propVisible: false,
      plusResult: true,
      keyupTimer: false,
    }
  },
  watch: {
    customEventData: {
      handler(val) {
        if (!val) return
        const { desc, formula, title } = val
        this.formData.name = title
        this.formData.desc = desc
        this.getCustoms(formula)
      },
      immediate: true,
    },
  },
  methods: {
    closeAllPop() {
      this.$refs['customsRef'].spellClick()
    },
    getCustoms(str) {
      if (!str) return []
      let arr = []
      const plusList = [
        { label: '+', sign: 0 },
        { label: '-', sign: 0 },
        { label: '*', sign: 0 },
        { label: '/', sign: 0 },
        { label: '(', sign: 2 },
        { label: ')', sign: 3 },
      ]
      const plus = plusList.map(m => m.label)
      plus.forEach((l, i) => {
        if (!arr.length) {
          arr = this.strToArr(str, l)
        } else {
          let _arr = []
          arr.forEach(a => {
            _arr = _arr.concat(this.strToArr(a, l))
          })
          arr = _arr
        }
      })
      arr = arr.filter(f => !!f)
      this.formData.customs = arr.map(m => {
        if (m.includes('$')) {
          return this.findCustomLabel(m)
        } else if (plus.findIndex(f => f === m) > -1) {
          return {
            desc: m,
            sign: plusList[plus.findIndex(f => f === m)].sign,
            label: m,
          }
        } else {
          return {
            desc: m,
            sign: 1,
            label: m,
          }
        }
      })
    },
    findCustomLabel(m) {
      const list = this.behaviorMeta.reduce((a, b) => a.concat(b.events), [])
      const ls = m.split('$')
      const pid = ls[0]
      const item = list.find(f => f.id == pid)
      if (!item)
        return {
          label: m,
          sign: 1,
          desc: m,
        }
      const clist = this.renderMeasure(item)
      const citem = clist.find(f => f.code === ls[1])
      if (!citem)
        return {
          label: m,
          sign: 1,
          desc: m,
        }
      if (ls.length > 2) {
        const aitem = citem.aggregations.find(f => f.code === ls[2])
        if (aitem)
          return {
            label: m,
            sign: 1,
            desc: `${citem.name} ${aitem.name}`,
            eventId: pid,
            eventName: item.name,
            measureName: `${citem.name} ${aitem.name}`,
            measureCode: `$${citem.code}$${aitem.code}`,
          }
      } else {
        return {
          label: m,
          sign: 1,
          desc: `${item.name} ${item.name}`,
          eventId: pid,
          eventName: item.name,
          measureName: citem.name,
          measureCode: `$${citem.code}`,
        }
      }
    },
    renderMeasure(events) {
      const { fixedMeasures, propertyGroups, targetMeasures } = events
      let measures = []
      if (fixedMeasures?.length) {
        measures = measures.concat(fixedMeasures)
      }
      if (targetMeasures?.length) {
        measures = measures.concat(targetMeasures)
      }
      if (propertyGroups?.length) {
        propertyGroups.forEach(f => {
          if (f.groupCode === 'event') {
            const new_properties = comV3Js.getDetailProperties(f.properties, true)
            measures = measures.concat(new_properties)
          }
          if (f.groupCode === 'entity') {
            const new_properties = comV3Js.getDetailProperties(f.properties, true)
            measures = measures.concat(new_properties)
          }
        })
      }
      return measures
    },
    strToArr(str, l) {
      let arr = []
      if (str.includes(l)) {
        let _s = str.split(l)
        if (_s.length > 1) {
          _s = _s.join(`@${l}@`)
          arr = _s.split('@')
        } else {
          arr = _s
        }
        return arr
      }
      return [str]
    },
    checkFull() {
      let flag = true,
        sign0 = false
      let b2 = 0,
        b3 = 0
      this.formData.customs.forEach((f, i) => {
        const { sign } = f
        if (sign === 2) b2 += 1
        if (sign === 3) b3 += 1
        if (sign === 0) sign0 = true
        if (i === 0) {
          if (sign === 0 || sign === 3) flag = false
        } else if (i === this.formData.customs.length - 1) {
          if (sign === 0 || sign === 2) flag = false
        } else {
          const bs = this.formData.customs[i - 1].sign
          const ns = this.formData.customs[i + 1].sign
          if (sign === 0 && (bs === 2 || bs === 0 || ns === 0 || ns === 3)) flag = false
          if (sign === 1 && (bs === 3 || bs === 1 || ns === 1 || ns === 2)) flag = false
          if (sign === 2 && (bs === 1 || bs === 3 || ns === 0 || ns === 3)) flag = false
          if (sign === 3 && (bs === 0 || bs === 2 || ns === 1 || ns === 2)) flag = false
        }
      })
      if (b2 !== b3) flag = false
      return flag && sign0
    },
    getExpression() {
      this.formData.customs = this.$refs['customsRef'].getCustoms()
      return new Promise((resolve, reject) => {
        this.$refs['formRef'].validate(val => {
          if (val) {
            resolve({
              formula: this.formData.customs.map(m => m.label).join(''),
              title: this.formData.name,
              desc: this.formData.desc,
            })
          } else {
            resolve(false)
          }
          reject()
        })
      })
    },
  },
}
</script>

<style lang="scss">
.cus_form {
  .el-form-item {
    margin-bottom: 24px;
  }
}
.rl_prop {
  padding: 2px 5px !important;
  margin-top: 5px;
}
.cus_row .el-input__inner {
  border-color: #dcdfe6 !important;
}
.row_content {
  width: 100%;
  position: relative;
  border: 1px solid #dcdfe6;
  display: flex;
  border-radius: 4px;
  .row_line {
    width: 160px;
    flex: none;
    border-right: 1px solid #dcdfe6;
    .rl_s {
      padding: 8px 5px;
    }
    .rl_list {
      height: 280px;
      overflow-y: scroll;
      margin-bottom: 10px;
    }
    .rl_list_item {
      padding: 0 10px 0 10px;
      height: 28px;
      line-height: 28px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      cursor: pointer;
      position: relative;
      user-select: none;
      .iconfont {
        font-size: 12px;
        margin-right: 3px;
        &.iconAa {
          color: #5cdbd3;
        }
        &.iconshijianzhongbiao {
          color: #44a0ff;
        }
        &.iconhashjinghao {
          color: #fa6400;
        }
      }
      ._i {
        position: absolute;
        right: 0;
        top: 7px;
        display: none;
      }
      &.hasc {
        ._i {
          display: block !important;
        }
      }
      &.hoverin,
      &:hover {
        background-color: #f4f4f4;
        ._i {
          display: block;
        }
      }
      &.no_i:hover {
        ._i {
          display: none;
        }
      }
    }
  }
  .row_text {
    flex: 1;
    display: flex;
    justify-content: space-between;
    flex-direction: column;
    .rt_head {
      height: 49px;
      flex: none;
      padding: 0 10px;
      display: flex;
      align-items: center;
      .i {
        font-size: 18px;
        display: inline-block;
        margin-right: 10px;
        cursor: pointer;
        height: 30px;
        line-height: 30px;
        width: 30px;
        text-align: center;
        &:hover {
          background-color: #f4f4f4;
        }
        &.i_1 {
          padding-top: 2px;
        }
        &.i_3 {
          padding-top: 6px;
        }
        &.i_4 {
          padding-top: 3px;
        }
        &.i_5,
        &.i_6 {
          font-size: 14px;
          padding-top: 2px;
        }
      }
    }
    .rt_body {
      flex: 1;
      padding: 4px;
      cursor: text;
      .des_val {
        display: inline-block;
        margin-right: 5px;
        .des_bg {
          background-color: #f4f4f4;
          padding: 2px;
          border-radius: 2px;
        }
      }
      .inner_input {
        border: none;
        padding: 0;
        width: 80px;
        -webkit-appearance: none;
      }
      .place_holder {
        color: #ccc;
        padding-left: 12px;
      }
    }
    .rt_bot {
      height: 49px;
      flex: none;
      line-height: 49px;
      padding: 0 10px;
      color: green;
      &.err {
        color: #f56c6c;
      }
    }
  }
}
.rl_propper {
  max-height: 220px;
  overflow-y: scroll;
  .rl_p_span {
    padding: 0 10px 0 10px;
    height: 28px;
    line-height: 28px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    cursor: pointer;
    user-select: none;
    width: 140px;
    &:hover {
      background-color: #f4f4f4;
    }
  }
}
.cus-propper {
  padding: 0px;
}
</style>
