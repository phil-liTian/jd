<template>
  <div class="pageitem" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <el-drawer :title="title" v-model="drawer" direction="rtl" @close="cancel" :append-to-body="true" :destroy-on-close="true" :wrapperClosable="false">
      <div ref="drawerref" class="drawer-main">
        <el-form ref="myRef" :model="frommodel" :rules="fromrules" label-width="140px" status-icon>
          <el-form-item label=" 事件ID" prop="apiEvent">
            <el-input v-model.trim="frommodel.apiEvent" clearable @input="correctNum" maxlength="9" autocomplete="off" />
          </el-form-item>
          <el-form-item label="事件名称" prop="name">
            <el-input v-model.trim="frommodel.name" maxlength="50" @input="correctName" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="中文描述" prop="nameZh">
            <el-input v-model.trim="frommodel.nameZh" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="英文描述" prop="nameEn">
            <el-input v-model.trim="frommodel.nameEn" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="事件主体" prop="identifier">
            <el-input v-model.trim="frommodel.identifier" placeholder="多个事件主体用逗号分隔" maxlength="50" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="事件主体标识优选级" prop="identifierPriorities">
            <el-input
              v-model.trim="frommodel.identifierPriorities"
              placeholder="多个事件主体标识优选级用逗号分隔"
              maxlength="50"
              clearable
              autocomplete="off" />
          </el-form-item>
          <el-form-item label="实时模式" prop="identifier">
            <el-select v-model="frommodel.realtimeMode" filterable placeholder="实时模式">
              <el-option label="不实时" :value="0" key="0"> </el-option>
              <el-option label="当日实时" :value="1" key="1"> </el-option>
              <el-option label="48小时实时" :value="2" key="2"> </el-option>
              <el-option label="14天实时" :value="3" key="3"> </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="是否营销" prop="useims">
            <el-radio v-model="frommodel.useims" :label="true">是</el-radio>
            <el-radio v-model="frommodel.useims" :label="false">否</el-radio>
          </el-form-item>
          <el-form-item label="营销项目" v-if="frommodel.useims && source != 'bi'" prop="malls">
            <ul v-show="frommodel.malls.length > 0" class="project_ul">
              <li class="wordellipsis" v-for="(mall, index) in frommodel.malls" :key="mall + index">
                {{ mall }} <span @click="delMall(index)" class="del">删除</span>
              </li>
            </ul>
            <el-input
              v-model.trim="mallval"
              maxlength="50"
              clearable
              @input="correctMall"
              @keyup.enter="addMall"
              placeholder="请输入项目ID"
              autocomplete="off" />
          </el-form-item>
          <el-form-item label="营销项目" v-if="frommodel.useims && source == 'bi'" prop="malls">
            <ul v-show="frommodel.malls.length > 0" class="project_ul">
              <li class="wordellipsis" v-for="(mall, index) in frommodel.malls" :key="mall + index">
                {{ mallJsons[mall] }}<span @click="delMall(index)" class="del">删除</span>
              </li>
            </ul>
            <el-select style="width: 100%; min-width: 300px" v-model="mallval" filterable placeholder="请输入Mall ID或关键字" @change="addMall()">
              <el-option v-for="item in showMallData" :key="item.id" :label="item.name" :value="item.id">
                <span v-if="item.id > 0">{{ item.id }}({{ item.name }})</span>
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="备注" prop="description">
            <el-input type="textarea" :rows="3" placeholder="100字以内" maxlength="100" clearable v-model.trim="frommodel.description"> </el-input>
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns">
        <el-button class="cancel" round @click="cancel">取消</el-button>
        <el-button type="primary" round @click="submit()">保存</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts">
import { useRoute } from 'vue-router'
import { APIEvent, SelectItem } from '../class'
import { defineComponent, reactive, ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getMallList } from '@/api/dataQuality'
import { getProjectGroupToMallList } from '@/api/elseapi'
import { insertApiEvent, updateApiEvent, getApiEvent, getApiEventSimplelist } from '@/api/eventfield'
export default defineComponent({
  name: 'APIEvent',
  props: {
    apiEvent: {
      type: Number,
    },
    baseEvent: {
      type: Number,
      required: true,
    },
    index: {
      type: Number,
      required: true,
    },
  },
  setup(props, context) {
    let frommodel = reactive<APIEvent>({
      baseEvent: 0,
      name: '',
      nameZh: '',
      nameEn: '',
      identifier: '',
      identifierPriorities: '',
      useims: false,
      visible: true,
      realtimeMode: 0,
      description: '',
      malls: [],
    })
    let showMallData = reactive([] as any)
    let mallJsons = ref({} as any)
    let allMalls = reactive([] as any)
    const route = useRoute()
    let source = route.params.source || 'bi'
    let loading = ref(false)
    let loadingText = ref('')
    let drawer = ref<boolean>(true)
    let title = ref(props.apiEvent && props.apiEvent > 0 ? '编辑基础事件_API' : '新增基础事件_API')
    let myRef = ref(null)
    let list = reactive<SelectItem[]>([])
    let mallval = ref('')
    let fromrules = reactive({
      apiEvent: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.toString().trim().length == 0) {
              callback('请输入事件ID')
              return
            }
            if (frommodel.originId && frommodel.originId > 0) {
              if (frommodel.originId == value) {
                callback()
                return
              }
            }
            if (list.some((x) => x.id == value)) {
              callback('事件ID已存在')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      name: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入基础事件')
              return
            }
            if (list.some((x) => x.id != frommodel.originId && x.name == value)) {
              callback('基础事件已存在')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
      nameZh: [
        {
          validator: async (rule: any, value: any, callback: any) => {
            if (!value || value.trim().length == 0) {
              callback('请输入中文描述')
              return
            }
            if (list.some((x) => x.id != frommodel.originId && x.desc == value)) {
              callback('中文描述已存在')
              return
            }
            callback()
          },
          required: true,
          trigger: 'blur',
        },
      ],
    })

    let cancel = () => {
      context.emit('close')
    }

    let submit = () => {
      let from = myRef.value as any
      from.validate(async (valid: boolean) => {
        if (!valid) {
          console.log('error submit!!')
          return
        }
        if (!frommodel.useims) {
          frommodel.malls = []
        }
        if (frommodel.originId) {
          await updateApiEvent(frommodel)
        } else {
          context.emit('add')
          await insertApiEvent(frommodel)
        }
        ElMessage.success('保存成功')
        context.emit('refreshTitleWhenapieventChange', props.index)
      })
    }

    let addMall = () => {
      if (mallval.value && mallval.value.toString().trim().length > 0) {
        if (!frommodel.malls.includes(Number(mallval.value))) {
          frommodel.malls.push(Number(mallval.value))
        }
        mallval.value = ''
        if (source == 'bi') {
          showMallData.splice(0, showMallData.length)
          showMallData.push(...allMalls.filter((x: any) => !frommodel.malls.includes(x.id)))
        }
      }
    }

    let delMall = (index: number) => {
      frommodel.malls.splice(index, 1)
      if (source == 'bi') {
        showMallData.splice(0, showMallData.length)
        showMallData.push(...allMalls.filter((x: any) => !frommodel.malls.includes(x.id)))
      }
    }

    let init = async () => {
      if (source == 'bi') {
        const res: any = await getProjectGroupToMallList()
        const malllist = res.map((x: any) => {
          return { id: x.mallID, name: x.mallName }
        })
        malllist.forEach((x: any) => {
          x.name = `${x.name}(${x.id})`
          mallJsons.value[x.id] = x.name
        })
        showMallData.push(...malllist)
        allMalls.push(...malllist)
      }

      if (props.apiEvent && props.apiEvent > 0) {
        loading.value = true
        let res = await getApiEvent(props.apiEvent)
        Object.assign(frommodel, res)
      }
    }

    let getEvents = async () => {
      let res = (await getApiEventSimplelist()) as SelectItem[]
      list.splice(0)
      list.push(...res)
    }

    let correctNum = () => {
      if (frommodel.apiEvent) {
        frommodel.apiEvent = frommodel.apiEvent.toString().replace(/[^\d]/g, '')
      }
    }

    let correctMall = () => {
      if (mallval.value) {
        mallval.value = mallval.value.toString().replace(/[^\d]/g, '')
      }
    }

    let correctName = () => {
      if (frommodel.name) {
        frommodel.name = frommodel.name.replace(/[\u4e00-\u9fa5]/g, '')
      }
    }

    onMounted(async () => {
      if (props.apiEvent) {
        frommodel.originId = props.apiEvent
      }
      frommodel.baseEvent = props.baseEvent
      await init()
      await getEvents()
      setTimeout(() => {
        loading.value = false
      }, 300)
    })

    return {
      allMalls,
      showMallData,
      loading,
      loadingText,
      frommodel,
      addMall,
      mallval,
      delMall,
      list,
      drawer,
      myRef,
      title,
      fromrules,
      cancel,
      submit,
      correctNum,
      correctMall,
      correctName,
      source,
      mallJsons,
    }
  },
})
</script>
<style scoped lang="scss">
.project_ul {
  display: flex;
  flex-wrap: wrap;
  li {
    position: relative;
    width: max-content;
    margin-right: 10px;
    background: #eee;
    border-radius: 9px;
    line-height: 25px;
    padding: 0px 3px;
    margin-bottom: 5px;
    display: flex;
    span {
      display: none;
      position: relative;
      border-radius: 9px;
      cursor: pointer;
    }
    i {
      text-overflow: ellipsis;
      max-width: max-content;
      overflow: hidden;
    }
    &:hover {
      .del {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 100%;
        height: 100%;
        background: #aaaaaa;
        color: #f2f6fc;
        border-radius: 20px;
        position: absolute;
        left: 0;
        top: 0;
      }
    }
    .del {
      display: none;
    }
  }
}
</style>
