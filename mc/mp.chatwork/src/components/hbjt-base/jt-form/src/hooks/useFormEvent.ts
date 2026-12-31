/*
 * @Author: phil
 * @Date: 2025-05-23 17:18:25
 */
import { unref, nextTick } from 'vue'

export const useFormEvent = ({ formElRef, formItems, handleFormValues, emits, formModel, defaultValueRef }) => {
  const getAllFields = () => {
    return unref(formItems)
      .map((v) => v.prop)
      .filter(Boolean)
  }

  const validate = async (nameList?: false) => {
    let _nameList: any = []

    if (nameList === undefined) {
      _nameList = getAllFields()
    }

    const res = await unref(formElRef)?.validateField(_nameList)

    return handleFormValues()
  }

  // 提交
  const handleSubmit = async () => {
    const formEl = unref(formElRef)

    if (!formEl) return

    try {
      const values = await validate()
      emits('submit', values)
    } catch (err) {
      console.log('err', err)

      moveToErr()
      return Promise.reject(err)
    }
  }

  // 自动定位到表单报错项
  const moveToErr = async () => {
    await nextTick()
    const isError = document.getElementsByClassName('is-error')
    if (isError.length) {
      isError[0].scrollIntoView({
        block: 'center',
        behavior: 'smooth',
      })
      // 这个当滑动到报错项之后自动获取输入框的焦点，方便用户直接进行输入，延迟 800ms 是因为需要都能到定位成功后在进行获取焦点体验更好一些
      setTimeout(() => {
        if (isError[0].querySelector('input')) {
          isError[0].querySelector('input')!.focus()
        }
      }, 800)
    }
  }

  // 重置
  const handleReset = () => {
    const formEl = unref(formElRef)
    if (!formEl) return
    Object.keys(formModel).forEach((key) => {
      formModel[key] = unref(defaultValueRef)[key]
    })

    emits('reset', formModel)
  }

  const clearValidate = async (name?: string | string[]) => {
    const formEl = unref(formElRef)
    if (!formEl) return
    await formEl.clearValidate(name)
  }

  const handleChange = (formItem: any = {}, e) => {
    const { componentProps = {}, prop, options, type } = formItem
    formModel[prop] = e
    if (type === 'select' && componentProps.emitKeys?.length) {
      const item = options.find((v) => v.value === e)
      componentProps.emitKeys.forEach((key) => {
        formModel[key] = item?.[key]
      })
    }
  }

  return { handleReset, handleSubmit, clearValidate, handleChange }
}
