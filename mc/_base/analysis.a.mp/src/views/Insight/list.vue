<template>
  <div class="home taglist" v-loading.fullscreen.lock="fullscreenLoading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="home-top dis_flex" :style="{ width: '100%' }">
      <h2>用户画像洞察</h2>
    </div>
    <div class="body">
      <div class="conditions">
        <div class="condition">
          <el-input size="small" clearable placeholder="请输入关键字" prefix-icon="el-icon-search" v-model="keywords" @input="onInput"></el-input>
        </div>
        <div class="actions">
          <el-button slot="reference" v-if="$commonJs._point('BI_F1021')" class="outline" size="mini" round @click="add">
            <i class="plusicon">+</i>创建用户画像
          </el-button>
        </div>
      </div>
      <div class="table">
        <el-table :data="showTableData" :max-height="maxHeight" stripe border size="mini" style="width: 100%;">
          <el-table-column prop="id" label="ID" width="90">
            <template slot-scope="scope">
              <el-button v-if="$commonJs._point('BI_F1022')" type="text" size="medium" @click.native.prevent="onRedirect(scope.row)">
                {{ scope.row.id }}
              </el-button>
              <span v-else>{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="name" label="名称" max-width="170" min-width="120"></el-table-column>
          <el-table-column prop="updater" label="创建人" max-width="170" min-width="120"></el-table-column>
          <el-table-column prop="updateTime" label="创建时间" max-width="170" min-width="120"></el-table-column>
          <el-table-column label="操作" fixed="right" width="220">
            <template slot-scope="scope">
              <!-- <el-button v-if="$commonJs._point('BI_F1025')" type="text" size="medium" @click.native.prevent="downloadPDF(scope.row)">下载PDF</el-button> -->
              <el-button v-if="$commonJs._point('BI_F1024')" type="text" @click.native.prevent="createCopy(scope.row)" size="medium">创建副本 </el-button>
              <el-button v-if="$commonJs._point('BI_F1023')" type="text" size="medium" @click.native.prevent="onDelete(scope.row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          layout="total, sizes, prev, pager, next"
          :total="paging.availCnt"
          :page-size="paging.size"
          :page-sizes="[10, 20, 50, 100]"
          :current-page="paging.index + 1"
          @size-change="onSizeChanged"
          @current-change="onPageChanged"
        ></el-pagination>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import axios from 'axios'
import BI_config from '@/utils/config'
import { postCdpInsightList, deleteCdpInsight, getCdpInsightBookmarks, postCdpInsight } from '@/api/cdpapi'

export default {
  name: 'taglist',
  data() {
    return {
      maxHeight: 0,
      actorsList: [],
      showTableData: [],
      keywords: '',
      paging: {
        availCnt: 0,
        size: 20,
        index: 0,
      },

      fullscreenLoading: false,
    }
  },
  components: {},
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  async created() {
    this.pageData()
  },
  methods: {
    add() {
      this.$router.push({
        path: `${BI_config.analysisProxy}/insight/detail/${this.$route.params.projectID}`,
      })
    },
    onRedirect(row) {
      this.$router.push({
        path: `${BI_config.analysisProxy}/insight/detail/${this.$route.params.projectID}?insightID=${row.id}`,
      })
    },
    async createCopy(row) {
      const bookmarks = await getCdpInsightBookmarks(row.id)
      const param = {
        actor: row.actor,
        name: row.name + '的副本',
        content: row.content,
        enableTGI: row.enableTGI,
        targets: row.targets,
        bookmarks: bookmarks.data,
      }
      postCdpInsight(param).then(v => {
        this.$message.success('创建副本成功')
        this.pageData()
      })
    },
    downloadPDF(row) {
      this.fullscreenLoading = true
      axios({
        url: `${BI_config.dawnApi}/puppeteer/insightscreenshot`,
        method: 'post',
        data: {
          dashboardUrl: `${BI_config.analysisUrl}${BI_config.analysisProxy}/insight/detail/${this.$route.params.projectID}?insightID=${row.id}&projectID=${this.$route.params.projectID}&pageType=insightPuppeteer`,
        },
        responseType: 'blob', // 关键：告知axios期待的响应类型是Blob
      })
        .then(response => {
          const url = window.URL.createObjectURL(new Blob([response.data]))
          const a = document.createElement('a')
          a.style.display = 'none'
          a.href = url
          a.download = row.name + '.pdf' // 下载文件的名字
          document.body.appendChild(a)
          a.click()
          window.URL.revokeObjectURL(url)
          this.fullscreenLoading = false
        })
        .catch(error => {
          console.error('There was an error fetching the PDF!', error)
          this.fullscreenLoading = false
        })
    },
    onDelete(row) {
      this.$confirm(`确定删除当前用户画像报告?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确 定',
        cancelButtonText: '取 消',
        type: 'warning',
      }).then(async () => {
        await deleteCdpInsight(row.id)
        this.$message.success('删除成功')
        this.pageData()
      })
    },
    onInput: _.debounce(function() {
      this.paging.index = 0
      this.pageData()
    }, 1000),
    onSizeChanged(size) {
      this.paging.size = size
      this.pageData()
    },
    onPageChanged(page) {
      this.paging.index = page - 1
      this.pageData()
    },
    async pageData() {
      const param = {
        keywords: this.keywords,
        paging: { index: this.paging.index, size: this.paging.size },
      }
      const result = await postCdpInsightList(param)
      let { list, paging } = result.data
      this.showTableData = list
      this.paging = paging
      this.initHeight()
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 270
    },
  },
  beforeDestroy() {
    if (this.timer) clearTimeout(this.timer)
  },
  mounted() {
    const _this = this
    window.onresize = function() {
      _this.initHeight()
    }
  },
}
</script>

<style lang="scss" scoped>
.home {
  height: 100%;
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  .home-top {
    position: relative !important;
    border-radius: 10px 10px 0 0;
  }
  .body {
    background: #fff;
    padding: 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
    border-radius: 0 0 10px 10px;
  }

  .conditions {
    display: flex;
    margin-bottom: 15px;
    justify-content: space-between;

    .condition {
      display: flex;
      align-items: center;
      margin-right: 30px;

      .el-input,
      .el-select {
        width: 200px;
      }
    }
  }

  .table {
    ::v-deep .el-table {
      min-height: 100px;
      .cell {
        line-height: 36px;
      }
    }
    .el-button {
      padding: 0;
    }
  }

  .el-pagination {
    margin-top: 20px;
  }
  .tag_error {
    color: red;
  }
}
</style>
