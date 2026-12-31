<template>
  <div>
    <el-row :gutter="24">
      <el-col :span="7">
        <el-select :value="firstCa" @change="firstChange($event)" filterable clearable placeholder="一级业态" style="margin-right:6px;">
          <el-option v-for="item in options" :key="item" :label="item" :value="item"></el-option>
        </el-select>
      </el-col>
      <el-col :span="7">
        <el-select :value="secondCa" @change="secondChange($event)" filterable clearable placeholder="二级业态" style="margin-right:6px;">
          <el-option v-for="item in subCategorys" :key="item" :label="item" :value="item"></el-option>
        </el-select>
      </el-col>
      <el-col :span="7">
        <el-select
          :value="thirdCa"
          @change="emitChange($event)"
          filterable
          clearable
          :multiple="!thirdCaSingel"
          placeholder="三级业态"
          style="margin-right:6px;min-width:300px;"
        >
          <el-option v-for="item in thirdCategorys" :key="item" :label="item" :value="item"></el-option>
        </el-select>
      </el-col>
    </el-row>
  </div>
</template>

<script>
import { categoryList } from '@/api/bi'
export default {
  name: 'selectCategory',
  model: {
    prop: 'selected',
    event: 'change',
  },
  props: {
    selected: {},
    thirdCaSingel: Boolean,
  },
  data() {
    return {
      options: [],
      value: '',
      firstCa: '',
      subCategorys: [],
      secondCa: '',
      thirdCategorys: [],
      thirdCa: '',
    }
  },
  mounted() {
    this.options = this.selected.Commercials

    //console.log(this.thirdCaMultiple);
  },
  methods: {
    async firstChange(value) {
      this.firstCa = value
      this.$emit('change', Object.assign({}, this.selected, { FirstCommercial: value, SecondCommercial: '', ThirdCommercial: '' }))
      let res = await categoryList({ MallID: this.selected.MallID, Name: value, Type: 1, Loading: false })
      this.subCategorys = res.d
      this.secondCa = ''
      this.thirdCa = ''
    },
    async secondChange(value) {
      this.secondCa = value
      this.$emit('change', Object.assign({}, this.selected, { SecondCommercial: value, ThirdCommercial: '' }))
      let res = await categoryList({ MallID: this.selected.MallID, Name: value, Type: 2, Loading: false })
      this.thirdCategorys = res.d
      this.thirdCa = ''
    },

    emitChange(value) {
      this.$emit('change', Object.assign({}, this.selected, { ThirdCommercial: value }))
      this.thirdCa = value
    },
  },
  watch: {
    selected: {
      handler: function(val, olVal) {
        //console.log('comm', this.selected)
        if (val.MallID != olVal.MallID) {
          this.firstCa = null
          ;(this.options = this.selected.Commercials), (this.subCategorys = null)
          this.secondCa = null
          this.thirdCategorys = null
          this.thirdCa = null
        }
      },
      deep: true,
    },
  },
}
</script>
