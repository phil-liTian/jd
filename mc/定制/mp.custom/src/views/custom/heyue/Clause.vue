<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <el-row class="contentRow" :gutter="20">
        <el-col :span="1" :offset="6">内容：</el-col>
        <el-col :span="6">
          <el-input type="textarea" v-model="clauseData.content" :rows="5" placeholder="请输入内容">
          </el-input
        ></el-col>
      </el-row>

      <el-row class="contentRow" :gutter="20">
        <el-col :span="1" :offset="9">
          <el-button @click="Save" type="primary">保存</el-button></el-col
        >
      </el-row>
    </div>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { getClause, saveClause } from "@/api/heyue-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      clauseData: {
        content: null,
        id: 0
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted: function() {
    let that = this;
    getClause({}).then(res => {
      that.clauseData.content = res.d.data.content;
      that.clauseData.id = res.d.data.id;
    });
  },
  methods: {
    Save() {
      saveClause(this.clauseData).then(res => {
        if (res.d.data) {
          this.$message({
            type: "success",
            message: "保存成功!"
          });
        }
      });
    }
  }
};
</script>
<style scoped>
.contentRow {
  margin-top: 30px;
}
</style>
