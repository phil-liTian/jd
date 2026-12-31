<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancel" :wrapperClosable="false" :destroy-on-close="true" :append-to-body="true">
    <template #header>
      <el-text class="drawer-title">{{ frommodel && frommodel.id ? '编辑自定义指标' : '添加自定义指标' }}</el-text>
    </template>
    <div ref="drawerref" class="drawer-main">
      <el-form ref="myRef" :model="frommodel" :rules="fromrules" label-width="100px" status-icon>
        <el-form-item label="指标名称" prop="name">
          <el-input v-model.trim="frommodel.name" autocomplete="off" />
        </el-form-item>
        <el-form-item label="中文描述" prop="nameZh">
          <el-input v-model.trim="frommodel.nameZh" maxlength="50" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item label="指标定义" prop="expressionBiz">
          <el-input v-model.trim="frommodel.expressionBiz" type="textarea" :rows="2" />
        </el-form-item>
        <el-form-item label="使用字段" prop="fieldsBiz">
          <el-input v-model.trim="frommodel.fieldsBiz" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item label="百分比" prop="isPercent">
          <el-radio v-model="frommodel.isPercent" :label="true">开启</el-radio>
          <el-radio v-model="frommodel.isPercent" :label="false">关闭</el-radio>
        </el-form-item>
        <el-form-item label="保留小数" prop="displayType">
          <el-select clearable v-model="frommodel.displayType">
            <el-option label="不保留" :value="0" key="0" />
            <el-option label="两位小数" :value="1" key="1" />
            <el-option label="两位小数（有值显示无值不显示）" :value="2" key="2" />
          </el-select>
        </el-form-item>
        <el-form-item label="单位(中文)" prop="unitZh">
          <el-input v-model.trim="frommodel.unitZh" maxlength="50" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item label="单位(英文)" prop="unitEn">
          <el-input v-model.trim="frommodel.unitEn" maxlength="50" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item label="显示顺序" prop="position">
          <el-input v-model.trim="frommodel.position" maxlength="5" clearable @input="correctNum" autocomplete="off" />
        </el-form-item>
        <el-form-item label="是否可见" prop="isVisible">
          <el-radio v-model="frommodel.isVisible" :label="true">是</el-radio>
          <el-radio v-model="frommodel.isVisible" :label="false">否</el-radio>
        </el-form-item>
        <el-form-item label="是否常用字段" prop="isCommon">
          <el-radio v-model="frommodel.isCommon" :label="true">是</el-radio>
          <el-radio v-model="frommodel.isCommon" :label="false">否</el-radio>
        </el-form-item>
        <el-form-item label="指标用途" prop="usages">
          <el-select clearable multiple v-model="frommodel.usages" placeholder="请选择指标用途">
            <el-option v-for="(item, index) in usagesOptions" clearable :key="index" :label="item.label" :value="item.value"> </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="备注" prop="description">
          <el-input type="textarea" :rows="2" maxlength="200" placeholder="200字以内" v-model="frommodel.description"> </el-input>
        </el-form-item>
      </el-form>
    </div>
    <div class="footbtns">
      <el-button class="cancel" round @click="cancel">取消</el-button>
      <el-button type="primary" round @click="submit()">保存</el-button>
    </div>
  </el-drawer>
</template>
<script lang="ts" setup>
import { defineComponent, reactive, ref, PropType, watch, computed, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { postEventCustomMeasure, putMeasure } from '@/api/measure'
const props = defineProps<{
  condEvent: object
  edititem: object
}>()
const emit = defineEmits(['close', 'submit'])

let drawer = ref(true)
let frommodel = reactive({
  condEvent: props.condEvent.id,
  name: '', // 指标名称
  nameZh: '', // 中文描述
  expressionBiz: '', // 指标定义
  fieldsBiz: '', // 使用字段
  isPercent: false, // 百分比
  displayType: 0, // 保留小数
  unitZh: '',
  unitEn: '',
  position: 0,
  isVisible: true,
  isCommon: true,
  description: '',
  usages: [],
})
let usagesOptions = ref([
  { label: '事件分析', value: 'Behavior' },
  { label: '分群分析', value: 'Segment' },
  { label: '分布分析', value: 'Scatter' },
])
if (props.edititem && props.edititem.id) {
  frommodel = props.edititem
}

let fromrules = reactive({
  name: [{ required: true, message: '请输入指标名称', trigger: 'blur' }],
  nameZh: [{ required: true, message: '请输入中文描述', trigger: 'blur' }],
  expressionBiz: [{ required: true, message: '请输入指标定义', trigger: 'blur' }],
  usages: [{ required: true, message: '请选择指标用途', trigger: 'blur' }],
})

let cancel = () => {
  emit('close')
}
const myRef = ref(null)
const submit = async () => {
  let from = myRef.value as any
  from.validate(async (valid: boolean) => {
    if (!valid) {
      return
    }
    if (frommodel.id && frommodel.id > 0) {
      await putMeasure(frommodel)
      await emit('submit', frommodel.id)
      ElMessage.success('编辑成功')
    } else {
      let id = await postEventCustomMeasure(frommodel)
      await emit('submit', id)
      ElMessage.success('保存成功')
    }
  })
}

let correctNum = () => {
  if (frommodel.position) {
    frommodel.position = Number(frommodel.position.toString().replace(/[^\d]/g, ''))
  }
}

onMounted(async () => {})
</script>
<style scoped lang="scss">
.drawer-main {
  .head-operat {
    display: flex;
    justify-content: space-between;
    .el-button {
      margin-bottom: 15px;
      border: 1px solid #5f99ff;
      color: #5f99ff;
    }
  }
}
</style>
