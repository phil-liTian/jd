import { unref } from 'vue'
import { cloneDeep, isNil } from 'lodash'

export const useFormValue = ({ formModel, defaultValueRef, formItems }) => {
  const handleFormValues = () => {
    return Promise.resolve(formModel)
  }

  const initDefault = () => {
    const schemas = unref(formItems)
    const obj: any = formModel || {}
    schemas.map((item) => {
      const { defaultValue, prop } = item

      if (!isNil(defaultValue)) {
        obj[item.field] = defaultValue

        if (formModel[prop] === undefined) {
          formModel[prop] = defaultValue
        }
      }
    })
    defaultValueRef.value = cloneDeep(obj)
  }

  initDefault()

  return { handleFormValues }
}
