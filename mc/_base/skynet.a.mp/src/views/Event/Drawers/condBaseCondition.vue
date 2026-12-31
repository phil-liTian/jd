<template>
  <div class="pageitem">
    <el-drawer :with-header="false" v-model="drawer" direction="rtl" @close="cancel" :wrapperClosable="false" :destroy-on-close="true" :append-to-body="true">
      <div ref="drawerref" class="drawer-main condBaseCondition">
        <div style="margin-top: 24px; margin-bottom: 30px; color: #244159">
          数据过滤<span style="color: #7b829e"
            ><span style="margin-left: 5px; margin-right: 3px">(</span>{{ baseEvent }}_DB<span style="margin-left: 3px">)</span></span
          ><button style="float: right" @click="cancel()" class="el-drawer__close-btn" type="button">
            <el-icon><Close /></el-icon>
          </button>
        </div>
        <el-input style="padding-left: 35px" v-model="condition" type="textarea" :rows="12" placeholder="请输入数据过滤条件"> </el-input>
      </div>
      <div class="footbtns">
        <el-button class="cancel" round @click="cancel()">取消</el-button>
        <el-button type="primary" round @click="submit()">保存</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts">
import { ElMessage } from 'element-plus'
import { defineComponent, reactive, onMounted, toRefs } from 'vue'
import { condbaseeventConditionSet, getCondbaseeventCondition } from '@/api/eventfield'
export default defineComponent({
  name: 'CondBaseCondition',
  props: {
    baseEvent: {
      type: Number,
      required: true,
    },
    condEvent: {
      type: Number,
      required: true,
    },
  },
  setup(props, context) {
    let state = reactive({
      drawer: true,
      condition: '' as any,
    })

    let cancel = () => {
      state.drawer = false
      context.emit('close')
    }

    let submit = async () => {
      await condbaseeventConditionSet({
        condEvent: props.condEvent,
        baseEvent: props.baseEvent,
        condition: state.condition,
      })
      ElMessage.success('保存成功')
      cancel()
    }

    let getCondition = async () => {
      let res = await getCondbaseeventCondition(props.condEvent, props.baseEvent)
      state.condition = res
    }

    onMounted(() => {
      getCondition()
    })

    return {
      ...toRefs(state),
      cancel,
      submit,
    }
  },
})
</script>
