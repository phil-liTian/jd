export interface PhotoForm {
  ID?: number
  Type: number
  RID: string
  IsDefault: boolean
  Url: string
  Width: string
  Height: string
}

export interface UploadConfig {
  whType: number
  width: number
  height: number
  mb: number
}