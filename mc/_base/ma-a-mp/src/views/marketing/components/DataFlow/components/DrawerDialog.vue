<template>
  <el-drawer
    class="el-drawer--custom"
    v-model="showDrawer"
    append-to-body
    :close-on-press-escape="false"
    :show-close="false"
    :before-close="handleClose"
    size="500px"
    style="max-width: 90%"
  >
    <template #header="{ close }">
      <div class="title">{{ props.data.type === 'start' ? '基本信息' : props.data.title }}</div>
      <button class="el-drawer__close-btn" @click="closeDrawer">
        <el-icon size="16"><i-ep-Close /></el-icon>
      </button>
    </template>
    <div v-if="dynamicComponent">
      <component ref="formPageRef" :is="dynamicComponent" :data="props.data" :is-show="showDrawer" v-model="props.data.config"></component>
    </div>
  </el-drawer>
</template>

<script setup lang="ts">
const emit = defineEmits<{
  (e: 'update:modelValue', data: boolean): void
}>()

interface Props {
  modelValue: boolean
  data: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  data: {},
})
const route = useRoute()
const formPageRef = ref(null)
const atype = ref(route.query.atype)

const showDrawer = ref(false)

watch(
  () => props.modelValue,
  (value) => {
    showDrawer.value = value
  },
  {
    immediate: true,
    deep: true,
  }
)

const dynamicComponent = shallowRef(null)

watch(
  () => props.data,
  (value) => {
    if (value && Object.keys(value).length) {
      nextTick(() => {
        if (props.data.type === 'start') {
          if (['11'].includes(atype.value)) {
            asyncLoadComponent('start_1')
            return
          }
        }
        if (props.data.type != 11) {
          asyncLoadComponent(props.data.type)
        }
      })
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

const handleClose = (done, cancel = false) => {
  if (cancel) {
    emit('update:modelValue', false)
    return
  }
  if (formPageRef.value?.validateForm) {
    formPageRef.value.validateForm((data) => {
      emit('update:modelValue', false)
    })
  } else {
    emit('update:modelValue', false)
  }
}

const closeDrawer = () => {
  emit('update:modelValue', false)
}

// 动态导入组件
const asyncLoadComponent = async (componentName = '') => {
  const { default: component } = await import(`../data/edit/type_${componentName}.vue`)
  dynamicComponent.value = component
}
</script>

<style lang="scss">
.el-drawer--custom {
  .el-drawer__header {
    margin-bottom: 0;
    padding-top: 10px;
    padding-bottom: 10px;
    border-bottom: 1px solid var(--el-border-color);
  }
}
</style>
