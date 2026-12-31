<template>
  <el-table :data="tableData" :max-height="maxHeight" border style="width: 100%">
    <el-table-column prop="bizField" label="BI显示字段" min-width="150">
      <template #default="scope">
        <div class="typeiconbox" v-if="scope.row.fieldId > 0">
          <i class="iconfont typeicon" :class="typesColor[scope.row.biType].icon" :style="{ color: typesColor[scope.row.biType].color }"></i>
          <span>{{ scope.row.bizField }}</span>
          <i style="cursor: pointer" class="iconfont" @click="setVisible(scope.row)" :class="scope.row.visible ? 'icon-xianshi' : 'icon-yincang'"></i>
        </div>
        <div v-else style="cursor: pointer; color: #5f99ff; text-align: center !important" @click="addexpressionField">+</div>
      </template>
    </el-table-column>
    <el-table-column prop="dbField" label="业务存储字段" min-width="150">
      <template #default="scope">
        <div class="typeiconbox" v-if="scope.row.fieldId > 0">
          <i class="iconfont typeicon" :class="typesColor[scope.row.dbType].icon" :style="{ color: typesColor[scope.row.dbType].color }"></i>
          <span>{{ scope.row.dbField }}</span>
          <span class="dict_tag" v-if="scope.row.dict">({{ scope.row.dict }})</span>
        </div>
      </template>
    </el-table-column>
    <el-table-column prop="expression" label="表达式" :show-overflow-tooltip="true" min-width="200">
      <template #default="scope">
        <div class="expression_box">
          <span class="expression">{{ scope.row.expression }}</span>
          <span v-if="scope.row.dict" class="expression_dict">
            <i class="field_enum">({{ scope.row.dict }})</i>
          </span>
          <span class="deldict">
            <i v-if="scope.row.dict" @click="onSetDict('', scope.row.fieldId)">删除枚举</i>
            <EnumPop v-else @onSelected="(dict) => onSetDict(dict, scope.row.fieldId)"></EnumPop>
          </span>
        </div>
      </template>
    </el-table-column>
    <el-table-column prop="desc" label="中文描述" :show-overflow-tooltip="true" width="140" />
    <el-table-column prop="descEn" label="英文描述" :show-overflow-tooltip="true" width="140" />
    <el-table-column prop="position" label="显示顺序" width="100" />
    <el-table-column prop="joinKey" label="joinKey" width="100" />
    <el-table-column class-name="operate" label="操作" fixed="right" width="120">
      <template #default="scope">
        <el-button type="text" v-if="scope.row.fieldId > 0" @click="edit(scope.row)">编辑</el-button>
        <el-button v-if="scope.row.fieldId > 0" type="text" @click="del(scope.row)">删除</el-button>
        <!-- <el-icon v-if="scope.row.fieldId > 0" class="color_hign icon_margin">
          <Edit @click="edit(scope.row)" />
        </el-icon>
        <el-icon v-if="scope.row.fieldId > 0" class="color_hign icon_margin">
          <Delete @click="del(scope.row)" />
        </el-icon> -->
      </template>
    </el-table-column>
  </el-table>
  <expressionFieldDrawer :field="expressionField" v-if="showDrawer" @colse="colse" @refresh="refresh" />
</template>

<script lang="ts">
import { ref, reactive, defineComponent, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import dataType from '@/scripts/dataType'
import EnumPop from '../../../Event/Popovers/enumPop.vue'
import expressionFieldDrawer from './expressionFieldDrawer.vue'
import { getDatasetExpressions, updateexpressiondict } from '@/api/eventfield'
import { deleteDatasetViewField, displayDatasetViewField } from '@/api/dataGather'
export default defineComponent({
  name: 'expressionFieldList',
  components: { expressionFieldDrawer, EnumPop },
  setup(props, context) {
    const tableData: any = reactive([])
    const maxHeight = ref(0)
    const route = useRoute()
    const viewId = Number(route.query.viewId)
    const getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 520 > 300 ? height - 520 : 300
    }
    let expressionField = ref(null)
    // 字段类型字段字典
    const typesColor: any = ref({})

    const showDrawer = ref(false)

    const addexpressionField = () => {
      showDrawer.value = true
      expressionField.value = null
    }
    const colse = () => {
      showDrawer.value = false
      expressionField.value = null
    }
    const refresh = () => {
      colse()
      getList()
    }
    const edit = (row: any) => {
      expressionField.value = row
      showDrawer.value = true
    }
    const onSetDict = async (id: any, dict: any) => {
      await updateexpressiondict(dict, id)
      getList()
    }

    const del = async (row: any) => {
      ElMessageBox.confirm(`确认删除该表达式？`, '提示', { roundButton: true })
        .then(async () => {
          await deleteDatasetViewField(row.fieldId)
          getList()
          ElMessage.success('删除成功')
        })
        .catch(() => {})
    }

    const getList = async () => {
      let res: any = await getDatasetExpressions(viewId)
      res.sort((a: any, b: any) => b.position - a.position)
      res = res.filter((x: any) => x.joinKey).concat(res.filter((x: any) => !x.joinKey))
      tableData.splice(0)
      tableData.push(...res)
      tableData.push({ fieldId: null })
    }

    const setVisible = async (row: any) => {
      await displayDatasetViewField(row.fieldId)
      getList()
    }

    window.onresize = function () {
      getMaxHeight()
    }
    onMounted(() => {
      getList()
      getMaxHeight()
      dataType.dataTypes_color.forEach((x: any) => {
        typesColor.value[x.id] = x
      })
    })
    return {
      tableData,
      maxHeight,
      typesColor,
      addexpressionField,
      showDrawer,
      expressionField,
      colse,
      refresh,
      edit,
      del,
      setVisible,
      onSetDict,
    }
  },
})
</script>
<style lang="scss" scoped>
.el-table {
  min-height: 300px;
}
.typeiconbox {
  display: flex;
  .typeicon {
    display: inline-block;
    font-size: 12px;
    transform: scale(0.7);
    margin-right: 3px;
    width: 20px;
    text-align: center;
  }
  span {
    margin: 0 5px;
  }
}
.expression_box {
  display: flex;
  align-items: center;
  white-space: nowrap;
  position: relative;
  .expression {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    margin-right: 3px;
  }
  &:hover {
    .deldict {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 100%;
      height: 100%;
      background: #aaaaaa;
      border-radius: 20px;
      position: absolute;
      left: 0;
      top: 0;
      i {
        margin: 0 5px;
        cursor: pointer;
        color: white;
      }
    }
  }
  .deldict {
    display: none;
  }
}
.field_enum {
  margin-left: 8px;
  color: #5f99ff;
}
.icon_margin {
  margin-right: 5px;
}
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>
