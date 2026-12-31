import { FormItemType, type FormItem, type DateTimePickerFormItem, type InputFormItem, type SelectFormItem, type RadioFormItem, type FormItemRule, type FormItemTextArea } from './types'

type AdditionalPropsStrategy<T extends FormItem> = (item: T) => Record<string, unknown>

const strategies: {
  [K in FormItemType]: AdditionalPropsStrategy<Extract<FormItem, { type: K }>>
} = {
  [FormItemType.Select]: (item) => ({
    options: (item as SelectFormItem).options,
    selectProps: (item as SelectFormItem).selectProps
  }),
  [FormItemType.Radio]: (item) => ({
    options: (item as RadioFormItem).options,
    radioProps: (item as RadioFormItem).radioProps
  }),
  [FormItemType.DateTimePicker]: (item) => ({
    datePickerProps: (item as DateTimePickerFormItem).datePickerProps
  }),
  [FormItemType.Input]: (item) => ({
    inputProps: (item as InputFormItem).inputProps
  }),
  [FormItemType.TextArea]: (item) => ({
    textareaProps: (item as FormItemTextArea).textareaProps
  })
}

export const getAdditionalProps = (item: FormItem): Record<string, unknown> => {
  const strategy = strategies[item.type] as AdditionalPropsStrategy<FormItem>
  return strategy ? strategy(item) : {}
}

type FormItemStrategy = (item: Partial<FormItem>) => FormItem

export const formItemStrategies: Record<FormItemType, FormItemStrategy> = {
  [FormItemType.Input]: (item) => ({
    ...item,
    type: FormItemType.Input,
    placeholder: item.placeholder || `请输入${item.label}`,
  } as InputFormItem),
  [FormItemType.TextArea]: (item) => ({
    ...item,
    type: FormItemType.TextArea,
    placeholder: item.placeholder || `请输入${item.label}`,
  } as FormItemTextArea),
  [FormItemType.Select]: (item) => ({
    ...item,
    type: FormItemType.Select,
    placeholder: item.placeholder || `请选择${item.label}`,
  } as SelectFormItem),
  [FormItemType.Radio]: (item) => ({
    ...item,
    type: FormItemType.Radio,
    placeholder: item.placeholder || `请选择${item.label}`,
  } as RadioFormItem),
  [FormItemType.DateTimePicker]: (item) => ({
    ...item,
    type: FormItemType.DateTimePicker,
    placeholder: item.placeholder || `请选择${item.label}`,
  } as DateTimePickerFormItem),
};

export function createFormItem (item: Partial<FormItem>): FormItem {
  if (!item.type || !(item.type in formItemStrategies)) {
    throw new Error(`Unsupported or missing form item type: ${item.type}`);
  }
  const strategy = formItemStrategies[item.type];
  return strategy(item);
}

export function createFormItemWithDefaultRules (item: Partial<FormItem>): FormItem {
  const defaultRules: FormItemRule = {
    required: true,
    message: item.placeholder || `请输入${item.label}`,
  }
  return createFormItem({
    ...item,
    rules: item.rules || [defaultRules]
  });
}
