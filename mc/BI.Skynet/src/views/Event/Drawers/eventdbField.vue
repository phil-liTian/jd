<template>
  <div class="pageitem">
    <el-drawer
      title="编辑基础事件属性(DB)"
      v-model="drawer"
      direction="rtl"
      @close="drawer = false"
      :wrapperClosable="false"
      :destroy-on-close="true"
      :append-to-body="true">
      <div ref="drawerref" class="drawer-main">
        <el-form ref="myRef" :model="frommodel" :rules="fromrules" status-icon label-width="100px">
          <el-form-item label="字段ID" prop="id">
            <el-input disabled v-model="frommodel.id" autocomplete="off" />
          </el-form-item>
          <el-form-item label="字段名称" prop="field">
            <el-input v-model="frommodel.field" @input="correctField" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="字段类型" prop="type">
            <el-select v-model="frommodel.type" style="width: 100%" clearable placeholder="请选择">
              <el-option v-for="(item, index) in typesList.filter((x) => x.usein.includes('baseType'))" :key="index" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否分区字段" prop="isPartition">
            <el-radio v-model="frommodel.isPartition" :label="true">是</el-radio>
            <el-radio v-model="frommodel.isPartition" :label="false">否</el-radio>
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns">
        <el-button class="cancel" round @click="drawer = false">取消</el-button>
        <el-button type="primary" round @click="submit()">保存</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts">
import { EventdbField } from '../class'
import dataType from '@/scripts/dataType'
import { ElMessage } from 'element-plus'
import { defineComponent, reactive, ref, PropType, onMounted } from 'vue'
import { validateUpdateEventdbfield, updateEventdbfield } from '@/api/eventfield'
export default defineComponent({
  name: 'EventdbField',
  props: {
    field: {
      type: Object as PropType<EventdbField>,
      required: true,
    },
  },
  setup(props, context) {
    let frommodel = reactive<EventdbField>(props.field)
    let drawer = ref<boolean>(true)
    let myRef = ref(null)
    let typesList = ref([{}])
    typesList.value = dataType.typesList
    let fromrules = reactive({
      field: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入字段名称')
              return
            }
            let res = await validateUpdateEventdbfield(frommodel)
            if (res == false) {
              callback('字段名称已存在！')
            } else {
              callback()
            }
          },
          required: true,
          trigger: 'blur',
        },
      ],
      type: [{ required: true, message: '请选择字段类型', trigger: 'change' }],
    })

    let submit = () => {
      let from = myRef.value as any
      from.validate(async (valid: boolean) => {
        if (!valid) {
          return
        }
        await updateEventdbfield(frommodel)
        ElMessage.success('保存成功')
        drawer.value = false
        context.emit('batchRefreshRowWhendbfieldChange', props.field.id)
      })
    }

    let correctField = () => {
      if (frommodel.field) {
        frommodel.field = frommodel.field.replace(/[\u4e00-\u9fa5]/g, '')
      }
    }

    onMounted(() => {})

    return {
      frommodel,
      typesList,
      drawer,
      myRef,
      fromrules,
      submit,
      correctField,
    }
  },
})
</script>
