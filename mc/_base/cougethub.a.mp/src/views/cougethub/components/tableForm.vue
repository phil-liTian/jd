<template>
  <el-form ref="formData" :rules="rules" :model="formData" @submit.native.prevent>
    <el-table :data="table.data" ref="multipleTable" class="list-table" v-loading="table.loading" stripe>
      <template v-if="pgtype === 'act'"
        ><el-table-column prop="thirdId" label="活动 ID"></el-table-column>
        <el-table-column prop="activityName" label="活动名称名称"></el-table-column>
        <el-table-column prop="quantity" label="总库存"></el-table-column>
        <el-table-column prop="restquantity" label="剩余量"></el-table-column
      ></template>
      <template v-else
        ><el-table-column prop="cvrNo" label="券编号"></el-table-column>
        <el-table-column prop="cvrName" label="券名称"></el-table-column>
        <el-table-column prop="stock" label="总库存"></el-table-column>
        <el-table-column prop="overStock" label="可用库存"></el-table-column
      ></template>
    </el-table>
    <el-form-item prop="type">
      <el-radio-group v-model="formData.type">
        <el-radio :label="1">增加</el-radio>
        <el-radio :label="2" :disabled="pgtype === 'act'">减少</el-radio>
      </el-radio-group>
    </el-form-item>
    <el-form-item prop="stock">
      <el-input placeholder="大于0的整数" v-model="formData.stock" style="width: 240px" maxlength="9"></el-input>
    </el-form-item>
  </el-form>
</template>

<script>
export default {
  name: 'table-form',
  props: {
    message: {
      type: Object,
      default: value => {},
    },
    pgtype: {
      type: String,
      default: '',
    },
    modelType: {},
  },
  data() {
    return {
      table: {
        data: [],
        loading: false,
      },
      formData: {
        type: 1,
        stock: '',
      },
      rules: {
        stock: [
          {
            validator: (rule, value, callback) => {
              let pattern = /^[1-9]\d*$/
              if (!value) {
                callback(new Error('请输入大于0的整数'))
              } else if (!pattern.test(Number(value))) {
                callback(new Error('请输入大于0的整数'))
              } else {
                callback()
              }
            },
          },
        ],
      },
    }
  },
  created() {
    this.table.data = [this.message]
  },
  methods: {
    getTableFormData() {
      return new Promise((resolve, reject) => {
        this.$refs.formData.validate(val => {
          if (val) {
            resolve({
              type: this.formData.type,
              value: Number(this.formData.stock),
            })
          } else {
            reject(null)
          }
        })
      })
    },
  },
}
</script>

<style lang="scss" scoped></style>
