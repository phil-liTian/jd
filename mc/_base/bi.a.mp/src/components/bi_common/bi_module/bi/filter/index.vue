<template>
  <component :is="temps[row.dataType + 'filter']" :row="row" :rowidx="rowidx" :eventids="eventids" :enumsdata="enumsdata || []" @changeitem="changeitem" />
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import Datefilter from './Datefilter.vue'
import Geofilter from './Geofilter.vue'
import Intfilter from './Intfilter.vue'
import Doublefilter from './Doublefilter.vue'
import Stringfilter from './Stringfilter.vue'
import Tagfilter from './Stringfilter.vue'
import Medalfilter from './Medalfilter.vue'
import Booleanfilter from './Booleanfilter.vue'
import Featurefilter from './Featurefilter.vue'
import TagExfilter from './TagExfilter.vue'

const temps = {
  Datefilter: Datefilter,
  Geofilter: Geofilter,
  Intfilter: Intfilter,
  Doublefilter: Doublefilter,
  Stringfilter: Stringfilter,
  Tagfilter: Tagfilter,
  Medalfilter: Medalfilter,
  Booleanfilter: Booleanfilter,
  Featurefilter: Featurefilter,
  TagExfilter: TagExfilter,
}

const props = defineProps<{
  row?: any
  rowidx?: any
  eventids?: any
  enumsdata?: any
}>()
const emit = defineEmits(['changeitem'])

const changeitem = (i, item) => {
  emit('changeitem', i, item)
}
</script>
