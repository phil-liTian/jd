<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>买单优惠链接配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="140px">
            <el-form-item label="优惠链接配置：">
              <div v-for="(item, index) in formData.linkList" :key="index">
                <el-form-item label-width="100px" label="OrderRecord："><el-input class="c-input" v-model="item.OrderRecord"></el-input></el-form-item>
                <el-form-item label-width="100px" label="Href："><el-input class="c-input" v-model="item.Href"></el-input></el-form-item>
                <el-divider></el-divider>
              </div>
            </el-form-item>
            <el-button type="primary" icon="el-icon-plus" @click="addItem">增加</el-button>
            <el-divider></el-divider>
            <el-form-item>
              <el-button type="primary" @click="handleSave">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getDiscountRightsSet, setDiscountRightsSet } from '@/api/pay'
export default {
  components: {},
  data() {
    return {
      MallID: 0,
      formData: {
        linkList: [],
      },
    }
  },
  created() {
    let { MallID, mallID } = this.$route.query
    this.MallID = MallID || mallID
    this.getList()
  },
  methods: {
    async getList() {
      let res = await getDiscountRightsSet({ MallID: this.MallID })
      console.log(res)
      if (res.m == 1) {
        this.formData.linkList = res.d || []
      }
    },
    addItem() {
      let tempItem = {
        OrderRecord: 0,
        Herf: '',
      }
      this.formData.linkList.push(tempItem)
    },
    async handleSave() {
      this.formData.linkList = this.formData.linkList.filter(x => x.OrderRecord != 0)
      if (this.formData.linkList.length > 0) {
        let res = await setDiscountRightsSet({ linkList: this.formData.linkList })
        console.log(res)
        if (res.m == 1) {
          this.$message.success('保存成功')
          this.$router.go(0)
        } else {
          this.$message.error(res.e)
        }
      }
    },
  },
}
</script>

<style lang="scss" scoped></style>
