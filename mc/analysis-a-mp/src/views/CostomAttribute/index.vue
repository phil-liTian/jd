<template>
  <div class="home customattributelist">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? 'calc(100% - 0px)' : 'calc(100% - 0px)' }">
      <h2>自定义属性列表</h2>
    </div>
    <div class="page-body">
      <div class="conditions">
        <div class="condition">
          <el-input
            size="large"
            class="input_round"
            clearable
            placeholder="请输入关键字"
            prefix-icon="el-icon-search"
            v-model="keywords"
            @input="onInput"
          ></el-input>
        </div>
        <div class="actions">
          <el-button v-if="$commonJs._point('BI_F0052')" type="primary" size="large" round @click="redirectToBuild">
            <i class="plusicon">+</i>新建自定义属性
          </el-button>
        </div>
      </div>
      <div class="page-table">
        <el-table :data="showTableData" :max-height="maxHeight" stripe border>
          <el-table-column prop="id" label="属性ID" align="left">
            <template slot-scope="scope">
              <el-button
                v-if="scope.row.featureSource === 'System' && scope.row.id && $commonJs._point('BI_F0053')"
                type="text"
                size="medium"
                @click.native.prevent="onRedirect(scope.row)"
              >
                {{ scope.row.id }}
              </el-button>
              <span v-else-if="scope.row.id">{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="title" label="自定义属性名称" align="left"> </el-table-column>
          <el-table-column prop="content" label="属性描述" align="left"></el-table-column>
          <el-table-column label="属性对象" align="left">用户</el-table-column>
          <el-table-column prop="updater" label="更新人" align="left"></el-table-column>
          <el-table-column prop="updateTime" label="更新时间" align="left"></el-table-column>
          <el-table-column prop="lastExecution" label="最后一次执行时间" align="left"></el-table-column>
          <el-table-column prop="featureStage" label="属性状态" align="left">
            <template slot-scope="scope">
              <span v-if="scope.row.featureStage === 'Success'">已更新</span>
              <span v-if="scope.row.featureStage === 'Failure'" style="color: #DD4A3A">更新失败</span>
              <span v-if="['Pending', 'Executing'].includes(scope.row.featureStage)">更新中</span>
            </template>
          </el-table-column>
          <el-table-column label="属性明细" align="left">
            <template slot-scope="scope" v-if="scope.row.featureStage === 'Success'">
              <span v-if="scope.row.count == 0 || !$commonJs._point('BI_F0055')">{{ scope.row.count }}</span>
              <el-button
                v-else-if="scope.row.count > 0 && $commonJs._point('BI_F0055')"
                type="text"
                size="medium"
                @click.native.prevent="onRedirectList(scope.row)"
              >
                {{ scope.row.count }}
              </el-button>
              <span v-else>{{ scope.row.count }}</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" align="left">
            <template slot-scope="scope">
              <el-button
                v-if="scope.row.featureStage === 'Success' && scope.row.featureSource === 'System' && $commonJs._point('BI_F0054')"
                type="text"
                size="medium"
                @click.native.prevent="onDelete(scope.row)"
              >
                删除
              </el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          layout="total, sizes, prev, pager, next"
          :total="paging.availCnt"
          :page-size="paging.size"
          :page-sizes="paging.sizes"
          :current-page="paging.index"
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
import BI_config from '@/utils/config'
import { getFeatureList, deleteFeature } from '@/api/userport'

export default {
  name: 'customattributelist',
  data() {
    return {
      keywords: '',
      tableData: [],
      showTableData: [],
      paging: {
        availCnt: 0,
        sizes: [10, 20, 30, 100],
        size: 10,
        index: 1,
      },
      maxHeight: 0,
      onInput: _.debounce(
        () => {
          this.paging.index = 1
          this.getShowList()
        },
        500,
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
    this.initHeight()
    await this.getList()
  },
  methods: {
    async getList() {
      const res = await getFeatureList()
      this.tableData = res.data
      this.getShowList()
    },
    getShowList() {
      const list = _.cloneDeep(this.tableData)
      const filterlist = list.filter(
        x =>
          (x.id && String(x.id).includes(this.keywords)) ||
          (x.title && x.title.includes(this.keywords)) ||
          (x.content && x.content.includes(this.keywords)) ||
          (x.updater && x.updater.includes(this.keywords))
      )
      this.paging.availCnt = filterlist.length
      this.showTableData = filterlist.slice((this.paging.index - 1) * this.paging.size, this.paging.index * this.paging.size)
    },
    redirectToBuild() {
      this.$router.push({
        path: `${BI_config.analysisProxy}/feature/edit/${this.$route.params.projectID}`,
      })
    },
    onSizeChanged(item) {
      this.paging.size = item
      this.getShowList()
    },
    onPageChanged(item) {
      this.paging.index = item
      this.getShowList()
    },
    onRedirect(row) {
      if (['Pending', 'Executing'].includes(row.featureStage)) {
        this.$alert('属性正在更新中，请稍后再试~ ', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      if (!row.canVisit) {
        this.$alert('暂无自定义属性数据权限，请联系管理员！ ', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      this.$router.push({
        path: `${BI_config.analysisProxy}/feature/edit/${this.$route.params.projectID}/${row.id}`,
      })
    },
    onDelete(row) {
      if (!row.canVisit) {
        this.$alert('暂无自定义属性数据权限，请联系管理员！ ', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      const param = {
        id: row.id,
        code: row.code,
      }
      this.$confirm(`即将删除 ${row.title}, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(() => {
        deleteFeature(param).then(v => {
          this.$message.success('删除成功')
          this.tableData = this.tableData.filter(x => !(x.id == row.id && x.code == row.code))
          this.getShowList()
          loading.close()
        })
      })
    },
    onRedirectList(row) {
      let query = {
        group: row.id,
        tagName: row.code,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/feature/entityList/${this.$route.params.projectID}/user`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 310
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
.home {
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  .home-top {
    border-radius: 10px 10px 0 0;
  }
}
.page-body {
  background: #fff;
  border-radius: 10px;
  margin-bottom: 20px;
  padding: 60px 20px 20px;
  z-index: 222;
  border-top: 1px solid #e8ecf6;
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
.actions {
  margin: 15px 0;
}
.page-table {
  .el-pagination {
    margin-top: 20px;
  }
}
</style>
