<template>
  <div>
    <el-select
      :value="selected"
      @change="emitChange($event)"
      filterable
      clearable
      placeholder="请选择"
    >
      <el-option v-for="item in options" :key="item.ID" :label="item.ParkName" :value="item.ID"></el-option>
    </el-select>
    <!-- <div>{{mallid}}</div>
    <div>{{selected}}</div>-->
  </div>
</template>

<script>
import { allparklist } from '@/api/park'
export default {
  name: "selectPark",
  model: {
    prop: 'selected',
    event: 'change'
  },
  props: {
    selected: { type: Number },
  },
  data() {
    return {
      options: [],
      //value: this.selected
    }
  },
  watch: {
  },
  mounted() {
    this.load();
  },
  methods: {
    async load() {
      let res = await allparklist();
      this.options = res.d.Items
    },
    emitChange(value) {
      if (value === "") {
        this.$emit('change', null);
      } else {
        this.$emit('change', value);
      }
    }
  }
}
</script>
