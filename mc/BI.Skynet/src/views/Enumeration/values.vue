<template>
  <div ref="drawerref" class="drawer-main enum">
    <div class="enum_from" :style="drawerMaxHeight">
      <el-form ref="myRef" :model="frommodel" :rules="enumfromrules" label-width="90px" status-icon>
        <el-form-item label="ID" prop="id" v-if="frommodel.id">
          <el-input disabled v-model="frommodel.id" autocomplete="off" />
        </el-form-item>
        <el-form-item label="枚举类型" prop="code">
          <el-input disabled v-model="frommodel.code" autocomplete="off" />
        </el-form-item>
        <template v-for="(item, index) in frommodel.values.filter((x) => !x.isDelete)" :key="item.codekey + index">
          <div class="displayflex">
            <el-form-item :label="'枚举' + (index + 1)" class="val_code" :prop="item.codekey">
              <el-input v-model="item[item.codekey]" :disabled="item.enumId" maxlength="100" clearable autocomplete="off" />
            </el-form-item>
            <el-form-item label-width="10px" class="val_name" :prop="item.namekey">
              <el-input v-model="item[item.namekey]" maxlength="50" clearable autocomplete="off" />
            </el-form-item>
            <el-icon class="del_icon"><Close v-if="index > 0 && $commJS._point('enum_manage')" @click="del(item.codekey)" /></el-icon>
          </div>
        </template>
      </el-form>
    </div>
    <el-button v-if="$commJS._point('enum_manage')" class="addbtn" :disabled="addDisable" type="text" @click="add">+新增枚举值</el-button>
  </div>
  <div v-if="$commJS._point('enum_manage')" class="footbtns">
    <el-button class="cancel" round @click="cancel">取消</el-button>
    <el-button type="primary" round @click="submit('enumvalues')">保存</el-button>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getEnumValues, validateEnumValue, batchDeleteValue, batchUpdateValue, batchInsertValue } from '@/api/eventfield'
export default defineComponent({
  name: 'EnumValues',
  props: {
    enumId: {
      type: Number,
      required: true,
    },
    enumCode: {
      type: String,
      required: true,
    },
  },
  setup(props, context) {
    let frommodel = reactive({
      id: props.enumId,
      code: props.enumCode,
      values: [{ id: '', code: '', name: '', isDelete: 0 }],
    })
    let originData = reactive({ values: [] })
    let drawerMaxHeight = ref('')
    const myRef = ref(null)
    const drawerref = ref(null)
    const defaultValue = { id: '', code: '', name: '', isDelete: 0 }
    const addDisable = computed(() => {
      return frommodel.values
        .filter((x) => !x.isDelete)
        .some((x: any) => {
          let codefield = x.codekey
          let namefield = x.namekey
          return !x[codefield] || x[codefield].trim().length == 0 || !x[namefield] || x[namefield].trim().length == 0
        })
    })

    const enumfromrules = reactive({
      code_1: [{ required: true, message: '请输入活动名称', trigger: 'blur' }],
    })

    const codeRuleFunc = (codekey: string) => {
      return [
        {
          validator: async (rule: any, value: any, callback: any) => {
            let item = frommodel.values.find((y: any) => y.codekey == codekey) as any
            let code = item[codekey]
            if (item.id) {
              let origin = originData.values.find((y: any) => y.id == item.id) as any
              if (origin && origin.code == code) {
                callback()
                return
              }
            }
            if (!code) {
              callback('请输入枚举值')
              return
            }
            let pattern = /^[\/\\_.-\dA-Za-z]+$/
            if (!pattern.test(code)) {
              callback('不支持中文和特殊字符')
              return
            }
            if (frommodel.values.filter((y: any) => !y.isDelete && (y[y.codekey] == code || y.code == code)).length > 1) {
              callback('枚举值已存在！')
              return
            }
            if (frommodel.values.find((y: any) => y.isDelete && y.code == code)) {
              callback()
              return
            }
            let validateModel = { id: item.id, code: code, enumId: props.enumId }
            const res = (await validateEnumValue(validateModel)) as any
            if (res == false) {
              callback('枚举值已存在！')
            } else {
              callback()
            }
          },
          required: true,
          trigger: 'blur',
        },
      ]
    }

    const nameRuleFunc = (namekey: string) => {
      return [
        {
          validator: async (rule: any, value: any, callback: any) => {
            let item = frommodel.values.find((y: any) => y.namekey == namekey) as any
            let name = item[namekey]
            if (!name || name.trim().length == 0) {
              callback('请输入枚举值中文描述')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ]
    }

    const getDetail = async () => {
      let res = (await getEnumValues(props.enumId)) as any
      let data = {
        id: props.enumId,
        code: props.enumCode,
        values: res,
      }
      data.values.forEach((x: any, i: number) => {
        x.code = x.code.replace(props.enumCode + '_', '')
      })
      Object.assign(originData, reactive(JSON.parse(JSON.stringify(data))))

      data.values.forEach((x: any, i: number) => {
        x['code_' + i] = x.code
        x['name_' + i] = x.name
        x['codekey'] = 'code_' + i
        x['namekey'] = 'name_' + i
      })
      Object.assign(frommodel, data)
      data.values.forEach((x: any) => {
        let rule = {} as any
        let codekey = x.codekey
        let namekey = x.namekey
        rule[codekey] = codeRuleFunc(codekey)
        rule[namekey] = nameRuleFunc(namekey)
        Object.assign(enumfromrules, rule)
      })
    }

    const cancel = () => {
      context.emit('close')
    }

    const ok = async () => {
      let updatevalues = [] as any
      let newvalues = [] as any
      let deletevalues = [] as any
      let prefix = props.enumCode + '_'
      frommodel.values.forEach((item: any) => {
        if (item.isDelete) {
          item.id && deletevalues.push(item.id)
        } else {
          if (!item.id) {
            let obj = { enumId: props.enumId, code: prefix + item[item.codekey], name: item[item.namekey] }
            newvalues.push(obj)
          } else {
            if (originData.values.find((y: any) => y.id == item.id && (y.code != item[item.codekey] || y.name != item[item.namekey]))) {
              let obj = {
                enumId: props.enumId,
                id: item.id,
                code: prefix + item[item.codekey],
                name: item[item.namekey],
              }
              updatevalues.push(obj)
            }
          }
        }
      })
      if (deletevalues.length > 0) {
        await batchDeleteValue({ values: deletevalues })
      }
      if (updatevalues.length > 0) {
        await batchUpdateValue(updatevalues)
      }
      if (newvalues.length > 0) {
        await batchInsertValue(newvalues)
      }
      ElMessage.success('保存成功！')
      context.emit('close')
    }

    const submit = () => {
      let from = myRef.value as any
      from.validate((valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        ok()
      })
    }

    const add = () => {
      let len = frommodel.values.length
      let newobj = Object.assign({}, defaultValue) as any
      newobj['code_' + len] = ''
      newobj['name_' + len] = ''
      newobj.codekey = 'code_' + len
      newobj.namekey = 'name_' + len
      frommodel.values.push(newobj)

      let rule = {} as any
      let codekey = newobj.codekey
      let namekey = newobj.namekey
      rule[codekey] = codeRuleFunc(codekey)
      rule[namekey] = nameRuleFunc(namekey)
      Object.assign(enumfromrules, rule)
    }

    const del = (codekey: string) => {
      let item = frommodel.values.find((x: any) => x.codekey == codekey) as any
      ElMessageBox.confirm('确认要删除吗？')
        .then(() => {
          item.isDelete = 1
        })
        .catch(() => {})
    }

    const getformheight = () => {
      setInterval(() => {
        const el = drawerref as any
        if (el && el.value) {
          const h = el.offsetHeight - 100
          drawerMaxHeight.value = `max-height: ${h}px`
        }
      }, 10)
    }

    onMounted(() => {
      getDetail()
      getformheight()
    })

    return {
      frommodel,
      originData,
      enumfromrules,
      addDisable,
      drawerMaxHeight,
      myRef,
      drawerref,
      cancel,
      submit,
      del,
      add,
    }
  },
})
</script>
<style scoped lang="scss">
.addbtn {
  margin-left: 86px;
  display: block;
}
.del_icon {
  height: 20px;
  margin-top: 15px;
  font-size: 10px;
  margin-left: 9px;
  cursor: pointer;
}
.val_code {
  width: 47%;
}
.val_name {
  width: 50%;
}
</style>
<style lang="scss">
.el-overlay {
  .el-drawer {
    .el-drawer__body {
      .enum {
        .enum_from {
          display: block;
          overflow-y: auto;
        }
      }
    }
  }
}
</style>
