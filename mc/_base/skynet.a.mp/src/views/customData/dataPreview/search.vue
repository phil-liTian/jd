<template>
  <div class="search" v-if="showCondition">
    <div class="condition">
      <div class="label">选择项目：</div>
      <div class="label-r">
        <el-select-v2
          ref="mallref"
          v-model="showCondition.mallID"
          filterable
          :options="mallList"
          placeholder="请输入关键字"
          style="width: 240px"
          @change="changeMall">
        </el-select-v2>
      </div>
    </div>
    <div class="condition">
      <div class="label">展示指标：</div>
      <div class="label-r measurecontent">
        <span class="entity_name">{{ attrMetadata.name }}</span>
        <span>的</span>
        <el-cascader
          :key="colidx"
          ref="cascaderref"
          separator="的"
          v-model="showCondition.measures[0].code"
          popper-class="cascaderul"
          :props="setprop"
          :options="cascaderOptions">
        </el-cascader>
      </div>
    </div>
    <div class="condition">
      <div class="label">分组方式：</div>
      <group-com ref="groupref" class="groupcontent" :paramgroup="getparamgroup()" :entities="cascaderOptions" />
    </div>
    <div class="condition">
      <div class="label">分组排序：</div>
      <div class="pagingcontent">
        <div class="event-col">
          <el-input type="number" class="values" placeholder="请输入数值" v-model.number="showCondition.paging.top" :min="0" @input="checkTop"></el-input>
        </div>
        <div class="event-col">
          <el-select class="direction" v-model="showCondition.paging.direction">
            <el-option value="asc" label="升序"></el-option>
            <el-option value="desc" label="降序"></el-option>
          </el-select>
        </div>
      </div>
    </div>
    <div class="condition">
      <div class="label">筛选条件：</div>
      <filter-com ref="filterref" class="filtercontent" :paramfilter="getparamfilter()" :entities="cascaderOptions" />
    </div>
    <div class="searchbtn"><el-button type="primary" round @click="searchClick">查询</el-button></div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import _ from 'lodash'
import filterCom from './components/filter'
import groupCom from './components/groupCom'
import { postViewPreview, getViewPreview } from '@/api/dataGather'
import comJs from './components/com'

const route = useRoute()
const store = useStore()
const props = defineProps<{
  projectsList: Array<{}>
  attrMetadata: object
}>()
const emit = defineEmits(['searchClick'])

const attrMetadata: any = props.attrMetadata
let conditionTemp = ref()
// 项目
const mallList = props.projectsList.map((x: any) => {
  return {
    label: x.mallName,
    value: x.mallID,
  }
})
const mallref: any = ref(null)
const changeMall = (val: any) => {
  console.log(val)
  mallref.value.handleBlur()
}

const setprop = {
  value: 'code',
  label: 'name',
  children: 'aggregations',
}
const cascaderOptions = attrMetadata.entities

// 定义 showTemp
let showCondition: any = ref()
showCondition.value = comJs.initCondition(attrMetadata, mallList)

const getparamgroup = () => {
  let group: any = []

  return group
}
const getparamfilter = () => {
  let param = {}

  return param
}
// 排序
const checkTop = (item: any) => {
  console.log(item)
  if (item < 0) {
    showCondition.value.paging.top = 0
  }
}

const searchClick = () => {
  const param = exportparam()
  if (param) {
    emit('searchClick', param)
  }
}

const groupref: any = ref(null)
const filterref: any = ref(null)
const exportparam = () => {
  if (!showCondition.value.mallID) {
    ElMessage.error('请选择项目')
    return
  }
  const measure = showCondition.value.measures[0]
  if (!(measure && measure.code)) {
    ElMessage.error('请选择指标')
    return
  }
  const optmea = cascaderOptions.find((x: any) => x.code == measure.code[0])

  const measures = [
    {
      code: measure.code[0],
      dataType: optmea.dataType,
      aggregation: measure.code[1] || '',
    },
  ]
  const groups = groupref.value.exportparam()
  const filter = filterref.value.exportparam()
  const param = {
    mallID: showCondition.value.mallID,
    category: attrMetadata.code,
    paging: showCondition.value.paging,
    measures,
    groups,
    filter,
  }
  return param
}
</script>

<style lang="scss" scoped>
.search {
  padding-left: 40px;
  .condition {
    display: flex;
    margin-bottom: 10px;
    .label {
      width: 80px;
      line-height: 32px;
      font-weight: bold;
      color: #244159;
    }
    .label-r {
      > span {
        margin: 0 10px;
      }
    }
    .measurecontent {
      width: calc(100% - 80px);
      padding-bottom: 20px;
      border-bottom: 1px solid #e8ecf6;
    }
    .groupcontent {
      width: calc(100% - 80px);
      line-height: 32px;
      padding-bottom: 10px;
      margin-bottom: 10px;
      border-bottom: 1px solid #e8ecf6;
    }
    .filtercontent {
      width: calc(100% - 80px);
      line-height: 32px;
      margin-bottom: 10px;
      padding-bottom: 10px;
      padding-left: 24px;
      border-bottom: 1px solid #e8ecf6;
    }
    .pagingcontent {
      flex: 1;
      display: flex;
      padding-bottom: 10px;
      border-bottom: 1px solid #e8ecf6;
      > .el-input {
        max-width: 100px;
        margin-right: 10px;
      }
      > .el-select {
        max-width: 100px;
      }
      > span {
        margin-right: 15px;
        //font-size: 10px;
      }
      .event-col {
        display: flex;
        align-items: center;
        align-content: center;
        margin-right: 10px;
        margin-bottom: 10px;

        .datatimebox {
          width: 200px;
          height: 32px;
          padding: 0 10px;
          line-height: 32px;
          border-radius: 4px;
          border: 1px solid #dcdfe6;
        }

        .el-cascader {
          width: 180px;
        }
        > span {
          margin: 0 10px;
        }
        > span.percent {
          margin-right: 0;
        }
        .done,
        .direction {
          width: 100px;
        }
        .values,
        .operator {
          width: 120px;
        }
      }
    }
  }
  .entity_name {
    display: inline-block;
    border: 1px solid #d1dbe5;
    width: 240px;
    text-align: center;
    line-height: 30px;
    border-radius: 5px;
    margin-left: 0px !important;
    margin-right: 0 !important;
  }
  .searchbtn {
    margin-left: 80px;
  }
}
</style>
