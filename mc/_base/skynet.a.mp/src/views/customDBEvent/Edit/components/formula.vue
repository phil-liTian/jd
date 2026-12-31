<template>
  <el-dialog class="formuladialog" v-model="visible" title="字段编辑" :append-to-body="true" @close="cancel">
    <div class="formula">
      <div class="formula-item formula-l">
        <h3>全部函数</h3>
        <div class="funclist">
          <div class="func-item" v-for="item in funcOpts" :key="item.code" @click="clickfunc(item)">
            {{ item.name }}
          </div>
        </div>
      </div>
      <div class="formula-item formula-m">
        <h3>数据表名</h3>
        <div class="mlist">
          <div class="mlist-item" @click="clickfield('custom')">自定义字段</div>
          <div class="mlist-item" v-for="item in showdata" :key="item.alias" @click="clickfield(item)">
            {{ item.name }}
          </div>
        </div>
      </div>
      <div class="formula-item formula-r">
        <el-form ref="ruleFormRef" :model="fieldInfo" :rules="rules">
          <el-form-item>
            <label>字段名称：</label>
            <el-form-item class="fielditem-l" prop="alias">
              <el-input v-model.trim="fieldInfo.alias" />
            </el-form-item>
            <el-form-item class="fielditem-r" prop="dataType">
              <el-select v-model="fieldInfo.dataType" placeholder="请选择">
                <el-option v-for="item in fieldTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </el-form-item>
          </el-form-item>
          <el-form-item prop="name">
            <label><i>*</i>中文描述：</label>
            <el-input v-model="fieldInfo.name" />
          </el-form-item>
          <el-form-item prop="expr">
            <label><i>*</i>字段定义：</label>
            <mirrortest class="form-item-mirror" ref="mirrorref" :mirrorval="mirrorval" />
          </el-form-item>
        </el-form>
      </div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="cancel">取 消</el-button>
        <el-button type="primary" @click="save(ruleFormRef)"> 保 存 </el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog v-model="customVisible" title="自定义字段" :append-to-body="true" width="500">
    <el-input v-model.trim="customVal" />
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="customVisible = false">取 消</el-button>
        <el-button type="primary" @click="submitCustom"> 确 定 </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import _ from 'lodash'
import type { FormInstance, FormRules } from 'element-plus'
import mirrortest from './mirrortest.vue'
import { funcOpts, fieldTypeOptions } from '@/views/customDBEvent/Edit/antvdata'
import componentJS from './common'

const props = defineProps<{
  formulaopts: object
  propdata: {} // 字段信息
  fieldsdata?: Array<{}> // 表字段数据
  visible: boolean
}>()
const emit = defineEmits(['cancel', 'submitField'])
let visible = ref(props.visible)

// 初始数据
let showdata: any = ref([])
let fieldInfo: any = ref({
  alias: '',
  dataType: '',
  name: '',
  expr: '',
})
let mirrorval: any = ref('')
let mirrorref: any = ref(null)
showdata.value = props.fieldsdata || []
if (props.propdata && (props.propdata.alias || props.propdata.expr)) {
  fieldInfo.value = componentJS.transInfo(_.cloneDeep(props.propdata))
  setTimeout(() => {
    mirrorref.value.changeMirrorVal(fieldInfo.value, 'init')
  }, 50)
}

const clickfunc = (item: any) => {
  mirrorref.value.changeMirrorVal(item, 'func')
}
const clickfield = (item: any) => {
  if (item === 'custom') {
    customVisible.value = true
  } else {
    const isMirrorFocus = mirrorref.value.isMirrorFocus()
    if (!isMirrorFocus) {
      fieldInfo.value.alias = item.alias
      fieldInfo.value.name = item.name
      fieldInfo.value.dataType = item.dataType
    }
    mirrorref.value.changeMirrorVal(item, 'alias')
  }
}
let customVisible = ref(false)
let customVal = ref('')
const submitCustom = () => {
  customVisible.value = false
  const item = {
    name: customVal.value,
  }
  mirrorref.value.changeMirrorVal(item, 'alias')
}

// form
const ruleFormRef = ref<FormInstance>()
const rules = reactive<FormRules>({
  //alias: [{ required: true, message: '字段名称不能为空', trigger: 'red' }],
  dataType: [{ required: true, message: '字段类型不能为空', trigger: 'red' }],
  name: [{ required: true, message: '中文描述不能为空', trigger: 'red' }],
  expr: [{ required: true, message: '字段定义不能为空', trigger: 'red' }],
})

const cancel = () => {
  visible.value = false
  emit('cancel')
}

const save = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  const mirrorvalue = mirrorref.value.exportParam()
  fieldInfo.value.expr = mirrorvalue
  await formEl.validate((valid, fields) => {
    if (valid) {
      let newexpr = mirrorvalue
      showdata.value.forEach((x: any) => {
        if (newexpr.includes(`[[${x.name}]]`)) {
          const regkey = `\\[\\[${x.name}\\]\\]`
          newexpr = newexpr.replace(new RegExp(regkey, 'g'), `$_$[[${x.cellid}.${x.alias}]]$_$`)
        }
      })
      fieldInfo.value.expr = newexpr
      fieldInfo.value.showname = componentJS.getshowname(fieldInfo.value)
      const emitobj = {
        formulaopts: props.formulaopts,
        formulaValue: fieldInfo.value,
      }
      visible.value = false
      emit('submitField', emitobj)
    } else {
      console.log('error submit!', fields)
    }
  })
}
</script>

<style lang="scss" scoped>
.formula {
  display: flex;
  h3 {
    line-height: 40px;
  }
}
.formula-item {
  padding: 0 15px;
}
.formula-l {
  flex-shrink: 0;
  width: 150px;
  .func-item {
    line-height: 28px;
    cursor: pointer;
    &:hover {
      color: #5f99ff;
    }
  }
}
.formula-m {
  flex-shrink: 0;
  width: 200px;
  border-left: 1px solid #dfe3e8;
  border-right: 1px solid #dfe3e8;
  .mlist-item {
    line-height: 24px;
    cursor: pointer;
    &:hover {
      color: #5f99ff;
    }
  }
}
.formula-r {
  flex-shrink: 0;
  flex: 1;
  width: calc(100% - 350px);
  :deep(.el-form) {
    .el-form-item__content {
      > label {
        display: block;
        width: 100%;
        i {
          color: red;
          margin-right: 3px;
        }
      }
    }
    .fielditem-l {
      width: calc(100% - 150px);
    }
    .fielditem-r {
      width: 150px;
    }
    .form-item-mirror {
      width: 100%;
    }
    .el-form-item {
      .el-select {
        margin-left: 10px;
      }
    }
  }
}
.addbtn {
  font-size: 14px;
  margin-bottom: 5px;
  margin-left: -24px;
  @include high_color1($highcolor-cheng);
}
</style>
<style lang="scss">
.formuladialog {
  .el-dialog__body {
    border-top: 1px solid #dfe3e8;
    border-bottom: 1px solid #dfe3e8;
    padding-top: 0;
    padding-bottom: 0;
  }
}
</style>
