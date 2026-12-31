<template>
  <div class="timesetPop" :key="datekey">
    <h3>设置</h3>
    <component
      :is="item.dataType + 'set'"
      :item="item"
      :eventIds="eventIds"
      :timepreset="timepreset"
      :enumsdata="initenums(item)"
      @saveset="saveset"
      @cancelset="cancelset"
    ></component>
  </div>
</template>

<script>
import Dateset from './sets/Dateset'
import Doubleset from './sets/Doubleset'
import Intset from './sets/Doubleset'
import Tagset from './sets/Tagset'
import Stringset from './sets/Stringset.vue'
import Featureset from './sets/Featureset.vue'
import { commlogicjs } from '@panasonic/bi-common'
export default {
  props: ['item', 'timepreset', 'eventIds', 'metaEnums'],
  data() {
    return {
      datekey: 0,
      tagkey: 0,
    }
  },
  components: { Dateset, Doubleset, Intset, Tagset, Stringset, Featureset },
  methods: {
    initenums(row) {
      const enumsDatas = commlogicjs.initEnumsData(row.enums, this.metaEnums)
      return enumsDatas
    },
    cancelset() {
      this.$emit('cancelset')
    },
    saveset(item) {
      this.$emit('saveset')
    },
  },
}
</script>

<style lang="scss">
.presetInput {
  width: 180px;
}
</style>
