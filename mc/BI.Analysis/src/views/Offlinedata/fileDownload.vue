<template>
  <el-dialog class="downloadFile" title="文件下载" :visible.sync="visible" @close="close">
    <el-button class="outline" size="small" round @click="buildFile"><i class="plusicon">+</i>生成文件</el-button>
    <el-table :data="tableData" :max-height="maxHeight" size="small" border>
      <el-table-column property="filename" label="文件名" width="230"></el-table-column>
      <el-table-column label="文件生成时间">
        <template slot-scope="scope">
          <span v-if="scope.row.status == 'Success'">{{ scope.row.finishTime }}</span>
        </template>
      </el-table-column>
      <el-table-column label="生成方式">
        <template slot-scope="scope">
          <span v-text="scope.row.generateMethod == 'InterfaceCalled' ? '接口调用' : '手动创建'"></span>
        </template>
      </el-table-column>
      <el-table-column label="状态" width="100">
        <template slot-scope="scope">
          <span v-if="scope.row.status == 'Exporting'">生成中</span>
          <span v-if="scope.row.status == 'Queued'">等待中</span>
          <span v-if="scope.row.status == 'Success'" style="color: #70b603">生成成功</span>
          <span v-if="scope.row.status == 'Failure'" style="color: #d9001b">生成失败</span>
        </template>
      </el-table-column>
      <el-table-column label="操作" fixed="right" width="80">
        <template slot-scope="scope">
          <el-button v-if="scope.row.status == 'Success'" type="text" size="medium" @click.native.prevent="downloadFile(scope.row)">下载</el-button>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      layout="total, sizes, prev, pager, next"
      :total="paging.availCnt"
      :page-size="paging.size"
      :page-sizes="sizes"
      :current-page="paging.index"
      @size-change="onSizeChanged"
      @current-change="onPageChanged"
    ></el-pagination>

    <!-- 生成文件 -->
    <el-dialog class="thmemBottomMenu" title="生成文件" :visible.sync="exportVisible" :append-to-body="true" width="600px">
      <div class="dialog-body">
        <div class="export-radio" style="margin-bottom: 10px;">
          <label class="label">单文件条数：</label>
          <el-radio v-model="maxRowsPerFile" :label="100000">10w条</el-radio>
          <el-radio v-model="maxRowsPerFile" :label="200000">20w条</el-radio>
          <el-radio v-model="maxRowsPerFile" :label="500000">50w条</el-radio>
          <el-radio v-model="maxRowsPerFile" :label="1000000">100w条</el-radio>
        </div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="exportVisible = false">取消</el-button>
        <el-button type="primary" size="small" @click="onExport">确认</el-button>
      </div>
    </el-dialog>
  </el-dialog>
</template>

<script>
import { mapState } from 'vuex'
import { getAsyncreportList, getAsyncreportGenerate, getDownloadFile } from '@/api/bi'
import BI_config from '@/utils/config'
export default {
  props: ['downloadVisible', 'currow'],
  data() {
    return {
      visible: false,
      tableData: [],
      maxHeight: 0,
      paging: {
        availCnt: 0,
        size: 10,
        index: 1,
      },
      sizes: [10, 20, 30],

      exportVisible: false,
      maxRowsPerFile: 200000,
    }
  },
  watch: {
    downloadVisible: function() {
      this.visible = this.downloadVisible
    },
  },
  computed: {
    ...mapState(['basicInfo']),
  },
  created() {
    this.visible = this.downloadVisible
    this.initHeight()
    this.initList()
  },
  methods: {
    async initList() {
      const param = {
        bookmarkID: this.currow.id,
        paging: {
          size: this.paging.size,
          index: this.paging.index - 1,
        },
      }
      const list = await getAsyncreportList(param)
      this.tableData = list.data.list
      this.paging.availCnt = list.data.paging.availCnt
    },
    buildFile() {
      this.exportVisible = true
    },
    close() {
      this.$emit('closeDownload')
    },
    downloadFile(row) {
      getDownloadFile(row.id, 'offlinedata')
      let _this = this
      setTimeout(() => {
        const h = _this.$createElement
        _this.$msgbox({
          title: '提示',
          message: h('div', null, [h('div', null, '下载任务创建成功，稍后请在下载中心查看！ '), h('div', null, '(超过Excel行数上限自动导出CSV格式)')]),
          confirmButtonText: '确定',
          type: 'warning',
          callback: () => {
            window.open(BI_config.bigmanage + `${BI_config.manageProxy}/manage/downCenter/${_this.basicInfo.project.id}`)
          },
        })
      }, 500)
    },
    onSizeChanged(size) {
      this.paging.size = size
      this.initList()
    },
    onPageChanged(page) {
      this.paging.index = page
      this.initList()
    },
    async onExport() {
      await getAsyncreportGenerate(this.currow.id, { maxRowsPerFile: this.maxRowsPerFile })
      this.$message({
        message: '任务已创建！',
        type: 'success',
      })

      this.exportVisible = false
      this.initList()
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 250
    },
  },
  mounted() {
    let _this = this
    window.addEventListener('resize', function() {
      _this.initHeight()
    })
  },
}
</script>

<style lang="scss" scoped>
.downloadFile {
  ::v-deep .el-dialog {
    .el-dialog__body {
      padding: 10px;
      > .el-button {
        margin-bottom: 15px;
      }
    }
  }
  .el-pagination {
    margin-top: 10px;
  }
}
</style>
