/**
 * 表单验证工具类
 * 提供Element UI表单字段错误设置的可复用方法
 */

/**
 * 设置表单字段的错误状态和消息
 * @param {Object} formRef - 表单引用对象 (this.$refs.formName)
 * @param {string} fieldProp - 字段属性名
 * @param {string} errorMessage - 错误消息
 * @param {Function} vue - Vue实例 (this)
 */
export function setFormFieldError(formRef, fieldProp, errorMessage, vue) {
  if (!formRef || !fieldProp || !errorMessage) {
    console.warn('setFormFieldError: 缺少必要参数')
    return
  }

  vue.$nextTick(() => {
    formRef.validateField(fieldProp, () => {
      // 查找指定字段
      const field = formRef.fields.find(field => field.prop === fieldProp)
      
      if (field) {
        // 设置错误状态和消息
        field.validateMessage = errorMessage
        field.validateState = 'error'
      } else {
        console.warn(`setFormFieldError: 未找到字段 ${fieldProp}`)
      }
    })
  })
}

/**
 * 清除表单字段的错误状态
 * @param {Object} formRef - 表单引用对象 (this.$refs.formName)
 * @param {string} fieldProp - 字段属性名
 * @param {Function} vue - Vue实例 (this)
 */
export function clearFormFieldError(formRef, fieldProp, vue) {
  if (!formRef || !fieldProp) {
    console.warn('clearFormFieldError: 缺少必要参数')
    return
  }

  vue.$nextTick(() => {
    formRef.validateField(fieldProp, () => {
      // 查找指定字段
      const field = formRef.fields.find(field => field.prop === fieldProp)
      
      if (field) {
        // 清除错误状态
        field.validateMessage = ''
        field.validateState = ''
      }
    })
  })
}

/**
 * 批量设置多个字段的错误状态
 * @param {Object} formRef - 表单引用对象 (this.$refs.formName)
 * @param {Array} fieldErrors - 字段错误数组 [{prop: 'fieldName', message: 'error message'}]
 * @param {Function} vue - Vue实例 (this)
 */
export function setMultipleFieldErrors(formRef, fieldErrors, vue) {
  if (!formRef || !Array.isArray(fieldErrors)) {
    console.warn('setMultipleFieldErrors: 参数格式错误')
    return
  }

  fieldErrors.forEach(({ prop, message }) => {
    if (prop && message) {
      setFormFieldError(formRef, prop, message, vue)
    }
  })
}

/**
 * 清除表单所有字段的错误状态
 * @param {Object} formRef - 表单引用对象 (this.$refs.formName)
 */
export function clearAllFieldErrors(formRef) {
  if (!formRef) {
    console.warn('clearAllFieldErrors: 缺少表单引用')
    return
  }

  formRef.clearValidate()
}

/**
 * Vue mixin 形式的表单验证工具
 * 可以在组件中通过 mixins 引入使用
 */
export const formValidationMixin = {
  methods: {
    /**
     * 设置表单字段错误
     * @param {string} formRefName - 表单ref名称
     * @param {string} fieldProp - 字段属性名
     * @param {string} errorMessage - 错误消息
     */
    setFieldError(formRefName, fieldProp, errorMessage) {
      const formRef = this.$refs[formRefName]
      setFormFieldError(formRef, fieldProp, errorMessage, this)
    },

    /**
     * 清除表单字段错误
     * @param {string} formRefName - 表单ref名称
     * @param {string} fieldProp - 字段属性名
     */
    clearFieldError(formRefName, fieldProp) {
      const formRef = this.$refs[formRefName]
      clearFormFieldError(formRef, fieldProp, this)
    },

    /**
     * 批量设置字段错误
     * @param {string} formRefName - 表单ref名称
     * @param {Array} fieldErrors - 字段错误数组
     */
    setMultipleErrors(formRefName, fieldErrors) {
      const formRef = this.$refs[formRefName]
      setMultipleFieldErrors(formRef, fieldErrors, this)
    },

    /**
     * 清除所有字段错误
     * @param {string} formRefName - 表单ref名称
     */
    clearAllErrors(formRefName) {
      const formRef = this.$refs[formRefName]
      clearAllFieldErrors(formRef)
    }
  }
}