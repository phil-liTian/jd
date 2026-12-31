<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" label-width="180px">
            <el-row>
              <el-col :span="2">
                <el-upload ref="upload" v-loading="isUploading" :action="getUploadUrl" :on-progress="uploadFileProgress"
                  :on-success="uploadFile" :on-error="uploadFileError" :showFileList="false">
                  <el-button type="primary">上传Excel</el-button>
                </el-upload>
              </el-col>
              <el-col :span="2">
                <el-button type="primary" @click="exportReport">导出模板</el-button>
              </el-col>
            </el-row>
          </el-form>
          <H4>1）Date字段：填写日期。</H4>
          <H4>2）TenantName字段：上传后会与“MP商户配置-商户列表-商户别名字段”进行匹配校验，一对一才可上传成功。</H4>
          <H4>3）MallSales字段：同一店铺同一日期的金额请确认无误后再上传，如某个店铺某个日期上传的金额与实际金额不一致，再次上传时请上传差值。</H4>
          <H4>4）上传的店铺需提前在“MP商户配置-商户外部ID管理”维护对应的外部ID。</H4>
        </div>
        <div class="mg-result-box">
          <el-progress v-if="isUploading && progressRes.TotalCount > 0" :percentage="progress" :stroke-width="30"
            :format="progressFunc" :text-inside="true" />
          <div>{{ msg }}</div>
          <el-table v-if="errTableData.length > 0" :data="errTableData" :key="reportTableKey">
            <el-table-column prop="Row" width="100" label="行"></el-table-column>
            <el-table-column prop="DateStr" width="100" label="时间"></el-table-column>
            <el-table-column prop="TenantName" label="店铺别名"></el-table-column>
            <el-table-column prop="ErrMsg" label=""></el-table-column>
          </el-table>
          <el-table id="exportTable" v-show="false">
            <el-table-column prop="Date" label="Date"></el-table-column>
            <el-table-column prop="TenantName" label="TenantName"></el-table-column>
            <el-table-column prop="MallSales" label="MallSales"></el-table-column>
          </el-table>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import {
  getTaikooliMallSalesImportToSPLBIProgress
} from "@/api/bi";
import * as XLSX from 'xlsx';

export default {
  components: {},
  data() {
    return {
      isUploading: true,
      reportMonth: this.$moment().format("yyyy-MM"),
      pickerOptions: {
        disabledDate(date) {
          if (date < new Date() && date >= new Date(2023, 0, 1)) {
            return false;
          }
          return true;
        }
      },
      msg: null,
      tableKey: null,
      errTableData: [],
      reportTableKey: 0,
      isProgress: false,
      progressRes: {},
      progress: 0,
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    getUploadUrl: function () {
      return process.env.VUE_APP_Custom + "/BI/TaikooliMallSalesImportToSPLBI/Import?mallID=" + this.mallId;
    },
  },
  watch: {
  },
  async mounted() {
    let isReady = await this.getProgress();
    if (!isReady) {
      this.$message.error("正在处理中");
      this.msg = "正在处理中";
    }
    setInterval(async () => {
      if (this.isUploading && this.isProgress) {
        await this.getProgress();
        if (this.errTableData.length > 0) {
          this.$message.error("导入失败，请检查数据");
          this.msg = "导入失败，请检查数据";
        }
      }
    }, 1000);
  },
  methods: {
    getProgress: async function () {
      let isReady = false;
      await getTaikooliMallSalesImportToSPLBIProgress({}).then(res => {
        console.log(res);
        if (res.d != null) {
          if (res.m == 1) {
            this.progressRes = res.d;
            isReady = !res.d.IsInProcess;
            if (this.isProgress && res.d.Status) {
              this.progress = 100;
              this.$message.success("数据已导入完成");
              this.msg = "数据已导入完成";
            }
            this.isUploading = res.d.IsInProcess;
            this.isProgress = res.d.IsInProcess;
            if (res.d.ErrDatas) {
              let _d = res.d.ErrDatas.filter(o => !o.IsCheckPass);
              if (_d.length > 0) {
                this.errTableData = _d;
              } else {
                this.errTableData = res.d.ErrDatas;
              }
            }
            if (this.isProgress) {
              //更新进度条
              if (this.progressRes.TotalCount) {
                let p = this.progressRes.ExecuteCount * 100 / this.progressRes.TotalCount;
                this.progress = p;
              }
            }
          }
        }
      });
      return isReady;
    },

    uploadFileProgress: function () {
      this.isUploading = true;
      this.errTableData = [];
    },
    uploadFile: function (res, file, fileList) {
      console.log(res);
      if (res.m == 1) {
        this.$message.success("导入成功");
        this.msg = null;
        this.isProgress = true;
      } else {
        this.errTableData = res.d.filter(o => !o.IsCheckPass);
        //this.reportTableKey = Math.random();
        this.$message.error(res.e);
        this.isUploading = false;
      }
    },
    uploadFileError: function (error, uploadFile, uploadFiles) {
      this.isUploading = false;
      this.$message.error("上传失败，请稍后再试");
      this.msg = "上传失败，请稍后再试";
      console.log(error);
    },
    progressFunc: function (percentage) {
      if (this.progressRes.TotalCount) {
        return `${this.progressRes.ExecuteCount}/${this.progressRes.TotalCount}`
      }
      return "";
    },
    exportReport: async function () {
      this.isExport = true;
      let that = this;
      //  声明定时器
      var timer = null
      //  检查dom是否执行完成
      async function check() {
        // onMounted 挂载完 dom 获取为空，真实 dom 在对象中
        let dom = document.getElementById('exportTable')
        if (dom) {
          //  执行dom加载完成后的操作
          let excelName = '店铺销售导入模板.xlsx';
          var xlsxParam = { raw: true };//转换成excel时，使用原始的格式
          // 克隆节点
          let tables = document.getElementById("exportTable").cloneNode(true);
          // 判断是否为固定列，解决（为固定列时，会重复生成表格）
          if (tables.querySelector('.el-table__fixed') !== null) {
            tables.removeChild(tables.querySelector('.el-table__fixed'))
          }
          let table_book = XLSX.utils.table_to_book(tables, xlsxParam);
          XLSX.writeFile(table_book, excelName);
          that.isExport = false;
          if (!timer) clearTimeout(timer) //  清除定时器
        } else timer = setTimeout(check, 0) //  自我调用
      }
      //  首次执行
      await check();
    }
  }
};
</script>
<style lang="scss" scoped></style>
