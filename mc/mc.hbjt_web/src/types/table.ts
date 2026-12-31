export interface TableColumn <T = unknown> {
  key: string
  label: string
  width?: string
  formatter?: (value: T) => string
}
