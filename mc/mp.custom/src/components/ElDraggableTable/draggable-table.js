/**
 * ElDraggableTable 组件的 props 定义
 */
export const draggableTableProps = {
  /**
   * 拖拽相关配置，传递给 sortable.js
   * @type {Object}
   * @default {}
   */
  draggableProps: {
    type: Object,
    default: () => ({})
  }
}