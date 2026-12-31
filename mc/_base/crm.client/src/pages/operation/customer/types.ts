export interface CustomerProfile {
  customerName?: string
  gender?: string
  birthDate?: string
  email?: string
  address?: string
  postalCode?: string
  nationality?: string
  education?: string
  occupation?: string
  residenceType?: string
}

export interface ProfileExtField {
  fieldCode: string
  fieldName: string
  fieldType: string
  fieldColumn: string
  fieldValue?: string
  isRequired: boolean
}

export interface CustomerDetail360 {
  id: number | string
  tid?: string
  customerNo?: string
  mobile?: string
  mobileAreaCode?: string
  customerType?: string
  projectId?: number
  projectName?: string
  customerStatus?: string
  customerStatusName?: string
  availableActions?: string[]
  createTime?: string
  updateTime?: string
  levelName?: string
  tags?: string[]
  profile?: CustomerProfile
  profileExtFields?: ProfileExtField[]
}