<template>
  <div>
    <div class="groupCom">
      <div class="rowlist" v-show="groupTemp.length > 0" v-for="(item, rowidx) in groupTemp" :key="rowidx">
        <div class="index">按</div>
        <div class="rowitem">
          <div class="firstname" :key="item.rowkey">
            <el-popover placement="bottom-start" :width="530" trigger="click">
              <div class="groupDilog group-popper">
                <div class="search">
                  <el-input v-model="searchWords" placeholder="请输入内容" @input="filtKeyup"></el-input>
                </div>
                <div class="fields">
                  <div class="groupitem">
                    <div class="group">
                      <ul>
                        <li v-for="(groupitem, index) in showData" :key="index" @click="checkgroup(groupitem, rowidx)">
                          {{ groupitem.name }}
                        </li>
                      </ul>
                    </div>
                  </div>
                </div>
              </div>
              <template #reference>
                <el-button class="groupshowname">
                  {{ item.showname }}<el-icon class="el-icon--right"><CaretBottom /></el-icon>
                </el-button>
              </template>
            </el-popover>
          </div>
        </div>
        <span class="lookupbtn">分组</span>
        <el-icon size="24" @click="delgroup(rowidx)"><Close /></el-icon>
      </div>
    </div>
    <el-button class="addbtn" type="text" @click="addGroupRow"> <i class="plusicon">+</i>添加分组 </el-button>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import _ from 'lodash'
import comJs from './com'
import groupPopper from './groupPopper'

const props = defineProps<{
  paramgroup: Array<{}>
  entities: Array<{}>
}>()

const groupData = props.entities
const showData = [...groupData]
const initGroup = (groups: any) => {
  let arr: any = []
  groups.map((x: any) => {})
  return arr
}
let groupTemp = ref()
groupTemp.value = initGroup(props.paramgroup)

const addGroupRow = () => {
  const checkGroup = groupTemp.value.map((x: any) => x.code)
  const elsegroupData = groupData.filter((x: any) => !checkGroup.includes(x.code))
  const first: any = elsegroupData[0]
  const list = {
    code: first && first.code,
    showname: first && first.name,
    dataType: first && first.dataType,
    visible: false,
    rowkey: 0,
  }
  groupTemp.value.push(list)
}
const delgroup = (rowidx: number) => {
  groupTemp.value.splice(rowidx, 1)
}

let searchWords = ref('')
const filtKeyup = () => {
  showData.splice(0)
  if (searchWords.value) {
    let val = searchWords.value.toLowerCase()
    showData.push(...groupData.filter((x: any) => x.name.toLowerCase().includes(val)))
  } else {
    showData.push(...groupData)
  }
}
const checkgroup = (item: any, rowidx: number) => {
  let curitem = groupTemp.value[rowidx]
  curitem.code = item.code
  curitem.dataType = item.dataType
  curitem.showname = item.name
  curitem.rowkey++
  curitem.visible = false
}

const exportparam = () => {
  const param = groupTemp.value.map((x: any) => {
    return {
      code: x.code,
      preset: 'raw_value',
      dataType: x.dataType,
    }
  })
  return param
}
defineExpose({ exportparam })
</script>

<style lang="scss">
@import './groupCom.scss';

.intervalType {
  .el-radio {
    display: inline-block !important;
  }
}
</style>

<style lang="scss">
@import './group-popper.scss';
</style>
