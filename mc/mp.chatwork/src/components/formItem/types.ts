import { type DatePickerProps, type InputProps,  type RadioGroupProps, SelectProps, type FormItemRule, } from 'element-plus'

export type { FormItemRule }

export enum FormItemType {
  Input = 'input',
  TextArea = 'textarea',
  Select = 'select',
  Radio = 'radio',
  DateTimePicker = 'dateTimePicker',
}

export interface SelectOption {
  label: string
  value: string | number,
  [key: string]: unknown
}

export interface FormItemBase {
  label: string
  key: string
  placeholder?: string
  type: FormItemType
  labelWidth?: string | number
  valueWidth?: string | number
  rules?: FormItemRule | FormItemRule[]
}

export interface InputFormItem extends FormItemBase {
  type: FormItemType.Input
  options?: never
  inputProps?: Partial<InputProps>
}

export interface FormItemTextArea extends FormItemBase {
  type: FormItemType.TextArea
  options?: never
  textareaProps?: Partial<InputProps>
}

export interface SelectFormItem extends FormItemBase {
  type: FormItemType.Select
  options: SelectOption[]
  selectProps?: Partial<typeof SelectProps>
}

export interface RadioFormItem extends FormItemBase {
  type: FormItemType.Radio
  options: SelectOption[]
  radioProps?: Partial<RadioGroupProps>
}

export interface DateTimePickerFormItem extends FormItemBase {
  type: FormItemType.DateTimePicker
  datePickerProps?: Partial<DatePickerProps>
}

export type FormItem = InputFormItem | FormItemTextArea | SelectFormItem | RadioFormItem | DateTimePickerFormItem

export type FormItemWithOptions = SelectFormItem | RadioFormItem
