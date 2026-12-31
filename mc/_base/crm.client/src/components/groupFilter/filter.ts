import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
const filterJS = {
  // 新增或者编辑根据定义 获取每一项
  fieldEnums: {
    1: 'String',
    2: 'Boolean',
    3: 'Integer',
    4: 'Long',
    5: 'Float',
    6: 'Double',
    7: 'Byte',
    8: 'Short',
    9: 'DateTime',
    10: 'Date',
    11: 'Decimal',
    12: 'Enum' // Enum 类型 比较特殊 传给接口改为 String
  },
  getFilterItem({ propertyFields, metaCode, item }) {
    if (metaCode) {
      let findItem = propertyFields.find((x) => x.metaCode == metaCode)
      if (!(findItem && findItem.availableComparisons && findItem.availableComparisons.length)) {
        ElMessage.error('该属性没有操作符！')
      }
      let outputParam = {}
      if (findItem && findItem.subjectType == 3 && item) {
        outputParam = {
          name: item.name,
          path: item.path,
          outputParam: item.outputParam,
          targets: item.targets
        }
      }
      return {
        id: findItem?.id,
        fqn: findItem?.metaCode,
        dataType: findItem ? (typeof findItem.fieldType == 'string' ? findItem.fieldType : filterJS.fieldEnums[findItem.fieldType]) : '',
        operator: (item && item.operator) || findItem?.availableComparisons[0].code,
        fieldName: findItem?.fieldName,
        availableComparisons: findItem?.availableComparisons,
        rowKey: Date.now() + Math.floor(Math.random() * 1000),
        values: (item && item.values) || [],
        subjectType: findItem?.subjectType,
        metricsInterfaceId: findItem?.metricsInterfaceId,
        ...outputParam
      }
    } else {
      let findItem = propertyFields[0]
      if (!(findItem && findItem.availableComparisons && findItem.availableComparisons.length)) {
        ElMessage.error('该属性没有操作符！')
      }
      return {
        id: findItem?.id,
        fqn: findItem?.metaCode,
        dataType: findItem ? (typeof findItem.fieldType == 'string' ? findItem.fieldType : filterJS.fieldEnums[findItem.fieldType]) : '',
        operator: findItem?.availableComparisons[0].code,
        fieldName: findItem?.fieldName,
        availableComparisons: findItem?.availableComparisons,
        rowKey: Date.now() + Math.floor(Math.random() * 1000),
        values: [],
        subjectType: findItem?.subjectType,
        metricsInterfaceId: findItem?.metricsInterfaceId
      }
    }
  }
}

export default filterJS
