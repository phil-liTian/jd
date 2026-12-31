<template>
  <el-dialog v-model="dialogVisible" :title="title" width="90%" :before-close="handleClose">
    <el-tabs v-model="activeTabName" @tab-change="handleTabClick">
      <el-tab-pane v-for="(item, index) in tabList" :key="index" :label="item.name" :name="index">
        <template v-if="item.businessTypeList?.length">
          <!-- 快捷操作栏 -->
          <div class="fast-bar">
            <el-checkbox v-model="item.checkAll" label="全部商户" :disabled="disabled || !multiple" @change="handleParentCheckAll(item)" />
            <el-select
              v-model="item.checkList"
              :multiple="multiple"
              collapse-tags
              collapse-tags-tooltip
              filterable
              clearable
              placeholder="请输入搜索商户关键字"
              :disabled="disabled"
              class="wd-300 mg-l-20"
              @change="handleSelectChange(item)"
            >
              <el-option-group v-for="(jtem, jndex) in item.businessTypeList" :key="jndex" :label="jtem.name">
                <el-option v-for="(ktem, kndex) in jtem.shopList" :key="kndex" :label="ktem.name" :value="ktem.id"></el-option>
              </el-option-group>
            </el-select>
          </div>
          <!-- 可选数据 -->
          <div class="select-data">
            <div v-for="(jtem, jndex) in item.businessTypeList" :key="jndex" class="data-item">
              <el-checkbox v-model="jtem.checkAll" :label="jtem.name" :disabled="disabled || !multiple" @change="handleChildCheckAll(jtem)" />
              <el-checkbox-group v-model="jtem.checkList" :disabled="disabled" @change="handleCheckChange(jtem)">
                <el-checkbox-button v-for="(ktem, kndex) in jtem.shopList" :key="kndex" :label="ktem.id">{{ ktem.name }}</el-checkbox-button>
              </el-checkbox-group>
            </div>
          </div>
        </template>
        <template v-else>
          <p>该项目下没有商户，请联系管理员进行维护</p>
        </template>
      </el-tab-pane>
    </el-tabs>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button v-if="!disabled" type="primary" @click="handleSubmit">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'
import store from '@/store'
export default defineComponent({
  props: {
    // 是否禁用
    disabled: {
      type: Boolean,
      default: false,
    },
    // 外部传入的商场ID
    mallId: {
      type: Number,
      default: 0,
    },
    // 外部传入的商场名称
    mallName: {
      type: String,
      default: '',
    },
    // 外部传入的已选中商户数据：[{mallId: number, shopId: number[]}]
    selectedShops: {
      type: Array,
      default: () => [],
    },
    // 是否支持多选：true-多选，false-单选
    multiple: {
      type: Boolean,
      default: true,
    },
  },
  emits: ['selectShop'],
  setup(props, context) {
    // dialog显示隐藏
    const dialogVisible = ref(false)
    // dialog标题
    const title = '适用商户选择'
    // 项目TAB集合 id name checkList这3个字段是需要调用方明确的
    const tabList = ref<any[]>([])
    // 选中TAB
    const activeTabName = ref(0)

    /**
     * 获取可选商户数据源
     */
    const handleTabClick = async () => {
      const currObj = tabList.value[activeTabName.value]
      // 商场下商户没有查询过才进行查询
      if (!currObj.businessTypeList) {
        const para: any = {}
        para.mallId = currObj.id
        para.status = 1
        let res: any = await getShopListByMallId(para)
        res= res.d
        if (res.bizCode === 1 && res?.data) {
          const result = res.data
          const list: any = []
          result.forEach((item: any) => {
            let { id: ID, name: Name, commercialTypeId: CommercialTypeID, commercialTypeName: CommercialTypeName } = item
            let isSave = list.some((item2: any) => item2.id == CommercialTypeID)
            if (!isSave) {
              let newItem = {
                id: CommercialTypeID,
                name: CommercialTypeName,
                shopList: [
                  {
                    id: ID,
                    name: Name,
                    CommercialTypeID,
                    CommercialTypeName,
                  },
                ],
              }
              list.push(newItem)
            } else {
              let filterItem = list.find((item2: any) => item2.id == CommercialTypeID)
              filterItem.shopList.push({
                id: ID,
                name: Name,
                CommercialTypeID,
                CommercialTypeName,
              })
            }
          })

          currObj.businessTypeList = list
          // 在第一次查询完数据后都主动触发一次数据勾选
          handleSelectChange(tabList.value[activeTabName.value])
        } else {
          currObj.businessTypeList = []
        }
      }
    }

    // 父级全选
    const handleParentCheckAll = (currObj: any) => {
      currObj.checkList = []
      currObj.businessTypeList.forEach((item: any) => {
        item.checkAll = currObj.checkAll
        item.checkList = currObj.checkAll
          ? item.shopList.map((jtem: any) => {
              return jtem.id
            })
          : []
        currObj.checkList = currObj.checkList.concat(item.checkList)
      })
    }

    /**
     * 子级全选
     */
    const handleChildCheckAll = (currObj: any) => {
      currObj.checkList = currObj.checkAll
        ? currObj.shopList.map((item: any) => {
            return item.id
          })
        : []
      // 当前父级对象
      const parentObj = tabList.value[activeTabName.value]
      // 设置父级checkAll、checkList
      let parentCheckAll = true
      let parentCheckList: any[] = []
      parentObj.businessTypeList.forEach((item: any) => {
        if (!item.checkAll) {
          parentCheckAll = false
        }
        parentCheckList = parentCheckList.concat(item.checkList)
      })
      parentObj.checkAll = parentCheckAll
      parentObj.checkList = parentCheckList
    }

    // 可选数据下拉框勾选
    const handleSelectChange = (currObj: any) => {
      // 单选模式下的下拉框切换处理
      if (!props.multiple) {
        const parentObj = tabList.value[activeTabName.value]
        
        // 清空当前商业类型的选中状态
        currObj.checkList = []
        
        // 选中新的商户时，清空其他商业类型的选中状态
        parentObj.businessTypeList.forEach((item: any) => {
          if (item !== currObj) {
            // 其他商业类型：清空选中状态
            item.checkList = []
            item.checkAll = false
          }
        })
        
        // 设置当前商业类型的选中状态
        if (currObj.shopList && currObj.shopList.length > 0) {
          currObj.checkList = [currObj.shopList[0]]
          currObj.checkAll = false
        }
        
        // 更新父级选中列表
        let parentCheckList: any[] = []
        parentObj.businessTypeList.forEach((item: any) => {
          parentCheckList = parentCheckList.concat(item.checkList || [])
        })
        parentObj.checkList = parentCheckList
        parentObj.checkAll = parentObj.businessTypeList.some((item: any) => 
          item.checkList && item.checkList.length > 0
        )
      } else {
        // 多选模式的正常逻辑
        let parentCheckAll = true
        currObj.businessTypeList.forEach((item: any) => {
          item.checkList = []
          item.shopList.forEach((jtem: any) => {
            if (currObj.checkList?.includes(jtem.id)) {
              item.checkList.push(jtem.id)
            }
          })
          item.checkAll = item.checkList?.length === item.shopList.length
          if (!item.checkAll) {
            parentCheckAll = false
          }
        })
        currObj.checkAll = parentCheckAll
      }
    }

    // 可选数据复选框勾选
    const handleCheckChange = (currObj: any) => {
      // 单选模式下的选择逻辑
      if (!props.multiple) {
        const parentObj = tabList.value[activeTabName.value]
        
        // 单选模式：如果当前商业类型有选中的商户，说明是取消选择
        // 如果没有选中的商户，说明是新的选择，需要清空其他所有选择
        if (currObj.checkList && currObj.checkList.length > 0) {
          // 当前商业类型有选中项，说明是新选择
          // 清空所有其他商业类型的选中状态
          parentObj.businessTypeList.forEach((item: any) => {
            if (item !== currObj) {
              item.checkList = []
              item.checkAll = false
            }
          })
          // 只保留当前选中项（单选只保留第一个）
          if (currObj.checkList.length > 1) {
            currObj.checkList = [currObj.checkList[currObj.checkList.length - 1]]
          }
          currObj.checkAll = currObj.checkList?.length === currObj.shopList.length
        } else {
          // 当前商业类型没有选中项，说明是取消选择
          currObj.checkAll = false
        }
        
        // 更新父级选中列表
        let parentCheckList: any[] = []
        parentObj.businessTypeList.forEach((item: any) => {
          parentCheckList = parentCheckList.concat(item.checkList || [])
        })
        parentObj.checkList = parentCheckList
        parentObj.checkAll = parentObj.businessTypeList.some((item: any) => 
          item.checkList && item.checkList.length > 0
        )
      } else {
        // 多选模式的正常逻辑
        currObj.checkAll = currObj.checkList?.length === currObj.shopList.length
        // 当前父级对象
        const parentObj = tabList.value[activeTabName.value]
        // 设置父级checkAll、checkList
        let parentCheckAll = true
        let parentCheckList: any[] = []
        parentObj.businessTypeList.forEach((item: any) => {
          if (!item.checkAll) {
            parentCheckAll = false
          }
          parentCheckList = parentCheckList.concat(item.checkList)
        })
        parentObj.checkAll = parentCheckAll
        parentObj.checkList = parentCheckList
      }
    }

    /**
     * 处理默认选中的商户
     */
    const handleDefaultSelect = (shopIds: number[]) => {
      if (!tabList.value || tabList.value.length === 0) return
      
      const parentObj = tabList.value[activeTabName.value]
      if (!parentObj || !parentObj.businessTypeList) return
      
      // 遍历所有商业类型，找到对应的商户并设置为选中
      parentObj.businessTypeList.forEach((item: any) => {
        item.checkList = []
        item.shopList.forEach((jtem: any) => {
          if (shopIds.includes(jtem.id)) {
            item.checkList.push(jtem.id)
          }
        })
        item.checkAll = item.checkList?.length === item.shopList.length
      })
      
      // 更新父级选中状态
      let parentCheckList: any[] = []
      parentObj.businessTypeList.forEach((item: any) => {
        parentCheckList = parentCheckList.concat(item.checkList || [])
      })
      parentObj.checkList = parentCheckList
      parentObj.checkAll = parentObj.businessTypeList.some((item: any) => 
        item.checkList && item.checkList.length > 0
      )
    }

    /**
     * 打开弹窗
     */
    const handleOpen = async (isgroup: boolean) => {
      // 如果传入了外部商场信息，优先使用外部信息
      if (props.mallId > 0 && props.mallName) {
        tabList.value = [{ id: props.mallId, name: props.mallName }]
      } else {
        if (isgroup) {
          const res: any = await getMallListByGroupId({ groupIdList: [store.getters.mallInfo.groupId], pageSize: 1000 })
          if (res.bizCode === 1) {
            tabList.value = res.data?.data || []
          }
        } else {
          tabList.value = [{ id: store.getters.mallInfo.id, name: store.getters.mallInfo.name }]
        }
      }
      
      activeTabName.value = 0
      
      // handleTabClick 异步加载商户列表，等其完成后再回填已选商户
      await handleTabClick()
      
      if (props.selectedShops && props.selectedShops.length > 0) {
        const selectedMall = props.selectedShops.find((shop: any) => shop.mallId === tabList.value[0].id)
        if (selectedMall && selectedMall.shopId && selectedMall.shopId.length > 0) {
          handleDefaultSelect(selectedMall.shopId)
        }
      }
      dialogVisible.value = true
    }

    /**
     * 关闭弹窗
     */
    const handleClose = () => {
      dialogVisible.value = false
    }

    /**
     * 提交
     */
    const handleSubmit = () => {
      // 提交的数据为完整对象集合
      const result: any[] = []
      tabList.value.forEach((item: any) => {
        item.businessTypeList?.forEach((jtem: any) => {
          jtem.shopList.forEach((ktem: any) => {
            if (jtem.checkList?.includes(ktem.id)) {
              result.push({
                mallId: item.id,
                ...ktem,
              })
            }
          })
        })
      })
      context.emit('selectShop', result)
      handleClose()
    }

    return {
      dialogVisible,
      title,
      tabList,
      activeTabName,
      handleTabClick,
      handleParentCheckAll,
      handleChildCheckAll,
      handleSelectChange,
      handleCheckChange,
      handleOpen,
      handleClose,
      handleSubmit,
    }
  },
})
</script>
<style scoped lang="scss">
.fast-bar {
  display: flex;
  align-items: center;
  margin-bottom: 15px;
}
.el-checkbox-group {
  .el-checkbox-button {
    margin: 10px;
    :deep(.el-checkbox-button__inner) {
      width: 120px;
      padding: 8px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      border: var(--el-border);
      border-radius: var(--el-border-radius-base);
    }
  }
}
</style>
