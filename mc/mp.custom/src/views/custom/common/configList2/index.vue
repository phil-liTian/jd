<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>配置管理</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="loadConfigList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="120px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="配置键">
                  <el-input placeholder="请输入配置键" v-model="searchData.key" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="配置名称">
                  <el-input placeholder="请输入配置名称" v-model="searchData.keyName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="goToCreate" type="primary">
            新增配置
          </el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" label="ID"></el-table-column>
          <el-table-column prop="key" label="配置键" show-overflow-tooltip></el-table-column>
          <el-table-column prop="keyName" label="配置名称" show-overflow-tooltip></el-table-column>
          <el-table-column prop="keyDescription" label="配置描述" show-overflow-tooltip>
            <template slot-scope="{ row }">
              <span v-if="row.keyDescription">{{ row.keyDescription }}</span>
              <span v-else class="text-muted">-</span>
            </template>
          </el-table-column>

          <el-table-column prop="permissionPoint" label="权限点" show-overflow-tooltip>
            <template slot-scope="{ row }">
              <span v-if="row.permissionPoint">{{ row.permissionPoint }}</span>
              <span v-else class="text-muted">-</span>
            </template>
          </el-table-column>

          <el-table-column label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="goToEdit(row)">
                编辑配置
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import { getConfigList } from '@/api/customPage/customPageApi'
import customTable from '@/components/customTableV2'
import { mapGetters } from 'vuex';
export default {
  name: 'ConfigIndex',
  components: {
    customTable
  },
  computed: {
    ...mapGetters(['mallId']),
  },
  data() {
    return {
      searchData: {
        key: '',
        keyName: ''
      }
    }
  },
  methods: {
    loadConfigList: getConfigList,

    // 重置搜索
    resetFun() {
      this.searchData = {
        key: '',
        keyName: ''
      }
    },

    // 跳转到创建页面
    goToCreate() {
      this.$router.push({
        path: `/a/custom/common/ConfigEdit2`,
        params: { key: '' },
        query: {
          mallID: this.mallId
        }
      })
    },

    // 跳转到编辑页面
    goToEdit(config) {
      this.$router.push({
        path: `/a/custom/common/ConfigEdit2/${config.key}`,
        query: {
          mallID: this.mallId
        }
      })
    },
  }
}
</script>

<style scoped>
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.mg-tit-bar h1 {
  font-size: 20px;
  font-weight: 600;
  color: #303133;
  margin: 0;
}

.text-muted {
  color: #909399;
  font-style: italic;
}
</style>