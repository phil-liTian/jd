<template>
  <div class="rule-time">
    <h3>积分有效期配置</h3>
    <div class="time-main">
      <div class="radio-group">
        <h4>生效时间（Start Time）</h4>
        <div class="radio-item">
          <el-radio v-model="effectiveTime" label="MEDIATE" @change="changeRadio('effective')">立即生效</el-radio>
        </div>
        <div class="radio-item">
          <el-radio v-model="effectiveTime" label="RELATIVE" @change="changeRadio('effective')">相对时间生效</el-radio>
          <dateTime :key="effectiveTimeKey" v-if="effectiveTime == 'RELATIVE'" :propItem="propVgrEffectiveTime" :config="{ timeType: 'relative' }" @change-time="effectiveChangeTime" />
        </div>
        <div class="radio-item">
          <el-radio v-model="effectiveTime" label="ABSOLUTE" @change="changeRadio('effective')">固定时间生效</el-radio>
          <dateTime :key="effectiveTimeKey" v-if="effectiveTime == 'ABSOLUTE'" :propItem="propVgrEffectiveTime" :config="{ timeType: 'absolute' }" @change-time="effectiveChangeTime" />
        </div>
        <div class="radio-item">
          <el-radio v-model="effectiveTime" label="NONE" @change="changeRadio('effective')">暂不生效</el-radio>
        </div>
      </div>
      <div class="radio-group">
        <h4>失效时间（Expire Time）</h4>
        <div class="radio-item">
          <el-radio v-model="expireTime" label="DEFAULT_EFFECT" @change="changeRadio('expire')">按默认规则</el-radio>
        </div>
        <div class="radio-item">
          <el-radio v-model="expireTime" label="RELATIVE" @change="changeRadio('expire')">相对时间过期</el-radio>
          <dateTime :key="expireTimeKey" v-if="expireTime == 'RELATIVE'" :propItem="propVgrExpireTime" :config="{ timeType: 'relative', isPassTimeSelect: false, effectiveType: 'end' }" @change-time="expireChangeTime" />
        </div>
        <div class="radio-item">
          <el-radio v-model="expireTime" label="ABSOLUTE" @change="changeRadio('expire')">固定时间过期</el-radio>
          <dateTime :key="expireTimeKey" v-if="expireTime == 'ABSOLUTE'" :propItem="propVgrExpireTime" :config="{ timeType: 'absolute', isPassTimeSelect: false, effectiveType: 'end' }" @change-time="expireChangeTime" />
        </div>
        <div class="radio-item">
          <el-radio v-model="expireTime" label="PERMANENT_EFFECT" @change="changeRadio('expire')">永久有效</el-radio>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getLocalesKey } from '@/i18n'
import dateTime from '@/components/dateTime/index.vue'

let props = defineProps<{
  propInfo?: object
}>()

const effectiveTime = ref('MEDIATE') // 生效时间
const expireTime = ref('DEFAULT_EFFECT') // 过期时间
const propVgrEffectiveTime = ref('')
const propVgrExpireTime = ref('')

const init = () => {
  if (props.propInfo && props.propInfo.vgrEffectiveTime) {
    propVgrEffectiveTime.value = props.propInfo.vgrEffectiveTime
    propVgrExpireTime.value = props.propInfo.vgrExpireTime
    effectiveTime.value = props.propInfo.vgrEffectiveTime.mode
    expireTime.value = props.propInfo.vgrExpireTime.mode
  }
  if (effectiveTime.value == 'RELATIVE') {
    effectiveDefines = props.propInfo.vgrEffectiveTime.defines
  } else if (effectiveTime.value == 'ABSOLUTE') {
    effectiveDefines = props.propInfo.vgrEffectiveTime.values[0]
  }
  if (expireTime.value == 'RELATIVE') {
    expireDefines = props.propInfo.vgrExpireTime.defines
  } else if (expireTime.value == 'ABSOLUTE') {
    expireDefines = props.propInfo.vgrExpireTime.values[0]
  }
}

let effectiveDefines
const effectiveChangeTime = (item) => {
  effectiveDefines = item
}

let expireDefines
const expireChangeTime = (item) => {
  expireDefines = item
}

const effectiveTimeKey = ref(0)
const expireTimeKey = ref(0)
const changeRadio = (type) => {
  if (type == 'effective') {
    if (['ABSOLUTE', 'RELATIVE'].includes(effectiveTime.value)) {
      propVgrEffectiveTime.value = ''
      effectiveTimeKey.value++
    }
  } else if (type == 'expire') {
    if (['ABSOLUTE', 'RELATIVE'].includes(expireTime.value)) {
      propVgrExpireTime.value = ''
      expireTimeKey.value++
    }
  }
}

const exportParam = () => {
  let vgrEffectiveTime = {}
  if (['MEDIATE', 'NONE', 'DEFAULT_EFFECT', 'PERMANENT_EFFECT'].includes(effectiveTime.value)) {
    vgrEffectiveTime = {
      mode: effectiveTime.value
    }
  } else {
    if (!effectiveDefines) return
    vgrEffectiveTime = ['ABSOLUTE'].includes(effectiveTime.value)
      ? {
          mode: effectiveTime.value,
          type: 1,
          values: [effectiveDefines]
        }
      : {
          mode: effectiveTime.value,
          type: 1,
          defines: effectiveDefines
        }
  }

  let vgrExpireTime = {}
  if (['MEDIATE', 'NONE', 'DEFAULT_EFFECT', 'PERMANENT_EFFECT'].includes(expireTime.value)) {
    vgrExpireTime = {
      mode: expireTime.value
    }
  } else {
    if (!expireDefines) return
    vgrExpireTime = ['ABSOLUTE'].includes(expireTime.value)
      ? {
          mode: expireTime.value,
          type: 1,
          values: [expireDefines]
        }
      : {
          mode: expireTime.value,
          type: 1,
          defines: expireDefines
        }
  }

  return {
    vgrEffectiveTime,
    vgrExpireTime
  }
}

onMounted(() => {
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-time {
  margin-top: 20px;
  .time-main {
    display: flex;
    justify-content: space-between;
    margin-top: 15px;
    padding: 15px;
    border: 1px solid #ebeef5;
    box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
    border-radius: 8px;
    .radio-group {
      flex: 1;
      h4 {
        margin-bottom: 10px;
      }
    }
  }
  .radio-item {
    display: flex;
    align-items: center;
    max-width: 400px;
  }
}
</style>
