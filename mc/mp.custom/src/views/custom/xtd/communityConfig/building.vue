<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <span class="text-btn act" @click="goBack"><i class="el-icon-back"></i>返回配置列表</span>
      </div>
      <div class="mg-con-box">
        <div class="toolbar">
          <el-upload
            ref="uploadRef"
            action="#"
            :show-file-list="false"
            :auto-upload="false"
            :on-change="handleFileChange"
            accept=".xlsx,.xls"
          >
            <el-button v-if="checkPermission('XTD3ServiceManage')" size="small" type="primary" plain>
              <i class="el-icon-upload2"></i> 导入Excel
            </el-button>
          </el-upload>
          <el-button size="small" type="text" @click="downloadTemplate">下载模板</el-button>
          <span class="tip-text">导入为覆盖式（清空原有楼宇后重新写入）</span>
        </div>

        <el-table
          :data="tableData"
          v-loading="tableLoading"
          border
          style="width: 100%; margin-top: 16px"
        >
          <el-table-column prop="letter" label="首字母" align="center"></el-table-column>
          <el-table-column prop="name" label="楼宇名称" ></el-table-column>
          <el-table-column prop="sortOrder" label="排序" align="center"></el-table-column>
          <el-table-column prop="createTime" label="创建时间"></el-table-column>
          <el-table-column
            v-if="checkPermission('XTD3ServiceManage')"
            label="操作"
            width="100"
            align="center"
          >
            <template slot-scope="{ row }">
              <el-button type="text" size="small" class="danger-btn" @click="handleDelete(row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>

     
      </div>
    </div>
  </div>
</template>

<script>
import { getBuildingList, importBuildings, deleteBuilding } from '@/api/xtd3-community-config-api'
import { mapGetters } from 'vuex'
import * as XLSX from 'xlsx'

export default {
  name: 'XTD3CommunityConfigBuilding',
  data() {
    return {
      tableData: [],
      tableLoading: false
    }
  },
  computed: {
    ...mapGetters(['mallId']),
    letterGroups() {
      const groups = {}
      for (const item of this.tableData) {
        const letter = item.letter || '#'
        if (!groups[letter]) groups[letter] = []
        groups[letter].push(item)
      }
      return Object.keys(groups).sort().map(letter => ({
        letter,
        items: groups[letter]
      }))
    }
  },
  mounted() {
    this.getList()
  },
  methods: {
    getList() {
      this.tableLoading = true
      getBuildingList({ MallID: this.mallId }).then(res => {
        this.tableLoading = false
        if (res.d.bizCode === 1) {
          this.tableData = res.d.data.list || []
        } else {
          this.$message.error(res.d.msg || '获取列表失败')
        }
      }).catch(() => {
        this.tableLoading = false
      })
    },
    handleFileChange(file) {
      const reader = new FileReader()
      reader.onload = (e) => {
        try {
          const data = new Uint8Array(e.target.result)
          const workbook = XLSX.read(data, { type: 'array' })
          const sheet = workbook.Sheets[workbook.SheetNames[0]]
          const rows = XLSX.utils.sheet_to_json(sheet, { header: 1 })
          // 提取第一列，跳过表头
          const names = []
          for (let i = 1; i < rows.length; i++) {
            if (rows[i] && rows[i][0] && String(rows[i][0]).trim()) {
              names.push(String(rows[i][0]).trim())
            }
          }
          if (names.length === 0) {
            this.$message.warning('未解析到楼宇名称，请检查Excel格式')
            return
          }
          this.doImport(names)
        } catch (err) {
          this.$message.error('解析Excel失败：' + err.message)
        }
      }
      reader.readAsArrayBuffer(file.raw)
    },
    doImport(names) {
      this.$confirm(
        `即将导入 ${names.length} 条楼宇数据，将覆盖现有全部楼宇，是否继续？`,
        '导入确认',
        { type: 'warning' }
      ).then(() => {
        this.tableLoading = true
        importBuildings({ MallID: this.mallId, Names: names }).then(res => {
          this.tableLoading = false
          if (res.d.bizCode === 1) {
            this.$message.success('导入成功')
            this.getList()
          } else {
            this.$message.error(res.d.msg || '导入失败')
          }
        }).catch(() => {
          this.tableLoading = false
        })
      }).catch(() => {})
    },
    downloadTemplate() {
      const ws = XLSX.utils.aoa_to_sheet([['楼宇名称'], ['示例楼宇']])
      const wb = XLSX.utils.book_new()
      XLSX.utils.book_append_sheet(wb, ws, '楼宇')
      XLSX.writeFile(wb, '楼宇导入模板.xlsx')
    },
    handleDelete(row) {
      this.$confirm('确认删除该楼宇？', '提示', { type: 'warning' }).then(() => {
        deleteBuilding({ MallID: this.mallId, ID: row.id }).then(res => {
          if (res.d.bizCode === 1) {
            this.$message.success('删除成功')
            this.getList()
          } else {
            this.$message.error(res.d.msg || '删除失败')
          }
        })
      }).catch(() => {})
    },
    goBack() {
      this.$router.push({ path: '/a/custom/xtd/communityConfig/index', query: this.$route.query })
    }
  }
}
</script>

<style scoped lang="scss">
.toolbar {
  display: flex;
  align-items: center;
  gap: 12px;
}
.tip-text {
  color: #e6a23c;
  font-size: 12px;
}
.danger-btn {
  color: #f56c6c;
}
.letter-groups {
  margin-top: 24px;
}
.letter-group {
  margin-bottom: 16px;
}
.letter-header {
  font-size: 16px;
  font-weight: bold;
  color: #409eff;
  margin-bottom: 8px;
  border-bottom: 1px solid #ebeef5;
  padding-bottom: 4px;
}
.letter-items {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}
.building-tag {
  margin: 0;
}
</style>
