<template>
  <div class="pageitem">
    <el-drawer :title="title" v-model="drawer" direction="rtl" @close="drawer = false" :destroy-on-close="true" :append-to-body="true">
      <div ref="drawerref" class="drawer-main">
        <el-form ref="myRef" :model="frommodel" :rules="fromrules" label-width="110px" status-icon>
          <el-form-item label="字段ID" prop="id">
            <el-input disabled v-model="frommodel.id" autocomplete="off" />
          </el-form-item>
          <el-form-item label="字段名称" prop="apiField">
            <el-select v-model="frommodel.apiField" filterable style="width: 100%" clearable placeholder="请选择字段" @change="onApiFieldChange">
              <el-option
                :disabled="item.disabled == true"
                v-for="item in fields"
                :key="item.id"
                :label="`${item.id}.${item.field} (${item.nameZh})`"
                :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="中文描述" prop="nameZh">
            <el-input v-model.trim="frommodel.nameZh" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="字段类型" prop="dataType">
            <el-input disabled v-model="frommodel.dataType" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="显示顺序" prop="position">
            <el-input v-model.trim="frommodel.position" maxlength="5" clearable @input="correctNum" autocomplete="off" />
          </el-form-item>
          <el-form-item label="是否必填" prop="needCheck">
            <el-radio v-model="frommodel.needCheck" :label="true">是</el-radio>
            <el-radio v-model="frommodel.needCheck" :label="false">否</el-radio>
          </el-form-item>
          <el-form-item label="是否可见" prop="isVisible">
            <el-radio v-model="frommodel.isVisible" :label="true">是</el-radio>
            <el-radio v-model="frommodel.isVisible" :label="false">否</el-radio>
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
import { Apibizfield, Eventapifield } from '../class'
import dataType from '@/scripts/dataType'
import { ElMessage } from 'element-plus'
import { defineComponent, reactive, ref, PropType, onMounted } from 'vue'
import { getEventapifields, updateApibizfield } from '@/api/eventfield'
export default defineComponent({
  name: 'APIEventField',
  props: {
    field: {
      type: Object as PropType<Apibizfield>,
      required: true,
    },
    validadteDesc: {
      type: Function as PropType<(id: number, nameZh: string) => boolean>,
      required: true,
    },
  },
  setup(props, context) {
    let frommodel = reactive<Apibizfield>({
      id: 0,
      apiEvent: 0,
      apiField: 0,
      type: 0,
      nameZh: '',
      nameEn: '',
      disabled: false,
      field: '',
      position: 0,
      isVisible: false,
      needCheck: false,
      dataType: '',
    })
    let fields: Eventapifield[] = reactive([])
    let drawer = ref<boolean>(true)
    let title = ref('编辑基础事件属性(API)')
    let myRef = ref(null)
    let originId = ref(props.field.apiField)
    let fromrules = reactive({
      apiField: [{ required: true, message: '请选择字段', trigger: 'change' }],
      nameZh: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入中文描述')
              return
            }
            if (!props.validadteDesc(frommodel.id, value)) {
              callback('中文描述已存在')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
        { required: true, message: '请输入中文描述', trigger: 'change' },
      ],
      dataType: [{ required: true, message: '请选择字段类型', trigger: 'change' }],
    })

    let submit = async () => {
      let from = myRef.value as any
      from.validate(async (valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        frommodel.position = frommodel.position || 0
        await updateApibizfield(frommodel)
        ElMessage.success('保存成功')
        drawer.value = false
        context.emit('batchRefreshRowWhenapifieldChange', originId.value)
      })
    }

    let getApiFields = async () => {
      let res = (await getEventapifields(props.field.apiEvent)) as Apibizfield[]
      fields.splice(0)
      fields.push(...res)
      let matched = fields.find((x) => x.id == frommodel.apiField) as Apibizfield
      if (matched) {
        matched.disabled = false
      }
    }

    let onApiFieldChange = async (id: number) => {
      if (id > 0) {
        let item = fields.find((x) => x.id == id) as Eventapifield
        frommodel.nameZh = item.nameZh
        let dataTypes_color = dataType.dataTypes_color.find((x) => x.id == item.type) || dataType.dataTypes_color.find((x) => x.id == 1)
        if (dataTypes_color) {
          frommodel.dataType = dataTypes_color.name
        }
      } else {
        frommodel.nameZh = ''
        frommodel.dataType = ''
      }
    }

    let correctNum = () => {
      if (frommodel.position) {
        frommodel.position = frommodel.position.toString().replace(/[^\d]/g, '')
      }
    }

    onMounted(() => {
      getApiFields()
      Object.assign(frommodel, props.field)
      frommodel.dataType = dataType.dataTypes_color[frommodel.type].name
    })

    return {
      frommodel,
      drawer,
      fields,
      myRef,
      title,
      fromrules,
      submit,
      onApiFieldChange,
      correctNum,
    }
  },
})
</script>
