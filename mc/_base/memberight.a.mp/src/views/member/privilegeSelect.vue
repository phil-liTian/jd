<template>
  <el-dialog title="选择权益" v-model="show" width="70%" :before-close="closeHandle" top="5vh">
    <el-icon class="my-tips" title="说明: 新增或查看详情时，请先检查是否有对应操作权限，否则无法跳转。"><QuestionFilled /></el-icon>
    <div class="email-containter">
      <el-tabs v-model="activeName" class="search-tabs">
        <el-tab-pane label="优惠" name="1"></el-tab-pane>
        <el-tab-pane label="活动" name="2"></el-tab-pane>
        <el-tab-pane label="团购" name="3"></el-tab-pane>
        <el-tab-pane label="积分换礼" name="4"></el-tab-pane>
      </el-tabs>
      <div class="mg-search-box">
        <el-form ref="sform" label-width="80px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item :label="`${currentNames[activeName]}名称`" label-width="110px">
                <el-input v-model="searchName" placeholder="请输入名称" clearable maxlength="10"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item>
                <el-button size="default" :icon="search" @click="getList" round class="search-btn wd-80">搜索</el-button>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain size="default" type="primary" v-text="`新增${currentNames[activeName]}`" @click="addHandle"></el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
          <el-table-column label="*" width="60">
            <template #default="scope">
              <el-radio class="my-radio" v-model="checked" :label="scope.row.ID"></el-radio>
            </template>
          </el-table-column>
          <el-table-column prop="ID" :label="`${currentNames[activeName]}ID`"></el-table-column>
          <el-table-column prop="Name" :label="`${currentNames[activeName]}名称`"></el-table-column>
          <el-table-column prop="Status" label="状态">
            <template v-slot="{ row }">
              <el-tag type="success" v-if="row.Status == 1">启用</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作">
            <template #default="scope">
              <el-button type="text" size="small" @click="goDetail(scope.row)">查看详情</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          v-model:page="table.pageIndex"
          v-model:limit="table.pageSize"
          layout="total, prev, pager, next, jumper"
          @current-change="changePageHandle"
        />
      </div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="closeHandle">取消</el-button>
        <el-button type="primary" @click="saveHandle">保存</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang='ts'>
import { ref, defineComponent, reactive, toRefs, onMounted, watch, markRaw } from 'vue'
import { Search } from '@element-plus/icons-vue'
import { QuestionFilled } from '@element-plus/icons-vue'
import { getActivityList } from '@/api/member'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import config from '@/utils/config'

export default defineComponent({
  components: { QuestionFilled },
  emits: ['getqualificationPrivilege'],
  setup(props: any, context: any) {
    const search: any = markRaw(Search)
    const origin = process.env.VUE_APP_LOCAL
    const origin_app = process.env.VUE_APP_LOCAL_APP
    const origin_tuan = config.tuanUrl
    const origin_gift = config.giftUrl

    const mallId = useStore().getters.mallId

    const state = reactive({
      show: ref(false),
      activeName: '1',
      currentNames: {
        '1': '优惠',
        '2': '活动',
        '3': '团购',
        '4': '积分换礼',
      },
      searchName: '',
      table: {
        pageIndex: 1,
        pageSize: 10,
        prePageIndex: 1,
        listLoading: false,
        pageData: [],
        total: 0,
      },
      checked: '',
    })

    const openHandle = () => {
      state.show = true
    }

    const closeHandle = () => {
      state.show = false
    }

    const getList = async () => {
      state.checked = ''
      let _type = 33
      if (state.activeName === '1') _type = 33
      if (state.activeName === '2') _type = 43
      if (state.activeName === '3') _type = 23
      if (state.activeName === '4') _type = 174
      const res: any = await getActivityList({
        keyword: state.searchName,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
        type: _type,
        mallId,
      })
      if (res.m === 1) {
        state.table.pageData =
          res.d.DataList && res.d.DataList.length
            ? res.d.DataList.map((m: any) => {
                m.checked = false
                let url = ''
                if (state.activeName === '1') {
                  url = `${origin_app}a/hui/${mallId}/promotion/detail?id=${m.ID}`
                }
                if (state.activeName === '2') {
                  url = `${origin_app}a/hui/${mallId}/activity/detailV2?id=${m.ID}`
                }
                if (state.activeName === '3') {
                  url = `${origin_app}a/tuan/${mallId}/tuan/detail?tid=${m.ID}`
                }
                if (state.activeName === '4') {
                  url = `${origin_app}a/gift/${mallId}/detail?gid=${m.ID}`
                }
                m.url = url
				m.type=_type
                return m
              })
            : []
        state.table.total = res.d.TotalCount
      }
    }

    const changePageHandle = (val: number) => {
      state.table.pageIndex = val
      getList()
    }

    const saveHandle = () => {
      if (!state.checked) {
        ElMessage.error('请选择权益')
        return
      }
      context.emit(
        'getqualificationPrivilege',
        state.table.pageData.find((f: any) => f.ID === state.checked)
      )
      closeHandle()
    }

    const goDetail = (row: any) => {
      let url = ''
      if (state.activeName === '1') {
        url = `${origin}a/hui/promotion/PromotionEdit?mallID=${mallId}&groupID=1&ID=${row.ID}`
      }
      if (state.activeName === '2') {
        url = `${origin}a/hui/Activity/ActivityEdit?mallID=${mallId}&groupID=1&ID=${row.ID}`
      }
      if (state.activeName === '3') {
        url = `${origin_tuan}Tuan/TuanEdit?mallID=${mallId}&groupID=3&id=${row.ID}`
      }
      if (state.activeName === '4') {
        url = `${origin_gift}Gift/Gift/Edit/${row.ID}?mallID=${mallId}&groupID=3`
      }
      window.open(url)
    }

    const addHandle = () => {
      let url = ''
      if (state.activeName === '1') {
        url = `${origin}a/hui/promotion/PromotionEdit?mallID=${mallId}&groupID=1`
      }
      if (state.activeName === '2') {
        url = `${origin}a/hui/Activity/ActivityEdit?mallID=${mallId}&groupID=1`
      }
      if (state.activeName === '3') {
        url = `${origin_tuan}Tuan/TuanEdit?mallID=${mallId}&groupID=3`
      }
      if (state.activeName === '4') {
        url = `${origin_gift}Gift/Gift/List?mallID=${mallId}&groupID=3`
      }
      window.open(url)
    }

    watch(
      () => state.activeName,
      (val: string) => {
        state.searchName = ''
        getList()
      }
    )

    onMounted(() => {
      getList()
    })

    return {
      search,
      ...toRefs(state),
      openHandle,
      closeHandle,
      getList,
      changePageHandle,
      saveHandle,
      addHandle,
      goDetail,
    }
  },
})
</script>

<style lang="scss" scoped>
.email-containter {
  max-height: 600px;
  overflow-y: auto;
}
.my-tips {
  position: absolute;
  z-index: 1;
  top: 17px;
  left: 97px;
}
:deep(.my-radio) {
  .el-radio__label {
    display: none;
  }
}
</style>