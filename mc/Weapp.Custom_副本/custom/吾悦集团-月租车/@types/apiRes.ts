export type ApiRes<T> = {
  [key: string]: unknown
  d?: T
  m: string
}
