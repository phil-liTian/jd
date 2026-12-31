<template>
  <div class="pageitem">
    <el-drawer :title="title" v-model="drawer" direction="rtl" @close="cancel" :append-to-body="true" :destroy-on-close="true">
      <div ref="drawerref" class="drawer-main">
        <el-form ref="myRef" :model="frommodel" :rules="fromrules" label-width="100px" status-icon>
          <el-form-item label=" ID" prop="bizdbfield" v-if="frommodel.bizdbfield">
            <el-input v-model.trim="frommodel.bizdbfield" disabled autocomplete="off" />
          </el-form-item>
          <el-form-item label="表达式" prop="field">
            <el-input v-model="frommodel.field" maxlength="200" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="fields_biz" prop="expressionfieldsbiz">
            <el-input v-model="frommodel.expressionfieldsbiz" maxlength="200" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="字段类型" prop="dataType">
            <el-select v-model="frommodel.dataType" clearable placeholder="请选择字段类型">
              <el-option v-for="(item, index) in typesList.filter((x) => x.usein.includes('baseType'))" :key="index" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
          <el-form-item label="API映射字段" prop="dbfield">
            <el-select v-model="frommodel.fieldId" popper-class="dbfield-popper" clearable filterable placeholder="请选择映射字段">
              <el-option v-for="(item, index) in dbfields" :key="index" :disabled="item.disabled" :label="item.field" :value="item.id">
                <div style="display: flex">
                  <DataTypeIcon :type="item.type"></DataTypeIcon>
                  <span>{{ item.id }}.</span>
                  <span v-if="item.field" style="width: 300px; display: inline-block; white-space: break-spaces">
                    {{ item.field }}
                  </span>
                </div>
              </el-option>
            </el-select>
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns">
        <el-button class="cancel" round @click="cancel()">取消</el-button>
        <el-button type="primary" round @click="submit()">保存</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts">
import { BizdbExpressionfield, EventdbField as SelectItem } from '../class'
import dataType from '@/scripts/dataType'
import { defineComponent, reactive, ref, PropType, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import DataTypeIcon from './../dataTypeIcon.vue'
import { insertBizdbfieldWithExpression, updateBizdbfieldExpression, getEventdbfields } from '@/api/eventfield'
export default defineComponent({
  name: 'BaseEventFieldExpression',
  components: { DataTypeIcon },
  props: {
    edit: {
      type: Boolean,
    },
    baseEvent: {
      type: Number,
      required: true,
    },
    condEvent: {
      type: Number,
      required: false,
    },
    condField: {
      type: Number,
      required: true,
    },
    expression: {
      type: Object as PropType<BizdbExpressionfield>,
    },
  },
  setup(props, context) {
    let frommodel = reactive<BizdbExpressionfield>({
      field: '',
      expressionfieldsbiz: '',
    })
    let drawer = ref<boolean>(true)
    let title = ref(props.edit ? '编辑表达式' : '添加表达式')
    let myRef = ref(null)
    let typesList = ref([{}])
    let dbfields = reactive([]) as SelectItem[]
    typesList.value = dataType.typesList
    let fromrules = reactive({
      field: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入表达式')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      dataType: [{ required: true, message: '请选择字段类型', trigger: 'change' }],
    })

    let cancel = () => {
      drawer.value = false
      context.emit('close')
    }

    let submit = () => {
      let from = myRef.value as any
      from.validate(async (valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        if (frommodel.bizdbfield) {
          let param = {
            bizdbfield: frommodel.bizdbfield,
            dbfield: frommodel.fieldId,
            expression: frommodel.field,
            expressiontype: frommodel.dataType,
            expressionfieldsbiz: frommodel.expressionfieldsbiz,
          }
          await updateBizdbfieldExpression(param)
        } else {
          let param = {
            dbfield: frommodel.fieldId,
            baseEvent: props.baseEvent,
            condEvent: props.condEvent,
            condField: props.condField,
            expression: frommodel.field,
            expressiontype: frommodel.dataType,
            expressionfieldsbiz: frommodel.expressionfieldsbiz,
          }
          await insertBizdbfieldWithExpression(param)
        }
        ElMessage.success('保存成功')
        drawer.value = false
        context.emit('refreshRow', props.condField)
        context.emit('close')
      })
    }

    let getdbfields = async () => {
      let res = (await getEventdbfields(props.baseEvent, props.condEvent)) as SelectItem[]
      dbfields.push(...res)
    }

    onMounted(() => {
      if (props.expression) {
        Object.assign(frommodel, props.expression)
        if (frommodel.fieldId == 0) {
          frommodel.fieldId = undefined
        }
      }
      getdbfields()
    })

    return {
      frommodel,
      typesList,
      drawer,
      myRef,
      title,
      fromrules,
      submit,
      cancel,
      dbfields,
    }
  },
})
</script>

<style lang="scss">
.dbfield-popper {
  .el-select-dropdown__wrap {
    .el-select-dropdown__item {
      height: auto;
    }
  }
}
</style>
