<template>
  <div>
    <el-form>
      <el-row class="mg-b-20">
        <el-col :span="8">
          <span class="el-coltitle">集团ID：</span>
          <span>{{ value.groupId }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">项目ID：</span>
          <span>{{ value.projectId }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">表名：</span>
          <span>{{ value.tableName }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="8">
          <span class="el-coltitle">集团名称：</span>
          <span>{{ value.groupName }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">项目名称：</span>
          <span>{{ value.projectName }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">表中文名：</span>
          <span>{{ value.tableNameCN }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="8">
          <span class="el-coltitle">业务实体ID：</span>
          <span>{{ value.bizRefId }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">操作人ID：</span>
          <span>{{ value.operatorId }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">操作人名称：</span>
          <span>{{ value.operator }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="8">
          <span class="el-coltitle">操作时间：</span>
          <span>{{ value.operateTime }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="24" align="right">
          <el-switch
            style="display: block"
            v-model="activeView"
            active-color="#13ce66"
            inactive-color="#ff4949"
            active-text="原文"
            inactive-text="中文"
          >
          </el-switch>
        </el-col>
      </el-row>
      <div class="split-line"></div>
      <el-row class="mg-b-20">
        <el-col :span="24" class="box-shadow" v-show="activeView">
          <pre>{{
            value.jsonDoc == null ? "暂无数据" : JSON.stringify(JSON.parse(value.jsonDoc), null, 4)
          }}</pre>
        </el-col>
        <el-col :span="24" class="box-shadow" v-show="!activeView">
          <pre>{{
            value.content == null ? "暂无数据" : JSON.stringify(JSON.parse(value.content), null, 4)
          }}</pre>
        </el-col>
      </el-row>
    </el-form>
  </div>
</template>

<script>
export default {
  name: "OplogDetail",
  props: {
    value: {
      type: Object,
      require: true,
      default: () => {}
    }
  },
  data() {
    return {
      activeView: true
    };
  },
  watch: {},
  activated() {},
  created() {},
  computed: {},
  mounted() {},
  methods: {}
};
</script>
<style scoped>
.el-coltitle {
  color: #666;
  font-size: 14px;
  font-weight: 700;
  text-align: left;
  line-height: 20px;
}
pre {
  white-space: pre-wrap;
  word-wrap: break-word;
  font: 13px arial, sans-serif;
  line-height: 15px;
  border-collapse: collapse;
  font-family: serif;
}
.box-shadow {
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.12), 0 0 6px rgba(0, 0, 0, 0.04);
  padding: 10px 0;
}
.split-line {
  margin: 0px 0px 5px 0px;
  padding-top: 20px;
  border-top: 1px solid #e4e7ed;
}
</style>
<style>
.el-tabs__nav-wrap::after {
  left: 20px;
}
</style>