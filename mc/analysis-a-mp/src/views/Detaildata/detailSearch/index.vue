<template>
  <div class="detailSearch">
    <div class="dis_flex_between">
      <div class="page-search">
        <el-input
          size="large"
          class="input_round"
          clearable
          placeholder="请输入关键字"
          prefix-icon="el-icon-search"
          v-model="keywords"
          @input="onInput"
        ></el-input>
        <el-select size="large" clearable v-model="inquireType" @change="labelobjSelected" placeholder="明细类型">
          <el-option v-for="item in inquireList" :key="item.value" :value="item.value" :label="item.label"></el-option>
        </el-select>
      </div>
      <div class="actions">
        <el-button v-if="$commonJs._point('BI_F0057')" size="large" type="primary" round @click="redirectToBuild">
          <i class="plusicon">+</i>新建明细报表
        </el-button>
      </div>
    </div>
    <div class="page-table">
      <el-table :data="tableData" :max-height="maxHeight" size="small" stripe border>
        <el-table-column prop="id" label="报表ID" width="90">
          <template slot-scope="scope">
            <el-button v-if="$commonJs._point('BI_F0058')" type="text" size="medium" @click.native.prevent="onRedirect(scope.row)">
              {{ scope.row.id }}
            </el-button>
            <span v-else>{{ scope.row.id }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="nameCN" label="报表名称"> </el-table-column>
        <el-table-column prop="actor" label="明细类型" align="left">
          <template slot-scope="scope">
            <span v-if="scope.row.actor == 'EntityProperty'">用户明细</span>
            <span v-if="scope.row.actor == 'EventProperty'">事件明细</span>
            <span v-if="scope.row.actor == 'EventMeasuresGroupByEntity'">用户明细 + 事件指标</span>
          </template>
        </el-table-column>
        <el-table-column prop="content" label="描述" align="left"> </el-table-column>
        <el-table-column prop="updateTime" label="更新时间" width="160"> </el-table-column>
        <el-table-column prop="updater" label="更新人" width="140"></el-table-column>
        <el-table-column prop="filePassword" label="文件提取码" width="100"></el-table-column>
        <el-table-column label="操作" fixed="right" width="270">
          <template slot-scope="scope">
            <el-button v-if="$commonJs._point('BI_F0042')" type="text" size="medium" @click.native.prevent="downloadFile(scope.row)">文件下载</el-button>
            <el-button v-if="$commonJs._point('BI_F0059')" type="text" size="medium" @click.native.prevent="onDelete(scope.row)">删除</el-button>
            <el-button type="text" size="medium" @click.native.prevent="onApiId(scope.row.id)">API ID</el-button>
            <el-button type="text" size="medium" @click.native.prevent="putPassword(scope.row)">更新提取码</el-button>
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
    </div>

    <!-- 文件下载 -->
    <fileDownload v-if="downloadVisible && currow" :downloadVisible="downloadVisible" :currow="currow" @closeDownload="closeDownload" />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { inquireList } from './detaildata'
import fileDownload from './fileDownload.vue'
import BI_config from '@/utils/config'
import { getBookmarkList, putFilepassword, deleteBookmark, getApiId } from '@/api/bi'

export default {
  name: 'detailsearch',
  components: { fileDownload },
  data() {
    return {
      keywords: '',
      inquireType: '',
      inquireList: [],

      criteria: {
        actors: [],
        category: 'detaildata',
        keywords: '',
        paging: {},
      },
      maxHeight: 0,
      tableData: [],
      paging: {
        availCnt: 10,
        size: 10,
        index: 1,
      },
      sizes: [10, 20, 30],

      currow: '',
      downloadVisible: false,

      debounce: _.debounce(
        () => {
          this.getList()
        },
        300,
        {
          trailing: true,
        }
      ),
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  async created() {
    this.$trackView({ system: 'BI', module: '分析模型', pageName: '明细查询列表', path: this.$route.path })

    this.init()
    this.initHeight()
    this.criteria.paging = {
      size: this.sizes[0],
      index: 1,
    }
    await this.getList()
  },
  methods: {
    init() {
      this.inquireList = inquireList
    },
    async getList() {
      this.criteria.paging.index = this.criteria.paging.index > 1 ? this.criteria.paging.index - 1 : 0
      let result = await getBookmarkList(this.criteria)
      this.tableData = result.data.list
      this.paging = result.data.paging
      this.paging.index++
    },
    onInput(val) {
      this.criteria.keywords = val
      this.debounce()
    },
    labelobjSelected(item) {
      if (item) {
        this.criteria.actors[0] = item
      } else {
        this.criteria.actors = []
      }
      this.debounce()
    },
    redirectToBuild() {
      const projectID = this.$route.params.projectID
      this.$router.push({ path: BI_config.analysisProxy + '/editDetail/' + projectID })
    },
    onRedirect(row) {
      const projectID = this.$route.params.projectID
      this.$router.push({ path: `${BI_config.analysisProxy}/editDetail/${projectID}/${row.id}` })
    },

    onSizeChanged(size) {
      this.criteria.paging.size = size
      this.debounce()
    },
    onPageChanged(page) {
      this.criteria.paging.index = page
      this.debounce()
    },
    downloadFile(row) {
      this.currow = row
      this.downloadVisible = true
    },
    async onApiId(id) {
      let res = await getApiId(id)
      let input = document.createElement('input')
      input.value = res.data
      document.body.appendChild(input)
      input.select()
      document.execCommand('Copy')
      document.body.removeChild(input)
      this.$message({
        message: '已复制到剪贴板',
        type: 'success',
      })
    },
    async putPassword(row) {
      const res = await putFilepassword(row.id)
      row.filePassword = res.data
    },
    closeDownload() {
      this.currow = ''
      this.downloadVisible = false
    },
    onDelete(row) {
      this.$confirm(`即将删除明细数据 ${row.nameCN}, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteBookmark(row.id)
        this.$message.success('删除成功')
        this.getList()
      })
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 290
    },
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
.page-search {
  margin-bottom: 0 !important;
}
</style>
