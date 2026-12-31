<template>
  <div class="timesetPop" :key="datekey">
    <h3>设置</h3>
    <component
      :is="temps[item.dataType + 'set']"
      :item="item"
      :eventIds="eventIds"
      :timepreset="timepreset"
      :enumsdata="initenums(item)"
      @saveset="saveset"
      @cancelset="cancelset"
    ></component>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import { Dateset, Doubleset, Intset, Tagset, Stringset, Featureset } from './sets'
import { commlogicjs } from '@/components/bi_common'

const temps = {
  Dateset: Dateset,
  Doubleset: Doubleset,
  Intset: Intset,
  Tagset: Tagset,
  Stringset: Stringset,
  Featureset: Featureset,
}

const props = defineProps<{
  item?: any
  timepreset?: any
  eventIds?: any
  metaEnums?: any
}>()
const emit = defineEmits(['cancelset', 'saveset'])

const datekey = ref(0)
const tagkey = ref(0)

const initenums = (row) => {
  const enumsDatas = commlogicjs.initEnumsData(row.enums, props.metaEnums)
  return enumsDatas
}
const cancelset = () => {
  emit('cancelset')
}
const saveset = (item) => {
  emit('saveset')
}
</script>

<style lang="scss">
.presetInput {
  width: 180px;
}
</style>
