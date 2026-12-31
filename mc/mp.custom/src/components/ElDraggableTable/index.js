import Vue from 'vue'
import { Table } from 'element-ui'
import Sortable from 'sortablejs'

// 扩展 ElTable 组件以支持拖拽排序
const ElDraggableTable = {
  name: 'ElDraggableTable',
  extends: Table,
  props: {
    // 继承 ElTable 的所有 props
    ...Table.props,
    // 拖拽配置
    draggableProps: {
      type: Object,
      default: () => ({})
    }
  },
  data() {
    return {
      sortableInstance: null,
      dataChangeTimer: null,
      propsChangeTimer: null
    }
  },
  mounted() {
    this.$nextTick(() => {
      this.initSortable()
    })
  },
  beforeDestroy() {
    // 清理定时器
    if (this.dataChangeTimer) {
      clearTimeout(this.dataChangeTimer)
      this.dataChangeTimer = null
    }
    
    if (this.propsChangeTimer) {
      clearTimeout(this.propsChangeTimer)
      this.propsChangeTimer = null
    }
    
    // 销毁 Sortable 实例
    this.destroySortable()
  },
  methods: {
    initSortable() {
      // 确保组件未被销毁
      if (this._isDestroyed || this._isBeingDestroyed) {
        return
      }

      // 确保 $el 存在且已挂载到 DOM
      if (!this.$el || !this.$el.parentNode) {
        return
      }

      const tbody = this.$el.querySelector('.el-table__body-wrapper tbody')
      if (!tbody) {
        // 如果 tbody 不存在，可能是表格还在渲染中，稍后重试
        this.$nextTick(() => {
          if (!this._isDestroyed && !this._isBeingDestroyed) {
            this.initSortable()
          }
        })
        return
      }

      // 如果已存在 sortable 实例，先销毁
      if (this.sortableInstance) {
        try {
          this.sortableInstance.destroy()
        } catch (error) {
          console.warn('Failed to destroy previous sortable instance:', error)
        }
        this.sortableInstance = null
      }

      try {
        const defaultOptions = {
          animation: 300,
          ghostClass: 'sortable-ghost',
          chosenClass: 'sortable-chosen',
          dragClass: 'sortable-drag',
          onUpdate: (evt) => {
            const { oldIndex, newIndex } = evt
            this.handleSortUpdate(oldIndex, newIndex, evt)
          }
        }

        const options = {
          ...defaultOptions,
          ...this.draggableProps
        }

        this.sortableInstance = Sortable.create(tbody, options)
      } catch (error) {
        console.error('Failed to create sortable instance:', error)
        this.sortableInstance = null
      }
    },
    
    handleSortUpdate(oldIndex, newIndex, evt) {
      // 更新数据数组
      const newData = [...this.data]
      const movedItem = newData.splice(oldIndex, 1)[0]
      newData.splice(newIndex, 0, movedItem)
      
      // 触发排序事件
      this.$emit('sort-data', newData, { 
        oldIndex, 
        newIndex, 
        evt 
      })
    },

    // 销毁排序实例
    destroySortable() {
      if (this.sortableInstance) {
        try {
          this.sortableInstance.destroy()
        } catch (error) {
          console.warn('Failed to destroy sortable instance:', error)
        } finally {
          this.sortableInstance = null
        }
      }
    },

    // 刷新排序实例
    refreshSortable() {
      // 确保组件未被销毁
      if (this._isDestroyed || this._isBeingDestroyed) {
        return
      }

      this.destroySortable()
      
      this.$nextTick(() => {
        if (!this._isDestroyed && !this._isBeingDestroyed) {
          this.initSortable()
        }
      })
    }
  },
  
  watch: {
    data: {
      handler() {
        // 防抖处理，避免频繁重新初始化
        if (this.dataChangeTimer) {
          clearTimeout(this.dataChangeTimer)
        }
        
        this.dataChangeTimer = setTimeout(() => {
          if (!this._isDestroyed && !this._isBeingDestroyed) {
            this.$nextTick(() => {
              this.refreshSortable()
            })
          }
        }, 100)
      },
      deep: true
    },
    
    draggableProps: {
      handler() {
        // 防抖处理配置变化
        if (this.propsChangeTimer) {
          clearTimeout(this.propsChangeTimer)
        }
        
        this.propsChangeTimer = setTimeout(() => {
          if (!this._isDestroyed && !this._isBeingDestroyed) {
            this.refreshSortable()
          }
        }, 50)
      },
      deep: true
    }
  }
}


export default ElDraggableTable